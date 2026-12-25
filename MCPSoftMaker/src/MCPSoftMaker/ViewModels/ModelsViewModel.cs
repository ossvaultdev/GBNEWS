using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCPSoftMaker.Core;
using MCPSoftMaker.Languages;
using MCPSoftMaker.Core.Portable;

namespace MCPSoftMaker.ViewModels;

/// <summary>Creates a language model in five steps: scenario, data, train, evaluate, use.</summary>
public sealed partial class ModelsViewModel : ObservableObject
{
    private const int ScenarioStep = 0, DataStep = 1, TrainStep = 2, EvaluateStep = 3, UseStep = 4;
    private readonly ModelService _models;
    private readonly Func<Func<CancellationToken, Task>, Task> _work;
    private DataSheet? _sheet;
    private TrainedModel? _trained;
    private string _trainedSource = "";
    private OllamaChat? _chat;

    public ModelsViewModel(WorkspaceViewModel workspace, ModelService models, Func<Func<CancellationToken, Task>, Task> work)
    {
        (Workspace, _models, _work) = (workspace, models, work);
        (Kind, Size, Minutes) = (Kinds[0], Sizes[0], MinuteChoices[1]);
    }

    public WorkspaceViewModel Workspace { get; }
    public IReadOnlyList<ModelKind> Kinds => ModelService.Kinds;
    public IReadOnlyList<ModelSize> Sizes => ModelService.Sizes;
    public IReadOnlyList<int> MinuteChoices { get; } = [1, 2, 5, 10, 30, 60];
    public ObservableCollection<AiModel> Items { get; } = [];
    public ObservableCollection<string> Columns { get; } = [];
    public ObservableCollection<string> OllamaModels { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsScenario), nameof(IsData), nameof(IsTrain), nameof(IsEvaluate), nameof(IsUse), nameof(CanGoBack), nameof(CanGoOn))]
    public partial int Step { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsGeneration), nameof(IsClassification), nameof(IsOllama), nameof(IsTrained), nameof(DataHint))]
    public partial ModelKind Kind { get; set; }

    [ObservableProperty] public partial string Name { get; set; } = "";
    [ObservableProperty] public partial string SourcePath { get; set; } = "";
    [ObservableProperty] public partial string DataSummary { get; set; } = "";
    [ObservableProperty] public partial string? TextColumn { get; set; }
    [ObservableProperty] public partial string? LabelColumn { get; set; }
    [ObservableProperty] public partial ModelSize Size { get; set; }
    [ObservableProperty] public partial int Minutes { get; set; }
    [ObservableProperty] public partial double Progress { get; set; }
    [ObservableProperty] public partial string TrainingLog { get; set; } = "";
    [ObservableProperty] public partial string Result { get; set; } = "No model yet. Train one first.";
    [ObservableProperty] public partial string OllamaModel { get; set; } = "";
    [ObservableProperty] public partial string? SelectedOllamaModel { get; set; }
    [ObservableProperty] public partial string TryText { get; set; } = "";
    [ObservableProperty] public partial string ImagePath { get; set; } = "";
    [ObservableProperty] public partial string Answer { get; set; } = "";
    [ObservableProperty] public partial string Code { get; set; } = "";
    [ObservableProperty] public partial string Message { get; set; } = "";

    public bool IsScenario => Step == ScenarioStep;
    public bool IsData => Step == DataStep;
    public bool IsTrain => Step == TrainStep;
    public bool IsEvaluate => Step == EvaluateStep;
    public bool IsUse => Step == UseStep;
    public bool CanGoBack => Step > ScenarioStep;
    public bool CanGoOn => Step < UseStep;
    public bool IsGeneration => Kind.Name == ModelService.Generation;
    public bool IsClassification => Kind.Name == ModelService.Classification;
    public bool IsOllama => Kind.Name == ModelService.Ollama;
    public bool IsTrained => Kind.IsTrained;
    public string DataHint => IsClassification
        ? "A CSV file: one column holds the texts, another one their category. Several hundred examples give a useful model."
        : "A text file, or a folder of .txt and .md files. Use at least 100,000 characters: the model imitates these texts.";

    partial void OnStepChanged(int value) => Message = "";

    partial void OnKindChanged(ModelKind value)
    {
        Forget();
        SourcePath = DataSummary = Answer = TrainingLog = "";
        Progress = 0;
        Result = value.IsTrained ? "No model yet. Train one first." : "Ask a question to check that the model answers.";
    }

    partial void OnSourcePathChanged(string value)
    {
        _sheet = null;
        Columns.Clear();
        DataSummary = "";
    }

    partial void OnSelectedOllamaModelChanged(string? value)
    {
        if (value is not null) OllamaModel = value;
    }

    partial void OnOllamaModelChanged(string value) => Forget();

    /// <summary>Called when the workspace is read again.</summary>
    public void Load(IReadOnlyList<AiModel> models, AiModel? selected)
    {
        Items.Clear();
        foreach (var model in models) Items.Add(model);
        if (selected is null) return;
        ShowCode(selected);
        Step = UseStep;
    }

    [RelayCommand]
    private void Back() => Step = Step == EvaluateStep && IsOllama ? DataStep : Math.Max(ScenarioStep, Step - 1);

    [RelayCommand]
    private void Next()
    {
        if (Step == DataStep && IsTrained && !CheckData()) return;
        // An existing model has nothing to learn.
        Step = Step == DataStep && IsOllama ? EvaluateStep : Math.Min(UseStep, Step + 1);
    }

    [RelayCommand]
    private void Check() => CheckData();

    /// <summary>Reads the data and shows what was found.</summary>
    private bool CheckData()
    {
        try
        {
            if (IsClassification)
            {
                _sheet ??= ModelService.ReadSheet(SourcePath);
                if (Columns.Count == 0)
                {
                    foreach (var column in _sheet.Header) Columns.Add(column);
                    (TextColumn, LabelColumn) = GuessColumns(_sheet);
                }
                var examples = ModelService.Examples(_sheet, TextColumn ?? "", LabelColumn ?? "");
                var labels = examples.CountBy(e => e.Label.Trim()).OrderByDescending(x => x.Value).ToArray();
                DataSummary = $"{examples.Count} examples, {labels.Length} categories: " +
                              string.Join(", ", labels.Take(12).Select(l => $"{l.Key} ({l.Value})")) + (labels.Length > 12 ? "..." : "");
            }
            else
            {
                var text = ModelService.ReadText(SourcePath);
                DataSummary = $"{text.Length:N0} characters. Beginning: {(text.Length > 300 ? text[..300] + "..." : text)}";
            }
            Message = "";
            return true;
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            Message = Failures.Explain(exception);
            return false;
        }
    }

    /// <summary>The category is the column with the fewest different values, the text the one with the longest.</summary>
    private static (string Text, string Label) GuessColumns(DataSheet sheet)
    {
        var columns = Enumerable.Range(0, sheet.Header.Count).ToArray();
        var rows = sheet.Rows.Take(500).ToArray();
        var text = columns.MaxBy(c => rows.Sum(r => (long)r[c].Length));
        var label = columns.Where(c => c != text).MinBy(c => rows.Select(r => r[c]).Distinct().Count() is var count && count > 1 ? count : int.MaxValue);
        return (sheet.Header[text], sheet.Header[label]);
    }

    [RelayCommand]
    private Task TrainAsync() => WorkAsync(async token =>
    {
        if (!CheckData()) return;
        Forget();
        (Progress, TrainingLog, Answer) = (0, "", "");
        Workspace.Status = "Training on this computer. STOP keeps the best text generation model found so far.";
        var progress = new Progress<(double Done, string Text)>(p =>
        {
            Progress = p.Done * 100;
            TrainingLog = $"{Translator.T(p.Text)}{Environment.NewLine}{TrainingLog}";
        });
        var (path, size, minutes, sheet, text, label) = (SourcePath, Size, Minutes, _sheet, TextColumn ?? "", LabelColumn ?? "");
        var trained = await Task.Run(() => IsGeneration
            ? ModelService.TrainGenerator(ModelService.ReadText(path), size, TimeSpan.FromMinutes(minutes), progress, token)
            : ModelService.TrainClassifier(ModelService.Examples(sheet!, text, label), progress, token));
        (_trained, _trainedSource) = (trained, path);
        Result = trained.Details;
        Workspace.Status = "The model is trained. Try it, then add it to the project.";
        Step = EvaluateStep;
    });

    [RelayCommand]
    private Task TryAsync() => WorkAsync(async token =>
    {
        if (IsOllama)
        {
            _chat ??= new OllamaChat(OllamaModel.Trim());
            Workspace.Status = $"{_chat.Model} is answering...";
            Answer = await _chat.AskAsync(TryText, ImagePath.Trim().Length > 0 ? ImagePath.Trim() : null, token);
        }
        else
        {
            var trained = _trained ?? throw new InvalidOperationException("Train the model first.");
            var text = TryText;
            Answer = await Task.Run(() => trained.Try(text), token);
        }
        Workspace.Status = "The model has answered.";
    });

    [RelayCommand]
    private Task ListOllamaAsync() => WorkAsync(async token =>
    {
        var found = await OllamaChat.ListModelsAsync(cancellationToken: token);
        OllamaModels.Clear();
        foreach (var model in found) OllamaModels.Add(model);
        Workspace.Status = found.Count > 0 ? $"{found.Count} models are installed in Ollama." : "Ollama has no model yet. Enter a name, then click INSTALL.";
    });

    [RelayCommand]
    private Task InstallOllamaAsync() => WorkAsync(async token =>
    {
        var model = OllamaModel.Trim();
        if (model.Length == 0) throw new InvalidOperationException("Enter the name of the model first, such as llama3.2.");
        Workspace.Status = $"Ollama is downloading {model}. This can take several minutes.";
        await OllamaChat.InstallModelAsync(model, cancellationToken: token);
        Workspace.Status = $"{model} is installed in Ollama.";
    });

    [RelayCommand]
    private void AddToProject() => Explain(() =>
    {
        var model = IsOllama
            ? _models.AddOllama(Workspace.Project, Name, OllamaModel)
            : _models.Add(Workspace.Project, Name, _trained ?? throw new InvalidOperationException("Train the model first."), _trainedSource);
        Workspace.Select(model, null);
        Workspace.Status = $"{model.Name} is in the project, in src/{Workspace.Project.Code}.Models.";
    });

    [RelayCommand]
    private void CreateServer() => Explain(() =>
    {
        _models.CreateServer(Workspace.Project);
        Workspace.Status = $"The REST server is in src/{Workspace.Project.Code}.Api. Start it with: dotnet run --project src/{Workspace.Project.Code}.Api";
        if (Items.LastOrDefault() is { } model) ShowCode(model);
    });

    private void ShowCode(AiModel model)
    {
        var project = Workspace.Project;
        var call = ModelProject.Usage(project, model);
        Code = (model.Kind == ModelService.Ollama
                   ? $"using var chat = {call[..call.IndexOf(".AskAsync", StringComparison.Ordinal)]};\nvar answer = await chat.AskAsync(\"question\");"
                   : $"var answer = {call};")
               + (ModelProject.HasServer(project) ? $"\n\nPOST http://127.0.0.1:5080{ModelProject.Route(model)}" : "")
               + (model.Details.Length > 0 ? $"\n\n// {model.Details}" : "");
    }

    private void Forget()
    {
        _trained = null;
        _chat?.Dispose();
        _chat = null;
    }

    private void Explain(Action action)
    {
        try
        {
            Message = "";
            action();
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            Message = Failures.Explain(exception);
        }
    }

    /// <summary>The work belongs to the workspace, whose STOP button and closing end it.</summary>
    private Task WorkAsync(Func<CancellationToken, Task> action) => Workspace.IsBusy ? Task.CompletedTask : _work(async token =>
    {
        try
        {
            Message = "";
            await action(token);
        }
        catch (Exception exception) when (Failures.IsExpected(exception) || exception is ArgumentException)
        {
            Message = Failures.Explain(exception);
            Workspace.Status = "The model did not work. Read the message above.";
        }
    });
}
