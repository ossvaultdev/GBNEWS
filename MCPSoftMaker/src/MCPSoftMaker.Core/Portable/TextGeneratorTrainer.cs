using System.Diagnostics;

namespace MCPSoftMaker.Core.Portable;

/// <param name="Width">Size of the internal vectors, a multiple of 4.</param>
/// <param name="Context">Number of characters that the model remembers.</param>
public sealed record TextGeneratorOptions(int Width = 64, int Layers = 2, int Context = 64, int Batch = 16, int Seed = 1)
{
    public TimeSpan Duration { get; init; } = TimeSpan.FromMinutes(2);

    /// <summary>Stops after this number of steps, even when time remains. 0: no limit.</summary>
    public int MaximumSteps { get; init; }
}

/// <param name="Done">From 0 to 1.</param>
/// <param name="Loss">Error on text that the model has not learned from: lower is better.</param>
public sealed record TextGeneratorProgress(int Step, double Done, double Loss, double Best);

/// <param name="Accuracy">Share of the next characters guessed right, on text that the model has not learned from.</param>
/// <param name="Baseline">The same share when always answering the most frequent character.</param>
public sealed record TrainedTextGenerator(TextGenerator Model, int Steps, double Loss, double Accuracy, double Baseline);

/// <summary>Creates a language model from a text, on the processor, in plain C#.</summary>
public static class TextGeneratorTrainer
{
    public const int MinimumLength = 2000;
    private const int MaximumLetters = 256;

    /// <summary>
    /// Cancelling stops the training and keeps the best model found so far. It also stops by itself when the error on
    /// text kept aside stays clearly above the best one: the text is then too short for more learning.
    /// </summary>
    public static TrainedTextGenerator Train(
        string text, TextGeneratorOptions? options = null, IProgress<TextGeneratorProgress>? progress = null, CancellationToken cancellationToken = default)
    {
        options ??= new TextGeneratorOptions();
        text = text.ReplaceLineEndings("\n");
        if (text.Length < MinimumLength)
        {
            throw new InvalidOperationException($"The text is too short: {text.Length} characters. Use at least {MinimumLength}, ideally more than 100,000.");
        }
        if (options.Width < 8 || options.Width % TextGenerator.HeadCount != 0 || options.Layers < 1 || options.Context < 8 || options.Batch < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(options));
        }

        // The rarest characters are left out beyond 256 different ones.
        var letters = text.GroupBy(c => c).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).Take(MaximumLetters).Select(g => g.Key).Order();
        var model = new TextGenerator(string.Concat(letters), options.Width, options.Layers, options.Context);
        var random = new Random(options.Seed);
        Initialize(model, random);

        // The last tenth of the text is never learned: it measures the model honestly.
        var tokens = model.Encode(text).ToArray();
        var split = Math.Min(tokens.Length * 9 / 10, tokens.Length - options.Context - 1);
        if (split <= options.Context + 1) throw new InvalidOperationException("The text is too short for this size of model.");
        var (learned, kept) = (tokens[..split], tokens[split..]);

        var weights = model.Weights;
        var (first, second) = (new float[weights.Length], new float[weights.Length]);
        // One processor is left to the interface.
        var workers = Enumerable.Range(0, Math.Clamp(Environment.ProcessorCount - 1, 1, options.Batch)).Select(_ => new Pass(model)).ToArray();
        var parallel = new ParallelOptions { MaxDegreeOfParallelism = workers.Length };
        var (best, bestWeights) = (Measure().Loss, weights.ToArray());
        var clock = Stopwatch.StartNew();
        var nextMeasure = TimeSpan.FromSeconds(2);
        var (step, worse) = (0, 0);
        double done;
        progress?.Report(new TextGeneratorProgress(0, 0, best, best));
        while ((done = Done()) < 1 && worse < 8 && !cancellationToken.IsCancellationRequested)
        {
            step++;
            var starts = Enumerable.Range(0, options.Batch).Select(_ => random.Next(learned.Length - options.Context)).ToArray();
            Parallel.For(0, workers.Length, parallel, worker =>
            {
                Array.Clear(workers[worker].Gradient);
                for (var i = worker; i < starts.Length; i += workers.Length)
                {
                    workers[worker].Run(learned.AsSpan(starts[i], options.Context + 1), learn: true);
                }
            });
            // Fast at first, then slower and slower: the model settles.
            var rate = 0.003 * Math.Min(1, step / 50.0) * (0.05 + 0.95 * (1 + Math.Cos(Math.PI * done)) / 2);
            Update((float)rate);
            if (clock.Elapsed >= nextMeasure) Check();
        }
        Check();
        bestWeights.CopyTo(weights, 0);
        var result = Measure();
        var common = learned.CountBy(t => t).MaxBy(x => x.Value).Key;
        return new TrainedTextGenerator(model, step, result.Loss, result.Accuracy, kept.Count(t => t == common) / (double)kept.Length);

        double Done() => Math.Min(1, Math.Max(
            clock.Elapsed / options.Duration, options.MaximumSteps > 0 ? step / (double)options.MaximumSteps : 0));

        void Check()
        {
            var loss = Measure().Loss;
            if (loss < best)
            {
                best = loss;
                weights.CopyTo(bestWeights, 0);
            }
            // The model now learns the text by heart: going on would only waste time.
            worse = loss > best * 1.1 ? worse + 1 : 0;
            progress?.Report(new TextGeneratorProgress(step, Done(), loss, best));
            nextMeasure = clock.Elapsed + TimeSpan.FromSeconds(2);
        }

        (double Loss, double Accuracy) Measure()
        {
            var windows = Math.Min(32, (kept.Length - 1) / options.Context);
            var results = new (double Loss, int Right)[windows];
            Parallel.For(0, workers.Length, parallel, worker =>
            {
                for (var i = worker; i < windows; i += workers.Length)
                {
                    var start = (int)((long)i * (kept.Length - options.Context - 1) / Math.Max(1, windows - 1));
                    results[i] = workers[worker].Run(kept.AsSpan(start, options.Context + 1), learn: false);
                }
            });
            return (results.Average(r => r.Loss), results.Sum(r => r.Right) / (double)(windows * options.Context));
        }

        // Adam, with a limit on the size of a step.
        void Update(float rate)
        {
            var gradient = workers[0].Gradient;
            foreach (var other in workers.Skip(1)) TextGenerator.Add(gradient, other.Gradient, 1);
            var size = MathF.Sqrt(TextGenerator.Dot(gradient, gradient)) / options.Batch;
            var scale = Math.Min(1, 1 / (size + 1e-6f)) / options.Batch;
            var (fix1, fix2) = (1 - MathF.Pow(0.9f, step), 1 - MathF.Pow(0.99f, step));
            for (var i = 0; i < weights.Length; i++)
            {
                var g = gradient[i] * scale;
                first[i] += 0.1f * (g - first[i]);
                second[i] += 0.01f * (g * g - second[i]);
                weights[i] -= rate * (first[i] / fix1 / (MathF.Sqrt(second[i] / fix2) + 1e-8f) + 0.01f * weights[i]);
            }
        }
    }

    internal static void Initialize(TextGenerator model, Random random)
    {
        var (d, weights) = (model.Width, model.Weights);
        Fill(0, model.LayerStart(0), 0.05);
        for (var layer = 0; layer < model.Layers; layer++)
        {
            var at = model.LayerStart(layer);
            weights.AsSpan(at, d).Fill(1);
            Fill(at + d, 3 * d * d, 1 / Math.Sqrt(d));
            Fill(at + d + 3 * d * d, d * d, 0.2 / Math.Sqrt(d));
            at += d + 4 * d * d;
            weights.AsSpan(at, d).Fill(1);
            Fill(at + d, 4 * d * d, 1 / Math.Sqrt(d));
            Fill(at + d + 4 * d * d, 4 * d * d, 0.1 / Math.Sqrt(d));
        }
        weights.AsSpan(model.FinalNorm, d).Fill(1);

        void Fill(int start, int count, double deviation)
        {
            for (var i = start; i < start + count; i++)
            {
                weights[i] = (float)(deviation * Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble()));
            }
        }
    }

    /// <summary>Reads one piece of text, then finds how each weight must change. One object per processor.</summary>
    internal sealed class Pass
    {
        private readonly TextGenerator _model;
        private readonly LayerData[] _layers;
        private readonly float[] _x, _final, _finalMean, _change, _errors, _mixed, _wide, _n;

        public Pass(TextGenerator model)
        {
            _model = model;
            var (d, t) = (model.Width, model.Context);
            _layers = Enumerable.Range(0, model.Layers).Select(_ => new LayerData(d, t)).ToArray();
            (_x, _final, _change) = (new float[t * d], new float[t * d], new float[t * d]);
            _finalMean = new float[t];
            (_errors, _mixed, _wide, _n) = (new float[t], new float[d], new float[4 * d], new float[d]);
            Gradient = new float[model.Weights.Length];
        }

        public float[] Gradient { get; }

        private sealed class LayerData(int d, int t)
        {
            public readonly float[] In1 = new float[t * d], N1 = new float[t * d], Mean1 = new float[t];
            public readonly float[] Q = new float[t * d], K = new float[t * d], V = new float[t * d], Mixed = new float[t * d];
            public readonly float[] Scores = new float[TextGenerator.HeadCount * t * t];
            public readonly float[] In2 = new float[t * d], N2 = new float[t * d], Mean2 = new float[t], Wide = new float[4 * t * d];
            public readonly float[] ChangeQ = new float[t * d], ChangeK = new float[t * d], ChangeV = new float[t * d];
        }

        /// <param name="tokens">Context + 1 characters: each one must predict the next.</param>
        public (double Loss, int Right) Run(ReadOnlySpan<int> tokens, bool learn)
        {
            var (d, t, heads) = (_model.Width, _model.Context, TextGenerator.HeadCount);
            var (head, dd) = (d / heads, d * d);
            var root = MathF.Sqrt(head);
            ReadOnlySpan<float> w = _model.Weights;
            Span<float> g = Gradient;
            var letters = w[.._model.Positions];
            for (var p = 0; p < t; p++)
            {
                w.Slice(tokens[p] * d, d).CopyTo(_x.AsSpan(p * d));
                TextGenerator.Add(_x.AsSpan(p * d, d), w.Slice(_model.Positions + p * d, d), 1);
            }

            for (var l = 0; l < _layers.Length; l++)
            {
                var (data, at) = (_layers[l], _model.LayerStart(l));
                var (query, attention) = (at + d, at + d + 4 * dd);
                _x.CopyTo(data.In1, 0);
                for (var p = 0; p < t; p++)
                {
                    var n = data.N1.AsSpan(p * d, d);
                    data.Mean1[p] = TextGenerator.Normalize(w.Slice(at, d), _x.AsSpan(p * d, d), n);
                    TextGenerator.Multiply(w.Slice(query, dd), n, data.Q.AsSpan(p * d, d));
                    TextGenerator.Multiply(w.Slice(query + dd, dd), n, data.K.AsSpan(p * d, d));
                    TextGenerator.Multiply(w.Slice(query + 2 * dd, dd), n, data.V.AsSpan(p * d, d));
                }
                Array.Clear(data.Mixed);
                for (var h = 0; h < heads; h++)
                {
                    for (var p = 0; p < t; p++)
                    {
                        var scores = data.Scores.AsSpan((h * t + p) * t, p + 1);
                        var q = data.Q.AsSpan(p * d + h * head, head);
                        for (var j = 0; j <= p; j++) scores[j] = TextGenerator.Dot(q, data.K.AsSpan(j * d + h * head, head)) / root;
                        TextGenerator.Softmax(scores);
                        var mixed = data.Mixed.AsSpan(p * d + h * head, head);
                        for (var j = 0; j <= p; j++) TextGenerator.Add(mixed, data.V.AsSpan(j * d + h * head, head), scores[j]);
                    }
                }
                for (var p = 0; p < t; p++)
                {
                    var x = _x.AsSpan(p * d, d);
                    TextGenerator.Multiply(w.Slice(query + 3 * dd, dd), data.Mixed.AsSpan(p * d, d), _n);
                    TextGenerator.Add(x, _n, 1);
                    x.CopyTo(data.In2.AsSpan(p * d));
                    var n = data.N2.AsSpan(p * d, d);
                    data.Mean2[p] = TextGenerator.Normalize(w.Slice(attention, d), x, n);
                    var wide = data.Wide.AsSpan(4 * p * d, 4 * d);
                    TextGenerator.Multiply(w.Slice(attention + d, 4 * dd), n, wide);
                    for (var i = 0; i < wide.Length; i++) wide[i] = Math.Max(0, wide[i]);
                    TextGenerator.Multiply(w.Slice(attention + d + 4 * dd, 4 * dd), wide, _n);
                    TextGenerator.Add(x, _n, 1);
                }
            }

            var (loss, right) = (0.0, 0);
            var logits = new float[_model.Vocabulary.Length];
            Array.Clear(_change);
            for (var p = 0; p < t; p++)
            {
                var n = _final.AsSpan(p * d, d);
                _finalMean[p] = TextGenerator.Normalize(w.Slice(_model.FinalNorm, d), _x.AsSpan(p * d, d), n);
                TextGenerator.Multiply(letters, n, logits);
                var target = tokens[p + 1];
                if (Array.IndexOf(logits, logits.Max()) == target) right++;
                TextGenerator.Softmax(logits);
                loss -= Math.Log(Math.Max(logits[target], 1e-12)) / t;
                if (!learn) continue;
                logits[target] -= 1;
                Array.Clear(_n);
                for (var i = 0; i < logits.Length; i++)
                {
                    var error = logits[i] / t;
                    TextGenerator.Add(_n, letters.Slice(i * d, d), error);
                    TextGenerator.Add(g.Slice(i * d, d), n, error);
                }
                NormalizeBack(_model.FinalNorm, _x.AsSpan(p * d, d), _finalMean[p], _n, _change.AsSpan(p * d, d));
            }
            if (!learn) return (loss, right);

            // The same path, backwards.
            for (var l = _layers.Length - 1; l >= 0; l--)
            {
                var (data, at) = (_layers[l], _model.LayerStart(l));
                var (query, attention) = (at + d, at + d + 4 * dd);
                Array.Clear(data.ChangeQ);
                Array.Clear(data.ChangeK);
                Array.Clear(data.ChangeV);
                for (var p = 0; p < t; p++)
                {
                    var change = _change.AsSpan(p * d, d);
                    var wide = data.Wide.AsSpan(4 * p * d, 4 * d);
                    Array.Clear(_wide);
                    MultiplyBack(attention + d + 4 * dd, wide, change, _wide);
                    for (var i = 0; i < wide.Length; i++) if (wide[i] <= 0) _wide[i] = 0;
                    Array.Clear(_n);
                    MultiplyBack(attention + d, data.N2.AsSpan(p * d, d), _wide, _n);
                    NormalizeBack(attention, data.In2.AsSpan(p * d, d), data.Mean2[p], _n, change);

                    Array.Clear(_mixed);
                    MultiplyBack(query + 3 * dd, data.Mixed.AsSpan(p * d, d), change, _mixed);
                    for (var h = 0; h < heads; h++)
                    {
                        var scores = data.Scores.AsSpan((h * t + p) * t, p + 1);
                        var mixed = _mixed.AsSpan(h * head, head);
                        var errors = _errors;
                        var mean = 0f;
                        for (var j = 0; j <= p; j++)
                        {
                            errors[j] = TextGenerator.Dot(mixed, data.V.AsSpan(j * d + h * head, head));
                            mean += scores[j] * errors[j];
                            TextGenerator.Add(data.ChangeV.AsSpan(j * d + h * head, head), mixed, scores[j]);
                        }
                        var q = data.Q.AsSpan(p * d + h * head, head);
                        var changeQ = data.ChangeQ.AsSpan(p * d + h * head, head);
                        for (var j = 0; j <= p; j++)
                        {
                            var error = scores[j] * (errors[j] - mean) / root;
                            TextGenerator.Add(changeQ, data.K.AsSpan(j * d + h * head, head), error);
                            TextGenerator.Add(data.ChangeK.AsSpan(j * d + h * head, head), q, error);
                        }
                    }
                }
                for (var p = 0; p < t; p++)
                {
                    var n = data.N1.AsSpan(p * d, d);
                    Array.Clear(_n);
                    MultiplyBack(query, n, data.ChangeQ.AsSpan(p * d, d), _n);
                    MultiplyBack(query + dd, n, data.ChangeK.AsSpan(p * d, d), _n);
                    MultiplyBack(query + 2 * dd, n, data.ChangeV.AsSpan(p * d, d), _n);
                    NormalizeBack(at, data.In1.AsSpan(p * d, d), data.Mean1[p], _n, _change.AsSpan(p * d, d));
                }
            }
            for (var p = 0; p < t; p++)
            {
                TextGenerator.Add(g.Slice(tokens[p] * d, d), _change.AsSpan(p * d, d), 1);
                TextGenerator.Add(g.Slice(_model.Positions + p * d, d), _change.AsSpan(p * d, d), 1);
            }
            return (loss, right);
        }

        private void MultiplyBack(int matrix, ReadOnlySpan<float> input, ReadOnlySpan<float> change, Span<float> inputChange)
        {
            for (var row = 0; row < change.Length; row++)
            {
                if (change[row] == 0) continue;
                var at = matrix + row * input.Length;
                TextGenerator.Add(Gradient.AsSpan(at, input.Length), input, change[row]);
                TextGenerator.Add(inputChange, _model.Weights.AsSpan(at, input.Length), change[row]);
            }
        }

        private void NormalizeBack(int gains, ReadOnlySpan<float> x, float mean, ReadOnlySpan<float> change, Span<float> xChange)
        {
            var sum = 0f;
            for (var i = 0; i < x.Length; i++)
            {
                Gradient[gains + i] += change[i] * x[i] / mean;
                sum += change[i] * _model.Weights[gains + i] * x[i] / mean;
            }
            for (var i = 0; i < x.Length; i++)
            {
                xChange[i] += (change[i] * _model.Weights[gains + i] - sum * x[i] / mean / x.Length) / mean;
            }
        }
    }
}
