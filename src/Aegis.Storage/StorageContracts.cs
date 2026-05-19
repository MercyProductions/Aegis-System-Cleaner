using Aegis.Core.Platform;

namespace Aegis.Storage;

public static class StorageModule
{
    public static ModuleDescriptor Descriptor { get; } = new()
    {
        Name = "Aegis.Storage",
        Assembly = "Aegis.Storage",
        Responsibility = "Disk analysis, treemaps, duplicate detection, growth tracking.",
        EventTopicPrefix = "storage"
    };
}

public sealed class StorageGrowthSignal
{
    public required string Volume { get; init; }
    public long UsedBytes { get; init; }
    public long DeltaBytes { get; init; }
    public string Recommendation { get; init; } = "Analyze growth.";
}
