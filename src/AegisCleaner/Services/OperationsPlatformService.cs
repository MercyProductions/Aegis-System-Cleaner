using Aegis.Automation;
using Aegis.Cleanup;
using Aegis.Core.Events;
using Aegis.Core.Performance;
using Aegis.Core.Platform;
using Aegis.Core.Reliability;
using Aegis.Diagnostics;
using Aegis.Packs;
using Aegis.Rollback;
using Aegis.Software;
using Aegis.Storage;
using AegisCleaner.Data;
using AegisCleaner.Models;
using Microsoft.Data.Sqlite;

namespace AegisCleaner.Services;

public sealed class PlatformArchitectureService
{
    public IReadOnlyList<PlatformModuleStatus> GetModules()
    {
        var modules = new[]
        {
            new ModuleDescriptor { Name = "Aegis.UI", Assembly = "AegisCleaner", Responsibility = "WPF frontend, dashboards, visualization, navigation.", EventTopicPrefix = "ui" },
            CleanupModule.Descriptor,
            StorageModule.Descriptor,
            SoftwareModule.Descriptor,
            AutomationModule.Descriptor,
            DiagnosticsModule.Descriptor,
            RollbackModule.Descriptor,
            PacksModule.Descriptor,
            new ModuleDescriptor { Name = "Aegis.Core", Assembly = "Aegis.Core", Responsibility = "Shared runtime, event routing, IPC seams, state management.", EventTopicPrefix = "core" }
        };

        return modules.Select(module => new PlatformModuleStatus
        {
            System = module.Name,
            Assembly = module.Assembly,
            Responsibility = module.Responsibility,
            EventPrefix = module.EventTopicPrefix,
            BoundaryStatus = "Dedicated assembly boundary"
        }).ToList();
    }
}

public sealed class PlatformEventService(IAegisEventBus eventBus, AppDataStore store)
{
    public async Task SeedAsync()
    {
        if (eventBus.Recent(1).Count > 0)
        {
            return;
        }

        await PublishAsync("core.started", "Aegis.Core", "Shared event system initialized.");
        await PublishAsync("storage.threshold.watch", "Aegis.Storage", "Storage spike detection event route ready.");
        await PublishAsync("software.lifecycle.watch", "Aegis.Software", "Install/update/uninstall lifecycle event route ready.");
        await PublishAsync("cleanup.safety.ready", "Aegis.Cleanup", "Cleanup safety verification route ready.");
    }

    public Task PublishAsync(string topic, string source, string detail, string severity = "Info")
    {
        var message = new AegisEvent { Topic = topic, Source = source, Detail = detail, Severity = severity };
        return PublishAndPersistAsync(message);
    }

    public IReadOnlyList<EventStreamRow> Recent()
    {
        return eventBus.Recent(120).Select(item => new EventStreamRow
        {
            Timestamp = item.Timestamp,
            Topic = item.Topic,
            Source = item.Source,
            Severity = item.Severity,
            Detail = item.Detail
        }).ToList();
    }

    private async Task PublishAndPersistAsync(AegisEvent message)
    {
        await eventBus.PublishAsync(message);
        try
        {
            await using var connection = new SqliteConnection(store.ConnectionString);
            await connection.OpenAsync();
            var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO platform_event_log (timestamp, topic, source, severity, detail)
                VALUES ($timestamp, $topic, $source, $severity, $detail);
                """;
            command.Parameters.AddWithValue("$timestamp", message.Timestamp.ToString("O"));
            command.Parameters.AddWithValue("$topic", message.Topic);
            command.Parameters.AddWithValue("$source", message.Source);
            command.Parameters.AddWithValue("$severity", message.Severity);
            command.Parameters.AddWithValue("$detail", message.Detail);
            await command.ExecuteNonQueryAsync();
        }
        catch
        {
            // Event routing must not break the maintenance surface.
        }
    }
}

public sealed class UnifiedDataLayerService(AppDataStore store)
{
    public async Task<IReadOnlyList<DataLayerStatus>> GetStatusAsync()
    {
        var applied = await GetAppliedMigrationCountAsync();
        return
        [
            Row("cleanup_category_history", "Cleanup history and recurring category analytics", $"Versioned migrations applied: {applied}"),
            Row("storage_timeline", "Storage trends, cache growth, and disk spike analysis", "Active"),
            Row("install_snapshots", "Install history and lifecycle comparison", "Active"),
            Row("rollback_log/action_batches", "Rollback data, interrupted cleanup recovery, and undo engine", "Active"),
            Row("automation_execution_log", "Automation logs and workflow execution audit", "Migrated"),
            Row("maintenance_analytics", "Maintenance analytics and future cross-Aegis shared metrics", "Migrated"),
            Row("platform_event_log", "Event routing audit trail for module communication", "Migrated")
        ];
    }

    private async Task<int> GetAppliedMigrationCountAsync()
    {
        try
        {
            await using var connection = new SqliteConnection(store.ConnectionString);
            await connection.OpenAsync();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM schema_migrations;";
            return Convert.ToInt32(await command.ExecuteScalarAsync());
        }
        catch
        {
            return 0;
        }
    }

    private static DataLayerStatus Row(string store, string purpose, string status)
    {
        return new DataLayerStatus { Store = store, Purpose = purpose, MigrationStatus = status };
    }
}

public sealed class ReliabilityEngineeringService(AppDataStore store)
{
    private readonly OperationJournal _journal = new();

    public async Task<IReadOnlyList<ReliabilityCheck>> AnalyzeAsync()
    {
        var rollback = await store.GetRollbackHistoryAsync(80);
        var actions = await store.GetRecentActionsAsync(80);
        var operation = _journal.Begin("Reliability", "Self check", "No mutation; audit only.");
        _journal.Complete(operation.OperationId, "Reliability checks completed.");

        return
        [
            new ReliabilityCheck
            {
                Area = "Crash recovery",
                Check = "Operation journal",
                Result = $"{_journal.Entries.Count} journal entries in memory for this session.",
                RecoveryPlan = "Persist started operations before mutation; resume or roll back incomplete actions at startup."
            },
            new ReliabilityCheck
            {
                Area = "Interrupted cleanup recovery",
                Check = "Rollback batches",
                Result = $"{rollback.Count(item => !item.Restored)} rollback records available.",
                RecoveryPlan = "Use manifest paths and vault records to restore or complete interrupted cleanup batches.",
                Risk = rollback.Count == 0 ? RiskLevel.Low : RiskLevel.Medium
            },
            new ReliabilityCheck
            {
                Area = "Rollback validation",
                Check = "Vault and manifest presence",
                Result = $"{rollback.Count(item => File.Exists(item.VaultPath))} vault files still exist.",
                RecoveryPlan = "Validate vault files before showing undo as available."
            },
            new ReliabilityCheck
            {
                Area = "Corruption prevention",
                Check = "SQLite append-only logs",
                Result = $"{actions.Count} recent actions are queryable.",
                RecoveryPlan = "Use transactions for multi-row state changes and migration table for schema evolution."
            },
            new ReliabilityCheck
            {
                Area = "Transaction-like cleanup",
                Check = "Move-to-vault pattern",
                Result = "Cleanup execution moves files into rollback vault before permanent removal.",
                RecoveryPlan = "Treat cleanup as prepare -> manifest -> move -> log -> complete."
            }
        ];
    }
}

public sealed class PerformanceConstraintService
{
    private readonly PerformanceGovernor _governor = new();

    public IReadOnlyList<PerformanceConstraint> GetPolicies()
    {
        _governor.CanRunHeavyAnalysis(DateTimeOffset.Now, gamingOrPresentationActive: false, out var status);
        return
        [
            Row("Minimal CPU", "Heavy scans are user-initiated or throttled.", "Scan services cap enumeration counts and avoid continuous loops."),
            Row("Minimal RAM", "Use streaming/enumeration and bounded in-memory histories.", "Event bus and state store keep recent bounded windows."),
            Row("Avoid excessive polling", "No constant background polling by default.", "Smart Watcher is scan-on-demand until automation rules schedule it."),
            Row("Throttle intelligently", "Heavy analysis has a minimum interval.", status),
            Row("Gaming/workload suspension", "Suspend heavy analysis when a gaming/presentation workload is active.", "PerformanceGovernor blocks heavy work when workload flag is true.")
        ];
    }

    private static PerformanceConstraint Row(string constraint, string policy, string enforcement)
    {
        return new PerformanceConstraint { Constraint = constraint, Policy = policy, Enforcement = enforcement };
    }
}

public sealed class TechnicianFeaturesService
{
    public IReadOnlyList<TechnicianFeature> GetFeatures()
    {
        return
        [
            Feature("Diagnostic bundle", "ZIP/Folder export", "SQLite history, action logs, reports, rollback manifests, device scores", "Hand-off to technician or future Aegis diagnostics"),
            Feature("Cleanup report", "Markdown", "Found, skipped, removed, backed up, and risk explanations", "Audit cleanup decisions"),
            Feature("Install/uninstall timeline", "Timeline table", "Lifecycle events, install snapshots, app changes, uninstall residue", "Understand what changed"),
            Feature("Maintenance export", "Markdown/JSON", "Scores, trends, predictions, correlations, automation rules", "Repeatable operations review"),
            Feature("Service dependency graph", "Graph view", "Services, paths, apps, startup links, driver hints", "Safe diagnostics and impact analysis"),
            Feature("Software relationship map", "Graph/table", "Apps, runtimes, folders, services, tasks, registry hints", "Complete removal planning")
        ];
    }

    private static TechnicianFeature Feature(string name, string output, string contents, string useCase)
    {
        return new TechnicianFeature { Name = name, Output = output, Contents = contents, UseCase = useCase };
    }
}
