using System.Collections.ObjectModel;
using AegisCleaner.Models;
using AegisCleaner.Services;
using AegisCleaner.Uninstall;
using AegisCleaner.Utilities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class CorrelationEngineViewModel(CorrelationEngineService correlationEngineService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Correlates startup slowdown, cache growth, app installs, disk spikes, services, leftovers, browser bloat, and game cache growth.";

    public override string Title => "Correlation Engine";
    public override string Subtitle => "Root-cause recommendations, cleanup chains, and impact analysis from connected hygiene signals.";
    public ObservableCollection<CorrelationFinding> Findings { get; } = [];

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
        Status = "Correlating system hygiene signals...";
        try
        {
            var findings = await correlationEngineService.AnalyzeAsync();
            Findings.Clear();
            foreach (var finding in findings)
            {
                Findings.Add(finding);
            }

            Summary = $"{findings.Count} correlation findings generated across cleanup, storage, startup, software, install, and residual signals.";
            Status = "Correlation analysis ready";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public sealed partial class DeviceHygieneScoreViewModel(DeviceHygieneScoringService scoringService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private DeviceHygieneScore? score;

    public override string Title => "Device Hygiene Score";
    public override string Subtitle => "Storage, startup, software, background load, cleanup, app bloat, privacy, and overall maintenance scoring.";
    public ObservableCollection<MetricCardModel> Metrics { get; } = [];
    public ObservableCollection<Recommendation> Recommendations { get; } = [];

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
        Status = "Scoring device hygiene...";
        try
        {
            Score = await scoringService.ScoreAsync();
            Metrics.Clear();
            Metrics.Add(Metric("Overall", Score.Overall, "Device Maintenance Score", "#42C7FF"));
            Metrics.Add(Metric("Storage", Score.StorageHealth, "Storage Health", "#42D392"));
            Metrics.Add(Metric("Startup", Score.StartupEfficiency, "Startup Efficiency", "#F5C35B"));
            Metrics.Add(Metric("Software", Score.SoftwareHygiene, "Software Hygiene", "#C9D7EA"));
            Metrics.Add(Metric("Load", Score.BackgroundLoad, "Background Load", "#7C8CFF"));
            Metrics.Add(Metric("Cleanup", Score.CleanupStatus, "Cleanup Status", "#8CE8C7"));
            Metrics.Add(Metric("App Bloat", Score.AppBloat, "App Bloat", "#FF8A4C"));
            Metrics.Add(Metric("Privacy", Score.PrivacyHygiene, "Privacy Hygiene", "#42C7FF"));

            Recommendations.Clear();
            foreach (var recommendation in Score.Recommendations)
            {
                Recommendations.Add(recommendation);
            }

            Status = Score.Summary;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static MetricCardModel Metric(string title, int score, string detail, string accent)
    {
        return new MetricCardModel { Title = title, Value = $"{score}/100", Detail = detail, Accent = accent };
    }
}

public sealed partial class InstallationTrackingViewModel(InstallationTrackingService installationTrackingService) : ViewModelBase, IAsyncLoadable
{
    [ObservableProperty]
    private string summary = "Enhanced snapshots compare app installs, registry additions, startup changes, services, scheduled tasks, and shell extensions.";

    public override string Title => "Installation Tracking";
    public override string Subtitle => "Install snapshots for cleaner uninstalling, rollback support, and leftover prevention.";
    public ObservableCollection<InstallChangeSignal> Signals { get; } = [];

    public Task LoadAsync()
    {
        return CompareAsync();
    }

    [RelayCommand]
    private async Task CaptureSnapshotAsync()
    {
        IsBusy = true;
        try
        {
            var result = await installationTrackingService.CaptureEnhancedSnapshotAsync();
            Summary = $"{result.Summary} Snapshot: {result.ReportPath}";
            await CompareAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CompareAsync()
    {
        var signals = await installationTrackingService.CompareLatestAsync();
        Signals.Clear();
        foreach (var signal in signals)
        {
            Signals.Add(signal);
        }
    }
}

public sealed partial class ResidualIntelligenceViewModel(ResidualIntelligenceService residualIntelligenceService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Deep residual intelligence classifies orphaned folders, dead paths, broken startup links, invalid uninstall entries, services, runtimes, and update leftovers.";

    public override string Title => "Residual Intelligence";
    public override string Subtitle => "Categorized, explained, reversible residual hygiene analysis.";
    public ObservableCollection<ResidualIntelligenceFinding> Findings { get; } = [];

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
        try
        {
            var findings = await residualIntelligenceService.AnalyzeAsync();
            Findings.Clear();
            foreach (var finding in findings)
            {
                Findings.Add(finding);
            }

            Summary = $"{findings.Count} residual findings categorized. All removals remain review-first with backup/rollback labels.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public sealed partial class AppRelationshipMapViewModel(AppRelationshipMappingService relationshipMappingService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private InstalledApp? selectedApp;

    [ObservableProperty]
    private AppRelationshipMap? relationshipMap;

    public override string Title => "App Relationship Map";
    public override string Subtitle => "Processes, services, startup entries, tasks, registry keys, install folders, and cleanup ownership.";
    public ObservableCollection<InstalledApp> Apps { get; } = [];

    public async Task LoadAsync()
    {
        if (_loaded)
        {
            return;
        }

        var apps = await relationshipMappingService.GetAppsAsync();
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
        _ = BuildMapAsync(value);
    }

    [RelayCommand]
    private async Task BuildMapAsync(InstalledApp? app)
    {
        if (app is null)
        {
            return;
        }

        IsBusy = true;
        try
        {
            RelationshipMap = await relationshipMappingService.BuildMapAsync(app);
            Status = RelationshipMap?.Summary ?? "No relationship map available";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public sealed partial class AdvancedStorageViewModel(AdvancedStorageIntelligenceService storageService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Advanced Storage Intelligence finds archive candidates, old files, duplicate clusters, inactive apps, SSD pressure, developer caches, and game caches.";

    public override string Title => "Advanced Storage";
    public override string Subtitle => "Archive recommendations, old files, duplicate clusters, inactive apps, SSD awareness, developer caches, and game cache analysis.";
    public ObservableCollection<AdvancedStorageInsight> Insights { get; } = [];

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
        try
        {
            var insights = await storageService.AnalyzeAsync();
            Insights.Clear();
            foreach (var insight in insights)
            {
                Insights.Add(insight);
            }

            Summary = $"{insights.Count} advanced storage insights found. User content remains analysis-only.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public sealed partial class CleanupSimulationViewModel(CleanupSimulationService cleanupSimulationService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private CleanupSimulationResult? simulation;

    public override string Title => "Cleanup Simulation";
    public override string Subtitle => "Before -> After previews for recovered space, startup improvement, and background load reduction.";
    public ObservableCollection<SimulationImpactItem> Items { get; } = [];
    public ObservableCollection<MetricCardModel> Metrics { get; } = [];

    public async Task LoadAsync()
    {
        if (_loaded)
        {
            return;
        }

        await SimulateAsync();
        _loaded = true;
    }

    [RelayCommand]
    public async Task SimulateAsync()
    {
        IsBusy = true;
        try
        {
            Simulation = await cleanupSimulationService.SimulateAsync();
            Items.Clear();
            foreach (var item in Simulation.Items)
            {
                Items.Add(item);
            }

            Metrics.Clear();
            Metrics.Add(new MetricCardModel { Title = "Recoverable", Value = ByteFormatter.Format(Simulation.CurrentRecoverableBytes), Detail = "Before", Accent = "#F5C35B" });
            Metrics.Add(new MetricCardModel { Title = "Estimated Gain", Value = ByteFormatter.Format(Simulation.EstimatedRecoveredBytes), Detail = "After preview", Accent = "#42D392" });
            Metrics.Add(new MetricCardModel { Title = "Startup", Value = $"{Simulation.StartupImpactBefore} -> {Simulation.StartupImpactAfter}", Detail = "Impact estimate", Accent = "#42C7FF" });
            Metrics.Add(new MetricCardModel { Title = "Background", Value = $"{Simulation.BackgroundLoadBefore} -> {Simulation.BackgroundLoadAfter}", Detail = "Load estimate", Accent = "#7C8CFF" });
            Status = Simulation.Summary;
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public sealed partial class LongTermTrendsViewModel(TrendTrackingService trendTrackingService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Long-term trend tracking uses SQLite histories from deep scans, cleanup category snapshots, and storage timeline snapshots.";

    public override string Title => "Long-Term Trends";
    public override string Subtitle => "Startup slowdown, storage growth, cache growth, recurring categories, software accumulation, and app usage trends.";
    public ObservableCollection<TrendInsight> Insights { get; } = [];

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
        var insights = await trendTrackingService.AnalyzeAsync();
        Insights.Clear();
        foreach (var insight in insights)
        {
            Insights.Add(insight);
        }

        Summary = $"{insights.Count} trend insights generated from local history.";
    }
}

public sealed class AutomationCenterViewModel(AutomationWorkflowService automationWorkflowService) : ViewModelBase
{
    public override string Title => "Automation Center";
    public override string Subtitle => "Weekly safe cleanup, gaming cleanup before launch, storage recovery, browser schedules, and developer cleanup workflows.";
    public ObservableCollection<AutomationWorkflow> Workflows { get; } = new(automationWorkflowService.GetWorkflows());
}

public sealed class SpecializedCleanupProfilesViewModel : ViewModelBase
{
    public SpecializedCleanupProfilesViewModel(AdvancedStorageIntelligenceService storageService)
    {
        foreach (var target in storageService.GetDeveloperCacheHints())
        {
            DeveloperTargets.Add(target);
        }

        foreach (var target in storageService.GetGamingCacheHints())
        {
            GamingTargets.Add(target);
        }
    }

    public override string Title => "Developer & Gaming Cleanup";
    public override string Subtitle => "Visual Studio, NuGet, npm/yarn, pip, Docker, build artifacts, shader caches, launcher caches, crash logs, mods/backups, and replay/temp analysis.";
    public ObservableCollection<AdvancedStorageInsight> DeveloperTargets { get; } = [];
    public ObservableCollection<AdvancedStorageInsight> GamingTargets { get; } = [];
}

public sealed partial class ProfessionalVisualizationsViewModel(VisualizationService visualizationService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Professional visualizations summarize app impact, startup dependency sources, and cleanup timeline categories.";

    public override string Title => "Visualizations";
    public override string Subtitle => "Storage treemaps, growth graphs, app impact graphs, cleanup timelines, and startup dependency views.";
    public ObservableCollection<VisualizationMetric> AppImpactMetrics { get; } = [];
    public ObservableCollection<VisualizationMetric> StartupDependencyMetrics { get; } = [];
    public ObservableCollection<VisualizationMetric> CleanupTimelineMetrics { get; } = [];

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
        var appImpact = await visualizationService.BuildAppImpactMetricsAsync();
        var startup = await visualizationService.BuildStartupDependencyMetricsAsync();
        var cleanup = await visualizationService.BuildCleanupTimelineMetricsAsync();
        Replace(AppImpactMetrics, appImpact);
        Replace(StartupDependencyMetrics, startup);
        Replace(CleanupTimelineMetrics, cleanup);
        Summary = $"{appImpact.Count} app impact points, {startup.Count} startup dependency groups, and {cleanup.Count} cleanup timeline categories loaded.";
    }

    private static void Replace(ObservableCollection<VisualizationMetric> target, IEnumerable<VisualizationMetric> source)
    {
        target.Clear();
        foreach (var item in source)
        {
            target.Add(item);
        }
    }
}
