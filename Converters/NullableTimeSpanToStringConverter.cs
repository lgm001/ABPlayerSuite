using System.Globalization;
using System.Windows.Data;

namespace ABPlayerSuite.Converters;

/// <summary>Formats <see cref="TimeSpan"/> / <see cref="TimeSpan?"/> for footer display (hours may exceed 24).</summary>
public sealed class NullableTimeSpanToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not TimeSpan ts)
            return parameter as string ?? "—";

        if (ts < TimeSpan.Zero)
            return parameter as string ?? "—";

        var totalHours = (int)ts.TotalHours;
        return $"{totalHours}:{ts.Minutes:D2}:{ts.Seconds:D2}";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
