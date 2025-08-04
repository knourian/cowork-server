namespace CoWork.Framework.Helpers;
public static class PathHelper
{
    public static string NormalizeBasePath(string basePath)
    {
        if (string.IsNullOrWhiteSpace(basePath))
        {
            throw new ArgumentException("Base path cannot be null or empty.", nameof(basePath));
        }

        // Replace all forward/backward slashes with the OS-specific separator
        var normalized = basePath.Replace('/', Path.DirectorySeparatorChar)
                                 .Replace('\\', Path.DirectorySeparatorChar);

        // Remove leading directory separator if present
        if (normalized.StartsWith(Path.DirectorySeparatorChar))
        {
            normalized = normalized.TrimStart(Path.DirectorySeparatorChar);
        }

        // Get the absolute path for the current OS
        normalized = Path.GetFullPath(normalized);

        return normalized;
    }
}
