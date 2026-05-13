using System.Globalization;

namespace StudyFriend.Converters;

/// <summary>
/// Converts session kilometers to progress bar value (0-1).
/// Uses logarithmic scale so progress always feels rewarding.
/// </summary>
public class KmToProgressConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not double km) return 0.0;
        if (km <= 0) return 0.0;

        // Log scale: 100 km → ~0.3, 1000 km → ~0.6, 10000 km → ~0.9
        var progress = Math.Log10(km + 1) / 5.0;
        return Math.Clamp(progress, 0.0, 1.0);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}