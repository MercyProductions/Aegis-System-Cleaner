namespace Aegis.Core.Events;

public sealed class AegisEvent
{
    public required string Topic { get; init; }
    public required string Source { get; init; }
    public string Severity { get; init; } = "Info";
    public string Detail { get; init; } = string.Empty;
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.Now;
    public Dictionary<string, string> Properties { get; init; } = [];
}
