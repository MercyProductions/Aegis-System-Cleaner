using AegisCleaner.Models;
using Aegis.Core.Data;
using Microsoft.Data.Sqlite;

namespace AegisCleaner.Data;

public sealed class AppDataStore
{
    private readonly string _databasePath;
    private readonly string _connectionString;

    public AppDataStore()
    {
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Aegis System Cleaner");
        Directory.CreateDirectory(root);
        _databasePath = Path.Combine(root, "aegis-cleaner.db");
        _connectionString = new SqliteConnectionStringBuilder { DataSource = _databasePath }.ToString();
    }

    public string DatabasePath => _databasePath;
    public string ConnectionString => _connectionString;

    public async Task InitializeAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS action_log (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                timestamp TEXT NOT NULL,
                area TEXT NOT NULL,
                action TEXT NOT NULL,
                detail TEXT NOT NULL,
                reversible INTEGER NOT NULL
            );

            CREATE TABLE IF NOT EXISTS scan_history (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                timestamp TEXT NOT NULL,
                health_score INTEGER NOT NULL,
                recoverable_bytes INTEGER NOT NULL,
                startup_impact INTEGER NOT NULL,
                installed_apps INTEGER NOT NULL,
                stability_status TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS rollback_log (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                batch_id TEXT NOT NULL DEFAULT '',
                timestamp TEXT NOT NULL,
                source_path TEXT NOT NULL,
                vault_path TEXT NOT NULL,
                area TEXT NOT NULL,
                manifest_path TEXT NOT NULL DEFAULT '',
                restored INTEGER NOT NULL DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS action_batches (
                batch_id TEXT PRIMARY KEY,
                timestamp TEXT NOT NULL,
                area TEXT NOT NULL,
                action TEXT NOT NULL,
                manifest_path TEXT NOT NULL,
                summary TEXT NOT NULL,
                reversible INTEGER NOT NULL,
                completed INTEGER NOT NULL DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS install_snapshots (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                timestamp TEXT NOT NULL,
                app_count INTEGER NOT NULL,
                snapshot_path TEXT NOT NULL,
                summary TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS cleanup_category_history (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                timestamp TEXT NOT NULL,
                category_key TEXT NOT NULL,
                category_name TEXT NOT NULL,
                recoverable_bytes INTEGER NOT NULL,
                file_count INTEGER NOT NULL
            );

            CREATE TABLE IF NOT EXISTS storage_timeline (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                timestamp TEXT NOT NULL,
                disk_used_bytes INTEGER NOT NULL,
                recoverable_bytes INTEGER NOT NULL,
                cache_bytes INTEGER NOT NULL,
                largest_folder_bytes INTEGER NOT NULL,
                cleanup_moved_bytes INTEGER NOT NULL
            );
            """;
        await command.ExecuteNonQueryAsync();
        await EnsureColumnAsync(connection, "rollback_log", "batch_id", "TEXT NOT NULL DEFAULT ''");
        await EnsureColumnAsync(connection, "rollback_log", "manifest_path", "TEXT NOT NULL DEFAULT ''");
        await new SqliteMigrationRunner(_connectionString).ApplyAsync(PlatformMigrations.All);
    }

    public async Task LogActionAsync(string area, string action, string detail, bool reversible)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO action_log (timestamp, area, action, detail, reversible)
            VALUES ($timestamp, $area, $action, $detail, $reversible);
            """;
        command.Parameters.AddWithValue("$timestamp", DateTimeOffset.Now.ToString("O"));
        command.Parameters.AddWithValue("$area", area);
        command.Parameters.AddWithValue("$action", action);
        command.Parameters.AddWithValue("$detail", detail);
        command.Parameters.AddWithValue("$reversible", reversible ? 1 : 0);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<string> BeginActionBatchAsync(string area, string action, string manifestPath, string summary, bool reversible)
    {
        var batchId = $"{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}"[..28];
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO action_batches (batch_id, timestamp, area, action, manifest_path, summary, reversible, completed)
            VALUES ($batch, $timestamp, $area, $action, $manifest, $summary, $reversible, 0);
            """;
        command.Parameters.AddWithValue("$batch", batchId);
        command.Parameters.AddWithValue("$timestamp", DateTimeOffset.Now.ToString("O"));
        command.Parameters.AddWithValue("$area", area);
        command.Parameters.AddWithValue("$action", action);
        command.Parameters.AddWithValue("$manifest", manifestPath);
        command.Parameters.AddWithValue("$summary", summary);
        command.Parameters.AddWithValue("$reversible", reversible ? 1 : 0);
        await command.ExecuteNonQueryAsync();
        return batchId;
    }

    public async Task CompleteActionBatchAsync(string batchId, string summary)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE action_batches
            SET summary = $summary, completed = 1
            WHERE batch_id = $batch;
            """;
        command.Parameters.AddWithValue("$summary", summary);
        command.Parameters.AddWithValue("$batch", batchId);
        await command.ExecuteNonQueryAsync();
    }

    public async Task RecordScanAsync(DashboardSnapshot snapshot)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO scan_history (timestamp, health_score, recoverable_bytes, startup_impact, installed_apps, stability_status)
            VALUES ($timestamp, $health, $bytes, $startup, $apps, $stability);
            """;
        command.Parameters.AddWithValue("$timestamp", DateTimeOffset.Now.ToString("O"));
        command.Parameters.AddWithValue("$health", snapshot.HealthScore);
        command.Parameters.AddWithValue("$bytes", snapshot.RecoverableBytes);
        command.Parameters.AddWithValue("$startup", snapshot.StartupImpact);
        command.Parameters.AddWithValue("$apps", snapshot.InstalledApps);
        command.Parameters.AddWithValue("$stability", snapshot.StabilityStatus);
        await command.ExecuteNonQueryAsync();
    }

    public Task LogRollbackAsync(string sourcePath, string vaultPath, string area)
    {
        return LogRollbackAsync(string.Empty, sourcePath, vaultPath, area, string.Empty);
    }

    public async Task LogRollbackAsync(string batchId, string sourcePath, string vaultPath, string area, string manifestPath)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO rollback_log (batch_id, timestamp, source_path, vault_path, area, manifest_path, restored)
            VALUES ($batch, $timestamp, $source, $vault, $area, $manifest, 0);
            """;
        command.Parameters.AddWithValue("$batch", batchId);
        command.Parameters.AddWithValue("$timestamp", DateTimeOffset.Now.ToString("O"));
        command.Parameters.AddWithValue("$source", sourcePath);
        command.Parameters.AddWithValue("$vault", vaultPath);
        command.Parameters.AddWithValue("$area", area);
        command.Parameters.AddWithValue("$manifest", manifestPath);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<IReadOnlyList<RollbackRecord>> GetRollbackHistoryAsync(int take = 80)
    {
        var entries = new List<RollbackRecord>();
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, batch_id, timestamp, source_path, vault_path, area, manifest_path, restored
            FROM rollback_log
            ORDER BY id DESC
            LIMIT $take;
            """;
        command.Parameters.AddWithValue("$take", take);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            entries.Add(new RollbackRecord
            {
                Id = reader.GetInt64(0),
                BatchId = reader.GetString(1),
                Timestamp = DateTimeOffset.Parse(reader.GetString(2)).LocalDateTime,
                SourcePath = reader.GetString(3),
                VaultPath = reader.GetString(4),
                Area = reader.GetString(5),
                ManifestPath = reader.GetString(6),
                Restored = reader.GetInt32(7) == 1
            });
        }

        return entries;
    }

    public async Task<string?> GetLastReversibleBatchIdAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT batch_id
            FROM rollback_log
            WHERE restored = 0 AND batch_id <> ''
            ORDER BY id DESC
            LIMIT 1;
            """;
        return await command.ExecuteScalarAsync() as string;
    }

    public async Task<IReadOnlyList<RollbackRecord>> GetRollbackBatchAsync(string batchId)
    {
        var entries = new List<RollbackRecord>();
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, batch_id, timestamp, source_path, vault_path, area, manifest_path, restored
            FROM rollback_log
            WHERE batch_id = $batch AND restored = 0
            ORDER BY id DESC;
            """;
        command.Parameters.AddWithValue("$batch", batchId);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            entries.Add(new RollbackRecord
            {
                Id = reader.GetInt64(0),
                BatchId = reader.GetString(1),
                Timestamp = DateTimeOffset.Parse(reader.GetString(2)).LocalDateTime,
                SourcePath = reader.GetString(3),
                VaultPath = reader.GetString(4),
                Area = reader.GetString(5),
                ManifestPath = reader.GetString(6),
                Restored = reader.GetInt32(7) == 1
            });
        }

        return entries;
    }

    public async Task MarkRollbackRestoredAsync(long rollbackId)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "UPDATE rollback_log SET restored = 1 WHERE id = $id;";
        command.Parameters.AddWithValue("$id", rollbackId);
        await command.ExecuteNonQueryAsync();
    }

    public async Task RecordInstallSnapshotAsync(string snapshotPath, int appCount, string summary)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO install_snapshots (timestamp, app_count, snapshot_path, summary)
            VALUES ($timestamp, $count, $path, $summary);
            """;
        command.Parameters.AddWithValue("$timestamp", DateTimeOffset.Now.ToString("O"));
        command.Parameters.AddWithValue("$count", appCount);
        command.Parameters.AddWithValue("$path", snapshotPath);
        command.Parameters.AddWithValue("$summary", summary);
        await command.ExecuteNonQueryAsync();
    }

    public async Task RecordCleanupCategorySnapshotAsync(IEnumerable<CleanupCategory> categories)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        foreach (var category in categories)
        {
            var command = connection.CreateCommand();
            command.Transaction = (SqliteTransaction)transaction;
            command.CommandText = """
                INSERT INTO cleanup_category_history (timestamp, category_key, category_name, recoverable_bytes, file_count)
                VALUES ($timestamp, $key, $name, $bytes, $files);
                """;
            command.Parameters.AddWithValue("$timestamp", DateTimeOffset.Now.ToString("O"));
            command.Parameters.AddWithValue("$key", category.CategoryKey);
            command.Parameters.AddWithValue("$name", category.Name);
            command.Parameters.AddWithValue("$bytes", category.RecoverableBytes);
            command.Parameters.AddWithValue("$files", category.FileCount);
            await command.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
    }

    public async Task<IReadOnlyList<(DateTime Timestamp, string Key, string Name, long Bytes, int Files)>> GetCleanupCategoryHistoryAsync(int take = 400)
    {
        var rows = new List<(DateTime, string, string, long, int)>();
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT timestamp, category_key, category_name, recoverable_bytes, file_count
            FROM cleanup_category_history
            ORDER BY id DESC
            LIMIT $take;
            """;
        command.Parameters.AddWithValue("$take", take);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            rows.Add((
                DateTimeOffset.Parse(reader.GetString(0)).LocalDateTime,
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt64(3),
                reader.GetInt32(4)));
        }

        return rows;
    }

    public async Task RecordStorageTimelinePointAsync(StorageTimelinePoint point)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO storage_timeline (timestamp, disk_used_bytes, recoverable_bytes, cache_bytes, largest_folder_bytes, cleanup_moved_bytes)
            VALUES ($timestamp, $disk, $recoverable, $cache, $largest, $cleanup);
            """;
        command.Parameters.AddWithValue("$timestamp", point.Timestamp.ToString("O"));
        command.Parameters.AddWithValue("$disk", point.DiskUsedBytes);
        command.Parameters.AddWithValue("$recoverable", point.RecoverableBytes);
        command.Parameters.AddWithValue("$cache", point.CacheBytes);
        command.Parameters.AddWithValue("$largest", point.LargestFolderBytes);
        command.Parameters.AddWithValue("$cleanup", point.CleanupMovedBytes);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<IReadOnlyList<StorageTimelinePoint>> GetStorageTimelineAsync(int take = 120)
    {
        var points = new List<StorageTimelinePoint>();
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT timestamp, disk_used_bytes, recoverable_bytes, cache_bytes, largest_folder_bytes, cleanup_moved_bytes
            FROM storage_timeline
            ORDER BY id DESC
            LIMIT $take;
            """;
        command.Parameters.AddWithValue("$take", take);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            points.Add(new StorageTimelinePoint
            {
                Timestamp = DateTimeOffset.Parse(reader.GetString(0)).LocalDateTime,
                DiskUsedBytes = reader.GetInt64(1),
                RecoverableBytes = reader.GetInt64(2),
                CacheBytes = reader.GetInt64(3),
                LargestFolderBytes = reader.GetInt64(4),
                CleanupMovedBytes = reader.GetInt64(5)
            });
        }

        return points.OrderBy(point => point.Timestamp).ToList();
    }

    public async Task<IReadOnlyList<ActionLogEntry>> GetRecentActionsAsync(int take = 40)
    {
        var entries = new List<ActionLogEntry>();
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, timestamp, area, action, detail, reversible
            FROM action_log
            ORDER BY id DESC
            LIMIT $take;
            """;
        command.Parameters.AddWithValue("$take", take);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            entries.Add(new ActionLogEntry
            {
                Id = reader.GetInt64(0),
                Timestamp = DateTimeOffset.Parse(reader.GetString(1)).LocalDateTime,
                Area = reader.GetString(2),
                Action = reader.GetString(3),
                Detail = reader.GetString(4),
                Reversible = reader.GetInt32(5) == 1
            });
        }

        return entries;
    }

    public async Task<IReadOnlyList<ScanHistoryPoint>> GetScanHistoryAsync(int take = 180)
    {
        var entries = new List<ScanHistoryPoint>();
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT timestamp, health_score, recoverable_bytes, startup_impact, installed_apps, stability_status
            FROM scan_history
            ORDER BY id DESC
            LIMIT $take;
            """;
        command.Parameters.AddWithValue("$take", take);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            entries.Add(new ScanHistoryPoint
            {
                Timestamp = DateTimeOffset.Parse(reader.GetString(0)).LocalDateTime,
                HealthScore = reader.GetInt32(1),
                RecoverableBytes = reader.GetInt64(2),
                StartupImpact = reader.GetInt32(3),
                InstalledApps = reader.GetInt32(4),
                StabilityStatus = reader.GetString(5)
            });
        }

        return entries.OrderBy(entry => entry.Timestamp).ToList();
    }

    public async Task<string> GetLastCleanupLabelAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT timestamp
            FROM action_log
            WHERE area = 'Cleanup' AND action LIKE 'Cleanup%'
            ORDER BY id DESC
            LIMIT 1;
            """;

        var value = await command.ExecuteScalarAsync();
        if (value is not string timestamp)
        {
            return "Never";
        }

        var when = DateTimeOffset.Parse(timestamp).LocalDateTime;
        return when.Date == DateTime.Today ? $"Today {when:t}" : when.ToString("MMM d, yyyy");
    }

    private static async Task EnsureColumnAsync(SqliteConnection connection, string table, string column, string definition)
    {
        var check = connection.CreateCommand();
        check.CommandText = $"PRAGMA table_info({table});";
        await using (var reader = await check.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                if (string.Equals(reader.GetString(1), column, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }
        }

        var alter = connection.CreateCommand();
        alter.CommandText = $"ALTER TABLE {table} ADD COLUMN {column} {definition};";
        await alter.ExecuteNonQueryAsync();
    }
}
