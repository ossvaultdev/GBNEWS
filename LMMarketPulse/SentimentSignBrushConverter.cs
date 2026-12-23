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
            return Brushes.Gray;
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
            return Brushes.Gray;
        }

        if (sentiment < 0)
        {
            return Brushes.Red;
        }

        if (sentiment > 0)
        {
            return Brushes.Green;
        }

        return Brushes.Gray;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
