using System.Windows;

namespace KunToolbox.Views;

public partial class AddKindSelectWindow : Window
{
    public string SelectedKind { get; private set; } = "";

    public AddKindSelectWindow()
    {
        InitializeComponent();
    }

    private void Exe_Click(object sender, RoutedEventArgs e)
    {
        SelectedKind = "exe";
        DialogResult = true;
    }

    private void Web_Click(object sender, RoutedEventArgs e)
    {
        SelectedKind = "url";
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
