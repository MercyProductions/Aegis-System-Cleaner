using System.Globalization;
using System.Windows.Data;

namespace AegisCleaner.Utilities;

public static class ByteFormatter
{
    private static readonly string[] Units = ["B", "KB", "MB", "GB", "TB"];

    public static string Format(long bytes)
    {
        if (bytes == 0)
        {
            return "0 B";
        }

        var sign = bytes < 0 ? "-" : string.Empty;
        double value = Math.Abs((double)bytes);
        var unit = 0;
        while (value >= 1024 && unit < Units.Length - 1)
        {
            value /= 1024;
            unit++;
        }

        return unit == 0
            ? $"{sign}{value:0} {Units[unit]}"
            : $"{sign}{value:0.0} {Units[unit]}";
    }
}

public sealed class ByteSizeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            long bytes => ByteFormatter.Format(bytes),
            int bytes => ByteFormatter.Format(bytes),
            double bytes => ByteFormatter.Format((long)bytes),
            _ => "0 B"
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
