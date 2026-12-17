using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using OmniAI.Desktop.ViewModels;

namespace OmniAI.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private MainViewModel ViewModel => (MainViewModel)DataContext!;

    private async void BrowseProject_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            var folders = await StorageProvider.OpenFolderPickerAsync(
                new FolderPickerOpenOptions { Title = "Ouvrir un projet OmniAI Studio" });
            if (folders.Count > 0 && folders[0].TryGetLocalPath() is string path)
            {
                ViewModel.ProjectPath = path;
            }
            else if (folders.Count > 0)
            {
                ViewModel.ErrorMessage = "Cette plateforme ne fournit pas de chemin de dossier local.";
            }
        }
        catch (InvalidOperationException exception)
        {
            ViewModel.ErrorMessage = $"Impossible d'ouvrir le sélecteur de dossiers : {exception.Message}";
        }
    }

    private async void BrowseDataset_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var path = await PickFileAsync("Choisir un fichier à importer");
        if (path is not null)
        {
            ViewModel.DatasetSourcePath = path;
        }
    }

    private async void BrowseImage_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var path = await PickFileAsync(
            "Choisir une image",
            new FilePickerFileType("Images")
            {
                Patterns = ["*.png", "*.jpg", "*.jpeg", "*.webp", "*.bmp"]
            });
        if (path is not null)
        {
            ViewModel.ImagePath = path;
        }
    }

    private async void BrowseWhisperModel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var path = await PickFileAsync("Choisir un modèle Whisper");
        if (path is not null)
        {
            ViewModel.WhisperModelPath = path;
        }
    }

    private async void BrowseAudio_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var path = await PickFileAsync(
            "Choisir un fichier audio",
            new FilePickerFileType("Fichiers audio")
            {
                Patterns = ["*.wav", "*.mp3", "*.flac", "*.ogg", "*.m4a"]
            });
        if (path is not null)
        {
            ViewModel.AudioFilePath = path;
        }
    }

    private async void BrowseWorkflow_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var path = await PickFileAsync(
            "Choisir un workflow ComfyUI",
            new FilePickerFileType("Workflow JSON") { Patterns = ["*.json"] });
        if (path is not null)
        {
            ViewModel.ComfyWorkflowPath = path;
        }
    }

    private async Task<string?> PickFileAsync(string title, params FilePickerFileType[] filters)
    {
        try
        {
            var options = new FilePickerOpenOptions
            {
                Title = title,
                AllowMultiple = false
            };
            if (filters.Length > 0)
            {
                options.FileTypeFilter = filters;
            }

            var files = await StorageProvider.OpenFilePickerAsync(options);
            if (files.Count == 0)
            {
                return null;
            }

            var path = files[0].TryGetLocalPath();
            if (path is null)
            {
                ViewModel.ErrorMessage = "Cette plateforme ne fournit pas de chemin de fichier local.";
            }

            return path;
        }
        catch (InvalidOperationException exception)
        {
            ViewModel.ErrorMessage = $"Impossible d'ouvrir le sélecteur de fichiers : {exception.Message}";
            return null;
        }
    }
}