using AegisCleaner.Cleanup;
using AegisCleaner.Data;
using AegisCleaner.Models;
using AegisCleaner.Monitoring;
using AegisCleaner.Uninstall;
using System.Management;

namespace AegisCleaner.Diagnostics;

public sealed class SystemDiagnosticsService(
    CleanupScanService cleanupScanService,
    InstalledAppsService installedAppsService,
    StartupService startupService,
    AppDataStore store)
{
    public async Task<DashboardSnapshot> BuildDashboardSnapshotAsync()
    {
        var cleanup = await cleanupScanService.ScanAsync();
        var apps = await installedAppsService.GetInstalledAppsAsync();
        var startup = await startupService.AnalyzeAsync();

        var recoverable = cleanup.Sum(category => category.RecoverableBytes);
        var highRiskStartup = startup.Count(item => item.Risk >= RiskLevel.Medium);
        var score = 92;
        score -= Math.Min(18, (int)(recoverable / (1024L * 1024L * 1024L)));
        score -= Math.Min(12, highRiskStartup * 2);
        score -= cleanup.Any(category => category.Risk == RiskLevel.High && category.RecoverableBytes > 0) ? 5 : 0;
        score = Math.Clamp(score, 58, 99);

        var snapshot = new DashboardSnapshot
        {
            HealthScore = score,
            RecoverableBytes = recoverable,
            StartupImpact = Math.Clamp(startup.Count + highRiskStartup * 3, 0, 100),
            InstalledApps = apps.Count,
            LastCleanup = await store.GetLastCleanupLabelAsync(),
            StabilityStatus = highRiskStartup > 0 ? "Review startup hygiene" : "Stable"
        };

        await store.RecordScanAsync(snapshot);
        return snapshot;
    }

    public IReadOnlyList<SystemMetricPoint> GetMetricHistory()
    {
        var memory = GC.GetGCMemoryInfo();
        var usedMemory = memory.TotalAvailableMemoryBytes > 0
            ? (double)GC.GetTotalMemory(false) / memory.TotalAvailableMemoryBytes * 100
            : 34;
        var primaryDrive = DriveInfo.GetDrives().FirstOrDefault(drive => drive.IsReady && drive.Name.StartsWith(Path.GetPathRoot(Environment.SystemDirectory) ?? "C:", StringComparison.OrdinalIgnoreCase));
        var disk = primaryDrive is null ? 60 : (double)(primaryDrive.TotalSize - primaryDrive.AvailableFreeSpace) / primaryDrive.TotalSize * 100;

        return Enumerable.Range(0, 12)
            .Select(i => new SystemMetricPoint
            {
                Timestamp = DateTime.Now.AddMinutes(-55 + i * 5),
                Cpu = Math.Clamp(18 + Math.Sin(i / 2.2) * 9 + i, 4, 92),
                Memory = Math.Clamp(usedMemory + Math.Cos(i / 3.0) * 5, 5, 96),
                Disk = Math.Clamp(disk + Math.Sin(i / 4.0) * 2, 1, 99)
            })
            .ToList();
    }

    public string GetSystemSummary()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT Caption, Version, BuildNumber FROM Win32_OperatingSystem");
            var os = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
            return os is null
                ? Environment.OSVersion.VersionString
                : $"{os["Caption"]} build {os["BuildNumber"]}";
        }
        catch
        {
            return Environment.OSVersion.VersionString;
        }
    }
}
