using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace LMMarketPulse.Forecasting;

public sealed class ChronosBoltForecastClient
{
    private const int ContextLength = 2048;
    private const int PredictionLength = 64;
    private const int QuantileCount = 9;
    private const int MedianQuantileIndex = 4;
    private const long ModelFileSize = 9_995_263;
    private const string ModelSha256 = "1cc3e12d9df10bdbf09dc8d341c958fd204a8c64700eaad2312367e5eda366d7";
    private const string ModelUri =
        "https://huggingface.co/bakshinghampalace/chronos-bolt-tiny-onnx" +
        "/resolve/19060f64e0195f77d7c7416535087239f1f69e7b/onnx/model_quantized.onnx";

    private static readonly HttpClient HttpClient = CreateHttpClient();
    private readonly string _modelPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "LMMarketPulse",
        "Models",
        "Chronos-Bolt-Tiny",
        "model_quantized.onnx");
    private readonly SemaphoreSlim _sessionGate = new(1, 1);
    private InferenceSession? _session;

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(2)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("GBNEWS-LMMarketPulse/1.0");
        return client;
    }

    public async Task<IReadOnlyList<double>> ForecastAsync(
        IReadOnlyList<double> observations,
        int horizon,
        Action<string>? progress = null,
        CancellationToken cancellationToken = default,
        int contextLength = ContextLength)
    {
        ArgumentNullException.ThrowIfNull(observations);
        if (observations.Count == 0 || observations.Any(value => !double.IsFinite(value)))
        {
            throw new InvalidOperationException(UiText.T("Chronos-Bolt-Tiny requires a non-empty series of finite numbers."));
        }

        if (horizon is < 1 or > 24)
        {
            throw new InvalidOperationException(UiText.T("The horizon must be between 1 and 24."));
        }

        if (contextLength is < 1 or > ContextLength)
        {
            throw new InvalidOperationException(
                UiText.F("The context length must be between 1 and {0} observations.", ContextLength));
        }

        progress?.Invoke(UiText.T("Checking the Chronos-Bolt-Tiny model…"));
        var session = await GetSessionAsync(progress, cancellationToken);
        progress?.Invoke(UiText.T("Calculating the forecast with Chronos-Bolt-Tiny…"));

        // The inference is CPU-bound: keep it off the UI thread.
        return await Task.Run(() => RunModel(session, observations, horizon, contextLength), cancellationToken);
    }

    // The model is verified and loaded once, then reused by the following forecasts.
    private async Task<InferenceSession> GetSessionAsync(
        Action<string>? progress,
        CancellationToken cancellationToken)
    {
        await _sessionGate.WaitAsync(cancellationToken);
        try
        {
            if (_session is null)
            {
                var modelPath = await EnsureModelCachedAsync(progress, cancellationToken);
                _session = await Task.Run(() => new InferenceSession(modelPath), cancellationToken);
            }

            return _session;
        }
        catch (OnnxRuntimeException exception)
        {
            throw CreateRuntimeException(exception);
        }
        finally
        {
            _sessionGate.Release();
        }
    }

    private static InvalidOperationException CreateRuntimeException(OnnxRuntimeException exception) =>
        new(UiText.F("Unable to run Chronos-Bolt-Tiny with ONNX Runtime: {0}", exception.Message), exception);

    private static IReadOnlyList<double> RunModel(
        InferenceSession session,
        IReadOnlyList<double> observations,
        int horizon,
        int contextLength)
    {
        try
        {
            if (!session.InputMetadata.ContainsKey("context")
                || !session.InputMetadata.ContainsKey("mask")
                || !session.OutputMetadata.ContainsKey("quantiles"))
            {
                throw new InvalidOperationException(
                    UiText.T("The downloaded Chronos-Bolt-Tiny file does not have the expected inputs and outputs."));
            }

            var input = CreateInput(observations, contextLength);
            var inputs = new[]
            {
                NamedOnnxValue.CreateFromTensor("context", input.Context),
                NamedOnnxValue.CreateFromTensor("mask", input.Mask)
            };
            using var outputs = session.Run(inputs);
            var quantileOutput = outputs.FirstOrDefault(output => output.Name == "quantiles");
            if (quantileOutput is null)
            {
                throw new InvalidOperationException(UiText.T("Chronos-Bolt-Tiny did not return the expected quantiles."));
            }

            var quantiles = quantileOutput.AsTensor<float>().ToArray();
            if (quantiles.Length < QuantileCount * PredictionLength)
            {
                throw new InvalidOperationException(UiText.T("The Chronos-Bolt-Tiny output is incomplete."));
            }

            var forecasts = new double[horizon];
            for (var period = 0; period < horizon; period++)
            {
                var normalizedForecast = quantiles[MedianQuantileIndex * PredictionLength + period];
                var value = normalizedForecast * input.Scale + input.Location;
                if (!float.IsFinite(normalizedForecast) || !double.IsFinite(value))
                {
                    throw new InvalidOperationException(UiText.T("Chronos-Bolt-Tiny returned a forecast that is not finite."));
                }

                forecasts[period] = value;
            }

            return forecasts;
        }
        catch (OnnxRuntimeException exception)
        {
            throw CreateRuntimeException(exception);
        }
    }

    private async Task<string> EnsureModelCachedAsync(
        Action<string>? progress,
        CancellationToken cancellationToken)
    {
        if (await IsValidModelFileAsync(_modelPath, cancellationToken))
        {
            return _modelPath;
        }

        progress?.Invoke(UiText.T("First download of the Chronos-Bolt-Tiny model (~10 MB)…"));
        var directory = Path.GetDirectoryName(_modelPath)
            ?? throw new InvalidOperationException(UiText.T("The model cache folder cannot be found."));
        Directory.CreateDirectory(directory);

        var temporaryPath = _modelPath + "." + Guid.NewGuid().ToString("N") + ".download";
        try
        {
            using var response = await HttpClient.GetAsync(
                ModelUri,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);
            response.EnsureSuccessStatusCode();

            await using (var destination = new FileStream(
                temporaryPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                useAsync: true))
            {
                await response.Content.CopyToAsync(destination, cancellationToken);
            }

            if (!await IsValidModelFileAsync(temporaryPath, cancellationToken))
            {
                throw new InvalidOperationException(
                    UiText.T("The downloaded model is not the expected version (wrong size or SHA-256)."));
            }

            File.Move(temporaryPath, _modelPath, overwrite: true);
            return _modelPath;
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    private static async Task<bool> IsValidModelFileAsync(
        string path,
        CancellationToken cancellationToken)
    {
        if (!File.Exists(path) || new FileInfo(path).Length != ModelFileSize)
        {
            return false;
        }

        await using var modelFile = new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            81920,
            useAsync: true);
        var hash = await SHA256.HashDataAsync(modelFile, cancellationToken);
        return Convert.ToHexString(hash).Equals(ModelSha256, StringComparison.OrdinalIgnoreCase);
    }

    private static ChronosInput CreateInput(IReadOnlyList<double> observations, int contextLength)
    {
        var start = Math.Max(0, observations.Count - contextLength);
        var recentObservations = observations.Skip(start).ToArray();
        var maxMagnitude = recentObservations.Max(value => Math.Abs(value));

        double location;
        double scale;
        double normalizedMean;
        double normalizedStandardDeviation;
        if (maxMagnitude == 0)
        {
            location = 0;
            scale = 1;
            normalizedMean = 0;
            normalizedStandardDeviation = 1;
        }
        else
        {
            normalizedMean = recentObservations.Average(value => value / maxMagnitude);
            var normalizedVariance = recentObservations.Average(value =>
            {
                var difference = value / maxMagnitude - normalizedMean;
                return difference * difference;
            });
            normalizedStandardDeviation = Math.Sqrt(normalizedVariance);
            location = normalizedMean * maxMagnitude;
            scale = normalizedStandardDeviation == 0
                ? 1e-5
                : normalizedStandardDeviation * maxMagnitude;
        }

        if (!double.IsFinite(location)
            || !double.IsFinite(scale)
            || scale <= 0
            || !double.IsFinite(normalizedStandardDeviation)
            || normalizedStandardDeviation < 0)
        {
            throw new InvalidOperationException(UiText.T("The series normalization exceeds the supported numeric range."));
        }

        var context = new float[ContextLength];
        var mask = new float[ContextLength];
        var padding = ContextLength - recentObservations.Length;
        for (var index = 0; index < recentObservations.Length; index++)
        {
            var normalizedValue = maxMagnitude == 0 || normalizedStandardDeviation == 0
                ? 0
                : (recentObservations[index] / maxMagnitude - normalizedMean) / normalizedStandardDeviation;
            var value = (float)normalizedValue;
            if (!float.IsFinite(value))
            {
                throw new InvalidOperationException(UiText.T("The series normalization exceeds the supported precision."));
            }

            context[padding + index] = value;
            mask[padding + index] = 1;
        }

        return new ChronosInput(
            new DenseTensor<float>(context, new[] { 1, ContextLength }),
            new DenseTensor<float>(mask, new[] { 1, ContextLength }),
            location,
            scale);
    }

    private sealed record ChronosInput(
        DenseTensor<float> Context,
        DenseTensor<float> Mask,
        double Location,
        double Scale);
}
