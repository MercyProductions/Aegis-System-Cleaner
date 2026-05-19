using AegisCleaner.Models;
using System.Management;

namespace AegisCleaner.Monitoring;

public sealed class ServicesAnalyzerService
{
    public Task<IReadOnlyList<ServiceFinding>> AnalyzeAsync()
    {
        return Task.Run<IReadOnlyList<ServiceFinding>>(() =>
        {
            var services = new List<ServiceFinding>();
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT Name, DisplayName, State, StartMode, PathName FROM Win32_Service");
                foreach (ManagementObject service in searcher.Get())
                {
                    var startMode = service["StartMode"]?.ToString() ?? "Unknown";
                    var state = service["State"]?.ToString() ?? "Unknown";
                    var path = service["PathName"]?.ToString() ?? string.Empty;
                    var missingPath = LooksLikeMissingServicePath(path);
                    services.Add(new ServiceFinding
                    {
                        Name = service["Name"]?.ToString() ?? "Unknown",
                        DisplayName = service["DisplayName"]?.ToString() ?? "Unknown service",
                        State = state,
                        StartMode = startMode,
                        PathName = path,
                        Risk = missingPath ? RiskLevel.High : RiskLevel.Low,
                        Recommendation = missingPath
                            ? "Service executable appears missing. Review before disabling or cleanup."
                            : startMode == "Auto" && state != "Running"
                                ? "Automatic service is not running. Review dependency and event logs."
                                : "Leave unchanged unless troubleshooting a specific issue."
                    });
                }
            }
            catch
            {
                services.Add(new ServiceFinding
                {
                    Name = "WMI unavailable",
                    DisplayName = "Service inventory could not be read",
                    State = "Unknown",
                    StartMode = "Unknown",
                    Recommendation = "Run as administrator or repair WMI if this persists.",
                    Risk = RiskLevel.Medium
                });
            }

            return services.OrderByDescending(service => service.Risk).ThenBy(service => service.DisplayName).Take(160).ToList();
        });
    }

    private static bool LooksLikeMissingServicePath(string pathName)
    {
        if (string.IsNullOrWhiteSpace(pathName))
        {
            return false;
        }

        var trimmed = pathName.Trim();
        string executable;
        if (trimmed.StartsWith('"'))
        {
            var end = trimmed.IndexOf('"', 1);
            executable = end > 1 ? trimmed[1..end] : string.Empty;
        }
        else
        {
            var exeIndex = trimmed.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
            executable = exeIndex > 0 ? trimmed[..(exeIndex + 4)] : string.Empty;
        }

        return executable.Contains('\\') && !File.Exists(executable);
    }
}
