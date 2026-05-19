using System.Collections.ObjectModel;
using AegisCleaner.Models;
using AegisCleaner.Monitoring;
using AegisCleaner.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class StartupManagerViewModel(StartupService startupService, ReportingService reportingService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string reportStatus = "Startup impact reports are local Markdown exports.";

    public override string Title => "Startup Manager";
    public override string Subtitle => "Startup apps, autorun locations, stale references, impact labels, and safe disable guidance.";

    public ObservableCollection<StartupEntry> Entries { get; } = [];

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
    public async Task RefreshAsync()
    {
        IsBusy = true;
        Status = "Analyzing startup entries...";
        try
        {
            var entries = await startupService.AnalyzeAsync();
            Entries.Clear();
            foreach (var entry in entries)
            {
                Entries.Add(entry);
            }

            Status = $"{entries.Count} startup entries analyzed";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ExportReportAsync()
    {
        var result = await reportingService.ExportStartupImpactReportAsync(Entries);
        ReportStatus = result.Summary;
    }
}
