using System.Collections.ObjectModel;
using AegisCleaner.Cleanup;
using AegisCleaner.Data;
using AegisCleaner.Diagnostics;
using AegisCleaner.Models;
using AegisCleaner.Monitoring;
using AegisCleaner.Services;
using AegisCleaner.Uninstall;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class MainViewModel : ViewModelBase
{
    private readonly AppDataStore _store;

    [ObservableProperty]
    private NavigationItem? currentNavigation;

    [ObservableProperty]
    private ViewModelBase? currentViewModel;

    [ObservableProperty]
    private double progressValue;

    [ObservableProperty]
    private string progressText = "Ready";

    public MainViewModel(
        AppDataStore store,
        SafetyService safetyService,
        SystemDiagnosticsService diagnosticsService,
        CleanupScanService cleanupScanService,
        InstalledAppsService installedAppsService,
        LeftoverScannerService leftoverScannerService,
        StartupService startupService,
        ServicesAnalyzerService servicesAnalyzerService,
        StorageAnalysisService storageAnalysisService,
        RepairToolService repairToolService,
        InstallMonitoringService installMonitoringService,
        ReportingService reportingService,
        CleanupIntelligenceService cleanupIntelligenceService,
        AppBloatAnalysisService appBloatAnalysisService,
        StorageTimelineService storageTimelineService,
        SmartWatcherService smartWatcherService,
        MaintenanceProfileService maintenanceProfileService,
        CorrelationEngineService correlationEngineService,
        DeviceHygieneScoringService deviceHygieneScoringService,
        InstallationTrackingService installationTrackingService,
        ResidualIntelligenceService residualIntelligenceService,
        AppRelationshipMappingService appRelationshipMappingService,
        AdvancedStorageIntelligenceService advancedStorageIntelligenceService,
        CleanupSimulationService cleanupSimulationService,
        TrendTrackingService trendTrackingService,
        AutomationWorkflowService automationWorkflowService,
        VisualizationService visualizationService,
        DeviceStateEngineService deviceStateEngineService,
        PredictiveMaintenanceService predictiveMaintenanceService,
        AppLifecycleTrackingService appLifecycleTrackingService,
        AppHygieneProfileService appHygieneProfileService,
        RealTimeHygieneMonitoringService realTimeHygieneMonitoringService,
        MaintenanceTimelineService maintenanceTimelineService,
        AdaptiveCleanupIntelligenceService adaptiveCleanupIntelligenceService,
        EnvironmentProfileService environmentProfileService,
        DeepDependencyMappingService deepDependencyMappingService,
        CleanupSafetyVerificationService cleanupSafetyVerificationService,
        AdvancedAutomationStudioService advancedAutomationStudioService,
        PluginArchitectureService pluginArchitectureService,
        CrossAegisIntegrationService crossAegisIntegrationService,
        PlatformArchitectureService platformArchitectureService,
        PlatformEventService platformEventService,
        UnifiedDataLayerService unifiedDataLayerService,
        ReliabilityEngineeringService reliabilityEngineeringService,
        PerformanceConstraintService performanceConstraintService,
        TechnicianFeaturesService technicianFeaturesService,
        CorePhilosophyService corePhilosophyService,
        MaintenancePacksService maintenancePacksService,
        RulesMarketplaceService rulesMarketplaceService,
        LocalAiExplanationService localAiExplanationService,
        StabilityFocusService stabilityFocusService,
        TestCoverageMatrixService testCoverageMatrixService,
        PerformanceEfficiencyService performanceEfficiencyService,
        TrustFeatureService trustFeatureService,
        VisualizationExpansionService visualizationExpansionService,
        PortableTechnicianToolkitService portableTechnicianToolkitService,
        TestEnvironmentService testEnvironmentService,
        ModuleCatalogService moduleCatalogService)
    {
        _store = store;

        Dashboard = new DashboardViewModel(diagnosticsService, storageAnalysisService, store);
        DeviceState = new DeviceStateViewModel(deviceStateEngineService);
        PredictiveMaintenance = new PredictiveMaintenanceViewModel(predictiveMaintenanceService);
        CorrelationEngine = new CorrelationEngineViewModel(correlationEngineService);
        DeviceHygieneScore = new DeviceHygieneScoreViewModel(deviceHygieneScoringService);
        SmartCleanup = new SmartCleanupViewModel(cleanupScanService, reportingService);
        DeepUninstaller = new DeepUninstallerViewModel(installedAppsService, leftoverScannerService, store, reportingService);
        LeftoverScanner = new ModuleWorkspaceViewModel("Leftover Scanner", "Orphaned app traces, missing paths, startup residue, and shell hygiene.", moduleCatalogService.CreateRows("Leftover Scanner"));
        CleanupIntelligence = new CleanupIntelligenceViewModel(cleanupIntelligenceService);
        AdaptiveCleanupIntelligence = new AdaptiveCleanupIntelligenceViewModel(adaptiveCleanupIntelligenceService);
        AppBloat = new AppBloatViewModel(appBloatAnalysisService, reportingService);
        AppLifecycle = new AppLifecycleViewModel(appLifecycleTrackingService);
        AppHygieneProfiles = new AppHygieneProfilesViewModel(appHygieneProfileService);
        AppRelationships = new AppRelationshipMapViewModel(appRelationshipMappingService);
        DeepDependencyMap = new DeepDependencyMapViewModel(deepDependencyMappingService);
        StartupManager = new StartupManagerViewModel(startupService, reportingService);
        ServicesAnalyzer = new ServicesAnalyzerViewModel(servicesAnalyzerService);
        StorageIntelligence = new StorageIntelligenceViewModel(storageAnalysisService, reportingService);
        StorageTimeline = new StorageTimelineViewModel(storageTimelineService, reportingService);
        AdvancedStorage = new AdvancedStorageViewModel(advancedStorageIntelligenceService);
        RegistryHygiene = new ModuleWorkspaceViewModel("Registry Hygiene", "Conservative registry hygiene with explanations, exclusions, and rollback-first posture.", moduleCatalogService.CreateRows("Registry Hygiene"));
        BrowserCleanup = new ModuleWorkspaceViewModel("Browser Cleanup", "Cache-only defaults for Chrome, Edge, Firefox, and Brave with password/session protection.", moduleCatalogService.CreateRows("Browser Cleanup"));
        DuplicateFinder = new DuplicateFinderViewModel(storageAnalysisService);
        LargeFileAnalyzer = new LargeFileAnalyzerViewModel(storageAnalysisService);
        GamingOptimization = new ModuleWorkspaceViewModel("Gaming Optimization", "Profiles for competitive, balanced, streaming, and low-end PCs without forced app termination.", moduleCatalogService.CreateRows("Gaming Optimization"));
        SpecializedCleanupProfiles = new SpecializedCleanupProfilesViewModel(advancedStorageIntelligenceService);
        RepairTools = new RepairToolsViewModel(repairToolService);
        InstallMonitor = new InstallMonitorViewModel(installMonitoringService);
        InstallationTracking = new InstallationTrackingViewModel(installationTrackingService);
        RealTimeHygieneMonitor = new RealTimeHygieneMonitorViewModel(realTimeHygieneMonitoringService);
        SmartWatcher = new SmartWatcherViewModel(smartWatcherService, reportingService);
        ResidualIntelligence = new ResidualIntelligenceViewModel(residualIntelligenceService);
        CleanupSimulation = new CleanupSimulationViewModel(cleanupSimulationService);
        LongTermTrends = new LongTermTrendsViewModel(trendTrackingService);
        MaintenanceTimeline = new MaintenanceTimelineViewModel(maintenanceTimelineService);
        ProfessionalVisualizations = new ProfessionalVisualizationsViewModel(visualizationService);
        HistoryRollback = new HistoryRollbackViewModel(store, safetyService);
        TestMode = new TestModeViewModel(testEnvironmentService);
        MaintenanceProfiles = new MaintenanceProfilesViewModel(maintenanceProfileService);
        EnvironmentProfiles = new EnvironmentProfilesViewModel(environmentProfileService);
        AutomationCenter = new AutomationCenterViewModel(automationWorkflowService);
        AutomationStudio = new AdvancedAutomationStudioViewModel(advancedAutomationStudioService);
        PluginArchitecture = new PluginArchitectureViewModel(pluginArchitectureService);
        CrossAegisIntegration = new CrossAegisIntegrationViewModel(crossAegisIntegrationService);
        PlatformArchitecture = new PlatformArchitectureViewModel(platformArchitectureService);
        EventStream = new EventStreamViewModel(platformEventService);
        UnifiedDataLayer = new UnifiedDataLayerViewModel(unifiedDataLayerService);
        ReliabilityEngineering = new ReliabilityEngineeringViewModel(reliabilityEngineeringService);
        PerformanceConstraints = new PerformanceConstraintsViewModel(performanceConstraintService);
        TechnicianFeatures = new TechnicianFeaturesViewModel(technicianFeaturesService);
        CorePhilosophy = new CorePhilosophyViewModel(corePhilosophyService);
        MaintenancePacks = new MaintenancePacksViewModel(maintenancePacksService);
        RulesMarketplace = new RulesMarketplaceViewModel(rulesMarketplaceService);
        LocalAiExplanation = new LocalAiExplanationViewModel(localAiExplanationService);
        StabilityFocus = new StabilityFocusViewModel(stabilityFocusService);
        TestCoverageMatrix = new TestCoverageMatrixViewModel(testCoverageMatrixService);
        PerformanceEfficiency = new PerformanceEfficiencyViewModel(performanceEfficiencyService);
        TrustCenter = new TrustCenterViewModel(trustFeatureService);
        VisualizationExpansion = new VisualizationExpansionViewModel(visualizationExpansionService);
        PortableToolkit = new PortableToolkitViewModel(portableTechnicianToolkitService);
        CleanupSafetyVerification = new CleanupSafetyVerificationViewModel(cleanupSafetyVerificationService);
        Automation = new ModuleWorkspaceViewModel("Automation", "Scheduled cleanup, reminders, idle maintenance, dry-run rules, and exclusions.", moduleCatalogService.CreateRows("Automation"));
        Settings = new ModuleWorkspaceViewModel("Settings", "Exclusions, rollback vault, privacy posture, diagnostics depth, and maintenance policy.", moduleCatalogService.CreateRows("Settings"));

        NavigationItems =
        [
            Nav("Dashboard", "DB", Dashboard, "Overview"),
            Nav("Unified Device State", "DS", DeviceState, "Lifecycle"),
            Nav("Device Hygiene Score", "HS", DeviceHygieneScore, "Overview"),
            Nav("Correlation Engine", "CE", CorrelationEngine, "Intelligence"),
            Nav("Predictive Maintenance", "PM", PredictiveMaintenance, "Lifecycle"),
            Nav("Smart Cleanup", "SC", SmartCleanup, "Cleanup"),
            Nav("Cleanup Intelligence", "CI", CleanupIntelligence, "Cleanup"),
            Nav("Adaptive Cleanup", "AI", AdaptiveCleanupIntelligence, "Cleanup"),
            Nav("Cleanup Simulation", "CS", CleanupSimulation, "Cleanup"),
            Nav("Cleanup Safety Verification", "CV", CleanupSafetyVerification, "Safety"),
            Nav("Deep Uninstaller", "DU", DeepUninstaller, "Software"),
            Nav("App Lifecycle", "AL", AppLifecycle, "Lifecycle"),
            Nav("App Hygiene Profiles", "AH", AppHygieneProfiles, "Software"),
            Nav("App Bloat Analysis", "AB", AppBloat, "Software"),
            Nav("App Relationships", "AR", AppRelationships, "Software"),
            Nav("Deep Dependency Map", "DM", DeepDependencyMap, "Software"),
            Nav("Leftover Scanner", "LS", LeftoverScanner, "Software"),
            Nav("Residual Intelligence", "RI", ResidualIntelligence, "Software"),
            Nav("Startup Manager", "ST", StartupManager, "Performance"),
            Nav("Services Analyzer", "SV", ServicesAnalyzer, "Performance"),
            Nav("Storage Intelligence", "SI", StorageIntelligence, "Storage"),
            Nav("Advanced Storage", "AS", AdvancedStorage, "Storage"),
            Nav("Storage Timeline", "TL", StorageTimeline, "Storage"),
            Nav("Long-Term Trends", "LT", LongTermTrends, "Intelligence"),
            Nav("Maintenance Timeline", "MT", MaintenanceTimeline, "Lifecycle"),
            Nav("Visualizations", "VZ", ProfessionalVisualizations, "Intelligence"),
            Nav("Registry Hygiene", "RH", RegistryHygiene, "Safety"),
            Nav("Browser Cleanup", "BC", BrowserCleanup, "Cleanup"),
            Nav("Duplicate Finder", "DF", DuplicateFinder, "Storage"),
            Nav("Large File Analyzer", "LF", LargeFileAnalyzer, "Storage"),
            Nav("Gaming Optimization", "GO", GamingOptimization, "Performance"),
            Nav("Developer & Gaming Cleanup", "DG", SpecializedCleanupProfiles, "Cleanup"),
            Nav("Repair Tools", "RT", RepairTools, "Repair"),
            Nav("Install Monitoring", "IM", InstallMonitor, "Software"),
            Nav("Installation Tracking", "IT", InstallationTracking, "Software"),
            Nav("Real-Time Monitor", "RM", RealTimeHygieneMonitor, "Lifecycle"),
            Nav("Smart Watcher", "SW", SmartWatcher, "Intelligence"),
            Nav("History & Rollback", "HR", HistoryRollback, "Safety"),
            Nav("Test Mode", "TM", TestMode, "Safety"),
            Nav("Maintenance Profiles", "MP", MaintenanceProfiles, "Policy"),
            Nav("Environment Profiles", "EP", EnvironmentProfiles, "Policy"),
            Nav("Automation Center", "AC", AutomationCenter, "Policy"),
            Nav("Automation Studio", "AS", AutomationStudio, "Policy"),
            Nav("Platform Architecture", "PA", PlatformArchitecture, "Platform"),
            Nav("Event Stream", "ES", EventStream, "Platform"),
            Nav("Unified Data Layer", "UD", UnifiedDataLayer, "Platform"),
            Nav("Reliability Engineering", "RE", ReliabilityEngineering, "Platform"),
            Nav("Performance Constraints", "PC", PerformanceConstraints, "Platform"),
            Nav("Technician Features", "TF", TechnicianFeatures, "Platform"),
            Nav("Plugin Architecture", "PL", PluginArchitecture, "Platform"),
            Nav("Cross-Aegis Integration", "XA", CrossAegisIntegration, "Platform"),
            Nav("Core Philosophy", "CP", CorePhilosophy, "Strategy"),
            Nav("Maintenance Packs", "PK", MaintenancePacks, "Packs"),
            Nav("Rules Marketplace", "RM", RulesMarketplace, "Packs"),
            Nav("Local Explanation Layer", "LE", LocalAiExplanation, "Packs"),
            Nav("Stability Focus", "SF", StabilityFocus, "Trust"),
            Nav("Test Coverage Matrix", "TC", TestCoverageMatrix, "Trust"),
            Nav("Performance Efficiency", "PE", PerformanceEfficiency, "Performance"),
            Nav("Trust Center", "TR", TrustCenter, "Trust"),
            Nav("Visualization Expansion", "VX", VisualizationExpansion, "Intelligence"),
            Nav("Portable Toolkit", "PT", PortableToolkit, "Technician"),
            Nav("Automation", "AU", Automation, "Policy"),
            Nav("Settings", "SE", Settings, "Policy")
        ];

        CurrentNavigation = NavigationItems.First();
    }

    public override string Title => "Aegis System Cleaner";
    public override string Subtitle => "Storage intelligence, cleanup safety, uninstall diagnostics, and rollback-first maintenance.";

    public DashboardViewModel Dashboard { get; }
    public DeviceStateViewModel DeviceState { get; }
    public PredictiveMaintenanceViewModel PredictiveMaintenance { get; }
    public DeviceHygieneScoreViewModel DeviceHygieneScore { get; }
    public CorrelationEngineViewModel CorrelationEngine { get; }
    public SmartCleanupViewModel SmartCleanup { get; }
    public DeepUninstallerViewModel DeepUninstaller { get; }
    public ModuleWorkspaceViewModel LeftoverScanner { get; }
    public CleanupIntelligenceViewModel CleanupIntelligence { get; }
    public AdaptiveCleanupIntelligenceViewModel AdaptiveCleanupIntelligence { get; }
    public CleanupSimulationViewModel CleanupSimulation { get; }
    public CleanupSafetyVerificationViewModel CleanupSafetyVerification { get; }
    public AppLifecycleViewModel AppLifecycle { get; }
    public AppHygieneProfilesViewModel AppHygieneProfiles { get; }
    public AppBloatViewModel AppBloat { get; }
    public AppRelationshipMapViewModel AppRelationships { get; }
    public DeepDependencyMapViewModel DeepDependencyMap { get; }
    public ResidualIntelligenceViewModel ResidualIntelligence { get; }
    public StartupManagerViewModel StartupManager { get; }
    public ServicesAnalyzerViewModel ServicesAnalyzer { get; }
    public StorageIntelligenceViewModel StorageIntelligence { get; }
    public AdvancedStorageViewModel AdvancedStorage { get; }
    public StorageTimelineViewModel StorageTimeline { get; }
    public LongTermTrendsViewModel LongTermTrends { get; }
    public MaintenanceTimelineViewModel MaintenanceTimeline { get; }
    public ProfessionalVisualizationsViewModel ProfessionalVisualizations { get; }
    public ModuleWorkspaceViewModel RegistryHygiene { get; }
    public ModuleWorkspaceViewModel BrowserCleanup { get; }
    public DuplicateFinderViewModel DuplicateFinder { get; }
    public LargeFileAnalyzerViewModel LargeFileAnalyzer { get; }
    public ModuleWorkspaceViewModel GamingOptimization { get; }
    public SpecializedCleanupProfilesViewModel SpecializedCleanupProfiles { get; }
    public RepairToolsViewModel RepairTools { get; }
    public InstallMonitorViewModel InstallMonitor { get; }
    public InstallationTrackingViewModel InstallationTracking { get; }
    public RealTimeHygieneMonitorViewModel RealTimeHygieneMonitor { get; }
    public SmartWatcherViewModel SmartWatcher { get; }
    public HistoryRollbackViewModel HistoryRollback { get; }
    public TestModeViewModel TestMode { get; }
    public MaintenanceProfilesViewModel MaintenanceProfiles { get; }
    public EnvironmentProfilesViewModel EnvironmentProfiles { get; }
    public AutomationCenterViewModel AutomationCenter { get; }
    public AdvancedAutomationStudioViewModel AutomationStudio { get; }
    public PlatformArchitectureViewModel PlatformArchitecture { get; }
    public EventStreamViewModel EventStream { get; }
    public UnifiedDataLayerViewModel UnifiedDataLayer { get; }
    public ReliabilityEngineeringViewModel ReliabilityEngineering { get; }
    public PerformanceConstraintsViewModel PerformanceConstraints { get; }
    public TechnicianFeaturesViewModel TechnicianFeatures { get; }
    public CorePhilosophyViewModel CorePhilosophy { get; }
    public MaintenancePacksViewModel MaintenancePacks { get; }
    public RulesMarketplaceViewModel RulesMarketplace { get; }
    public LocalAiExplanationViewModel LocalAiExplanation { get; }
    public StabilityFocusViewModel StabilityFocus { get; }
    public TestCoverageMatrixViewModel TestCoverageMatrix { get; }
    public PerformanceEfficiencyViewModel PerformanceEfficiency { get; }
    public TrustCenterViewModel TrustCenter { get; }
    public VisualizationExpansionViewModel VisualizationExpansion { get; }
    public PortableToolkitViewModel PortableToolkit { get; }
    public PluginArchitectureViewModel PluginArchitecture { get; }
    public CrossAegisIntegrationViewModel CrossAegisIntegration { get; }
    public ModuleWorkspaceViewModel Automation { get; }
    public ModuleWorkspaceViewModel Settings { get; }
    public ObservableCollection<NavigationItem> NavigationItems { get; }

    partial void OnCurrentNavigationChanged(NavigationItem? value)
    {
        if (value is null)
        {
            return;
        }

        CurrentViewModel = value.ViewModel as ViewModelBase;
        Status = $"Viewing {value.Title}";
        _ = LoadCurrentAsync();
    }

    [RelayCommand]
    private async Task RunDeepScanAsync()
    {
        IsBusy = true;
        ProgressText = "Building dashboard, cleanup, startup, storage, and software intelligence...";
        ProgressValue = 12;
        try
        {
            await Dashboard.RefreshAsync();
            ProgressValue = 18;
            await DeviceState.RefreshAsync();
            ProgressValue = 26;
            await DeviceHygieneScore.RefreshAsync();
            ProgressValue = 34;
            await SmartCleanup.LoadAsync();
            ProgressValue = 46;
            await CleanupIntelligence.LoadAsync();
            ProgressValue = 56;
            await StartupManager.LoadAsync();
            ProgressValue = 64;
            await StorageIntelligence.LoadAsync();
            ProgressValue = 72;
            await StorageTimeline.CaptureSnapshotAsync();
            ProgressValue = 80;
            await SmartWatcher.ScanAsync();
            ProgressValue = 86;
            await CorrelationEngine.AnalyzeAsync();
            ProgressValue = 91;
            await PredictiveMaintenance.ForecastAsync();
            ProgressValue = 95;
            await LongTermTrends.AnalyzeAsync();
            await MaintenanceTimeline.RefreshAsync();
            await EventStream.RefreshAsync();
            await _store.LogActionAsync("Diagnostics", "Deep scan", "Device state, hygiene score, cleanup intelligence, startup, storage, timeline, watcher, correlations, predictions, and trends refreshed.", true);
            ProgressValue = 100;
            ProgressText = "Deep scan complete";
            Status = "Deep scan complete";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadCurrentAsync()
    {
        if (CurrentViewModel is IAsyncLoadable loadable)
        {
            await loadable.LoadAsync();
        }
    }

    private static NavigationItem Nav(string title, string glyph, object viewModel, string group)
    {
        return new NavigationItem { Title = title, Glyph = glyph, ViewModel = viewModel, Group = group };
    }
}
