using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace LMMarketPulse;

public sealed class SentimentSignBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not IConvertible)
        {
            return Brushes.Gray;
        }

        if (!double.TryParse(
                System.Convert.ToString(value, CultureInfo.InvariantCulture),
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
