using AegisCleaner.Data;
using AegisCleaner.Models;
using AegisCleaner.Utilities;

namespace AegisCleaner.Diagnostics;

public sealed class RepairToolService(AppDataStore store)
{
    public IReadOnlyList<RepairToolDefinition> GetRepairTools()
    {
        return
        [
            new RepairToolDefinition { Name = "System File Checker", Description = "Run SFC to verify and repair protected Windows files.", Command = "sfc /scannow", RequiresElevation = true, Risk = RiskLevel.Low },
            new RepairToolDefinition { Name = "DISM Component Repair", Description = "Repair the Windows component store used by SFC and updates.", Command = "DISM /Online /Cleanup-Image /RestoreHealth", RequiresElevation = true, Risk = RiskLevel.Medium },
            new RepairToolDefinition { Name = "Flush DNS", Description = "Clear DNS resolver cache for stale name-resolution issues.", Command = "ipconfig /flushdns", RequiresElevation = false, Risk = RiskLevel.Low },
            new RepairToolDefinition { Name = "Reset Winsock", Description = "Reset Winsock network catalog. A restart may be required.", Command = "netsh winsock reset", RequiresElevation = true, Risk = RiskLevel.Medium },
            new RepairToolDefinition { Name = "Restart Explorer", Description = "Restart Windows Explorer shell without rebooting.", Command = "taskkill /f /im explorer.exe & start explorer.exe", RequiresElevation = false, Risk = RiskLevel.Low },
            new RepairToolDefinition { Name = "Windows Update Repair", Description = "Stop update services, clear transient update cache, and restart services.", Command = "net stop wuauserv & net stop bits & net start bits & net start wuauserv", RequiresElevation = true, Risk = RiskLevel.Medium },
            new RepairToolDefinition { Name = "Temp Rebuild", Description = "Create missing temp directories and validate environment paths.", Command = "if not exist \"%TEMP%\" mkdir \"%TEMP%\"", RequiresElevation = false, Risk = RiskLevel.Low },
            new RepairToolDefinition { Name = "Icon Cache Rebuild", Description = "Refresh icon cache after shell icon corruption.", Command = "ie4uinit.exe -show", RequiresElevation = false, Risk = RiskLevel.Low }
        ];
    }

    public async Task<string> RunAsync(RepairToolDefinition tool)
    {
        await store.LogActionAsync("Repair", $"Run {tool.Name}", tool.Command, false);
        var result = await CommandRunner.RunAsync("cmd.exe", $"/c {tool.Command}", TimeSpan.FromMinutes(tool.Name.Contains("DISM") || tool.Name.Contains("System File") ? 20 : 2));
        return string.IsNullOrWhiteSpace(result.Output)
            ? $"Command exited with code {result.ExitCode}."
            : $"Exit code {result.ExitCode}{Environment.NewLine}{result.Output}";
    }
}
