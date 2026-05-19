using Aegis.Core.Platform;

namespace Aegis.Cleanup;

public static class CleanupModule
{
    public static ModuleDescriptor Descriptor { get; } = new()
    {
        Name = "Aegis.Cleanup",
        Assembly = "Aegis.Cleanup",
        Responsibility = "Cleanup engine, file analysis, residual scanning, safety verification.",
        EventTopicPrefix = "cleanup"
    };
}

public sealed class CleanupCandidateContract
{
    public required string Category { get; init; }
    public required string Path { get; init; }
    public long Bytes { get; init; }
    public string OwnershipEvidence { get; init; } = "Unknown";
    public string SafetyDecision { get; init; } = "Preview only";
}
