using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows;

namespace KunToolbox.Converters;

public class CategorySelectedBrushConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        string item = values.Length > 0 ? values[0]?.ToString() ?? "" : "";
        string current = values.Length > 1 ? values[1]?.ToString() ?? "" : "";
        bool selected = item == current;

        string kind = parameter?.ToString() ?? "background";

        if (kind == "foreground")
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(selected ? "#4A2E36" : "#5A4A4F"));

        if (kind == "border")
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(selected ? "#E88FA8" : "#E8C9D4"));

        return new SolidColorBrush((Color)ColorConverter.ConvertFromString(selected ? "#EEDDEEFF" : "#BFFFFFFF"));
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
