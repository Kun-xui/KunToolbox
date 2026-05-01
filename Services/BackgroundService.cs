using Microsoft.Win32;
using KunToolbox.Models;

namespace KunToolbox.Services;

public class BackgroundService
{
    public string? ChooseAndCopyBackground()
    {
        var dlg = new OpenFileDialog
        {
            Title = "选择背景图片",
            Filter = "图片文件|*.png;*.jpg;*.jpeg;*.bmp|所有文件|*.*"
        };

        if (dlg.ShowDialog() != true)
            return null;

        string src = dlg.FileName;
        if (!System.IO.File.Exists(src))
            return null;

        string dir = System.IO.Path.Combine(AppPaths.BaseDirectory, "Assets", "Backgrounds");
        System.IO.Directory.CreateDirectory(dir);

        string ext = System.IO.Path.GetExtension(src);
        string safeName = MakeSafeName(System.IO.Path.GetFileNameWithoutExtension(src));
        string target = System.IO.Path.Combine(dir, $"{safeName}_{DateTime.Now:yyyyMMddHHmmss}{ext}");

        System.IO.File.Copy(src, target, true);

        return AppPaths.ToRelative(target);
    }

    public static string ResolveBackground(AppSettings settings)
    {
        if (settings == null || !settings.EnableBackground)
            return "";

        string path = settings.BackgroundPath;
        if (string.IsNullOrWhiteSpace(path))
            return "";

        string full = AppPaths.ResolvePath(path);
        return System.IO.File.Exists(full) ? full : "";
    }

    private static string MakeSafeName(string name)
    {
        foreach (char c in System.IO.Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return string.IsNullOrWhiteSpace(name) ? "background" : name;
    }
}
