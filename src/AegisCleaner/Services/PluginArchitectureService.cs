using AegisCleaner.Models;

namespace AegisCleaner.Services;

public sealed class PluginArchitectureService
{
    public IReadOnlyList<PluginDescriptor> GetPlugins()
    {
        return
        [
            Plugin("Steam Cleanup Pack", "Game launchers", "Steam shader/web cache analysis, workshop download residue, crash-log review"),
            Plugin("Epic Launcher Pack", "Game launchers", "Epic webcache, launcher logs, stale download temp analysis"),
            Plugin("Browser Hygiene Pack", "Browsers", "Chrome, Edge, Firefox, Brave cache families with password/session protection"),
            Plugin("Developer Cache Pack", "Developer environments", "Visual Studio, NuGet, npm/yarn, pip, Docker, build folder analysis", RiskLevel.Medium),
            Plugin("Creative Suite Pack", "Creative software", "Media cache, previews, temp renders, plugin residue analysis", RiskLevel.Medium),
            Plugin("Runtime Cleanup Pack", "Runtime cleanup packs", ".NET, Java, Python, VC++ runtime dependency-aware review", RiskLevel.Medium),
            Plugin("Storage Analyzer Pack", "Storage analyzers", "Archive candidates, duplicate clusters, SSD pressure, inactive app storage")
        ];
    }

    private static PluginDescriptor Plugin(string name, string category, string capability, RiskLevel risk = RiskLevel.Low)
    {
        return new PluginDescriptor
        {
            Name = name,
            Category = category,
            Capability = capability,
            Risk = risk,
            Status = "Built-in manifest",
            IsolationPolicy = "Plugins declare scan roots and must return preview candidates before actions are enabled."
        };
    }
}
