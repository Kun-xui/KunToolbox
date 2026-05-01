using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using KunToolbox.Services;

namespace KunToolbox.Converters;

public class PathToImageConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string? path = value?.ToString();
        string? fallbackType = parameter?.ToString();

        string full = "";
        if (!string.IsNullOrWhiteSpace(path) &&
            !path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
            !path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            full = AppPaths.ResolvePath(path);
        }

        if (string.IsNullOrWhiteSpace(full) || !System.IO.File.Exists(full))
        {
            full = GetFallbackIconPath(fallbackType);
        }

        if (string.IsNullOrWhiteSpace(full) || !System.IO.File.Exists(full))
            return null;

        try
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(full, UriKind.Absolute);
            bmp.DecodePixelWidth = 64;
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
        }
        catch
        {
            return null;
        }
    }

    private static string GetFallbackIconPath(string? type)
    {
        string file = (type ?? "").ToLowerInvariant() switch
        {
            "url" => "default_web.png",
            "image" => "default_image.png",
            "exe" => "default_exe.png",
            _ => "default_file.png"
        };

        return System.IO.Path.Combine(AppPaths.BaseDirectory, "Assets", "DefaultIcons", file);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
