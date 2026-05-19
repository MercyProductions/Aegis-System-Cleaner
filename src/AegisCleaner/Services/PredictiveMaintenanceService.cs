using AegisCleaner.Data;
using AegisCleaner.Models;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class PredictiveMaintenanceService(
    AppDataStore store,
    CleanupIntelligenceService cleanupIntelligenceService,
    StorageAnalysisService storageAnalysisService)
{
    public async Task<IReadOnlyList<PredictiveMaintenanceRecommendation>> ForecastAsync()
    {
        var recommendations = new List<PredictiveMaintenanceRecommendation>();
        var cleanup = await cleanupIntelligenceService.AnalyzeAsync();
        var storage = await store.GetStorageTimelineAsync();
        var scans = await store.GetScanHistoryAsync();
        var duplicates = await storageAnalysisService.FindDuplicatesAsync();

        foreach (var insight in cleanup.Where(item => item.DeltaBytes > 256L * 1024L * 1024L).Take(8))
        {
            var weekly = Math.Max(insight.DeltaBytes, 0);
            recommendations.Add(new PredictiveMaintenanceRecommendation
            {
                Pattern = $"{insight.CategoryName} is growing quickly",
                Forecast = $"{ByteFormatter.Format(weekly * 4)} projected growth over 4 similar scan intervals.",
                Warning = insight.CurrentBytes > 4L * 1024L * 1024L * 1024L ? "Category is already above routine cleanup range." : "Growth is early but visible.",
                PreventativeAction = $"Use {insight.RecommendedFrequency} and check why it returns: {insight.WhyItReturns}",
                Evidence = insight.Evidence,
                Risk = insight.Risk,
                TimeHorizon = "Next 4 scan intervals"
            });
        }

        if (storage.Count >= 2)
        {
            var first = storage.First();
            var latest = storage.Last();
            var delta = latest.DiskUsedBytes - first.DiskUsedBytes;
            if (delta > 0)
            {
                recommendations.Add(new PredictiveMaintenanceRecommendation
                {
                    Pattern = "Storage usage is trending upward",
                    Forecast = $"{ByteFormatter.Format(delta)} growth across {storage.Count} storage snapshots.",
                    Warning = latest.RecoverableBytes > 3L * 1024L * 1024L * 1024L ? "Recoverable space is high enough to schedule a safe preview." : "Watch for large forgotten files and app storage growth.",
                    PreventativeAction = "Run Advanced Storage Intelligence and Storage Recovery workflow before free space drops below 15%.",
                    Evidence = $"{first.Timestamp:g}: {ByteFormatter.Format(first.DiskUsedBytes)} -> {latest.Timestamp:g}: {ByteFormatter.Format(latest.DiskUsedBytes)}",
                    Risk = delta > 8L * 1024L * 1024L * 1024L ? RiskLevel.High : RiskLevel.Medium,
                    TimeHorizon = "Next 30 days"
                });
            }
        }

        if (scans.Count >= 2)
        {
            var first = scans.First();
            var latest = scans.Last();
            if (latest.StartupImpact > first.StartupImpact)
            {
                recommendations.Add(new PredictiveMaintenanceRecommendation
                {
                    Pattern = "Startup impact is rising",
                    Forecast = $"{first.StartupImpact} -> {latest.StartupImpact} startup impact across recorded scans.",
                    Warning = "Startup additions often come from app updates, launchers, cloud sync tools, and partially removed software.",
                    PreventativeAction = "Capture install snapshots before software changes and use App Relationship Mapping before disabling entries.",
                    Evidence = $"{scans.Count} dashboard scan samples in SQLite history.",
                    Risk = latest.StartupImpact - first.StartupImpact > 10 ? RiskLevel.Medium : RiskLevel.Low,
                    TimeHorizon = "Next month"
                });
            }
        }

        var duplicateBytes = duplicates.Sum(group => group.RecoverableBytes);
        if (duplicateBytes > 512L * 1024L * 1024L)
        {
            recommendations.Add(new PredictiveMaintenanceRecommendation
            {
                Pattern = "Duplicate file accumulation",
                Forecast = $"{ByteFormatter.Format(duplicateBytes)} duplicate recoverable candidates visible now.",
                Warning = "Duplicate growth can hide inside downloads, media, installers, and archives.",
                PreventativeAction = "Review duplicate clusters monthly; never auto-delete duplicates.",
                Evidence = $"{duplicates.Count} duplicate clusters matched by size and hash.",
                Risk = RiskLevel.Low,
                TimeHorizon = "Now"
            });
        }

        return recommendations.Count == 0
            ?
            [
                new PredictiveMaintenanceRecommendation
                {
                    Pattern = "No strong predictive risk yet",
                    Forecast = "More scan history will improve forecasts.",
                    Warning = "Prediction quality depends on repeated snapshots.",
                    PreventativeAction = "Run deep scans weekly for a few cycles.",
                    Evidence = "Cleanup, scan, storage, and duplicate histories were checked.",
                    Risk = RiskLevel.Low
                }
            ]
            : recommendations.OrderByDescending(item => item.Risk).ThenBy(item => item.Pattern).ToList();
    }
}
