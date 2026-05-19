using AegisCleaner.Data;
using AegisCleaner.Models;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class AdaptiveCleanupIntelligenceService(AppDataStore store, CleanupIntelligenceService cleanupIntelligenceService)
{
    public async Task<IReadOnlyList<AdaptiveCleanupInsight>> LearnAsync()
    {
        var actions = await store.GetRecentActionsAsync(160);
        var history = await store.GetCleanupCategoryHistoryAsync(500);
        var growth = await cleanupIntelligenceService.AnalyzeAsync();
        var insights = new List<AdaptiveCleanupInsight>();
        var cleanupRuns = actions.Count(action => action.Area == "Cleanup" && action.Action.Contains("Cleanup", StringComparison.OrdinalIgnoreCase));

        foreach (var category in growth.Take(14))
        {
            var samples = history.Where(item => item.Key.Equals(category.CategoryKey, StringComparison.OrdinalIgnoreCase)).ToList();
            var ignored = samples.Count >= 3 && category.CurrentBytes > 1024L * 1024L * 1024L && cleanupRuns == 0;
            insights.Add(new AdaptiveCleanupInsight
            {
                Category = category.CategoryName,
                LearnedBehavior = ignored
                    ? "Category appears repeatedly but has not been cleaned in recent local history."
                    : category.DeltaBytes > 0
                        ? "Category is growing between snapshots."
                        : "Category is stable or shrinking.",
                AdaptedRecommendation = ignored
                    ? "Offer dry-run report first and avoid automatic selection if the user keeps ignoring it."
                    : category.ActionGroup == "Safe"
                        ? "Keep in safe preview cadence."
                        : "Keep as review-only with evidence.",
                Evidence = $"{samples.Count} samples, {ByteFormatter.Format(category.CurrentBytes)} current, {ByteFormatter.Format(category.DeltaBytes)} delta.",
                SuggestedCadence = category.RecommendedFrequency,
                Risk = category.Risk
            });
        }

        return insights.Count == 0
            ?
            [
                new AdaptiveCleanupInsight
                {
                    Category = "Baseline",
                    LearnedBehavior = "Not enough cleanup history yet.",
                    AdaptedRecommendation = "Run safe cleanup previews over time so Aegis can learn category behavior.",
                    Evidence = "cleanup_category_history",
                    Risk = RiskLevel.Low
                }
            ]
            : insights.OrderByDescending(item => item.Risk).ThenBy(item => item.Category).ToList();
    }
}
