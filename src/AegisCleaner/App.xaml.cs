using System.Windows;
using Aegis.Core.Events;
using AegisCleaner.Cleanup;
using AegisCleaner.Data;
using AegisCleaner.Diagnostics;
using AegisCleaner.Monitoring;
using AegisCleaner.Services;
using AegisCleaner.Uninstall;
using AegisCleaner.ViewModels;

namespace AegisCleaner;

public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var store = new AppDataStore();
        await store.InitializeAsync();

        var safety = new SafetyService(store);
        var cleanup = new CleanupScanService(store, safety);
        var installedApps = new InstalledAppsService();
        var startup = new StartupService();
        var storage = new StorageAnalysisService();
        var diagnostics = new SystemDiagnosticsService(cleanup, installedApps, startup, store);
        var repair = new RepairToolService(store);
        var leftovers = new LeftoverScannerService();
        var services = new ServicesAnalyzerService();
        var installMonitor = new InstallMonitoringService(installedApps, store);
        var reports = new ReportingService();
        var cleanupIntelligence = new CleanupIntelligenceService(cleanup, store);
        var appBloat = new AppBloatAnalysisService(installedApps, startup, services, leftovers);
        var storageTimeline = new StorageTimelineService(cleanup, storage, store);
        var smartWatcher = new SmartWatcherService(installMonitor, startup, cleanupIntelligence);
        var maintenanceProfiles = new MaintenanceProfileService();
        var correlation = new CorrelationEngineService(cleanupIntelligence, appBloat, storageTimeline, startup, services, leftovers, installMonitor);
        var hygieneScoring = new DeviceHygieneScoringService(cleanup, startup, services, appBloat, leftovers, storageTimeline);
        var installationTracking = new InstallationTrackingService(installedApps, startup, services);
        var residualIntelligence = new ResidualIntelligenceService(leftovers, services);
        var relationshipMapping = new AppRelationshipMappingService(installedApps, appBloat);
        var advancedStorage = new AdvancedStorageIntelligenceService(storage, appBloat);
        var cleanupSimulation = new CleanupSimulationService(cleanup, startup, services, appBloat);
        var trendTracking = new TrendTrackingService(store);
        var automationWorkflows = new AutomationWorkflowService();
        var visualizations = new VisualizationService(appBloat, startup, store);
        var deviceState = new DeviceStateEngineService(installedApps, startup, services, cleanup, leftovers, storageTimeline, hygieneScoring, store);
        var predictiveMaintenance = new PredictiveMaintenanceService(store, cleanupIntelligence, storage);
        var appLifecycle = new AppLifecycleTrackingService(installedApps, installationTracking);
        var appHygieneProfiles = new AppHygieneProfileService(appBloat);
        var realTimeMonitor = new RealTimeHygieneMonitoringService(startup, cleanup, storage, smartWatcher);
        var maintenanceTimeline = new MaintenanceTimelineService(store, appLifecycle);
        var adaptiveCleanup = new AdaptiveCleanupIntelligenceService(store, cleanupIntelligence);
        var environmentProfiles = new EnvironmentProfileService();
        var dependencyMapping = new DeepDependencyMappingService(installedApps, relationshipMapping);
        var safetyVerification = new CleanupSafetyVerificationService(cleanup);
        var automationStudio = new AdvancedAutomationStudioService();
        var pluginArchitecture = new PluginArchitectureService();
        var crossAegis = new CrossAegisIntegrationService();
        var eventBus = new InMemoryAegisEventBus();
        var platformArchitecture = new PlatformArchitectureService();
        var platformEvents = new PlatformEventService(eventBus, store);
        var unifiedDataLayer = new UnifiedDataLayerService(store);
        var reliabilityEngineering = new ReliabilityEngineeringService(store);
        var performanceConstraints = new PerformanceConstraintService();
        var technicianFeatures = new TechnicianFeaturesService();
        var corePhilosophy = new CorePhilosophyService();
        var maintenancePacks = new MaintenancePacksService();
        var rulesMarketplace = new RulesMarketplaceService(maintenancePacks);
        var localAiExplanation = new LocalAiExplanationService();
        var stabilityFocus = new StabilityFocusService();
        var testCoverageMatrix = new TestCoverageMatrixService();
        var performanceEfficiency = new PerformanceEfficiencyService();
        var trustFeatures = new TrustFeatureService();
        var visualizationExpansion = new VisualizationExpansionService();
        var portableToolkit = new PortableTechnicianToolkitService();
        var testEnvironment = new TestEnvironmentService(cleanup);
        var catalog = new ModuleCatalogService();

        var viewModel = new MainViewModel(
            store,
            safety,
            diagnostics,
            cleanup,
            installedApps,
            leftovers,
            startup,
            services,
            storage,
            repair,
            installMonitor,
            reports,
            cleanupIntelligence,
            appBloat,
            storageTimeline,
            smartWatcher,
            maintenanceProfiles,
            correlation,
            hygieneScoring,
            installationTracking,
            residualIntelligence,
            relationshipMapping,
            advancedStorage,
            cleanupSimulation,
            trendTracking,
            automationWorkflows,
            visualizations,
            deviceState,
            predictiveMaintenance,
            appLifecycle,
            appHygieneProfiles,
            realTimeMonitor,
            maintenanceTimeline,
            adaptiveCleanup,
            environmentProfiles,
            dependencyMapping,
            safetyVerification,
            automationStudio,
            pluginArchitecture,
            crossAegis,
            platformArchitecture,
            platformEvents,
            unifiedDataLayer,
            reliabilityEngineering,
            performanceConstraints,
            technicianFeatures,
            corePhilosophy,
            maintenancePacks,
            rulesMarketplace,
            localAiExplanation,
            stabilityFocus,
            testCoverageMatrix,
            performanceEfficiency,
            trustFeatures,
            visualizationExpansion,
            portableToolkit,
            testEnvironment,
            catalog);

        var window = new MainWindow { DataContext = viewModel };
        window.Show();
    }
}
