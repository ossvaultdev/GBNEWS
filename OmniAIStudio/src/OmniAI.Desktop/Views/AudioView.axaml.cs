using Avalonia.Controls;
using Avalonia.Platform.Storage;
using OmniAI.Core.Localization;

namespace OmniAI.Desktop.Views;

public partial class AudioView : UserControl
{
    public AudioView() => InitializeComponent();

    private async void BrowseModel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (await Pickers.FileAsync(this, UiText.T("Choose a Whisper model")) is { } path)
        {
            Pickers.ViewModel(this).WhisperModelPath = path;
        }
    }

    private async void BrowseAudio_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (await Pickers.FileAsync(
                this,
                UiText.T("Choose an audio file"),
                new FilePickerFileType(UiText.T("WAV files")) { Patterns = ["*.wav"] }) is { } path)
        {
            Pickers.ViewModel(this).AudioFilePath = path;
        }
    }

    private async void Save_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var viewModel = Pickers.ViewModel(this);
        if (await Pickers.SaveAsync(this, UiText.T("Save the transcription"), viewModel.SuggestedTranscriptName) is { } path)
        {
            await viewModel.SaveTranscriptAsync(path);
        }
    }

    private void Catalog_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Pickers.ViewModel(this).CatalogFamily = 3;
        (TopLevel.GetTopLevel(this) as MainWindow)?.ShowCatalog();
    }
}
