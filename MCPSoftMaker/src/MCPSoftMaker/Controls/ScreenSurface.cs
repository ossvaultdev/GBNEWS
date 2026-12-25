using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using MCPSoftMaker.Core;
using MCPSoftMaker.Languages;

namespace MCPSoftMaker.Controls;

/// <summary>Draws a screen and lets the user move, resize and plug its controls with the mouse.</summary>
public sealed class ScreenSurface : Surface
{
    private const double Margins = 24;
    private const double TitleHeight = 28;
    private static readonly Point Origin = new(Margins, Margins + TitleHeight);
    private enum Drag { None, Move, Resize, Plug }

    private Screen? _screen;
    private IReadOnlyList<ScreenControl> _controls = [];
    private IReadOnlyList<(long From, long To)> _wires = [];
    private ScreenControl? _selected;
    private Drag _drag;
    private Point _start;
    private Point _pointer;
    private Rect _initial;

    public event Action<ScreenControl?>? Selected;
    public event Action<ScreenControl>? Changed;
    public event Action<ScreenControl, ScreenControl>? Connected;

    public override bool IsInteracting => _drag != Drag.None;

    public void Load(Screen? screen, IReadOnlyList<ScreenControl> controls, IReadOnlyList<(long, long)> wires, long? selected)
    {
        _screen = screen;
        _controls = controls;
        _wires = wires;
        var before = _selected;
        _selected = controls.FirstOrDefault(c => c.Id == selected);
        if (_drag != Drag.None && _selected is { } now && now.Id == before?.Id)
        {
            // Leaving a property field saves it and reloads just after the mouse has taken a control: the drag goes on.
            var saved = new Rect(now.X, now.Y, now.Width, now.Height);
            if (new Rect(before.X, before.Y, before.Width, before.Height) != _initial)
            {
                (now.X, now.Y, now.Width, now.Height) = (before.X, before.Y, before.Width, before.Height);
            }
            _initial = saved;
        }
        else
        {
            _drag = Drag.None;
        }
        Width = (screen?.Width ?? 0) + 2 * Margins;
        Height = (screen?.Height ?? 0) + 2 * Margins + TitleHeight;
        InvalidateVisual();
    }

    /// <summary>Converts a position on the surface into a position on the screen being drawn.</summary>
    public static Point ToScreen(Point point) => new(Snap(point.X - Origin.X), Snap(point.Y - Origin.Y));

    private static Rect Area(ScreenControl c) => new(Origin.X + c.X, Origin.Y + c.Y, c.Width, c.Height);
    private static Point Out(ScreenControl c) => new(Area(c).Right, Area(c).Center.Y);
    private static Point In(ScreenControl c) => new(Area(c).X, Area(c).Center.Y);

    // A panel is behind what it contains, whatever the order of creation.
    private IEnumerable<ScreenControl> BackToFront() => _controls.OrderBy(c => c.Kind is "Panel" or "Form" or "Tabs" ? 0 : 1);

    private ScreenControl? At(Point point) => BackToFront().LastOrDefault(c => Area(c).Contains(point));

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (_screen is null || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        Focus();
        _pointer = _start = e.GetPosition(this);

        if (_selected is { } current && Near(_start, Area(current).BottomRight, 8))
        {
            _drag = Drag.Resize;
        }
        else if (BackToFront().LastOrDefault(c => Near(_start, Out(c), PlugRadius + 2)) is { } source)
        {
            Select(source);
            _drag = Drag.Plug;
        }
        else
        {
            Select(At(_start));
            _drag = _selected is null ? Drag.None : Drag.Move;
        }
        if (IsLocked) _drag = Drag.None;
        if (_selected is { } selected)
        {
            _initial = new Rect(selected.X, selected.Y, selected.Width, selected.Height);
            e.Pointer.Capture(this);
        }
        e.Handled = true;
        InvalidateVisual();
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        _pointer = e.GetPosition(this);
        if (_drag == Drag.None || _screen is null || _selected is not { } control) return;
        var delta = _pointer - _start;
        if (_drag == Drag.Move)
        {
            control.X = Snap(_initial.X + delta.X);
            control.Y = Snap(_initial.Y + delta.Y);
            DesignService.KeepInside(_screen, control);
        }
        else if (_drag == Drag.Resize)
        {
            control.Width = Math.Clamp(Snap(_initial.Width + delta.X), 16, _screen.Width - control.X);
            control.Height = Math.Clamp(Snap(_initial.Height + delta.Y), 16, _screen.Height - control.Y);
        }
        InvalidateVisual();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        var drag = _drag;
        _drag = Drag.None;
        e.Pointer.Capture(null);
        InvalidateVisual();
        if (_selected is not { } control) return;
        if (drag == Drag.Plug)
        {
            var target = _controls.FirstOrDefault(c => Near(_pointer, In(c), PlugRadius + 4)) ?? At(_pointer);
            if (target is not null && target.Id != control.Id) Connected?.Invoke(control, target);
        }
        else if (drag != Drag.None && _initial != new Rect(control.X, control.Y, control.Width, control.Height))
        {
            Changed?.Invoke(control);
        }
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        // An interrupted drag is not saved, so it must not stay on the drawing either.
        if (_drag is Drag.Move or Drag.Resize && _selected is { } control)
        {
            (control.X, control.Y, control.Width, control.Height) = (_initial.X, _initial.Y, _initial.Width, _initial.Height);
        }
        _drag = Drag.None;
        InvalidateVisual();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        var (x, y) = e.Key switch
        {
            Key.Left => (-Grid, 0d), Key.Right => (Grid, 0d), Key.Up => (0d, -Grid), Key.Down => (0d, Grid), _ => (0d, 0d)
        };
        if ((x, y) != (0d, 0d) && !IsLocked && _screen is not null && _selected is { } control)
        {
            control.X += x;
            control.Y += y;
            DesignService.KeepInside(_screen, control);
            Changed?.Invoke(control);
            InvalidateVisual();
            e.Handled = true;
            return;
        }
        base.OnKeyDown(e);
    }

    private void Select(ScreenControl? control)
    {
        _selected = control;
        Selected?.Invoke(control);
    }

    public override void Render(DrawingContext context)
    {
        context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));
        if (_screen is null) return;

        var title = new Rect(Margins, Margins, _screen.Width, TitleHeight);
        var body = new Rect(Origin, new Size(_screen.Width, _screen.Height));
        context.FillRectangle(Accent, title);
        DrawText(context, $"{_screen.Name}  ({Translator.T(_screen.Kind)})", title.Deflate(new Thickness(10, 0)), 12, Brushes.White, bold: true);
        DrawGrid(context, body);
        context.DrawRectangle(Line, body);

        foreach (var control in BackToFront())
        {
            DrawControl(context, control);
        }
        var byId = _controls.ToDictionary(c => c.Id);
        foreach (var (from, to) in _wires)
        {
            if (byId.TryGetValue(from, out var a) && byId.TryGetValue(to, out var b)) DrawWire(context, Out(a), In(b));
        }
        foreach (var control in _controls)
        {
            context.DrawEllipse(PlugIn, null, In(control), PlugRadius - 1, PlugRadius - 1);
            context.DrawEllipse(PlugOut, null, Out(control), PlugRadius - 1, PlugRadius - 1);
        }
        if (_selected is { } selected)
        {
            context.DrawRectangle(SelectedPen, Area(selected).Inflate(2));
            context.FillRectangle(Accent, new Rect(Area(selected).BottomRight - new Vector(4, 4), new Size(9, 9)));
            if (_drag == Drag.Plug) DrawWire(context, Out(selected), _pointer);
        }
    }

    private static void DrawControl(DrawingContext context, ScreenControl c)
    {
        var area = Area(c);
        var inner = area.Deflate(new Thickness(10, 0));
        var text = c.Text.Length > 0 ? c.Text : c.Name;
        switch (c.Kind)
        {
            case "Button":
                context.DrawRectangle(Accent, null, area, 4, 4);
                DrawText(context, text, inner, 12, Brushes.White, true);
                break;
            case "Label":
                DrawText(context, text, inner);
                break;
            case "Link":
                DrawText(context, text, inner, 12, Accent, bold: true);
                break;
            case "CheckBox" or "RadioButton":
                var mark = new Rect(area.X + 10, area.Center.Y - 7, 14, 14);
                var radius = c.Kind == "RadioButton" ? 7 : 2;
                context.DrawRectangle(Brushes.White, Line, mark, radius, radius);
                DrawText(context, text, new Rect(mark.Right + 8, area.Y, Math.Max(0, area.Right - mark.Right - 16), area.Height));
                break;
            case "ComboBox" or "DatePicker" or "InstrumentPicker":
                Box();
                DrawText(context, text, inner.WithWidth(Math.Max(0, inner.Width - 16)), 12, Soft);
                DrawText(context, "v", new Rect(area.Right - 24, area.Y, 14, area.Height), 12, Soft);
                break;
            case "Slider" or "ProgressBar":
                context.FillRectangle(Brush.Parse("#CBD5E1"), new Rect(area.X + 8, area.Center.Y - 2, Math.Max(0, area.Width - 16), 4));
                context.FillRectangle(Accent, new Rect(area.X + 8, area.Center.Y - 2, Math.Max(0, area.Width / 2 - 8), 4));
                if (c.Kind == "Slider") context.DrawEllipse(Accent, null, area.Center, 7, 7);
                break;
            case "DataGrid" or "NewsTable" or "MacroTable" or "CorporateActions":
                Box();
                context.FillRectangle(Brush.Parse("#E5E6E5"), new Rect(area.X, area.Y, area.Width, Math.Min(26, area.Height)));
                for (var y = area.Y + 26; y < area.Bottom; y += 26) context.DrawLine(Line, new Point(area.X, y), new Point(area.Right, y));
                for (var i = 1; i < 3; i++) context.DrawLine(Line, new Point(area.X + area.Width * i / 3, area.Y), new Point(area.X + area.Width * i / 3, area.Bottom));
                DrawText(context, text, new Rect(inner.X, area.Y, inner.Width / 3, Math.Min(26, area.Height)), 12, Ink, bold: true);
                break;
            case "Chart":
                Box();
                for (var i = 0; i < 5; i++)
                {
                    var height = Math.Max(0, area.Height - 50) * (0.35 + 0.15 * (i * 2 % 5));
                    context.FillRectangle(i % 2 == 0 ? Accent : PlugIn,
                        new Rect(area.X + 20 + i * (area.Width - 40) / 5, area.Bottom - 12 - height, Math.Max(2, (area.Width - 40) / 7), height));
                }
                DrawText(context, text, new Rect(inner.X, area.Y + 4, inner.Width, 20), 12, Ink, true);
                break;
            case "MarketChart" or "IndicatorChart" or "VolumeChart":
                Box();
                if (area.Height > 60)
                {
                    var previous = new Point(area.X + 12, area.Bottom - 20);
                    for (var i = 1; i <= 16; i++)
                    {
                        var next = new Point(area.X + 12 + i * (area.Width - 24) / 16, area.Bottom - 20 - (area.Height - 56) * (0.5 + 0.03 * i * Math.Sin(i * 1.7) + 0.02 * (i - 8)));
                        if (c.Kind == "VolumeChart") context.FillRectangle(PlugIn, new Rect(next.X - 4, next.Y, 6, area.Bottom - 8 - next.Y));
                        else context.DrawLine(Wire, previous, next);
                        previous = next;
                    }
                }
                DrawText(context, text, new Rect(inner.X, area.Y + 4, inner.Width, 20), 12, Ink, true);
                break;
            case "Image":
                Box();
                context.DrawLine(Line, area.TopLeft, area.BottomRight);
                context.DrawLine(Line, area.TopRight, area.BottomLeft);
                DrawText(context, text, inner, 12, Soft, true);
                break;
            case "Scheduler" or "WebRequest" or "AiModel":
                Box();
                context.DrawEllipse(PlugIn, null, new Point(area.X + 20, area.Center.Y), 5, 5);
                DrawText(context, text, new Rect(area.X + 34, area.Y, Math.Max(0, area.Width - 48), area.Height));
                break;
            case "Menu" or "NavBar" or "StatusBar" or "Footer":
                context.DrawRectangle(Brush.Parse("#E5E6E5"), Line, area);
                DrawText(context, text.Replace("|", "    "), inner);
                break;
            case "GET" or "POST" or "PUT" or "PATCH" or "DELETE":
                Box();
                var verb = new Rect(area.X + 10, area.Center.Y - 11, 62, 22);
                context.DrawRectangle(Brush.Parse(c.Kind switch
                {
                    "GET" => "#3F4E49", "POST" => "#23766B", "DELETE" => "#B3261E", _ => "#9A5410"
                }), null, verb, 4, 4);
                DrawText(context, c.Kind, verb, 11, Brushes.White, true, true);
                DrawText(context, text, new Rect(verb.Right + 10, area.Y, Math.Max(0, area.Right - verb.Right - 24), area.Height));
                break;
            default:
                Box();
                var tall = area.Height > 40;
                DrawText(context, tall ? $"{Translator.T(c.Kind)}: {text}" : text,
                    tall ? new Rect(inner.X, area.Y + 4, inner.Width, 22) : inner, 12, Soft);
                break;
        }

        void Box() => context.DrawRectangle(c.Kind is "Panel" or "Form" ? Brush.Parse("#F8FAFC") : Brushes.White, Line, area, 4, 4);
    }
}
