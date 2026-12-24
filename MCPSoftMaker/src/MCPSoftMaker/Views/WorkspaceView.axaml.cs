using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using MCPSoftMaker.Controls;
using MCPSoftMaker.Core;
using MCPSoftMaker.ViewModels;

namespace MCPSoftMaker.Views;

public partial class WorkspaceView : UserControl
{
    private WorkspaceViewModel? _model;
    private PaletteItem? _pressed;
    private Point _start;
    private bool _dragging;

    public WorkspaceView()
    {
        InitializeComponent();
        ScreenSurface.Selected += control => _model?.SelectQuietly((object?)control ?? _model.CurrentScreen);
        ScreenSurface.Changed += control => _model?.SaveControl(control);
        ScreenSurface.Connected += (from, to) => _model?.ConnectControls(from, to);
        ScreenSurface.DeleteRequested += Delete;
        foreach (var graph in new[] { MapSurface, StepSurface })
        {
            graph.Selected += (node, edge) => _model?.SelectNode(node, edge);
            graph.Moved += node => _model?.SavePosition(node);
            graph.Connected += (from, to) => _model?.ConnectNodes(from, to);
            graph.DeleteRequested += Delete;
        }
        // The list selects its items itself: these handlers must also see the events it has handled.
        PaletteList.AddHandler(PointerPressedEvent, OnPalettePressed, RoutingStrategies.Tunnel | RoutingStrategies.Bubble, true);
        PaletteList.AddHandler(PointerMovedEvent, OnPaletteMoved, RoutingStrategies.Bubble, true);
        PaletteList.AddHandler(PointerReleasedEvent, OnPaletteReleased, RoutingStrategies.Bubble, true);
        PaletteList.PointerCaptureLost += (_, _) => EndDrag();
        PaletteList.DoubleTapped += (_, e) =>
        {
            if (ItemAt(e.Source) is { } item) _model?.Add(item);
        };
        PaletteList.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter && PaletteList.SelectedItem is PaletteItem item) _model?.Add(item);
        };
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_model is not null)
        {
            _model.SurfacesChanged -= Draw;
            _model.PropertyChanged -= OnModelChanged;
        }
        _model = DataContext as WorkspaceViewModel;
        if (_model is null) return;
        _model.SurfacesChanged += Draw;
        _model.PropertyChanged += OnModelChanged;
        Draw();
    }

    private void OnModelChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (_model is not { IsBusy: true }) return;
        if (e.PropertyName == nameof(WorkspaceViewModel.Output)) OutputBox.CaretIndex = _model.Output.Length;
        if (e.PropertyName == nameof(WorkspaceViewModel.RunOutput)) RunOutputBox.CaretIndex = _model.RunOutput.Length;
    }

    private void Draw()
    {
        if (_model is not { } model) return;
        foreach (var surface in new Surface[] { ScreenSurface, MapSurface, StepSurface })
        {
            surface.ShowGrid = model.Project.ShowGrid;
            surface.IsLocked = model.Project.Locked;
        }
        ScreenSurface.Load(model.CurrentScreen, model.CurrentControls, model.CurrentWires, model.SelectedId<Core.ScreenControl>());
        MapSurface.Load(model.MapNodes, model.MapEdges, model.SelectedId<Core.Screen>(), model.SelectedId<Core.ScreenLink>());
        StepSurface.Load(model.StepNodes, model.StepEdges, model.SelectedId<Core.FunctionNode>(), model.SelectedId<Core.NodeLink>());
    }

    private void Delete() => _model?.DeleteCommand.Execute(null);

    private void OnFieldKeyDown(object? sender, KeyEventArgs e)
    {
        // Enter validates the field, like leaving it.
        if (e.Key == Key.Enter) PaletteList.Focus();
    }

    // ------------------------------------------- Drag from the palette

    private static PaletteItem? ItemAt(object? source) =>
        (source as Visual)?.FindAncestorOfType<ListBoxItem>(includeSelf: true)?.DataContext as PaletteItem;

    private void OnPalettePressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        _pressed = ItemAt(e.Source);
        _start = e.GetPosition(this);
        _dragging = false;
    }

    private void OnPaletteMoved(object? sender, PointerEventArgs e)
    {
        if (_pressed is null) return;
        var position = e.GetPosition(this);
        if (!_dragging)
        {
            if (Math.Abs(position.X - _start.X) < 6 && Math.Abs(position.Y - _start.Y) < 6) return;
            _dragging = true;
            GhostText.Text = _pressed.Title;
            Ghost.IsVisible = true;
            e.Pointer.Capture(PaletteList);
        }
        Canvas.SetLeft(Ghost, position.X + 10);
        Canvas.SetTop(Ghost, position.Y + 10);
    }

    private void OnPaletteReleased(object? sender, PointerReleasedEventArgs e)
    {
        var item = _dragging ? _pressed : null;
        EndDrag();
        e.Pointer.Capture(null);
        if (item is null || _model is not { } model) return;

        var (area, surface) = model.Stage switch
        {
            Stage.Design => ((Control)ScreenScroll, (Control)ScreenSurface),
            Stage.Links => (MapScroll, MapSurface),
            Stage.Functions => (StepScroll, StepSurface),
            _ => (DataArea, DataArea)
        };
        if (!new Rect(area.Bounds.Size).Contains(e.GetPosition(area))) return;
        var point = e.GetPosition(surface);
        model.Drop(item, model.Stage switch
        {
            Stage.Design => Controls.ScreenSurface.ToScreen(point),
            Stage.Links or Stage.Functions => GraphSurface.ToGraph(point),
            _ => point
        });
    }

    private void OnDomain(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: Domain domain }) _model?.AddDomainCommand.Execute(domain);
        DomainButton.Flyout?.Hide();
    }

    private void EndDrag()
    {
        _pressed = null;
        _dragging = false;
        Ghost.IsVisible = false;
    }
}
