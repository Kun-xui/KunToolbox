using System.Windows;
using System.Windows.Controls;
using KunToolbox.Models;
using KunToolbox.Services;
using KunToolbox.ViewModels;
using KunToolbox.Views;

namespace KunToolbox;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();
    private readonly LaunchService _launchService = new();
    private readonly IconService _iconService = new();
    private readonly FileCopyService _copyService = new();
    private readonly WebIconService _webIconService = new();
    private readonly BackgroundService _backgroundService = new();

    public MainWindow()
    {
        InitializeComponent();
        TryApplyWindowIcon();
        DataContext = _vm;
    }

    private void TryApplyWindowIcon()
    {
        try
        {
            string iconPath = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "AppIcons", "app.ico");
            if (!System.IO.File.Exists(iconPath))
                return;

            Icon = System.Windows.Media.Imaging.BitmapFrame.Create(new Uri(iconPath, UriKind.Absolute));
        }
        catch
        {
            // 图标文件损坏或格式不兼容时，不影响主程序启动。
            Icon = null;
        }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        _vm.Load();
        ApplyBackground();
        UpdateViewMode();
    }

    private void ApplyBackground()
    {
        try
        {
            string full = BackgroundService.ResolveBackground(_vm.Config.Settings);
            if (string.IsNullOrWhiteSpace(full))
            {
                RootBackgroundImage.Source = null;
                return;
            }

            var bmp = new System.Windows.Media.Imaging.BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(full, UriKind.Absolute);
            bmp.EndInit();
            bmp.Freeze();

            RootBackgroundImage.Source = bmp;
        }
        catch
        {
            RootBackgroundImage.Source = null;
        }
    }

    private void UpdateViewMode()
    {
        if (_vm.IsHardwareInfo)
        {
            ToolScrollViewer.Visibility = Visibility.Collapsed;
            HardwareScrollViewer.Visibility = Visibility.Visible;
        }
        else
        {
            ToolScrollViewer.Visibility = Visibility.Visible;
            HardwareScrollViewer.Visibility = Visibility.Collapsed;
        }
    }

    private void CategoryButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button btn && btn.Tag is string category)
        {
            _vm.CurrentCategory = category;
            if (_vm.IsHardwareInfo)
                _vm.LoadHardwareInfo();

            UpdateViewMode();
        }
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        _vm.Reload();
        UpdateViewMode();
    }

    private void OpenTool_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button btn && btn.Tag is ToolItem item)
        {
            try
            {
                if (item.Type == "image")
                {
                    var win = new ImagePreviewWindow(item);
                    win.Owner = this;
                    win.ShowDialog();
                    return;
                }

                _launchService.Launch(item);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message, "启动失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private async void AddExe_Click(object sender, RoutedEventArgs e)
    {
        string? targetCategory = ResolveTargetCategoryForAdd("exe");
        if (string.IsNullOrWhiteSpace(targetCategory))
            return;

        string defaultType = "exe";

        // 游戏工具每次询问添加程序还是网页
        if (_vm.CurrentCategory == "游戏工具")
        {
            var kindWin = new AddKindSelectWindow();
            kindWin.Owner = this;
            if (kindWin.ShowDialog() != true)
                return;

            defaultType = kindWin.SelectedKind;
        }

        var win = new AddToolWindow(targetCategory, _vm.RealCategoryNames(), defaultType);
        win.Owner = this;

        if (win.ShowDialog() != true || win.Result == null)
            return;

        var item = win.Result;

        if (!await PrepareItemBeforeAddAsync(item))
            return;

        _vm.AddItemToCategory(win.SelectedCategory, item);
    }

    private async void AddWeb_Click(object sender, RoutedEventArgs e)
    {
        string? targetCategory = ResolveTargetCategoryForAdd("url");
        if (string.IsNullOrWhiteSpace(targetCategory))
            return;

        string defaultType = "url";

        // 游戏工具每次询问添加程序还是网页
        if (_vm.CurrentCategory == "游戏工具")
        {
            var kindWin = new AddKindSelectWindow();
            kindWin.Owner = this;
            if (kindWin.ShowDialog() != true)
                return;

            defaultType = kindWin.SelectedKind;
        }

        var win = new AddToolWindow(targetCategory, _vm.RealCategoryNames(), defaultType);
        win.Owner = this;

        if (win.ShowDialog() == true && win.Result != null)
        {
            if (!await PrepareItemBeforeAddAsync(win.Result))
                return;

            _vm.AddItemToCategory(win.SelectedCategory, win.Result);
        }
    }

    private string? ResolveTargetCategoryForAdd(string type)
    {
        // 全部工具是汇总页，不允许直接作为保存目标，必须强制选择分类。
        if (_vm.CurrentCategory == "全部工具")
        {
            var choose = new CategorySelectWindow(_vm.RealCategoryNames(), type == "url" ? "网页收藏" : "自定义工具");
            choose.Owner = this;

            if (choose.ShowDialog() == true)
                return choose.SelectedCategory;

            return null;
        }

        if (_vm.CurrentCategory == "硬件信息")
            return type == "url" ? "网页收藏" : "硬件工具";

        return _vm.CurrentCategory;
    }

    private async Task<bool> PrepareItemBeforeAddAsync(ToolItem item)
    {
        string type = (item.Type ?? "exe").ToLowerInvariant();
        string ext = System.IO.Path.GetExtension(item.Path).ToLowerInvariant();

        if (type == "exe")
        {
            try
            {
                item.Path = ApplyCopyMode(item.Path);
            }
            catch (OperationCanceledException)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(item.Icon))
                item.Icon = _iconService.TryExtractAssociatedIcon(item.Path);

            return true;
        }

        if (type == "url")
        {
            // 本地 html/htm 文件：使用系统关联图标，不抓网页 favicon
            string resolved = AppPaths.ResolvePath(item.Path);
            if (System.IO.File.Exists(resolved) && ext is ".html" or ".htm")
            {
                item.Icon = _iconService.TryExtractAssociatedIcon(item.Path);
                return true;
            }

            // 普通网页：后台抓取 /favicon.ico
            if (string.IsNullOrWhiteSpace(item.Icon))
                item.Icon = await _webIconService.TryGetFaviconAsync(item.Path);

            return true;
        }

        if (type == "image")
        {
            if (string.IsNullOrWhiteSpace(item.Icon))
                item.Icon = item.Path;

            return true;
        }

        return true;
    }

    private string ApplyCopyMode(string path)
    {
        string mode = _vm.Config.Settings.DefaultAddMode;

        if (mode == "Copy")
            return _copyService.CopyToolFile(path);

        if (mode == "Reference")
            return path;

        var result = System.Windows.MessageBox.Show(
            "是否把这个程序复制到工具箱目录？\n\n是：复制到 Tools 目录\n否：只保存原始路径\n取消：取消添加",
            "添加程序",
            MessageBoxButton.YesNoCancel,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
            return _copyService.CopyToolFile(path);

        if (result == MessageBoxResult.No)
            return path;

        throw new OperationCanceledException("已取消添加");
    }

    private void EditTool_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button btn && btn.Tag is ToolItem item)
        {
            var win = new EditToolWindow(item, _vm.Categories.ToList(), _vm.CurrentCategory);
            win.Owner = this;

            if (win.ShowDialog() == true)
            {
                _vm.Save();
                _vm.RefreshDisplayItems();
            }
        }
    }

    private void DeleteTool_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button btn && btn.Tag is ToolItem item)
        {
            if (System.Windows.MessageBox.Show($"确定隐藏“{item.Name}”吗？", "删除", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                _vm.RemoveItem(item);
            }
        }
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var win = new SettingsWindow(
            _vm.Config.Settings,
            _vm.Categories.ToList(),
            name => _vm.AddCategory(name),
            name => _vm.DeleteCategoryMoveToOther(name),
            () => _backgroundService.ChooseAndCopyBackground());

        win.Owner = this;

        if (win.ShowDialog() == true)
        {
            _vm.Save();
            ApplyBackground();
            _vm.RebuildSidebarCategories();
            _vm.RefreshDisplayItems();
        }
    }

    private void Window_DragOver(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effects = DragDropEffects.None;
            e.Handled = true;
            return;
        }

        string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
        e.Effects = files.Any(IsSupportedDropFile) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private async void Window_Drop(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(DataFormats.FileDrop))
            return;

        string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

        int count = 0;
        foreach (string file in files)
        {
            try
            {
                if (await TryAddDroppedFileAsync(file))
                    count++;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"导入失败：\n{file}\n\n{ex.Message}",
                    "拖拽导入失败",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        if (count > 0)
        {
            _vm.Save();
            _vm.RefreshDisplayItems();
            System.Windows.MessageBox.Show($"已导入 {count} 个项目。", "拖拽导入完成");
        }
    }

    private bool IsSupportedDropFile(string file)
    {
        if (string.IsNullOrWhiteSpace(file) || !System.IO.File.Exists(file))
            return false;

        string ext = System.IO.Path.GetExtension(file).ToLowerInvariant();
        return ext is ".exe" or ".bat" or ".cmd" or ".html" or ".htm" or ".url" or ".png" or ".jpg" or ".jpeg" or ".bmp";
    }

    private async Task<bool> TryAddDroppedFileAsync(string file)
    {
        if (!IsSupportedDropFile(file))
            return false;

        string ext = System.IO.Path.GetExtension(file).ToLowerInvariant();

        if (ext is ".exe" or ".bat" or ".cmd")
        {
            string finalPath = file;

            try
            {
                finalPath = ApplyCopyMode(file);
            }
            catch (OperationCanceledException)
            {
                return false;
            }

            var item = new ToolItem
            {
                Name = System.IO.Path.GetFileNameWithoutExtension(file),
                Type = "exe",
                Path = finalPath,
                Description = "拖拽导入的本地程序",
                AddedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                Hidden = false
            };

            item.Icon = _iconService.TryExtractAssociatedIcon(finalPath);

            _vm.AddItemToCategory(GetDropTargetCategory("exe"), item);
            return true;
        }

        if (ext is ".html" or ".htm")
        {
            var item = new ToolItem
            {
                Name = System.IO.Path.GetFileNameWithoutExtension(file),
                Type = "url",
                Path = file,
                Description = "拖拽导入的本地网页文件",
                Icon = _iconService.TryExtractAssociatedIcon(file),
                AddedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                Hidden = false
            };

            _vm.AddItemToCategory(GetDropTargetCategory("url"), item);
            return true;
        }

        if (ext == ".url")
        {
            string url = ReadInternetShortcutUrl(file);
            if (string.IsNullOrWhiteSpace(url))
                return false;

            var item = new ToolItem
            {
                Name = System.IO.Path.GetFileNameWithoutExtension(file),
                Type = "url",
                Path = url,
                Description = "拖拽导入的网页快捷方式",
                Icon = await _webIconService.TryGetFaviconAsync(url),
                AddedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                Hidden = false
            };

            _vm.AddItemToCategory(GetDropTargetCategory("url"), item);
            return true;
        }

        if (ext is ".png" or ".jpg" or ".jpeg" or ".bmp")
        {
            string imagePath = _copyService.CopyImageFile(file);

            var item = new ToolItem
            {
                Name = System.IO.Path.GetFileNameWithoutExtension(file),
                Type = "image",
                Path = imagePath,
                Icon = imagePath,
                Description = "拖拽导入的图片",
                AddedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                Hidden = false
            };

            _vm.AddItemToCategory(GetDropTargetCategory("image"), item);
            return true;
        }

        return false;
    }

    private string GetDropTargetCategory(string type)
    {
        // 当前是全部工具时，也不能直接作为保存目标，拖拽时按类型自动分配。
        if (_vm.CurrentCategory != "硬件信息" && _vm.CurrentCategory != "全部工具")
            return _vm.CurrentCategory;

        return type switch
        {
            "exe" => "硬件工具",
            "url" => "网页收藏",
            "image" => "自定义工具",
            _ => "自定义工具"
        };
    }

    private string ReadInternetShortcutUrl(string shortcutFile)
    {
        try
        {
            foreach (string line in System.IO.File.ReadAllLines(shortcutFile))
            {
                if (line.StartsWith("URL=", StringComparison.OrdinalIgnoreCase))
                    return line.Substring(4).Trim();
            }
        }
        catch
        {
            return "";
        }

        return "";
    }

}
