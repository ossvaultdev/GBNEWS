using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using OmniAI.Core.Localization;

namespace OmniAI.Core.Creation;

/// <summary>A model that learned from the files of the user. It is saved as JSON, without any other program.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(TextWriterModel), CreationKind.Writer)]
[JsonDerivedType(typeof(TextSorterModel), CreationKind.Sorter)]
[JsonDerivedType(typeof(AnswerModel), CreationKind.Answers)]
[JsonDerivedType(typeof(NumberModel), CreationKind.Numbers)]
[JsonDerivedType(typeof(GroupModel), CreationKind.Groups)]
public abstract class CreatedModel
{
    private static readonly JsonSerializerOptions Options = new() { Converters = { new FloatsConverter() }, MaxDepth = 32 };

    [JsonIgnore]
    public abstract string Kind { get; }

    /// <summary>The short answer, for a program or for the next model.</summary>
    public abstract string Ask(string text);

    /// <summary>The answer with its details, for a person.</summary>
    public virtual string Explain(string text) => Ask(text);

    /// <summary>Refuses a file whose content does not hold together.</summary>
    public abstract void Check();

    public byte[] ToBytes() => JsonSerializer.SerializeToUtf8Bytes(this, Options);

    public static CreatedModel FromBytes(byte[] content)
    {
        try
        {
            var model = JsonSerializer.Deserialize<CreatedModel>(content, Options) ?? throw Damaged();
            model.Check();
            return model;
        }
        catch (Exception exception) when (exception is JsonException or NotSupportedException or FormatException or NullReferenceException or ArgumentException)
        {
            throw Damaged();
        }
    }

    protected static InvalidDataException Damaged() => new(UiText.T("This model file is damaged."));

    internal static string Percent(double share) => (share * 100).ToString("0", UiText.Culture);

    internal static string FirstWords(string text, int most) =>
        text.ReplaceLineEndings(" ").Trim() is var line && line.Length > most ? line[..most] : line;

    /// <summary>Long lists of numbers are written as one block: smaller and much faster than text.</summary>
    private sealed class FloatsConverter : JsonConverter<float[]>
    {
        public override float[] Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
        {
            var bytes = reader.GetBytesFromBase64();
            var values = MemoryMarshal.Cast<byte, float>(bytes).ToArray();
            return values.All(float.IsFinite) ? values : throw new JsonException();
        }

        public override void Write(Utf8JsonWriter writer, float[] value, JsonSerializerOptions options) =>
            writer.WriteBase64StringValue(MemoryMarshal.AsBytes<float>(value));
    }
}

/// <param name="Quality">What was measured on examples that the model did not learn.</param>
/// <param name="Score">The same measure as one number, better when it is higher.</param>
/// <param name="Example">Something to ask it.</param>
public sealed record TrainedModel(CreatedModel Model, string Quality, double Score, string Example);

public sealed record Labeled(string Text, string Label);
