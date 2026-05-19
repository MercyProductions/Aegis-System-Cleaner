using AegisCleaner.Models;
using AegisCleaner.Monitoring;
using AegisCleaner.Uninstall;

namespace AegisCleaner.Services;

public sealed class ResidualIntelligenceService(
    LeftoverScannerService leftoverScannerService,
    ServicesAnalyzerService servicesAnalyzerService)
{
    public async Task<IReadOnlyList<ResidualIntelligenceFinding>> AnalyzeAsync()
    {
        var findings = new List<ResidualIntelligenceFinding>();
        findings.AddRange((await leftoverScannerService.ScanGlobalLeftoversAsync()).Select(ToResidual));
        findings.AddRange((await servicesAnalyzerService.AnalyzeAsync())
            .Where(service => service.Risk >= RiskLevel.Medium)
            .Select(service => new ResidualIntelligenceFinding
            {
                Category = "Abandoned service",
                Name = service.DisplayName,
                Location = service.PathName,
                Explanation = service.Recommendation,
                Risk = service.Risk,
                ActionGroup = "Advanced",
                RollbackAvailability = "Export service config before changing startup/removal"
            }));
        findings.AddRange(FindUnusedRuntimeHints());
        findings.AddRange(FindStaleUpdateLeftovers());

        return findings
            .GroupBy(item => $"{item.Category}|{item.Location}", StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .OrderByDescending(item => item.Risk)
            .ThenBy(item => item.Category)
            .Take(180)
            .ToList();
    }

    private static ResidualIntelligenceFinding ToResidual(LeftoverFinding finding)
    {
        return new ResidualIntelligenceFinding
        {
            Category = finding.Category,
            Name = finding.Name,
            Location = finding.Location,
            Explanation = finding.Explanation,
            Reversible = finding.Reversible,
            Risk = finding.Risk,
            ActionGroup = finding.Risk >= RiskLevel.High ? "Advanced" : "Default",
            RollbackAvailability = finding.Category.Contains("Registry", StringComparison.OrdinalIgnoreCase)
                ? "Registry backup before removal"
                : "Manifest or config backup before removal"
        };
    }

    private static IEnumerable<ResidualIntelligenceFinding> FindUnusedRuntimeHints()
    {
        var programFiles = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
        }.Where(Directory.Exists);

        foreach (var root in programFiles)
        {
            string[] dirs;
            try
            {
                dirs = Directory.GetDirectories(root);
            }
            catch
            {
                continue;
            }

            foreach (var dir in dirs.Where(dir => LooksLikeRuntime(Path.GetFileName(dir)) && Directory.GetLastWriteTime(dir) < DateTime.Now.AddDays(-365)))
            {
                yield return new ResidualIntelligenceFinding
                {
                    Category = "Unused runtime hint",
                    Name = Path.GetFileName(dir),
                    Location = dir,
                    Explanation = "Runtime folder appears old. Aegis flags this for dependency review only; runtimes can be required by installed apps.",
                    ActionGroup = "Advanced",
                    RollbackAvailability = "Do not remove without restore point and dependency check",
                    Risk = RiskLevel.Medium
                };
            }
        }
    }

    private static IEnumerable<ResidualIntelligenceFinding> FindStaleUpdateLeftovers()
    {
        var paths = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SoftwareDistribution", "Download"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Package Cache")
        };

        foreach (var path in paths.Where(Directory.Exists))
        {
            yield return new ResidualIntelligenceFinding
            {
                Category = "Stale update leftover",
                Name = Path.GetFileName(path),
                Location = path,
                Explanation = "Known update/cache area. Review with cleanup simulation; Windows component store is not touched.",
                ActionGroup = "Default",
                RollbackAvailability = "Cleanup moves files to rollback vault when possible",
                Risk = RiskLevel.Medium
            };
        }
    }

    private static bool LooksLikeRuntime(string name)
    {
        return name.Contains("runtime", StringComparison.OrdinalIgnoreCase)
            || name.Contains("redistributable", StringComparison.OrdinalIgnoreCase)
            || name.Contains("SDK", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Java", StringComparison.OrdinalIgnoreCase)
            || name.Contains(".NET", StringComparison.OrdinalIgnoreCase);
    }
}
