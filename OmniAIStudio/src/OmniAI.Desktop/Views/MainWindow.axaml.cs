using Avalonia.Controls;
using OmniAI.Desktop.ViewModels;

namespace OmniAI.Desktop.Views;

public partial class MainWindow : Window
{
    private Window? _dialog;

    public MainWindow()
    {
        InitializeComponent();
    }

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.ConfigurationRequested += ShowConfiguration;
        Closing += (_, _) => viewModel.SaveSettings();
    }

    public void ShowConfiguration() => ShowDialogOnce(new ConfigurationWindow());

    public void ShowCatalog() => ShowDialogOnce(new CatalogWindow());

    private async void ShowDialogOnce(Window dialog)
    {
        // The start of Ollama can ask for the configuration while a window is already open.
        if (_dialog is not null || !IsVisible)
        {
            return;
        }

        _dialog = dialog;
        dialog.DataContext = DataContext;
        try
        {
            await dialog.ShowDialog(this);
        }
        finally
        {
            _dialog = null;
            (DataContext as MainViewModel)?.SaveSettings();
        }
    }
}
