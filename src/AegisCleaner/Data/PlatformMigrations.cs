using Aegis.Core.Data;

namespace AegisCleaner.Data;

public static class PlatformMigrations
{
    public static IReadOnlyList<SchemaMigration> All { get; } =
    [
        new SchemaMigration
        {
            Version = 1,
            Name = "platform-event-log",
            Sql = """
                CREATE TABLE IF NOT EXISTS platform_event_log (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    timestamp TEXT NOT NULL,
                    topic TEXT NOT NULL,
                    source TEXT NOT NULL,
                    severity TEXT NOT NULL,
                    detail TEXT NOT NULL
                );
                """
        },
        new SchemaMigration
        {
            Version = 2,
            Name = "automation-execution-log",
            Sql = """
                CREATE TABLE IF NOT EXISTS automation_execution_log (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    timestamp TEXT NOT NULL,
                    workflow_name TEXT NOT NULL,
                    trigger_detail TEXT NOT NULL,
                    dry_run INTEGER NOT NULL,
                    rollback_checkpoint TEXT NOT NULL DEFAULT '',
                    result TEXT NOT NULL
                );
                """
        },
        new SchemaMigration
        {
            Version = 3,
            Name = "maintenance-analytics",
            Sql = """
                CREATE TABLE IF NOT EXISTS maintenance_analytics (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    timestamp TEXT NOT NULL,
                    area TEXT NOT NULL,
                    metric TEXT NOT NULL,
                    value TEXT NOT NULL,
                    evidence TEXT NOT NULL
                );
                """
        }
    ];
}
