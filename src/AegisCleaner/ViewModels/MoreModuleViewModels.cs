using System.Collections.ObjectModel;
using AegisCleaner.Data;
using AegisCleaner.Models;
using AegisCleaner.Services;
using AegisCleaner.Utilities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class DuplicateFinderViewModel(StorageAnalysisService storageAnalysisService) : ViewModelBase
{
    [ObservableProperty]
    private string summary = "Duplicate detection uses size comparison followed by hashing. Nothing is auto-deleted.";

    public override string Title => "Duplicate Finder";
    public override string Subtitle => "Duplicate videos, images, installers, and archives with age, paths, previews, and manual decisions.";
    public ObservableCollection<DuplicateGroup> DuplicateGroups { get; } = [];

    [RelayCommand]
    private async Task ScanAsync()
    {
        IsBusy = true;
        try
        {
            var groups = await storageAnalysisService.FindDuplicatesAsync();
            DuplicateGroups.Clear();
            foreach (var group in groups)
            {
                DuplicateGroups.Add(group);
            }

            Summary = $"{groups.Count} duplicate groups found. Aegis recommends keeping newest or canonical files after user review.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public sealed partial class LargeFileAnalyzerViewModel(StorageAnalysisService storageAnalysisService) : ViewModelBase
{
    [ObservableProperty]
    private string summary = "Largest-file analysis highlights old installers, archives, media, and storage pressure.";

    public override string Title => "Large File Analyzer";
    public override string Subtitle => "Largest files, old installers, archive candidates, and game/developer storage pressure.";
    public ObservableCollection<StorageItem> Files { get; } = [];

    [RelayCommand]
    private async Task ScanAsync()
    {
        IsBusy = true;
        try
        {
            var files = await storageAnalysisService.FindLargeFilesAsync();
            Files.Clear();
            foreach (var file in files)
            {
                Files.Add(file);
            }

            Summary = $"{files.Count} large files surfaced. User content is analysis-only and never cleaned automatically.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public sealed partial class HistoryRollbackViewModel(AppDataStore store, SafetyService safetyService) : ViewModelBase, IAsyncLoadable
{
    [ObservableProperty]
    private string undoStatus = "Rollback history is ready.";

    public override string Title => "History & Rollback";
    public override string Subtitle => "Local SQLite action history, rollback vault records, cleanup undo posture, and transparency logs.";
    public ObservableCollection<ActionLogEntry> Entries { get; } = [];
    public ObservableCollection<RollbackRecord> RollbackEntries { get; } = [];

    public async Task LoadAsync()
    {
        await RefreshAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsBusy = true;
        try
        {
            var entries = await store.GetRecentActionsAsync(80);
            Entries.Clear();
            foreach (var entry in entries)
            {
                Entries.Add(entry);
            }

            var rollbackEntries = await store.GetRollbackHistoryAsync(80);
            RollbackEntries.Clear();
            foreach (var entry in rollbackEntries)
            {
                RollbackEntries.Add(entry);
            }

            Status = $"{entries.Count} recent actions and {rollbackEntries.Count} rollback records loaded";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task UndoLastActionAsync()
    {
        IsBusy = true;
        try
        {
            UndoStatus = await safetyService.UndoLastActionAsync();
            await RefreshAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public sealed class ModuleWorkspaceViewModel : ViewModelBase
{
    public ModuleWorkspaceViewModel(string title, string subtitle, IReadOnlyList<ModuleTableRow> rows)
    {
        Title = title;
        Subtitle = subtitle;
        foreach (var row in rows)
        {
            Rows.Add(row);
        }

        Metrics.Add(new MetricCardModel { Title = "Safety", Value = "Preview", Detail = "No silent changes", Accent = "#42D392" });
        Metrics.Add(new MetricCardModel { Title = "Rollback", Value = "Ready", Detail = "Logged operations", Accent = "#42C7FF" });
        Metrics.Add(new MetricCardModel { Title = "Mode", Value = "Local", Detail = "No telemetry required", Accent = "#C9D7EA" });
    }

    public override string Title { get; }
    public override string Subtitle { get; }
    public ObservableCollection<MetricCardModel> Metrics { get; } = [];
    public ObservableCollection<ModuleTableRow> Rows { get; } = [];
}
