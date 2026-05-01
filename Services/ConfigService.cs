using System.IO;
using System.Text.Json;
using KunToolbox.Models;

namespace KunToolbox.Services;

public class ConfigService
{
    public static readonly string[] VirtualPages =
    {
        "全部工具",
        "硬件信息"
    };

    public static readonly string[] DefaultCategories =
    {
        "网页收藏",
        "应用商店",
        "游戏工具",
        "硬件工具",
        "自定义工具",
        "其他工具"
    };

    public static readonly string[] SidebarItems =
    {
        "全部工具",
        "硬件信息",
        "网页收藏",
        "应用商店",
        "游戏工具",
        "硬件工具",
        "自定义工具",
        "其他工具"
    };

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public ToolboxConfig Load()
    {
        Directory.CreateDirectory(AppPaths.DataDirectory);

        if (!File.Exists(AppPaths.ConfigPath))
        {
            var cfg = CreateDefaultConfig();
            Save(cfg);
            return cfg;
        }

        try
        {
            string json = File.ReadAllText(AppPaths.ConfigPath);
            var cfg = JsonSerializer.Deserialize<ToolboxConfig>(json, _jsonOptions) ?? CreateDefaultConfig();
            Normalize(cfg);
            Save(cfg);
            return cfg;
        }
        catch
        {
            string backup = Path.Combine(AppPaths.DataDirectory, $"tools_broken_{DateTime.Now:yyyyMMdd_HHmmss}.json");
            try { File.Copy(AppPaths.ConfigPath, backup, true); } catch { }
            var cfg = CreateDefaultConfig();
            Save(cfg);
            return cfg;
        }
    }

    public void Save(ToolboxConfig config)
    {
        Directory.CreateDirectory(AppPaths.DataDirectory);
        string json = JsonSerializer.Serialize(config, _jsonOptions);
        File.WriteAllText(AppPaths.ConfigPath, json);
    }

    public bool IsVirtualPage(string name)
        => VirtualPages.Contains(name);

    public bool IsDefaultCategory(string name)
        => DefaultCategories.Contains(name);

    public bool CanDeleteCategory(string name)
        => !IsVirtualPage(name) && !IsDefaultCategory(name);

    private ToolboxConfig CreateDefaultConfig()
    {
        var cfg = new ToolboxConfig();

        foreach (var name in DefaultCategories)
        {
            cfg.Categories.Add(new ToolCategory
            {
                Name = name,
                Items = new List<ToolItem>()
            });
        }

        AddDefaultStore(cfg);
        return cfg;
    }

    private void Normalize(ToolboxConfig cfg)
    {
        cfg.Settings ??= new AppSettings();
        cfg.Categories ??= new List<ToolCategory>();

        // 兼容旧数据：如果以前 tools.json 里有“全部工具/硬件信息”真实分类，把其中工具迁移到“其他工具”
        var other = GetOrCreateCategory(cfg, "其他工具");
        foreach (var virtualName in VirtualPages)
        {
            var old = cfg.Categories.FirstOrDefault(c => c.Name == virtualName);
            if (old != null)
            {
                if (old.Items != null && old.Items.Count > 0)
                    other.Items.AddRange(old.Items);
                cfg.Categories.Remove(old);
            }
        }

        foreach (var name in DefaultCategories)
        {
            GetOrCreateCategory(cfg, name);
        }

        foreach (var c in cfg.Categories)
        {
            c.Items ??= new List<ToolItem>();
            foreach (var item in c.Items)
            {
                if (string.IsNullOrWhiteSpace(item.Id))
                    item.Id = Guid.NewGuid().ToString("N");
                if (string.IsNullOrWhiteSpace(item.Type))
                    item.Type = "exe";
            }
        }

        AddDefaultStore(cfg);
    }

    private ToolCategory GetOrCreateCategory(ToolboxConfig cfg, string name)
    {
        var cat = cfg.Categories.FirstOrDefault(c => c.Name == name);
        if (cat != null)
        {
            cat.Items ??= new List<ToolItem>();
            return cat;
        }

        cat = new ToolCategory
        {
            Name = name,
            Items = new List<ToolItem>()
        };
        cfg.Categories.Add(cat);
        return cat;
    }

    private void AddDefaultStore(ToolboxConfig cfg)
    {
        var store = cfg.Categories.FirstOrDefault(c => c.Name == "应用商店");
        if (store == null) return;

        AddStoreItem(store, "Visual Studio Code", "https://code.visualstudio.com/", "代码编辑器官网");
        AddStoreItem(store, "Python", "https://www.python.org/downloads/", "Python 官网下载");
        AddStoreItem(store, "Git", "https://git-scm.com/", "Git 版本管理工具");
        AddStoreItem(store, "7-Zip", "https://www.7-zip.org/", "开源压缩软件");
        AddStoreItem(store, "Everything", "https://www.voidtools.com/", "本地文件搜索工具");
    }

    private void AddStoreItem(ToolCategory store, string name, string url, string desc)
    {
        if (store.Items.Any(i => i.Name == name && i.Type == "url")) return;

        store.Items.Add(new ToolItem
        {
            Name = name,
            Type = "url",
            Path = url,
            Description = desc,
            AddedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            Hidden = false
        });
    }
}
