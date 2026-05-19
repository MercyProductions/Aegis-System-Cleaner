using AegisCleaner.Models;
using AegisCleaner.Monitoring;
using AegisCleaner.Uninstall;
using Microsoft.Win32;

namespace AegisCleaner.Services;

public sealed class InstallationTrackingService(
    InstalledAppsService installedAppsService,
    StartupService startupService,
    ServicesAnalyzerService servicesAnalyzerService)
{
    private readonly string _snapshotRoot = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Aegis System Cleaner",
        "InstallSnapshots");

    public async Task<ReportExportResult> CaptureEnhancedSnapshotAsync()
    {
        Directory.CreateDirectory(_snapshotRoot);
        var snapshot = new EnhancedInstallSnapshot
        {
            InstalledApps = (await installedAppsService.GetInstalledAppsAsync()).Select(AppKey).Order(StringComparer.OrdinalIgnoreCase).ToList(),
            StartupEntries = (await startupService.AnalyzeAsync()).Select(entry => $"{entry.Source}|{entry.Name}|{entry.Command}").Order(StringComparer.OrdinalIgnoreCase).ToList(),
            Services = (await servicesAnalyzerService.AnalyzeAsync()).Select(service => $"{service.Name}|{service.DisplayName}|{service.PathName}").Order(StringComparer.OrdinalIgnoreCase).ToList(),
            ScheduledTasks = EnumerateScheduledTasks().Order(StringComparer.OrdinalIgnoreCase).Take(4000).ToList(),
            ShellExtensions = EnumerateShellExtensions().Order(StringComparer.OrdinalIgnoreCase).ToList(),
            RegistryKeys = EnumerateRegistryKeys().Order(StringComparer.OrdinalIgnoreCase).ToList()
        };

        var path = Path.Combine(_snapshotRoot, $"install-environment-snapshot-{DateTime.Now:yyyyMMdd-HHmmss}.json");
        await File.WriteAllTextAsync(path, JsonSerializer.Serialize(snapshot, new JsonSerializerOptions { WriteIndented = true }));
        var summary = $"Captured {snapshot.InstalledApps.Count} apps, {snapshot.StartupEntries.Count} startup entries, {snapshot.Services.Count} services, {snapshot.ScheduledTasks.Count} tasks, {snapshot.ShellExtensions.Count} shell extensions, and {snapshot.RegistryKeys.Count} registry hints.";
        return new ReportExportResult { ReportPath = path, Summary = summary };
    }

    public async Task<IReadOnlyList<InstallChangeSignal>> CompareLatestAsync()
    {
        var files = Directory.Exists(_snapshotRoot)
            ? Directory.GetFiles(_snapshotRoot, "install-environment-snapshot-*.json").OrderByDescending(File.GetLastWriteTime).ToList()
            : [];
        if (files.Count < 2)
        {
            return
            [
                new InstallChangeSignal
                {
                    Area = "Baseline",
                    Name = "Enhanced install tracking needs two snapshots",
                    Detail = "Capture a snapshot before and after installing software to compare apps, registry, startup, services, tasks, and shell extensions.",
                    Evidence = _snapshotRoot,
                    Risk = RiskLevel.Low
                }
            ];
        }

        var current = await ReadAsync(files[0]);
        var previous = await ReadAsync(files[1]);
        var signals = new List<InstallChangeSignal>();
        AddSignals(signals, "Installed app", current.InstalledApps, previous.InstalledApps, RiskLevel.Low);
        AddSignals(signals, "Startup entry", current.StartupEntries, previous.StartupEntries, RiskLevel.Medium);
        AddSignals(signals, "Service", current.Services, previous.Services, RiskLevel.Medium);
        AddSignals(signals, "Scheduled task", current.ScheduledTasks, previous.ScheduledTasks, RiskLevel.Medium);
        AddSignals(signals, "Shell extension", current.ShellExtensions, previous.ShellExtensions, RiskLevel.High);
        AddSignals(signals, "Registry key", current.RegistryKeys, previous.RegistryKeys, RiskLevel.Medium);

        return signals.Count == 0
            ?
            [
                new InstallChangeSignal
                {
                    Area = "Baseline",
                    Name = "No install-environment changes detected",
                    Detail = "Latest enhanced snapshots match across tracked evidence areas.",
                    Evidence = files[0],
                    Risk = RiskLevel.Low
                }
            ]
            : signals.OrderByDescending(signal => signal.Risk).ThenBy(signal => signal.Area).ToList();
    }

    private static void AddSignals(List<InstallChangeSignal> signals, string area, IEnumerable<string> current, IEnumerable<string> previous, RiskLevel risk)
    {
        foreach (var item in current.Except(previous, StringComparer.OrdinalIgnoreCase).Take(80))
        {
            signals.Add(new InstallChangeSignal
            {
                Area = area,
                Name = item.Split('|').FirstOrDefault() ?? item,
                Detail = "Added since the previous enhanced install snapshot.",
                Evidence = item,
                Reversible = area is not "Installed app",
                Risk = risk
            });
        }
    }

    private static async Task<EnhancedInstallSnapshot> ReadAsync(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<EnhancedInstallSnapshot>(await File.ReadAllTextAsync(path)) ?? new EnhancedInstallSnapshot();
        }
        catch
        {
            return new EnhancedInstallSnapshot();
        }
    }

    private static string AppKey(InstalledApp app)
    {
        return $"{app.Name}|{app.Publisher}|{app.Version}";
    }

    private static IEnumerable<string> EnumerateScheduledTasks()
    {
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "Tasks");
        return Directory.Exists(root) ? SafeEnumerateFiles(root, 4000) : [];
    }

    private static IEnumerable<string> EnumerateShellExtensions()
    {
        var locations = new[]
        {
            (Registry.ClassesRoot, @"*\shellex\ContextMenuHandlers", @"HKCR\*\shellex\ContextMenuHandlers"),
            (Registry.ClassesRoot, @"Directory\shellex\ContextMenuHandlers", @"HKCR\Directory\shellex\ContextMenuHandlers"),
            (Registry.ClassesRoot, @"Drive\shellex\ContextMenuHandlers", @"HKCR\Drive\shellex\ContextMenuHandlers")
        };

        foreach (var (hive, path, label) in locations)
        {
            using var key = hive.OpenSubKey(path);
            if (key is null)
            {
                continue;
            }

            foreach (var name in key.GetSubKeyNames())
            {
                yield return $@"{label}\{name}";
            }
        }
    }

    private static IEnumerable<string> EnumerateRegistryKeys()
    {
        var locations = new[]
        {
            (Registry.CurrentUser, @"Software", @"HKCU\Software"),
            (Registry.LocalMachine, @"SOFTWARE", @"HKLM\SOFTWARE"),
            (Registry.LocalMachine, @"SOFTWARE\WOW6432Node", @"HKLM\SOFTWARE\WOW6432Node")
        };

        foreach (var (hive, path, label) in locations)
        {
            using var key = hive.OpenSubKey(path);
            if (key is null)
            {
                continue;
            }

            foreach (var name in key.GetSubKeyNames().Take(2500))
            {
                yield return $@"{label}\{name}";
            }
        }
    }

    private static IEnumerable<string> SafeEnumerateFiles(string root, int maxFiles)
    {
        var stack = new Stack<string>();
        var seen = 0;
        stack.Push(root);
        while (stack.Count > 0 && seen < maxFiles)
        {
            var current = stack.Pop();
            string[] files;
            try
            {
                files = Directory.GetFiles(current);
            }
            catch
            {
                files = [];
            }

            foreach (var file in files)
            {
                seen++;
                yield return file;
                if (seen >= maxFiles)
                {
                    yield break;
                }
            }

            string[] dirs;
            try
            {
                dirs = Directory.GetDirectories(current);
            }
            catch
            {
                continue;
            }

            foreach (var dir in dirs)
            {
                stack.Push(dir);
            }
        }
    }
}
