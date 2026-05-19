using Aegis.Core.Platform;

namespace Aegis.Diagnostics;

public static class DiagnosticsModule
{
    public static ModuleDescriptor Descriptor { get; } = new()
    {
        Name = "Aegis.Diagnostics",
        Assembly = "Aegis.Diagnostics",
        Responsibility = "Health scoring, startup analysis, service analysis, trend analysis.",
        EventTopicPrefix = "diagnostics"
    };
}

public sealed class HealthScoreContract
{
    public required string Area { get; init; }
    public int Score { get; init; }
    public string Evidence { get; init; } = string.Empty;
}
