using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using KunToolbox.Services;

namespace KunToolbox.Converters;

public class CategoryIconConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string name = value?.ToString() ?? "";
        string file = name switch
        {
            "全部工具" => "all.ico",
            "硬件信息" => "hardware_info.ico",
            "网页收藏" => "web.ico",
            "应用商店" => "store.ico",
            "游戏工具" => "game.ico",
            "硬件工具" => "hardware_tools.ico",
            "自定义工具" => "custom.ico",
            "其他工具" => "other.ico",
            _ => "custom.ico"
        };

        string full = System.IO.Path.Combine(AppPaths.BaseDirectory, "Assets", "CategoryIcons", file);
        if (!System.IO.File.Exists(full))
            return null;

        try
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(full, UriKind.Absolute);
            bmp.DecodePixelWidth = 24;
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
        }
        catch
        {
            return null;
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
