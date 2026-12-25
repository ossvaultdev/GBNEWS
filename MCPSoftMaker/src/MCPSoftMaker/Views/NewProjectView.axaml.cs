using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using MCPSoftMaker.Languages;
using MCPSoftMaker.ViewModels;

namespace MCPSoftMaker.Views;

public partial class NewProjectView : UserControl
{
    public NewProjectView()
    {
        InitializeComponent();
        LogText.SizeChanged += (_, _) => LogScroll.ScrollToEnd();
    }

    private async void OnBrowse(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is not { } window || DataContext is not NewProjectViewModel model) return;
        var folders = await window.StorageProvider.OpenFolderPickerAsync(
            new FolderPickerOpenOptions { Title = Translator.T("Folder that will contain the project") });
        if (folders.Count > 0 && folders[0].TryGetLocalPath() is { } path) model.ParentFolder = path;
    }
}
