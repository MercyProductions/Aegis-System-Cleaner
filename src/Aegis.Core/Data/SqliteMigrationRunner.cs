using Microsoft.Data.Sqlite;

namespace Aegis.Core.Data;

public sealed class SqliteMigrationRunner(string connectionString)
{
    public async Task<int> ApplyAsync(IEnumerable<SchemaMigration> migrations, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        var create = connection.CreateCommand();
        create.CommandText = """
            CREATE TABLE IF NOT EXISTS schema_migrations (
                version INTEGER PRIMARY KEY,
                name TEXT NOT NULL,
                applied_at TEXT NOT NULL
            );
            """;
        await create.ExecuteNonQueryAsync(cancellationToken);

        var applied = await GetAppliedVersionsAsync(connection, cancellationToken);
        var appliedCount = 0;
        foreach (var migration in migrations.OrderBy(migration => migration.Version))
        {
            if (applied.Contains(migration.Version))
            {
                continue;
            }

            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
            var command = connection.CreateCommand();
            command.Transaction = (SqliteTransaction)transaction;
            command.CommandText = migration.Sql;
            await command.ExecuteNonQueryAsync(cancellationToken);

            var record = connection.CreateCommand();
            record.Transaction = (SqliteTransaction)transaction;
            record.CommandText = """
                INSERT INTO schema_migrations (version, name, applied_at)
                VALUES ($version, $name, $applied);
                """;
            record.Parameters.AddWithValue("$version", migration.Version);
            record.Parameters.AddWithValue("$name", migration.Name);
            record.Parameters.AddWithValue("$applied", DateTimeOffset.Now.ToString("O"));
            await record.ExecuteNonQueryAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            appliedCount++;
        }

        return appliedCount;
    }

    private static async Task<HashSet<int>> GetAppliedVersionsAsync(SqliteConnection connection, CancellationToken cancellationToken)
    {
        var versions = new HashSet<int>();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT version FROM schema_migrations;";
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            versions.Add(reader.GetInt32(0));
        }

        return versions;
    }
}
