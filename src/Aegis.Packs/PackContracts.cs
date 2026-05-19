using Aegis.Core.Platform;

namespace Aegis.Packs;

public static class PacksModule
{
    public static ModuleDescriptor Descriptor { get; } = new()
    {
        Name = "Aegis.Packs",
        Assembly = "Aegis.Packs",
        Responsibility = "Optional maintenance packs, rules marketplace contracts, pack manifests, and module boundaries.",
        EventTopicPrefix = "packs"
    };
}

public sealed class MaintenancePackDescriptor
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Category { get; init; }
    public required string Summary { get; init; }
    public bool Installed { get; init; }
    public bool LocalOnly { get; init; } = true;
    public string SafetyPolicy { get; init; } = "Dry-run by default; review required before mutation.";
    public string ResourcePolicy { get; init; } = "No resident background service unless the user enables a workflow.";
    public IReadOnlyList<MaintenancePackRule> Rules { get; init; } = [];
    public IReadOnlyList<string> Diagnostics { get; init; } = [];
    public IReadOnlyList<string> StorageAnalyzers { get; init; } = [];
    public IReadOnlyList<string> Recommendations { get; init; } = [];
    public IReadOnlyList<string> AutomationWorkflows { get; init; } = [];
}

public sealed class MaintenancePackRule
{
    public required string Name { get; init; }
    public required string Scope { get; init; }
    public required string Evidence { get; init; }
    public string DefaultAction { get; init; } = "Preview";
    public string RollbackPolicy { get; init; } = "Manifest required";
}

public sealed class MarketplaceRuleTemplate
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required string PackId { get; init; }
    public required string Description { get; init; }
    public string SafetyReview { get; init; } = "Signed manifest, dry-run sample, rollback declaration.";
    public bool Enabled { get; init; }
}
