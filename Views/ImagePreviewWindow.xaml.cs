using System.Windows;
using System.Windows.Media.Imaging;
using KunToolbox.Models;
using KunToolbox.Services;

namespace KunToolbox.Views;

public partial class ImagePreviewWindow : Window
{
    public ImagePreviewWindow(ToolItem item)
    {
        InitializeComponent();

        Title = item.Name;

        string full = AppPaths.ResolvePath(item.Path);
        if (System.IO.File.Exists(full))
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(full, UriKind.Absolute);
            bmp.EndInit();
            PreviewImage.Source = bmp;
        }
    }
}
