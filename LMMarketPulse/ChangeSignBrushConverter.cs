using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace LMMarketPulse;

public sealed class ChangeSignBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string text)
        {
            return Brushes.Gray;
        }

        var numericText = text
            .Replace("%", string.Empty)
            .Replace("\u00a0", string.Empty)
            .Trim()
            .Replace(',', '.');

        if (!double.TryParse(numericText, NumberStyles.Float, CultureInfo.InvariantCulture, out var change))
        {
            return Brushes.Gray;
        }

        if (change < 0)
        {
            return Brushes.Red;
        }

        if (change > 0)
        {
            return Brushes.Green;
        }

        return Brushes.Gray;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
