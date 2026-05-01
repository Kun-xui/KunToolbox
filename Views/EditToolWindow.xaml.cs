using System.Windows;
using System.Windows.Controls;
using KunToolbox.Models;

namespace KunToolbox.Views;

public partial class EditToolWindow : Window
{
    private readonly ToolItem _item;

    public EditToolWindow(ToolItem item, List<string> categories, string currentCategory)
    {
        InitializeComponent();

        _item = item;

        NameBox.Text = item.Name;
        PathBox.Text = item.Path;
        DescriptionBox.Text = item.Description;

        foreach (string c in categories)
            CategoryBox.Items.Add(c);

        CategoryBox.SelectedItem = currentCategory;

        foreach (ComboBoxItem typeItem in TypeBox.Items)
        {
            if ((typeItem.Content?.ToString() ?? "") == item.Type)
            {
                TypeBox.SelectedItem = typeItem;
                break;
            }
        }
    }

    private string SelectedType()
        => (TypeBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "exe";

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        _item.Name = NameBox.Text.Trim();
        _item.Type = SelectedType();
        _item.Path = PathBox.Text.Trim();
        _item.Description = DescriptionBox.Text.Trim();

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
