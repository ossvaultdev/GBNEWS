using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace LM;

public sealed record PredictionBarItem(string Label, float ProbabilityPercent)
{
    public string ProbabilityText => $"{ProbabilityPercent:F2}%";
}

public sealed record Cifar10Prediction(
    string Label,
    float Confidence,
    IReadOnlyList<PredictionBarItem> Classes);

public static class Cifar10Predictor
{
    private const int ImageWidth = 32;
    private const int ImageHeight = 32;
    private const int ClassCount = 10;

    public static Cifar10Prediction Predict(string imagePath, string modelPath, string labelsPath)
    {
        if (!File.Exists(modelPath))
        {
            throw new FileNotFoundException("The selected ONNX model was not found.", modelPath);
        }

        if (!File.Exists(labelsPath))
        {
            throw new FileNotFoundException("The model's matching .label file was not found.", labelsPath);
        }

        var labels = File.ReadAllLines(labelsPath)
            .Select(label => label.Trim())
            .Where(label => label.Length > 0)
            .ToArray();

        if (labels.Length != ClassCount)
        {
            throw new InvalidDataException(
                $"The label file must contain {ClassCount} non-empty class names.");
        }

        using var session = new InferenceSession(modelPath);
        if (session.InputMetadata.Count != 1)
        {
            throw new InvalidDataException("The ONNX model must have exactly one input.");
        }

        var modelInput = session.InputMetadata.First();
        var isChannelsFirst = GetChannelsFirstLayout(modelInput.Value.Dimensions);
        var inputData = LoadImageTensor(imagePath, isChannelsFirst);
        var inputDimensions = isChannelsFirst
            ? new[] { 1, 3, ImageHeight, ImageWidth }
            : new[] { 1, ImageHeight, ImageWidth, 3 };
        var tensor = new DenseTensor<float>(inputData, inputDimensions);
        var inputs = new[]
        {
            NamedOnnxValue.CreateFromTensor(modelInput.Key, tensor)
        };

        using var outputs = session.Run(inputs);
        if (outputs.Count == 0)
        {
            throw new InvalidDataException("The ONNX model returned no predictions.");
        }

        float[] probabilities;
        try
        {
            probabilities = outputs.First().AsEnumerable<float>().ToArray();
        }
        catch (InvalidCastException exception)
        {
            throw new InvalidDataException("The ONNX model must return float class probabilities.", exception);
        }

        if (probabilities.Length != labels.Length)
        {
            throw new InvalidDataException(
                $"The model returned {probabilities.Length} values, but the label file contains {labels.Length} labels.");
        }

        if (probabilities.Any(probability => !float.IsFinite(probability)))
        {
            throw new InvalidDataException("The ONNX model returned a non-finite probability.");
        }

        var predictionIndex = Array.IndexOf(probabilities, probabilities.Max());
        var classes = labels
            .Select((label, index) => new PredictionBarItem(label, probabilities[index] * 100))
            .ToArray();

        return new Cifar10Prediction(
            labels[predictionIndex],
            probabilities[predictionIndex],
            classes);
    }

    private static bool GetChannelsFirstLayout(IReadOnlyList<int> dimensions)
    {
        if (dimensions.Count != 4)
        {
            throw new InvalidDataException("The ONNX input must have four dimensions.");
        }

        var channelsFirst = dimensions[1] == 3 && dimensions[3] != 3;
        var channelDimension = channelsFirst ? dimensions[1] : dimensions[3];
        var heightDimension = channelsFirst ? dimensions[2] : dimensions[1];
        var widthDimension = channelsFirst ? dimensions[3] : dimensions[2];

        EnsureDimension(channelDimension, 3, "channels");
        EnsureDimension(heightDimension, ImageHeight, "height");
        EnsureDimension(widthDimension, ImageWidth, "width");

        return channelsFirst;
    }

    private static void EnsureDimension(int actual, int expected, string name)
    {
        if (actual > 0 && actual != expected)
        {
            throw new InvalidDataException(
                $"The ONNX input {name} must be {expected}, but is {actual}.");
        }
    }

    private static float[] LoadImageTensor(string imagePath, bool channelsFirst)
    {
        using var image = new Bitmap(imagePath);
        using var resizedImage = image.CreateScaledBitmap(
            new PixelSize(ImageWidth, ImageHeight),
            BitmapInterpolationMode.HighQuality);
        using var pixelBuffer = new WriteableBitmap(
            new PixelSize(ImageWidth, ImageHeight),
            new Vector(96, 96),
            PixelFormat.Bgra8888,
            AlphaFormat.Premul);
        using var framebuffer = pixelBuffer.Lock();

        resizedImage.CopyPixels(framebuffer);

        var bytes = new byte[framebuffer.RowBytes * ImageHeight];
        Marshal.Copy(framebuffer.Address, bytes, 0, bytes.Length);

        var tensor = new float[ImageWidth * ImageHeight * 3];
        for (var y = 0; y < ImageHeight; y++)
        {
            for (var x = 0; x < ImageWidth; x++)
            {
                var sourceIndex = y * framebuffer.RowBytes + x * 4;
                var alpha = bytes[sourceIndex + 3] / 255f;
                var blue = Unpremultiply(bytes[sourceIndex] / 255f, alpha);
                var green = Unpremultiply(bytes[sourceIndex + 1] / 255f, alpha);
                var red = Unpremultiply(bytes[sourceIndex + 2] / 255f, alpha);
                var pixelIndex = y * ImageWidth + x;

                SetChannel(tensor, pixelIndex, 0, red, channelsFirst);
                SetChannel(tensor, pixelIndex, 1, green, channelsFirst);
                SetChannel(tensor, pixelIndex, 2, blue, channelsFirst);
            }
        }

        return tensor;
    }

    private static float Unpremultiply(float color, float alpha)
    {
        return alpha <= 0 ? 0 : Math.Min(1, color / alpha);
    }

    private static void SetChannel(
        float[] tensor,
        int pixelIndex,
        int channel,
        float value,
        bool channelsFirst)
    {
        var index = channelsFirst
            ? channel * ImageWidth * ImageHeight + pixelIndex
            : pixelIndex * 3 + channel;
        tensor[index] = value;
    }
}
