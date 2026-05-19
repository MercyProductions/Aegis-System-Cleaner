using System.Diagnostics;
using System.Management;
using AegisCleaner.Models;
using AegisCleaner.Monitoring;
using AegisCleaner.Uninstall;
using AegisCleaner.Utilities;
using Microsoft.Win32;

namespace AegisCleaner.Services;

public sealed class AppBloatAnalysisService(
    InstalledAppsService installedAppsService,
    StartupService startupService,
    ServicesAnalyzerService servicesAnalyzerService,
    LeftoverScannerService leftoverScannerService)
{
    public async Task<IReadOnlyList<AppBloatProfile>> AnalyzeAppsAsync()
    {
        var apps = (await installedAppsService.GetInstalledAppsAsync()).Take(90).ToList();
        var startupEntries = await startupService.AnalyzeAsync();
        var services = await servicesAnalyzerService.AnalyzeAsync();
        var profiles = new List<AppBloatProfile>();

        foreach (var app in apps)
        {
            profiles.Add(await BuildProfileAsync(app, startupEntries, services, includeLeftovers: false));
        }

        return profiles
            .OrderBy(profile => profile.SoftwareHealthScore)
            .ThenByDescending(profile => profile.DiskUsageBytes)
            .ToList();
    }

    public async Task<AppBloatProfile> BuildProfileAsync(InstalledApp app)
    {
        return await BuildProfileAsync(app, await startupService.AnalyzeAsync(), await servicesAnalyzerService.AnalyzeAsync(), includeLeftovers: true);
    }

    private async Task<AppBloatProfile> BuildProfileAsync(
        InstalledApp app,
        IReadOnlyList<StartupEntry> startupEntries,
        IReadOnlyList<ServiceFinding> serviceFindings,
        bool includeLeftovers)
    {
        var tokens = BuildTokens(app);
        var relatedFolders = FindRelatedFolders(app, tokens);
        var diskUsage = EstimateDiskUsage(app, relatedFolders);
        var lastUsed = EstimateLastUsed(app, relatedFolders);
        var matchingStartup = startupEntries.Where(entry => MatchesAny(entry.Name, tokens) || MatchesAny(entry.Command, tokens)).ToList();
        var matchingServices = serviceFindings.Where(service => MatchesAny(service.DisplayName, tokens) || MatchesAny(service.PathName, tokens)).ToList();
        var tasks = FindScheduledTasks(tokens).ToList();
        var processes = FindBackgroundProcesses(tokens).ToList();
        var crashCount = CountCrashEvidence(tokens);
        var registryEntries = FindRegistryEntries(tokens).ToList();
        var leftovers = includeLeftovers ? (await leftoverScannerService.ScanAppLeftoversAsync(app)).ToList() : [];
        var leftoverScore = Math.Clamp(leftovers.Count * 8 + registryEntries.Count * 2 + matchingServices.Count * 4, 0, 100);
        var health = ScoreApp(diskUsage, matchingStartup.Count, matchingServices.Count, tasks.Count, processes.Count, crashCount, leftoverScore);
        var evidence = BuildEvidence(diskUsage, matchingStartup, matchingServices, tasks, processes, crashCount, leftoverScore);

        return new AppBloatProfile
        {
            App = app,
            DiskUsageBytes = diskUsage,
            LastUsedEstimate = lastUsed,
            StartupEntryCount = matchingStartup.Count,
            ServiceCount = matchingServices.Count,
            ScheduledTaskCount = tasks.Count,
            BackgroundProcessCount = processes.Count,
            CrashEvidenceCount = crashCount,
            LeftoverRiskScore = leftoverScore,
            SoftwareHealthScore = health,
            UpdateStatus = EstimateUpdateStatus(app),
            LastUsedExplanation = "Estimated from latest write time in install and related folders; Windows does not expose reliable last-used data for all apps.",
            Recommendation = Recommend(health, diskUsage, matchingStartup.Count, matchingServices.Count, leftoverScore),
            Evidence = evidence,
            LeftoverFindings = leftovers,
            RelatedFolders = relatedFolders,
            RegistryEntries = registryEntries,
            Services = matchingServices.Select(service => $"{service.DisplayName} ({service.State}/{service.StartMode})").ToList(),
            ScheduledTasks = tasks,
            StartupLinks = matchingStartup.Select(entry => $"{entry.Source}: {entry.Name}").ToList(),
            BackgroundProcesses = processes,
            CleanupRecommendations = BuildCleanupRecommendations(app, diskUsage, matchingStartup.Count, matchingServices.Count, leftoverScore)
        };
    }

    private static int ScoreApp(long diskUsage, int startup, int services, int tasks, int processes, int crashes, int leftoverScore)
    {
        var score = 100;
        score -= Math.Min(22, (int)(diskUsage / (1024L * 1024L * 1024L)));
        score -= Math.Min(18, startup * 6);
        score -= Math.Min(16, services * 4);
        score -= Math.Min(10, tasks * 3);
        score -= Math.Min(10, processes * 4);
        score -= Math.Min(14, crashes * 5);
        score -= Math.Min(18, leftoverScore / 4);
        return Math.Clamp(score, 0, 100);
    }

    private static List<AppEvidenceItem> BuildEvidence(
        long diskUsage,
        List<StartupEntry> startup,
        List<ServiceFinding> services,
        List<string> tasks,
        List<string> processes,
        int crashes,
        int leftoverScore)
    {
        var evidence = new List<AppEvidenceItem>
        {
            new()
            {
                Area = "Disk usage",
                Detail = $"{ByteFormatter.Format(diskUsage)} estimated from install and related folders.",
                Risk = diskUsage > 4L * 1024L * 1024L * 1024L ? RiskLevel.Medium : RiskLevel.Low,
                ActionGroup = "Safe"
            }
        };

        if (startup.Count > 0)
        {
            evidence.Add(new AppEvidenceItem
            {
                Area = "Startup impact",
                Detail = $"{startup.Count} startup entry or autorun link.",
                PathOrCommand = string.Join(Environment.NewLine, startup.Take(4).Select(entry => entry.Command)),
                Risk = RiskLevel.Medium,
                ActionGroup = "Default",
                RollbackAvailability = "Registry/startup changes can be backed up before editing"
            });
        }

        if (services.Count > 0)
        {
            evidence.Add(new AppEvidenceItem
            {
                Area = "Services",
                Detail = $"{services.Count} related service entries.",
                PathOrCommand = string.Join(Environment.NewLine, services.Take(4).Select(service => service.PathName)),
                Risk = RiskLevel.Medium,
                ActionGroup = "Advanced",
                RollbackAvailability = "Service changes are tracked before action"
            });
        }

        if (tasks.Count > 0)
        {
            evidence.Add(new AppEvidenceItem { Area = "Scheduled tasks", Detail = $"{tasks.Count} matching task files.", PathOrCommand = string.Join(Environment.NewLine, tasks.Take(4)), Risk = RiskLevel.Medium, ActionGroup = "Default" });
        }

        if (processes.Count > 0)
        {
            evidence.Add(new AppEvidenceItem { Area = "Background processes", Detail = $"{processes.Count} running process names match app evidence.", PathOrCommand = string.Join(", ", processes.Take(6)), Risk = RiskLevel.Low, ActionGroup = "Safe" });
        }

        if (crashes > 0)
        {
            evidence.Add(new AppEvidenceItem { Area = "Crash history", Detail = $"{crashes} local crash report hints found.", Risk = RiskLevel.Medium, ActionGroup = "Safe" });
        }

        if (leftoverScore > 0)
        {
            evidence.Add(new AppEvidenceItem { Area = "Leftover footprint", Detail = $"Leftover risk score {leftoverScore}/100 from related folders, registry, services, and uninstall residue.", Risk = leftoverScore > 50 ? RiskLevel.High : RiskLevel.Medium, ActionGroup = "Advanced" });
        }

        return evidence;
    }

    private static string Recommend(int health, long diskUsage, int startup, int services, int leftoverScore)
    {
        if (health < 45)
        {
            return "High bloat signal. Review deep profile before uninstall or disabling background components.";
        }

        if (startup > 0 || services > 1)
        {
            return "Review startup/service footprint. Disable only components you recognize.";
        }

        if (diskUsage > 5L * 1024L * 1024L * 1024L)
        {
            return "Large app footprint. Review related folders and old caches.";
        }

        return leftoverScore > 40 ? "Review leftovers before cleanup." : "Healthy local footprint.";
    }

    private static List<string> BuildCleanupRecommendations(InstalledApp app, long diskUsage, int startup, int services, int leftoverScore)
    {
        var recs = new List<string>();
        if (diskUsage > 2L * 1024L * 1024L * 1024L)
        {
            recs.Add("Inspect related folders for caches, installers, and optional content.");
        }

        if (startup > 0)
        {
            recs.Add("Review startup links and consider delayed/disabled startup for nonessential components.");
        }

        if (services > 0)
        {
            recs.Add("Review related services; avoid disabling drivers or licensing/update services unless understood.");
        }

        if (leftoverScore > 0)
        {
            recs.Add("If uninstalling, run post-uninstall leftover analysis before removing remnants.");
        }

        if (string.IsNullOrWhiteSpace(app.UninstallCommand))
        {
            recs.Add("No native uninstall command found; verify app source before removal.");
        }

        return recs.Count == 0 ? ["No cleanup needed beyond normal cache scans."] : recs;
    }

    private static List<string> BuildTokens(InstalledApp app)
    {
        var tokens = $"{app.Name} {app.Publisher}"
            .Split([' ', '-', '_', '.', '(', ')', ',', ':'], StringSplitOptions.RemoveEmptyEntries)
            .Where(token => token.Length >= 4)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(6)
            .ToList();
        if (tokens.Count == 0 && app.Name.Length >= 3)
        {
            tokens.Add(app.Name);
        }

        return tokens;
    }

    private static bool MatchesAny(string value, IReadOnlyList<string> tokens)
    {
        return tokens.Any(token => value.Contains(token, StringComparison.OrdinalIgnoreCase));
    }

    private static List<string> FindRelatedFolders(InstalledApp app, IReadOnlyList<string> tokens)
    {
        var folders = new List<string>();
        if (!string.IsNullOrWhiteSpace(app.InstallLocation) && Directory.Exists(app.InstallLocation))
        {
            folders.Add(app.InstallLocation);
        }

        var roots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)
        }.Where(Directory.Exists);

        foreach (var root in roots)
        {
            string[] children;
            try
            {
                children = Directory.GetDirectories(root);
            }
            catch
            {
                continue;
            }

            folders.AddRange(children.Where(folder => MatchesAny(Path.GetFileName(folder), tokens)));
        }

        return folders.Distinct(StringComparer.OrdinalIgnoreCase).Take(20).ToList();
    }

    private static long EstimateDiskUsage(InstalledApp app, IEnumerable<string> folders)
    {
        var folderBytes = folders.Sum(folder => EstimateFolderBytes(folder, 1600));
        return folderBytes > 0 ? folderBytes : app.EstimatedSizeBytes;
    }

    private static DateTime? EstimateLastUsed(InstalledApp app, IEnumerable<string> folders)
    {
        var dates = folders.Select(folder => LatestWrite(folder, 800)).Where(date => date.HasValue).Select(date => date!.Value).ToList();
        if (dates.Count > 0)
        {
            return dates.Max();
        }

        return app.InstallDate;
    }

    private static long EstimateFolderBytes(string folder, int maxFiles)
    {
        long bytes = 0;
        foreach (var file in SafeEnumerateFiles(folder, maxFiles))
        {
            try
            {
                bytes += new FileInfo(file).Length;
            }
            catch
            {
                // Ignore inaccessible files.
            }
        }

        return bytes;
    }

    private static DateTime? LatestWrite(string folder, int maxFiles)
    {
        var latest = Directory.GetLastWriteTime(folder);
        foreach (var file in SafeEnumerateFiles(folder, maxFiles))
        {
            try
            {
                var write = File.GetLastWriteTime(file);
                if (write > latest)
                {
                    latest = write;
                }
            }
            catch
            {
                // Ignore inaccessible files.
            }
        }

        return latest;
    }

    private static IEnumerable<string> SafeEnumerateFiles(string root, int maxFiles)
    {
        var stack = new Stack<string>();
        var seen = 0;
        stack.Push(root);
        while (stack.Count > 0 && seen < maxFiles)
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
                if (seen >= maxFiles)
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

    private static IEnumerable<string> FindScheduledTasks(IReadOnlyList<string> tokens)
    {
        var taskRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "Tasks");
        if (!Directory.Exists(taskRoot))
        {
            yield break;
        }

        foreach (var file in SafeEnumerateFiles(taskRoot, 3000))
        {
            if (MatchesAny(file, tokens))
            {
                yield return file;
            }
        }
    }

    private static List<string> FindBackgroundProcesses(IReadOnlyList<string> tokens)
    {
        try
        {
            return Process.GetProcesses()
                .Where(process => MatchesAny(process.ProcessName, tokens))
                .Select(process => process.ProcessName)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(20)
                .ToList();
        }
        catch
        {
            return [];
        }
    }

    private static int CountCrashEvidence(IReadOnlyList<string> tokens)
    {
        var roots = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CrashDumps"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft", "Windows", "WER", "ReportArchive"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft", "Windows", "WER", "ReportQueue")
        }.Where(Directory.Exists);

        return roots.SelectMany(root => SafeEnumerateFiles(root, 1000)).Count(path => MatchesAny(path, tokens));
    }

    private static IEnumerable<string> FindRegistryEntries(IReadOnlyList<string> tokens)
    {
        var locations = new[]
        {
            (Registry.CurrentUser, @"Software", @"HKCU\Software"),
            (Registry.LocalMachine, @"SOFTWARE", @"HKLM\SOFTWARE"),
            (Registry.LocalMachine, @"SOFTWARE\WOW6432Node", @"HKLM\SOFTWARE\WOW6432Node")
        };

        foreach (var (hive, path, label) in locations)
        {
            using var root = hive.OpenSubKey(path);
            if (root is null)
            {
                continue;
            }

            foreach (var name in root.GetSubKeyNames().Take(3000))
            {
                if (MatchesAny(name, tokens))
                {
                    yield return $@"{label}\{name}";
                }
            }
        }
    }

    private static string EstimateUpdateStatus(InstalledApp app)
    {
        if (app.InstallDate is null)
        {
            return "Unknown local metadata";
        }

        var age = DateTime.Today - app.InstallDate.Value.Date;
        return age.TotalDays switch
        {
            > 730 => "Installed over 2 years ago; verify update channel",
            > 365 => "Installed over 1 year ago; review version freshness",
            _ => "Recent install metadata"
        };
    }
}
