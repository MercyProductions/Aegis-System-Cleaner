using AegisCleaner.Models;

namespace AegisCleaner.Services;

public sealed class AdvancedAutomationStudioService
{
    public IReadOnlyList<AutomationStudioRule> GetRules()
    {
        return
        [
            new AutomationStudioRule
            {
                Name = "Low Free Space Recovery",
                IfCondition = "IF free space < 15%",
                ThenActions = ["Analyze large folders", "Recommend cleanup", "Run safe temp cleanup dry-run", "Export storage report"],
                SafetyPolicy = "Safe cleanup only; user content remains analysis-only.",
                Risk = RiskLevel.Medium
            },
            new AutomationStudioRule
            {
                Name = "Post-Uninstall Residual Review",
                IfCondition = "IF uninstall completed",
                ThenActions = ["Run leftover scan", "Scan startup remnants", "Scan registry remnants", "Offer cleanup with backup"],
                SafetyPolicy = "Registry/service/task changes require backup and confirmation.",
                Risk = RiskLevel.Medium
            },
            new AutomationStudioRule
            {
                Name = "Runaway Cache Guard",
                IfCondition = "IF cache category grows > 1 GB since last snapshot",
                ThenActions = ["Show why this keeps coming back", "Run cleanup simulation", "Recommend cadence", "Create dry-run manifest"],
                SafetyPolicy = "Dry-run first; no automatic browser password/session deletion."
            },
            new AutomationStudioRule
            {
                Name = "New Startup Entry Review",
                IfCondition = "IF new startup entry appears",
                ThenActions = ["Map app ownership", "Estimate startup impact", "Recommend disable/delay only if nonessential"],
                SafetyPolicy = "Startup changes are logged and reversible where possible.",
                Risk = RiskLevel.Low
            },
            new AutomationStudioRule
            {
                Name = "Developer Cache Monthly Review",
                IfCondition = "IF environment profile is Developer Workstation",
                ThenActions = ["Analyze NuGet/npm/yarn/pip/Docker", "Protect source repos", "Export developer cleanup report"],
                SafetyPolicy = "Review-only by default for offline dependency caches.",
                Risk = RiskLevel.Medium
            }
        ];
    }
}
