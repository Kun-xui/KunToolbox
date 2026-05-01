using System.Windows;
using System.Windows.Controls;
using KunToolbox.Models;

namespace KunToolbox.Views;

public partial class AddToolWindow : Window
{
    public ToolItem? Result { get; private set; }
    public string SelectedCategory { get; private set; }

    public AddToolWindow(string defaultCategory, List<string> categories, string defaultType)
    {
        InitializeComponent();

        SelectedCategory = defaultCategory;

        foreach (string c in categories)
            CategoryBox.Items.Add(c);

        CategoryBox.SelectedItem = defaultCategory;

        foreach (ComboBoxItem item in TypeBox.Items)
        {
            if ((item.Content?.ToString() ?? "") == defaultType)
            {
                TypeBox.SelectedItem = item;
                break;
            }
        }
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        string type = SelectedType();

        var dlg = new Microsoft.Win32.OpenFileDialog();

        if (type == "image")
            dlg.Filter = "图片文件|*.png;*.jpg;*.jpeg;*.bmp|所有文件|*.*";
        else
            dlg.Filter = "可执行程序|*.exe;*.bat;*.cmd|所有文件|*.*";

        if (dlg.ShowDialog() == true)
        {
            PathBox.Text = dlg.FileName;

            if (string.IsNullOrWhiteSpace(NameBox.Text))
                NameBox.Text = System.IO.Path.GetFileNameWithoutExtension(dlg.FileName);
        }
    }

    private string SelectedType()
    {
        return (TypeBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "exe";
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        string name = NameBox.Text.Trim();
        string path = PathBox.Text.Trim();
        string type = SelectedType();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(path))
        {
            System.Windows.MessageBox.Show("名称和路径不能为空。");
            return;
        }

        SelectedCategory = CategoryBox.SelectedItem?.ToString() ?? "自定义工具";

        Result = new ToolItem
        {
            Name = name,
            Type = type,
            Path = path,
            Description = DescriptionBox.Text.Trim(),
            AddedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            Hidden = false
        };

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
