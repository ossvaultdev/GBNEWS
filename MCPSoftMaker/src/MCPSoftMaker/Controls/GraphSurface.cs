using Avalonia;
using Avalonia.Input;
using Avalonia.Media;

namespace MCPSoftMaker.Controls;

public sealed class GraphNode
{
    public required long Id { get; init; }
    public required string Title { get; init; }
    public string Subtitle { get; init; } = "";
    public string Color { get; init; } = "#3F4E49";
    public double X { get; set; }
    public double Y { get; set; }
}

public sealed record GraphEdge(long Id, long From, long To, string Label);

/// <summary>Boxes linked by wires: the map of the screens, or the steps of a function.</summary>
public sealed class GraphSurface : Surface
{
    private const double BoxWidth = 176;
    private const double BoxHeight = 60;
    private static readonly IPen SelectedWire = new Pen(Accent, 4);
    private IReadOnlyList<GraphNode> _nodes = [];
    private IReadOnlyList<GraphEdge> _edges = [];
    private GraphNode? _node;
    private GraphEdge? _edge;
    private bool _moving;
    private bool _plugging;
    private Point _start;
    private Point _pointer;
    private Point _initial;

    public event Action<GraphNode?, GraphEdge?>? Selected;
    public event Action<GraphNode>? Moved;
    public event Action<GraphNode, GraphNode>? Connected;

    public override bool IsInteracting => _moving || _plugging;

    public void Load(IReadOnlyList<GraphNode> nodes, IReadOnlyList<GraphEdge> edges, long? node, long? edge)
    {
        _nodes = nodes;
        _edges = edges;
        var before = _node;
        _node = nodes.FirstOrDefault(n => n.Id == node);
        _edge = edges.FirstOrDefault(e => e.Id == edge);
        if (IsInteracting && _node is { } now && now.Id == before?.Id)
        {
            // Leaving a property field saves it and reloads just after the mouse has taken a box: the drag goes on.
            var saved = new Point(now.X, now.Y);
            if (new Point(before.X, before.Y) != _initial) (now.X, now.Y) = (before.X, before.Y);
            _initial = saved;
        }
        else
        {
            _moving = _plugging = false;
        }
        Resize();
        InvalidateVisual();
    }

    public static Point ToGraph(Point point) =>
        new(Math.Max(0, Snap(point.X - BoxWidth / 2)), Math.Max(0, Snap(point.Y - BoxHeight / 2)));

    private static Rect Area(GraphNode n) => new(n.X, n.Y, BoxWidth, BoxHeight);
    private static Point Out(GraphNode n) => new(n.X + BoxWidth, n.Y + BoxHeight / 2);
    private static Point In(GraphNode n) => new(n.X, n.Y + BoxHeight / 2);

    private void Resize()
    {
        MinWidth = _nodes.Select(n => n.X + BoxWidth + 80).DefaultIfEmpty(0).Max();
        MinHeight = _nodes.Select(n => n.Y + BoxHeight + 80).DefaultIfEmpty(0).Max();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        Focus();
        _pointer = _start = e.GetPosition(this);
        _edge = null;
        if (_nodes.LastOrDefault(n => Near(_start, Out(n), PlugRadius + 4)) is { } source)
        {
            _node = source;
            _plugging = true;
        }
        else
        {
            _node = _nodes.LastOrDefault(n => Area(n).Contains(_start));
            _moving = _node is not null;
            if (_node is null) _edge = _edges.FirstOrDefault(edge => IsOnWire(edge, _start));
        }
        if (IsLocked) _moving = _plugging = false;
        if (_node is not null)
        {
            _initial = new Point(_node.X, _node.Y);
            e.Pointer.Capture(this);
        }
        e.Handled = true;
        InvalidateVisual();
        Selected?.Invoke(_node, _edge);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        _pointer = e.GetPosition(this);
        if (!IsInteracting) return;
        if (_moving && _node is not null)
        {
            _node.X = Math.Max(0, Snap(_initial.X + _pointer.X - _start.X));
            _node.Y = Math.Max(0, Snap(_initial.Y + _pointer.Y - _start.Y));
        }
        InvalidateVisual();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        var (moving, plugging) = (_moving, _plugging);
        _moving = _plugging = false;
        e.Pointer.Capture(null);
        InvalidateVisual();
        if (_node is not { } node) return;
        if (plugging)
        {
            var target = _nodes.LastOrDefault(n => Area(n).Inflate(8).Contains(_pointer));
            if (target is not null && target != node) Connected?.Invoke(node, target);
        }
        else if (moving && _initial != new Point(node.X, node.Y))
        {
            Resize();
            Moved?.Invoke(node);
        }
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        // An interrupted drag is not saved, so it must not stay on the drawing either.
        if (_moving && _node is { } node) (node.X, node.Y) = (_initial.X, _initial.Y);
        _moving = _plugging = false;
        InvalidateVisual();
    }

    private (Point From, Point To)? Ends(GraphEdge edge)
    {
        var from = _nodes.FirstOrDefault(n => n.Id == edge.From);
        var to = _nodes.FirstOrDefault(n => n.Id == edge.To);
        return from is null || to is null ? null : (Out(from), In(to));
    }

    private static Point OnCurve(Point from, Point to, double t)
    {
        var bend = new Vector(Math.Max(30, Math.Abs(to.X - from.X) / 2), 0);
        var (a, b, u) = (from + bend, to - bend, 1 - t);
        return new Point(
            u * u * u * from.X + 3 * u * u * t * a.X + 3 * u * t * t * b.X + t * t * t * to.X,
            u * u * u * from.Y + 3 * u * u * t * a.Y + 3 * u * t * t * b.Y + t * t * t * to.Y);
    }

    private bool IsOnWire(GraphEdge edge, Point point) =>
        Ends(edge) is { } ends && Enumerable.Range(0, 61).Any(i => Near(OnCurve(ends.From, ends.To, i / 60.0), point, 9));

    public override void Render(DrawingContext context)
    {
        DrawGrid(context, new Rect(Bounds.Size));
        foreach (var edge in _edges)
        {
            if (Ends(edge) is not { } ends) continue;
            DrawWire(context, ends.From, ends.To, edge.Id == _edge?.Id ? SelectedWire : null);
            if (edge.Label.Length > 0)
            {
                var middle = OnCurve(ends.From, ends.To, 0.5);
                var label = new Rect(middle.X - 55, middle.Y - 22, 110, 18);
                DrawText(context, edge.Label, label, 11, Soft, true);
            }
        }
        foreach (var node in _nodes)
        {
            var area = Area(node);
            context.DrawRectangle(Brushes.White, node == _node ? SelectedPen : Line, area, 6, 6);
            context.DrawRectangle(Brush.Parse(node.Color), null, new Rect(area.X, area.Y, 6, area.Height), 3, 3);
            DrawText(context, node.Title, new Rect(area.X + 16, area.Y + 8, area.Width - 30, 20), 12, Ink, bold: true);
            DrawText(context, node.Subtitle, new Rect(area.X + 16, area.Y + 31, area.Width - 30, 18), 11, Soft);
            context.DrawEllipse(PlugIn, null, In(node), PlugRadius, PlugRadius);
            context.DrawEllipse(PlugOut, null, Out(node), PlugRadius, PlugRadius);
        }
        if (_plugging && _node is not null) DrawWire(context, Out(_node), _pointer);
    }
}
