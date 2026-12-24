using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TaskList;

public partial class MainWindow : Window
{
    private readonly TaskStore _store = new(TaskStore.DefaultPath);
    private readonly ObservableCollection<TaskItem> _tasks;

    public MainWindow()
    {
        InitializeComponent();
        _tasks = new ObservableCollection<TaskItem>(_store.Load());
        ItemList.ItemsSource = _tasks;
        ShowCount();
    }

    private void OnAdd(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleBox.Text)) return;
        _tasks.Add(new TaskItem { Title = TitleBox.Text.Trim() });
        TitleBox.Text = "";
        TitleBox.Focus();
        Save();
    }

    private void OnChecked(object? sender, RoutedEventArgs e) => Save();

    private void OnClear(object? sender, RoutedEventArgs e)
    {
        foreach (var task in _tasks.Where(t => t.IsDone).ToArray()) _tasks.Remove(task);
        Save();
    }

    private void Save()
    {
        _store.Save(_tasks);
        ShowCount();
    }

    private void ShowCount() => CountText.Text = $"{_tasks.Count(t => !t.IsDone)} to do, {_tasks.Count(t => t.IsDone)} finished";
}
