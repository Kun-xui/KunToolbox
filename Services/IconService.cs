namespace KunToolbox.Services;

public class IconService
{
    public string TryExtractAssociatedIcon(string filePath)
    {
        try
        {
            string full = AppPaths.ResolvePath(filePath);
            if (!System.IO.File.Exists(full)) return "";

            System.IO.Directory.CreateDirectory(AppPaths.IconsDirectory);

            string safe = MakeSafeName(System.IO.Path.GetFileNameWithoutExtension(full));
            string outFile = System.IO.Path.Combine(
                AppPaths.IconsDirectory,
                $"{safe}_{DateTime.Now:yyyyMMddHHmmss}.png"
            );

            using System.Drawing.Icon? icon = System.Drawing.Icon.ExtractAssociatedIcon(full);
            if (icon == null) return "";

            using System.Drawing.Bitmap bmp = icon.ToBitmap();
            bmp.Save(outFile, System.Drawing.Imaging.ImageFormat.Png);

            return AppPaths.ToRelative(outFile);
        }
        catch
        {
            return "";
        }
    }

    // 保留旧方法名，避免旧调用报错
    public string TryExtractIcon(string exePath)
    {
        return TryExtractAssociatedIcon(exePath);
    }

    private static string MakeSafeName(string name)
    {
        foreach (char c in System.IO.Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return string.IsNullOrWhiteSpace(name) ? "icon" : name;
    }
}
