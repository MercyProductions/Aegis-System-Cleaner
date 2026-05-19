namespace AegisCleaner.Models;

public sealed class InstalledApp
{
    public required string Name { get; init; }
    public string Publisher { get; init; } = "Unknown publisher";
    public string Version { get; init; } = string.Empty;
    public string InstallLocation { get; init; } = string.Empty;
    public string UninstallCommand { get; init; } = string.Empty;
    public DateTime? InstallDate { get; init; }
    public long EstimatedSizeBytes { get; init; }
    public bool IsMsi { get; init; }
    public bool IsStoreApp { get; init; }
}

public sealed class LeftoverFinding
{
    public required string Name { get; init; }
    public required string Location { get; init; }
    public required string Category { get; init; }
    public required string Explanation { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Medium;
    public bool Reversible { get; init; } = true;
}

public sealed class StartupEntry
{
    public required string Name { get; init; }
    public required string Command { get; init; }
    public required string Source { get; init; }
    public string Publisher { get; init; } = "Unknown";
    public string Recommendation { get; init; } = "Review";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
    public bool IsEnabled { get; init; } = true;
}

public sealed class ServiceFinding
{
    public required string Name { get; init; }
    public required string DisplayName { get; init; }
    public string State { get; init; } = "Unknown";
    public string StartMode { get; init; } = "Unknown";
    public string PathName { get; init; } = string.Empty;
    public string Recommendation { get; init; } = "Leave unchanged";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class AppEvidenceItem
{
    public required string Area { get; init; }
    public required string Detail { get; init; }
    public string PathOrCommand { get; init; } = string.Empty;
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
    public string ActionGroup { get; init; } = "Safe";
    public string RollbackAvailability { get; init; } = "Review-only";
}

public sealed class AppBloatProfile
{
    public required InstalledApp App { get; init; }
    public DateTime? LastUsedEstimate { get; init; }
    public long DiskUsageBytes { get; init; }
    public int StartupEntryCount { get; init; }
    public int ServiceCount { get; init; }
    public int ScheduledTaskCount { get; init; }
    public int BackgroundProcessCount { get; init; }
    public int CrashEvidenceCount { get; init; }
    public int LeftoverRiskScore { get; init; }
    public int SoftwareHealthScore { get; init; }
    public string UpdateStatus { get; init; } = "Unknown";
    public string LastUsedExplanation { get; init; } = "Estimated from install folder activity.";
    public string Recommendation { get; init; } = "Review app profile.";
    public List<AppEvidenceItem> Evidence { get; init; } = [];
    public List<LeftoverFinding> LeftoverFindings { get; init; } = [];
    public List<string> RelatedFolders { get; init; } = [];
    public List<string> RegistryEntries { get; init; } = [];
    public List<string> Services { get; init; } = [];
    public List<string> ScheduledTasks { get; init; } = [];
    public List<string> StartupLinks { get; init; } = [];
    public List<string> BackgroundProcesses { get; init; } = [];
    public List<string> CleanupRecommendations { get; init; } = [];
}
