using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using MCPSoftMaker.Languages;
using MCPSoftMaker.ViewModels;

namespace MCPSoftMaker.Views;

public partial class ModelsView : UserControl
{
    public ModelsView() => InitializeComponent();

    private async void OnFile(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is not { } window) return;
        var files = await window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = Translator.T("Data of the model") });
        Use(files.Count > 0 ? files[0] : null);
    }

    private async void OnFolder(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is not { } window) return;
        var folders = await window.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = Translator.T("Folder of texts") });
        Use(folders.Count > 0 ? folders[0] : null);
    }

    private void Use(IStorageItem? item)
    {
        if (item?.TryGetLocalPath() is not { } path || DataContext is not ModelsViewModel model) return;
        model.SourcePath = path;
        model.CheckCommand.Execute(null);
    }
}
