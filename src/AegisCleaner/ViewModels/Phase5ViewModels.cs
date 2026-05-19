using System.Collections.ObjectModel;
using AegisCleaner.Models;
using AegisCleaner.Services;
using AegisCleaner.Uninstall;
using AegisCleaner.Utilities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class DeviceStateViewModel(DeviceStateEngineService deviceStateEngineService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private DeviceStateSnapshot? snapshot;

    public override string Title => "Unified Device State";
    public override string Subtitle => "Live model of software, startup, services, storage, cache growth, clutter, leftovers, maintenance history, and cleanup trends.";
    public ObservableCollection<MetricCardModel> Metrics { get; } = [];
    public ObservableCollection<DeviceStateFactor> Factors { get; } = [];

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
        try
        {
            Snapshot = await deviceStateEngineService.BuildAsync();
            Metrics.Clear();
            Metrics.Add(new MetricCardModel { Title = "Score", Value = $"{Snapshot.OverallMaintenanceScore}/100", Detail = "Maintenance", Accent = "#42C7FF" });
            Metrics.Add(new MetricCardModel { Title = "Software", Value = Snapshot.InstalledSoftwareCount.ToString(), Detail = "Installed apps", Accent = "#C9D7EA" });
            Metrics.Add(new MetricCardModel { Title = "Startup", Value = Snapshot.StartupEntryCount.ToString(), Detail = "Autoruns", Accent = "#F5C35B" });
            Metrics.Add(new MetricCardModel { Title = "Services", Value = Snapshot.ServiceCount.ToString(), Detail = $"{Snapshot.RiskyServiceCount} review", Accent = "#7C8CFF" });
            Metrics.Add(new MetricCardModel { Title = "Storage", Value = ByteFormatter.Format(Snapshot.StorageUsedBytes), Detail = "Used", Accent = "#42D392" });
            Metrics.Add(new MetricCardModel { Title = "Clutter", Value = ByteFormatter.Format(Snapshot.SystemClutterBytes), Detail = "Recoverable", Accent = "#FF8A4C" });
            Factors.Clear();
            foreach (var factor in Snapshot.Factors)
            {
                Factors.Add(factor);
            }

            Status = Snapshot.EvolutionSummary;
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public sealed partial class PredictiveMaintenanceViewModel(PredictiveMaintenanceService predictiveMaintenanceService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Predictive maintenance forecasts cache growth, app clutter, startup drift, storage exhaustion, duplicate growth, and browser bloat.";

    public override string Title => "Predictive Maintenance";
    public override string Subtitle => "Preventative recommendations, cleanup forecasts, and storage exhaustion warnings.";
    public ObservableCollection<PredictiveMaintenanceRecommendation> Recommendations { get; } = [];

    public async Task LoadAsync()
    {
        if (_loaded)
        {
            return;
        }

        await ForecastAsync();
        _loaded = true;
    }

    [RelayCommand]
    public async Task ForecastAsync()
    {
        IsBusy = true;
        try
        {
            var recs = await predictiveMaintenanceService.ForecastAsync();
            Recommendations.Clear();
            foreach (var rec in recs)
            {
                Recommendations.Add(rec);
            }

            Summary = $"{recs.Count} predictive maintenance recommendations generated.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public sealed partial class AppLifecycleViewModel(AppLifecycleTrackingService appLifecycleTrackingService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Shows what changed on this system across installs, updates, version hints, startup additions, service additions, tasks, and registry changes.";

    public override string Title => "App Lifecycle";
    public override string Subtitle => "Install, uninstall, update, version, dependency, startup, and service lifecycle tracking.";
    public ObservableCollection<AppLifecycleEvent> Events { get; } = [];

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
        var events = await appLifecycleTrackingService.AnalyzeAsync();
        Events.Clear();
        foreach (var item in events)
        {
            Events.Add(item);
        }

        Summary = $"{events.Count} lifecycle events and change hints loaded.";
    }
}

public sealed partial class AppHygieneProfilesViewModel(AppHygieneProfileService appHygieneProfileService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Scores each installed app across storage, startup, background activity, cleanup impact, and leftover risk.";

    public override string Title => "App Hygiene Profiles";
    public override string Subtitle => "Per-app lifecycle hygiene scores and evidence.";
    public ObservableCollection<AppHygieneProfile> Profiles { get; } = [];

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
        var profiles = await appHygieneProfileService.BuildAsync();
        Profiles.Clear();
        foreach (var profile in profiles)
        {
            Profiles.Add(profile);
        }

        Summary = $"{profiles.Count} app hygiene profiles generated.";
    }
}

public sealed partial class RealTimeHygieneMonitorViewModel(RealTimeHygieneMonitoringService monitoringService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Scans for new startup entries, scheduled tasks, runaway cache growth, excessive temp files, installer remnants, and duplicate accumulation.";

    public override string Title => "Real-Time Hygiene Monitor";
    public override string Subtitle => "Live hygiene watch signals with suggested responses.";
    public ObservableCollection<RealTimeHygieneSignal> Signals { get; } = [];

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
        try
        {
            var signals = await monitoringService.ScanAsync();
            Signals.Clear();
            foreach (var signal in signals)
            {
                Signals.Add(signal);
            }

            Summary = $"{signals.Count} live hygiene signals generated.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public sealed partial class MaintenanceTimelineViewModel(MaintenanceTimelineService timelineService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Visual maintenance timeline for installs, removals, updates, cleanups, storage spikes, startup changes, and clutter progression.";

    public override string Title => "Maintenance Timeline";
    public override string Subtitle => "Chronological lifecycle and hygiene events.";
    public ObservableCollection<MaintenanceTimelineEvent> Events { get; } = [];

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
        var events = await timelineService.BuildAsync();
        Events.Clear();
        foreach (var item in events)
        {
            Events.Add(item);
        }

        Summary = $"{events.Count} timeline events loaded.";
    }
}

public sealed partial class AdaptiveCleanupIntelligenceViewModel(AdaptiveCleanupIntelligenceService adaptiveCleanupIntelligenceService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Learns what gets cleaned, what apps create clutter, what categories are safest, and what categories are ignored.";

    public override string Title => "Adaptive Cleanup Intelligence";
    public override string Subtitle => "Behavior-aware recommendations that adapt to local cleanup history.";
    public ObservableCollection<AdaptiveCleanupInsight> Insights { get; } = [];

    public async Task LoadAsync()
    {
        if (_loaded)
        {
            return;
        }

        await LearnAsync();
        _loaded = true;
    }

    [RelayCommand]
    public async Task LearnAsync()
    {
        var insights = await adaptiveCleanupIntelligenceService.LearnAsync();
        Insights.Clear();
        foreach (var insight in insights)
        {
            Insights.Add(insight);
        }

        Summary = $"{insights.Count} adaptive cleanup insights generated.";
    }
}

public sealed class EnvironmentProfilesViewModel(EnvironmentProfileService environmentProfileService) : ViewModelBase
{
    public override string Title => "Environment Profiles";
    public override string Subtitle => "Gaming Rig, Developer Workstation, Streaming PC, Office PC, Low Storage Laptop, and Content Creation Setup profiles.";
    public ObservableCollection<EnvironmentProfile> Profiles { get; } = new(environmentProfileService.GetProfiles());
}

public sealed partial class DeepDependencyMapViewModel(DeepDependencyMappingService dependencyMappingService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private InstalledApp? selectedApp;

    [ObservableProperty]
    private DependencyMap? map;

    public override string Title => "Deep Dependency Map";
    public override string Subtitle => "Relationships between apps, runtimes, services, startup entries, tasks, drivers, and install folders.";
    public ObservableCollection<InstalledApp> Apps { get; } = [];

    public async Task LoadAsync()
    {
        if (_loaded)
        {
            return;
        }

        var apps = await dependencyMappingService.GetAppsAsync();
        Apps.Clear();
        foreach (var app in apps)
        {
            Apps.Add(app);
        }

        SelectedApp = Apps.FirstOrDefault();
        _loaded = true;
    }

    partial void OnSelectedAppChanged(InstalledApp? value)
    {
        _ = BuildAsync(value);
    }

    [RelayCommand]
    private async Task BuildAsync(InstalledApp? app)
    {
        if (app is null)
        {
            return;
        }

        Map = await dependencyMappingService.BuildAsync(app);
        Status = Map?.Summary ?? "Dependency map unavailable";
    }
}

public sealed partial class CleanupSafetyVerificationViewModel(CleanupSafetyVerificationService safetyVerificationService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private CleanupSafetyVerificationResult? result;

    public override string Title => "Cleanup Safety Verification";
    public override string Subtitle => "Validates file ownership, app relationships, critical paths, rollback data, and impact before deletion.";
    public ObservableCollection<CleanupSafetyVerificationItem> Items { get; } = [];

    public async Task LoadAsync()
    {
        if (_loaded)
        {
            return;
        }

        await VerifyAsync();
        _loaded = true;
    }

    [RelayCommand]
    public async Task VerifyAsync()
    {
        IsBusy = true;
        try
        {
            Result = await safetyVerificationService.VerifyAsync();
            Items.Clear();
            foreach (var item in Result.Items)
            {
                Items.Add(item);
            }

            Status = $"{Result.ApprovedCount} approved, {Result.BlockedCount} blocked, {ByteFormatter.Format(Result.EstimatedRecoverableBytes)} estimated recoverable.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public sealed class AdvancedAutomationStudioViewModel(AdvancedAutomationStudioService automationStudioService) : ViewModelBase
{
    public override string Title => "Automation Studio";
    public override string Subtitle => "IF/THEN maintenance workflows with dry-run-first safety and confirmation gates.";
    public ObservableCollection<AutomationStudioRule> Rules { get; } = new(automationStudioService.GetRules());
}

public sealed class PluginArchitectureViewModel(PluginArchitectureService pluginArchitectureService) : ViewModelBase
{
    public override string Title => "Plugin Architecture";
    public override string Subtitle => "Plugin packs for launchers, developer environments, browsers, creative software, storage analyzers, and runtimes.";
    public ObservableCollection<PluginDescriptor> Plugins { get; } = new(pluginArchitectureService.GetPlugins());
}

public sealed class CrossAegisIntegrationViewModel(CrossAegisIntegrationService crossAegisIntegrationService) : ViewModelBase
{
    public override string Title => "Cross-Aegis Integration";
    public override string Subtitle => "Shared health history, maintenance insights, system intelligence, and cleanup analytics across Aegis tools.";
    public ObservableCollection<CrossAegisIntegrationStatus> Integrations { get; } = new(crossAegisIntegrationService.GetStatuses());
}
