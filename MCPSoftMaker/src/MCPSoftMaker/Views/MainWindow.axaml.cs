using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MCPSoftMaker.Controls;
using MCPSoftMaker.ViewModels;

namespace MCPSoftMaker.Views;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(2) };

    public MainWindow()
    {
        InitializeComponent();
        _timer.Tick += (_, _) => RefreshWhenIdle();
        Opened += (_, _) =>
        {
            _timer.Start();
            WaitForReopening();
        };
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (DataContext is MainViewModel model) model.Confirm = AskAsync;
    }

    protected override void OnClosed(EventArgs e)
    {
        _timer.Stop();
        switch ((DataContext as MainViewModel)?.Page)
        {
            case WorkspaceViewModel workspace: workspace.StopWork(); break;
            case NewProjectViewModel creation: creation.CancelCommand.Execute(null); break;
        }
        base.OnClosed(e);
    }

    /// <summary>Never reloads under the hands of the user: neither during a drag nor while typing.</summary>
    private void RefreshWhenIdle()
    {
        var typing = FocusManager?.GetFocusedElement() is TextBox { IsReadOnly: false };
        var dragging = this.GetVisualDescendants().OfType<Surface>().Any(s => s.IsInteracting);
        if (!typing && !dragging) (DataContext as MainViewModel)?.RefreshIfChanged();
    }

    private void WaitForReopening()
    {
        if (Program.Reopened is not { } signal) return;
        ThreadPool.RegisterWaitForSingleObject(signal, (_, _) => Dispatcher.UIThread.Post(() =>
        {
            if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
            Activate();
        }), null, Timeout.Infinite, executeOnlyOnce: false);
    }

    private async Task<bool> AskAsync(string question)
    {
        var yes = new Button { Content = "YES", MinWidth = 80, HorizontalContentAlignment = HorizontalAlignment.Center };
        var no = new Button { Content = "NO", MinWidth = 80, HorizontalContentAlignment = HorizontalAlignment.Center, IsCancel = true };
        var dialog = new Window
        {
            Title = "MCPSoftMaker", Width = 440, SizeToContent = SizeToContent.Height, CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, ShowInTaskbar = false,
            Content = new StackPanel
            {
                Margin = new Avalonia.Thickness(20), Spacing = 18,
                Children =
                {
                    new TextBlock { Text = question, TextWrapping = TextWrapping.Wrap },
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal, Spacing = 8,
                        HorizontalAlignment = HorizontalAlignment.Right, Children = { yes, no }
                    }
                }
            }
        };
        yes.Click += (_, _) => dialog.Close(true);
        no.Click += (_, _) => dialog.Close(false);
        return await dialog.ShowDialog<bool>(this);
    }
}
