using AegisCleaner.Data;
using AegisCleaner.Models;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class TrendTrackingService(AppDataStore store)
{
    public async Task<IReadOnlyList<TrendInsight>> AnalyzeAsync()
    {
        var scans = await store.GetScanHistoryAsync();
        var storage = await store.GetStorageTimelineAsync();
        var cleanup = await store.GetCleanupCategoryHistoryAsync();
        var insights = new List<TrendInsight>();

        if (scans.Count >= 2)
        {
            var first = scans.First();
            var last = scans.Last();
            AddDelta(insights, "Startup slowdown", last.StartupImpact - first.StartupImpact, $"{first.StartupImpact} -> {last.StartupImpact}", "Startup impact increased across recorded scans.", "Review startup entries and app relationships.");
            AddDelta(insights, "Software accumulation", last.InstalledApps - first.InstalledApps, $"{first.InstalledApps} -> {last.InstalledApps}", "Installed app count changed across scan history.", "Capture install snapshots around app changes.");
            AddDelta(insights, "Cleanup status", (int)((last.RecoverableBytes - first.RecoverableBytes) / (256L * 1024L * 1024L)), $"{ByteFormatter.Format(first.RecoverableBytes)} -> {ByteFormatter.Format(last.RecoverableBytes)}", "Recoverable cleanup bytes changed across scan history.", "Use Cleanup Intelligence cadence recommendations.");
        }

        if (storage.Count >= 2)
        {
            var first = storage.First();
            var last = storage.Last();
            AddDelta(insights, "Storage growth", (int)((last.DiskUsedBytes - first.DiskUsedBytes) / (1024L * 1024L * 1024L)), $"{ByteFormatter.Format(first.DiskUsedBytes)} -> {ByteFormatter.Format(last.DiskUsedBytes)}", "Disk usage moved across timeline snapshots.", "Open Advanced Storage Intelligence.");
            AddDelta(insights, "Cache growth", (int)((last.CacheBytes - first.CacheBytes) / (256L * 1024L * 1024L)), $"{ByteFormatter.Format(first.CacheBytes)} -> {ByteFormatter.Format(last.CacheBytes)}", "Cache bytes moved across storage timeline snapshots.", "Tune cleanup frequency by category.");
        }

        var recurring = cleanup
            .GroupBy(row => row.Key)
            .Where(group => group.Count() >= 3)
            .Select(group => (Key: group.Key, Latest: group.OrderBy(row => row.Timestamp).Last()))
            .Take(12);
        foreach (var item in recurring)
        {
            insights.Add(new TrendInsight
            {
                Area = "Recurring cleanup category",
                Title = item.Latest.Name,
                Detail = $"{ByteFormatter.Format(item.Latest.Bytes)} latest recoverable size.",
                Evidence = $"Category {item.Key} has at least 3 recorded samples.",
                Recommendation = "Use Cleanup Intelligence to set a category-specific cadence.",
                Risk = item.Latest.Bytes > 2L * 1024L * 1024L * 1024L ? RiskLevel.Medium : RiskLevel.Low
            });
        }

        return insights.Count == 0
            ?
            [
                new TrendInsight
                {
                    Area = "Baseline",
                    Title = "Not enough history yet",
                    Detail = "Run deep scans and capture storage snapshots over time to build long-term trend intelligence.",
                    Evidence = "SQLite history tables are ready.",
                    Recommendation = "Run a deep scan now, then again after normal use.",
                    Risk = RiskLevel.Low
                }
            ]
            : insights.OrderByDescending(item => item.Risk).ThenBy(item => item.Area).ToList();
    }

    private static void AddDelta(List<TrendInsight> insights, string title, int delta, string evidence, string detail, string recommendation)
    {
        if (Math.Abs(delta) == 0)
        {
            return;
        }

        insights.Add(new TrendInsight
        {
            Area = "Long-term trend",
            Title = title,
            Detail = detail,
            Evidence = evidence,
            Recommendation = recommendation,
            Risk = delta > 3 ? RiskLevel.Medium : RiskLevel.Low
        });
    }
}
