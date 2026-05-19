namespace Aegis.Core.State;

public sealed class DeviceStateRecord
{
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.Now;
    public int InstalledApps { get; init; }
    public int StartupEntries { get; init; }
    public int Services { get; init; }
    public long StorageUsedBytes { get; init; }
    public long RecoverableBytes { get; init; }
    public int MaintenanceScore { get; init; }
    public string Summary { get; init; } = "State captured.";
}
