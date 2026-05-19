using AegisCleaner.Models;

namespace AegisCleaner.Services;

public sealed class AutomationWorkflowService
{
    public IReadOnlyList<AutomationWorkflow> GetWorkflows()
    {
        return
        [
            new AutomationWorkflow
            {
                Name = "Weekly Safe Cleanup",
                Trigger = "Weekly, idle-time preferred",
                Mode = "Dry-run first, user confirmation before cleanup",
                ActionGroup = "Safe",
                DryRunFirst = true,
                IncludedActions = ["User temp", "Browser cache", "Shader cache", "Windows logs", "Thumbnail cache"],
                Exclusions = ["Downloads", "Desktop", "Documents", "Passwords", "Sessions", "Game saves"],
                Explanation = "Routine hygiene workflow for normal users with rollback-friendly categories only."
            },
            new AutomationWorkflow
            {
                Name = "Gaming Cleanup Before Launch",
                Trigger = "Manual or before gaming session",
                Mode = "Preview launcher/shader caches",
                ActionGroup = "Default",
                DryRunFirst = true,
                IncludedActions = ["Shader cache", "Launcher web caches", "Crash logs"],
                Exclusions = ["Saves", "Mods", "Screenshots", "Configs", "Active downloads"],
                Explanation = "Prepares rebuildable cache cleanup without touching game state.",
                Risk = RiskLevel.Low
            },
            new AutomationWorkflow
            {
                Name = "Storage Recovery Mode",
                Trigger = "When free space drops below 15%",
                Mode = "Analysis and report generation",
                ActionGroup = "Default",
                DryRunFirst = true,
                IncludedActions = ["Largest folders", "Old installers", "Duplicate clusters", "Inactive apps", "Archive candidates"],
                Exclusions = ["Automatic duplicate deletion", "User content deletion"],
                Explanation = "Storage recovery is analysis-first because user data decisions need human confirmation.",
                Risk = RiskLevel.Medium
            },
            new AutomationWorkflow
            {
                Name = "Browser Cleanup Schedule",
                Trigger = "Weekly or privacy-controlled manual run",
                Mode = "Cache-only default",
                ActionGroup = "Safe",
                DryRunFirst = true,
                IncludedActions = ["Browser cache", "Temporary web files", "GPU cache"],
                Exclusions = ["Passwords", "Sessions", "Bookmarks", "Autofill", "Cookies unless selected"],
                Explanation = "Keeps browser bloat visible while protecting session and credential data."
            },
            new AutomationWorkflow
            {
                Name = "Developer Environment Cleanup",
                Trigger = "Monthly review or before disk recovery",
                Mode = "Review-only by default",
                ActionGroup = "Advanced",
                DryRunFirst = true,
                IncludedActions = ["Visual Studio caches", "NuGet", "npm/yarn", "pip", "Docker leftovers", "build temp"],
                Exclusions = ["Source repositories", "offline dependency caches", "active build output"],
                Explanation = "Developer caches can be valuable, so this workflow favors reports and dry-runs.",
                Risk = RiskLevel.Medium
            }
        ];
    }
}
