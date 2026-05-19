using AegisCleaner.Models;

namespace AegisCleaner.Services;

public sealed class MaintenanceProfileService
{
    public IReadOnlyList<MaintenanceProfile> GetProfiles()
    {
        return
        [
            new MaintenanceProfile
            {
                Name = "Safe Cleanup",
                Purpose = "Routine cleanup for normal users with rollback-friendly categories only.",
                Cadence = "Monthly or when recoverable space exceeds 2 GB",
                ActionGroup = "Safe",
                Risk = RiskLevel.Low,
                IncludedCategories = ["User temporary files", "Browser cache", "Shader cache", "Windows logs", "Thumbnail cache"],
                ExcludedByDefault = ["Installer remnants", "Developer caches", "Downloads", "Desktop", "Documents"],
                Explanation = "Uses only low-risk cache/temp categories and leaves user content untouched."
            },
            new MaintenanceProfile
            {
                Name = "Deep Cleanup",
                Purpose = "Review-heavy cleanup for advanced users after a dry-run manifest.",
                Cadence = "Quarterly",
                ActionGroup = "Advanced",
                Risk = RiskLevel.Medium,
                IncludedCategories = ["Windows temp", "Delivery Optimization cache", "Update leftovers", "Crash dumps"],
                ExcludedByDefault = ["User content folders", "Game saves", "Unknown folders"],
                Explanation = "Adds medium-risk Windows maintenance locations but requires explicit review."
            },
            new MaintenanceProfile
            {
                Name = "Gaming Cleanup",
                Purpose = "Clear rebuildable graphics and launcher caches without touching saves.",
                Cadence = "After driver updates or before major storage recovery",
                ActionGroup = "Default",
                Risk = RiskLevel.Low,
                IncludedCategories = ["Shader cache", "Game launcher caches", "Browser launcher webcache"],
                ExcludedByDefault = ["Game saves", "Screenshots", "Mods", "Config folders"],
                Explanation = "Targets rebuildable caches that often balloon after driver/game updates."
            },
            new MaintenanceProfile
            {
                Name = "Developer Cleanup",
                Purpose = "Review build and package caches that can become very large.",
                Cadence = "Monthly review",
                ActionGroup = "Advanced",
                Risk = RiskLevel.Medium,
                IncludedCategories = ["Developer caches", "Temp build output", "Package manager caches"],
                ExcludedByDefault = ["Source repos", "Workspace folders", "Offline dependency caches"],
                Explanation = "Developer caches are useful; Aegis recommends review instead of automatic deletion."
            },
            new MaintenanceProfile
            {
                Name = "Storage Recovery",
                Purpose = "Find large folders, old installers, duplicates, and archive candidates.",
                Cadence = "When free space drops below 15%",
                ActionGroup = "Default",
                Risk = RiskLevel.Low,
                IncludedCategories = ["Largest folders", "Old installers", "Duplicate finder", "Archives"],
                ExcludedByDefault = ["Auto-delete duplicates", "User documents"],
                Explanation = "Analysis-first profile for reclaiming space through informed manual decisions."
            },
            new MaintenanceProfile
            {
                Name = "Privacy Cleanup",
                Purpose = "Review browser history/cookies/session-sensitive data separately from cache cleanup.",
                Cadence = "User controlled",
                ActionGroup = "Advanced",
                Risk = RiskLevel.Medium,
                IncludedCategories = ["Browser cache", "Temporary web files"],
                ExcludedByDefault = ["Passwords", "Sessions", "Bookmarks", "Autofill", "Cookies unless chosen"],
                Explanation = "Privacy-sensitive data is never bundled into safe default cleanup."
            }
        ];
    }
}
