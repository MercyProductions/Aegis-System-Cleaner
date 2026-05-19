using System.Collections.ObjectModel;
using AegisCleaner.Models;
using AegisCleaner.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class SmartWatcherViewModel(
    SmartWatcherService smartWatcherService,
    ReportingService reportingService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Smart Watcher looks for new apps, startup changes, scheduled-task changes, cache growth, and cleanup signals.";

    [ObservableProperty]
    private string reportStatus = "Watcher reports are local Markdown exports.";

    public override string Title => "Smart Watcher";
    public override string Subtitle => "Proactive hygiene signals for installs, autoruns, scheduled tasks, cache growth, and leftover risk.";

    public ObservableCollection<WatcherSignal> Signals { get; } = [];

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
        Status = "Scanning watcher signals...";
        try
        {
            var signals = await smartWatcherService.ScanAsync();
            Signals.Clear();
            foreach (var signal in signals)
            {
                Signals.Add(signal);
            }

            Summary = $"{signals.Count} watcher signals generated from install snapshots, startup inventory, scheduled task timestamps, and cleanup growth.";
            Status = "Smart Watcher ready";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ExportReportAsync()
    {
        var result = await reportingService.ExportWatcherReportAsync(Signals);
        ReportStatus = result.Summary;
    }
}
