using Avalonia.Controls;

namespace OmniAI.Desktop.Views;

public partial class ModelsView : UserControl
{
    public ModelsView() => InitializeComponent();

    private void Catalog_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e) =>
        (TopLevel.GetTopLevel(this) as MainWindow)?.ShowCatalog();
}
