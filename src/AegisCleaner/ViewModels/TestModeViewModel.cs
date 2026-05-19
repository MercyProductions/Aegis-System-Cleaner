using System.Collections.ObjectModel;
using AegisCleaner.Models;
using AegisCleaner.Services;
using AegisCleaner.Utilities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class TestModeViewModel(TestEnvironmentService testEnvironmentService) : ViewModelBase
{
    [ObservableProperty]
    private string summary = "Create an isolated fake environment to test cleanup, dry-run manifests, and rollback without touching real system data.";

    public override string Title => "Test Mode";
    public override string Subtitle => "Fake temp files, app leftovers, startup metadata, and registry metadata for safe validation.";

    public ObservableCollection<CleanupCategory> Categories { get; } = [];

    [RelayCommand]
    private async Task CreateEnvironmentAsync()
    {
        Summary = await testEnvironmentService.CreateAsync();
        await ScanAsync();
    }

    [RelayCommand]
    private async Task ScanAsync()
    {
        IsBusy = true;
        try
        {
            var categories = await testEnvironmentService.ScanAsync();
            Categories.Clear();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }

            Summary = $"Test scan found {ByteFormatter.Format(categories.Sum(category => category.RecoverableBytes))} across {categories.Sum(category => category.FileCount)} fake files.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DryRunAsync()
    {
        var result = await testEnvironmentService.DryRunAsync(Categories);
        Summary = $"Dry-run manifest created with {result.FoundFiles} fake files: {result.ManifestPath}";
    }

    [RelayCommand]
    private async Task CleanupAsync()
    {
        var result = await testEnvironmentService.CleanupAsync(Categories);
        Summary = $"Test cleanup moved {result.MovedFiles} fake files into rollback vault. Manifest: {result.ManifestPath}";
        await ScanAsync();
    }
}
