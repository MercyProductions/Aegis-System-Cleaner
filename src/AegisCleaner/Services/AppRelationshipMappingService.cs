using AegisCleaner.Models;
using AegisCleaner.Uninstall;

namespace AegisCleaner.Services;

public sealed class AppRelationshipMappingService(
    InstalledAppsService installedAppsService,
    AppBloatAnalysisService appBloatAnalysisService)
{
    public async Task<IReadOnlyList<InstalledApp>> GetAppsAsync()
    {
        return await installedAppsService.GetInstalledAppsAsync();
    }

    public async Task<AppRelationshipMap?> BuildMapAsync(InstalledApp? app)
    {
        if (app is null)
        {
            return null;
        }

        var profile = await appBloatAnalysisService.BuildProfileAsync(app);
        var nodes = new List<AppRelationshipNode>();
        AddNodes(nodes, "Process", profile.BackgroundProcesses);
        AddNodes(nodes, "Service", profile.Services, RiskLevel.Medium);
        AddNodes(nodes, "Startup", profile.StartupLinks, RiskLevel.Medium);
        AddNodes(nodes, "Scheduled task", profile.ScheduledTasks, RiskLevel.Medium);
        AddNodes(nodes, "Registry", profile.RegistryEntries, RiskLevel.Medium);
        AddNodes(nodes, "Folder", profile.RelatedFolders);
        AddNodes(nodes, "Cleanup", profile.CleanupRecommendations);

        return new AppRelationshipMap
        {
            App = app,
            Nodes = nodes,
            RelationshipCount = nodes.Count,
            Summary = $"{nodes.Count} relationships mapped for {app.Name}. Use this view to answer what belongs to this application before cleanup or uninstall."
        };
    }

    private static void AddNodes(List<AppRelationshipNode> nodes, string area, IEnumerable<string> values, RiskLevel risk = RiskLevel.Low)
    {
        foreach (var value in values.Take(60))
        {
            nodes.Add(new AppRelationshipNode
            {
                Area = area,
                Name = value.Split(['|', '\\']).LastOrDefault() ?? value,
                Detail = value,
                Evidence = area is "Cleanup" ? "Recommendation generated from app footprint evidence." : "Matched from app name, publisher, install path, or runtime evidence.",
                Risk = risk
            });
        }
    }
}
