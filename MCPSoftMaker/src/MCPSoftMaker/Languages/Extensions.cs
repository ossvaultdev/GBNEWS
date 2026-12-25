using System.Globalization;
using Avalonia;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace MCPSoftMaker.Languages;

/// <summary>A fixed text used as content: Content="{l:Label 'OPEN'}".</summary>
public sealed class LabelExtension(string english)
{
    public Phrase ProvideValue(IServiceProvider services) => new() { English = english };
}

/// <summary>A text of the interface for a property that is not drawn by a <see cref="Phrase"/>: a tooltip, a placeholder, a name for screen readers.</summary>
public sealed class TrExtension(object english)
{
    public BindingBase ProvideValue(IServiceProvider services)
    {
        var language = new Binding(nameof(Translator.Language)) { Source = Translator.Current };
        return english is BindingBase text
            ? new MultiBinding { Bindings = { text, language }, Converter = new FuncMultiValueConverter<object?, string?>(values => values.FirstOrDefault() is { } value && value != AvaloniaProperty.UnsetValue ? Translator.T(value.ToString() ?? "") : null) }
            : new Binding(nameof(Translator.Language)) { Source = Translator.Current, Converter = Fixed.Instance, ConverterParameter = english };
    }

    private sealed class Fixed : IValueConverter
    {
        public static readonly Fixed Instance = new();
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => Translator.T((string)parameter!);
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
    }
}
