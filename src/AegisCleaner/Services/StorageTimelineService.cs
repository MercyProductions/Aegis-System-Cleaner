using AegisCleaner.Cleanup;
using AegisCleaner.Data;
using AegisCleaner.Models;

namespace AegisCleaner.Services;

public sealed class StorageTimelineService(
    CleanupScanService cleanupScanService,
    StorageAnalysisService storageAnalysisService,
    AppDataStore store)
{
    public async Task<IReadOnlyList<StorageTimelinePoint>> CaptureAndLoadAsync()
    {
        var cleanup = await cleanupScanService.ScanAsync();
        var folders = await storageAnalysisService.FindLargestFoldersAsync();
        var driveUsed = DriveInfo.GetDrives()
            .Where(drive => drive.IsReady)
            .Sum(drive => drive.TotalSize - drive.AvailableFreeSpace);

        var point = new StorageTimelinePoint
        {
            Timestamp = DateTime.Now,
            DiskUsedBytes = driveUsed,
            RecoverableBytes = cleanup.Sum(category => category.RecoverableBytes),
            CacheBytes = cleanup.Where(category => category.CategoryKey.Contains("cache", StringComparison.OrdinalIgnoreCase) || category.CategoryKey.Contains("temp", StringComparison.OrdinalIgnoreCase)).Sum(category => category.RecoverableBytes),
            LargestFolderBytes = folders.FirstOrDefault()?.Bytes ?? 0,
            CleanupMovedBytes = 0
        };
        await store.RecordStorageTimelinePointAsync(point);
        return await store.GetStorageTimelineAsync();
    }

    public Task<IReadOnlyList<StorageTimelinePoint>> LoadAsync()
    {
        return store.GetStorageTimelineAsync();
    }
}
