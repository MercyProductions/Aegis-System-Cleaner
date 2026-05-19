using System.Collections.ObjectModel;
using AegisCleaner.Cleanup;
using AegisCleaner.Models;
using AegisCleaner.Services;
using AegisCleaner.Utilities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class SmartCleanupViewModel(CleanupScanService cleanupScanService, ReportingService reportingService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string totalRecoverable = "Not scanned";

    [ObservableProperty]
    private string executionLog = "Run a scan to preview exact categories before any cleanup.";

    [ObservableProperty]
    private string beforeCleanup = "Before: not scanned";

    [ObservableProperty]
    private string afterCleanup = "After: no cleanup executed";

    [ObservableProperty]
    private CleanupCategory? selectedCategory;

    [ObservableProperty]
    private string reportStatus = "Reports are local Markdown files.";

    public override string Title => "Smart Cleanup";
    public override string Subtitle => "Exact categories, recoverable size, risk, explanations, preview paths, and rollback-first execution.";

    public ObservableCollection<CleanupCategory> Categories { get; } = [];
    public ObservableCollection<CleanupFilePreview> CategoryPreviewFiles { get; } = [];

    public async Task LoadAsync()
    {
        if (_loaded)
        {
            return;
        }

        await ScanAsync();
        _loaded = true;
    }

    [RelayCommand]
    public async Task ScanAsync()
    {
        IsBusy = true;
        Status = "Scanning safe cleanup categories...";
        try
        {
            var categories = await cleanupScanService.ScanAsync();
            Categories.Clear();
            foreach (var category in categories.OrderByDescending(category => category.RecoverableBytes))
            {
                Categories.Add(category);
            }

            TotalRecoverable = ByteFormatter.Format(categories.Sum(category => category.RecoverableBytes));
            BeforeCleanup = $"Before: {TotalRecoverable} recoverable across {categories.Sum(category => category.FileCount)} validated files";
            SelectedCategory = Categories.FirstOrDefault();
            ExecutionLog = "Preview ready. Safe-default categories are selected; medium/high risk categories require deliberate review.";
            Status = "Cleanup preview ready";
        }
        finally
        {
            IsBusy = false;
        }
    }

    partial void OnSelectedCategoryChanged(CleanupCategory? value)
    {
        CategoryPreviewFiles.Clear();
        if (value is null)
        {
            return;
        }

        foreach (var file in value.PreviewFiles.Take(300))
        {
            CategoryPreviewFiles.Add(file);
        }
    }

    [RelayCommand]
    private async Task DryRunAsync()
    {
        IsBusy = true;
        Status = "Writing dry-run manifest...";
        try
        {
            var result = await cleanupScanService.DryRunSelectedAsync(Categories);
            ExecutionLog = $"Dry-run manifest saved: {result.ManifestPath}{Environment.NewLine}{result.FoundFiles} files, {ByteFormatter.Format(result.FoundBytes)} queued for review.";
            Status = "Dry-run complete";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CleanupSelectedAsync()
    {
        IsBusy = true;
        Status = "Moving selected cleanup files into rollback vault...";
        try
        {
            var result = await cleanupScanService.CleanupSelectedAsync(Categories);
            ExecutionLog = $"Cleanup batch {result.BatchId}{Environment.NewLine}Manifest: {result.ManifestPath}{Environment.NewLine}Moved {result.MovedFiles}/{result.FoundFiles} files ({ByteFormatter.Format(result.MovedBytes)}). Skipped {result.SkippedFiles}.";
            AfterCleanup = $"After: moved {ByteFormatter.Format(result.MovedBytes)} into rollback vault";
            await ScanAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ExportReportAsync()
    {
        var result = await reportingService.ExportCleanupReportAsync(Categories, ExecutionLog);
        ReportStatus = result.Summary;
    }
}
