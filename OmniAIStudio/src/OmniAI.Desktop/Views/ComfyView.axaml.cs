using Avalonia.Controls;
using Avalonia.Platform.Storage;
using OmniAI.Core.Localization;

namespace OmniAI.Desktop.Views;

public partial class ComfyView : UserControl
{
    public ComfyView() => InitializeComponent();

    private async void BrowseWorkflow_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (await Pickers.FileAsync(
                this,
                UiText.T("Choose a ComfyUI workflow"),
                new FilePickerFileType(UiText.T("JSON workflow")) { Patterns = ["*.json"] }) is { } path)
        {
            var viewModel = Pickers.ViewModel(this);
            viewModel.ComfyWorkflowPath = path;
            viewModel.LoadWorkflowCommand.Execute(null);
        }
    }
}
