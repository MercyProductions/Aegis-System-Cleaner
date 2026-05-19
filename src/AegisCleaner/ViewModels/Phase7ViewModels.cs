using System.Collections.ObjectModel;
using AegisCleaner.Models;
using AegisCleaner.Services;

namespace AegisCleaner.ViewModels;

public sealed class CorePhilosophyViewModel(CorePhilosophyService corePhilosophyService) : ViewModelBase
{
    public override string Title => "Core Philosophy";
    public override string Subtitle => "The frozen operating principles that keep Aegis safe, low-overhead, modular, and trustworthy.";
    public ObservableCollection<CorePhilosophyGuardrail> Guardrails { get; } = new(corePhilosophyService.GetGuardrails());
}

public sealed class MaintenancePacksViewModel(MaintenancePacksService maintenancePacksService) : ViewModelBase
{
    public override string Title => "Maintenance Packs";
    public override string Subtitle => "Optional cleanup, diagnostics, storage, recommendation, and automation packs installed only when useful.";
    public ObservableCollection<MaintenancePackSummary> Packs { get; } = new(maintenancePacksService.GetPackSummaries());
    public ObservableCollection<MaintenancePackRuleRow> Rules { get; } = new(maintenancePacksService.GetRuleRows());
}

public sealed class RulesMarketplaceViewModel(RulesMarketplaceService rulesMarketplaceService) : ViewModelBase
{
    public override string Title => "Rules Marketplace";
    public override string Subtitle => "Internal marketplace for cleanup templates, automation profiles, workflows, analyzers, and software intelligence packs.";
    public ObservableCollection<RulesMarketplaceItem> Items { get; } = new(rulesMarketplaceService.GetItems());
}

public sealed class LocalAiExplanationViewModel(LocalAiExplanationService localAiExplanationService) : ViewModelBase
{
    public override string Title => "Local Explanation Layer";
    public override string Subtitle => "Optional local AI-assisted explanations with evidence, privacy boundaries, and deterministic fallback behavior.";
    public ObservableCollection<LocalAiExplanationItem> Items { get; } = new(localAiExplanationService.GetPolicies());
}

public sealed class StabilityFocusViewModel(StabilityFocusService stabilityFocusService) : ViewModelBase
{
    public override string Title => "Stability Focus";
    public override string Subtitle => "Crash prevention, rollback reliability, low resource usage, safe file handling, and accurate detection.";
    public ObservableCollection<StabilityFocusItem> Items { get; } = new(stabilityFocusService.GetItems());
}

public sealed class TestCoverageMatrixViewModel(TestCoverageMatrixService testCoverageMatrixService) : ViewModelBase
{
    public override string Title => "Test Coverage Matrix";
    public override string Subtitle => "Coverage targets for Windows versions, storage types, gaming rigs, laptops, low-end PCs, and developer machines.";
    public ObservableCollection<TestCoverageTarget> Targets { get; } = new(testCoverageMatrixService.GetTargets());
}

public sealed class PerformanceEfficiencyViewModel(PerformanceEfficiencyService performanceEfficiencyService) : ViewModelBase
{
    public override string Title => "Performance Efficiency";
    public override string Subtitle => "Scan speed, indexing, duplicate detection, storage analysis, and startup analysis budgets.";
    public ObservableCollection<PerformanceEfficiencyItem> Items { get; } = new(performanceEfficiencyService.GetItems());
}

public sealed class TrustCenterViewModel(TrustFeatureService trustFeatureService) : ViewModelBase
{
    public override string Title => "Trust Center";
    public override string Subtitle => "Long-term trust features: evidence, logs, previews, dry-runs, rollback verification, and user-control guarantees.";
    public ObservableCollection<TrustFeatureStatus> Items { get; } = new(trustFeatureService.GetItems());
}

public sealed class VisualizationExpansionViewModel(VisualizationExpansionService visualizationExpansionService) : ViewModelBase
{
    public override string Title => "Visualization Expansion";
    public override string Subtitle => "Storage heatmaps, app relationship graphs, cleanup impact analytics, maintenance timelines, and pack value views.";
    public ObservableCollection<VisualizationExpansionItem> Items { get; } = new(visualizationExpansionService.GetItems());
}

public sealed class PortableToolkitViewModel(PortableTechnicianToolkitService portableTechnicianToolkitService) : ViewModelBase
{
    public override string Title => "Portable Technician Toolkit";
    public override string Subtitle => "Portable diagnostics, cleanup-on-USB, offline maintenance, recovery support, and technician evidence bundles.";
    public ObservableCollection<PortableToolkitCapability> Capabilities { get; } = new(portableTechnicianToolkitService.GetCapabilities());
}
