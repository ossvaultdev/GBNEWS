using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using OmniAI.Core.Localization;

namespace OmniAI.Core.Creation;

public sealed record CreationVersion(int Number, DateTime Date, string Source, string Quality);

/// <summary>The card of a created model: what it is for, what it learned from, its measured quality and how to use it.</summary>
public sealed record CreationCard
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public string Name { get; init; } = string.Empty;

    public string Kind { get; init; } = string.Empty;

    /// <summary>What the user wants it for.</summary>
    public string Purpose { get; init; } = string.Empty;

    public IReadOnlyList<string> Labels { get; init; } = [];

    /// <summary>A text that it can receive.</summary>
    public string Example { get; init; } = string.Empty;

    public IReadOnlyList<CreationVersion> Versions { get; init; } = [];

    /// <summary>For a specialist: the model of Ollama, its role and its examples.</summary>
    public string Engine { get; init; } = string.Empty;

    public string Role { get; init; } = string.Empty;

    public IReadOnlyList<Labeled> Examples { get; init; } = [];

    /// <summary>For a combined model: its drawing.</summary>
    public IReadOnlyList<CombinedBox> Boxes { get; init; } = [];

    public IReadOnlyList<CombinedLink> Links { get; init; } = [];

    [JsonIgnore]
    public int Version => Versions.Count == 0 ? 0 : Versions[^1].Number;

    public string ToJson() => JsonSerializer.Serialize(this, Json);

    public static CreationCard FromJson(string text)
    {
        try
        {
            var card = JsonSerializer.Deserialize<CreationCard>(text, Json);
            if (card is null || card.Labels is null || card.Versions is null || card.Examples is null || card.Boxes is null || card.Links is null)
            {
                throw new JsonException();
            }

            CreationKind.Find(card.Kind);
            CreationStore.CheckName(card.Name);
            return card;
        }
        catch (JsonException)
        {
            throw new InvalidDataException(UiText.T("The card of this model is damaged."));
        }
    }

    /// <summary>The card as a page: anybody who finds the folder of the model knows how to use it.</summary>
    public string Page()
    {
        var kind = CreationKind.Find(Kind);
        var page = new StringBuilder($"# {Name}\n\n");
        if (Purpose.Length > 0)
        {
            page.Append(Purpose).Append("\n\n");
        }

        page.Append("| | |\n| --- | --- |\n");
        Row(UiText.T("Kind"), kind.Title);
        Row(UiText.T("Version"), Version.ToString(CultureInfo.InvariantCulture));
        if (Labels.Count > 0)
        {
            Row(UiText.T("Labels"), string.Join(", ", Labels));
        }

        Row(UiText.T("Receives"), UiText.T(kind.Input));
        Row(UiText.T("Answers"), UiText.T(kind.Output));
        Row(UiText.T("Runs"), Kind switch
        {
            CreationKind.Specialist => UiText.F("with Ollama, on the model {0}", Engine),
            CreationKind.Combined => UiText.T("the models of its drawing, one after another"),
            _ => UiText.T("on this computer, without any network")
        });

        Title(UiText.T("What to know"));
        page.Append(UiText.T(kind.Limits)).Append('\n');
        if (Role.Length > 0)
        {
            Title(UiText.T("Its role"));
            page.Append(Role).Append('\n');
        }

        if (Boxes.Count > 0)
        {
            Title(UiText.T("Its models"));
            page.Append($"| {UiText.T("Box")} | {UiText.T("Asks")} | {UiText.T("Then")} |\n| --- | --- | --- |\n");
            foreach (var box in Boxes)
            {
                var then = Links.Where(l => l.From == box.Name).Select(l => l.When.Length > 0 ? $"{l.To} ({l.When})" : l.To);
                page.Append($"| {Cell(box.Name)} | {Cell(box.Model)} | {Cell(string.Join(", ", then))} |\n");
            }
        }

        Title(UiText.T("Use it from another program"));
        page.Append(UiText.T("Start the server of the CREATION tab, then send the question:"))
            .Append($"\n\n```http\nPOST {CreationStore.UsualAddress}/models/{Uri.EscapeDataString(Name)}\nContent-Type: application/json\n\n")
            .Append($"{{ \"question\": {JsonSerializer.Serialize(Example.Length > 0 ? Example : "…", Json)} }}\n```\n");
        if (kind.ExportsOnnx)
        {
            page.Append('\n').Append(UiText.F("The file {0}.onnx runs in any program that reads the ONNX format.", Name)).Append(' ').Append(Kind switch
            {
                CreationKind.Writer => UiText.T("It receives the places of the letters in the note “omniai.letters” of the file, and gives the score of each possible next letter."),
                CreationKind.Numbers => UiText.T("It receives the values in the order of the note “omniai.inputs” of the file: 1 or 0 for a word, the number otherwise."),
                _ => UiText.T("It receives the 16,384 cells of the text, calculated as in TextFeatures.cs of OmniAI Studio, and gives one value for each name of the note “omniai.names”.")
            }).Append('\n');
        }

        Title(UiText.T("Versions"));
        page.Append($"| {UiText.T("Version")} | {UiText.T("Date")} | {UiText.T("Learned from")} | {UiText.T("Quality")} |\n| --- | --- | --- | --- |\n");
        foreach (var version in Versions.Reverse())
        {
            page.Append($"| {version.Number} | {version.Date:yyyy-MM-dd} | {Cell(version.Source)} | {Cell(version.Quality)} |\n");
        }

        return page.ToString();

        void Title(string text) => page.Append($"\n## {text}\n\n");
        void Row(string name, string value) => page.Append($"| {name} | {Cell(value)} |\n");
        static string Cell(string text) => text.ReplaceLineEndings(" ").Replace("|", "\\|");
    }
}
