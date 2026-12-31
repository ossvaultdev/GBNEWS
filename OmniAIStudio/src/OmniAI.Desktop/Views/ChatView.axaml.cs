using Avalonia.Controls;
using Avalonia.Platform.Storage;
using OmniAI.Core.Localization;

namespace OmniAI.Desktop.Views;

public partial class ChatView : UserControl
{
    public ChatView() => InitializeComponent();

    private async void BrowseImage_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (await Pickers.FileAsync(
                this,
                UiText.T("Choose an image"),
                new FilePickerFileType(UiText.T("Images")) { Patterns = ["*.png", "*.jpg", "*.jpeg", "*.webp", "*.bmp"] }) is { } path)
        {
            Pickers.ViewModel(this).ImagePath = path;
        }
    }

    private void Configure_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e) =>
        (TopLevel.GetTopLevel(this) as MainWindow)?.ShowConfiguration();
}
