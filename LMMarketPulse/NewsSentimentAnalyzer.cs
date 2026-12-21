using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace LMMarketPulse;

public sealed class NewsSentimentResult
{
    public double Score { get; init; }
    public string Label { get; init; } = string.Empty;
}

public sealed class NewsSentimentAnalyzer : IDisposable
{
    private readonly InferenceSession? _session;
    private readonly string? _inputName;
    private readonly string? _inputType;

    public NewsSentimentAnalyzer(string modelPath)
    {
        if (!File.Exists(modelPath))
        {
            return;
        }

        try
        {
            _session = new InferenceSession(modelPath);
            var input = _session.InputMetadata.First();
            _inputName = input.Key;
            _inputType = input.Value.ElementType.ToString();
        }
        catch
        {
            _session?.Dispose();
            _session = null;
        }
    }

    public bool IsOnnxAvailable =>
        _session != null &&
        (_inputType?.Equals("String", StringComparison.OrdinalIgnoreCase) == true ||
         _inputType?.Equals("string", StringComparison.OrdinalIgnoreCase) == true);

    public NewsSentimentResult Analyze(string headline)
    {
        if (IsOnnxAvailable)
        {
            try
            {
                var input = NamedOnnxValue.CreateFromTensor(
                    _inputName!,
                    new DenseTensor<string>(new[] { headline }, new[] { 1 }));
                using var outputs = _session!.Run(new[] { input });
                var output = outputs.First();
                var tensor = output.AsTensor<float>();
                var values = tensor.ToArray();

                if (values.Length == 1)
                {
                    var positiveProbability = values[0] is >= 0 and <= 1
                        ? values[0]
                        : 1f / (1f + MathF.Exp(-values[0]));
                    return ToResult((positiveProbability - 0.5f) * 20f);
                }

                if (values.Length == 2)
                {
                    var probabilities = Softmax(values);
                    return ToResult((probabilities[1] - probabilities[0]) * 10f);
                }

                if (values.Length >= 3)
                {
                    var probabilities = Softmax(values.Take(3).ToArray());
                    return ToResult((probabilities[2] - probabilities[0]) * 10f);
                }
            }
            catch
            {
                // Keep the application usable if a model and application schema do not match.
            }
        }

        return AnalyzeLexically(headline);
    }

    private static NewsSentimentResult AnalyzeLexically(string headline)
    {
        var text = $" {headline.ToLowerInvariant()} ";
        var positive = new[] { "gain", "gains", "rise", "rises", "rally", "beat", "surge", "record", "growth", "upgrade", "optimistic", "bullish" };
        var negative = new[] { "fall", "falls", "drop", "drops", "plunge", "miss", "loss", "losses", "decline", "downgrade", "warning", "bearish", "crash" };

        var positiveHits = positive.Count(term => text.Contains($" {term} ", StringComparison.Ordinal));
        var negativeHits = negative.Count(term => text.Contains($" {term} ", StringComparison.Ordinal));
        var score = Math.Clamp((positiveHits - negativeHits) * 3f, -10f, 10f);
        return ToResult(score, "lexical");
    }

    private static NewsSentimentResult ToResult(float score, string? source = null)
    {
        score = (float)Math.Clamp(score, -10, 10);
        var label = score >= 3 ? "Positive" : score <= -3 ? "Negative" : "Neutral";
        return new NewsSentimentResult
        {
            Score = score,
            Label = source == null ? label : $"{label} (fallback)"
        };
    }

    private static float[] Softmax(IReadOnlyList<float> values)
    {
        var max = values.Max();
        var exp = values.Select(value => MathF.Exp(value - max)).ToArray();
        var sum = exp.Sum();
        return exp.Select(value => value / sum).ToArray();
    }

    public void Dispose()
    {
        _session?.Dispose();
    }
}
