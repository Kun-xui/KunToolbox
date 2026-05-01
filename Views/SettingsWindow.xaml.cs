using System.Windows;
using KunToolbox.Models;
using KunToolbox.Services;

namespace KunToolbox.Views;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _settings;
    private readonly List<string> _allCategories;
    private readonly Func<string, bool> _addCategory;
    private readonly Func<string, bool> _deleteCategory;
    private readonly Func<string?> _chooseBackground;

    public SettingsWindow(
        AppSettings settings,
        List<string> allCategories,
        Func<string, bool> addCategory,
        Func<string, bool> deleteCategory,
        Func<string?> chooseBackground)
    {
        InitializeComponent();

        _settings = settings;
        _allCategories = allCategories;
        _addCategory = addCategory;
        _deleteCategory = deleteCategory;
        _chooseBackground = chooseBackground;

        CopyModeBox.SelectedIndex = ModeToIndex(settings.DefaultAddMode);
        EnableBackgroundBox.IsChecked = settings.EnableBackground;
        BackgroundPathBox.Text = settings.BackgroundPath;

        RefreshDeleteCategoryBox();
    }

    private static int ModeToIndex(string mode)
    {
        return mode switch
        {
            "Copy" => 1,
            "Reference" => 2,
            _ => 0
        };
    }

    private static string IndexToMode(int index)
    {
        return index switch
        {
            1 => "Copy",
            2 => "Reference",
            _ => "Ask"
        };
    }

    private void ChooseBackground_Click(object sender, RoutedEventArgs e)
    {
        string? copied = _chooseBackground();
        if (!string.IsNullOrWhiteSpace(copied))
        {
            _settings.BackgroundPath = copied;
            BackgroundPathBox.Text = copied;
            EnableBackgroundBox.IsChecked = true;
        }
    }

    private void RefreshDeleteCategoryBox()
    {
        DeleteCategoryBox.Items.Clear();

        foreach (string c in _allCategories)
        {
            if (!ConfigService.DefaultCategories.Contains(c) && !ConfigService.VirtualPages.Contains(c))
                DeleteCategoryBox.Items.Add(c);
        }

        if (DeleteCategoryBox.Items.Count > 0)
            DeleteCategoryBox.SelectedIndex = 0;
    }

    private void AddCategory_Click(object sender, RoutedEventArgs e)
    {
        string name = NewCategoryBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            System.Windows.MessageBox.Show("分类名称不能为空。");
            return;
        }

        if (_addCategory(name))
        {
            _allCategories.Add(name);
            NewCategoryBox.Text = "";
            RefreshDeleteCategoryBox();
            System.Windows.MessageBox.Show("分类已创建。");
        }
        else
        {
            System.Windows.MessageBox.Show("分类创建失败：可能已经存在，或者是系统内置页面名称。");
        }
    }

    private void DeleteCategory_Click(object sender, RoutedEventArgs e)
    {
        string? name = DeleteCategoryBox.SelectedItem?.ToString();
        if (string.IsNullOrWhiteSpace(name))
        {
            System.Windows.MessageBox.Show("没有可删除的自定义分类。");
            return;
        }

        var result = System.Windows.MessageBox.Show(
            $"确定删除分类“{name}”吗？\n\n该分类中的工具会移动到“其他工具”。",
            "删除分类",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        if (_deleteCategory(name))
        {
            _allCategories.Remove(name);
            RefreshDeleteCategoryBox();
            System.Windows.MessageBox.Show("分类已删除，工具已移动到“其他工具”。");
        }
        else
        {
            System.Windows.MessageBox.Show("分类删除失败：默认分类不可删除。");
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        _settings.DefaultAddMode = IndexToMode(CopyModeBox.SelectedIndex);
        _settings.EnableBackground = EnableBackgroundBox.IsChecked == true;
        _settings.BackgroundPath = BackgroundPathBox.Text.Trim();

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
