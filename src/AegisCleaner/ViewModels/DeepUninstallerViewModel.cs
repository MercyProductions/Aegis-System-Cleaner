using System.Collections.ObjectModel;
using AegisCleaner.Data;
using AegisCleaner.Models;
using AegisCleaner.Uninstall;
using AegisCleaner.Utilities;
using AegisCleaner.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class DeepUninstallerViewModel(
    InstalledAppsService installedAppsService,
    LeftoverScannerService leftoverScannerService,
    AppDataStore store,
    ReportingService reportingService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private InstalledApp? selectedApp;

    [ObservableProperty]
    private string appSummary = "Load installed apps to begin uninstall intelligence.";

    [ObservableProperty]
    private string uninstallPlan = "Aegis launches native uninstallers only after review, then runs leftover analysis.";

    [ObservableProperty]
    private string reportStatus = "Uninstall reports include app metadata, plan, and leftovers.";

    public override string Title => "Deep Uninstaller";
    public override string Subtitle => "Installed app inventory, native uninstall planning, and post-uninstall leftover analysis.";

    public ObservableCollection<InstalledApp> Apps { get; } = [];
    public ObservableCollection<LeftoverFinding> Leftovers { get; } = [];

    public async Task LoadAsync()
    {
        if (_loaded)
        {
            return;
        }

        await LoadAppsAsync();
        _loaded = true;
    }

    [RelayCommand]
    public async Task LoadAppsAsync()
    {
        IsBusy = true;
        Status = "Reading installed application inventory...";
        try
        {
            var apps = await installedAppsService.GetInstalledAppsAsync();
            Apps.Clear();
            foreach (var app in apps)
            {
                Apps.Add(app);
            }

            AppSummary = $"{apps.Count} installed applications detected. MSI, EXE, and Store-style records are labeled where possible.";
            SelectedApp ??= Apps.FirstOrDefault();
            Status = "Application inventory ready";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AnalyzeSelectedAsync()
    {
        if (SelectedApp is null)
        {
            return;
        }

        IsBusy = true;
        Status = $"Analyzing leftovers for {SelectedApp.Name}...";
        try
        {
            var leftovers = await leftoverScannerService.ScanAppLeftoversAsync(SelectedApp);
            Leftovers.Clear();
            foreach (var finding in leftovers)
            {
                Leftovers.Add(finding);
            }

            UninstallPlan = leftovers.Count == 0
                ? "No obvious leftover candidates found. Native uninstaller should still be used before any cleanup."
                : $"{leftovers.Count} review-only leftover candidates found. Nothing is removed automatically.";
            await store.LogActionAsync("Uninstall", "Leftover analysis", $"{SelectedApp.Name}: {leftovers.Count} candidates.", true);
            Status = "Leftover analysis complete";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RecordUninstallPlanAsync()
    {
        if (SelectedApp is null)
        {
            return;
        }

        var command = string.IsNullOrWhiteSpace(SelectedApp.UninstallCommand)
            ? "No native uninstall command registered."
            : SelectedApp.UninstallCommand;
        UninstallPlan = $"Native uninstall command prepared for review:{Environment.NewLine}{command}{Environment.NewLine}{Environment.NewLine}After uninstall, run Leftover Analysis before removing remnants.";
        await store.LogActionAsync("Uninstall", "Prepared uninstall plan", $"{SelectedApp.Name} | {command}", true);
    }

    [RelayCommand]
    private async Task ExportReportAsync()
    {
        var result = await reportingService.ExportUninstallReportAsync(SelectedApp, Leftovers, UninstallPlan);
        ReportStatus = result.Summary;
    }

    public string FormatSize(long bytes) => ByteFormatter.Format(bytes);
}
