using Aegis.Core.Platform;

namespace Aegis.Automation;

public static class AutomationModule
{
    public static ModuleDescriptor Descriptor { get; } = new()
    {
        Name = "Aegis.Automation",
        Assembly = "Aegis.Automation",
        Responsibility = "Scheduled maintenance, workflow engine, rules system.",
        EventTopicPrefix = "automation"
    };
}

public sealed class WorkflowRuleContract
{
    public required string Name { get; init; }
    public required string Condition { get; init; }
    public IReadOnlyList<string> Actions { get; init; } = [];
    public bool RequiresRollbackCheckpoint { get; init; } = true;
}
