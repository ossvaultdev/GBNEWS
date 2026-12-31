using System.Runtime.InteropServices;
using System.Text;

namespace OmniAI.Core.Creation;

/// <summary>
/// Writes the few parts of the ONNX format (protocol buffers) that the created models need.
/// https://github.com/onnx/onnx/blob/main/onnx/onnx.proto gives the number of each field.
/// </summary>
internal sealed class OnnxFile
{
    public const int Float = 1, Whole = 7;
    private readonly MemoryStream _nodes = new(), _weights = new(), _inputs = new(), _outputs = new(), _notes = new();
    private int _count;

    /// <summary>Adds a calculation and gives the name of its result.</summary>
    public string Node(string operation, string[] inputs, params (string Name, object Value)[] settings) =>
        Node(operation, inputs, $"r{_count}", string.Empty, settings);

    public string Node(string operation, string[] inputs, string output, string domain, params (string Name, object Value)[] settings)
    {
        var node = new MemoryStream();
        foreach (var input in inputs)
        {
            Text(node, 1, input);
        }

        Text(node, 2, output);
        Text(node, 3, $"n{_count++}");
        Text(node, 4, operation);
        foreach (var (name, value) in settings)
        {
            Part(node, 5, Setting(name, value));
        }

        if (domain.Length > 0)
        {
            Text(node, 7, domain);
        }

        Part(_nodes, 1, node);
        return output;
    }

    public string Weights(string name, float[] values, params long[] shape) =>
        Weights(name, Float, MemoryMarshal.AsBytes<float>(values), shape);

    public string Wholes(string name, params long[] values) => Weights(name, Whole, MemoryMarshal.AsBytes<long>(values), [values.Length]);

    public string One(string name, long value) => Weights(name, Whole, MemoryMarshal.AsBytes<long>([value]), []);

    public string One(string name, float value) => Weights(name, Float, MemoryMarshal.AsBytes<float>([value]), []);

    private string Weights(string name, int type, ReadOnlySpan<byte> bytes, long[] shape)
    {
        var tensor = new MemoryStream();
        foreach (var size in shape)
        {
            Number(tensor, 1, size);
        }

        Number(tensor, 2, type);
        Text(tensor, 8, name);
        Bytes(tensor, 9, bytes);
        Part(_weights, 5, tensor);
        return name;
    }

    /// <param name="shape">A number, or the name of a size that can change.</param>
    public string Input(string name, int type, params object[] shape) => Value(_inputs, 11, name, type, shape);

    public void Output(string name, int type, params object[] shape) => Value(_outputs, 12, name, type, shape);

    public void Note(string name, string value)
    {
        var note = new MemoryStream();
        Text(note, 1, name);
        Text(note, 2, value);
        Part(_notes, 14, note);
    }

    public byte[] ToBytes(string name)
    {
        var graph = new MemoryStream();
        _nodes.WriteTo(graph);
        Text(graph, 2, name);
        _weights.WriteTo(graph);
        _inputs.WriteTo(graph);
        _outputs.WriteTo(graph);

        var file = new MemoryStream();
        Number(file, 1, 8);
        Text(file, 2, "OmniAI Studio");
        Part(file, 7, graph);
        foreach (var (domain, version) in new[] { (string.Empty, 17), ("ai.onnx.ml", 3) })
        {
            var set = new MemoryStream();
            Text(set, 1, domain);
            Number(set, 2, version);
            Part(file, 8, set);
        }

        _notes.WriteTo(file);
        return file.ToArray();
    }

    private static MemoryStream Setting(string name, object value)
    {
        var setting = new MemoryStream();
        Text(setting, 1, name);
        switch (value)
        {
            case int whole:
                Number(setting, 3, whole);
                Number(setting, 20, 2);
                break;
            case string text:
                Text(setting, 4, text);
                Number(setting, 20, 3);
                break;
            case float[] numbers:
                Bytes(setting, 7, MemoryMarshal.AsBytes<float>(numbers));
                Number(setting, 20, 6);
                break;
            case long[] wholes:
                foreach (var item in wholes)
                {
                    Number(setting, 8, item);
                }

                Number(setting, 20, 7);
                break;
            case string[] texts:
                foreach (var item in texts)
                {
                    Text(setting, 9, item);
                }

                Number(setting, 20, 8);
                break;
            default:
                throw new ArgumentException(value.GetType().Name, nameof(value));
        }

        return setting;
    }

    private static string Value(Stream target, int field, string name, int type, object[] shape)
    {
        var sizes = new MemoryStream();
        foreach (var size in shape)
        {
            var one = new MemoryStream();
            if (size is string word)
            {
                Text(one, 2, word);
            }
            else
            {
                Number(one, 1, Convert.ToInt64(size));
            }

            Part(sizes, 1, one);
        }

        var (tensor, kind, value) = (new MemoryStream(), new MemoryStream(), new MemoryStream());
        Number(tensor, 1, type);
        Part(tensor, 2, sizes);
        Part(kind, 1, tensor);
        Text(value, 1, name);
        Part(value, 2, kind);
        Part(target, field, value);
        return name;
    }

    private static void Part(Stream target, int field, MemoryStream part) => Bytes(target, field, part.GetBuffer().AsSpan(0, (int)part.Length));

    private static void Text(Stream target, int field, string text) => Bytes(target, field, Encoding.UTF8.GetBytes(text));

    private static void Bytes(Stream target, int field, ReadOnlySpan<byte> bytes)
    {
        Short(target, (ulong)(field << 3 | 2));
        Short(target, (ulong)bytes.Length);
        target.Write(bytes);
    }

    private static void Number(Stream target, int field, long value)
    {
        Short(target, (ulong)(field << 3));
        Short(target, (ulong)value);
    }

    private static void Short(Stream target, ulong value)
    {
        for (; value > 127; value >>= 7)
        {
            target.WriteByte((byte)(value | 128));
        }

        target.WriteByte((byte)value);
    }
}
