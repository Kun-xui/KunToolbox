namespace KunToolbox.Services;

public static class AppPaths
{
    public static string BaseDirectory => AppContext.BaseDirectory;

    public static string DataDirectory => Ensure("Data");
    public static string ToolsDirectory => Ensure("Tools");
    public static string IconsDirectory => Ensure("Icons");
    public static string ImagesDirectory => Ensure("Images");

    public static string ConfigPath => System.IO.Path.Combine(DataDirectory, "tools.json");

    public static string Ensure(string name)
    {
        string path = System.IO.Path.Combine(BaseDirectory, name);
        System.IO.Directory.CreateDirectory(path);
        return path;
    }

    public static string ResolvePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "";
        if (System.IO.Path.IsPathRooted(path)) return path;
        return System.IO.Path.GetFullPath(
            System.IO.Path.Combine(BaseDirectory, path.Replace('/', System.IO.Path.DirectorySeparatorChar))
        );
    }

    public static string ToRelative(string fullPath)
    {
        try
        {
            var baseUri = new Uri(BaseDirectory.EndsWith(System.IO.Path.DirectorySeparatorChar)
                ? BaseDirectory
                : BaseDirectory + System.IO.Path.DirectorySeparatorChar);
            var fileUri = new Uri(fullPath);
            return Uri.UnescapeDataString(baseUri.MakeRelativeUri(fileUri).ToString())
                .Replace('/', System.IO.Path.DirectorySeparatorChar);
        }
        catch
        {
            return fullPath;
        }
    }
}
