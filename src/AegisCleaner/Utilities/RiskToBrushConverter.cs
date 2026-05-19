using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using AegisCleaner.Models;

namespace AegisCleaner.Utilities;

public sealed class RiskToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var color = value is RiskLevel risk
            ? risk switch
            {
                RiskLevel.Low => "#42D392",
                RiskLevel.Medium => "#F5C35B",
                RiskLevel.High => "#FF8A4C",
                RiskLevel.Critical => "#FF5D6C",
                _ => "#8A96A8"
            }
            : "#8A96A8";

        return new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
