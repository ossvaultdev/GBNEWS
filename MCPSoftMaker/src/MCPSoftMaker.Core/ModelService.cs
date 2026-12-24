using System.Globalization;
using System.Text;
using MCPSoftMaker.Core.Portable;

namespace MCPSoftMaker.Core;

public sealed record ModelKind(string Name, string Description, bool IsTrained);

public sealed record ModelSize(string Name, string Description, TextGeneratorOptions Options);

/// <param name="Header">The names of the columns.</param>
public sealed record DataSheet(IReadOnlyList<string> Header, IReadOnlyList<IReadOnlyList<string>> Rows);

/// <param name="Content">The .model file.</param>
/// <param name="Try">Answers one text, to evaluate the model.</param>
public sealed record TrainedModel(string Kind, byte[] Content, string Details, Func<string, string> Try);

/// <summary>Creates language models and adds them, with an optional REST server, to the project of the user.</summary>
public sealed class ModelService(DesignService design)
{
    public const string Generation = "Text generation";
    public const string Classification = "Text classification";
    public const string Ollama = "Ollama model";
    private const int MaximumBytes = 50_000_000;

    public static IReadOnlyList<ModelKind> Kinds { get; } =
    [
        new(Generation, "Create a small language model that writes in the style of your texts. It runs in your program, without any package or server.", true),
        new(Classification, "Create a model that sorts texts into categories: spam or not, positive or negative, subject of a message. It runs in your program too.", true),
        new(Ollama, "Use an existing large model (LLM), or a multimodal one (LMM) that also reads pictures. Ollama must be installed where the program runs.", false)
    ];

    public static IReadOnlyList<ModelSize> Sizes { get; } =
    [
        new("Small", "about 100,000 values, quick to try", new TextGeneratorOptions(64, 2, 64)),
        new("Medium", "about 360,000 values, better with 10 minutes or more", new TextGeneratorOptions(96, 3, 96)),
        new("Large", "about 1.3 million values, needs an hour or more", new TextGeneratorOptions(160, 4, 128))
    ];

    // ------------------------------------------------------------- Data

    /// <summary>Reads a text file, or every .txt and .md file of a folder.</summary>
    public static string ReadText(string path)
    {
        string[] files;
        if (Directory.Exists(path))
        {
            files = Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories)
                .Where(f => Path.GetExtension(f).ToLowerInvariant() is ".txt" or ".md").Order(StringComparer.OrdinalIgnoreCase).ToArray();
            if (files.Length == 0) throw new InvalidOperationException("This folder has no .txt or .md file.");
        }
        else
        {
            files = [Existing(path)];
        }
        if (files.Sum(f => new FileInfo(f).Length) > MaximumBytes) throw new InvalidOperationException("Use at most 50 MB of text.");
        var text = string.Join("\n\n", files.Select(ReadFile));
        return !text.Contains('\0') ? text : throw new InvalidOperationException("This is not a text file.");
    }

    /// <summary>Reads a CSV or TSV file whose first line names the columns.</summary>
    public static DataSheet ReadSheet(string path)
    {
        if (new FileInfo(Existing(path)).Length > MaximumBytes) throw new InvalidOperationException("Use a file of 50 MB at most.");
        var text = ReadFile(path);
        var first = text.Split('\n', 2)[0];
        var separator = new[] { ',', ';', '\t' }.MaxBy(c => first.Count(x => x == c));
        var rows = Split(text, separator);
        if (rows.Count < 2 || rows[0].Count < 2)
        {
            throw new InvalidOperationException("Use a CSV file with at least two columns, whose first line gives their names.");
        }
        return new DataSheet(rows[0].Select(h => h.Trim()).ToArray(), rows.Skip(1).Where(r => r.Count == rows[0].Count).ToArray());
    }

    public static IReadOnlyList<LabeledText> Examples(DataSheet sheet, string textColumn, string labelColumn)
    {
        var (text, label) = (Column(textColumn), Column(labelColumn));
        if (text == label) throw new InvalidOperationException("Choose two different columns: the text, and its category.");
        return sheet.Rows.Select(r => new LabeledText(r[text], r[label])).ToArray();

        int Column(string name)
        {
            var index = sheet.Header.ToList().FindIndex(h => h.Equals(name, StringComparison.OrdinalIgnoreCase));
            return index >= 0 ? index : throw new InvalidOperationException($"No column is named \"{name}\". Columns: {string.Join(", ", sheet.Header)}.");
        }
    }

    private static string Existing(string path) =>
        File.Exists(path) ? path : throw new InvalidOperationException($"{(path.Trim().Length > 0 ? path : "The file")} was not found.");

    /// <summary>UTF-8, or the Western encoding of older Windows programs.</summary>
    private static string ReadFile(string path)
    {
        try
        {
            return File.ReadAllText(path, new UTF8Encoding(false, throwOnInvalidBytes: true));
        }
        catch (DecoderFallbackException)
        {
            return File.ReadAllText(path, Encoding.Latin1);
        }
    }

    private static List<List<string>> Split(string text, char separator)
    {
        var (rows, row, field, quoted) = (new List<List<string>>(), new List<string>(), new StringBuilder(), false);
        for (var i = 0; i < text.Length; i++)
        {
            var letter = text[i];
            if (quoted)
            {
                if (letter != '"') field.Append(letter);
                else if (i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                else quoted = false;
            }
            else if (letter == '"' && field.Length == 0) quoted = true;
            else if (letter == separator) EndField();
            else if (letter == '\n') EndRow();
            else if (letter != '\r') field.Append(letter);
        }
        if (field.Length > 0 || row.Count > 0) EndRow();
        return rows;

        void EndField() { row.Add(field.ToString()); field.Clear(); }
        void EndRow()
        {
            EndField();
            if (row.Count > 1 || row[0].Length > 0) rows.Add(row);
            row = [];
        }
    }

    // --------------------------------------------------------- Training

    public static TrainedModel TrainGenerator(
        string text, ModelSize size, TimeSpan duration, IProgress<(double Done, string Text)>? progress, CancellationToken token)
    {
        var trained = TextGeneratorTrainer.Train(text, size.Options with { Duration = duration },
            progress is null ? null : new Relay<TextGeneratorProgress>(p => progress.Report((p.Done, Invariant($"Step {p.Step}: error {p.Loss:0.000}, best {p.Best:0.000}")))), token);
        using var file = new MemoryStream();
        trained.Model.Save(file);
        return new TrainedModel(Generation, file.ToArray(),
            Invariant($"{trained.Model.ParameterCount:N0} values, {trained.Steps} steps on {text.Length:N0} characters. On text kept aside, the next character is right {trained.Accuracy * 100:0} % of the time ({trained.Baseline * 100:0} % when always answering the most frequent one)."),
            prompt => prompt + trained.Model.Generate(prompt, 300));
    }

    public static TrainedModel TrainClassifier(
        IReadOnlyList<LabeledText> examples, IProgress<(double Done, string Text)>? progress, CancellationToken token)
    {
        var trained = TextClassifier.Train(examples, progress: progress is null ? null
            : new Relay<double>(done => progress.Report((done, Invariant($"{done * 100:0} %")))), cancellationToken: token);
        using var file = new MemoryStream();
        trained.Model.Save(file);
        var labels = string.Join(", ", trained.AccuracyByLabel.Select(x => Invariant($"{x.Key} {x.Value * 100:0} %")));
        return new TrainedModel(Classification, file.ToArray(),
            Invariant($"{trained.Learned} examples learned. On {trained.Tested} examples kept aside, {trained.Accuracy * 100:0} % are right ({trained.Baseline * 100:0} % when always answering the most frequent label). By label: {labels}."),
            text => string.Join(Environment.NewLine, trained.Model.Predict(text).Scores.OrderByDescending(s => s.Value).Take(10)
                .Select(s => Invariant($"{s.Key}: {s.Value * 100:0.0} %"))));
    }

    /// <summary>Unlike Progress, reports at once and in order: the receiver decides the thread.</summary>
    private sealed class Relay<T>(Action<T> action) : IProgress<T>
    {
        public void Report(T value) => action(value);
    }

    // ---------------------------------------------------------- Project

    /// <summary>Writes the model into the project as C# code. A model of the same name and kind is replaced.</summary>
    public AiModel Add(SoftProject project, string name, TrainedModel trained, string source) =>
        Save(project, name, trained.Kind, source, trained.Details, trained.Content);

    /// <summary>Adds the C# client of a model run by Ollama.</summary>
    public AiModel AddOllama(SoftProject project, string name, string ollamaModel)
    {
        ollamaModel = ollamaModel.Trim();
        if (ollamaModel.Length is 0 or > 200 || !ollamaModel.All(c => char.IsAsciiLetterOrDigit(c) || "._:/-".Contains(c)))
        {
            throw new InvalidOperationException("Enter the name of an Ollama model, such as llama3.2 or llava:7b.");
        }
        return Save(project, name, Ollama, ollamaModel, $"Runs in Ollama as {ollamaModel}.", null);
    }

    private AiModel Save(SoftProject project, string name, string kind, string source, string details, byte[]? content)
    {
        design.EnsureUnlocked(project.Id);
        name = ModelProject.ClassName(project, name);
        var previous = design.Store.Models(project.Id).FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (previous is not null && previous.Kind != kind)
        {
            throw new InvalidOperationException($"The name \"{name}\" is already used by a model of another kind.");
        }
        var model = previous ?? new AiModel { ProjectId = project.Id, Name = name, Kind = kind };
        (model.Source, model.Details, model.CreatedAt) = (source, details, DateTime.UtcNow);
        ModelProject.WriteModel(project, model, content);
        if (previous is null) design.Store.Add(model);
        else design.Store.Update(model);
        if (ModelProject.HasServer(project)) ModelProject.WriteServer(project, design.Store.Models(project.Id));
        return model;
    }

    /// <summary>Adds a REST server that serves the models of the project, or updates its routes. Returns its folder.</summary>
    public string CreateServer(SoftProject project)
    {
        design.EnsureUnlocked(project.Id);
        return ModelProject.WriteServer(project, design.Store.Models(project.Id));
    }

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
