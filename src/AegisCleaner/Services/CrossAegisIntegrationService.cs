using AegisCleaner.Models;

namespace AegisCleaner.Services;

public sealed class CrossAegisIntegrationService
{
    public IReadOnlyList<CrossAegisIntegrationStatus> GetStatuses()
    {
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Aegis System Cleaner");
        return
        [
            Integration("Smart PC Optimizer", "Device hygiene scores, startup efficiency, background load", Path.Combine(root, "aegis-cleaner.db")),
            Integration("Automatic Troubleshooter", "Repair history, residual intelligence, dependency maps", Path.Combine(root, "Reports")),
            Integration("Monitoring Platform", "Storage timeline, cleanup trends, real-time hygiene signals", Path.Combine(root, "InstallSnapshots")),
            Integration("Future Diagnostics Tools", "Maintenance timeline, app lifecycle events, cross-module insights", root),
            Integration("Aegis Shared Intelligence", "Health history, maintenance insights, cleanup analytics", Path.Combine(root, "aegis-cleaner.db"))
        ];
    }

    private static CrossAegisIntegrationStatus Integration(string module, string sharedData, string point)
    {
        return new CrossAegisIntegrationStatus
        {
            Module = module,
            SharedData = sharedData,
            IntegrationPoint = point,
            Status = Directory.Exists(point) || File.Exists(point) ? "Connected" : "Ready when companion module exists",
            Risk = RiskLevel.Low
        };
    }
}
