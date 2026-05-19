using AegisCleaner.Models;
using AegisCleaner.Uninstall;

namespace AegisCleaner.Services;

public sealed class DeepDependencyMappingService(
    InstalledAppsService installedAppsService,
    AppRelationshipMappingService relationshipMappingService)
{
    public async Task<IReadOnlyList<InstalledApp>> GetAppsAsync()
    {
        return await installedAppsService.GetInstalledAppsAsync();
    }

    public async Task<DependencyMap?> BuildAsync(InstalledApp? app)
    {
        if (app is null)
        {
            return null;
        }

        var relationship = await relationshipMappingService.BuildMapAsync(app);
        if (relationship is null)
        {
            return null;
        }

        var nodes = relationship.Nodes.Select(node => new DependencyNode
        {
            NodeType = node.Area,
            Name = node.Name,
            Detail = node.Detail,
            Risk = node.Risk
        }).ToList();

        foreach (var runtime in GuessRuntimeDependencies(app))
        {
            nodes.Add(new DependencyNode { NodeType = "Runtime", Name = runtime, Detail = "Runtime dependency hint from app metadata.", Risk = RiskLevel.Medium });
        }

        foreach (var driver in relationship.Nodes.Where(node => node.Detail.Contains(@"\drivers\", StringComparison.OrdinalIgnoreCase)).Take(20))
        {
            nodes.Add(new DependencyNode { NodeType = "Driver", Name = driver.Name, Detail = driver.Detail, Risk = RiskLevel.High });
        }

        var edges = nodes.Select(node => new DependencyEdge
        {
            Source = app.Name,
            Target = node.Name,
            Relationship = $"owns or depends on {node.NodeType}"
        }).ToList();

        return new DependencyMap
        {
            Subject = app.Name,
            Nodes = nodes,
            Edges = edges,
            Summary = $"{nodes.Count} dependency nodes mapped. Use for complete removal, diagnostics, and impact analysis before changing services, drivers, tasks, or runtimes."
        };
    }

    private static IEnumerable<string> GuessRuntimeDependencies(InstalledApp app)
    {
        var text = $"{app.Name} {app.Publisher} {app.InstallLocation}";
        if (text.Contains("Visual Studio", StringComparison.OrdinalIgnoreCase) || text.Contains(".NET", StringComparison.OrdinalIgnoreCase))
        {
            yield return ".NET Desktop Runtime / SDK";
        }

        if (text.Contains("Node", StringComparison.OrdinalIgnoreCase) || text.Contains("npm", StringComparison.OrdinalIgnoreCase))
        {
            yield return "Node.js runtime";
        }

        if (text.Contains("Python", StringComparison.OrdinalIgnoreCase))
        {
            yield return "Python runtime";
        }

        if (text.Contains("Game", StringComparison.OrdinalIgnoreCase) || text.Contains("Steam", StringComparison.OrdinalIgnoreCase))
        {
            yield return "Graphics driver and shader cache";
        }
    }
}
