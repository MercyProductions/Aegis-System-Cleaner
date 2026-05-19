namespace AegisCleaner.Models;

public sealed class CorePhilosophyGuardrail
{
    public required string Principle { get; init; }
    public required string ProtectsAgainst { get; init; }
    public required string Enforcement { get; init; }
    public required string Verification { get; init; }
    public RiskLevel RiskIfViolated { get; init; } = RiskLevel.High;
}

public sealed class MaintenancePackSummary
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Category { get; init; }
    public required string Summary { get; init; }
    public bool Installed { get; init; }
    public string Status => Installed ? "Installed" : "Available";
    public int CleanupRules { get; init; }
    public int Diagnostics { get; init; }
    public int StorageAnalyzers { get; init; }
    public int Recommendations { get; init; }
    public int AutomationWorkflows { get; init; }
    public required string SafetyPolicy { get; init; }
    public required string ResourcePolicy { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class MaintenancePackRuleRow
{
    public required string Pack { get; init; }
    public required string Rule { get; init; }
    public required string Scope { get; init; }
    public required string Evidence { get; init; }
    public required string DefaultAction { get; init; }
    public required string RollbackPolicy { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class RulesMarketplaceItem
{
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required string Pack { get; init; }
    public required string Description { get; init; }
    public required string SafetyReview { get; init; }
    public bool Enabled { get; init; }
    public string Status => Enabled ? "Enabled" : "Installable";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class LocalAiExplanationItem
{
    public required string Area { get; init; }
    public required string UserQuestion { get; init; }
    public required string Explanation { get; init; }
    public required string EvidencePolicy { get; init; }
    public required string DataPolicy { get; init; }
    public string Availability { get; init; } = "Optional local model";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class StabilityFocusItem
{
    public required string Area { get; init; }
    public required string ReliabilityTarget { get; init; }
    public required string EngineeringControl { get; init; }
    public required string FailureModeCovered { get; init; }
    public string Status { get; init; } = "Tracked";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class TestCoverageTarget
{
    public required string Target { get; init; }
    public required string Scenario { get; init; }
    public required string CoveragePlan { get; init; }
    public required string EvidenceRequired { get; init; }
    public string Status { get; init; } = "Planned";
    public RiskLevel Risk { get; init; } = RiskLevel.Medium;
}

public sealed class PerformanceEfficiencyItem
{
    public required string Area { get; init; }
    public required string Optimization { get; init; }
    public required string Budget { get; init; }
    public required string Measurement { get; init; }
    public string Status { get; init; } = "Designed";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class TrustFeatureStatus
{
    public required string Feature { get; init; }
    public required string UserPromise { get; init; }
    public required string Evidence { get; init; }
    public required string Enforcement { get; init; }
    public string Status { get; init; } = "Active";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class VisualizationExpansionItem
{
    public required string Visualization { get; init; }
    public required string Purpose { get; init; }
    public required string DataSource { get; init; }
    public required string Interaction { get; init; }
    public string Status { get; init; } = "Designed";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class PortableToolkitCapability
{
    public required string Capability { get; init; }
    public required string Mode { get; init; }
    public required string WhatItDoes { get; init; }
    public required string SafetyBoundary { get; init; }
    public string Status { get; init; } = "Planned";
    public RiskLevel Risk { get; init; } = RiskLevel.Medium;
}
