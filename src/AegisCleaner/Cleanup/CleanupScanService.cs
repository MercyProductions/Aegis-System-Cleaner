using AegisCleaner.Data;
using AegisCleaner.Models;
using AegisCleaner.Services;
using AegisCleaner.Utilities;

namespace AegisCleaner.Cleanup;

public sealed class CleanupScanService(AppDataStore store, SafetyService safetyService)
{
    private const int MaxFilesPerCategory = 25000;
    private const int MaxPreviewFilesPerCategory = 5000;

    public async Task<IReadOnlyList<CleanupCategory>> ScanAsync(string? testRoot = null)
    {
        var categories = BuildCategories(testRoot);
        await Task.Run(() =>
        {
            foreach (var category in categories)
            {
                ScanCategory(category);
            }
        });

        await store.LogActionAsync("Cleanup", "Preview scan", $"Scanned {categories.Count} conservative cleanup categories.", true);
        return categories;
    }

    public async Task<CleanupExecutionResult> DryRunSelectedAsync(IEnumerable<CleanupCategory> categories)
    {
        var selected = categories.Where(category => category.IsSelected).ToList();
        var manifest = new CleanupManifest
        {
            BatchId = $"dryrun-{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}",
            Mode = "DryRun"
        };

        foreach (var category in selected)
        {
            manifest.Items.AddRange(category.PreviewFiles.Select(file => new CleanupManifestItem
            {
                CategoryKey = category.CategoryKey,
                CategoryName = category.Name,
                SourcePath = file.Path,
                Bytes = file.Bytes,
                LastWriteTime = file.LastWriteTime,
                Status = "Previewed"
            }));
        }

        var manifestPath = await safetyService.SaveManifestAsync(manifest);
        await store.LogActionAsync("Cleanup", "Dry-run preview", $"Prepared dry-run manifest with {manifest.Items.Count} files at {manifestPath}.", true);
        return new CleanupExecutionResult
        {
            BatchId = manifest.BatchId,
            ManifestPath = manifestPath,
            FoundFiles = manifest.Items.Count,
            FoundBytes = manifest.Items.Sum(item => item.Bytes)
        };
    }

    public async Task<CleanupExecutionResult> CleanupSelectedAsync(IEnumerable<CleanupCategory> categories)
    {
        var selected = categories.Where(category => category.IsSelected).ToList();
        if (selected.Count == 0)
        {
            return new CleanupExecutionResult
            {
                BatchId = string.Empty,
                ManifestPath = string.Empty
            };
        }

        var previewFiles = selected.SelectMany(category => category.PreviewFiles).ToList();
        var batchId = await store.BeginActionBatchAsync("Cleanup", "Cleanup selected categories", string.Empty, $"{previewFiles.Count} files queued.", true);
        var manifest = new CleanupManifest
        {
            BatchId = batchId,
            Mode = "Cleanup"
        };
        var moved = 0;
        var skipped = 0;
        long movedBytes = 0;
        var skippedPaths = new List<string>();
        var pendingItems = selected
            .SelectMany(category => category.PreviewFiles.Select(file => (category, file)))
            .ToList();

        foreach (var item in pendingItems)
        {
            manifest.Items.Add(new CleanupManifestItem
            {
                CategoryKey = item.category.CategoryKey,
                CategoryName = item.category.Name,
                SourcePath = item.file.Path,
                Bytes = item.file.Bytes,
                LastWriteTime = item.file.LastWriteTime,
                Status = "Queued"
            });
        }

        var manifestPath = await safetyService.SaveManifestAsync(manifest);
        foreach (var (category, file) in pendingItems)
        {
            var vaultPath = await safetyService.MoveToRollbackVaultAsync(file.Path, "Cleanup", batchId, manifestPath);
            if (vaultPath is null)
            {
                skipped++;
                skippedPaths.Add(file.Path);
                continue;
            }

            moved++;
            movedBytes += file.Bytes;
        }

        var detail = $"Moved {moved} files ({ByteFormatter.Format(movedBytes)}) into rollback vault. Skipped {skipped} locked or protected files.";
        manifest.SkippedPaths.AddRange(skippedPaths);
        manifestPath = await safetyService.SaveManifestAsync(manifest);
        await store.LogActionAsync("Cleanup", "Cleanup selected categories", detail, true);
        await store.CompleteActionBatchAsync(batchId, detail);
        return new CleanupExecutionResult
        {
            BatchId = batchId,
            ManifestPath = manifestPath,
            FoundFiles = pendingItems.Count,
            FoundBytes = pendingItems.Sum(item => item.file.Bytes),
            MovedFiles = moved,
            MovedBytes = movedBytes,
            SkippedFiles = skipped,
            SkippedPaths = skippedPaths
        };
    }

    public static List<CleanupCategory> BuildCategories(string? testRoot = null)
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
        var temp = Path.GetTempPath();

        if (!string.IsNullOrWhiteSpace(testRoot))
        {
            return
            [
                Category("Test temp files", "test-temp", "Fake temporary files in the Aegis test environment", "Uses only the generated test environment path and is safe for cleanup testing.", RiskLevel.Low, CleanupSafety.SafeDefault, Path.Combine(testRoot, "Temp")),
                Category("Test browser cache", "test-browser-cache", "Fake browser cache in the Aegis test environment", "Uses generated cache files to verify dry-runs, manifests, and rollback without touching real browser profiles.", RiskLevel.Low, CleanupSafety.SafeDefault, Path.Combine(testRoot, "BrowserCache")),
                Category("Test app leftovers", "test-leftovers", "Fake app leftover folders", "Generated app remnants for uninstall and leftover scanner testing.", RiskLevel.Low, CleanupSafety.SafeDefault, Path.Combine(testRoot, "AppLeftovers"))
            ];
        }

        var categories = new List<CleanupCategory>
        {
            Category("User temporary files", "user-temp", "Current-user temp workspace", "Removes temporary working files from the Windows temp area for this profile. User documents, Downloads, Desktop, pictures, videos, music, and game saves are excluded.", RiskLevel.Low, CleanupSafety.SafeDefault, temp),
            Category("Windows temp", "windows-temp", "System-wide temporary files", "Scans Windows temp locations only. Locked files are skipped and moved items are kept in the rollback vault.", RiskLevel.Medium, CleanupSafety.ReviewRecommended, Path.Combine(windows, "Temp")),
            Category("Browser cache", "browser-cache", "Chrome, Edge, Firefox, and Brave cache data", "Targets browser cache folders only. Passwords, sessions, saved logins, bookmarks, and profiles are never selected automatically.", RiskLevel.Low, CleanupSafety.SafeDefault,
                Path.Combine(local, "Google", "Chrome", "User Data", "Default", "Cache"),
                Path.Combine(local, "Google", "Chrome", "User Data", "Default", "Cache", "Cache_Data"),
                Path.Combine(local, "Microsoft", "Edge", "User Data", "Default", "Cache"),
                Path.Combine(local, "Microsoft", "Edge", "User Data", "Default", "Cache", "Cache_Data"),
                Path.Combine(local, "BraveSoftware", "Brave-Browser", "User Data", "Default", "Cache"),
                Path.Combine(local, "BraveSoftware", "Brave-Browser", "User Data", "Default", "Cache", "Cache_Data"),
                Path.Combine(local, "Mozilla", "Firefox", "Profiles")),
            Category("Shader cache", "shader-cache", "DirectX, NVIDIA, AMD, and game shader caches", "Clears rebuildable graphics shader caches. This may cause one-time shader recompilation in some apps and games.", RiskLevel.Low, CleanupSafety.SafeDefault,
                Path.Combine(local, "D3DSCache"),
                Path.Combine(local, "NVIDIA", "DXCache"),
                Path.Combine(local, "NVIDIA", "GLCache"),
                Path.Combine(local, "AMD", "DxCache"),
                Path.Combine(local, "AMD", "GLCache")),
            Category("Delivery Optimization cache", "delivery-cache", "Windows update delivery cache", "Reviews Microsoft Delivery Optimization cache used for update sharing and downloads.", RiskLevel.Medium, CleanupSafety.ReviewRecommended,
                Path.Combine(programData, "Microsoft", "Windows", "DeliveryOptimization", "Cache")),
            Category("Crash dumps", "crash-dumps", "Application and Windows crash diagnostics", "Targets crash dump files that can be large. Keep these if you are actively debugging a recent crash.", RiskLevel.Medium, CleanupSafety.ReviewRecommended,
                Path.Combine(local, "CrashDumps"),
                Path.Combine(windows, "Minidump"),
                Path.Combine(windows, "LiveKernelReports")),
            Category("Windows logs", "logs", "Conservative log cleanup candidates", "Finds old log files in temp/cache locations. Event logs and active diagnostic stores are not touched.", RiskLevel.Low, CleanupSafety.SafeDefault,
                Path.Combine(local, "Temp"),
                Path.Combine(windows, "Temp")),
            Category("Thumbnail cache", "thumb-cache", "Windows Explorer thumbnail databases", "Targets Explorer thumbnail cache databases. Windows rebuilds these automatically as folders are browsed.", RiskLevel.Low, CleanupSafety.SafeDefault,
                Path.Combine(local, "Microsoft", "Windows", "Explorer")),
            Category("Update leftovers", "update-leftovers", "Downloaded Windows update cache", "Reviews Windows update download leftovers. This is conservative and never modifies component store files.", RiskLevel.Medium, CleanupSafety.ReviewRecommended,
                Path.Combine(windows, "SoftwareDistribution", "Download")),
            Category("Installer remnants", "installer-remnants", "Patch cache and installer leftovers", "Manual-review category for old installer residue. Core Windows Installer metadata is not removed automatically.", RiskLevel.High, CleanupSafety.ManualOnly,
                Path.Combine(windows, "Installer", "$PatchCache$"),
                Path.Combine(programData, "Package Cache")),
            Category("Developer caches", "developer-cache", "NuGet, npm, pip, and build cache candidates", "Reviews rebuildable developer caches. Disabled by default because teams may rely on offline package caches.", RiskLevel.Medium, CleanupSafety.ReviewRecommended,
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages"),
                Path.Combine(roaming, "npm-cache"),
                Path.Combine(local, "pip", "Cache"))
        };

        foreach (var category in categories.Where(category => category.Safety == CleanupSafety.SafeDefault))
        {
            category.IsSelected = true;
        }

        return categories;
    }

    private static CleanupCategory Category(string name, string key, string description, string explanation, RiskLevel risk, CleanupSafety safety, params string[] roots)
    {
        var category = new CleanupCategory
        {
            Name = name,
            CategoryKey = key,
            Description = description,
            Explanation = explanation,
            Risk = risk,
            Safety = safety,
            IsSelected = safety == CleanupSafety.SafeDefault
        };
        category.SafeRoots.AddRange(roots.Where(root => !string.IsNullOrWhiteSpace(root)).Distinct(StringComparer.OrdinalIgnoreCase));
        return category;
    }

    private static void ScanCategory(CleanupCategory category)
    {
        long bytes = 0;
        var count = 0;
        category.PreviewFiles.Clear();
        category.PathSamples.Clear();
        ValidateCategory(category);
        foreach (var root in category.SafeRoots.Where(Directory.Exists))
        {
            foreach (var file in EnumerateSafeFiles(root, category.CategoryKey).Take(MaxFilesPerCategory))
            {
                var length = TryLength(file);
                if (length <= 0)
                {
                    continue;
                }

                bytes += length;
                count++;
                if (category.PathSamples.Count < 5)
                {
                    category.PathSamples.Add(file);
                }

                if (category.PreviewFiles.Count < MaxPreviewFilesPerCategory)
                {
                    category.PreviewFiles.Add(new CleanupFilePreview
                    {
                        CategoryKey = category.CategoryKey,
                        CategoryName = category.Name,
                        Path = file,
                        Bytes = length,
                        LastWriteTime = TryLastWrite(file),
                        Risk = category.Risk,
                        Reason = category.Description,
                        SafetyDecision = category.ValidationSummary
                    });
                }
            }
        }

        category.RecoverableBytes = bytes;
        category.FileCount = count;
        category.LocationSummary = category.SafeRoots.Count(root => Directory.Exists(root)) switch
        {
            0 => "No matching locations found",
            1 => "1 location scanned",
            var n => $"{n} locations scanned"
        };
    }

    private static void ValidateCategory(CleanupCategory category)
    {
        var unsafeRoots = category.SafeRoots.Where(PathSafety.IsUserContentPath).ToList();
        category.IsPathValidated = unsafeRoots.Count == 0;
        category.ValidationSummary = category.IsPathValidated
            ? "Validated: cache/temp/system-maintenance locations only; user content folders are excluded."
            : $"Blocked unsafe roots: {string.Join(", ", unsafeRoots)}";
    }

    private static IEnumerable<string> EnumerateSafeFiles(string root, string categoryKey)
    {
        if (PathSafety.IsUserContentPath(root))
        {
            yield break;
        }

        var stack = new Stack<string>();
        stack.Push(root);
        while (stack.Count > 0)
        {
            var current = stack.Pop();
            string[] files;
            try
            {
                files = Directory.GetFiles(current);
            }
            catch
            {
                continue;
            }

            foreach (var file in files)
            {
                if (PathSafety.IsUserContentPath(file))
                {
                    continue;
                }

                if (!ShouldIncludeFile(categoryKey, file))
                {
                    continue;
                }

                yield return file;
            }

            string[] directories;
            try
            {
                directories = Directory.GetDirectories(current);
            }
            catch
            {
                continue;
            }

            foreach (var directory in directories.Where(directory => !PathSafety.IsUserContentPath(directory)))
            {
                stack.Push(directory);
            }
        }
    }

    private static bool ShouldIncludeFile(string categoryKey, string file)
    {
        var normalized = file.Replace('/', '\\');
        return categoryKey switch
        {
            "browser-cache" => normalized.Contains(@"\Cache\", StringComparison.OrdinalIgnoreCase)
                || normalized.Contains(@"\Cache_Data\", StringComparison.OrdinalIgnoreCase)
                || normalized.Contains(@"\cache2\entries\", StringComparison.OrdinalIgnoreCase)
                || normalized.Contains(@"\Code Cache\", StringComparison.OrdinalIgnoreCase)
                || normalized.Contains(@"\GPUCache\", StringComparison.OrdinalIgnoreCase),
            "thumb-cache" => Path.GetFileName(file).StartsWith("thumbcache", StringComparison.OrdinalIgnoreCase),
            "logs" => file.EndsWith(".log", StringComparison.OrdinalIgnoreCase) || file.EndsWith(".etl", StringComparison.OrdinalIgnoreCase),
            "installer-remnants" => !normalized.Contains(@"\Windows\Installer\", StringComparison.OrdinalIgnoreCase)
                || normalized.Contains(@"\$PatchCache$\", StringComparison.OrdinalIgnoreCase),
            _ => true
        };
    }

    private static long TryLength(string file)
    {
        try
        {
            return new FileInfo(file).Length;
        }
        catch
        {
            return 0;
        }
    }

    private static DateTime TryLastWrite(string file)
    {
        try
        {
            return File.GetLastWriteTime(file);
        }
        catch
        {
            return DateTime.MinValue;
        }
    }
}
