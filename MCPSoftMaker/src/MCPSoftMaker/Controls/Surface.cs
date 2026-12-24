using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace MCPSoftMaker.Controls;

/// <summary>Base of the drawing areas: grid, plugs and wires.</summary>
public abstract class Surface : Control
{
    protected const double Grid = 8;
    protected const double PlugRadius = 6;
    protected static readonly IBrush Accent = Brush.Parse("#3F4E49");
    protected static readonly IBrush PlugIn = Brush.Parse("#2A9D8F");
    protected static readonly IBrush PlugOut = Brush.Parse("#E07A1F");
    protected static readonly IBrush Ink = Brush.Parse("#202222");
    protected static readonly IBrush Soft = Brush.Parse("#5B5F5D");
    protected static readonly IPen Line = new Pen(Brush.Parse("#94A3B8"));
    protected static readonly IPen Wire = new Pen(PlugOut, 2);
    protected static readonly IPen SelectedPen = new Pen(Brush.Parse("#C62828"), 2);
    private static readonly IPen Dots = new Pen(Brush.Parse("#E2E8F0"));

    protected Surface()
    {
        Focusable = true;
        ClipToBounds = true;
    }

    public bool ShowGrid { get; set; } = true;

    /// <summary>A locked surface can be read and selected, but not changed.</summary>
    public bool IsLocked { get; set; }

    /// <summary>True while the user moves something: the data must not be reloaded then.</summary>
    public abstract bool IsInteracting { get; }

    public event Action? DeleteRequested;

    protected static double Snap(double value) => Math.Round(value / Grid) * Grid;

    protected void DrawGrid(DrawingContext context, Rect area)
    {
        context.FillRectangle(Brushes.White, area);
        if (!ShowGrid) return;
        for (var x = area.X + 3 * Grid; x < area.Right; x += 3 * Grid)
        {
            context.DrawLine(Dots, new Point(x, area.Y), new Point(x, area.Bottom));
        }
        for (var y = area.Y + 3 * Grid; y < area.Bottom; y += 3 * Grid)
        {
            context.DrawLine(Dots, new Point(area.X, y), new Point(area.Right, y));
        }
    }

    /// <summary>The two points that bend a wire. A wire that goes back passes below the objects, not through their text.</summary>
    protected static (Point First, Point Second) Bends(Point from, Point to)
    {
        var back = to.X < from.X;
        var bend = back ? Math.Clamp((from.X - to.X) / 2, 30, 120) : Math.Max(30, (to.X - from.X) / 2);
        var drop = back ? Math.Max(0, 44 - Math.Abs(to.Y - from.Y)) : 0;
        return (from + new Vector(bend, drop), to + new Vector(-bend, drop));
    }

    protected static void DrawWire(DrawingContext context, Point from, Point to, IPen? pen = null)
    {
        var (first, second) = Bends(from, to);
        var geometry = new StreamGeometry();
        using (var path = geometry.Open())
        {
            path.BeginFigure(from, false);
            path.CubicBezierTo(first, second, to);
            path.EndFigure(false);
        }
        context.DrawGeometry(null, pen ?? Wire, geometry);
    }

    protected static void DrawText(
        DrawingContext context, string text, Rect area, double size = 12, IBrush? brush = null, bool centered = false, bool bold = false)
    {
        if (area.Width < 4 || area.Height < 4 || text.Length == 0) return;
        var formatted = new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
            new Typeface(FontFamily.Default, weight: bold ? FontWeight.SemiBold : FontWeight.Normal), size, brush ?? Ink)
        {
            MaxTextWidth = area.Width, MaxLineCount = 1, Trimming = TextTrimming.CharacterEllipsis
        };
        var x = centered ? area.X + Math.Max(0, (area.Width - formatted.Width) / 2) : area.X;
        using (context.PushClip(area))
        {
            context.DrawText(formatted, new Point(x, area.Y + (area.Height - formatted.Height) / 2));
        }
    }

    protected static bool Near(Point a, Point b, double distance) =>
        Math.Abs(a.X - b.X) <= distance && Math.Abs(a.Y - b.Y) <= distance;

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key is Key.Delete or Key.Back)
        {
            DeleteRequested?.Invoke();
            e.Handled = true;
        }
    }
}
