using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OmniAI.Core.Creation;
using OmniAI.Core.Domain;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Localization;
using OmniAI.Engines.Creation;

namespace OmniAI.Desktop.ViewModels;

public sealed record CreationChoice(string Name, string Description);

/// <summary>A created model, as the list shows it.</summary>
public sealed record CreationRow(CreationCard Card)
{
    public string Name => Card.Name;

    public string Kind => UiText.F("{0}, version {1}", CreationKind.Find(Card.Kind).Title, Card.Version);

    public string Details => Card.Purpose.Length > 0 ? Card.Purpose : Card.Versions.LastOrDefault()?.Quality ?? string.Empty;
}

/// <summary>Creates a model in five steps: scenario, data, training, evaluation, use.</summary>
public sealed partial class CreationViewModel : ViewModelBase
{
    private const int ScenarioStep = 0, DataStep = 1, TrainStep = 2, EvaluateStep = 3, UseStep = 4;
    private const int LogLines = 200;
    private const long MostImageBytes = 10_000_000;
    private readonly MainViewModel _main;
    private readonly IOllamaClient _ollama;
    private readonly CreationRunner _runner;
    private readonly CreationServer _server;
    private DataTable? _table;
    private TrainedModel? _trained;
    private string _trainedSource = string.Empty;
    private CreationCard? _earlier;
    private CreationCard? _tried;
    private bool _filling;

    public CreationViewModel(MainViewModel main, IOllamaClient ollama, CreationRunner runner, CreationServer server)
    {
        (_main, _ollama, _runner, _server) = (main, ollama, runner, server);
        FillLists();
        ShowServer();
    }

    public MainViewModel Main => _main;

    public CombineViewModel Combine { get; } = new();

    public ObservableCollection<CreationRow> Items { get; } = [];

    public ObservableCollection<string> Columns { get; } = [];

    public ObservableCollection<string> OllamaModels { get; } = [];

    // ---------------------------------------------------------------- Choices

    // Each list is made once for each language: a list that is replaced loses its selection.
    public IReadOnlyList<CreationChoice> Kinds { get; private set; } = [];

    public IReadOnlyList<string> Sizes { get; private set; } = [];

    public IReadOnlyList<string> Efforts { get; private set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsScenario), nameof(IsData), nameof(IsTrain), nameof(IsEvaluate), nameof(IsUse), nameof(CanGoBack), nameof(CanGoOn))]
    private int step;

    [ObservableProperty]
    private int kindIndex;

    [ObservableProperty]
    private int sizeIndex;

    [ObservableProperty]
    private int effortIndex = 1;

    [ObservableProperty]
    private decimal minutes = 2;

    [ObservableProperty]
    private decimal groups = 6;

    [ObservableProperty]
    private string sourcePath = string.Empty;

    [ObservableProperty]
    private ProjectFileItem? selectedDataset;

    [ObservableProperty]
    private string dataSummary = string.Empty;

    [ObservableProperty]
    private string? textColumn;

    [ObservableProperty]
    private string? resultColumn;

    [ObservableProperty]
    private string engine = string.Empty;

    [ObservableProperty]
    private string? selectedOllamaModel;

    [ObservableProperty]
    private string role = string.Empty;

    [ObservableProperty]
    private string roleExamples = string.Empty;

    [ObservableProperty]
    private double progress;

    [ObservableProperty]
    private string trainingLog = string.Empty;

    [ObservableProperty]
    private string result = string.Empty;

    [ObservableProperty]
    private string tryText = string.Empty;

    [ObservableProperty]
    private string tryImagePath = string.Empty;

    [ObservableProperty]
    private string answer = string.Empty;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string purpose = string.Empty;

    [ObservableProperty]
    private string labels = string.Empty;

    [ObservableProperty]
    private string cardPage = string.Empty;

    [ObservableProperty]
    private decimal port = CreationStore.UsualPort;

    [ObservableProperty]
    private string serverDetails = string.Empty;

    /// <summary>The model that waits for the confirmation of its deletion.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasDeletion), nameof(DeletionQuestion))]
    private CreationRow? deletion;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsIdle))]
    private bool isBusy;

    public bool IsIdle => !IsBusy;

    private CreationKind Kind => CreationKind.All[Math.Clamp(KindIndex, 0, CreationKind.All.Count - 1)];

    public bool IsScenario => Step == ScenarioStep;

    public bool IsData => Step == DataStep;

    public bool IsTrain => Step == TrainStep;

    public bool IsEvaluate => Step == EvaluateStep;

    public bool IsUse => Step == UseStep;

    public bool CanGoBack => Step > ScenarioStep;

    public bool CanGoOn => Step < UseStep;

    public bool Learns => Kind.Learns;

    public bool DoesNotLearn => !Kind.Learns;

    public bool IsWriter => Kind.Id == CreationKind.Writer;

    public bool IsGroups => Kind.Id == CreationKind.Groups;

    public bool IsSpecialist => Kind.Id == CreationKind.Specialist;

    public bool IsOnnx => Kind.Id == CreationKind.Onnx;

    public bool IsCombined => Kind.Id == CreationKind.Combined;

    public bool IsTable => Learns && !IsWriter;

    public bool HasTextColumn => IsTable && Kind.Id != CreationKind.Numbers;

    public bool HasResultColumn => IsTable && !IsGroups;

    public bool HasEffort => Kind.Id is CreationKind.Sorter or CreationKind.Numbers;

    public bool HasNoChoice => Kind.Id == CreationKind.Answers;

    public bool AcceptsImage => IsSpecialist || IsCombined;

    public bool IsAgain => _earlier is not null;

    public bool CanChooseSize => _earlier is null;

    public string AgainText => _earlier is { } card
        ? UiText.F("{0} learns again: it keeps what it knows and becomes version {1}.", card.Name, card.Version + 1)
        : string.Empty;

    public bool HasTried => _tried is not null;

    public string TriedText => _tried is { } card ? UiText.F("You are trying {0}, a model of the project.", card.Name) : string.Empty;

    public bool HasItems => Items.Count > 0;

    public bool HasDeletion => Deletion is not null;

    public string DeletionQuestion => Deletion is { } row ? UiText.F("Delete the model {0} and its files?", row.Name) : string.Empty;

    public string TextTitle => Kind.Id == CreationKind.Answers ? UiText.T("Column of the questions") : UiText.T("Column of the texts");

    public string ResultTitle => Kind.Id switch
    {
        CreationKind.Answers => UiText.T("Column of the answers"),
        CreationKind.Numbers => UiText.T("Column of the number to predict"),
        _ => UiText.T("Column of the categories")
    };

    public string DataHint => Kind.Id switch
    {
        CreationKind.Sorter => UiText.T("A CSV file: one column holds the texts, another one their category. Several hundred examples give a useful model."),
        CreationKind.Answers => UiText.T("A CSV file: one column holds the questions, another one their answers. Write several forms of the same question, with the same answer."),
        CreationKind.Numbers => UiText.T("A CSV file: one column holds the number to predict, the others what it depends on. Several hundred rows give a useful model."),
        CreationKind.Groups => UiText.T("A CSV file: one column holds the texts. No category is needed. Several hundred texts give useful groups."),
        _ => UiText.T("A text file, or a folder of .txt and .md files. Use at least 100,000 characters: the model imitates these texts.")
    };

    public string TryHint => Kind.Id switch
    {
        CreationKind.Numbers => UiText.T("Write the values this way: Surface = 80; Rooms = 3"),
        CreationKind.Onnx => UiText.T("Write the numbers this way: 1, 2, 3"),
        CreationKind.Writer => UiText.T("Write the beginning of a text"),
        _ => UiText.T("Write a text or a question")
    };

    public string ServerAction => _server.IsRunning ? UiText.T("STOP THE SERVER") : UiText.T("START THE SERVER");

    private CreationStore Store => _main.SelectedProject is { } project
        ? CreationStore.Of(project)
        : throw new InvalidOperationException(UiText.T("Open or create a project first: the models are saved in it."));

    // ---------------------------------------------------------------- Changes

    partial void OnKindIndexChanged(int value)
    {
        if (value < 0 || _filling)
        {
            // The list is written again in another language.
            return;
        }

        if (_earlier is { } card && card.Kind != Kind.Id)
        {
            _earlier = null;
        }

        Forget();
        SourcePath = DataSummary = TryText = string.Empty;
        SelectedDataset = null;
        Refresh();
    }

    partial void OnSourcePathChanged(string value)
    {
        _table = null;
        Columns.Clear();
        DataSummary = string.Empty;
    }

    partial void OnSelectedDatasetChanged(ProjectFileItem? value)
    {
        if (value is not null)
        {
            SourcePath = value.FullPath;
        }
    }

    partial void OnSelectedOllamaModelChanged(string? value)
    {
        if (value is not null)
        {
            Engine = value;
        }
    }

    /// <summary>What was trained or tried no longer matches the choices.</summary>
    private void Forget()
    {
        (_trained, _tried) = (null, null);
        Result = Answer = TrainingLog = string.Empty;
        Progress = 0;
    }

    /// <summary>Every text calculated here is read again.</summary>
    private void Refresh() => OnPropertyChanged(string.Empty);

    public void ChangeLanguage()
    {
        CardPage = string.Empty;
        var choices = (KindIndex, SizeIndex, EffortIndex);
        _filling = true;
        FillLists();
        ShowServer();
        ReadModels();
        Refresh();
        (KindIndex, SizeIndex, EffortIndex) = choices;
        _filling = false;
        Refresh();
    }

    private void FillLists()
    {
        Kinds = CreationKind.All.Select(kind => new CreationChoice(kind.Title, kind.Explanation)).ToArray();
        Sizes =
        [
            UiText.T("Small: about 110,000 values, quick to try"),
            UiText.T("Medium: about 370,000 values, for 10 minutes or more"),
            UiText.T("Large: about 1.1 million values, for an hour or more")
        ];
        Efforts = [UiText.T("Quick, for a first try"), UiText.T("Usual"), UiText.T("Thorough, three times longer")];
    }

    /// <summary>Another project was opened, or none.</summary>
    public void ChangeProject()
    {
        _server.Stop();
        ShowServer();
        StartAgain();
        ReadModels();
        Refresh();
    }

    private void ReadModels()
    {
        Items.Clear();
        if (_main.SelectedProject is { } project)
        {
            try
            {
                var unreadable = new List<string>();
                foreach (var card in CreationStore.Of(project).List(unreadable))
                {
                    Items.Add(new CreationRow(card));
                }

                if (unreadable.Count > 0)
                {
                    _main.ErrorMessage = UiText.F("These created models cannot be read: {0}", string.Join(", ", unreadable));
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                _main.ErrorMessage = UiText.F("The created models cannot be read: {0}", exception.Message);
            }
        }

        Combine.Offer(Items.Select(item => item.Name));
        OnPropertyChanged(nameof(HasItems));
    }

    // ---------------------------------------------------------------- Steps

    [RelayCommand]
    private void Back() => Step = Step == EvaluateStep && !Learns ? DataStep : Math.Max(ScenarioStep, Step - 1);

    [RelayCommand]
    private Task NextAsync() => _main.RunAsync(UiText.T("The data cannot be used"), async () =>
    {
        if (Step == DataStep && (Learns || IsOnnx))
        {
            await ReadDataAsync();
        }

        if (Step == DataStep && IsCombined)
        {
            _ = new CombinedModel(Combine.Boxes, Combine.Links);
        }

        // These models have nothing to learn.
        Step = Step == DataStep && !Learns ? EvaluateStep : Math.Min(UseStep, Step + 1);
    });

    [RelayCommand]
    private Task CheckDataAsync() => _main.RunAsync(UiText.T("The data cannot be used"), ReadDataAsync);

    private async Task ReadDataAsync()
    {
        var path = MainViewModel.CleanPath(SourcePath);
        if (path.Length == 0)
        {
            throw new InvalidOperationException(UiText.T("Choose a file first."));
        }

        if (IsOnnx)
        {
            var about = await _runner.Onnx.DescribeAsync(path);
            DataSummary = UiText.F("Receives: {0}", string.Join("; ", about.Inputs.Select(Describe))) + "\n"
                + UiText.F("Gives: {0}", string.Join("; ", about.Outputs.Select(Describe)))
                + (about.ReadsText ? "\n" + UiText.T("Made by OmniAI Studio: it can be asked with a text.") : string.Empty);
            return;
        }

        if (IsWriter)
        {
            var text = await Task.Run(() => DataTable.ReadText(path));
            DataSummary = UiText.F(
                "{0} characters. Beginning: {1}", text.Length.ToString("N0", UiText.Culture), text.Length > 300 ? text[..300] + "…" : text);
            return;
        }

        if (_table is null)
        {
            var table = await Task.Run(() => DataTable.Read(path));
            Columns.Clear();
            foreach (var column in table.Header)
            {
                Columns.Add(column);
            }

            _table = table;
            GuessColumns(table);
        }

        DataSummary = UiText.F("{0} rows, {1} columns: {2}", _table.Rows.Count, _table.Header.Count, string.Join(", ", _table.Header.Take(12)));
        if (Kind.Id == CreationKind.Sorter)
        {
            var found = _table.Pairs(TextColumn ?? string.Empty, ResultColumn ?? string.Empty).CountBy(e => e.Label.Trim()).OrderByDescending(c => c.Value).ToArray();
            DataSummary += "\n" + UiText.F(
                "{0} categories: {1}", found.Length, string.Join(", ", found.Take(12).Select(c => $"{c.Key} ({c.Value})")) + (found.Length > 12 ? "…" : string.Empty));
        }
    }

    private static string Describe(OnnxValue value) =>
        $"{value.Name} ({value.Type}{(value.Shape.Count > 0 ? " " + string.Join(" × ", value.Shape.Select(size => size > 0 ? size.ToString() : "?")) : string.Empty)})";

    /// <summary>The text is the longest column. The result is the last column of numbers, or the one with the fewest different words.</summary>
    private void GuessColumns(DataTable table)
    {
        var rows = table.Rows.Take(500).ToArray();
        var columns = Enumerable.Range(0, table.Header.Count).ToArray();
        var text = columns.MaxBy(c => rows.Sum(r => (long)r[c].Length));
        var others = columns.Where(c => c != text).DefaultIfEmpty(text).ToArray();
        int? result = Kind.Id switch
        {
            CreationKind.Answers => Named("answer", "réponse", "reponse") ?? others[^1],
            CreationKind.Numbers => columns.Cast<int?>().LastOrDefault(c => rows.Count(r => NumberModel.Number(r[c!.Value]) is not null) > rows.Length / 2),
            _ => others.MinBy(c => rows.Select(r => r[c]).Distinct().Count() is var count and > 1 ? count : int.MaxValue)
        };
        if (Kind.Id == CreationKind.Answers)
        {
            text = Named("question") ?? columns.First(c => c != result || columns.Length == 1);
        }

        TextColumn = table.Header[text];
        ResultColumn = table.Header[result ?? columns[^1]];

        int? Named(params string[] words) =>
            columns.Cast<int?>().FirstOrDefault(c => words.Any(w => table.Header[c!.Value].Contains(w, StringComparison.OrdinalIgnoreCase)));
    }

    // ---------------------------------------------------------------- Training

    [RelayCommand(IncludeCancelCommand = true)]
    private Task TrainAsync(CancellationToken cancellationToken) => WorkAsync(UiText.T("The training failed"), async () =>
    {
        await ReadDataAsync();
        Forget();
        Refresh();
        _main.StatusMessage = IsWriter
            ? UiText.T("Training on this computer. STOP keeps the best model found so far.")
            : UiText.T("Training on this computer.");
        var log = new Queue<string>();
        var steps = new Progress<TrainingStep>(value =>
        {
            Progress = value.Done * 100;
            log.Enqueue(value.Text);
            if (log.Count > LogLines)
            {
                log.Dequeue();
            }

            TrainingLog = string.Join('\n', log.Reverse());
        });
        var (path, table, text, wanted) = (MainViewModel.CleanPath(SourcePath), _table, TextColumn ?? string.Empty, ResultColumn ?? string.Empty);
        var (kind, size, time, effort, count) = (Kind.Id, WriterSize.All[SizeIndex], TimeSpan.FromMinutes((double)Minutes), EffortIndex, (int)Groups);
        var earlier = _earlier is { } card ? Store.Load(card) : null;
        var trained = await Task.Run(
            () => kind switch
            {
                CreationKind.Writer => TextWriterModel.Train(DataTable.ReadText(path), size, time, steps, cancellationToken, earlier as TextWriterModel),
                CreationKind.Sorter => TextSorterModel.Train(table!.Pairs(text, wanted), effort switch { 0 => 5, 1 => 15, _ => 45 }, steps, cancellationToken, earlier as TextSorterModel),
                CreationKind.Answers => AnswerModel.Train(table!.Pairs(text, wanted), earlier as AnswerModel),
                CreationKind.Numbers => NumberModel.Train(table!, wanted, effort switch { 0 => 100, 1 => 300, _ => 900 }, steps, cancellationToken, earlier as NumberModel),
                _ => GroupModel.Train(table!.Rows.Select(row => row[table.Place(text)]), count, steps, cancellationToken, earlier as GroupModel)
            },
            CancellationToken.None);
        (_trained, _trainedSource) = (trained, Path.GetFileName(Path.TrimEndingDirectorySeparator(path)));
        (Result, TryText) = (trained.Quality, trained.Example);
        _main.StatusMessage = UiText.T("The model is trained. Try it, then add it to the project.");
        Step = EvaluateStep;
    }, cancellationToken);

    // ---------------------------------------------------------------- Evaluation

    [RelayCommand(IncludeCancelCommand = true)]
    private Task TryAsync(CancellationToken cancellationToken) => WorkAsync(UiText.T("The model did not answer"), async () =>
    {
        Answer = string.Empty;
        _main.StatusMessage = UiText.T("The model is answering…");
        var image = await ReadImageAsync(cancellationToken);
        var steps = new List<string>();
        var boxes = new Lines(steps);
        var question = TryText;
        string found;
        if (_tried is { } card)
        {
            found = await _runner.AskAsync(Store, card, question, image, true, boxes, cancellationToken);
        }
        else if (Learns)
        {
            var trained = _trained ?? throw new InvalidOperationException(UiText.T("Train the model first."));
            found = question.Trim().Length > 0
                ? await Task.Run(() => trained.Model.Explain(question), cancellationToken)
                : throw new InvalidDataException(UiText.T("Write a question first."));
        }
        else if (IsOnnx)
        {
            found = await _runner.Onnx.AskAsync(MainViewModel.CleanPath(SourcePath), question, cancellationToken);
        }
        else
        {
            found = await _runner.AskAsync(Store, Draft(), question, image, true, boxes, cancellationToken);
        }

        Answer = steps.Count > 0 ? $"{found}\n\n{UiText.T("The way of the answer:")}\n{string.Join('\n', steps)}" : found;
        _main.StatusMessage = UiText.T("The model has answered.");
    }, cancellationToken);

    private async Task<byte[]?> ReadImageAsync(CancellationToken cancellationToken)
    {
        var path = MainViewModel.CleanPath(TryImagePath);
        if (path.Length == 0 || (_tried is null && !AcceptsImage))
        {
            return null;
        }

        return new FileInfo(path) is { Exists: true, Length: <= MostImageBytes }
            ? await File.ReadAllBytesAsync(path, cancellationToken)
            : throw new InvalidDataException(UiText.T("Choose an existing image of at most 10 MB."));
    }

    // ---------------------------------------------------------------- Ollama

    [RelayCommand]
    private Task ListOllamaAsync() => _main.RunAsync(UiText.T("Ollama does not answer. Start it in the chat tab"), async () =>
    {
        var found = await _ollama.GetModelsAsync();
        OllamaModels.Clear();
        foreach (var model in found)
        {
            OllamaModels.Add(model.Name);
        }

        if (Engine.Length == 0 && OllamaModels.Count > 0)
        {
            SelectedOllamaModel = OllamaModels[0];
        }

        _main.StatusMessage = found.Count > 0
            ? UiText.F("{0} model(s) installed in Ollama.", found.Count)
            : UiText.T("Ollama has no model yet: download one with OPEN THE CATALOG…");
    });

    /// <summary>The specialist becomes a model of Ollama, that the chat and every program can use.</summary>
    [RelayCommand(IncludeCancelCommand = true)]
    private Task AddToOllamaAsync(CancellationToken cancellationToken) => WorkAsync(UiText.T("Ollama did not create the model"), async () =>
    {
        var card = Draft();
        CreationStore.CheckName(card.Name);
        if (card.Engine.Length == 0)
        {
            throw new InvalidOperationException(UiText.T("Choose the model of Ollama first."));
        }

        var ollamaName = card.Name.ToLowerInvariant();
        if (!ollamaName.All(char.IsAscii))
        {
            throw new InvalidOperationException(UiText.T("Ollama only accepts a name without accents."));
        }

        await _ollama.CreateSpecialistAsync(ollamaName, card.Engine, card.Role, CreationRunner.Messages(card.Examples), cancellationToken);
        await _main.RefreshOllamaModelsCommand.ExecuteAsync(null);
        _main.StatusMessage = UiText.F("{0} is now a model of Ollama: choose it in the chat tab.", ollamaName);
    }, cancellationToken);

    /// <summary>Each line: question | answer.</summary>
    private Labeled[] ReadExamples() => RoleExamples.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
        .Select(line => line.Split('|', 2, StringSplitOptions.TrimEntries) is [{ Length: > 0 } question, { Length: > 0 } reply]
            ? new Labeled(question, reply)
            : throw new InvalidDataException(UiText.T("Write one example on each line: question | answer"))).ToArray();

    // ---------------------------------------------------------------- Use

    /// <summary>The model as it is written in the five steps.</summary>
    private CreationCard Draft() => new()
    {
        Name = Name.Trim(),
        Kind = Kind.Id,
        Purpose = Purpose.Trim(),
        Labels = Labels.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries),
        Example = TryText.Trim(),
        Engine = IsSpecialist ? Engine.Trim() : string.Empty,
        Role = IsSpecialist ? Role.Trim() : string.Empty,
        Examples = IsSpecialist ? ReadExamples() : [],
        Boxes = IsCombined ? [.. Combine.Boxes] : [],
        Links = IsCombined ? [.. Combine.Links] : []
    };

    [RelayCommand]
    private Task SaveAsync() => WorkAsync(UiText.T("The model cannot be added"), async () =>
    {
        var (store, draft) = (Store, Draft());
        if (IsOnnx)
        {
            await ReadDataAsync();
        }

        var (path, description) = (MainViewModel.CleanPath(SourcePath), DataSummary.ReplaceLineEndings(" "));
        var card = await Task.Run(() => draft.Kind switch
        {
            CreationKind.Specialist => store.SaveSpecialist(draft),
            CreationKind.Onnx => store.SaveOnnx(draft, path, description),
            CreationKind.Combined => store.SaveCombined(draft),
            _ => store.Save(draft, _trained ?? throw new InvalidOperationException(UiText.T("Train the model first.")), _trainedSource)
        });
        _earlier = null;
        ReadModels();
        Refresh();
        CardPage = card.Page();
        _main.StatusMessage = UiText.F("{0}, version {1}, is in the project.", card.Name, card.Version);
    });

    [RelayCommand]
    private void ShowCard(CreationRow row) => CardPage = row.Card.Page();

    [RelayCommand]
    private void TryModel(CreationRow row)
    {
        KindIndex = PlaceOf(row.Card);
        Forget();
        _tried = row.Card;
        (TryText, Result, Step) = (row.Card.Example, row.Card.Versions.LastOrDefault()?.Quality ?? string.Empty, EvaluateStep);
        Refresh();
    }

    /// <summary>The five steps open on this model, to train it again or change it.</summary>
    [RelayCommand]
    private void ChangeModel(CreationRow row)
    {
        var card = row.Card;
        KindIndex = PlaceOf(card);
        Forget();
        (Name, Purpose, Labels) = (card.Name, card.Purpose, string.Join(", ", card.Labels));
        if (IsSpecialist)
        {
            (Engine, Role, RoleExamples) = (card.Engine, card.Role, string.Join('\n', card.Examples.Select(e => $"{e.Text} | {e.Label}")));
        }

        if (IsCombined)
        {
            Combine.Load(card.Boxes, card.Links);
        }

        _earlier = Learns ? card : null;
        TryText = card.Example;
        Step = DataStep;
        Refresh();
    }

    private static int PlaceOf(CreationCard card) => CreationKind.All.Select(kind => kind.Id).ToList().IndexOf(card.Kind);

    [RelayCommand]
    private void AskDeletion(CreationRow row) => Deletion = row;

    [RelayCommand]
    private void KeepModel() => Deletion = null;

    [RelayCommand]
    private Task DeleteModelAsync() => _main.RunAsync(UiText.T("The model cannot be deleted"), () =>
    {
        if (Deletion is { } row)
        {
            Deletion = null;
            Store.Delete(row.Name);
            CardPage = string.Empty;
            _tried = _tried?.Name == row.Name ? null : _tried;
            _earlier = _earlier?.Name == row.Name ? null : _earlier;
            ReadModels();
            Refresh();
            _main.StatusMessage = UiText.F("The model {0} is deleted.", row.Name);
        }

        return Task.CompletedTask;
    });

    [RelayCommand]
    private void NewModel()
    {
        StartAgain();
        Refresh();
    }

    private void StartAgain()
    {
        _earlier = null;
        Deletion = null;
        Combine.Clear();
        Forget();
        SourcePath = DataSummary = Name = Purpose = Labels = Engine = Role = RoleExamples = CardPage = TryText = TryImagePath = string.Empty;
        SelectedDataset = null;
        SelectedOllamaModel = null;
        Step = ScenarioStep;
    }

    [RelayCommand]
    private Task ToggleServerAsync() => _main.RunAsync(UiText.T("The server cannot start"), () =>
    {
        if (_server.IsRunning)
        {
            _server.Stop();
        }
        else
        {
            _server.Start(Store, (int)Port);
        }

        ShowServer();
        return Task.CompletedTask;
    });

    private void ShowServer()
    {
        ServerDetails = _server.IsRunning
            ? UiText.F("The server answers on {0}/models, for the programs of this computer only.", _server.Address)
            : UiText.T("The server is stopped.");
        OnPropertyChanged(nameof(ServerAction));
    }

    private async Task WorkAsync(string failure, Func<Task> work, CancellationToken cancellationToken = default)
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        await _main.RunAsync(failure, work, cancellationToken);
        IsBusy = false;
    }

    private sealed class Lines(List<string> lines) : IProgress<(string Box, string Answer)>
    {
        public void Report((string Box, string Answer) value)
        {
            // The last box repeats the answer shown above.
            if (value.Box != CombinedModel.Answer)
            {
                lines.Add($"{value.Box}: {value.Answer.ReplaceLineEndings(" ")}");
            }
        }
    }
}
