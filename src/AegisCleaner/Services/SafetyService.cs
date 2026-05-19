using AegisCleaner.Data;
using AegisCleaner.Models;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class SafetyService(AppDataStore store)
{
    private readonly string _vaultRoot = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Aegis System Cleaner",
        "RollbackVault");

    public string VaultRoot => _vaultRoot;

    public async Task<string?> MoveToRollbackVaultAsync(string sourcePath, string area, string batchId = "", string manifestPath = "")
    {
        if (!File.Exists(sourcePath) || PathSafety.IsUserContentPath(sourcePath))
        {
            return null;
        }

        Directory.CreateDirectory(_vaultRoot);
        var relativeName = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(PathSafety.TryFullPath(sourcePath)))
            .Replace('/', '_')
            .Replace('+', '-')
            .TrimEnd('=');
        var vaultFolder = Path.Combine(_vaultRoot, DateTime.Now.ToString("yyyyMMdd-HHmmss"), area);
        Directory.CreateDirectory(vaultFolder);
        var target = Path.Combine(vaultFolder, $"{relativeName}{Path.GetExtension(sourcePath)}");

        try
        {
            File.Move(sourcePath, target, overwrite: false);
            await store.LogRollbackAsync(batchId, sourcePath, target, area, manifestPath);
            return target;
        }
        catch
        {
            try
            {
                File.Copy(sourcePath, target, overwrite: false);
                File.Delete(sourcePath);
                await store.LogRollbackAsync(batchId, sourcePath, target, area, manifestPath);
                return target;
            }
            catch
            {
                return null;
            }
        }
    }

    public async Task<bool> TryCreateRestorePointAsync(string description)
    {
        var result = await CommandRunner.RunAsync(
            "powershell.exe",
            $"-NoProfile -ExecutionPolicy Bypass -Command \"Checkpoint-Computer -Description '{description.Replace("'", "''")}' -RestorePointType MODIFY_SETTINGS\"",
            TimeSpan.FromSeconds(25));

        await store.LogActionAsync("Safety", "Restore point request", result.Output.Trim(), true);
        return result.ExitCode == 0;
    }

    public async Task<string> SaveManifestAsync(CleanupManifest manifest)
    {
        var manifestRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Aegis System Cleaner",
            "Manifests");
        Directory.CreateDirectory(manifestRoot);
        var path = Path.Combine(manifestRoot, $"{manifest.BatchId}-{manifest.Mode}.json");
        var json = JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(path, json);
        return path;
    }

    public async Task<string> BackupRegistryKeyAsync(string registryPath, string area, string batchId = "")
    {
        var backupRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Aegis System Cleaner",
            "RegistryBackups");
        Directory.CreateDirectory(backupRoot);
        var safeName = string.Concat(registryPath.Select(ch => char.IsLetterOrDigit(ch) ? ch : '_'));
        var backupPath = Path.Combine(backupRoot, $"{DateTime.Now:yyyyMMdd-HHmmss}-{safeName}.reg");
        var result = await CommandRunner.RunAsync("reg.exe", $"export \"{registryPath}\" \"{backupPath}\" /y", TimeSpan.FromSeconds(20));
        await store.LogActionAsync(area, "Registry backup", $"{registryPath} -> {backupPath} | Exit {result.ExitCode}", true);
        return backupPath;
    }

    public async Task<string> UndoLastActionAsync()
    {
        var batchId = await store.GetLastReversibleBatchIdAsync();
        if (string.IsNullOrWhiteSpace(batchId))
        {
            return "No reversible cleanup batch is available.";
        }

        var records = await store.GetRollbackBatchAsync(batchId);
        var restored = 0;
        var skipped = 0;
        foreach (var record in records)
        {
            try
            {
                if (!File.Exists(record.VaultPath))
                {
                    skipped++;
                    continue;
                }

                var parent = Path.GetDirectoryName(record.SourcePath);
                if (!string.IsNullOrWhiteSpace(parent))
                {
                    Directory.CreateDirectory(parent);
                }

                if (File.Exists(record.SourcePath))
                {
                    skipped++;
                    continue;
                }

                File.Move(record.VaultPath, record.SourcePath);
                await store.MarkRollbackRestoredAsync(record.Id);
                restored++;
            }
            catch
            {
                skipped++;
            }
        }

        var summary = $"Undo restored {restored} files from batch {batchId}. Skipped {skipped}.";
        await store.LogActionAsync("Rollback", "Undo last action", summary, true);
        return summary;
    }
}
