using System.Collections.ObjectModel;
using AegisCleaner.Models;
using AegisCleaner.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed class PlatformArchitectureViewModel(PlatformArchitectureService platformArchitectureService) : ViewModelBase
{
    public override string Title => "Platform Architecture";
    public override string Subtitle => "Dedicated systems for UI, Core, Cleanup, Storage, Software, Automation, Diagnostics, and Rollback.";
    public ObservableCollection<PlatformModuleStatus> Modules { get; } = new(platformArchitectureService.GetModules());
}

public sealed partial class EventStreamViewModel(PlatformEventService eventService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Shared event system routes module events, state updates, and maintenance signals.";

    public override string Title => "Shared Event System";
    public override string Subtitle => "Events, message queues, and state updates across Aegis modules.";
    public ObservableCollection<EventStreamRow> Events { get; } = [];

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
        await eventService.SeedAsync();
        Events.Clear();
        foreach (var item in eventService.Recent())
        {
            Events.Add(item);
        }

        Summary = $"{Events.Count} platform events available.";
    }

    [RelayCommand]
    private async Task PublishDemoEventsAsync()
    {
        await eventService.PublishAsync("software.uninstall.completed", "Aegis.Software", "Uninstall completed; leftover scan queued.");
        await eventService.PublishAsync("startup.entry.added", "Aegis.Diagnostics", "Startup entry added; impact analysis queued.", "Warning");
        await eventService.PublishAsync("storage.spike.detected", "Aegis.Storage", "Disk usage exceeded configured threshold.", "Warning");
        await RefreshAsync();
    }
}

public sealed partial class UnifiedDataLayerViewModel(UnifiedDataLayerService dataLayerService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    public override string Title => "Unified Data Layer";
    public override string Subtitle => "SQLite history, trends, install/uninstall records, rollback data, automation logs, and analytics with versioned migrations.";
    public ObservableCollection<DataLayerStatus> Stores { get; } = [];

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
        var status = await dataLayerService.GetStatusAsync();
        Stores.Clear();
        foreach (var item in status)
        {
            Stores.Add(item);
        }
    }
}

public sealed partial class ReliabilityEngineeringViewModel(ReliabilityEngineeringService reliabilityService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    public override string Title => "Reliability Engineering";
    public override string Subtitle => "Crash recovery, interrupted cleanup recovery, rollback validation, corruption prevention, and transaction-like cleanup.";
    public ObservableCollection<ReliabilityCheck> Checks { get; } = [];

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
        var checks = await reliabilityService.AnalyzeAsync();
        Checks.Clear();
        foreach (var check in checks)
        {
            Checks.Add(check);
        }
    }
}

public sealed class PerformanceConstraintsViewModel(PerformanceConstraintService performanceService) : ViewModelBase
{
    public override string Title => "Performance Constraints";
    public override string Subtitle => "Minimal CPU/RAM usage, bounded polling, intelligent throttling, and workload suspension.";
    public ObservableCollection<PerformanceConstraint> Constraints { get; } = new(performanceService.GetPolicies());
}

public sealed class TechnicianFeaturesViewModel(TechnicianFeaturesService technicianFeaturesService) : ViewModelBase
{
    public override string Title => "Technician Features";
    public override string Subtitle => "Diagnostic bundles, maintenance exports, service graphs, software maps, and professional reporting.";
    public ObservableCollection<TechnicianFeature> Features { get; } = new(technicianFeaturesService.GetFeatures());
}
