using AegisCleaner.Cleanup;
using AegisCleaner.Data;
using AegisCleaner.Models;
using AegisCleaner.Monitoring;
using AegisCleaner.Uninstall;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class DeviceStateEngineService(
    InstalledAppsService installedAppsService,
    StartupService startupService,
    ServicesAnalyzerService servicesAnalyzerService,
    CleanupScanService cleanupScanService,
    LeftoverScannerService leftoverScannerService,
    StorageTimelineService storageTimelineService,
    DeviceHygieneScoringService scoringService,
    AppDataStore store)
{
    public async Task<DeviceStateSnapshot> BuildAsync()
    {
        var apps = await installedAppsService.GetInstalledAppsAsync();
        var startup = await startupService.AnalyzeAsync();
        var services = await servicesAnalyzerService.AnalyzeAsync();
        var cleanup = await cleanupScanService.ScanAsync();
        var leftovers = await leftoverScannerService.ScanGlobalLeftoversAsync();
        var timeline = await storageTimelineService.LoadAsync();
        var score = await scoringService.ScoreAsync();
        var actions = await store.GetRecentActionsAsync(120);
        var cleanupHistory = await store.GetCleanupCategoryHistoryAsync(300);
        var latestStorage = timeline.LastOrDefault();
        var previousStorage = timeline.Count > 1 ? timeline[^2] : null;
        var storageUsed = latestStorage?.DiskUsedBytes ?? DriveInfo.GetDrives().Where(drive => drive.IsReady).Sum(drive => drive.TotalSize - drive.AvailableFreeSpace);
        var cacheGrowth = latestStorage is not null && previousStorage is not null
            ? latestStorage.CacheBytes - previousStorage.CacheBytes
            : cleanup.Where(category => category.CategoryKey.Contains("cache", StringComparison.OrdinalIgnoreCase)).Sum(category => category.RecoverableBytes);
        var clutter = cleanup.Sum(category => category.RecoverableBytes);
        var riskyServices = services.Count(service => service.Risk >= RiskLevel.Medium);
        var riskyStartup = startup.Count(entry => entry.Risk >= RiskLevel.Medium);

        return new DeviceStateSnapshot
        {
            InstalledSoftwareCount = apps.Count,
            StartupEntryCount = startup.Count,
            ServiceCount = services.Count,
            RiskyServiceCount = riskyServices,
            StorageUsedBytes = storageUsed,
            CacheGrowthBytes = cacheGrowth,
            SystemClutterBytes = clutter,
            LeftoverCount = leftovers.Count,
            MaintenanceHistoryCount = actions.Count,
            CleanupTrendSamples = cleanupHistory.Count,
            OverallMaintenanceScore = score.Overall,
            EvolutionSummary = $"Device model: {apps.Count} apps, {startup.Count} startup entries, {services.Count} services, {ByteFormatter.Format(clutter)} clutter, score {score.Overall}/100.",
            Factors =
            [
                Factor("Software", $"{apps.Count} installed apps", $"{apps.Count(app => app.InstallDate > DateTime.Today.AddDays(-30))} installs appear recent.", apps.Count > 120 ? "Accumulating" : "Stable", apps.Count > 150 ? RiskLevel.Medium : RiskLevel.Low),
                Factor("Startup", $"{startup.Count} startup entries", $"{riskyStartup} entries need review.", riskyStartup > 0 ? "Increasing friction" : "Stable", riskyStartup > 2 ? RiskLevel.High : riskyStartup > 0 ? RiskLevel.Medium : RiskLevel.Low),
                Factor("Services", $"{services.Count} services", $"{riskyServices} service findings need review.", riskyServices > 0 ? "Needs review" : "Stable", riskyServices > 2 ? RiskLevel.Medium : RiskLevel.Low),
                Factor("Storage", ByteFormatter.Format(storageUsed), latestStorage is null ? "No timeline snapshot yet." : $"Latest recoverable: {ByteFormatter.Format(latestStorage.RecoverableBytes)}.", cacheGrowth > 512L * 1024L * 1024L ? "Growing" : "Stable", cacheGrowth > 1024L * 1024L * 1024L ? RiskLevel.Medium : RiskLevel.Low),
                Factor("Leftovers", $"{leftovers.Count} residual findings", "Global leftover scan is conservative and review-first.", leftovers.Count > 20 ? "Accumulating" : "Stable", leftovers.Count > 40 ? RiskLevel.Medium : RiskLevel.Low),
                Factor("Maintenance history", $"{actions.Count} recent actions", $"{cleanupHistory.Count} cleanup category samples.", "Tracked", RiskLevel.Low)
            ]
        };
    }

    private static DeviceStateFactor Factor(string area, string state, string evidence, string direction, RiskLevel risk)
    {
        return new DeviceStateFactor { Area = area, State = state, Evidence = evidence, Direction = direction, Risk = risk };
    }
}
