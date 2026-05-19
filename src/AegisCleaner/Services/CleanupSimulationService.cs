using AegisCleaner.Cleanup;
using AegisCleaner.Models;
using AegisCleaner.Monitoring;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class CleanupSimulationService(
    CleanupScanService cleanupScanService,
    StartupService startupService,
    ServicesAnalyzerService servicesAnalyzerService,
    AppBloatAnalysisService appBloatAnalysisService)
{
    public async Task<CleanupSimulationResult> SimulateAsync()
    {
        var categories = await cleanupScanService.ScanAsync();
        var startup = await startupService.AnalyzeAsync();
        var services = await servicesAnalyzerService.AnalyzeAsync();
        var apps = await appBloatAnalysisService.AnalyzeAppsAsync();
        var safeBytes = categories.Where(category => category.Safety == CleanupSafety.SafeDefault).Sum(category => category.RecoverableBytes);
        var reviewBytes = categories.Where(category => category.Safety == CleanupSafety.ReviewRecommended).Sum(category => category.RecoverableBytes);
        var startupBefore = Math.Clamp(startup.Count + startup.Count(entry => entry.Risk >= RiskLevel.Medium) * 3, 0, 100);
        var startupAfter = Math.Max(0, startupBefore - Math.Min(22, startup.Count(entry => entry.Risk >= RiskLevel.Medium) * 4));
        var loadBefore = Math.Clamp(services.Count(service => service.StartMode.Equals("Auto", StringComparison.OrdinalIgnoreCase)) + apps.Sum(app => app.BackgroundProcessCount), 0, 100);
        var loadAfter = Math.Max(0, loadBefore - Math.Min(18, services.Count(service => service.Risk >= RiskLevel.Medium) * 2 + apps.Count(app => app.SoftwareHealthScore < 55)));

        return new CleanupSimulationResult
        {
            CurrentRecoverableBytes = safeBytes + reviewBytes,
            EstimatedRecoveredBytes = safeBytes + reviewBytes / 2,
            StartupImpactBefore = startupBefore,
            StartupImpactAfter = startupAfter,
            BackgroundLoadBefore = loadBefore,
            BackgroundLoadAfter = loadAfter,
            Summary = $"Before -> After preview: {ByteFormatter.Format(safeBytes + reviewBytes / 2)} estimated recoverable with safe/default review categories.",
            RiskSummary = "Simulation does not delete anything. Manual-only categories, user content, downloads, desktops, documents, saves, passwords, and sessions remain excluded.",
            Items =
            [
                new SimulationImpactItem
                {
                    Area = "Recovered space",
                    Before = ByteFormatter.Format(safeBytes + reviewBytes),
                    After = ByteFormatter.Format(Math.Max(0, reviewBytes / 2)),
                    Evidence = $"{categories.Count} cleanup categories scanned; safe categories count fully, review categories count at 50%.",
                    Risk = RiskLevel.Low
                },
                new SimulationImpactItem
                {
                    Area = "Startup impact",
                    Before = startupBefore.ToString(),
                    After = startupAfter.ToString(),
                    Evidence = $"{startup.Count} startup entries; {startup.Count(entry => entry.Risk >= RiskLevel.Medium)} require review.",
                    Risk = RiskLevel.Medium
                },
                new SimulationImpactItem
                {
                    Area = "Background load",
                    Before = loadBefore.ToString(),
                    After = loadAfter.ToString(),
                    Evidence = $"{services.Count} services analyzed; {apps.Count(app => app.SoftwareHealthScore < 55)} low-health apps found.",
                    Risk = RiskLevel.Medium
                }
            ]
        };
    }
}
