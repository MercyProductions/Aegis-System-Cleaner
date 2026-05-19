namespace AegisCleaner.Utilities;

public static class PathSafety
{
    private static readonly string[] UserContentFolders =
    [
        Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
        Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
        Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads")
    ];

    public static bool IsUserContentPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        var fullPath = TryFullPath(path);
        return UserContentFolders
            .Where(folder => !string.IsNullOrWhiteSpace(folder))
            .Select(TryFullPath)
            .Any(folder => fullPath.StartsWith(folder, StringComparison.OrdinalIgnoreCase));
    }

    public static string TryFullPath(string path)
    {
        try
        {
            return Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }
        catch
        {
            return path;
        }
    }
}
