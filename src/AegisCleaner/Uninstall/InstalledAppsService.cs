using AegisCleaner.Models;
using Microsoft.Win32;

namespace AegisCleaner.Uninstall;

public sealed class InstalledAppsService
{
    private static readonly string[] UninstallRoots =
    [
        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
        @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
    ];

    public Task<IReadOnlyList<InstalledApp>> GetInstalledAppsAsync()
    {
        return Task.Run<IReadOnlyList<InstalledApp>>(() =>
        {
            var apps = new Dictionary<string, InstalledApp>(StringComparer.OrdinalIgnoreCase);
            foreach (var hive in new[] { Registry.LocalMachine, Registry.CurrentUser })
            {
                foreach (var root in UninstallRoots)
                {
                    using var key = hive.OpenSubKey(root);
                    if (key is null)
                    {
                        continue;
                    }

                    foreach (var subKeyName in key.GetSubKeyNames())
                    {
                        using var appKey = key.OpenSubKey(subKeyName);
                        var name = appKey?.GetValue("DisplayName")?.ToString();
                        if (string.IsNullOrWhiteSpace(name))
                        {
                            continue;
                        }

                        var uninstall = appKey?.GetValue("UninstallString")?.ToString() ?? string.Empty;
                        var quiet = appKey?.GetValue("QuietUninstallString")?.ToString() ?? string.Empty;
                        var publisher = appKey?.GetValue("Publisher")?.ToString() ?? "Unknown publisher";
                        var version = appKey?.GetValue("DisplayVersion")?.ToString() ?? string.Empty;
                        var location = appKey?.GetValue("InstallLocation")?.ToString() ?? string.Empty;
                        var estimatedSize = TryLong(appKey?.GetValue("EstimatedSize")) * 1024;
                        var installDate = ParseInstallDate(appKey?.GetValue("InstallDate")?.ToString());

                        apps.TryAdd($"{name}|{publisher}|{version}", new InstalledApp
                        {
                            Name = name.Trim(),
                            Publisher = publisher.Trim(),
                            Version = version.Trim(),
                            InstallLocation = location.Trim(),
                            UninstallCommand = string.IsNullOrWhiteSpace(quiet) ? uninstall.Trim() : quiet.Trim(),
                            InstallDate = installDate,
                            EstimatedSizeBytes = estimatedSize,
                            IsMsi = uninstall.Contains("msiexec", StringComparison.OrdinalIgnoreCase) || subKeyName.StartsWith('{'),
                            IsStoreApp = false
                        });
                    }
                }
            }

            return apps.Values.OrderBy(app => app.Name).ToList();
        });
    }

    private static long TryLong(object? value)
    {
        return value switch
        {
            int i => i,
            long l => l,
            string s when long.TryParse(s, out var parsed) => parsed,
            _ => 0
        };
    }

    private static DateTime? ParseInstallDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length != 8)
        {
            return null;
        }

        return DateTime.TryParseExact(value, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out var date)
            ? date
            : null;
    }
}
