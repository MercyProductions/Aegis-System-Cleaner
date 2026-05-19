using AegisCleaner.Cleanup;
using AegisCleaner.Models;
using AegisCleaner.Monitoring;
using AegisCleaner.Uninstall;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class DeviceHygieneScoringService(
    CleanupScanService cleanupScanService,
    StartupService startupService,
    ServicesAnalyzerService servicesAnalyzerService,
    AppBloatAnalysisService appBloatAnalysisService,
    LeftoverScannerService leftoverScannerService,
    StorageTimelineService storageTimelineService)
{
    public async Task<DeviceHygieneScore> ScoreAsync()
    {
        var cleanup = await cleanupScanService.ScanAsync();
        var startup = await startupService.AnalyzeAsync();
        var services = await servicesAnalyzerService.AnalyzeAsync();
        var apps = await appBloatAnalysisService.AnalyzeAppsAsync();
        var leftovers = await leftoverScannerService.ScanGlobalLeftoversAsync();
        var timeline = await storageTimelineService.LoadAsync();

        var recoverable = cleanup.Sum(category => category.RecoverableBytes);
        var highStartup = startup.Count(entry => entry.Risk >= RiskLevel.Medium);
        var serviceNoise = services.Count(service => service.Risk >= RiskLevel.Medium);
        var lowHealthApps = apps.Count(app => app.SoftwareHealthScore < 55);
        var browserBytes = cleanup.Where(category => category.CategoryKey.Contains("browser", StringComparison.OrdinalIgnoreCase)).Sum(category => category.RecoverableBytes);
        var cacheBytes = cleanup.Where(category => category.CategoryKey.Contains("cache", StringComparison.OrdinalIgnoreCase) || category.CategoryKey.Contains("temp", StringComparison.OrdinalIgnoreCase)).Sum(category => category.RecoverableBytes);
        var latest = timeline.LastOrDefault();

        var storageHealth = ClampScore(100 - (int)(recoverable / (1024L * 1024L * 1024L)) * 4 - (latest?.DiskUsedBytes > 0 ? 0 : 3));
        var startupEfficiency = ClampScore(100 - startup.Count * 2 - highStartup * 8);
        var softwareHygiene = ClampScore(100 - leftovers.Count / 2 - lowHealthApps * 4);
        var backgroundLoad = ClampScore(100 - serviceNoise * 5 - apps.Sum(app => app.BackgroundProcessCount) * 2);
        var cleanupStatus = ClampScore(100 - cleanup.Count(category => category.RecoverableBytes > 1024L * 1024L * 1024L) * 8);
        var appBloat = ClampScore(apps.Count == 0 ? 100 : (int)apps.Average(app => app.SoftwareHealthScore));
        var privacyHygiene = ClampScore(100 - (int)(browserBytes / (512L * 1024L * 1024L)) * 6);
        var overall = ClampScore((storageHealth + startupEfficiency + softwareHygiene + backgroundLoad + cleanupStatus + appBloat + privacyHygiene) / 7);

        var recommendations = new List<Recommendation>();
        AddRecommendation(recommendations, storageHealth, "Storage Health", $"{ByteFormatter.Format(recoverable)} recoverable space is currently visible.", "Open Storage Intelligence");
        AddRecommendation(recommendations, startupEfficiency, "Startup Efficiency", $"{startup.Count} startup entries, {highStartup} requiring review.", "Open Startup Manager");
        AddRecommendation(recommendations, softwareHygiene, "Software Hygiene", $"{leftovers.Count} residual findings and {lowHealthApps} low-health app profiles.", "Open Residual Intelligence");
        AddRecommendation(recommendations, backgroundLoad, "Background Load", $"{serviceNoise} service findings and app background process hints detected.", "Open App Relationships");
        AddRecommendation(recommendations, privacyHygiene, "Privacy Hygiene", $"{ByteFormatter.Format(browserBytes)} browser cache data detected; passwords/sessions remain protected.", "Open Browser Cleanup");
        if (cacheBytes > 2L * 1024L * 1024L * 1024L)
        {
            recommendations.Add(new Recommendation
            {
                Title = "Cache pressure is above routine range",
                Detail = $"{ByteFormatter.Format(cacheBytes)} in temp/cache-like categories. Run cleanup simulation before action.",
                Risk = RiskLevel.Medium,
                Action = "Simulate cleanup"
            });
        }

        return new DeviceHygieneScore
        {
            StorageHealth = storageHealth,
            StartupEfficiency = startupEfficiency,
            SoftwareHygiene = softwareHygiene,
            BackgroundLoad = backgroundLoad,
            CleanupStatus = cleanupStatus,
            AppBloat = appBloat,
            PrivacyHygiene = privacyHygiene,
            Overall = overall,
            Summary = $"Overall Device Maintenance Score: {overall}/100. Scores are evidence-based and avoid fake issue counts.",
            Recommendations = recommendations
        };
    }

    private static int ClampScore(int score)
    {
        return Math.Clamp(score, 0, 100);
    }

    private static void AddRecommendation(List<Recommendation> recommendations, int score, string title, string detail, string action)
    {
        if (score >= 75)
        {
            return;
        }

        recommendations.Add(new Recommendation
        {
            Title = title,
            Detail = detail,
            Risk = score < 50 ? RiskLevel.Medium : RiskLevel.Low,
            Action = action
        });
    }
}
