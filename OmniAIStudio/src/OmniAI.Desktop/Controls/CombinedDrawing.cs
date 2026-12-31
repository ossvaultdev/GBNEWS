using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using OmniAI.Core.Creation;
using OmniAI.Core.Localization;
using OmniAI.Desktop.ViewModels;

namespace OmniAI.Desktop.Controls;

/// <summary>The boxes of a combined model and their links. Drag a box to move it, or its orange point to link it.</summary>
public sealed class CombinedDrawing : Control
{
    private const double BoxWidth = 156, BoxHeight = 56, Grid = 12, Plug = 7;
    private static readonly IBrush Paper = Brushes.White, Ink = Brush.Parse("#0B1626"), Soft = Brush.Parse("#24344B"), Back = Brush.Parse("#EEF3F9"),
        PlugIn = Brush.Parse("#124A82"), PlugOut = Brush.Parse("#D9730D");
    private static readonly IPen Line = new Pen(Brush.Parse("#5F7796")), Chosen = new Pen(Brush.Parse("#124A82"), 2.5),
        Wire = new Pen(Brush.Parse("#44597A"), 2), ChosenWire = new Pen(Brush.Parse("#D9730D"), 3), Dot = new Pen(Brush.Parse("#C6D3E3"));
    private CombineViewModel? _shown;
    private int _box = -1;
    private bool _moving, _linking;
    private Point _start, _pointer, _place;

    public CombinedDrawing()
    {
        Focusable = true;
        ClipToBounds = true;
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_shown is not null)
        {
            _shown.Changed -= Show;
        }

        _shown = DataContext as CombineViewModel;
        if (_shown is not null)
        {
            _shown.Changed += Show;
        }

        Show();
    }

    private void Show()
    {
        if (_shown is null)
        {
            return;
        }

        MinWidth = _shown.Boxes.Max(b => b.X) + BoxWidth + 12;
        MinHeight = _shown.Boxes.Max(b => b.Y) + BoxHeight + 12;
        InvalidateVisual();
    }

    private Rect Area(int box) => _moving && box == _box
        ? new Rect(_place, new Size(BoxWidth, BoxHeight))
        : new Rect(_shown!.Boxes[box].X, _shown.Boxes[box].Y, BoxWidth, BoxHeight);

    private Point Out(int box) => new(Area(box).Right, Area(box).Center.Y);

    private Point In(int box) => new(Area(box).X, Area(box).Center.Y);

    /// <summary>The box under a point, the last drawn first; -1 for none.</summary>
    private int BoxAt(Point point, double margin = 0) =>
        Enumerable.Range(0, _shown!.Boxes.Count).LastOrDefault(i => Area(i).Inflate(margin).Contains(point), -1);

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (_shown is null || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        Focus();
        _start = _pointer = e.GetPosition(this);
        _box = Enumerable.Range(0, _shown.Boxes.Count).LastOrDefault(
            i => _shown.Boxes[i].Kind != CombinedModel.Answer && Distance(Out(i), _start) < Plug + 6, -1);
        _linking = _box >= 0;
        if (!_linking)
        {
            _box = BoxAt(_start);
            if (_box >= 0)
            {
                _place = Area(_box).Position;
                _moving = true;
            }
        }

        _shown.Select(
            _box >= 0 ? _shown.Boxes[_box] : null,
            _box >= 0 ? null : _shown.Links.FirstOrDefault(link => Enumerable.Range(0, 41).Any(i => Distance(OnWire(link, i / 40.0), _start) < 9)));
        if (_box >= 0)
        {
            e.Pointer.Capture(this);
        }

        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        _pointer = e.GetPosition(this);
        if (_moving && _shown is not null)
        {
            var box = _shown.Boxes[_box];
            _place = new Point(Snap(box.X + _pointer.X - _start.X), Snap(box.Y + _pointer.Y - _start.Y));
        }

        if (_moving || _linking)
        {
            InvalidateVisual();
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        var (moving, linking, box) = (_moving, _linking, _box);
        _moving = _linking = false;
        e.Pointer.Capture(null);
        if (_shown is null || box < 0)
        {
            return;
        }

        if (linking && BoxAt(_pointer, 8) is var target and >= 0)
        {
            _shown.Connect(box, target);
        }
        else if (moving)
        {
            _shown.Move(box, _place.X, _place.Y);
        }

        Show();
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        _moving = _linking = false;
        InvalidateVisual();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Key.Delete && _shown is not null)
        {
            _shown.DeleteCommand.Execute(null);
            e.Handled = true;
        }
    }

    private static double Snap(double value) => Math.Max(0, Math.Round(value / Grid) * Grid);

    private static double Distance(Point a, Point b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    private (Point From, Point To) Ends(CombinedLink link) => (Out(Place(link.From)), In(Place(link.To)));

    private int Place(string name) => _shown!.Boxes.Select(b => b.Name).ToList().IndexOf(name);

    private static double Bend(Point from, Point to) => Math.Max(40, Math.Abs(to.X - from.X) / 2);

    private Point OnWire(CombinedLink link, double t)
    {
        var (from, to) = Ends(link);
        var (bend, u) = (Bend(from, to), 1 - t);
        return new Point(
            u * u * u * from.X + 3 * u * u * t * (from.X + bend) + 3 * u * t * t * (to.X - bend) + t * t * t * to.X,
            (u * u * u + 3 * u * u * t) * from.Y + (3 * u * t * t + t * t * t) * to.Y);
    }

    public override void Render(DrawingContext context)
    {
        // The background also receives the mouse.
        context.FillRectangle(Back, new Rect(Bounds.Size));
        for (var y = Grid * 2; y < Bounds.Height; y += Grid * 2)
        {
            context.DrawLine(Dot, new Point(0, y), new Point(Bounds.Width, y));
        }

        if (_shown is null)
        {
            return;
        }

        foreach (var link in _shown.Links)
        {
            var (from, to) = Ends(link);
            DrawWire(context, from, to, link == _shown.Link ? ChosenWire : Wire);
        }

        for (var i = 0; i < _shown.Boxes.Count; i++)
        {
            var (box, area) = (_shown.Boxes[i], Area(i));
            var color = Brush.Parse(box.Kind switch
            {
                CombinedModel.Start => "#0F6E63", CombinedModel.Answer => "#1F6B3E", CombinedModel.Vote => "#9A5410", _ => "#124A82"
            });
            context.DrawRectangle(Paper, box == _shown.Box ? Chosen : Line, area, 6, 6);
            context.DrawRectangle(color, null, new Rect(area.X, area.Y, 7, area.Height), 3, 3);
            Write(context, box.Kind switch
            {
                CombinedModel.Start => UiText.T("Start"), CombinedModel.Answer => UiText.T("Answer"), _ => box.Name
            }, new Point(area.X + 16, area.Y + 8), 13, Ink, FontWeight.Bold);
            Write(context, box.Kind switch
            {
                CombinedModel.Start => UiText.T("The question"),
                CombinedModel.Answer => UiText.T("What the user reads"),
                CombinedModel.Vote => UiText.T("The most frequent answer"),
                _ => box.Model
            }, new Point(area.X + 16, area.Y + 30), 12, Soft, FontWeight.Medium);
            if (box.Kind != CombinedModel.Start)
            {
                context.DrawEllipse(PlugIn, null, In(i), Plug, Plug);
            }

            if (box.Kind != CombinedModel.Answer)
            {
                context.DrawEllipse(PlugOut, null, Out(i), Plug, Plug);
            }
        }

        foreach (var link in _shown.Links.Where(l => l.When.Length > 0))
        {
            var text = Format(link.When, 12, Ink, FontWeight.SemiBold, 120);
            var middle = OnWire(link, 0.5);
            var label = new Rect(middle.X - text.Width / 2 - 6, middle.Y - 11, text.Width + 12, 22);
            context.DrawRectangle(Paper, Line, label, 4, 4);
            context.DrawText(text, new Point(label.X + 6, label.Y + 3));
        }

        if (_linking)
        {
            DrawWire(context, Out(_box), _pointer, ChosenWire);
        }
    }

    private static void DrawWire(DrawingContext context, Point from, Point to, IPen pen)
    {
        var bend = Bend(from, to);
        var wire = new StreamGeometry();
        using (var path = wire.Open())
        {
            path.BeginFigure(from, false);
            path.CubicBezierTo(new Point(from.X + bend, from.Y), new Point(to.X - bend, to.Y), to);
            path.EndFigure(false);
        }

        context.DrawGeometry(null, pen, wire);
    }

    private void Write(DrawingContext context, string text, Point place, double size, IBrush color, FontWeight weight) =>
        context.DrawText(Format(text, size, color, weight, BoxWidth - 30), place);

    private FormattedText Format(string text, double size, IBrush color, FontWeight weight, double width) =>
        new(text, UiText.Culture, FlowDirection.LeftToRight, new Typeface(GetValue(TextBlock.FontFamilyProperty), FontStyle.Normal, weight), size, color)
        {
            MaxTextWidth = width, MaxLineCount = 1, Trimming = TextTrimming.CharacterEllipsis
        };
}
