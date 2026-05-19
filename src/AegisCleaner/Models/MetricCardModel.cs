namespace AegisCleaner.Models;

public sealed class MetricCardModel
{
    public required string Title { get; init; }
    public required string Value { get; set; }
    public string Detail { get; set; } = string.Empty;
    public string Accent { get; init; } = "#42C7FF";
}
