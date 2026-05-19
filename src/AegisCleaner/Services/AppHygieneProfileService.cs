using AegisCleaner.Models;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class AppHygieneProfileService(AppBloatAnalysisService appBloatAnalysisService)
{
    public async Task<IReadOnlyList<AppHygieneProfile>> BuildAsync()
    {
        var profiles = await appBloatAnalysisService.AnalyzeAppsAsync();
        return profiles.Select(profile =>
            {
                var storageScore = Math.Clamp(100 - (int)(profile.DiskUsageBytes / (512L * 1024L * 1024L)), 0, 100);
                var startupScore = Math.Clamp(100 - profile.StartupEntryCount * 18, 0, 100);
                var backgroundScore = Math.Clamp(100 - profile.ServiceCount * 10 - profile.BackgroundProcessCount * 8 - profile.ScheduledTaskCount * 6, 0, 100);
                var cleanupImpactScore = Math.Clamp(100 - profile.CleanupRecommendations.Count * 8, 0, 100);
                var leftoverScore = Math.Clamp(100 - profile.LeftoverRiskScore, 0, 100);
                return new AppHygieneProfile
                {
                    AppName = profile.App.Name,
                    Publisher = profile.App.Publisher,
                    StorageScore = storageScore,
                    StartupScore = startupScore,
                    BackgroundActivityScore = backgroundScore,
                    CleanupImpactScore = cleanupImpactScore,
                    LeftoverRiskScore = leftoverScore,
                    OverallScore = (storageScore + startupScore + backgroundScore + cleanupImpactScore + leftoverScore) / 5,
                    DiskUsageBytes = profile.DiskUsageBytes,
                    Recommendation = profile.Recommendation,
                    Evidence = $"{ByteFormatter.Format(profile.DiskUsageBytes)}, startup {profile.StartupEntryCount}, services {profile.ServiceCount}, tasks {profile.ScheduledTaskCount}, leftover risk {profile.LeftoverRiskScore}/100"
                };
            })
            .OrderBy(item => item.OverallScore)
            .ThenByDescending(item => item.DiskUsageBytes)
            .ToList();
    }
}
