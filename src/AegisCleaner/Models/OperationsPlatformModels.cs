namespace AegisCleaner.Models;

public sealed class PlatformModuleStatus
{
    public required string System { get; init; }
    public required string Assembly { get; init; }
    public required string Responsibility { get; init; }
    public string EventPrefix { get; init; } = string.Empty;
    public string BoundaryStatus { get; init; } = "Active";
    public string StabilityPolicy { get; init; } = "Offline-first, preview-first, logged operations";
}

public sealed class EventStreamRow
{
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.Now;
    public required string Topic { get; init; }
    public required string Source { get; init; }
    public string Severity { get; init; } = "Info";
    public string Detail { get; init; } = string.Empty;
}

public sealed class DataLayerStatus
{
    public required string Store { get; init; }
    public required string Purpose { get; init; }
    public string Schema { get; init; } = "SQLite";
    public string MigrationStatus { get; init; } = "Ready";
    public string RetentionPolicy { get; init; } = "Local, offline-first";
}

public sealed class ReliabilityCheck
{
    public required string Area { get; init; }
    public required string Check { get; init; }
    public required string Result { get; init; }
    public required string RecoveryPlan { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class PerformanceConstraint
{
    public required string Constraint { get; init; }
    public required string Policy { get; init; }
    public required string Enforcement { get; init; }
    public string CurrentStatus { get; init; } = "Ready";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class TechnicianFeature
{
    public required string Name { get; init; }
    public required string Output { get; init; }
    public required string Contents { get; init; }
    public required string UseCase { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}
