namespace AegisCleaner.Models;

public sealed class DeviceStateSnapshot
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public int InstalledSoftwareCount { get; init; }
    public int StartupEntryCount { get; init; }
    public int ServiceCount { get; init; }
    public int RiskyServiceCount { get; init; }
    public long StorageUsedBytes { get; init; }
    public long CacheGrowthBytes { get; init; }
    public long SystemClutterBytes { get; init; }
    public int LeftoverCount { get; init; }
    public int MaintenanceHistoryCount { get; init; }
    public int CleanupTrendSamples { get; init; }
    public int OverallMaintenanceScore { get; init; }
    public string EvolutionSummary { get; init; } = "Device state model ready.";
    public List<DeviceStateFactor> Factors { get; init; } = [];
}

public sealed class DeviceStateFactor
{
    public required string Area { get; init; }
    public required string State { get; init; }
    public required string Evidence { get; init; }
    public required string Direction { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class PredictiveMaintenanceRecommendation
{
    public required string Pattern { get; init; }
    public required string Forecast { get; init; }
    public required string Warning { get; init; }
    public required string PreventativeAction { get; init; }
    public required string Evidence { get; init; }
    public string TimeHorizon { get; init; } = "Next 30 days";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class AppLifecycleEvent
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public required string EventType { get; init; }
    public required string AppName { get; init; }
    public required string Detail { get; init; }
    public required string Evidence { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class AppHygieneProfile
{
    public required string AppName { get; init; }
    public string Publisher { get; init; } = "Unknown publisher";
    public int StorageScore { get; init; }
    public int StartupScore { get; init; }
    public int BackgroundActivityScore { get; init; }
    public int CleanupImpactScore { get; init; }
    public int LeftoverRiskScore { get; init; }
    public int OverallScore { get; init; }
    public long DiskUsageBytes { get; init; }
    public string Recommendation { get; init; } = "Review app hygiene profile.";
    public string Evidence { get; init; } = string.Empty;
}

public sealed class RealTimeHygieneSignal
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public required string WatchArea { get; init; }
    public required string Signal { get; init; }
    public required string Detail { get; init; }
    public required string Evidence { get; init; }
    public string SuggestedResponse { get; init; } = "Review";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class MaintenanceTimelineEvent
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public required string EventType { get; init; }
    public required string Title { get; init; }
    public required string Detail { get; init; }
    public required string Evidence { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class AdaptiveCleanupInsight
{
    public required string Category { get; init; }
    public required string LearnedBehavior { get; init; }
    public required string AdaptedRecommendation { get; init; }
    public required string Evidence { get; init; }
    public string SuggestedCadence { get; init; } = "On demand";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class EnvironmentProfile
{
    public required string Name { get; init; }
    public required string Purpose { get; init; }
    public string MonitoringSensitivity { get; init; } = "Balanced";
    public string AutomationBias { get; init; } = "Dry-run first";
    public List<string> CleanupPriorities { get; init; } = [];
    public List<string> ProtectedAreas { get; init; } = [];
    public List<string> RecommendedWorkflows { get; init; } = [];
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
    public string PrioritiesSummary => string.Join(", ", CleanupPriorities);
    public string ProtectedSummary => string.Join(", ", ProtectedAreas);
    public string WorkflowSummary => string.Join(", ", RecommendedWorkflows);
}

public sealed class DependencyMap
{
    public required string Subject { get; init; }
    public string Summary { get; init; } = "Dependency map ready.";
    public List<DependencyNode> Nodes { get; init; } = [];
    public List<DependencyEdge> Edges { get; init; } = [];
}

public sealed class DependencyNode
{
    public required string NodeType { get; init; }
    public required string Name { get; init; }
    public required string Detail { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class DependencyEdge
{
    public required string Source { get; init; }
    public required string Target { get; init; }
    public required string Relationship { get; init; }
}

public sealed class CleanupSafetyVerificationResult
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public int CandidateCount { get; init; }
    public int ApprovedCount { get; init; }
    public int BlockedCount { get; init; }
    public long EstimatedRecoverableBytes { get; init; }
    public string ImpactEstimate { get; init; } = "No deletion performed.";
    public string RollbackPlan { get; init; } = "Rollback manifest required before cleanup.";
    public List<CleanupSafetyVerificationItem> Items { get; init; } = [];
}

public sealed class CleanupSafetyVerificationItem
{
    public required string Category { get; init; }
    public required string Path { get; init; }
    public required string Decision { get; init; }
    public required string Evidence { get; init; }
    public long Bytes { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class AutomationStudioRule
{
    public required string Name { get; init; }
    public required string IfCondition { get; init; }
    public List<string> ThenActions { get; init; } = [];
    public bool RequiresConfirmation { get; init; } = true;
    public bool DryRunFirst { get; init; } = true;
    public string SafetyPolicy { get; init; } = "No silent deletion.";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
    public string ActionsSummary => string.Join(" -> ", ThenActions);
}

public sealed class PluginDescriptor
{
    public required string Name { get; init; }
    public required string Category { get; init; }
    public required string Capability { get; init; }
    public string Status { get; init; } = "Available";
    public string IsolationPolicy { get; init; } = "Preview-only until trusted.";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class CrossAegisIntegrationStatus
{
    public required string Module { get; init; }
    public required string SharedData { get; init; }
    public required string IntegrationPoint { get; init; }
    public string Status { get; init; } = "Ready";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}
