using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Microsoft.ML.OnnxRuntime;

namespace LM;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<PredictionBarItem> _predictionItems = new();
    private readonly string _modelsDirectory = Path.Combine(AppContext.BaseDirectory, "Models");
    private readonly string[] _modelNames;
    private Bitmap? _previewBitmap;
    private string? _selectedImagePath;
    private bool _isPredicting;

    public MainWindow()
    {
        InitializeComponent();

        PredictionItems.ItemsSource = _predictionItems;
        _modelNames = Directory.Exists(_modelsDirectory)
            ? Directory.EnumerateFiles(_modelsDirectory, "*.onnx")
                .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)
                .Select(Path.GetFileName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Cast<string>()
                .ToArray()
            : Array.Empty<string>();

        ModelSelection.ItemsSource = _modelNames;
        if (_modelNames.Length > 0)
        {
            ModelSelection.SelectedIndex = 0;
            ModelStatusText.Text = $"{_modelNames.Length} ONNX model(s) available.";
        }
        else
        {
            ModelStatusText.Text = "Add an ONNX model and matching .label file to the Models folder.";
        }

        Opened += OnOpened;
        Closed += (_, _) => _previewBitmap?.Dispose();
    }

    private async void OnOpened(object? sender, EventArgs e)
    {
        var defaultImagePath = Path.Combine(
            AppContext.BaseDirectory,
            "Assets",
            "INIT_DOG_4_LM.png");

        if (!File.Exists(defaultImagePath))
        {
            ModelStatusText.Text = "The default preview image is missing.";
            return;
        }

        await LoadImageAsync(defaultImagePath);
    }

    private async void OnSelectImageClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select an image",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Images")
                {
                    Patterns = new[] { "*.jpg", "*.jpeg", "*.png" }
                }
            }
        });

        if (files.Count == 0)
        {
            return;
        }

        await LoadImageAsync(files[0].Path.LocalPath);
    }

    private async Task LoadImageAsync(string imagePath)
    {
        try
        {
            var newBitmap = new Bitmap(imagePath);
            _previewBitmap?.Dispose();
            _previewBitmap = newBitmap;
            PreviewImage.Source = newBitmap;
            _selectedImagePath = imagePath;
            ImagePathText.Text = imagePath;
            _predictionItems.Clear();

            if (_modelNames.Length > 0)
            {
                await RunPredictionAsync();
            }
            else
            {
                PredictionStatusText.Text = " PREDICTION: Model unavailable";
                ModelStatusText.Text = "Add an ONNX model and matching .label file to the Models folder.";
            }
        }
        catch (Exception exception) when (
            exception is IOException or
            UnauthorizedAccessException or
            InvalidDataException or
            ArgumentException)
        {
            PredictionStatusText.Text = " PREDICTION: Image error";
            ModelStatusText.Text = exception.Message;
        }
    }

    private async void OnMakePredictionClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await RunPredictionAsync();
    }

    private async Task RunPredictionAsync()
    {
        if (_isPredicting)
        {
            return;
        }

        var imagePath = _selectedImagePath;
        if (string.IsNullOrWhiteSpace(imagePath))
        {
            PredictionStatusText.Text = " PREDICTION: Error [no image]";
            return;
        }

        if (ModelSelection.SelectedItem is not string selectedModel)
        {
            PredictionStatusText.Text = " PREDICTION: Model unavailable";
            ModelStatusText.Text = "Select or add an ONNX model and matching .label file.";
            return;
        }

        var modelPath = Path.Combine(_modelsDirectory, selectedModel);
        var labelsPath = Path.ChangeExtension(modelPath, ".label");
        _isPredicting = true;
        SelectImageButton.IsEnabled = false;
        ModelSelection.IsEnabled = false;
        MakePredictionButton.IsEnabled = false;
        PredictionStatusText.Text = " PREDICTION: Running...";

        try
        {
            var result = await Task.Run(
                () => Cifar10Predictor.Predict(imagePath, modelPath, labelsPath));

            _predictionItems.Clear();
            foreach (var item in result.Classes)
            {
                _predictionItems.Add(item);
            }

            PredictionStatusText.Text =
                $" PREDICTION: {result.Label.ToUpperInvariant()} For: {result.Confidence * 100:F2}%";
            ModelStatusText.Text = Path.GetFileName(selectedModel);
        }
        catch (Exception exception) when (
            exception is IOException or
            UnauthorizedAccessException or
            InvalidDataException or
            ArgumentException or
            OnnxRuntimeException)
        {
            _predictionItems.Clear();
            PredictionStatusText.Text = " PREDICTION: Error";
            ModelStatusText.Text = exception.Message;
        }
        finally
        {
            _isPredicting = false;
            SelectImageButton.IsEnabled = true;
            ModelSelection.IsEnabled = true;
            MakePredictionButton.IsEnabled = true;
        }
    }
}
