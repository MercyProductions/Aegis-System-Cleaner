using AegisCleaner.Models;

namespace AegisCleaner.Services;

public sealed class ModuleCatalogService
{
    public IReadOnlyList<ModuleTableRow> CreateRows(string moduleTitle)
    {
        return moduleTitle switch
        {
            "Registry Hygiene" =>
            [
                Row("Invalid uninstall references", "Conservative detection of uninstall commands that point to missing executables.", "Preview", "Medium", RiskLevel.Medium),
                Row("Dead startup references", "Registry Run entries with missing targets are highlighted for manual removal.", "Preview", "High", RiskLevel.High),
                Row("Shell and context handlers", "Context menu handlers are inventoried before any cleanup recommendation is made.", "Guarded", "Medium", RiskLevel.Medium)
            ],
            "Browser Cleanup" =>
            [
                Row("Chrome cache", "Cache folders only. Passwords, sessions, bookmarks, and profiles are excluded.", "Ready", "Low"),
                Row("Edge cache", "Temporary web cache cleanup with session-safe defaults.", "Ready", "Low"),
                Row("Firefox cache", "Profile cache2 folders only; cookies/history require explicit selection.", "Ready", "Low"),
                Row("Brave cache", "Chromium cache data without profile secret stores.", "Ready", "Low")
            ],
            "Gaming Optimization" =>
            [
                Row("Competitive profile", "Pause maintenance, prefer high-performance power plan, and suppress noncritical notifications.", "Profile", "Low"),
                Row("Balanced profile", "Protect thermals and battery while clearing shader and launcher caches on demand.", "Profile", "Low"),
                Row("Streaming profile", "Detect overlay conflicts and preserve capture tools.", "Profile", "Medium", RiskLevel.Medium),
                Row("Low-end PC profile", "Suggest optional background apps to close; no forced termination.", "Profile", "Medium", RiskLevel.Medium)
            ],
            "Automation" =>
            [
                Row("Scheduled cleanup", "Dry-run first, safe-default categories only, with exclusions honored.", "Designed", "Low"),
                Row("Idle-time maintenance", "Runs preview scans while idle; cleanup requires policy approval.", "Designed", "Low"),
                Row("Cleanup reminders", "Local reminders based on cache growth and last cleanup date.", "Ready", "Low")
            ],
            "Settings" =>
            [
                Row("Exclusions", "Protect custom folders, game libraries, and development workspaces.", "Ready", "Low"),
                Row("Rollback vault", "Configure retention and review moved files before final deletion.", "Ready", "Low"),
                Row("Privacy", "Local-only history; no cloud telemetry is required.", "Ready", "Low")
            ],
            _ =>
            [
                Row("Safety gate", "All destructive operations are previewed, explained, and logged.", "Ready", "Low"),
                Row("Rollback log", "Risky changes create a reversible audit trail where possible.", "Ready", "Low"),
                Row("Recommendation engine", "Signals are categorized without inflated or fear-based issue counts.", "Ready", "Low")
            ]
        };
    }

    private static ModuleTableRow Row(string name, string detail, string status, string impact, RiskLevel risk = RiskLevel.Low)
    {
        return new ModuleTableRow
        {
            Name = name,
            Detail = detail,
            Status = status,
            Impact = impact,
            Risk = risk
        };
    }
}
