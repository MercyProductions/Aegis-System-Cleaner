using AegisCleaner.Models;
using AegisCleaner.Utilities;
using Microsoft.Win32;

namespace AegisCleaner.Monitoring;

public sealed class StartupService
{
    public Task<IReadOnlyList<StartupEntry>> AnalyzeAsync()
    {
        return Task.Run<IReadOnlyList<StartupEntry>>(() =>
        {
            var entries = new List<StartupEntry>();
            ReadRunKey(Registry.CurrentUser, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", "HKCU Run", entries);
            ReadRunKey(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", "HKLM Run", entries);
            ReadStartupFolder(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "User Startup folder", entries);
            ReadStartupFolder(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup), "Common Startup folder", entries);

            return entries
                .GroupBy(entry => $"{entry.Source}|{entry.Name}", StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .OrderByDescending(entry => entry.Risk)
                .ThenBy(entry => entry.Name)
                .ToList();
        });
    }

    private static void ReadRunKey(RegistryKey hive, string path, string source, List<StartupEntry> entries)
    {
        using var key = hive.OpenSubKey(path);
        if (key is null)
        {
            return;
        }

        foreach (var name in key.GetValueNames())
        {
            var command = key.GetValue(name)?.ToString() ?? string.Empty;
            var executable = ExtractExecutable(command);
            var missing = !string.IsNullOrWhiteSpace(executable) && executable.Contains('\\') && !File.Exists(executable);
            entries.Add(new StartupEntry
            {
                Name = name,
                Command = command,
                Source = source,
                Risk = missing ? RiskLevel.High : RiskLevel.Low,
                Recommendation = missing ? "Disable or remove after review: target is missing." : "Measure impact before disabling."
            });
        }
    }

    private static void ReadStartupFolder(string folder, string source, List<StartupEntry> entries)
    {
        if (!Directory.Exists(folder))
        {
            return;
        }

        foreach (var file in Directory.EnumerateFiles(folder))
        {
            entries.Add(new StartupEntry
            {
                Name = Path.GetFileNameWithoutExtension(file),
                Command = file,
                Source = source,
                Risk = RiskLevel.Low,
                Recommendation = "Startup shortcut present. Disable only if the app is not needed at sign-in."
            });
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
}
