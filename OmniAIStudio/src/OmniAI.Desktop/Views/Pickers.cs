using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using OmniAI.Core.Localization;
using OmniAI.Desktop.ViewModels;

namespace OmniAI.Desktop.Views;

/// <summary>The file and folder windows of the system.</summary>
internal static class Pickers
{
    public static MainViewModel ViewModel(Control view) => view.DataContext as MainViewModel ?? ((CreationViewModel)view.DataContext!).Main;

    public static Task<string?> FolderAsync(Control view, string title) => PickAsync(view, async storage =>
        await storage.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = title }) is [var folder, ..] ? folder : null);

    public static Task<string?> FileAsync(Control view, string title, params FilePickerFileType[] filters) =>
        PickAsync(view, async storage =>
            await storage.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = title,
                AllowMultiple = false,
                FileTypeFilter = filters.Length > 0 ? filters : null
            }) is [var file, ..] ? file : null);

    public static Task<string?> SaveAsync(Control view, string title, string name) => PickAsync(view, async storage =>
        await storage.SaveFilePickerAsync(new FilePickerSaveOptions { Title = title, SuggestedFileName = name }));

    private static async Task<string?> PickAsync(Control view, Func<IStorageProvider, Task<IStorageItem?>> pick)
    {
        try
        {
            var item = await pick(TopLevel.GetTopLevel(view)!.StorageProvider);
            var path = item?.TryGetLocalPath();
            if (item is not null && path is null)
            {
                ViewModel(view).ErrorMessage = UiText.T("This place has no path on this computer. Choose a local folder.");
            }

            return path;
        }
        catch (InvalidOperationException exception)
        {
            ViewModel(view).ErrorMessage = UiText.F("The file window cannot be opened: {0}", exception.Message);
            return null;
        }
    }
}
