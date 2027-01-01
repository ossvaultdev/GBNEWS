using OmniAI.Core.Domain;
using OmniAI.Core.Localization;

namespace OmniAI.Core.Creation;

/// <summary>The created models of a project: one folder for each, with its card, its model and its ONNX file.</summary>
public sealed class CreationStore(string folder)
{
    public const int UsualPort = 5090;
    public const int KeptVersions = 100;
    private const string CardFile = "card.json", PageFile = "README.md";
    private static readonly string[] Reserved = ["CON", "PRN", "AUX", "NUL", .. Enumerable.Range(0, 10).SelectMany(i => new[] { $"COM{i}", $"LPT{i}" })];

    public static string UsualAddress => $"http://127.0.0.1:{UsualPort}";

    public string Folder => folder;

    public static CreationStore Of(WorkspaceProject project) =>
        new(Path.Combine(Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(project.DataLake.OutputsPath))!, "created_models"));

    /// <summary>The name is a folder, a word between braces and an address: letters, digits and "_" only.</summary>
    public static void CheckName(string? name)
    {
        if (name is not { Length: > 0 and <= 60 } || !char.IsLetter(name[0]) || !name.All(c => char.IsLetterOrDigit(c) || c == '_')
            || Reserved.Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidDataException(UiText.T("Give the model a name of letters and digits, without spaces, such as MessageSorter."));
        }
    }

    /// <param name="unreadable">Receives the names of the folders whose card cannot be read.</param>
    public IReadOnlyList<CreationCard> List(ICollection<string>? unreadable = null)
    {
        if (!Directory.Exists(folder))
        {
            return [];
        }

        var cards = new List<CreationCard>();
        foreach (var path in Directory.EnumerateDirectories(folder).Order(StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                if (File.Exists(Path.Combine(path, CardFile)))
                {
                    cards.Add(Read(path));
                }
            }
            catch (Exception exception) when (exception is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                unreadable?.Add(Path.GetFileName(path));
            }
        }

        return cards;
    }

    public CreationCard Find(string name)
    {
        CheckName(name);
        var path = Path.Combine(folder, name);
        return File.Exists(Path.Combine(path, CardFile))
            ? Read(path)
            : throw new KeyNotFoundException(UiText.F("There is no model {0} in this project.", name));
    }

    private static CreationCard Read(string path)
    {
        var card = CreationCard.FromJson(File.ReadAllText(Path.Combine(path, CardFile)));
        return card.Name.Equals(Path.GetFileName(path), StringComparison.OrdinalIgnoreCase)
            ? card
            : throw new InvalidDataException(UiText.T("The card of this model is damaged."));
    }

    public CreatedModel Load(CreationCard card) => CreatedModel.FromBytes(File.ReadAllBytes(ModelPath(card.Name)));

    public string ModelPath(string name) => Path.Combine(folder, name, name + ".model");

    public string OnnxPath(string name) => Path.Combine(folder, name, name + ".onnx");

    /// <summary>Adds a trained model, or a new version of it.</summary>
    public CreationCard Save(CreationCard card, TrainedModel trained, string source)
    {
        card = card with { Kind = trained.Model.Kind, Example = trained.Example };
        CheckKind(card);
        var content = trained.Model.ToBytes();
        var onnx = CreationKind.Find(card.Kind).ExportsOnnx ? OnnxExport.Write(trained.Model, card.Name) : null;
        return Write(card, source, trained.Quality, () =>
        {
            Replace(ModelPath(card.Name), content);
            if (onnx is not null)
            {
                Replace(OnnxPath(card.Name), onnx);
            }
        });
    }

    public CreationCard SaveSpecialist(CreationCard card)
    {
        card = card with { Kind = CreationKind.Specialist };
        CheckKind(card);
        return card.Engine.Trim().Length > 0
            ? Write(card, card.Engine, UiText.F("{0} example(s) to imitate", card.Examples.Count), null)
            : throw new InvalidDataException(UiText.T("Choose the model of Ollama first."));
    }

    public CreationCard SaveOnnx(CreationCard card, string path, string description)
    {
        card = card with { Kind = CreationKind.Onnx };
        CheckKind(card);
        return Write(card, Path.GetFileName(path), description, () =>
        {
            var target = OnnxPath(card.Name);
            if (Path.GetFullPath(path).Equals(Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            File.Copy(path, target + ".new", overwrite: true);
            File.Move(target + ".new", target, overwrite: true);

            // A large model keeps its weights in a second file, whose name is written in the first one.
            foreach (var extra in new[] { path + ".data", path + "_data" }.Where(File.Exists))
            {
                File.Copy(extra, Path.Combine(folder, card.Name, Path.GetFileName(extra)), overwrite: true);
            }
        });
    }

    public CreationCard SaveCombined(CreationCard card)
    {
        card = card with { Kind = CreationKind.Combined };
        CheckKind(card);
        CheckDrawing(card);
        return Write(card, string.Join(", ", card.Boxes.Where(b => b.Kind == CombinedModel.Model).Select(b => b.Model).Distinct()), string.Empty, null);
    }

    /// <summary>The models exist, and none of them asks this one again.</summary>
    private void CheckDrawing(CreationCard card)
    {
        _ = new CombinedModel(card.Boxes, card.Links);
        foreach (var model in card.Boxes.Where(b => b.Kind == CombinedModel.Model).Select(b => b.Model).Distinct())
        {
            Visit(model, []);
        }

        void Visit(string name, HashSet<string> seen)
        {
            if (name.Equals(card.Name, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(UiText.F("{0} would ask itself: remove it from the drawing.", card.Name));
            }

            if (!seen.Add(name.ToUpperInvariant()))
            {
                return;
            }

            foreach (var box in Find(name).Boxes.Where(b => b.Kind == CombinedModel.Model))
            {
                Visit(box.Model, seen);
            }
        }
    }

    /// <summary>Deletes the files of the model. A file that the user added to its folder stays.</summary>
    public void Delete(string name)
    {
        var card = Find(name);
        if (List().FirstOrDefault(c => c.Boxes.Any(b => b.Model.Equals(card.Name, StringComparison.OrdinalIgnoreCase))) is { } user)
        {
            throw new InvalidOperationException(UiText.F("{0} is used by the combined model {1}. Delete that one first.", card.Name, user.Name));
        }

        var own = Path.Combine(folder, card.Name);
        foreach (var file in new[] { ModelPath(card.Name), OnnxPath(card.Name), Path.Combine(own, PageFile), Path.Combine(own, CardFile) }
            .Concat(card.Kind == CreationKind.Onnx ? Directory.GetFiles(own, "*data") : []))
        {
            File.Delete(file);
        }

        if (!Directory.EnumerateFileSystemEntries(own).Any())
        {
            Directory.Delete(own);
        }
    }

    /// <summary>
    /// The folder of an existing model whose name matches ignoring case, or null. Names are meant to be
    /// unique ignoring case; relying on the file system would miss a clash on Linux and macOS, where it
    /// is case-sensitive.
    /// </summary>
    private string? ExistingFolder(string name) =>
        Directory.Exists(folder)
            ? Directory.EnumerateDirectories(folder).FirstOrDefault(path =>
                Path.GetFileName(path).Equals(name, StringComparison.OrdinalIgnoreCase)
                && File.Exists(Path.Combine(path, CardFile)))
            : null;

    private void CheckKind(CreationCard card)
    {
        CheckName(card.Name);
        if (ExistingFolder(card.Name) is { } existing && Read(existing).Kind != card.Kind)
        {
            throw new InvalidDataException(UiText.F("A model of another kind is already named {0}. Choose another name.", card.Name));
        }
    }

    private CreationCard Write(CreationCard card, string source, string quality, Action? files)
    {
        var path = Path.Combine(folder, card.Name);
        IReadOnlyList<CreationVersion> before = [];
        if (File.Exists(Path.Combine(path, CardFile)))
        {
            // The folder keeps the name that it already has.
            var known = Find(card.Name);
            (card, before) = (card with { Name = known.Name }, known.Versions);
        }

        Directory.CreateDirectory(path);
        files?.Invoke();
        var version = new CreationVersion(before.Count == 0 ? 1 : before[^1].Number + 1, DateTime.Now, source, quality);
        card = card with { Versions = [.. before.TakeLast(KeptVersions - 1), version] };
        Replace(Path.Combine(path, CardFile), System.Text.Encoding.UTF8.GetBytes(card.ToJson()));
        Replace(Path.Combine(path, PageFile), System.Text.Encoding.UTF8.GetBytes(card.Page()));
        return card;
    }

    // An interrupted writing never damages the previous version.
    private static void Replace(string path, byte[] content)
    {
        File.WriteAllBytes(path + ".new", content);
        File.Move(path + ".new", path, overwrite: true);
    }
}
