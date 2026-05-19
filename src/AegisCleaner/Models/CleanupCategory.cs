using CommunityToolkit.Mvvm.ComponentModel;

namespace AegisCleaner.Models;

public sealed partial class CleanupCategory : ObservableObject
{
    [ObservableProperty]
    private bool isSelected;

    public required string Name { get; init; }
    public required string CategoryKey { get; init; }
    public required string Description { get; init; }
    public required string Explanation { get; init; }
    public required RiskLevel Risk { get; init; }
    public required CleanupSafety Safety { get; init; }
    public long RecoverableBytes { get; set; }
    public int FileCount { get; set; }
    public int PreviewLimit { get; set; } = 5000;
    public bool IsPathValidated { get; set; }
    public string ValidationSummary { get; set; } = "Not validated";
    public string LocationSummary { get; set; } = "Not scanned yet";
    public List<string> PathSamples { get; } = [];
    public List<string> SafeRoots { get; } = [];
    public List<CleanupFilePreview> PreviewFiles { get; } = [];
}

public sealed class CleanupFilePreview
{
    public required string CategoryKey { get; init; }
    public required string CategoryName { get; init; }
    public required string Path { get; init; }
    public long Bytes { get; init; }
    public DateTime LastWriteTime { get; init; }
    public RiskLevel Risk { get; init; }
    public string Reason { get; init; } = "Cleanup candidate";
    public bool WillRemove { get; init; } = true;
    public string SafetyDecision { get; init; } = "Validated safe cache/temp path";
}

public sealed class CleanupExecutionResult
{
    public required string BatchId { get; init; }
    public required string ManifestPath { get; init; }
    public int FoundFiles { get; init; }
    public int MovedFiles { get; init; }
    public int SkippedFiles { get; init; }
    public long FoundBytes { get; init; }
    public long MovedBytes { get; init; }
    public IReadOnlyList<string> SkippedPaths { get; init; } = [];
}

public sealed class CleanupManifest
{
    public required string BatchId { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.Now;
    public required string Mode { get; init; }
    public List<CleanupManifestItem> Items { get; init; } = [];
    public List<string> SkippedPaths { get; init; } = [];
}

public sealed class CleanupManifestItem
{
    public required string CategoryKey { get; init; }
    public required string CategoryName { get; init; }
    public required string SourcePath { get; init; }
    public string VaultPath { get; init; } = string.Empty;
    public long Bytes { get; init; }
    public DateTime LastWriteTime { get; init; }
    public string Status { get; init; } = "Previewed";
}
