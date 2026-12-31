using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace LMMarketPulse;

/// <summary>Shows a sentiment bound as "-2.0 Negative" and reads it back, with a point or a comma.</summary>
public sealed class SentimentBoundTextConverter : IValueConverter
{
    // NumericUpDown calls Convert for text to number, and ConvertBack for number to text.
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var words = (value as string)?.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return words is { Length: > 0 }
            ? decimal.Parse(words[0].Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture)
            : null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is decimal bound ? Format(bound) : string.Empty;

    public static string Format(decimal bound)
    {
        var label = bound > 0 ? "Positive" : bound < 0 ? "Negative" : "Neutral";
        return string.Create(CultureInfo.InvariantCulture, $"{bound:+0.0;-0.0;0.0} {UiText.T(label)}");
    }
}
