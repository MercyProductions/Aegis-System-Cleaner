namespace Aegis.Core.Reliability;

public sealed class OperationJournal
{
    private readonly List<OperationJournalEntry> _entries = [];

    public IReadOnlyList<OperationJournalEntry> Entries => _entries;

    public OperationJournalEntry Begin(string area, string action, string rollbackPlan)
    {
        var entry = new OperationJournalEntry
        {
            OperationId = Guid.NewGuid().ToString("N"),
            Area = area,
            Action = action,
            RollbackPlan = rollbackPlan,
            Status = "Started"
        };
        _entries.Add(entry);
        return entry;
    }

    public void Complete(string operationId, string summary)
    {
        var entry = _entries.LastOrDefault(item => item.OperationId == operationId);
        if (entry is null)
        {
            return;
        }

        entry.Status = "Completed";
        entry.CompletedAt = DateTimeOffset.Now;
        entry.Summary = summary;
    }
}

public sealed class OperationJournalEntry
{
    public required string OperationId { get; init; }
    public required string Area { get; init; }
    public required string Action { get; init; }
    public string RollbackPlan { get; init; } = string.Empty;
    public string Status { get; set; } = "Started";
    public string Summary { get; set; } = string.Empty;
    public DateTimeOffset StartedAt { get; init; } = DateTimeOffset.Now;
    public DateTimeOffset? CompletedAt { get; set; }
}
