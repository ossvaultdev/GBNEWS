using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;

namespace MCPSoftMaker.Core.Portable;

/// <summary>
/// A small language model (a character transformer) in plain C#: no package, no Python and no server.
/// Create one with <see cref="TextGeneratorTrainer"/>, or load a .model file.
/// </summary>
public sealed class TextGenerator
{
    private const int Signature = 0x314D4C53; // "SLM1"
    private const int Heads = 4;
    private readonly Dictionary<char, int> _tokens;

    internal TextGenerator(string vocabulary, int width, int layers, int context, float[]? weights = null)
    {
        (Vocabulary, Width, Layers, Context) = (vocabulary, width, layers, context);
        _tokens = vocabulary.Select((letter, index) => (letter, index)).ToDictionary(x => x.letter, x => x.index);
        Weights = weights ?? new float[Size(vocabulary.Length, width, layers, context)];
    }

    public string Vocabulary { get; }
    public int Width { get; }
    public int Layers { get; }

    /// <summary>The number of characters that the model remembers.</summary>
    public int Context { get; }
    public int ParameterCount => Weights.Length;
    internal float[] Weights { get; }

    // The weights are in one array: letters, positions, layers, final norm.
    // A layer holds: norm, query, key, value, output, norm, expand, reduce.
    internal static int LayerSize(int width) => 2 * width + 12 * width * width;
    internal static int Size(int letters, int width, int layers, int context) =>
        (letters + context + 1) * width + layers * LayerSize(width);
    internal int Positions => Vocabulary.Length * Width;
    internal int LayerStart(int layer) => Positions + Context * Width + layer * LayerSize(Width);
    internal int FinalNorm => LayerStart(Layers);
    internal static int HeadCount => Heads;

    /// <summary>Continues a text. The same seed gives the same answer.</summary>
    /// <param name="temperature">Near 0: predictable. 1: more varied.</param>
    public string Generate(string prompt, int length = 200, double temperature = 0.7, int? seed = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(prompt);
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (!(temperature >= 0)) throw new ArgumentOutOfRangeException(nameof(temperature));
        var random = seed is { } value ? new Random(value) : new Random();
        var tokens = Encode(prompt);
        if (tokens.Count == 0) tokens.Add(_tokens.GetValueOrDefault('\n'));

        var answer = new StringBuilder();
        var memory = new Memory(this);
        var logits = new float[Vocabulary.Length];
        foreach (var token in tokens.TakeLast(Context)) Step(memory, token, logits);
        while (answer.Length < length)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = Choose(logits, temperature, random);
            tokens.Add(next);
            answer.Append(Vocabulary[next]);
            if (memory.Count == Context)
            {
                // The memory is full: read the last half again and go on.
                memory.Count = 0;
                foreach (var token in tokens.TakeLast(Context / 2)) Step(memory, token, logits);
            }
            else
            {
                Step(memory, next, logits);
            }
        }
        return answer.ToString();
    }

    /// <summary>Characters that the model has never seen are left out.</summary>
    internal List<int> Encode(string text)
    {
        var tokens = new List<int>(text.Length);
        foreach (var letter in text)
        {
            if (_tokens.TryGetValue(letter, out var token)) tokens.Add(token);
        }
        return tokens;
    }

    public void Save(Stream stream)
    {
        using var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true);
        writer.Write(Signature);
        writer.Write(Width);
        writer.Write(Layers);
        writer.Write(Context);
        writer.Write(Vocabulary.Length);
        foreach (var letter in Vocabulary) writer.Write((ushort)letter);
        foreach (var weight in Weights) writer.Write(weight);
    }

    public static TextGenerator Load(Stream stream)
    {
        using var reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
        if (reader.ReadInt32() != Signature) throw new InvalidDataException("This file is not a text generation model.");
        var (width, layers, context, letters) = (reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
        if (width is < Heads or > 1024 || width % Heads != 0 || layers is < 1 or > 32 || context is < 2 or > 4096 || letters is < 1 or > 65536)
        {
            throw new InvalidDataException("This model file is damaged.");
        }
        var vocabulary = new StringBuilder();
        for (var i = 0; i < letters; i++) vocabulary.Append((char)reader.ReadUInt16());
        var weights = new float[Size(letters, width, layers, context)];
        for (var i = 0; i < weights.Length; i++) weights[i] = reader.ReadSingle();
        return new TextGenerator(vocabulary.ToString(), width, layers, context, weights);
    }

    private static int Choose(float[] logits, double temperature, Random random)
    {
        var best = Array.IndexOf(logits, logits.Max());
        if (temperature < 0.01) return best;
        var chances = logits.Select(x => Math.Exp((x - logits[best]) / temperature)).ToArray();
        var draw = random.NextDouble() * chances.Sum();
        for (var i = 0; i < chances.Length; i++)
        {
            draw -= chances[i];
            if (draw <= 0) return i;
        }
        return best;
    }

    /// <summary>The keys and values of the characters already read.</summary>
    private sealed class Memory(TextGenerator model)
    {
        public int Count;
        public readonly float[] Keys = new float[model.Layers * model.Context * model.Width];
        public readonly float[] Values = new float[model.Layers * model.Context * model.Width];
    }

    private void Step(Memory memory, int token, float[] logits)
    {
        var (d, head, position) = (Width, Width / Heads, memory.Count++);
        ReadOnlySpan<float> w = Weights;
        var (x, n, q, mixed, wide) = (new float[d], new float[d], new float[d], new float[d], new float[4 * d]);
        for (var i = 0; i < d; i++) x[i] = w[token * d + i] + w[Positions + position * d + i];
        for (var layer = 0; layer < Layers; layer++)
        {
            var at = LayerStart(layer);
            var start = layer * Context * d;
            var keys = memory.Keys.AsSpan(start, Context * d);
            var values = memory.Values.AsSpan(start, Context * d);
            Normalize(w.Slice(at, d), x, n);
            at += d;
            Multiply(w.Slice(at, d * d), n, q);
            Multiply(w.Slice(at + d * d, d * d), n, keys.Slice(position * d, d));
            Multiply(w.Slice(at + 2 * d * d, d * d), n, values.Slice(position * d, d));
            Array.Clear(mixed);
            Span<float> scores = new float[position + 1];
            for (var h = 0; h < Heads; h++)
            {
                for (var j = 0; j <= position; j++)
                {
                    scores[j] = Dot(q.AsSpan(h * head, head), keys.Slice(j * d + h * head, head)) / MathF.Sqrt(head);
                }
                Softmax(scores);
                for (var j = 0; j <= position; j++) Add(mixed.AsSpan(h * head, head), values.Slice(j * d + h * head, head), scores[j]);
            }
            Multiply(w.Slice(at + 3 * d * d, d * d), mixed, n);
            Add(x, n, 1);
            at += 4 * d * d;
            Normalize(w.Slice(at, d), x, n);
            at += d;
            Multiply(w.Slice(at, 4 * d * d), n, wide);
            for (var i = 0; i < wide.Length; i++) wide[i] = Math.Max(0, wide[i]);
            Multiply(w.Slice(at + 4 * d * d, 4 * d * d), wide, n);
            Add(x, n, 1);
        }
        Normalize(w.Slice(FinalNorm, d), x, n);
        Multiply(w[..Positions], n, logits);
    }

    // ------------------------------------------------------- Arithmetic

    /// <summary>result = matrix x vector, the matrix being stored row by row.</summary>
    internal static void Multiply(ReadOnlySpan<float> matrix, ReadOnlySpan<float> vector, Span<float> result)
    {
        for (var row = 0; row < result.Length; row++) result[row] = Dot(matrix.Slice(row * vector.Length, vector.Length), vector);
    }

    /// <summary>Divides by the quadratic mean, then applies the learned gains. Returns the mean.</summary>
    internal static float Normalize(ReadOnlySpan<float> gains, ReadOnlySpan<float> x, Span<float> result)
    {
        var mean = MathF.Sqrt(Dot(x, x) / x.Length + 1e-6f);
        for (var i = 0; i < x.Length; i++) result[i] = gains[i] * x[i] / mean;
        return mean;
    }

    internal static void Softmax(Span<float> values)
    {
        var highest = float.NegativeInfinity;
        foreach (var value in values) highest = Math.Max(highest, value);
        var sum = 0f;
        for (var i = 0; i < values.Length; i++) sum += values[i] = MathF.Exp(values[i] - highest);
        for (var i = 0; i < values.Length; i++) values[i] /= sum;
    }

    internal static float Dot(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        var va = MemoryMarshal.Cast<float, Vector<float>>(a);
        var vb = MemoryMarshal.Cast<float, Vector<float>>(b);
        var sum = Vector<float>.Zero;
        for (var i = 0; i < va.Length; i++) sum += va[i] * vb[i];
        var total = Vector.Sum(sum);
        for (var i = va.Length * Vector<float>.Count; i < a.Length; i++) total += a[i] * b[i];
        return total;
    }

    /// <summary>target += source x factor</summary>
    internal static void Add(Span<float> target, ReadOnlySpan<float> source, float factor)
    {
        var vt = MemoryMarshal.Cast<float, Vector<float>>(target);
        var vs = MemoryMarshal.Cast<float, Vector<float>>(source);
        var by = new Vector<float>(factor);
        for (var i = 0; i < vt.Length; i++) vt[i] += vs[i] * by;
        for (var i = vt.Length * Vector<float>.Count; i < target.Length; i++) target[i] += source[i] * factor;
    }
}
