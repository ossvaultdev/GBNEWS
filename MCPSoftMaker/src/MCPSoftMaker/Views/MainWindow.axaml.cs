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
        model.Dialogs.ChooseImportFolder = ChooseImportFolderAsync;
        model.Dialogs.ConfirmImport = ConfirmImportAsync;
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
        _ = Program.Interface?.ListenAsync(() => Dispatcher.UIThread.Post(() =>
        {
            if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
            Activate();
        }));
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

    private async Task<string?> ChooseImportFolderAsync()
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = Translator.T("Choose a program folder written outside MCPSoftMaker") });
        return folders.Count > 0 ? folders[0].TryGetLocalPath() : null;
    }

    /// <summary>Shows the compatibility report of an external program and gathers the import choices.</summary>
    private async Task<ImportOptions?> ConfirmImportAsync(ImportInspection inspection, string defaultParent)
    {
        TextBlock Label(string english) => new() { Text = Translator.T(english), FontWeight = FontWeight.SemiBold, Margin = new Avalonia.Thickness(0, 6, 0, 0) };

        var header = new TextBlock
        {
            Text = Translator.T(inspection.Headline), TextWrapping = TextWrapping.Wrap, FontSize = 15, FontWeight = FontWeight.Bold,
            Foreground = new SolidColorBrush(inspection.Verdict switch
            {
                ImportVerdict.Compatible => Color.FromRgb(0x1F, 0x6B, 0x2E),
                ImportVerdict.NeedsChoice => Color.FromRgb(0x8A, 0x5A, 0x00),
                _ => Color.FromRgb(0x8C, 0x25, 0x25)
            })
        };

        var details = $"{Translator.T("Language detected")}: {inspection.LanguageName}\n" +
                      $"{Translator.T("Project type")}: {Translator.T(inspection.TypeName)}\n" +
                      $"{Translator.T("Source files")}: {inspection.Files}\n\n" +
                      string.Join("\n", inspection.Reasons.Select(r => "• " + Translator.T(r)));
        var report = new SelectableTextBlock { Text = details, TextWrapping = TextWrapping.Wrap };
        var reportBox = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(0xF2, 0xF3, 0xF2)), CornerRadius = new Avalonia.CornerRadius(4),
            Padding = new Avalonia.Thickness(12, 10), Child = report, MaxHeight = 220
        };
        var scroll = new ScrollViewer { Content = reportBox, MaxHeight = 220 };

        var name = new TextBox { Text = Names.Project(Path.GetFileName(inspection.SourceFolder.TrimEnd('\\', '/'))) };
        var frameworks = inspection.Language.Length > 0 ? Catalog.Frameworks.Where(f => f.Language == inspection.Language).ToArray() : [];
        var framework = new ComboBox
        {
            ItemsSource = frameworks, HorizontalAlignment = HorizontalAlignment.Stretch,
            SelectedItem = frameworks.FirstOrDefault(f => f.Id == inspection.Framework) ?? frameworks.FirstOrDefault(),
            ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<FrameworkInfo>((f, _) => new TextBlock { Text = f?.Display ?? "" })
        };
        var parent = new TextBox { Text = defaultParent };
        var browse = new Button { Content = Translator.T("Browse..."), MinWidth = 96 };
        browse.Click += async (_, _) =>
        {
            if (await ChooseFolderAsync() is { } picked) parent.Text = picked;
        };
        var remote = new TextBox { PlaceholderText = "https://github.com/name/repository.git" };
        var sync = new CheckBox { Content = Translator.T("Synchronize with GitHub after importing"), IsChecked = true };

        var import = new Button
        {
            Content = Translator.T("IMPORT"), Classes = { "primary" }, MinWidth = 96, IsDefault = true,
            HorizontalContentAlignment = HorizontalAlignment.Center, IsEnabled = inspection.CanImport
        };
        var cancel = new Button { Content = Translator.T("CANCEL"), MinWidth = 96, IsCancel = true, HorizontalContentAlignment = HorizontalAlignment.Center };

        var form = new StackPanel { Spacing = 4, Margin = new Avalonia.Thickness(0, 10, 0, 0) };
        if (inspection.CanImport)
        {
            form.Children.Add(Label("Name of the imported project"));
            form.Children.Add(name);
            form.Children.Add(Label("Framework"));
            form.Children.Add(framework);
            form.Children.Add(Label("Folder that will contain the project"));
            form.Children.Add(new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Children = { parent, With(browse, 1) } });
            form.Children.Add(Label("GitHub repository to save to (optional)"));
            form.Children.Add(remote);
            form.Children.Add(sync);
        }

        var dialog = new Window
        {
            Title = Translator.T("Import a program"), Width = 560, SizeToContent = SizeToContent.Height, CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, ShowInTaskbar = false,
            Content = new StackPanel
            {
                Margin = new Avalonia.Thickness(20), Spacing = 12,
                Children =
                {
                    header, scroll, form,
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Avalonia.Thickness(0, 6, 0, 0),
                        HorizontalAlignment = HorizontalAlignment.Right, Children = { import, cancel }
                    }
                }
            }
        };
        Dress(dialog);
        import.Click += (_, _) =>
        {
            if (framework.SelectedItem is not FrameworkInfo chosen) return;
            dialog.Close(new ImportOptions
            {
                SourceFolder = inspection.SourceFolder, Name = name.Text ?? "", ParentFolder = (parent.Text ?? "").Trim(),
                Language = chosen.Language, Framework = chosen.Id, Type = chosen.Type,
                RemoteUrl = (remote.Text ?? "").Trim(), AutoSync = sync.IsChecked == true, License = chosen.License
            });
        };
        cancel.Click += (_, _) => dialog.Close(null);
        return await dialog.ShowDialog<ImportOptions?>(this);

        static Control With(Control control, int column)
        {
            Grid.SetColumn(control, column);
            control.Margin = new Avalonia.Thickness(8, 0, 0, 0);
            return control;
        }
    }
}
