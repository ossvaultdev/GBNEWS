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
            return ValueBrushes.Neutral;
        }

        var numericText = text
            .Replace("%", string.Empty)
            .Replace("\u00a0", string.Empty)
            .Trim();

        if (!double.TryParse(numericText, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var change))
        {
            return ValueBrushes.Neutral;
        }

        if (change < 0)
        {
            return ValueBrushes.Falling;
        }

        if (change > 0)
        {
            return ValueBrushes.Rising;
        }

        return ValueBrushes.Neutral;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
