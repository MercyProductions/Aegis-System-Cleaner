using AegisCleaner.Models;
using AegisCleaner.Uninstall;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class AdvancedStorageIntelligenceService(
    StorageAnalysisService storageAnalysisService,
    AppBloatAnalysisService appBloatAnalysisService)
{
    public async Task<IReadOnlyList<AdvancedStorageInsight>> AnalyzeAsync()
    {
        var insights = new List<AdvancedStorageInsight>();
        var largeFiles = await storageAnalysisService.FindLargeFilesAsync();
        var duplicates = await storageAnalysisService.FindDuplicatesAsync();
        var oldInstallers = await storageAnalysisService.FindOldInstallersAsync();
        var launcherCaches = await storageAnalysisService.FindGameLauncherCachesAsync();
        var folders = await storageAnalysisService.FindLargestFoldersAsync();
        var apps = await appBloatAnalysisService.AnalyzeAppsAsync();

        insights.AddRange(largeFiles.Where(file => file.LastWriteTime < DateTime.Now.AddDays(-180)).Take(50).Select(file => new AdvancedStorageInsight
        {
            Category = "Large forgotten file",
            Name = file.Name,
            Path = file.Path,
            Bytes = file.Bytes,
            LastWriteTime = file.LastWriteTime,
            Explanation = "Large file has not changed recently. User content is review-only.",
            Recommendation = "Archive, move, or keep after manual review.",
            Risk = RiskLevel.Low
        }));

        insights.AddRange(oldInstallers.Take(50).Select(file => new AdvancedStorageInsight
        {
            Category = "Old installer",
            Name = file.Name,
            Path = file.Path,
            Bytes = file.Bytes,
            LastWriteTime = file.LastWriteTime,
            Explanation = "Installer appears old and may be recoverable if no longer needed.",
            Recommendation = "Verify installer is not needed for repair/offline reinstall before deletion.",
            Risk = RiskLevel.Medium
        }));

        insights.AddRange(duplicates.Take(30).Select(group => new AdvancedStorageInsight
        {
            Category = "Duplicate cluster",
            Name = $"{group.Files.Count} matching files",
            Path = string.Join(Environment.NewLine, group.Files.Take(4).Select(file => file.Path)),
            Bytes = group.RecoverableBytes,
            LastWriteTime = group.Files.Max(file => file.LastWriteTime),
            Explanation = "Files match by size and hash. Aegis never auto-deletes duplicates.",
            Recommendation = "Keep canonical/newest copy after preview.",
            Risk = RiskLevel.Low
        }));

        insights.AddRange(launcherCaches.Select(cache => new AdvancedStorageInsight
        {
            Category = "Game cache analysis",
            Name = cache.Name,
            Path = cache.Path,
            Bytes = cache.Bytes,
            Explanation = "Known launcher cache; may include rebuildable web/download cache.",
            Recommendation = "Clean only when launcher is closed and downloads are complete.",
            Risk = RiskLevel.Low
        }));

        insights.AddRange(folders.Where(folder => folder.Bytes > 2L * 1024L * 1024L * 1024L).Take(25).Select(folder => new AdvancedStorageInsight
        {
            Category = "Archive recommendation",
            Name = folder.Name,
            Path = folder.Path,
            Bytes = folder.Bytes,
            Explanation = "Large folder may be a candidate for archive/offline move.",
            Recommendation = PathSafety.IsUserContentPath(folder.Path) ? "User content: analyze only." : "Review folder contents before cleanup.",
            Risk = RiskLevel.Low
        }));

        insights.AddRange(apps.Where(app => app.LastUsedEstimate < DateTime.Now.AddDays(-180) && app.DiskUsageBytes > 1024L * 1024L * 1024L).Take(30).Select(app => new AdvancedStorageInsight
        {
            Category = "Inactive app",
            Name = app.App.Name,
            Path = app.App.InstallLocation,
            Bytes = app.DiskUsageBytes,
            LastWriteTime = app.LastUsedEstimate,
            Explanation = "App footprint is large and last-used estimate is old.",
            Recommendation = "Open deep app profile before uninstalling.",
            Risk = RiskLevel.Medium
        }));

        insights.AddRange(GetDeveloperCacheHints());
        insights.AddRange(GetSsdAwareness());

        return insights.OrderByDescending(item => item.Bytes).ThenBy(item => item.Category).Take(180).ToList();
    }

    public IReadOnlyList<AdvancedStorageInsight> GetDeveloperCacheHints()
    {
        var user = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var paths = new[]
        {
            ("Visual Studio cache", Path.Combine(local, "Microsoft", "VisualStudio")),
            ("NuGet cache", Path.Combine(user, ".nuget", "packages")),
            ("npm cache", Path.Combine(roaming, "npm-cache")),
            ("Yarn cache", Path.Combine(local, "Yarn", "Cache")),
            ("pip cache", Path.Combine(local, "pip", "Cache")),
            ("Docker leftovers", Path.Combine(local, "Docker")),
            ("Temp compile artifacts", Path.Combine(local, "Temp"))
        };

        return paths.Where(item => Directory.Exists(item.Item2)).Select(item => FolderInsight("Developer cache cleanup", item.Item1, item.Item2, "Developer caches can be useful for offline/repeat builds.", "Review with Developer Cleanup profile; do not remove source repositories.")).ToList();
    }

    public IReadOnlyList<AdvancedStorageInsight> GetGamingCacheHints()
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
        var user = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var paths = new[]
        {
            ("Shader cache", Path.Combine(local, "D3DSCache")),
            ("NVIDIA shader cache", Path.Combine(local, "NVIDIA", "DXCache")),
            ("Steam web cache", Path.Combine(local, "Steam", "htmlcache")),
            ("Epic launcher webcache", Path.Combine(local, "EpicGamesLauncher", "Saved", "webcache")),
            ("Battle.net cache", Path.Combine(programData, "Battle.net", "Cache")),
            ("Game crash logs", Path.Combine(local, "CrashDumps")),
            ("Replay/temp files", Path.Combine(user, "Videos"))
        };

        return paths.Where(item => Directory.Exists(item.Item2)).Select(item => FolderInsight("Gaming cleanup", item.Item1, item.Item2, "Gaming caches/logs can grow after driver updates, launches, and crashes.", "Clean only rebuildable caches; never auto-remove saves, mods, screenshots, or configs.")).ToList();
    }

    private static IEnumerable<AdvancedStorageInsight> GetSsdAwareness()
    {
        foreach (var drive in DriveInfo.GetDrives().Where(drive => drive.IsReady && drive.DriveType == DriveType.Fixed))
        {
            var usedPct = (double)(drive.TotalSize - drive.AvailableFreeSpace) / drive.TotalSize;
            if (usedPct > 0.85)
            {
                yield return new AdvancedStorageInsight
                {
                    Category = "SSD wear awareness",
                    Name = drive.Name,
                    Path = drive.RootDirectory.FullName,
                    Bytes = drive.TotalSize - drive.AvailableFreeSpace,
                    Explanation = "Drive is above 85% used. Sustained low free space can hurt SSD performance and update reliability.",
                    Recommendation = "Use Storage Recovery profile and archive large forgotten files.",
                    Risk = RiskLevel.Medium
                };
            }
        }
    }

    private static AdvancedStorageInsight FolderInsight(string category, string name, string path, string explanation, string recommendation)
    {
        return new AdvancedStorageInsight
        {
            Category = category,
            Name = name,
            Path = path,
            Bytes = EstimateFolderBytes(path),
            LastWriteTime = Directory.GetLastWriteTime(path),
            Explanation = explanation,
            Recommendation = recommendation,
            Risk = RiskLevel.Medium
        };
    }

    private static long EstimateFolderBytes(string path)
    {
        long bytes = 0;
        foreach (var file in SafeEnumerateFiles(path, 1500))
        {
            try
            {
                bytes += new FileInfo(file).Length;
            }
            catch
            {
                // Ignore inaccessible files during analysis.
            }
        }

        return bytes;
    }

    private static IEnumerable<string> SafeEnumerateFiles(string root, int max)
    {
        var stack = new Stack<string>();
        var seen = 0;
        stack.Push(root);
        while (stack.Count > 0 && seen < max)
        {
            var current = stack.Pop();
            string[] files;
            try
            {
                files = Directory.GetFiles(current);
            }
            catch
            {
                files = [];
            }

            foreach (var file in files)
            {
                seen++;
                yield return file;
                if (seen >= max)
                {
                    yield break;
                }
            }

            string[] dirs;
            try
            {
                dirs = Directory.GetDirectories(current);
            }
            catch
            {
                continue;
            }

            foreach (var dir in dirs)
            {
                stack.Push(dir);
            }
        }
    }
}
