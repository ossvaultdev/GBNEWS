using Avalonia.Controls;

namespace OmniAI.Desktop.Views;

public partial class CatalogWindow : Window
{
    public CatalogWindow() => InitializeComponent();

    private void Close_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => Close();
}
