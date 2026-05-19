using AegisCleaner.Models;
using AegisCleaner.Utilities;
using Microsoft.Win32;
using System.Management;

namespace AegisCleaner.Uninstall;

public sealed class LeftoverScannerService
{
    public Task<IReadOnlyList<LeftoverFinding>> ScanGlobalLeftoversAsync()
    {
        return Task.Run<IReadOnlyList<LeftoverFinding>>(() =>
        {
            var findings = new List<LeftoverFinding>();
            findings.AddRange(FindInvalidUninstallReferences());
            findings.AddRange(FindBrokenStartupShortcuts());
            return findings
                .GroupBy(f => $"{f.Category}|{f.Location}", StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .Take(120)
                .ToList();
        });
    }

    public Task<IReadOnlyList<LeftoverFinding>> ScanAppLeftoversAsync(InstalledApp app)
    {
        return Task.Run<IReadOnlyList<LeftoverFinding>>(() =>
        {
            var findings = new List<LeftoverFinding>();
            var tokens = BuildNameTokens(app.Name);
            if (!string.IsNullOrWhiteSpace(app.Publisher))
            {
                tokens.AddRange(BuildNameTokens(app.Publisher));
            }

            var roots = new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
            }.Where(path => !string.IsNullOrWhiteSpace(path) && Directory.Exists(path));

            foreach (var root in roots)
            {
                foreach (var directory in SafeEnumerateDirectories(root).Take(3000))
                {
                    var name = Path.GetFileName(directory);
                    if (tokens.Any(token => name.Contains(token, StringComparison.OrdinalIgnoreCase)))
                    {
                        findings.Add(new LeftoverFinding
                        {
                            Name = app.Name,
                            Location = directory,
                            Category = "Remaining folder",
                            Explanation = "Folder name resembles the selected app. Review before removal; Aegis will not remove this automatically.",
                            Risk = RiskLevel.Medium
                        });
                    }
                }
            }

            findings.AddRange(FindRegistryRemnants(app.Name, tokens));
            findings.AddRange(FindServiceRemnants(app.Name, tokens));
            findings.AddRange(FindScheduledTaskRemnants(app.Name, tokens));
            findings.AddRange(FindStartupRemnants(app.Name, tokens));
            findings.AddRange(FindShellExtensionRemnants(app.Name, tokens));
            findings.AddRange(FindBrokenShortcuts(app.Name, tokens));

            if (!string.IsNullOrWhiteSpace(app.InstallLocation) && !Directory.Exists(app.InstallLocation))
            {
                findings.Add(new LeftoverFinding
                {
                    Name = app.Name,
                    Location = app.InstallLocation,
                    Category = "Missing install path",
                    Explanation = "The registered install location no longer exists. The uninstall record may be stale.",
                    Risk = RiskLevel.Low
                });
            }

            return findings
                .GroupBy(f => f.Location, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .Take(80)
                .ToList();
        });
    }

    private static IEnumerable<LeftoverFinding> FindRegistryRemnants(string appName, IReadOnlyList<string> tokens)
    {
        var locations = new[]
        {
            (Registry.CurrentUser, @"Software", "HKCU\\Software"),
            (Registry.LocalMachine, @"SOFTWARE", "HKLM\\SOFTWARE"),
            (Registry.LocalMachine, @"SOFTWARE\WOW6432Node", "HKLM\\SOFTWARE\\WOW6432Node")
        };

        foreach (var (hive, path, label) in locations)
        {
            using var root = hive.OpenSubKey(path);
            if (root is null)
            {
                continue;
            }

            foreach (var subkey in root.GetSubKeyNames().Take(3000))
            {
                if (tokens.Any(token => subkey.Contains(token, StringComparison.OrdinalIgnoreCase)))
                {
                    yield return new LeftoverFinding
                    {
                        Name = appName,
                        Location = $@"{label}\{subkey}",
                        Category = "Registry remnant",
                        Explanation = "Registry key name resembles the app or publisher. Back up this key before any manual removal.",
                        Risk = RiskLevel.Medium
                    };
                }
            }
        }
    }

    private static IEnumerable<LeftoverFinding> FindServiceRemnants(string appName, IReadOnlyList<string> tokens)
    {
        using var searcher = new ManagementObjectSearcher("SELECT Name, DisplayName, PathName FROM Win32_Service");
        foreach (ManagementObject service in SafeWmiGet(searcher))
        {
            var name = service["Name"]?.ToString() ?? string.Empty;
            var display = service["DisplayName"]?.ToString() ?? string.Empty;
            var path = service["PathName"]?.ToString() ?? string.Empty;
            if (tokens.Any(token =>
                    name.Contains(token, StringComparison.OrdinalIgnoreCase) ||
                    display.Contains(token, StringComparison.OrdinalIgnoreCase) ||
                    path.Contains(token, StringComparison.OrdinalIgnoreCase)))
            {
                yield return new LeftoverFinding
                {
                    Name = appName,
                    Location = $"{name} | {path}",
                    Category = "Leftover service",
                    Explanation = "Service metadata resembles the uninstalled app. Disable/remove only after verifying dependencies.",
                    Risk = RiskLevel.High
                };
            }
        }
    }

    private static IEnumerable<LeftoverFinding> FindScheduledTaskRemnants(string appName, IReadOnlyList<string> tokens)
    {
        var tasksRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "Tasks");
        if (!Directory.Exists(tasksRoot))
        {
            yield break;
        }

        foreach (var taskFile in SafeEnumerateFiles(tasksRoot).Take(4000))
        {
            var name = Path.GetFileName(taskFile);
            if (tokens.Any(token => taskFile.Contains(token, StringComparison.OrdinalIgnoreCase) || name.Contains(token, StringComparison.OrdinalIgnoreCase)))
            {
                yield return new LeftoverFinding
                {
                    Name = appName,
                    Location = taskFile,
                    Category = "Scheduled task",
                    Explanation = "Scheduled task name/path resembles the removed app. Review task XML and trigger before removal.",
                    Risk = RiskLevel.Medium
                };
            }
        }
    }

    private static IEnumerable<LeftoverFinding> FindStartupRemnants(string appName, IReadOnlyList<string> tokens)
    {
        foreach (var hive in new[] { Registry.CurrentUser, Registry.LocalMachine })
        {
            using var key = hive.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run");
            if (key is null)
            {
                continue;
            }

            foreach (var valueName in key.GetValueNames())
            {
                var value = key.GetValue(valueName)?.ToString() ?? string.Empty;
                if (tokens.Any(token => valueName.Contains(token, StringComparison.OrdinalIgnoreCase) || value.Contains(token, StringComparison.OrdinalIgnoreCase)))
                {
                    yield return new LeftoverFinding
                    {
                        Name = appName,
                        Location = $@"Run\{valueName}: {value}",
                        Category = "Startup entry",
                        Explanation = "Startup entry resembles the removed app. Back up the registry value before disabling/removal.",
                        Risk = RiskLevel.Medium
                    };
                }
            }
        }
    }

    private static IEnumerable<LeftoverFinding> FindShellExtensionRemnants(string appName, IReadOnlyList<string> tokens)
    {
        var locations = new[]
        {
            (Registry.ClassesRoot, @"*\shellex\ContextMenuHandlers", @"HKCR\*\shellex\ContextMenuHandlers"),
            (Registry.ClassesRoot, @"Directory\shellex\ContextMenuHandlers", @"HKCR\Directory\shellex\ContextMenuHandlers"),
            (Registry.ClassesRoot, @"Drive\shellex\ContextMenuHandlers", @"HKCR\Drive\shellex\ContextMenuHandlers")
        };

        foreach (var (hive, path, label) in locations)
        {
            using var key = hive.OpenSubKey(path);
            if (key is null)
            {
                continue;
            }

            foreach (var subkey in key.GetSubKeyNames())
            {
                if (tokens.Any(token => subkey.Contains(token, StringComparison.OrdinalIgnoreCase)))
                {
                    yield return new LeftoverFinding
                    {
                        Name = appName,
                        Location = $@"{label}\{subkey}",
                        Category = "Shell extension",
                        Explanation = "Context menu handler resembles the removed app. Backup required before any shell cleanup.",
                        Risk = RiskLevel.High
                    };
                }
            }
        }
    }

    private static IEnumerable<LeftoverFinding> FindBrokenShortcuts(string appName, IReadOnlyList<string> tokens)
    {
        var startMenuRoots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory)
        }.Where(Directory.Exists);

        foreach (var root in startMenuRoots)
        {
            foreach (var shortcut in SafeEnumerateFiles(root).Where(file => file.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase)).Take(2000))
            {
                if (tokens.Any(token => shortcut.Contains(token, StringComparison.OrdinalIgnoreCase)))
                {
                    yield return new LeftoverFinding
                    {
                        Name = appName,
                        Location = shortcut,
                        Category = "Shortcut",
                        Explanation = "Shortcut name/path resembles the removed app. User desktop shortcuts are shown for awareness and are not auto-removed.",
                        Risk = RiskLevel.Low
                    };
                }
            }
        }
    }

    private static IEnumerable<LeftoverFinding> FindInvalidUninstallReferences()
    {
        foreach (var hive in new[] { Registry.LocalMachine, Registry.CurrentUser })
        {
            using var root = hive.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall");
            if (root is null)
            {
                continue;
            }

            foreach (var name in root.GetSubKeyNames())
            {
                using var key = root.OpenSubKey(name);
                var displayName = key?.GetValue("DisplayName")?.ToString();
                var uninstall = key?.GetValue("UninstallString")?.ToString();
                if (string.IsNullOrWhiteSpace(displayName) || string.IsNullOrWhiteSpace(uninstall))
                {
                    continue;
                }

                var executable = ExtractExecutable(uninstall);
                if (!string.IsNullOrWhiteSpace(executable) && !File.Exists(executable) && executable.Contains('\\'))
                {
                    yield return new LeftoverFinding
                    {
                        Name = displayName,
                        Location = executable,
                        Category = "Invalid uninstall reference",
                        Explanation = "Registry uninstall command points to a missing executable. This is a review-only hygiene candidate.",
                        Risk = RiskLevel.Medium
                    };
                }
            }
        }
    }

    private static IEnumerable<LeftoverFinding> FindBrokenStartupShortcuts()
    {
        var folders = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.Startup),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup)
        };

        foreach (var folder in folders.Where(Directory.Exists))
        {
            foreach (var shortcut in Directory.EnumerateFiles(folder, "*.lnk"))
            {
                if (PathSafety.IsUserContentPath(shortcut))
                {
                    continue;
                }

                yield return new LeftoverFinding
                {
                    Name = Path.GetFileNameWithoutExtension(shortcut),
                    Location = shortcut,
                    Category = "Startup shortcut",
                    Explanation = "Startup shortcut is present. Aegis lists it for visibility; target validation is conservative without shell automation.",
                    Risk = RiskLevel.Low
                };
            }
        }
    }

    private static string ExtractExecutable(string command)
    {
        command = command.Trim();
        if (command.StartsWith('"'))
        {
            var end = command.IndexOf('"', 1);
            return end > 1 ? command[1..end] : string.Empty;
        }

        var exeIndex = command.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
        return exeIndex > 0 ? command[..(exeIndex + 4)] : string.Empty;
    }

    private static List<string> BuildNameTokens(string name)
    {
        return name.Split([' ', '-', '_', '.', '(', ')'], StringSplitOptions.RemoveEmptyEntries)
            .Where(part => part.Length >= 4)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(4)
            .ToList();
    }

    private static IEnumerable<string> SafeEnumerateDirectories(string root)
    {
        var stack = new Stack<string>();
        stack.Push(root);
        while (stack.Count > 0)
        {
            var current = stack.Pop();
            string[] children;
            try
            {
                children = Directory.GetDirectories(current);
            }
            catch
            {
                continue;
            }

            foreach (var child in children)
            {
                yield return child;
                stack.Push(child);
            }
        }
    }

    private static IEnumerable<string> SafeEnumerateFiles(string root)
    {
        var stack = new Stack<string>();
        stack.Push(root);
        while (stack.Count > 0)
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
                yield return file;
            }

            string[] children;
            try
            {
                children = Directory.GetDirectories(current);
            }
            catch
            {
                continue;
            }

            foreach (var child in children)
            {
                stack.Push(child);
            }
        }
    }

    private static IEnumerable<ManagementObject> SafeWmiGet(ManagementObjectSearcher searcher)
    {
        ManagementObjectCollection? collection = null;
        try
        {
            collection = searcher.Get();
        }
        catch
        {
            yield break;
        }

        foreach (ManagementObject item in collection)
        {
            yield return item;
        }
    }
}
