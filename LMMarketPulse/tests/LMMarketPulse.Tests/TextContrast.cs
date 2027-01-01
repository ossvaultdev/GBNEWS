using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Media;
using Avalonia.VisualTree;

/// <summary>Finds the displayed texts that are hard to read: the contrast between the ink, as it is really drawn, and the background behind it.</summary>
internal static class TextContrast
{
    /// <summary>The strictest level of WCAG. A text that is off for the moment stays paler, but must still be read.</summary>
    public const double Wanted = 7, WantedWhenOff = 4.5;

    /// <summary>One line for each text below the level, and the number of texts that were looked at.</summary>
    public static (IReadOnlyList<string> Pale, int Seen) Look(Visual root, string place)
    {
        var pale = new List<string>();
        var seen = 0;
        foreach (var text in root.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible && t.Bounds.Width > 0))
        {
            var content = text.Inlines is { Count: > 0 } parts ? string.Concat(parts.OfType<Avalonia.Controls.Documents.Run>().Select(r => r.Text)) : text.Text;
            if (string.IsNullOrWhiteSpace(content) || text.Foreground is not ISolidColorBrush ink) continue;
            // The backgrounds from the text to the first opaque one, then mixed from the bottom.
            var layers = new List<Color>();
            foreach (var brush in text.GetSelfAndVisualAncestors().Select(Back))
            {
                if (brush is not null and not ISolidColorBrush) { layers.Clear(); break; }
                if (brush is not ISolidColorBrush { Color.A: > 0 } solid) continue;
                layers.Add(new Color((byte)(solid.Color.A * solid.Opacity), solid.Color.R, solid.Color.G, solid.Color.B));
                if (layers[^1].A == 255) break;
            }
            if (layers.Count == 0 || layers[^1].A < 255) continue;
            var paper = layers[^1];
            for (var i = layers.Count - 2; i >= 0; i--) paper = Mix(layers[i], layers[i].A / 255d, paper);
            var opacity = text.GetSelfAndVisualAncestors().Aggregate(ink.Color.A / 255d * ink.Opacity, (o, v) => o * v.Opacity);
            var drawn = Mix(ink.Color, opacity, paper);
            seen++;
            var contrast = Of(drawn, paper);
            if (contrast < (text.IsEffectivelyEnabled ? Wanted : WantedWhenOff) - 0.05)
                pale.Add($"{place}: \"{(content.Length > 40 ? content[..40] : content)}\" {contrast:0.0} {Hex(drawn)} on {Hex(paper)} ({text.TemplatedParent?.GetType().Name ?? text.Parent?.GetType().Name}{(text.IsEffectivelyEnabled ? "" : ", off")})");
        }
        return (pale, seen);
    }

    public static double Of(Color one, Color other)
    {
        var (a, b) = (Light(one), Light(other));
        return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
    }

    private static IBrush? Back(Visual visual) => visual switch
    {
        Border b => b.Background, ContentPresenter p => p.Background, Panel p => p.Background, Window w => w.Background, TextBlock t => t.Background,
        // A ComboBox draws its background beside its content, not around it.
        ComboBox c => c.Background, _ => null
    };

    private static Color Mix(Color over, double opacity, Color under)
    {
        byte Part(byte a, byte b) => (byte)Math.Round(a * opacity + b * (1 - opacity));
        return Color.FromRgb(Part(over.R, under.R), Part(over.G, under.G), Part(over.B, under.B));
    }

    private static double Light(Color c)
    {
        return 0.2126 * Part(c.R) + 0.7152 * Part(c.G) + 0.0722 * Part(c.B);
        static double Part(byte value) => value / 255d is var v && v <= 0.03928 ? v / 12.92 : Math.Pow((value / 255d + 0.055) / 1.055, 2.4);
    }

    private static string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";
}
