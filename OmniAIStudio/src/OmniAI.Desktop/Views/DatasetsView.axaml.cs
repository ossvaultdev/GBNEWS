using Avalonia.Controls;
using OmniAI.Core.Localization;

namespace OmniAI.Desktop.Views;

public partial class DatasetsView : UserControl
{
    public DatasetsView() => InitializeComponent();

    private async void BrowseFile_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (await Pickers.FileAsync(this, UiText.T("Choose a file to import")) is { } path)
        {
            Pickers.ViewModel(this).DatasetSourcePath = path;
        }
    }

    private async void BrowseFolder_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (await Pickers.FolderAsync(this, UiText.T("Choose a folder to import")) is { } path)
        {
            Pickers.ViewModel(this).DatasetSourcePath = path;
        }
    }
}
