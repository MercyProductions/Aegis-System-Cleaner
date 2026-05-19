namespace AegisCleaner.Models;

public sealed class Recommendation
{
    public required string Title { get; init; }
    public required string Detail { get; init; }
    public required RiskLevel Risk { get; init; }
    public string Action { get; init; } = "Review";
}

public sealed class ScanTimelineEvent
{
    public required string Time { get; init; }
    public required string Title { get; init; }
    public required string Detail { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class DashboardSnapshot
{
    public int HealthScore { get; init; }
    public long RecoverableBytes { get; init; }
    public int StartupImpact { get; init; }
    public int InstalledApps { get; init; }
    public string LastCleanup { get; init; } = "Never";
    public string StabilityStatus { get; init; } = "Monitoring";
}

public sealed class StorageSlice
{
    public required string Name { get; init; }
    public long Bytes { get; init; }
    public string Color { get; init; } = "#42C7FF";
}

public sealed class SystemMetricPoint
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public double Cpu { get; init; }
    public double Memory { get; init; }
    public double Disk { get; init; }
}

public sealed class CleanupGrowthInsight
{
    public required string CategoryKey { get; init; }
    public required string CategoryName { get; init; }
    public long CurrentBytes { get; init; }
    public long PreviousBytes { get; init; }
    public long DeltaBytes { get; init; }
    public int SampleCount { get; init; }
    public required string WhyItReturns { get; init; }
    public required string RecommendedFrequency { get; init; }
    public required string Evidence { get; init; }
    public string RollbackAvailability { get; init; } = "Rollback available for Aegis cleanup moves";
    public string ActionGroup { get; init; } = "Safe";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class StorageTimelinePoint
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public long DiskUsedBytes { get; init; }
    public long RecoverableBytes { get; init; }
    public long CacheBytes { get; init; }
    public long LargestFolderBytes { get; init; }
    public long CleanupMovedBytes { get; init; }
}

public sealed class WatcherSignal
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public required string SignalType { get; init; }
    public required string Title { get; init; }
    public required string Detail { get; init; }
    public required string Evidence { get; init; }
    public string RollbackAvailability { get; init; } = "Review-only";
    public string ActionGroup { get; init; } = "Safe";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class MaintenanceProfile
{
    public required string Name { get; init; }
    public required string Purpose { get; init; }
    public required string Cadence { get; init; }
    public string ActionGroup { get; init; } = "Safe";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
    public List<string> IncludedCategories { get; init; } = [];
    public List<string> ExcludedByDefault { get; init; } = [];
    public string Explanation { get; init; } = string.Empty;
}
