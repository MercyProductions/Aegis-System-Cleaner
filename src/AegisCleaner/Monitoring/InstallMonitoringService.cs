using AegisCleaner.Data;
using AegisCleaner.Models;
using AegisCleaner.Uninstall;

namespace AegisCleaner.Monitoring;

public sealed class InstallMonitoringService(InstalledAppsService installedAppsService, AppDataStore store)
{
    private readonly string _snapshotRoot = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Aegis System Cleaner",
        "InstallSnapshots");

    public async Task<ReportExportResult> CaptureSnapshotAsync()
    {
        Directory.CreateDirectory(_snapshotRoot);
        var apps = await installedAppsService.GetInstalledAppsAsync();
        var snapshot = new InstallSnapshot
        {
            Timestamp = DateTime.Now,
            InstalledAppKeys = apps.Select(AppKey).Order(StringComparer.OrdinalIgnoreCase).ToList(),
            WatchedFiles = CollectWatchedFileHints(),
            RegistryHints =
            [
                @"HKCU\Software",
                @"HKLM\SOFTWARE",
                @"HKLM\SOFTWARE\WOW6432Node",
                @"HKCU\Software\Microsoft\Windows\CurrentVersion\Run",
                @"HKLM\Software\Microsoft\Windows\CurrentVersion\Run"
            ]
        };

        var path = Path.Combine(_snapshotRoot, $"install-snapshot-{DateTime.Now:yyyyMMdd-HHmmss}.json");
        await File.WriteAllTextAsync(path, JsonSerializer.Serialize(snapshot, new JsonSerializerOptions { WriteIndented = true }));
        var summary = $"Captured {snapshot.InstalledAppKeys.Count} installed apps and {snapshot.WatchedFiles.Count} watched file hints.";
        await store.RecordInstallSnapshotAsync(path, snapshot.InstalledAppKeys.Count, summary);
        await store.LogActionAsync("Install Monitor", "Capture snapshot", summary, true);
        return new ReportExportResult { ReportPath = path, Summary = summary };
    }

    public async Task<IReadOnlyList<string>> DetectNewAppsSinceLastSnapshotAsync()
    {
        var snapshots = Directory.Exists(_snapshotRoot)
            ? Directory.GetFiles(_snapshotRoot, "install-snapshot-*.json").OrderByDescending(File.GetLastWriteTime).ToList()
            : [];
        if (snapshots.Count < 2)
        {
            return [];
        }

        var current = await ReadSnapshotAsync(snapshots[0]);
        var previous = await ReadSnapshotAsync(snapshots[1]);
        return current.InstalledAppKeys.Except(previous.InstalledAppKeys, StringComparer.OrdinalIgnoreCase).Order().ToList();
    }

    private static async Task<InstallSnapshot> ReadSnapshotAsync(string path)
    {
        try
        {
            var json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<InstallSnapshot>(json) ?? new InstallSnapshot();
        }
        catch
        {
            return new InstallSnapshot();
        }
    }

    private static string AppKey(InstalledApp app)
    {
        return $"{app.Name}|{app.Publisher}|{app.Version}";
    }

    private static List<string> CollectWatchedFileHints()
    {
        var roots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
        }.Where(Directory.Exists);

        return roots
            .SelectMany(root => SafeTopDirectories(root))
            .Order(StringComparer.OrdinalIgnoreCase)
            .Take(800)
            .ToList();
    }

    private static IEnumerable<string> SafeTopDirectories(string root)
    {
        string[] dirs;
        try
        {
            dirs = Directory.GetDirectories(root);
        }
        catch
        {
            yield break;
        }

        foreach (var dir in dirs)
        {
            yield return dir;
        }
    }
}
