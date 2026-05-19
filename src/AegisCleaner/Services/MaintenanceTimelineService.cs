using AegisCleaner.Data;
using AegisCleaner.Models;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class MaintenanceTimelineService(AppDataStore store, AppLifecycleTrackingService lifecycleTrackingService)
{
    public async Task<IReadOnlyList<MaintenanceTimelineEvent>> BuildAsync()
    {
        var timeline = new List<MaintenanceTimelineEvent>();
        var actions = await store.GetRecentActionsAsync(120);
        var storage = await store.GetStorageTimelineAsync(80);
        var scans = await store.GetScanHistoryAsync(80);
        var lifecycle = await lifecycleTrackingService.AnalyzeAsync();

        timeline.AddRange(actions.Select(action => new MaintenanceTimelineEvent
        {
            Timestamp = action.Timestamp,
            EventType = action.Area,
            Title = action.Action,
            Detail = action.Detail,
            Evidence = action.Reversible ? "Reversible/logged" : "Logged",
            Risk = RiskLevel.Low
        }));

        timeline.AddRange(storage.Select(point => new MaintenanceTimelineEvent
        {
            Timestamp = point.Timestamp,
            EventType = "Storage snapshot",
            Title = "Storage state captured",
            Detail = $"Used {ByteFormatter.Format(point.DiskUsedBytes)}, cache {ByteFormatter.Format(point.CacheBytes)}, recoverable {ByteFormatter.Format(point.RecoverableBytes)}",
            Evidence = "storage_timeline",
            Risk = point.CacheBytes > 3L * 1024L * 1024L * 1024L ? RiskLevel.Medium : RiskLevel.Low
        }));

        timeline.AddRange(scans.Select(scan => new MaintenanceTimelineEvent
        {
            Timestamp = scan.Timestamp,
            EventType = "Device scan",
            Title = $"Health score {scan.HealthScore}/100",
            Detail = $"Startup {scan.StartupImpact}, apps {scan.InstalledApps}, recoverable {ByteFormatter.Format(scan.RecoverableBytes)}",
            Evidence = scan.StabilityStatus,
            Risk = scan.HealthScore < 70 ? RiskLevel.Medium : RiskLevel.Low
        }));

        timeline.AddRange(lifecycle.Select(item => new MaintenanceTimelineEvent
        {
            Timestamp = item.Timestamp,
            EventType = item.EventType,
            Title = item.AppName,
            Detail = item.Detail,
            Evidence = item.Evidence,
            Risk = item.Risk
        }));

        return timeline.OrderByDescending(item => item.Timestamp).Take(220).ToList();
    }
}
