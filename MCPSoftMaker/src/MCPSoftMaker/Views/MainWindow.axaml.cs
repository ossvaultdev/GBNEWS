using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MCPSoftMaker.Controls;
using MCPSoftMaker.Core;
using MCPSoftMaker.Languages;
using MCPSoftMaker.ViewModels;

namespace MCPSoftMaker.Views;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(2) };

    public MainWindow()
    {
        InitializeComponent();
        Translator.Current.PropertyChanged += OnLanguageChanged;
        OnLanguageChanged(null, null);
        _timer.Tick += (_, _) => RefreshWhenIdle();
        Opened += (_, _) =>
        {
            _timer.Start();
            WaitForReopening();
        };
    }

    /// <summary>Inter, the font of the program, has no Chinese, Japanese and Arabic letters.</summary>
    private void OnLanguageChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs? e) => Dress(this);

    private static void Dress(Window window)
    {
        if (Translator.Current.Language.Fonts is { Length: > 0 } fonts) window.FontFamily = new FontFamily($"fonts:Inter#Inter, {fonts}");
        else window.ClearValue(FontFamilyProperty);
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (DataContext is not MainViewModel model) return;
        model.Dialogs.Confirm = AskAsync;
        model.Dialogs.AskText = AskTextAsync;
        model.Dialogs.ChooseExport = ChooseExportAsync;
        model.Dialogs.ChooseImport = ChooseImportAsync;
        model.Dialogs.ChooseFolder = ChooseFolderAsync;
    }

    protected override void OnClosed(EventArgs e)
    {
        _timer.Stop();
        Translator.Current.PropertyChanged -= OnLanguageChanged;
        (DataContext as MainViewModel)?.Close();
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

    private async Task<bool> AskAsync(string question) => await ShowAsync(question, null) is not null;

    private Task<string?> AskTextAsync(string question, string value) => ShowAsync(question, value);

    /// <summary>Returns nothing when the user refuses, otherwise the text, which is empty for a question without one.</summary>
    private async Task<string?> ShowAsync(string question, string? value)
    {
        var box = new TextBox { Text = value, IsVisible = value is not null };
        question = Translator.T(question);
        AutomationProperties.SetName(box, question);
        var yes = new Button { Content = Translator.T(value is null ? "YES" : "OK"), MinWidth = 80, HorizontalContentAlignment = HorizontalAlignment.Center, IsDefault = value is not null };
        var no = new Button { Content = Translator.T(value is null ? "NO" : "CANCEL"), MinWidth = 80, HorizontalContentAlignment = HorizontalAlignment.Center, IsCancel = true };
        var dialog = new Window
        {
            Title = "MCPSoftMaker", Width = 440, SizeToContent = SizeToContent.Height, CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, ShowInTaskbar = false,
            Content = new StackPanel
            {
                Margin = new Avalonia.Thickness(20), Spacing = 18,
                Children =
                {
                    new TextBlock { Text = question, TextWrapping = TextWrapping.Wrap }, box,
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal, Spacing = 8,
                        HorizontalAlignment = HorizontalAlignment.Right, Children = { yes, no }
                    }
                }
            }
        };
        Dress(dialog);
        yes.Click += (_, _) => dialog.Close(box.Text ?? "");
        no.Click += (_, _) => dialog.Close(null);
        dialog.Opened += (_, _) =>
        {
            if (value is null) return;
            box.Focus();
            box.SelectAll();
        };
        return await dialog.ShowDialog<string?>(this);
    }

    private static FilePickerFileType PackageType => new(Translator.T("MCPSoftMaker project")) { Patterns = ["*" + PackageService.Extension] };

    private async Task<string?> ChooseExportAsync(string name)
    {
        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = Translator.T("Export the project"), SuggestedFileName = name + PackageService.Extension, DefaultExtension = PackageService.Extension[1..], FileTypeChoices = [PackageType]
        });
        return file?.TryGetLocalPath();
    }

    private async Task<string?> ChooseImportAsync()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = Translator.T("Import a project"), FileTypeFilter = [PackageType] });
        return files.Count > 0 ? files[0].TryGetLocalPath() : null;
    }

    private async Task<string?> ChooseFolderAsync()
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = Translator.T("Folder that will contain the project") });
        return folders.Count > 0 ? folders[0].TryGetLocalPath() : null;
    }
}
