namespace AegisCleaner.Models;

public sealed class StorageItem
{
    public required string Name { get; init; }
    public required string Path { get; init; }
    public long Bytes { get; init; }
    public DateTime LastWriteTime { get; init; }
    public string Kind { get; init; } = "File";
    public string Recommendation { get; init; } = "Review";
}

public sealed class DuplicateGroup
{
    public required string Fingerprint { get; init; }
    public long BytesEach { get; init; }
    public long RecoverableBytes { get; init; }
    public List<StorageItem> Files { get; init; } = [];
}

public sealed class RepairToolDefinition
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string Command { get; init; }
    public bool RequiresElevation { get; init; }
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}

public sealed class ActionLogEntry
{
    public long Id { get; init; }
    public DateTime Timestamp { get; init; }
    public required string Area { get; init; }
    public required string Action { get; init; }
    public required string Detail { get; init; }
    public bool Reversible { get; init; }
}

public sealed class RollbackRecord
{
    public long Id { get; init; }
    public string BatchId { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; }
    public required string SourcePath { get; init; }
    public required string VaultPath { get; init; }
    public required string Area { get; init; }
    public string ManifestPath { get; init; } = string.Empty;
    public bool Restored { get; init; }
}

public sealed class InstallSnapshot
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public List<string> InstalledAppKeys { get; init; } = [];
    public List<string> WatchedFiles { get; init; } = [];
    public List<string> RegistryHints { get; init; } = [];
}

public sealed class FolderSizeItem
{
    public required string Path { get; init; }
    public required string Name { get; init; }
    public long Bytes { get; init; }
    public int FileCount { get; init; }
    public string Recommendation { get; init; } = "Review";
}

public sealed class ReportExportResult
{
    public required string ReportPath { get; init; }
    public required string Summary { get; init; }
}

public sealed class ModuleTableRow
{
    public required string Name { get; init; }
    public required string Detail { get; init; }
    public string Status { get; init; } = "Ready";
    public string Impact { get; init; } = "Low";
    public RiskLevel Risk { get; init; } = RiskLevel.Low;
}
