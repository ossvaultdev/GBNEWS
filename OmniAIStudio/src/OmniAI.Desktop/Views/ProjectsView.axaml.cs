using Avalonia.Controls;
using OmniAI.Core.Localization;

namespace OmniAI.Desktop.Views;

public partial class ProjectsView : UserControl
{
    public ProjectsView() => InitializeComponent();

    private async void Browse_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (await Pickers.FolderAsync(this, UiText.T("Open an OmniAI Studio project")) is { } path)
        {
            Pickers.ViewModel(this).ProjectPath = path;
        }
    }
}
