using AegisCleaner.Models;
using AegisCleaner.Uninstall;

namespace AegisCleaner.Services;

public sealed class AppLifecycleTrackingService(
    InstalledAppsService installedAppsService,
    InstallationTrackingService installationTrackingService)
{
    public async Task<IReadOnlyList<AppLifecycleEvent>> AnalyzeAsync()
    {
        var events = new List<AppLifecycleEvent>();
        var apps = await installedAppsService.GetInstalledAppsAsync();
        var changes = await installationTrackingService.CompareLatestAsync();

        foreach (var change in changes.Where(change => change.Area != "Baseline"))
        {
            events.Add(new AppLifecycleEvent
            {
                EventType = change.Area switch
                {
                    "Installed app" => "Install event",
                    "Startup entry" => "Startup addition",
                    "Service" => "Service addition",
                    "Scheduled task" => "Scheduled task addition",
                    "Shell extension" => "Shell extension addition",
                    "Registry key" => "Registry addition",
                    _ => "System change"
                },
                AppName = change.Name,
                Detail = change.Detail,
                Evidence = change.Evidence,
                Risk = change.Risk
            });
        }

        foreach (var app in apps.Where(app => app.InstallDate >= DateTime.Today.AddDays(-30)).Take(40))
        {
            events.Add(new AppLifecycleEvent
            {
                Timestamp = app.InstallDate ?? DateTime.Now,
                EventType = "Recent install metadata",
                AppName = app.Name,
                Detail = $"{app.Publisher} {app.Version}".Trim(),
                Evidence = app.InstallLocation,
                Risk = RiskLevel.Low
            });
        }

        foreach (var group in apps.GroupBy(app => $"{app.Name}|{app.Publisher}", StringComparer.OrdinalIgnoreCase).Where(group => group.Select(app => app.Version).Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1))
        {
            events.Add(new AppLifecycleEvent
            {
                EventType = "Version change hint",
                AppName = group.First().Name,
                Detail = "Multiple versions appear in installed-app metadata.",
                Evidence = string.Join(", ", group.Select(app => app.Version).Where(version => !string.IsNullOrWhiteSpace(version)).Distinct()),
                Risk = RiskLevel.Medium
            });
        }

        return events.Count == 0
            ?
            [
                new AppLifecycleEvent
                {
                    EventType = "Baseline",
                    AppName = "No app lifecycle changes detected",
                    Detail = "Capture enhanced snapshots before and after software changes to build lifecycle history.",
                    Evidence = "Installation Tracking",
                    Risk = RiskLevel.Low
                }
            ]
            : events.OrderByDescending(item => item.Timestamp).ThenByDescending(item => item.Risk).Take(160).ToList();
    }
}
