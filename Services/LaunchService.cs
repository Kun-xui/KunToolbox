using System.Diagnostics;
using KunToolbox.Models;

namespace KunToolbox.Services;

public class LaunchService
{
    public void Launch(ToolItem item)
    {
        if (item == null) return;

        switch ((item.Type ?? "exe").ToLowerInvariant())
        {
            case "url":
                OpenUrl(item.Path);
                break;
            case "image":
                OpenFile(item.Path);
                break;
            default:
                OpenExecutable(item.Path);
                break;
        }
    }

    public void OpenUrl(string urlOrFile)
    {
        if (string.IsNullOrWhiteSpace(urlOrFile)) return;

        string resolved = AppPaths.ResolvePath(urlOrFile);

        // 支持本地 html / htm 文件，交给系统默认浏览器打开
        if (System.IO.File.Exists(resolved))
        {
            Process.Start(new ProcessStartInfo(resolved)
            {
                UseShellExecute = true
            });
            return;
        }

        // 支持 http / https
        Process.Start(new ProcessStartInfo(urlOrFile)
        {
            UseShellExecute = true
        });
    }

    public void OpenFile(string path)
    {
        string full = AppPaths.ResolvePath(path);
        if (!System.IO.File.Exists(full))
            throw new System.IO.FileNotFoundException("找不到文件", full);

        Process.Start(new ProcessStartInfo(full)
        {
            UseShellExecute = true
        });
    }

    public void OpenExecutable(string path)
    {
        string full = AppPaths.ResolvePath(path);
        if (!System.IO.File.Exists(full))
            throw new System.IO.FileNotFoundException("找不到程序", full);

        var psi = new ProcessStartInfo(full)
        {
            UseShellExecute = true,
            WorkingDirectory = System.IO.Path.GetDirectoryName(full) ?? AppPaths.BaseDirectory
        };

        Process.Start(psi);
    }
}
