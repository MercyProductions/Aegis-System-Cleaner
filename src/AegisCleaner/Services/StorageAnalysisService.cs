using AegisCleaner.Models;
using AegisCleaner.Utilities;
using System.Security.Cryptography;

namespace AegisCleaner.Services;

public sealed class StorageAnalysisService
{
    public Task<IReadOnlyList<StorageSlice>> GetDriveSlicesAsync()
    {
        return Task.Run<IReadOnlyList<StorageSlice>>(() =>
        {
            var colors = new[] { "#42C7FF", "#7C8CFF", "#8CE8C7", "#F5C35B", "#FF8A4C" };
            return DriveInfo.GetDrives()
                .Where(drive => drive.IsReady)
                .Select((drive, index) => new StorageSlice
                {
                    Name = $"{drive.Name.TrimEnd('\\')} used",
                    Bytes = drive.TotalSize - drive.AvailableFreeSpace,
                    Color = colors[index % colors.Length]
                })
                .ToList();
        });
    }

    public Task<IReadOnlyList<StorageItem>> FindLargeFilesAsync()
    {
        return Task.Run<IReadOnlyList<StorageItem>>(() =>
        {
            var roots = new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)
            }.Where(Directory.Exists);

            return roots.SelectMany(root => SafeEnumerateFiles(root, 1200))
                .Where(file => !PathSafety.IsUserContentPath(file) || IsAnalysisOnlyExtension(file))
                .Select(file => ToStorageItem(file))
                .Where(item => item is not null)
                .Cast<StorageItem>()
                .OrderByDescending(item => item.Bytes)
                .Take(80)
                .ToList();
        });
    }

    public Task<IReadOnlyList<FolderSizeItem>> FindLargestFoldersAsync()
    {
        return Task.Run<IReadOnlyList<FolderSizeItem>>(() =>
        {
            var roots = new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Packages"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Temp")
            }.Where(path => !string.IsNullOrWhiteSpace(path) && Directory.Exists(path));

            return roots
                .SelectMany(root => SafeEnumerateDirectories(root, 250))
                .Select(GetFolderSize)
                .Where(item => item is not null && item.Bytes > 50L * 1024L * 1024L)
                .Cast<FolderSizeItem>()
                .OrderByDescending(item => item.Bytes)
                .Take(50)
                .ToList();
        });
    }

    public Task<IReadOnlyList<StorageItem>> FindOldInstallersAsync()
    {
        return Task.Run<IReadOnlyList<StorageItem>>(() =>
        {
            var roots = new[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"),
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)
            }.Where(Directory.Exists);

            return roots
                .SelectMany(root => SafeEnumerateFiles(root, 1800))
                .Where(file => file.EndsWith(".msi", StringComparison.OrdinalIgnoreCase) || file.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                .Select(ToStorageItem)
                .Where(item => item is not null && item.LastWriteTime < DateTime.Now.AddDays(-45))
                .Cast<StorageItem>()
                .OrderByDescending(item => item.Bytes)
                .Take(80)
                .ToList();
        });
    }

    public Task<IReadOnlyList<FolderSizeItem>> FindGameLauncherCachesAsync()
    {
        return Task.Run<IReadOnlyList<FolderSizeItem>>(() =>
        {
            var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            var roots = new[]
            {
                Path.Combine(local, "Steam", "htmlcache"),
                Path.Combine(local, "EpicGamesLauncher", "Saved", "webcache"),
                Path.Combine(local, "NVIDIA Corporation", "NVIDIA GeForce Experience", "CefCache"),
                Path.Combine(programData, "Battle.net", "Cache"),
                Path.Combine(programData, "Electronic Arts", "EA Desktop", "Cache")
            }.Where(Directory.Exists);

            return roots
                .Select(GetFolderSize)
                .Where(item => item is not null)
                .Cast<FolderSizeItem>()
                .OrderByDescending(item => item.Bytes)
                .ToList();
        });
    }

    public Task<IReadOnlyList<DuplicateGroup>> FindDuplicatesAsync()
    {
        return Task.Run<IReadOnlyList<DuplicateGroup>>(() =>
        {
            var roots = new[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"),
                Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                Environment.GetFolderPath(Environment.SpecialFolder.MyVideos)
            }.Where(Directory.Exists);

            var candidates = roots.SelectMany(root => SafeEnumerateFiles(root, 800))
                .Where(IsAnalysisOnlyExtension)
                .Select(ToStorageItem)
                .Where(item => item is not null && item.Bytes > 1024 * 1024)
                .Cast<StorageItem>()
                .GroupBy(item => item.Bytes)
                .Where(group => group.Count() > 1);

            var groups = new List<DuplicateGroup>();
            foreach (var sizeGroup in candidates)
            {
                var hashed = new Dictionary<string, List<StorageItem>>(StringComparer.OrdinalIgnoreCase);
                foreach (var item in sizeGroup.Take(80))
                {
                    var hash = TryHash(item.Path);
                    if (hash is null)
                    {
                        continue;
                    }

                    if (!hashed.TryGetValue(hash, out var list))
                    {
                        list = [];
                        hashed[hash] = list;
                    }

                    list.Add(item);
                }

                groups.AddRange(hashed
                    .Where(pair => pair.Value.Count > 1)
                    .Select(pair => new DuplicateGroup
                    {
                        Fingerprint = pair.Key,
                        BytesEach = pair.Value[0].Bytes,
                        RecoverableBytes = pair.Value[0].Bytes * (pair.Value.Count - 1),
                        Files = pair.Value.OrderByDescending(file => file.LastWriteTime).ToList()
                    }));
            }

            return groups.OrderByDescending(group => group.RecoverableBytes).Take(30).ToList();
        });
    }

    public IReadOnlyList<Recommendation> BuildStorageRecommendations(
        IEnumerable<StorageItem> largeFiles,
        IEnumerable<DuplicateGroup> duplicates,
        IEnumerable<FolderSizeItem>? launcherCaches = null)
    {
        var recs = new List<Recommendation>();
        var duplicateBytes = duplicates.Sum(group => group.RecoverableBytes);
        if (duplicateBytes > 0)
        {
            recs.Add(new Recommendation
            {
                Title = "Duplicate candidates found",
                Detail = $"{ByteFormatter.Format(duplicateBytes)} may be recoverable after manual review. Aegis never auto-deletes duplicates.",
                Risk = RiskLevel.Low,
                Action = "Review duplicates"
            });
        }

        var installerBytes = largeFiles
            .Where(item => item.Path.EndsWith(".msi", StringComparison.OrdinalIgnoreCase) || item.Path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            .Sum(item => item.Bytes);
        if (installerBytes > 1024L * 1024L * 1024L)
        {
            recs.Add(new Recommendation
            {
                Title = "Old installer storage pressure",
                Detail = $"{ByteFormatter.Format(installerBytes)} in installers was detected. Archive or remove manually after verifying installers are no longer needed.",
                Risk = RiskLevel.Medium,
                Action = "Analyze installers"
            });
        }

        recs.Add(new Recommendation
        {
            Title = "Cache growth tracking enabled",
            Detail = "Future scans will log recoverable space trends to SQLite so repeated buildup becomes visible.",
            Risk = RiskLevel.Low,
            Action = "Keep monitoring"
        });

        var launcherBytes = launcherCaches?.Sum(cache => cache.Bytes) ?? 0;
        if (launcherBytes > 0)
        {
            recs.Add(new Recommendation
            {
                Title = "Game launcher cache detected",
                Detail = $"{ByteFormatter.Format(launcherBytes)} in known launcher caches. Review before cleanup to avoid interrupting downloads.",
                Risk = RiskLevel.Low,
                Action = "Review launcher caches"
            });
        }

        return recs;
    }

    private static IEnumerable<string> SafeEnumerateDirectories(string root, int max)
    {
        var stack = new Stack<string>();
        var seen = 0;
        stack.Push(root);
        while (stack.Count > 0 && seen < max)
        {
            var current = stack.Pop();
            string[] dirs;
            try
            {
                dirs = Directory.GetDirectories(current);
            }
            catch
            {
                continue;
            }

            foreach (var dir in dirs)
            {
                seen++;
                yield return dir;
                if (seen >= max)
                {
                    yield break;
                }

                if (!dir.Contains(@"\AppData\Local\Application Data", StringComparison.OrdinalIgnoreCase))
                {
                    stack.Push(dir);
                }
            }
        }
    }

    private static FolderSizeItem? GetFolderSize(string folder)
    {
        try
        {
            long bytes = 0;
            var count = 0;
            foreach (var file in SafeEnumerateFiles(folder, 1200))
            {
                try
                {
                    bytes += new FileInfo(file).Length;
                    count++;
                }
                catch
                {
                    // Ignore locked files during analysis.
                }
            }

            return new FolderSizeItem
            {
                Path = folder,
                Name = Path.GetFileName(folder.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)),
                Bytes = bytes,
                FileCount = count,
                Recommendation = PathSafety.IsUserContentPath(folder) ? "Analysis only" : "Review cleanup/archive options"
            };
        }
        catch
        {
            return null;
        }
    }

    private static IEnumerable<string> SafeEnumerateFiles(string root, int max)
    {
        var stack = new Stack<string>();
        var seen = 0;
        stack.Push(root);
        while (stack.Count > 0 && seen < max)
        {
            var current = stack.Pop();
            string[] files;
            try
            {
                files = Directory.GetFiles(current);
            }
            catch
            {
                files = [];
            }

            foreach (var file in files)
            {
                seen++;
                yield return file;
                if (seen >= max)
                {
                    yield break;
                }
            }

            string[] dirs;
            try
            {
                dirs = Directory.GetDirectories(current);
            }
            catch
            {
                continue;
            }

            foreach (var dir in dirs.Where(dir => !dir.Contains(@"\AppData\Local\Application Data", StringComparison.OrdinalIgnoreCase)))
            {
                stack.Push(dir);
            }
        }
    }

    private static StorageItem? ToStorageItem(string file)
    {
        try
        {
            var info = new FileInfo(file);
            return new StorageItem
            {
                Name = info.Name,
                Path = info.FullName,
                Bytes = info.Length,
                LastWriteTime = info.LastWriteTime,
                Kind = info.Extension.TrimStart('.').ToUpperInvariant(),
                Recommendation = IsAnalysisOnlyExtension(file) ? "Manual review only" : "System cache candidate"
            };
        }
        catch
        {
            return null;
        }
    }

    private static bool IsAnalysisOnlyExtension(string file)
    {
        var ext = Path.GetExtension(file);
        return ext.Equals(".mp4", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".mov", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".mkv", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".jpg", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".png", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".webp", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".msi", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".exe", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".zip", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".7z", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".rar", StringComparison.OrdinalIgnoreCase);
    }

    private static string? TryHash(string file)
    {
        try
        {
            using var stream = File.OpenRead(file);
            Span<byte> buffer = stackalloc byte[32];
            SHA256.HashData(stream, buffer);
            return Convert.ToHexString(buffer);
        }
        catch
        {
            return null;
        }
    }
}
