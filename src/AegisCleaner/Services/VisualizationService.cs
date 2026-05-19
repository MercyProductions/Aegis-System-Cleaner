using AegisCleaner.Data;
using AegisCleaner.Models;
using AegisCleaner.Monitoring;

namespace AegisCleaner.Services;

public sealed class VisualizationService(
    AppBloatAnalysisService appBloatAnalysisService,
    StartupService startupService,
    AppDataStore store)
{
    public async Task<IReadOnlyList<VisualizationMetric>> BuildAppImpactMetricsAsync()
    {
        var apps = await appBloatAnalysisService.AnalyzeAppsAsync();
        return apps.Take(12)
            .Select(app => new VisualizationMetric
            {
                Name = app.App.Name,
                Value = 100 - app.SoftwareHealthScore,
                Detail = $"Health {app.SoftwareHealthScore}/100, startup {app.StartupEntryCount}, services {app.ServiceCount}, tasks {app.ScheduledTaskCount}"
            })
            .ToList();
    }

    public async Task<IReadOnlyList<VisualizationMetric>> BuildStartupDependencyMetricsAsync()
    {
        var startup = await startupService.AnalyzeAsync();
        return startup.GroupBy(entry => entry.Source)
            .Select(group => new VisualizationMetric
            {
                Name = group.Key,
                Value = group.Count(),
                Detail = $"{group.Count()} entries, {group.Count(entry => entry.Risk >= RiskLevel.Medium)} need review"
            })
            .OrderByDescending(metric => metric.Value)
            .ToList();
    }

    public async Task<IReadOnlyList<VisualizationMetric>> BuildCleanupTimelineMetricsAsync()
    {
        var history = await store.GetCleanupCategoryHistoryAsync(120);
        return history.GroupBy(row => row.Name)
            .Select(group => new VisualizationMetric
            {
                Name = group.Key,
                Value = group.OrderBy(row => row.Timestamp).Last().Bytes / 1024d / 1024d,
                Detail = $"{group.Count()} samples, latest MB shown"
            })
            .OrderByDescending(metric => metric.Value)
            .Take(12)
            .ToList();
    }
}
