using AegisCleaner.Cleanup;
using AegisCleaner.Models;
using AegisCleaner.Monitoring;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class RealTimeHygieneMonitoringService(
    StartupService startupService,
    CleanupScanService cleanupScanService,
    StorageAnalysisService storageAnalysisService,
    SmartWatcherService smartWatcherService)
{
    public async Task<IReadOnlyList<RealTimeHygieneSignal>> ScanAsync()
    {
        var signals = new List<RealTimeHygieneSignal>();
        var startup = await startupService.AnalyzeAsync();
        var cleanup = await cleanupScanService.ScanAsync();
        var oldInstallers = await storageAnalysisService.FindOldInstallersAsync();
        var duplicates = await storageAnalysisService.FindDuplicatesAsync();
        var watcher = await smartWatcherService.ScanAsync();

        signals.AddRange(startup.Where(entry => entry.Risk >= RiskLevel.Medium).Take(15).Select(entry => new RealTimeHygieneSignal
        {
            WatchArea = "Startup",
            Signal = entry.Name,
            Detail = entry.Recommendation,
            Evidence = $"{entry.Source} | {entry.Command}",
            SuggestedResponse = "Map app ownership before disabling",
            Risk = entry.Risk
        }));

        signals.AddRange(cleanup.Where(category => category.RecoverableBytes > 1024L * 1024L * 1024L).Take(12).Select(category => new RealTimeHygieneSignal
        {
            WatchArea = "Runaway cache/temp growth",
            Signal = category.Name,
            Detail = $"{ByteFormatter.Format(category.RecoverableBytes)} in {category.FileCount} files.",
            Evidence = category.Explanation,
            SuggestedResponse = "Run cleanup simulation and dry-run preview",
            Risk = category.Risk
        }));

        if (oldInstallers.Count > 0)
        {
            signals.Add(new RealTimeHygieneSignal
            {
                WatchArea = "Installer remnants",
                Signal = "Old installers detected",
                Detail = $"{oldInstallers.Count} old installer files found.",
                Evidence = ByteFormatter.Format(oldInstallers.Sum(item => item.Bytes)),
                SuggestedResponse = "Review installers before archive/removal",
                Risk = RiskLevel.Medium
            });
        }

        if (duplicates.Count > 0)
        {
            signals.Add(new RealTimeHygieneSignal
            {
                WatchArea = "Duplicate accumulation",
                Signal = "Duplicate clusters detected",
                Detail = $"{duplicates.Count} clusters found.",
                Evidence = ByteFormatter.Format(duplicates.Sum(group => group.RecoverableBytes)),
                SuggestedResponse = "Manual duplicate review only",
                Risk = RiskLevel.Low
            });
        }

        signals.AddRange(watcher.Where(signal => signal.Risk >= RiskLevel.Medium).Take(12).Select(signal => new RealTimeHygieneSignal
        {
            WatchArea = signal.SignalType,
            Signal = signal.Title,
            Detail = signal.Detail,
            Evidence = signal.Evidence,
            SuggestedResponse = "Open Smart Watcher evidence",
            Risk = signal.Risk
        }));

        return signals.Count == 0
            ?
            [
                new RealTimeHygieneSignal
                {
                    WatchArea = "Baseline",
                    Signal = "No urgent live hygiene signals",
                    Detail = "No high-risk startup entries, runaway cache categories, installer remnants, or duplicate accumulation crossed thresholds.",
                    Evidence = "Startup, cleanup, storage, duplicate, and watcher scans completed.",
                    SuggestedResponse = "Keep monitoring",
                    Risk = RiskLevel.Low
                }
            ]
            : signals.OrderByDescending(signal => signal.Risk).ThenBy(signal => signal.WatchArea).ToList();
    }
}
