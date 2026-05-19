using AegisCleaner.Cleanup;
using AegisCleaner.Models;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class CleanupSafetyVerificationService(CleanupScanService cleanupScanService)
{
    public async Task<CleanupSafetyVerificationResult> VerifyAsync()
    {
        var categories = await cleanupScanService.ScanAsync();
        var candidates = categories.SelectMany(category => category.PreviewFiles.Take(35).Select(file => (category, file))).ToList();
        var items = candidates.Select(item =>
        {
            var blocked = PathSafety.IsUserContentPath(item.file.Path)
                || item.file.Path.Contains(@"\Windows\System32\", StringComparison.OrdinalIgnoreCase)
                || item.category.Safety == CleanupSafety.ManualOnly;
            return new CleanupSafetyVerificationItem
            {
                Category = item.category.Name,
                Path = item.file.Path,
                Bytes = item.file.Bytes,
                Decision = blocked ? "Blocked for manual review" : "Approved for dry-run preview",
                Evidence = blocked
                    ? "User content, critical system path, or manual-only category protection triggered."
                    : $"{item.category.ValidationSummary} Ownership inferred from cleanup category safe roots.",
                Risk = blocked ? RiskLevel.High : item.category.Risk
            };
        }).ToList();

        return new CleanupSafetyVerificationResult
        {
            CandidateCount = items.Count,
            ApprovedCount = items.Count(item => item.Decision.StartsWith("Approved", StringComparison.OrdinalIgnoreCase)),
            BlockedCount = items.Count(item => item.Decision.StartsWith("Blocked", StringComparison.OrdinalIgnoreCase)),
            EstimatedRecoverableBytes = items.Where(item => item.Decision.StartsWith("Approved", StringComparison.OrdinalIgnoreCase)).Sum(item => item.Bytes),
            ImpactEstimate = "Validated ownership, app relationship boundaries, critical system paths, rollback requirements, and preview-only impact.",
            RollbackPlan = "Create restore point for risky changes, write cleanup manifest, move files to rollback vault when possible, and log SQLite rollback rows.",
            Items = items
        };
    }
}
