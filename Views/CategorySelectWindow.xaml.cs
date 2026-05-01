using System.Windows;

namespace KunToolbox.Views;

public partial class CategorySelectWindow : Window
{
    public string SelectedCategory { get; private set; } = "";

    public CategorySelectWindow(List<string> categories, string defaultCategory = "")
    {
        InitializeComponent();

        foreach (string c in categories)
            CategoryBox.Items.Add(c);

        if (!string.IsNullOrWhiteSpace(defaultCategory) && categories.Contains(defaultCategory))
            CategoryBox.SelectedItem = defaultCategory;
        else if (CategoryBox.Items.Count > 0)
            CategoryBox.SelectedIndex = 0;
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        SelectedCategory = CategoryBox.SelectedItem?.ToString() ?? "";
        if (string.IsNullOrWhiteSpace(SelectedCategory))
        {
            System.Windows.MessageBox.Show("请选择目标分类。");
            return;
        }

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
