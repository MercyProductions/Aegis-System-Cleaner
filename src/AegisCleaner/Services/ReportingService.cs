using System.Text;
using AegisCleaner.Models;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class ReportingService
{
    private readonly string _reportRoot = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Aegis System Cleaner",
        "Reports");

    public async Task<ReportExportResult> ExportCleanupReportAsync(IEnumerable<CleanupCategory> categories, string executionSummary)
    {
        var path = CreatePath("cleanup-report");
        var builder = Header("Cleanup Report");
        builder.AppendLine(executionSummary).AppendLine();
        foreach (var category in categories)
        {
            builder.AppendLine($"## {category.Name}");
            builder.AppendLine($"- Risk: {category.Risk}");
            builder.AppendLine($"- Safety: {category.Safety}");
            builder.AppendLine($"- Validated: {category.IsPathValidated}");
            builder.AppendLine($"- Recoverable: {ByteFormatter.Format(category.RecoverableBytes)}");
            builder.AppendLine($"- Files: {category.FileCount}");
            builder.AppendLine($"- Explanation: {category.Explanation}");
            builder.AppendLine("- Preview:");
            foreach (var file in category.PreviewFiles.Take(50))
            {
                builder.AppendLine($"  - {ByteFormatter.Format(file.Bytes)} | {file.Path}");
            }

            builder.AppendLine();
        }

        await WriteReportAsync(path, builder);
        return new ReportExportResult { ReportPath = path, Summary = $"Cleanup report exported to {path}" };
    }

    public async Task<ReportExportResult> ExportUninstallReportAsync(InstalledApp? app, IEnumerable<LeftoverFinding> findings, string plan)
    {
        var path = CreatePath("uninstall-report");
        var builder = Header("Uninstall Intelligence Report");
        if (app is not null)
        {
            builder.AppendLine($"App: {app.Name}");
            builder.AppendLine($"Publisher: {app.Publisher}");
            builder.AppendLine($"Version: {app.Version}");
            builder.AppendLine($"Install location: {app.InstallLocation}");
            builder.AppendLine($"Uninstall command: {app.UninstallCommand}");
        }

        builder.AppendLine().AppendLine("## Plan").AppendLine(plan).AppendLine();
        builder.AppendLine("## Leftover Findings");
        foreach (var finding in findings)
        {
            builder.AppendLine($"- [{finding.Risk}] {finding.Category}: {finding.Location}");
            builder.AppendLine($"  {finding.Explanation}");
        }

        await WriteReportAsync(path, builder);
        return new ReportExportResult { ReportPath = path, Summary = $"Uninstall report exported to {path}" };
    }

    public async Task<ReportExportResult> ExportStorageReportAsync(
        IEnumerable<FolderSizeItem> folders,
        IEnumerable<StorageItem> largeFiles,
        IEnumerable<DuplicateGroup> duplicates,
        IEnumerable<StorageItem> installers,
        IEnumerable<FolderSizeItem> launcherCaches)
    {
        var path = CreatePath("storage-report");
        var builder = Header("Storage Intelligence Report");
        builder.AppendLine("## Largest Folders");
        foreach (var folder in folders.Take(80))
        {
            builder.AppendLine($"- {ByteFormatter.Format(folder.Bytes)} | {folder.Path}");
        }

        builder.AppendLine().AppendLine("## Large Files");
        foreach (var file in largeFiles.Take(80))
        {
            builder.AppendLine($"- {ByteFormatter.Format(file.Bytes)} | {file.Path}");
        }

        builder.AppendLine().AppendLine("## Duplicate Groups");
        foreach (var group in duplicates.Take(40))
        {
            builder.AppendLine($"- {ByteFormatter.Format(group.RecoverableBytes)} recoverable | {group.Files.Count} files | {group.Fingerprint}");
            foreach (var file in group.Files.Take(8))
            {
                builder.AppendLine($"  - {file.Path}");
            }
        }

        builder.AppendLine().AppendLine("## Old Installers");
        foreach (var installer in installers.Take(80))
        {
            builder.AppendLine($"- {ByteFormatter.Format(installer.Bytes)} | {installer.LastWriteTime:d} | {installer.Path}");
        }

        builder.AppendLine().AppendLine("## Game Launcher Caches");
        foreach (var cache in launcherCaches)
        {
            builder.AppendLine($"- {ByteFormatter.Format(cache.Bytes)} | {cache.Path}");
        }

        await WriteReportAsync(path, builder);
        return new ReportExportResult { ReportPath = path, Summary = $"Storage report exported to {path}" };
    }

    public async Task<ReportExportResult> ExportStorageGrowthReportAsync(IEnumerable<StorageTimelinePoint> points)
    {
        var path = CreatePath("storage-growth-report");
        var rows = points.ToList();
        var builder = Header("Storage Growth Report");
        builder.AppendLine("## Timeline");
        foreach (var point in rows)
        {
            builder.AppendLine($"- {point.Timestamp:g} | disk {ByteFormatter.Format(point.DiskUsedBytes)} | recoverable {ByteFormatter.Format(point.RecoverableBytes)} | cache {ByteFormatter.Format(point.CacheBytes)} | largest folder {ByteFormatter.Format(point.LargestFolderBytes)} | cleanup moved {ByteFormatter.Format(point.CleanupMovedBytes)}");
        }

        if (rows.Count >= 2)
        {
            var first = rows.First();
            var latest = rows.Last();
            builder.AppendLine().AppendLine("## Change Summary");
            builder.AppendLine($"- Disk usage change: {ByteFormatter.Format(latest.DiskUsedBytes - first.DiskUsedBytes)}");
            builder.AppendLine($"- Recoverable cleanup change: {ByteFormatter.Format(latest.RecoverableBytes - first.RecoverableBytes)}");
            builder.AppendLine($"- Cache change: {ByteFormatter.Format(latest.CacheBytes - first.CacheBytes)}");
            builder.AppendLine($"- Largest folder change: {ByteFormatter.Format(latest.LargestFolderBytes - first.LargestFolderBytes)}");
        }

        await WriteReportAsync(path, builder);
        return new ReportExportResult { ReportPath = path, Summary = $"Storage growth report exported to {path}" };
    }

    public async Task<ReportExportResult> ExportAppBloatReportAsync(IEnumerable<AppBloatProfile> profiles)
    {
        var path = CreatePath("app-bloat-report");
        var builder = Header("App Bloat Report");
        foreach (var profile in profiles.Take(120))
        {
            builder.AppendLine($"## {profile.App.Name}");
            builder.AppendLine($"- Publisher: {profile.App.Publisher}");
            builder.AppendLine($"- Version: {profile.App.Version}");
            builder.AppendLine($"- Install date: {profile.App.InstallDate?.ToString("d") ?? "Unknown"}");
            builder.AppendLine($"- Last used estimate: {profile.LastUsedEstimate?.ToString("g") ?? "Unknown"}");
            builder.AppendLine($"- Disk usage: {ByteFormatter.Format(profile.DiskUsageBytes)}");
            builder.AppendLine($"- Startup entries: {profile.StartupEntryCount}");
            builder.AppendLine($"- Services: {profile.ServiceCount}");
            builder.AppendLine($"- Scheduled tasks: {profile.ScheduledTaskCount}");
            builder.AppendLine($"- Background processes: {profile.BackgroundProcessCount}");
            builder.AppendLine($"- Crash hints: {profile.CrashEvidenceCount}");
            builder.AppendLine($"- Update status: {profile.UpdateStatus}");
            builder.AppendLine($"- Leftover risk score: {profile.LeftoverRiskScore}/100");
            builder.AppendLine($"- Software health score: {profile.SoftwareHealthScore}/100");
            builder.AppendLine($"- Recommendation: {profile.Recommendation}");
            builder.AppendLine("- Evidence:");
            foreach (var evidence in profile.Evidence)
            {
                builder.AppendLine($"  - [{evidence.ActionGroup}/{evidence.Risk}] {evidence.Area}: {evidence.Detail}");
                if (!string.IsNullOrWhiteSpace(evidence.PathOrCommand))
                {
                    builder.AppendLine($"    {evidence.PathOrCommand.Replace(Environment.NewLine, " | ")}");
                }
            }

            builder.AppendLine("- Cleanup recommendations:");
            foreach (var recommendation in profile.CleanupRecommendations)
            {
                builder.AppendLine($"  - {recommendation}");
            }

            builder.AppendLine();
        }

        await WriteReportAsync(path, builder);
        return new ReportExportResult { ReportPath = path, Summary = $"App bloat report exported to {path}" };
    }

    public async Task<ReportExportResult> ExportStartupImpactReportAsync(IEnumerable<StartupEntry> entries)
    {
        var path = CreatePath("startup-impact-report");
        var builder = Header("Startup Impact Report");
        foreach (var entry in entries)
        {
            builder.AppendLine($"- [{entry.Risk}] {entry.Name} | {entry.Source}");
            builder.AppendLine($"  Command: {entry.Command}");
            builder.AppendLine($"  Recommendation: {entry.Recommendation}");
        }

        await WriteReportAsync(path, builder);
        return new ReportExportResult { ReportPath = path, Summary = $"Startup impact report exported to {path}" };
    }

    public async Task<ReportExportResult> ExportWatcherReportAsync(IEnumerable<WatcherSignal> signals)
    {
        var path = CreatePath("smart-watcher-report");
        var builder = Header("Smart Watcher Report");
        foreach (var signal in signals)
        {
            builder.AppendLine($"## {signal.Title}");
            builder.AppendLine($"- Time: {signal.Timestamp:g}");
            builder.AppendLine($"- Type: {signal.SignalType}");
            builder.AppendLine($"- Risk: {signal.Risk}");
            builder.AppendLine($"- Action group: {signal.ActionGroup}");
            builder.AppendLine($"- Rollback: {signal.RollbackAvailability}");
            builder.AppendLine($"- Detail: {signal.Detail}");
            builder.AppendLine($"- Evidence: {signal.Evidence}");
            builder.AppendLine();
        }

        await WriteReportAsync(path, builder);
        return new ReportExportResult { ReportPath = path, Summary = $"Smart Watcher report exported to {path}" };
    }

    private string CreatePath(string prefix)
    {
        Directory.CreateDirectory(_reportRoot);
        return Path.Combine(_reportRoot, $"{prefix}-{DateTime.Now:yyyyMMdd-HHmmss}.md");
    }

    private static StringBuilder Header(string title)
    {
        var builder = new StringBuilder();
        builder.AppendLine($"# Aegis System Cleaner {title}");
        builder.AppendLine();
        builder.AppendLine($"Generated: {DateTime.Now:F}");
        builder.AppendLine();
        return builder;
    }

    private static Task WriteReportAsync(string path, StringBuilder builder)
    {
        return File.WriteAllTextAsync(path, builder.ToString());
    }
}
