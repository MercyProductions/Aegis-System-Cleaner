using System.Collections.ObjectModel;
using AegisCleaner.Models;
using AegisCleaner.Services;
using AegisCleaner.Utilities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class AppBloatViewModel(
    AppBloatAnalysisService appBloatAnalysisService,
    ReportingService reportingService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Analyze installed apps for disk usage, background activity, startup impact, crash hints, update age, and leftover risk.";

    [ObservableProperty]
    private string reportStatus = "App bloat reports are local Markdown exports.";

    [ObservableProperty]
    private AppBloatProfile? selectedProfile;

    [ObservableProperty]
    private AppBloatProfile? profileDetail;

    public override string Title => "App Bloat Analysis";
    public override string Subtitle => "Software health scoring, deep app profiles, evidence, rollback posture, and cleanup recommendations.";

    public ObservableCollection<AppBloatProfile> Profiles { get; } = [];

    public async Task LoadAsync()
    {
        if (_loaded)
        {
            return;
        }

        await AnalyzeAsync();
        _loaded = true;
    }

    partial void OnSelectedProfileChanged(AppBloatProfile? value)
    {
        if (value is not null)
        {
            _ = LoadProfileDetailAsync(value.App);
        }
    }

    [RelayCommand]
    public async Task AnalyzeAsync()
    {
        IsBusy = true;
        Status = "Scoring installed software...";
        try
        {
            var profiles = await appBloatAnalysisService.AnalyzeAppsAsync();
            Profiles.Clear();
            foreach (var profile in profiles)
            {
                Profiles.Add(profile);
            }

            SelectedProfile = profiles.FirstOrDefault();
            Summary = $"{profiles.Count} installed apps scored. Lowest-health apps are sorted first for review.";
            Status = "App bloat analysis ready";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ExportReportAsync()
    {
        var result = await reportingService.ExportAppBloatReportAsync(Profiles);
        ReportStatus = result.Summary;
    }

    private async Task LoadProfileDetailAsync(InstalledApp app)
    {
        Status = $"Building deep profile for {app.Name}...";
        var detail = await appBloatAnalysisService.BuildProfileAsync(app);
        ProfileDetail = detail;
        Status = $"{app.Name}: health {detail.SoftwareHealthScore}/100, {ByteFormatter.Format(detail.DiskUsageBytes)} estimated footprint";
    }
}
