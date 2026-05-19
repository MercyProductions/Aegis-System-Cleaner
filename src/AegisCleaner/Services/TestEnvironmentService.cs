using AegisCleaner.Cleanup;
using AegisCleaner.Models;
using AegisCleaner.Utilities;

namespace AegisCleaner.Services;

public sealed class TestEnvironmentService(CleanupScanService cleanupScanService)
{
    public string TestRoot { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Aegis System Cleaner",
        "TestLab");

    public async Task<string> CreateAsync()
    {
        Directory.CreateDirectory(TestRoot);
        var folders = new[]
        {
            Path.Combine(TestRoot, "Temp"),
            Path.Combine(TestRoot, "BrowserCache"),
            Path.Combine(TestRoot, "AppLeftovers", "Contoso Player"),
            Path.Combine(TestRoot, "Startup"),
            Path.Combine(TestRoot, "Registry", "HKCU", "Software", "Contoso Player")
        };

        foreach (var folder in folders)
        {
            Directory.CreateDirectory(folder);
        }

        await WriteBytesAsync(Path.Combine(TestRoot, "Temp", "session.tmp"), 384 * 1024);
        await WriteBytesAsync(Path.Combine(TestRoot, "Temp", "installer-leftover.log"), 192 * 1024);
        await WriteBytesAsync(Path.Combine(TestRoot, "BrowserCache", "cache_0001.bin"), 1024 * 1024);
        await WriteBytesAsync(Path.Combine(TestRoot, "AppLeftovers", "Contoso Player", "old-cache.dat"), 768 * 1024);
        await File.WriteAllTextAsync(Path.Combine(TestRoot, "Startup", "Contoso Player.startup.json"), "{ \"name\": \"Contoso Player\", \"target\": \"missing.exe\" }");
        await File.WriteAllTextAsync(Path.Combine(TestRoot, "Registry", "HKCU", "Software", "Contoso Player", "fake-values.reg.json"), "{ \"InstallPath\": \"C:\\\\Missing\\\\Contoso\" }");

        return $"Test environment created at {TestRoot}";
    }

    public Task<IReadOnlyList<CleanupCategory>> ScanAsync()
    {
        return cleanupScanService.ScanAsync(TestRoot);
    }

    public Task<CleanupExecutionResult> DryRunAsync(IEnumerable<CleanupCategory> categories)
    {
        return cleanupScanService.DryRunSelectedAsync(categories);
    }

    public Task<CleanupExecutionResult> CleanupAsync(IEnumerable<CleanupCategory> categories)
    {
        return cleanupScanService.CleanupSelectedAsync(categories);
    }

    private static async Task WriteBytesAsync(string path, int length)
    {
        var bytes = new byte[length];
        Random.Shared.NextBytes(bytes);
        await File.WriteAllBytesAsync(path, bytes);
    }
}
