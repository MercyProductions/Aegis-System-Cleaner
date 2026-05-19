using Aegis.Core.Platform;

namespace Aegis.Rollback;

public static class RollbackModule
{
    public static ModuleDescriptor Descriptor { get; } = new()
    {
        Name = "Aegis.Rollback",
        Assembly = "Aegis.Rollback",
        Responsibility = "Restore system, undo engine, snapshot management.",
        EventTopicPrefix = "rollback"
    };
}

public sealed class RollbackCheckpointContract
{
    public required string CheckpointId { get; init; }
    public required string Area { get; init; }
    public string ManifestPath { get; init; } = string.Empty;
    public bool Verified { get; init; }
}
