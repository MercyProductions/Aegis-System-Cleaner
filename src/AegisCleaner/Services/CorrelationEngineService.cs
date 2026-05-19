using AegisCleaner.Models;
using AegisCleaner.Monitoring;
using AegisCleaner.Uninstall;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class CorrelationEngineService(
    CleanupIntelligenceService cleanupIntelligenceService,
    AppBloatAnalysisService appBloatAnalysisService,
    StorageTimelineService storageTimelineService,
    StartupService startupService,
    ServicesAnalyzerService servicesAnalyzerService,
    LeftoverScannerService leftoverScannerService,
    InstallMonitoringService installMonitoringService)
{
    public async Task<IReadOnlyList<CorrelationFinding>> AnalyzeAsync()
    {
        var cleanup = await cleanupIntelligenceService.AnalyzeAsync();
        var apps = await appBloatAnalysisService.AnalyzeAppsAsync();
        var timeline = await storageTimelineService.LoadAsync();
        var startup = await startupService.AnalyzeAsync();
        var services = await servicesAnalyzerService.AnalyzeAsync();
        var leftovers = await leftoverScannerService.ScanGlobalLeftoversAsync();
        var newApps = await installMonitoringService.DetectNewAppsSinceLastSnapshotAsync();
        var findings = new List<CorrelationFinding>();

        var cacheGrowth = cleanup.Where(item => item.DeltaBytes > 512L * 1024L * 1024L).ToList();
        var lowHealthApps = apps.Where(app => app.SoftwareHealthScore < 55).Take(8).ToList();
        if (cacheGrowth.Count > 0 && lowHealthApps.Count > 0)
        {
            findings.Add(new CorrelationFinding
            {
                Area = "Software and cache growth",
                Title = "App footprint and cache growth are moving together",
                RootCause = "Large or background-heavy applications are likely contributing to recurring cache and disk pressure.",
                Evidence = $"{cacheGrowth.Count} cleanup categories grew; {lowHealthApps.Count} apps scored below 55 health.",
                CleanupChain = "Review app profile -> inspect related folders -> run dry-run cleanup -> remove only reviewed leftovers.",
                ImpactAnalysis = $"Potential recoverable space: {ByteFormatter.Format(cacheGrowth.Sum(item => Math.Max(0, item.DeltaBytes)))} since the previous cleanup intelligence snapshot.",
                Recommendation = "Start with the lowest-health app profile and use Show Evidence before disabling startup/services or cleaning remnants.",
                ActionGroup = "Default",
                RollbackAvailability = "Cleanup moves are rollback-vaulted; startup/service edits require backup first",
                Risk = RiskLevel.Medium
            });
        }

        var startupRisk = startup.Count(entry => entry.Risk >= RiskLevel.Medium);
        var backgroundServices = services.Count(service => service.StartMode.Equals("Auto", StringComparison.OrdinalIgnoreCase) && !service.State.Equals("Running", StringComparison.OrdinalIgnoreCase));
        if (startupRisk > 0 || backgroundServices > 3)
        {
            findings.Add(new CorrelationFinding
            {
                Area = "Startup and background load",
                Title = "Startup hygiene is linked to background service noise",
                RootCause = "Autorun entries and automatic services can accumulate from app installs and partially removed software.",
                Evidence = $"{startupRisk} risky startup entries and {backgroundServices} automatic-but-not-running services found.",
                CleanupChain = "Export startup impact report -> map app relationships -> disable only known nonessential entries -> track rollback.",
                ImpactAnalysis = $"Estimated startup impact can improve by {Math.Min(24, startupRisk * 4 + backgroundServices)} points after review.",
                Recommendation = "Use App Relationship Mapping to verify ownership before changing autoruns or services.",
                ActionGroup = "Advanced",
                RollbackAvailability = "Startup/service changes should be tracked before edit",
                Risk = startupRisk > 2 ? RiskLevel.High : RiskLevel.Medium
            });
        }

        var latest = timeline.LastOrDefault();
        var previous = timeline.Count > 1 ? timeline[^2] : null;
        if (latest is not null && previous is not null && latest.DiskUsedBytes - previous.DiskUsedBytes > 1024L * 1024L * 1024L)
        {
            findings.Add(new CorrelationFinding
            {
                Area = "Storage timeline",
                Title = "Disk usage spike detected",
                RootCause = "Recent storage growth exceeded normal scan-to-scan movement.",
                Evidence = $"Disk grew by {ByteFormatter.Format(latest.DiskUsedBytes - previous.DiskUsedBytes)} between {previous.Timestamp:g} and {latest.Timestamp:g}.",
                CleanupChain = "Open Storage Timeline -> inspect largest folders -> check old installers/developer caches -> run simulation.",
                ImpactAnalysis = $"Current recoverable estimate: {ByteFormatter.Format(latest.RecoverableBytes)}.",
                Recommendation = "Use Advanced Storage Intelligence before deleting anything; user content remains analysis-only.",
                ActionGroup = "Safe",
                RollbackAvailability = "Storage analysis is review-only",
                Risk = RiskLevel.Medium
            });
        }

        if (newApps.Count > 0 && (startupRisk > 0 || cleanup.Any(item => item.CurrentBytes > 2L * 1024L * 1024L * 1024L)))
        {
            findings.Add(new CorrelationFinding
            {
                Area = "Install tracking",
                Title = "New software may explain new hygiene pressure",
                RootCause = "Recent install snapshots changed while startup or cache pressure is present.",
                Evidence = $"{newApps.Count} new apps detected since previous install snapshot.",
                CleanupChain = "Capture enhanced install snapshot -> map new app ownership -> monitor caches/startup -> use deep uninstall profile if needed.",
                ImpactAnalysis = "This improves future uninstall accuracy by preserving app/service/task/startup evidence.",
                Recommendation = "Capture a fresh installation tracking snapshot after major software changes.",
                ActionGroup = "Safe",
                RollbackAvailability = "Snapshot evidence supports rollback and leftover prevention",
                Risk = RiskLevel.Low
            });
        }

        var repeatedLeftovers = leftovers.GroupBy(item => item.Category).Where(group => group.Count() >= 3).ToList();
        if (repeatedLeftovers.Count > 0)
        {
            findings.Add(new CorrelationFinding
            {
                Area = "Residual intelligence",
                Title = "Repeated leftover patterns detected",
                RootCause = "Uninstall residue appears in multiple categories, which often means incomplete app removal or stale uninstall metadata.",
                Evidence = string.Join("; ", repeatedLeftovers.Select(group => $"{group.Key}: {group.Count()}")),
                CleanupChain = "Review residual category -> back up registry/service/task item -> remove only explained, reversible entries.",
                ImpactAnalysis = $"{leftovers.Count} global residual findings are available for review.",
                Recommendation = "Prioritize invalid uninstall references and broken startup links before touching registry remnants.",
                ActionGroup = "Advanced",
                RollbackAvailability = "Registry/service/task changes require backup before removal",
                Risk = RiskLevel.Medium
            });
        }

        if (findings.Count == 0)
        {
            findings.Add(new CorrelationFinding
            {
                Area = "Baseline",
                Title = "No strong cross-system correlation detected",
                RootCause = "Current signals do not point to a single dominant cause.",
                Evidence = "Cleanup, startup, app bloat, storage timeline, install snapshots, and leftovers were checked.",
                CleanupChain = "Continue trend tracking -> capture install snapshots -> use safe cleanup profile.",
                ImpactAnalysis = "Maintenance posture appears stable.",
                Recommendation = "Keep weekly safe previews enabled and capture install snapshots around major software changes.",
                Risk = RiskLevel.Low
            });
        }

        return findings.OrderByDescending(item => item.Risk).ThenBy(item => item.Area).ToList();
    }
}
