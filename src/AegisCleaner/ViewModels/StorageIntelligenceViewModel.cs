using System.Collections.ObjectModel;
using AegisCleaner.Models;
using AegisCleaner.Services;
using AegisCleaner.Utilities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class StorageIntelligenceViewModel(StorageAnalysisService storageAnalysisService, ReportingService reportingService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string storageSummary = "Analyze storage to build disk graph, large file list, duplicate candidates, and archive opportunities.";

    [ObservableProperty]
    private string reportStatus = "Storage reports are local Markdown exports.";

    public override string Title => "Storage Intelligence";
    public override string Subtitle => "Disk usage graph, treemap, largest files, duplicates, old installers, archives, and cache growth tracking.";

    public ObservableCollection<StorageSlice> DriveSlices { get; } = [];
    public ObservableCollection<StorageItem> LargeFiles { get; } = [];
    public ObservableCollection<FolderSizeItem> LargestFolders { get; } = [];
    public ObservableCollection<StorageItem> OldInstallers { get; } = [];
    public ObservableCollection<FolderSizeItem> GameLauncherCaches { get; } = [];
    public ObservableCollection<DuplicateGroup> DuplicateGroups { get; } = [];
    public ObservableCollection<Recommendation> Recommendations { get; } = [];

    public async Task LoadAsync()
    {
        if (_loaded)
        {
            return;
        }

        await AnalyzeAsync();
        _loaded = true;
    }

    [RelayCommand]
    public async Task AnalyzeAsync()
    {
        IsBusy = true;
        Status = "Analyzing storage...";
        try
        {
            var slices = await storageAnalysisService.GetDriveSlicesAsync();
            var largeFiles = await storageAnalysisService.FindLargeFilesAsync();
            var largestFolders = await storageAnalysisService.FindLargestFoldersAsync();
            var oldInstallers = await storageAnalysisService.FindOldInstallersAsync();
            var launcherCaches = await storageAnalysisService.FindGameLauncherCachesAsync();
            var duplicates = await storageAnalysisService.FindDuplicatesAsync();
            var recommendations = storageAnalysisService.BuildStorageRecommendations(largeFiles, duplicates, launcherCaches);

            DriveSlices.Clear();
            foreach (var slice in slices)
            {
                DriveSlices.Add(slice);
            }

            LargeFiles.Clear();
            foreach (var item in largeFiles)
            {
                LargeFiles.Add(item);
            }

            LargestFolders.Clear();
            foreach (var item in largestFolders)
            {
                LargestFolders.Add(item);
            }

            OldInstallers.Clear();
            foreach (var item in oldInstallers)
            {
                OldInstallers.Add(item);
            }

            GameLauncherCaches.Clear();
            foreach (var item in launcherCaches)
            {
                GameLauncherCaches.Add(item);
            }

            DuplicateGroups.Clear();
            foreach (var group in duplicates)
            {
                DuplicateGroups.Add(group);
            }

            Recommendations.Clear();
            foreach (var recommendation in recommendations)
            {
                Recommendations.Add(recommendation);
            }

            StorageSummary = $"{ByteFormatter.Format(slices.Sum(slice => slice.Bytes))} used across ready drives. {largestFolders.Count} large folders, {duplicates.Count} duplicate groups, {oldInstallers.Count} old installers, and {launcherCaches.Count} launcher caches surfaced.";
            Status = "Storage analysis ready";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ExportReportAsync()
    {
        var result = await reportingService.ExportStorageReportAsync(LargestFolders, LargeFiles, DuplicateGroups, OldInstallers, GameLauncherCaches);
        ReportStatus = result.Summary;
    }
}
