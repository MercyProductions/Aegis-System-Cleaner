using System.Collections.ObjectModel;
using AegisCleaner.Data;
using AegisCleaner.Diagnostics;
using AegisCleaner.Models;
using AegisCleaner.Services;
using AegisCleaner.Utilities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class DashboardViewModel(
    SystemDiagnosticsService diagnosticsService,
    StorageAnalysisService storageAnalysisService,
    AppDataStore store) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private int healthScore = 88;

    [ObservableProperty]
    private string systemSummary = "Windows diagnostics ready";

    public override string Title => "Dashboard";
    public override string Subtitle => "A system hygiene command center with live metrics and practical recommendations.";

    public ObservableCollection<MetricCardModel> Metrics { get; } = [];
    public ObservableCollection<Recommendation> Recommendations { get; } = [];
    public ObservableCollection<ScanTimelineEvent> Timeline { get; } = [];
    public ObservableCollection<StorageSlice> StorageSlices { get; } = [];
    public ObservableCollection<ActionLogEntry> RecentActions { get; } = [];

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
        Status = "Refreshing system intelligence...";
        try
        {
            var snapshot = await diagnosticsService.BuildDashboardSnapshotAsync();
            var slices = await storageAnalysisService.GetDriveSlicesAsync();
            var actions = await store.GetRecentActionsAsync(8);
            HealthScore = snapshot.HealthScore;
            SystemSummary = diagnosticsService.GetSystemSummary();

            Metrics.Clear();
            Metrics.Add(new MetricCardModel { Title = "Recoverable Space", Value = ByteFormatter.Format(snapshot.RecoverableBytes), Detail = "Safe cleanup preview", Accent = "#42C7FF" });
            Metrics.Add(new MetricCardModel { Title = "Startup Impact", Value = $"{snapshot.StartupImpact}/100", Detail = "Measured conservatively", Accent = "#F5C35B" });
            Metrics.Add(new MetricCardModel { Title = "Installed Apps", Value = snapshot.InstalledApps.ToString(), Detail = "Registry inventory", Accent = "#8CE8C7" });
            Metrics.Add(new MetricCardModel { Title = "Last Cleanup", Value = snapshot.LastCleanup, Detail = snapshot.StabilityStatus, Accent = "#C9D7EA" });

            StorageSlices.Clear();
            foreach (var slice in slices)
            {
                StorageSlices.Add(slice);
            }

            Recommendations.Clear();
            Recommendations.Add(new Recommendation
            {
                Title = "Preview cleanup before changing anything",
                Detail = "Smart Cleanup shows exact categories, risk, explanation, size, and sample paths.",
                Risk = RiskLevel.Low,
                Action = "Scan cleanup"
            });
            Recommendations.Add(new Recommendation
            {
                Title = snapshot.StartupImpact > 35 ? "Review startup pressure" : "Startup posture looks controlled",
                Detail = snapshot.StartupImpact > 35 ? "Some startup entries may slow sign-in or point to stale targets." : "Startup entries are visible and ready for review when needed.",
                Risk = snapshot.StartupImpact > 35 ? RiskLevel.Medium : RiskLevel.Low,
                Action = "Open startup"
            });
            Recommendations.Add(new Recommendation
            {
                Title = "Rollback vault active",
                Detail = "Cleanup removals are moved into the Aegis rollback vault when possible and logged in SQLite.",
                Risk = RiskLevel.Low,
                Action = "View history"
            });

            Timeline.Clear();
            Timeline.Add(new ScanTimelineEvent { Time = DateTime.Now.ToString("t"), Title = "Dashboard scan", Detail = $"Health score {snapshot.HealthScore}", Risk = RiskLevel.Low });
            Timeline.Add(new ScanTimelineEvent { Time = DateTime.Now.ToString("t"), Title = "Cleanup inventory", Detail = $"{ByteFormatter.Format(snapshot.RecoverableBytes)} recoverable", Risk = snapshot.RecoverableBytes > 5L * 1024L * 1024L * 1024L ? RiskLevel.Medium : RiskLevel.Low });
            Timeline.Add(new ScanTimelineEvent { Time = DateTime.Now.ToString("t"), Title = "Rollback posture", Detail = "Safety vault and history database available", Risk = RiskLevel.Low });

            RecentActions.Clear();
            foreach (var action in actions)
            {
                RecentActions.Add(action);
            }

            Status = "Dashboard ready";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
