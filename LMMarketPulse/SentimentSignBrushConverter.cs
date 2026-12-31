using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace LMMarketPulse;

public sealed class SentimentSignBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var text = value as string
            ?? (value is IConvertible ? System.Convert.ToString(value, CultureInfo.InvariantCulture) : null);
        if (string.IsNullOrWhiteSpace(text))
        {
            return ValueBrushes.Neutral;
        }

        var sentimentText = text.Split(
            (char[]?)null,
            StringSplitOptions.RemoveEmptyEntries)[0]
            .Replace(',', '.');
        if (!double.TryParse(
            sentimentText,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out var sentiment))
        {
            return ValueBrushes.Neutral;
        }

        if (sentiment < 0)
        {
            return ValueBrushes.Falling;
        }

        if (sentiment > 0)
        {
            return ValueBrushes.Rising;
        }

        return ValueBrushes.Neutral;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
