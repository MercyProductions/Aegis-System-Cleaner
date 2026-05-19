using System.Collections.ObjectModel;
using AegisCleaner.Monitoring;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class InstallMonitorViewModel(InstallMonitoringService installMonitoringService) : ViewModelBase, IAsyncLoadable
{
    [ObservableProperty]
    private string summary = "Capture a baseline before installing software. Capture again after install to identify new apps and filesystem hints.";

    public override string Title => "Install Monitoring";
    public override string Subtitle => "Tracks installed-app snapshots, watched folders, and registry hint locations for cleaner future uninstalls.";

    public ObservableCollection<string> NewApps { get; } = [];

    public Task LoadAsync()
    {
        return RefreshDiffAsync();
    }

    [RelayCommand]
    private async Task CaptureSnapshotAsync()
    {
        IsBusy = true;
        try
        {
            var result = await installMonitoringService.CaptureSnapshotAsync();
            Summary = $"{result.Summary} Snapshot: {result.ReportPath}";
            await RefreshDiffAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RefreshDiffAsync()
    {
        var newApps = await installMonitoringService.DetectNewAppsSinceLastSnapshotAsync();
        NewApps.Clear();
        foreach (var app in newApps)
        {
            NewApps.Add(app);
        }
    }
}
