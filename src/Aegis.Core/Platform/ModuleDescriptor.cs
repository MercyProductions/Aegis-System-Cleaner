namespace Aegis.Core.Platform;

public sealed class ModuleDescriptor
{
    public required string Name { get; init; }
    public required string Assembly { get; init; }
    public required string Responsibility { get; init; }
    public string EventTopicPrefix { get; init; } = "aegis";
    public bool SupportsOfflineMode { get; init; } = true;
}
