namespace KunToolbox.Services;

public class FileCopyService
{
    public string CopyToolFile(string sourcePath)
    {
        string full = AppPaths.ResolvePath(sourcePath);
        if (!System.IO.File.Exists(full))
            throw new System.IO.FileNotFoundException("找不到文件", full);

        string name = System.IO.Path.GetFileNameWithoutExtension(full);
        string safe = MakeSafeName(name);
        string dir = System.IO.Path.Combine(AppPaths.ToolsDirectory, $"{safe}_{DateTime.Now:yyyyMMddHHmmss}");
        System.IO.Directory.CreateDirectory(dir);

        string target = System.IO.Path.Combine(dir, System.IO.Path.GetFileName(full));
        System.IO.File.Copy(full, target, true);

        return AppPaths.ToRelative(target);
    }

    public string CopyImageFile(string sourcePath)
    {
        string full = AppPaths.ResolvePath(sourcePath);
        if (!System.IO.File.Exists(full))
            throw new System.IO.FileNotFoundException("找不到图片", full);

        string safe = MakeSafeName(System.IO.Path.GetFileNameWithoutExtension(full));
        string target = System.IO.Path.Combine(
            AppPaths.ImagesDirectory,
            $"{safe}_{DateTime.Now:yyyyMMddHHmmss}{System.IO.Path.GetExtension(full)}"
        );
        System.IO.File.Copy(full, target, true);

        return AppPaths.ToRelative(target);
    }

    private static string MakeSafeName(string name)
    {
        foreach (char c in System.IO.Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return string.IsNullOrWhiteSpace(name) ? "file" : name;
    }
}
