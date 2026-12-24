using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using MCPSoftMaker.ViewModels;

namespace MCPSoftMaker.Views;

public partial class ProjectsView : UserControl
{
    public ProjectsView()
    {
        InitializeComponent();
        ProjectList.DoubleTapped += (_, e) =>
        {
            // Not on the empty part of the list.
            if ((e.Source as Visual)?.FindAncestorOfType<ListBoxItem>(true) is not null) (DataContext as ProjectsViewModel)?.OpenCommand.Execute(null);
        };
    }
}
