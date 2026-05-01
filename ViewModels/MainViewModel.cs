using System.Collections.ObjectModel;
using KunToolbox.Models;
using KunToolbox.Services;

namespace KunToolbox.ViewModels;

public class MainViewModel : ObservableObject
{
    private readonly ConfigService _configService = new();
    private readonly SearchService _searchService = new();
    private readonly HardwareInfoService _hardwareInfoService = new();

    private ToolboxConfig _config = new();
    private string _currentCategory = "全部工具";
    private string _searchText = "";

    public ObservableCollection<string> Categories { get; } = new();
    public ObservableCollection<ToolItem> DisplayItems { get; } = new();
    public ObservableCollection<HardwareInfoEntry> HardwareItems { get; } = new();

    public ToolboxConfig Config => _config;

    public string CurrentCategory
    {
        get => _currentCategory;
        set
        {
            if (SetProperty(ref _currentCategory, value))
            {
                OnPropertyChanged(nameof(IsHardwareInfo));
                OnPropertyChanged(nameof(IsAllTools));
                RefreshDisplayItems();
            }
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                RefreshDisplayItems();
        }
    }

    public bool IsHardwareInfo => CurrentCategory == "硬件信息";
    public bool IsAllTools => CurrentCategory == "全部工具";

    public void Load()
    {
        _config = _configService.Load();
        RebuildSidebarCategories();

        if (Categories.Count > 0 && !Categories.Contains(CurrentCategory))
            CurrentCategory = Categories[0];

        LoadHardwareInfo();
        RefreshDisplayItems();
    }

    public void Save()
    {
        _configService.Save(_config);
    }

    public void Reload()
    {
        Load();
    }

    public void RebuildSidebarCategories()
    {
        Categories.Clear();

        foreach (var name in ConfigService.SidebarItems)
            Categories.Add(name);

        foreach (var cat in _config.Categories)
        {
            if (!Categories.Contains(cat.Name))
                Categories.Add(cat.Name);
        }
    }

    public void RefreshDisplayItems()
    {
        DisplayItems.Clear();

        if (IsHardwareInfo)
            return;

        IEnumerable<ToolItem> source;

        if (IsAllTools)
        {
            source = _config.Categories.SelectMany(c => c.Items ?? new List<ToolItem>());
        }
        else
        {
            var category = _config.Categories.FirstOrDefault(c => c.Name == CurrentCategory);
            if (category == null) return;
            source = category.Items;
        }

        foreach (var item in _searchService.Filter(source, SearchText))
            DisplayItems.Add(item);
    }

    public void LoadHardwareInfo()
    {
        HardwareItems.Clear();
        foreach (var item in _hardwareInfoService.GetBasicInfo())
            HardwareItems.Add(item);
    }

    public ToolCategory? GetCurrentCategory()
        => _config.Categories.FirstOrDefault(c => c.Name == CurrentCategory);

    public List<string> RealCategoryNames()
        => _config.Categories.Select(c => c.Name).ToList();

    public bool IsVirtualPage(string name)
        => name == "全部工具" || name == "硬件信息";

    public void AddItemToCategory(string categoryName, ToolItem item)
    {
        var cat = _config.Categories.FirstOrDefault(c => c.Name == categoryName);
        if (cat == null)
        {
            cat = new ToolCategory { Name = categoryName };
            _config.Categories.Add(cat);
            RebuildSidebarCategories();
        }

        cat.Items.Add(item);
        Save();
        RefreshDisplayItems();
    }

    public bool AddCategory(string name)
    {
        name = name.Trim();
        if (string.IsNullOrWhiteSpace(name)) return false;
        if (ConfigService.VirtualPages.Contains(name)) return false;
        if (_config.Categories.Any(c => c.Name == name)) return false;

        _config.Categories.Add(new ToolCategory
        {
            Name = name,
            Items = new List<ToolItem>()
        });

        RebuildSidebarCategories();
        Save();
        return true;
    }

    public bool DeleteCategoryMoveToOther(string name)
    {
        name = name.Trim();

        if (ConfigService.VirtualPages.Contains(name)) return false;
        if (ConfigService.DefaultCategories.Contains(name)) return false;
        if (name == "其他工具") return false;

        var target = _config.Categories.FirstOrDefault(c => c.Name == name);
        if (target == null) return false;

        var other = _config.Categories.FirstOrDefault(c => c.Name == "其他工具");
        if (other == null)
        {
            other = new ToolCategory { Name = "其他工具" };
            _config.Categories.Add(other);
        }

        other.Items.AddRange(target.Items);
        _config.Categories.Remove(target);

        if (CurrentCategory == name)
            CurrentCategory = "其他工具";

        RebuildSidebarCategories();
        Save();
        RefreshDisplayItems();
        return true;
    }

    public void RemoveItem(ToolItem item)
    {
        item.Hidden = true;
        Save();
        RefreshDisplayItems();
    }
}
