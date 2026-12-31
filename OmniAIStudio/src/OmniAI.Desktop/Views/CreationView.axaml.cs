using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using OmniAI.Core.Localization;
using OmniAI.Desktop.ViewModels;

namespace OmniAI.Desktop.Views;

public partial class CreationView : UserControl
{
    public CreationView() => InitializeComponent();

    private CreationViewModel Creation => (CreationViewModel)DataContext!;

    private async void File_Click(object? sender, RoutedEventArgs e)
    {
        var filter = Creation.IsOnnx ? new FilePickerFileType(UiText.T("ONNX model")) { Patterns = ["*.onnx"] }
            : Creation.IsWriter ? new FilePickerFileType(UiText.T("Text")) { Patterns = ["*.txt", "*.md"] }
            : new FilePickerFileType(UiText.T("CSV table")) { Patterns = ["*.csv", "*.tsv", "*.txt"] };
        if (await Pickers.FileAsync(this, UiText.T("Choose the file"), filter) is { } path)
        {
            Creation.SourcePath = path;
            Creation.CheckDataCommand.Execute(null);
        }
    }

    private async void Folder_Click(object? sender, RoutedEventArgs e)
    {
        if (await Pickers.FolderAsync(this, UiText.T("Choose the folder of the texts")) is { } path)
        {
            Creation.SourcePath = path;
            Creation.CheckDataCommand.Execute(null);
        }
    }

    private async void Image_Click(object? sender, RoutedEventArgs e)
    {
        if (await Pickers.FileAsync(this, UiText.T("Choose an image"), FilePickerFileTypes.ImageAll) is { } path)
        {
            Creation.TryImagePath = path;
        }
    }

    private void Catalog_Click(object? sender, RoutedEventArgs e) => (TopLevel.GetTopLevel(this) as MainWindow)?.ShowCatalog();
}
