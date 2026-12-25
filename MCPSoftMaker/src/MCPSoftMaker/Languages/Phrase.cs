using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace MCPSoftMaker.Languages;

/// <summary>
/// A text of the interface, shown in the chosen language. It always takes the place of its English text, so that the pages
/// keep the same layout in every language: a longer translation is drawn smaller, down to <see cref="Smallest"/>.
/// </summary>
public sealed class Phrase : TextBlock
{
    public static readonly StyledProperty<string?> EnglishProperty = AvaloniaProperty.Register<Phrase, string?>(nameof(English));
    public static readonly StyledProperty<double> SmallestProperty = AvaloniaProperty.Register<Phrase, double>(nameof(Smallest), 0.75);

    public static readonly StyledProperty<string?> OnlyProperty = AvaloniaProperty.Register<Phrase, string?>(nameof(Only));

    /// <summary>The font of the program, which measures the place of the English text.</summary>
    private static readonly FontFamily EnglishFont = new("fonts:Inter#Inter, $Default");

    private Size _place;

    static Phrase()
    {
        AffectsMeasure<Phrase>(EnglishProperty);
        AffectsArrange<Phrase>(FontSizeProperty, FontFamilyProperty, FontWeightProperty);
    }

    /// <summary>The styles find it as TextBlock:phrase, and give it the styles of the other texts too.</summary>
    public Phrase() => PseudoClasses.Add(":phrase");

    public string? English
    {
        get => GetValue(EnglishProperty);
        set => SetValue(EnglishProperty, value);
    }

    /// <summary>The smallest size of the text, as a part of the normal one. The end of a text that is still too long is cut.</summary>
    public double Smallest
    {
        get => GetValue(SmallestProperty);
        set => SetValue(SmallestProperty, value);
    }

    /// <summary>In a list that mixes the names of the user with one text of the program: this text, the only one to translate.</summary>
    public string? Only
    {
        get => GetValue(OnlyProperty);
        set => SetValue(OnlyProperty, value);
    }

    /// <summary>The size at which the text is drawn now, as a part of the normal one.</summary>
    public double Scale { get; private set; } = 1;

    /// <summary>True when the end of the translation is not visible, although the English text was.</summary>
    public bool IsCut { get; private set; }

    protected override Type StyleKeyOverride => typeof(TextBlock);

    private bool IsTranslated => Text != English;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Translator.Current.PropertyChanged += OnLanguageChanged;
        Translate();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Translator.Current.PropertyChanged -= OnLanguageChanged;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == EnglishProperty || change.Property == OnlyProperty) Translate();
    }

    private void OnLanguageChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e) => Translate();

    private void Translate()
    {
        SetCurrentValue(TextProperty, Only is null || Only == English ? Translator.Current.Translate(English) : English);
        InvalidateMeasure();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (!IsTranslated) return base.MeasureOverride(availableSize);
        using var english = Layout(English!, 1, availableSize.Deflate(Padding).Width, EnglishFont, double.NaN);
        return new Size(Math.Ceiling(english.Width), Math.Ceiling(english.Height)).Inflate(Padding);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        (Scale, IsCut) = (1, false);
        if (!IsTranslated) return base.ArrangeOverride(finalSize);
        _place = finalSize.Deflate(Padding);
        while (!Fits() && Scale > Smallest) Scale = Math.Max(Smallest, Scale - 0.05);
        if (!Fits())
        {
            using var english = Layout(English!, 1, double.PositiveInfinity, EnglishFont, double.NaN);
            IsCut = english.Width <= _place.Width + 1;
        }
        return finalSize;
    }

    private bool Fits()
    {
        if (TextWrapping == TextWrapping.NoWrap)
        {
            using var line = Layout(Text!, Scale, double.PositiveInfinity, FontFamily, LineSize);
            return line.WidthIncludingTrailingWhitespace <= _place.Width + 0.5;
        }
        using var lines = Layout(Text!, Scale, _place.Width, FontFamily, LineSize * Scale);
        return lines.Height <= _place.Height + 1 && lines.Width <= _place.Width + 0.5;
    }

    /// <summary>The height of an English line: the fonts of other writings are often taller.</summary>
    private double LineSize => Math.Round(FontSize * 1.21, 1);

    private TextLayout Layout(string text, double scale, double width, FontFamily font, double line) => new(
        text, new Typeface(font, FontStyle, FontWeight, FontStretch), FontSize * scale, Foreground, TextAlignment, TextWrapping,
        maxWidth: width, lineHeight: line);

    protected override void RenderTextLayout(DrawingContext context, Point origin)
    {
        if (!IsTranslated)
        {
            base.RenderTextLayout(context, origin);
            return;
        }
        var single = TextWrapping == TextWrapping.NoWrap;
        using var layout = new TextLayout(
            Text!, new Typeface(FontFamily, FontStyle, FontWeight, FontStretch), FontSize * Scale, Foreground, TextAlignment, TextWrapping,
            Avalonia.Media.TextTrimming.CharacterEllipsis, TextDecorations, FlowDirection.LeftToRight, _place.Width + 1,
            single ? double.PositiveInfinity : _place.Height + 1, single ? LineSize : LineSize * Scale, maxLines: single ? 1 : 0);
        layout.Draw(context, new Point(Padding.Left, Padding.Top));
    }
}
