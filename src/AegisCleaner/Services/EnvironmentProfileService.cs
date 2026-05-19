using AegisCleaner.Models;

namespace AegisCleaner.Services;

public sealed class EnvironmentProfileService
{
    public IReadOnlyList<EnvironmentProfile> GetProfiles()
    {
        return
        [
            Profile("Gaming Rig", "Protects saves/mods while watching shader, launcher, replay, and crash-log growth.", "High for launcher caches", "Gaming cleanup before launch",
                ["Shader caches", "Launcher caches", "Crash logs", "Overlay conflicts"],
                ["Game saves", "Mods", "Screenshots", "Configs"],
                ["Gaming Cleanup Before Launch", "Storage Recovery Mode"]),
            Profile("Developer Workstation", "Prioritizes build/cache visibility while protecting source and offline dependency caches.", "High for developer caches", "Dry-run reports",
                ["Visual Studio caches", "NuGet", "npm/yarn", "pip", "Docker leftovers", "Temp compile artifacts"],
                ["Source repositories", "Offline package mirrors", "Active build output"],
                ["Developer Environment Cleanup", "Weekly Safe Cleanup"], RiskLevel.Medium),
            Profile("Streaming PC", "Balances gaming/creator caches with background service and startup hygiene.", "Balanced", "Manual before stream",
                ["Launcher caches", "Recording temp", "Overlay conflicts", "Startup impact"],
                ["Scenes", "Recordings", "Profiles", "Plugins"],
                ["Gaming Cleanup Before Launch", "Startup Impact Review"]),
            Profile("Office PC", "Keeps browser, temp, update, and startup hygiene conservative and predictable.", "Balanced", "Weekly safe cleanup",
                ["Browser cache", "Temp files", "Windows logs", "Startup entries"],
                ["Documents", "Downloads", "Sessions", "Passwords"],
                ["Weekly Safe Cleanup", "Browser Cleanup Schedule"]),
            Profile("Low Storage Laptop", "Raises sensitivity for storage growth and archive recommendations.", "High for storage pressure", "Storage recovery first",
                ["Largest folders", "Old installers", "Duplicate clusters", "Inactive apps", "SSD pressure"],
                ["User documents", "Pictures", "Desktop"],
                ["Storage Recovery Mode", "Weekly Safe Cleanup"], RiskLevel.Medium),
            Profile("Content Creation Setup", "Detects large media/cache pressure without touching project assets.", "High for large-file growth", "Analysis only for media",
                ["Large forgotten files", "Creative caches", "Old installers", "Archive candidates"],
                ["Project files", "Media libraries", "Presets", "Plugins"],
                ["Storage Recovery Mode", "Advanced Storage Intelligence"])
        ];
    }

    private static EnvironmentProfile Profile(string name, string purpose, string sensitivity, string automationBias, List<string> priorities, List<string> protectedAreas, List<string> workflows, RiskLevel risk = RiskLevel.Low)
    {
        return new EnvironmentProfile
        {
            Name = name,
            Purpose = purpose,
            MonitoringSensitivity = sensitivity,
            AutomationBias = automationBias,
            CleanupPriorities = priorities,
            ProtectedAreas = protectedAreas,
            RecommendedWorkflows = workflows,
            Risk = risk
        };
    }
}
