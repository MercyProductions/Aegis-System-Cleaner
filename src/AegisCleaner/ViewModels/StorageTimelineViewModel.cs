using System.Collections.ObjectModel;
using AegisCleaner.Models;
using AegisCleaner.Services;
using AegisCleaner.Utilities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class StorageTimelineViewModel(
    StorageTimelineService storageTimelineService,
    ReportingService reportingService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Capture snapshots to track disk usage, cache growth, large-folder movement, and cleanup history over time.";

    [ObservableProperty]
    private string reportStatus = "Storage growth reports are local Markdown exports.";

    public override string Title => "Storage Timeline";
    public override string Subtitle => "Disk usage over time, cache growth, app storage growth hints, large folder changes, and cleanup history.";

    public ObservableCollection<StorageTimelinePoint> Points { get; } = [];

    public async Task LoadAsync()
    {
        if (_loaded)
        {
            return;
        }

        await RefreshAsync();
        _loaded = true;
    }

    [RelayCommand]
    public async Task CaptureSnapshotAsync()
    {
        IsBusy = true;
        Status = "Capturing storage timeline snapshot...";
        try
        {
            var points = await storageTimelineService.CaptureAndLoadAsync();
            SetPoints(points);
            Status = "Storage timeline snapshot captured";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        var points = await storageTimelineService.LoadAsync();
        SetPoints(points);
    }

    [RelayCommand]
    private async Task ExportReportAsync()
    {
        var result = await reportingService.ExportStorageGrowthReportAsync(Points);
        ReportStatus = result.Summary;
    }

    private void SetPoints(IReadOnlyList<StorageTimelinePoint> points)
    {
        Points.Clear();
        foreach (var point in points)
        {
            Points.Add(point);
        }

        var latest = points.LastOrDefault();
        Summary = latest is null
            ? "No storage timeline snapshots yet. Capture one to start the history."
            : $"{points.Count} snapshots tracked. Latest disk usage {ByteFormatter.Format(latest.DiskUsedBytes)}, recoverable {ByteFormatter.Format(latest.RecoverableBytes)}, cache {ByteFormatter.Format(latest.CacheBytes)}.";
    }
}
