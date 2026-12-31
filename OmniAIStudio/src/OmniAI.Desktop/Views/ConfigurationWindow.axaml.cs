using Avalonia.Controls;
using OmniAI.Core.Localization;

namespace OmniAI.Desktop.Views;

public partial class ConfigurationWindow : Window
{
    public ConfigurationWindow() => InitializeComponent();

    private async void BrowseOllama_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (await Pickers.FileAsync(this, UiText.T("Choose the program of Ollama")) is { } path)
        {
            OllamaPathBox.Text = path;
        }
    }

    private void Close_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => Close();
}
