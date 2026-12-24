using System.Text;

namespace MCPSoftMaker.Core.Portable;

/// <param name="Confidence">From 0 to 1.</param>
public sealed record TextPrediction(string Label, double Confidence, IReadOnlyDictionary<string, double> Scores);

public sealed record LabeledText(string Text, string Label);

/// <param name="Accuracy">Share of right answers on examples that the model has not learned from.</param>
/// <param name="Baseline">The same share when always answering the most frequent label.</param>
/// <param name="AccuracyByLabel">Share of the examples of each label that are recognized.</param>
public sealed record TrainedTextClassifier(
    TextClassifier Model, int Learned, int Tested, double Accuracy, double Baseline, IReadOnlyDictionary<string, double> AccuracyByLabel);

/// <summary>Sorts texts into categories, in plain C#: no package, no Python and no server.</summary>
public sealed class TextClassifier
{
    public const int MinimumExamples = 20;
    private const int Signature = 0x314D4354; // "TCM1"
    private const int Buckets = 1 << 15;
    private const int MaximumLabels = 100;
    private readonly float[][] _weights;

    private TextClassifier(string[] labels, float[][] weights) => (Labels, _weights) = (labels, weights);

    public IReadOnlyList<string> Labels { get; }

    public TextPrediction Predict(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var chances = Chances(Features(text));
        var best = Array.IndexOf(chances, chances.Max());
        return new TextPrediction(Labels[best], chances[best], Labels.Select((label, i) => (label, i)).ToDictionary(x => x.label, x => chances[x.i]));
    }

    /// <summary>Learns from four fifths of the examples and measures the result on the others.</summary>
    public static TrainedTextClassifier Train(
        IEnumerable<LabeledText> examples, int passes = 30, int seed = 1, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        // The same text in both parts would make the measure too good.
        var all = examples.Where(e => e.Text.Trim().Length > 0 && e.Label.Trim().Length > 0)
            .Select(e => new LabeledText(e.Text.Trim(), e.Label.Trim())).DistinctBy(e => e.Text).ToArray();
        var labels = all.Select(e => e.Label).Distinct().Order(StringComparer.Ordinal).ToArray();
        if (all.Length < MinimumExamples) throw new InvalidOperationException($"{all.Length} different examples were found. Use at least {MinimumExamples}, ideally several hundred.");
        if (labels.Length is < 2 or > MaximumLabels) throw new InvalidOperationException($"{labels.Length} labels were found. Use from 2 to {MaximumLabels} categories: check the label column.");

        var random = new Random(seed);
        var (learned, tested) = (new List<LabeledText>(), new List<LabeledText>());
        foreach (var group in all.GroupBy(e => e.Label))
        {
            var items = group.ToArray();
            random.Shuffle(items);
            var aside = items.Length / 5;
            tested.AddRange(items.Take(aside));
            learned.AddRange(items.Skip(aside));
        }
        if (tested.Count == 0) throw new InvalidOperationException("Each label needs at least five examples.");

        var weights = labels.Select(_ => new float[Buckets + 1]).ToArray();
        var speeds = labels.Select(_ => new float[Buckets + 1]).ToArray();
        var model = new TextClassifier(labels, weights);
        var data = learned.Select(e => (Features: Features(e.Text), Label: Array.IndexOf(labels, e.Label))).ToArray();
        for (var pass = 0; pass < passes; pass++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            random.Shuffle(data);
            foreach (var (features, label) in data)
            {
                var chances = model.Chances(features);
                for (var c = 0; c < labels.Length; c++)
                {
                    var error = (float)chances[c] - (c == label ? 1 : 0);
                    foreach (var (bucket, value) in features)
                    {
                        var change = error * value + 1e-5f * weights[c][bucket];
                        speeds[c][bucket] += change * change;
                        weights[c][bucket] -= 0.5f * change / (MathF.Sqrt(speeds[c][bucket]) + 1e-6f);
                    }
                }
            }
            progress?.Report((pass + 1.0) / passes);
        }

        var answers = tested.Select(e => (e.Label, Right: model.Predict(e.Text).Label == e.Label)).ToArray();
        var common = learned.CountBy(e => e.Label).MaxBy(x => x.Value).Key;
        return new TrainedTextClassifier(model, learned.Count, tested.Count, answers.Average(a => a.Right ? 1.0 : 0),
            answers.Average(a => a.Label == common ? 1.0 : 0),
            answers.GroupBy(a => a.Label).ToDictionary(g => g.Key, g => g.Average(a => a.Right ? 1.0 : 0)));
    }

    public void Save(Stream stream)
    {
        using var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true);
        writer.Write(Signature);
        writer.Write(Labels.Count);
        for (var c = 0; c < Labels.Count; c++)
        {
            writer.Write(Labels[c]);
            // Most words never appear: only the useful weights are written.
            var used = Enumerable.Range(0, Buckets + 1).Where(i => Math.Abs(_weights[c][i]) > 1e-4f).ToArray();
            writer.Write(used.Length);
            foreach (var i in used)
            {
                writer.Write((ushort)i);
                writer.Write(_weights[c][i]);
            }
        }
    }

    public static TextClassifier Load(Stream stream)
    {
        using var reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
        if (reader.ReadInt32() != Signature) throw new InvalidDataException("This file is not a text classification model.");
        var count = reader.ReadInt32();
        if (count is < 2 or > MaximumLabels) throw new InvalidDataException("This model file is damaged.");
        var (labels, weights) = (new string[count], new float[count][]);
        for (var c = 0; c < count; c++)
        {
            labels[c] = reader.ReadString();
            weights[c] = new float[Buckets + 1];
            for (var left = reader.ReadInt32(); left > 0; left--)
            {
                var bucket = reader.ReadUInt16();
                if (bucket > Buckets) throw new InvalidDataException("This model file is damaged.");
                weights[c][bucket] = reader.ReadSingle();
            }
        }
        return new TextClassifier(labels, weights);
    }

    private double[] Chances((int Bucket, float Value)[] features)
    {
        var scores = _weights.Select(w => features.Sum(f => (double)w[f.Bucket] * f.Value)).ToArray();
        var highest = scores.Max();
        var chances = scores.Select(s => Math.Exp(s - highest)).ToArray();
        var sum = chances.Sum();
        return chances.Select(c => c / sum).ToArray();
    }

    /// <summary>Counts the words and the pairs of words of a text.</summary>
    private static (int Bucket, float Value)[] Features(string text)
    {
        var words = new List<string>();
        var word = new StringBuilder();
        foreach (var letter in text.ToLowerInvariant().Append(' '))
        {
            if (char.IsLetterOrDigit(letter))
            {
                word.Append(letter);
            }
            else if (word.Length > 0)
            {
                words.Add(word.ToString());
                word.Clear();
            }
        }
        var counts = words.Concat(words.Zip(words.Skip(1), (a, b) => a + " " + b)).CountBy(Bucket)
            .Select(x => (Bucket: x.Key, Value: 1 + MathF.Log(x.Value))).ToArray();
        var length = MathF.Sqrt(counts.Sum(c => c.Value * c.Value));
        // The last bucket is always present: it holds the usual frequency of each label.
        return [.. counts.Select(c => (c.Bucket, c.Value / length)), (Buckets, 1f)];
    }

    // Written here because the result of string.GetHashCode changes at every start of a program.
    private static int Bucket(string word)
    {
        var hash = 2166136261u;
        foreach (var letter in word) hash = unchecked((hash ^ letter) * 16777619u);
        return (int)((hash ^ hash >> 15) % Buckets);
    }
}
