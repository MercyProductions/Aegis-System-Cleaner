using Aegis.Core.Platform;

namespace Aegis.Software;

public static class SoftwareModule
{
    public static ModuleDescriptor Descriptor { get; } = new()
    {
        Name = "Aegis.Software",
        Assembly = "Aegis.Software",
        Responsibility = "Installed apps, lifecycle tracking, dependency mapping, uninstall intelligence.",
        EventTopicPrefix = "software"
    };
}

public sealed class SoftwareLifecycleSignal
{
    public required string AppName { get; init; }
    public required string ChangeType { get; init; }
    public string Evidence { get; init; } = string.Empty;
}
