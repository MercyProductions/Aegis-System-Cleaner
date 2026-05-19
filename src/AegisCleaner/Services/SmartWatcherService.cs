using AegisCleaner.Models;
using AegisCleaner.Monitoring;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class SmartWatcherService(
    InstallMonitoringService installMonitoringService,
    StartupService startupService,
    CleanupIntelligenceService cleanupIntelligenceService)
{
    public async Task<IReadOnlyList<WatcherSignal>> ScanAsync()
    {
        var signals = new List<WatcherSignal>();

        foreach (var app in await installMonitoringService.DetectNewAppsSinceLastSnapshotAsync())
        {
            signals.Add(new WatcherSignal
            {
                SignalType = "New app",
                Title = "New installed software detected",
                Detail = app,
                Evidence = "Detected by comparing the latest install-monitor snapshots.",
                ActionGroup = "Safe",
                RollbackAvailability = "Snapshot-only evidence; uninstall changes still require review",
                Risk = RiskLevel.Low
            });
        }

        var startupEntries = await startupService.AnalyzeAsync();
        foreach (var entry in startupEntries.Where(entry => entry.Risk >= RiskLevel.Medium).Take(10))
        {
            signals.Add(new WatcherSignal
            {
                SignalType = "Startup",
                Title = $"Startup entry needs review: {entry.Name}",
                Detail = entry.Recommendation,
                Evidence = $"{entry.Source} | {entry.Command}",
                ActionGroup = "Default",
                RollbackAvailability = "Startup changes can be recorded before disable/removal",
                Risk = entry.Risk
            });
        }

        foreach (var path in RecentStartupShortcuts().Take(10))
        {
            signals.Add(new WatcherSignal
            {
                SignalType = "Startup",
                Title = "Recently added startup shortcut",
                Detail = Path.GetFileName(path),
                Evidence = $"{path} | modified {File.GetLastWriteTime(path):g}",
                ActionGroup = "Safe",
                RollbackAvailability = "Review-only",
                Risk = RiskLevel.Low
            });
        }

        foreach (var path in RecentScheduledTasks().Take(12))
        {
            signals.Add(new WatcherSignal
            {
                SignalType = "Scheduled task",
                Title = "Recently changed scheduled task",
                Detail = Path.GetFileName(path),
                Evidence = $"{path} | modified {File.GetLastWriteTime(path):g}",
                ActionGroup = "Default",
                RollbackAvailability = "Task changes should be backed up before editing",
                Risk = RiskLevel.Medium
            });
        }

        foreach (var insight in await cleanupIntelligenceService.AnalyzeAsync())
        {
            var significantGrowth = insight.DeltaBytes > 512L * 1024L * 1024L;
            var significantSize = insight.CurrentBytes > 2L * 1024L * 1024L * 1024L;
            if (!significantGrowth && !significantSize)
            {
                continue;
            }

            signals.Add(new WatcherSignal
            {
                SignalType = "Cache growth",
                Title = $"{insight.CategoryName} growth pattern",
                Detail = $"{insight.RecommendedFrequency}: {insight.WhyItReturns}",
                Evidence = insight.Evidence,
                ActionGroup = insight.ActionGroup,
                RollbackAvailability = insight.RollbackAvailability,
                Risk = insight.Risk
            });
        }

        if (signals.Count == 0)
        {
            signals.Add(new WatcherSignal
            {
                SignalType = "Baseline",
                Title = "No urgent watcher signals",
                Detail = "No new apps, high-risk startup entries, recent scheduled tasks, or major cache growth were detected.",
                Evidence = "Smart Watcher used install snapshots, startup inventory, scheduled task timestamps, and cleanup growth history.",
                ActionGroup = "Safe",
                RollbackAvailability = "Review-only",
                Risk = RiskLevel.Low
            });
        }

        return signals
            .OrderByDescending(signal => signal.Risk)
            .ThenByDescending(signal => signal.Timestamp)
            .ToList();
    }

    private static IEnumerable<string> RecentStartupShortcuts()
    {
        var roots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.Startup),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup)
        }.Where(Directory.Exists);

        foreach (var root in roots)
        {
            string[] files;
            try
            {
                files = Directory.GetFiles(root);
            }
            catch
            {
                continue;
            }

            foreach (var file in files.Where(IsRecentlyChanged))
            {
                yield return file;
            }
        }
    }

    private static IEnumerable<string> RecentScheduledTasks()
    {
        var taskRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "Tasks");
        if (!Directory.Exists(taskRoot))
        {
            yield break;
        }

        foreach (var file in SafeEnumerateFiles(taskRoot, 2000).Where(IsRecentlyChanged))
        {
            yield return file;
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

    private static bool IsRecentlyChanged(string path)
    {
        try
        {
            return File.GetLastWriteTime(path) >= DateTime.Now.AddDays(-14);
        }
        catch
        {
            return false;
        }
    }
}
