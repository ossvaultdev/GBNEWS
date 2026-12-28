using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace FocusTimer;

/// <summary>The circle around the time: it fills as the period passes, or turns once each minute for the stopwatch.</summary>
public sealed class Ring : Control
{
    public static readonly StyledProperty<double> ValueProperty = AvaloniaProperty.Register<Ring, double>(nameof(Value));
    public static readonly StyledProperty<IBrush?> StrokeProperty = AvaloniaProperty.Register<Ring, IBrush?>(nameof(Stroke), Brushes.OrangeRed);
    public static readonly StyledProperty<IBrush?> TrackProperty = AvaloniaProperty.Register<Ring, IBrush?>(nameof(Track), Brushes.DimGray);
    public static readonly StyledProperty<double> ThicknessProperty = AvaloniaProperty.Register<Ring, double>(nameof(Thickness), 14);

    static Ring() => AffectsRender<Ring>(ValueProperty, StrokeProperty, TrackProperty, ThicknessProperty);

    /// <summary>From 0 to 1.</summary>
    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public IBrush? Stroke { get => GetValue(StrokeProperty); set => SetValue(StrokeProperty, value); }
    public IBrush? Track { get => GetValue(TrackProperty); set => SetValue(TrackProperty, value); }
    public double Thickness { get => GetValue(ThicknessProperty); set => SetValue(ThicknessProperty, value); }

    public override void Render(DrawingContext context)
    {
        var center = new Point(Bounds.Width / 2, Bounds.Height / 2);
        var radius = Math.Min(center.X, center.Y) - Thickness / 2;
        if (radius <= 0) return;
        context.DrawEllipse(null, new Pen(Track, Thickness), center, radius, radius);
        var value = Math.Clamp(Value, 0, 1);
        var pen = new Pen(Stroke, Thickness, lineCap: PenLineCap.Round);
        if (value >= 1)
        {
            context.DrawEllipse(null, pen, center, radius, radius);
        }
        else if (value > 0)
        {
            var angle = value * 2 * Math.PI;
            var arc = new StreamGeometry();
            using (var draw = arc.Open())
            {
                draw.BeginFigure(new Point(center.X, center.Y - radius), false);
                draw.ArcTo(new Point(center.X + radius * Math.Sin(angle), center.Y - radius * Math.Cos(angle)), new Size(radius, radius), 0, value > 0.5, SweepDirection.Clockwise);
                draw.EndFigure(false);
            }
            context.DrawGeometry(null, pen, arc);
        }
    }
}
