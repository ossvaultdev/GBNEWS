using System.Diagnostics;
using System.Text;
using OmniAI.Core.Localization;

namespace OmniAI.Core.Creation;

/// <param name="Width">Size of the vector of each letter, a multiple of 4.</param>
/// <param name="Memory">Number of letters that the model reads before it writes the next one.</param>
public sealed record WriterSize(int Width, int Layers, int Memory)
{
    public static IReadOnlyList<WriterSize> All { get; } =
    [
        new(64, 2, 64),
        new(96, 3, 96),
        new(144, 4, 128)
    ];
}

/// <summary>What a training says while it works.</summary>
/// <param name="Done">From 0 to 1.</param>
public sealed record TrainingStep(double Done, string Text);

/// <summary>A small language model that writes letter by letter: a transformer, like the large ones.</summary>
public sealed class TextWriterModel : CreatedModel
{
    public const int MinimumLetters = 2_000;
    internal const int Looks = 4;
    private const int MatricesByLayer = 8;
    private const int MostLetters = 250;
    private const int Batch = 16;

    public required string Letters { get; init; }

    public required int Width { get; init; }

    public required int Layers { get; init; }

    public required int Memory { get; init; }

    /// <summary>The letters, the positions, eight tables for each layer, the last scale and the output.</summary>
    public required float[][] Weights { get; init; }

    public override string Kind => CreationKind.Writer;

    public override string Ask(string text) => text + Write(text, 300, 0.7, null);

    public string Write(string beginning, int length, double temperature, int? seed, CancellationToken cancellationToken = default)
    {
        var random = seed is { } value ? new Random(value) : new Random();
        var read = Read(beginning);
        if (read.Count == 0)
        {
            read.Add(0);
        }

        var written = new StringBuilder();
        var weights = Tables(shared: true);
        while (written.Length < length)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var guesses = Run(new Tape(), weights, read.TakeLast(Memory).ToArray());
            var next = Choose(guesses.Row(guesses.Rows - 1), temperature, random);
            read.Add(next);
            written.Append(Letters[next]);
        }

        return written.ToString();
    }

    /// <summary>The scores of the next letter after a text.</summary>
    internal float[] Scores(int[] letters)
    {
        var guesses = Run(new Tape(), Tables(shared: true), letters);
        return guesses.Row(guesses.Rows - 1).ToArray();
    }

    internal static int Choose(ReadOnlySpan<float> scores, double temperature, Random random)
    {
        if (temperature < 0.01)
        {
            return Tape.Highest(scores);
        }

        var shares = scores.ToArray();
        for (var i = 0; i < shares.Length; i++)
        {
            shares[i] /= (float)temperature;
        }

        Tape.Shares(shares);
        var draw = random.NextSingle();
        for (var i = 0; i < shares.Length; i++)
        {
            if ((draw -= shares[i]) <= 0)
            {
                return i;
            }
        }

        return Tape.Highest(scores);
    }

    /// <summary>A letter that the model never saw is left out.</summary>
    internal List<int> Read(string text) => Read(text, Letters);

    internal static List<int> Read(string text, string letters) =>
        text.ReplaceLineEndings("\n").Select(letter => letters.IndexOf(letter)).Where(place => place >= 0).ToList();

    public override void Check()
    {
        if (Letters.Length is 0 or > 65_536 || Width is < Looks or > 2_048 || Width % Looks != 0 || Layers is < 1 or > 48 || Memory is < 2 or > 8_192
            || Weights.Length != Shapes().Count || Weights.Zip(Shapes()).Any(pair => pair.First.Length != pair.Second.Rows * pair.Second.Columns))
        {
            throw Damaged();
        }
    }

    internal List<(int Rows, int Columns)> Shapes()
    {
        var shapes = new List<(int, int)> { (Letters.Length, Width), (Memory, Width) };
        for (var layer = 0; layer < Layers; layer++)
        {
            shapes.AddRange([(1, Width), (Width, Width), (Width, Width), (Width, Width), (Width, Width), (1, Width), (Width, 4 * Width), (4 * Width, Width)]);
        }

        shapes.AddRange([(1, Width), (Width, Letters.Length)]);
        return shapes;
    }

    private Matrix[] Tables(bool shared) =>
        Weights.Zip(Shapes(), (values, shape) => new Matrix(shape.Rows, shape.Columns, shared ? values : values.ToArray())).ToArray();

    private Matrix Run(Tape tape, Matrix[] tables, int[] letters)
    {
        var flow = tape.Add(tape.Pick(tables[0], letters), tape.Pick(tables[1], Enumerable.Range(0, letters.Length).ToArray()));
        for (var layer = 0; layer < Layers; layer++)
        {
            var t = tables.AsSpan(2 + layer * MatricesByLayer, MatricesByLayer);
            var settled = tape.Settle(flow, t[0]);
            var seen = tape.Attend(tape.Multiply(settled, t[1]), tape.Multiply(settled, t[2]), tape.Multiply(settled, t[3]), Looks);
            flow = tape.Add(flow, tape.Multiply(seen, t[4]));
            var thought = tape.KeepPositive(tape.Multiply(tape.Settle(flow, t[5]), t[6]));
            flow = tape.Add(flow, tape.Multiply(thought, t[7]));
        }

        return tape.Multiply(tape.Settle(flow, tables[^2]), tables[^1]);
    }

    // ---------------------------------------------------------------- Training

    /// <summary>
    /// Learns from a text during the given time. Cancelling is not a failure: the best model found so far is kept.
    /// The training also stops when the text has nothing more to teach.
    /// </summary>
    /// <param name="previous">A model that goes on learning: it keeps its size, its letters and what it knows.</param>
    /// <param name="mostRounds">Stops after this number of rounds; 0 for no limit.</param>
    public static TrainedModel Train(
        string text, WriterSize size, TimeSpan duration, IProgress<TrainingStep>? progress = null,
        CancellationToken stop = default, TextWriterModel? previous = null, int mostRounds = 0)
    {
        text = text.ReplaceLineEndings("\n");
        if (text.Length < MinimumLetters)
        {
            throw new InvalidDataException(UiText.F("The text is too short: {0} characters. Use at least {1}, and 100,000 for a good result.", text.Length, MinimumLetters));
        }

        var random = new Random(7);
        var model = previous is null ? Create(text, size, random) : previous.Copy(previous.Weights);
        var letters = model.Read(text).ToArray();

        // The end of the text is never learned: it measures the model honestly.
        var kept = letters[(letters.Length * 9 / 10)..];
        var learned = letters[..(letters.Length * 9 / 10)];
        if (kept.Length <= model.Memory + 1)
        {
            throw new InvalidDataException(UiText.T("The text is too short for this size of model."));
        }

        // One processor is left to the window.
        var workers = Enumerable.Range(0, Math.Clamp(Environment.ProcessorCount - 1, 1, Batch))
            .Select(_ => (Tape: new Tape(), Tables: model.Tables(shared: true))).ToArray();
        var parallel = new ParallelOptions { MaxDegreeOfParallelism = workers.Length };
        var speeds = model.Weights.Select(w => (First: new float[w.Length], Second: new float[w.Length])).ToArray();
        var clock = Stopwatch.StartNew();
        var (best, bestWeights) = (Measure().Error, Clone(model.Weights));
        var (round, worse, nextCheck) = (0, 0, TimeSpan.FromSeconds(2));
        progress?.Report(new TrainingStep(0, UiText.F("Start: error {0}", best.ToString("0.000", UiText.Culture))));
        while (Done() < 1 && worse < 8 && !stop.IsCancellationRequested)
        {
            round++;
            var starts = Enumerable.Range(0, Batch).Select(_ => random.Next(learned.Length - model.Memory)).ToArray();
            Parallel.For(0, workers.Length, parallel, worker =>
            {
                var (tape, tables) = workers[worker];
                foreach (var table in tables)
                {
                    Array.Clear(table.Slopes);
                }

                for (var i = worker; i < Batch; i += workers.Length)
                {
                    tape.Clear();
                    tape.Judge(model.Run(tape, tables, learned[starts[i]..(starts[i] + model.Memory)]), learned.AsSpan(starts[i] + 1, model.Memory));
                    tape.Backward();
                }
            });
            Learn();
            if (clock.Elapsed > nextCheck)
            {
                Look();
            }
        }

        Look();
        var final = model.Copy(bestWeights);
        for (var i = 0; i < bestWeights.Length; i++)
        {
            bestWeights[i].CopyTo(model.Weights[i], 0);
        }

        var result = Measure();
        var usual = learned.CountBy(letter => letter).MaxBy(count => count.Value).Key;
        return new TrainedModel(
            final,
            UiText.F(
                "{0} values, {1} rounds on {2} characters. On the text kept aside, the next letter is right {3} % of the time ({4} % when always answering the most frequent one).",
                final.Weights.Sum(w => w.Length).ToString("N0", UiText.Culture), round, text.Length.ToString("N0", UiText.Culture),
                Percent(result.Right), Percent(kept.Count(letter => letter == usual) / (double)kept.Length)),
            result.Right,
            FirstWords(text, 40));

        double Done() => Math.Min(1, Math.Max(clock.Elapsed / duration, mostRounds > 0 ? round / (double)mostRounds : 0));

        void Look()
        {
            var error = Measure().Error;
            if (error < best)
            {
                (best, bestWeights) = (error, Clone(model.Weights));
            }

            // It now learns the text by heart.
            worse = error > best * 1.08 ? worse + 1 : 0;
            progress?.Report(new TrainingStep(Done(), UiText.F(
                "Round {0}: error {1}, best {2}", round, error.ToString("0.000", UiText.Culture), best.ToString("0.000", UiText.Culture))));
            nextCheck = clock.Elapsed + TimeSpan.FromSeconds(3);
        }

        (double Error, double Right) Measure()
        {
            var pieces = Math.Min(24, (kept.Length - 1) / model.Memory);
            var results = new (double Error, int Right)[pieces];
            Parallel.For(0, pieces, parallel, i =>
            {
                var start = (int)((long)i * (kept.Length - model.Memory - 1) / Math.Max(1, pieces - 1));
                var tape = new Tape();
                results[i] = tape.Judge(model.Run(tape, model.Tables(shared: true), kept[start..(start + model.Memory)]), kept.AsSpan(start + 1, model.Memory));
            });
            return (results.Average(r => r.Error), results.Sum(r => r.Right) / (double)(pieces * model.Memory));
        }

        // Adam: each weight has its own speed. The total change of one round is limited.
        void Learn()
        {
            var total = 0f;
            for (var t = 0; t < model.Weights.Length; t++)
            {
                var slopes = workers[0].Tables[t].Slopes;
                foreach (var worker in workers.Skip(1))
                {
                    Tape.AddScaled(slopes, worker.Tables[t].Slopes, 1);
                }

                total += Tape.Dot(slopes, slopes);
            }

            var scale = Math.Min(1, 1 / (MathF.Sqrt(total) / Batch + 1e-6f)) / Batch;
            var pace = (previous is null ? 0.003 : 0.001) * Math.Min(1, round / 40.0) * (0.55 + 0.45 * Math.Cos(Math.PI * Done()));
            var (fixFirst, fixSecond) = (1 - MathF.Pow(0.9f, round), 1 - MathF.Pow(0.99f, round));
            Parallel.For(0, model.Weights.Length, parallel, t =>
            {
                var (weights, slopes) = (model.Weights[t], workers[0].Tables[t].Slopes);
                var (first, second) = speeds[t];
                for (var i = 0; i < weights.Length; i++)
                {
                    var slope = slopes[i] * scale;
                    first[i] += 0.1f * (slope - first[i]);
                    second[i] += 0.01f * (slope * slope - second[i]);
                    weights[i] -= (float)pace * first[i] / fixFirst / (MathF.Sqrt(second[i] / fixSecond) + 1e-8f);
                }
            });
        }
    }

    private static TextWriterModel Create(string text, WriterSize size, Random random)
    {
        var letters = string.Concat(text.CountBy(letter => letter).OrderByDescending(count => count.Value).Take(MostLetters).Select(count => count.Key).Order());
        var model = new TextWriterModel { Letters = letters, Width = size.Width, Layers = size.Layers, Memory = size.Memory, Weights = [] };
        return model.Copy(model.Shapes().Select((shape, place) =>
        {
            var weights = new float[shape.Rows * shape.Columns];
            var spread = place < 2 ? 0.05 : 1 / Math.Sqrt(shape.Rows);
            var inLayer = (place - 2) % MatricesByLayer;
            if (place >= 2 && inLayer is 4 or 7)
            {
                // Each layer starts almost silent, then finds its use.
                spread *= 0.2;
            }

            for (var i = 0; i < weights.Length; i++)
            {
                weights[i] = shape.Rows == 1 ? 1 : (float)(spread * Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble()));
            }

            return weights;
        }).ToArray());
    }

    private TextWriterModel Copy(float[][] weights) =>
        new() { Letters = Letters, Width = Width, Layers = Layers, Memory = Memory, Weights = Clone(weights) };

    private static float[][] Clone(float[][] weights) => weights.Select(w => w.ToArray()).ToArray();
}
