namespace AegisCleaner.Models;

public sealed class CorrelationFinding
{
    public required string Area { get; init; }
    public required string Title { get; init; }
    public required string RootCause { get; init; }
    public required string Evidence { get; init; }
    public required string CleanupChain { get; init; }
    public required string ImpactAnalysis { get; init; }
    public required string Recommendation { get; init; }
    public string ActionGroup { get; init; } = "Safe";
    public string RollbackAvailability { get; init; } = "Review-only";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class DeviceHygieneScore
{
    public int StorageHealth { get; init; }
    public int StartupEfficiency { get; init; }
    public int SoftwareHygiene { get; init; }
    public int BackgroundLoad { get; init; }
    public int CleanupStatus { get; init; }
    public int AppBloat { get; init; }
    public int PrivacyHygiene { get; init; }
    public int Overall { get; init; }
    public string Summary { get; init; } = "Device hygiene score is ready.";
    public List<Recommendation> Recommendations { get; init; } = [];
}

public sealed class InstallChangeSignal
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public required string Area { get; init; }
    public required string Name { get; init; }
    public required string Detail { get; init; }
    public required string Evidence { get; init; }
    public bool Reversible { get; init; } = true;
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class EnhancedInstallSnapshot
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public List<string> InstalledApps { get; init; } = [];
    public List<string> StartupEntries { get; init; } = [];
    public List<string> Services { get; init; } = [];
    public List<string> ScheduledTasks { get; init; } = [];
    public List<string> ShellExtensions { get; init; } = [];
    public List<string> RegistryKeys { get; init; } = [];
}

public sealed class ResidualIntelligenceFinding
{
    public required string Category { get; init; }
    public required string Name { get; init; }
    public required string Location { get; init; }
    public required string Explanation { get; init; }
    public string ActionGroup { get; init; } = "Default";
    public string RollbackAvailability { get; init; } = "Backup before removal";
    public bool Reversible { get; init; } = true;
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class AppRelationshipMap
{
    public required InstalledApp App { get; init; }
    public string Summary { get; init; } = "Relationship map ready.";
    public int RelationshipCount { get; init; }
    public List<AppRelationshipNode> Nodes { get; init; } = [];
}

public sealed class AppRelationshipNode
{
    public required string Area { get; init; }
    public required string Name { get; init; }
    public required string Detail { get; init; }
    public required string Evidence { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class AdvancedStorageInsight
{
    public required string Category { get; init; }
    public required string Name { get; init; }
    public string Path { get; init; } = string.Empty;
    public long Bytes { get; init; }
    public DateTime? LastWriteTime { get; init; }
    public required string Explanation { get; init; }
    public required string Recommendation { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class CleanupSimulationResult
{
    public long CurrentRecoverableBytes { get; init; }
    public long EstimatedRecoveredBytes { get; init; }
    public int StartupImpactBefore { get; init; }
    public int StartupImpactAfter { get; init; }
    public int BackgroundLoadBefore { get; init; }
    public int BackgroundLoadAfter { get; init; }
    public string Summary { get; init; } = "Simulation ready.";
    public string RiskSummary { get; init; } = "Safe/default categories only.";
    public List<SimulationImpactItem> Items { get; init; } = [];
}

public sealed class SimulationImpactItem
{
    public required string Area { get; init; }
    public required string Before { get; init; }
    public required string After { get; init; }
    public required string Evidence { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class TrendInsight
{
    public required string Area { get; init; }
    public required string Title { get; init; }
    public required string Detail { get; init; }
    public required string Evidence { get; init; }
    public required string Recommendation { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class ScanHistoryPoint
{
    public DateTime Timestamp { get; init; }
    public int HealthScore { get; init; }
    public long RecoverableBytes { get; init; }
    public int StartupImpact { get; init; }
    public int InstalledApps { get; init; }
    public string StabilityStatus { get; init; } = "Unknown";
}

public sealed class AutomationWorkflow
{
    public required string Name { get; init; }
    public required string Trigger { get; init; }
    public required string Mode { get; init; }
    public bool DryRunFirst { get; init; } = true;
    public string ActionGroup { get; init; } = "Safe";
    public string Explanation { get; init; } = string.Empty;
    public List<string> IncludedActions { get; init; } = [];
    public List<string> Exclusions { get; init; } = [];
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
    public string IncludedSummary => string.Join(", ", IncludedActions);
    public string ExclusionSummary => string.Join(", ", Exclusions);
}

public sealed class VisualizationMetric
{
    public required string Name { get; init; }
    public double Value { get; init; }
    public string Detail { get; init; } = string.Empty;
}
