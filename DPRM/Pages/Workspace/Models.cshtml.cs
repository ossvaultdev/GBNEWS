using GBNews_PRJ1.Ai;
using GBNews_PRJ1.Data;
using GBNews_PRJ1.Tables;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OmniAI.Core;
using OmniAI.Core.Catalog;
using OmniAI.Core.Creation;
using static GBNews_PRJ1.Localization.UiText;

namespace GBNews_PRJ1.Pages.Workspace;

/// <summary>The AI models of the user: created from the tables, added from files, or downloaded for Ollama.</summary>
[RequestSizeLimit(MostBytes)]
[RequestFormLimits(MultipartBodyLengthLimit = MostBytes)]
public class ModelsModel(ApplicationDbContext db, UserManager<ApplicationUser> users, AiWorkshop workshop, AiJobs jobs)
    : WorkspacePageModel(db, users)
{
    private const long MostBytes = 2_000_000_000;
    private const int MostExamples = 20;

    /// <summary>The kinds that learn from a table. OmniAI Studio also creates text writers and combined models.</summary>
    public static readonly string[] Kinds = [CreationKind.Numbers, CreationKind.Sorter, CreationKind.Groups, CreationKind.Answers];

    public static IReadOnlyList<CatalogModel> Catalog { get; } = ModelCatalog.Files.Where(x => x.Family == "llm").ToArray();

    public IReadOnlyList<CreationCard> Cards { get; private set; } = [];
    public List<string> Unreadable { get; } = [];
    public IReadOnlyDictionary<string, IReadOnlyList<string>> TableFields { get; private set; } = new Dictionary<string, IReadOnlyList<string>>();
    public IReadOnlyList<(int Id, string Name)> Tables { get; private set; } = [];
    public AiServer? Server { get; private set; }

    private string UserId => Users.GetUserId(User)!;

    public async Task<IActionResult> OnGetAsync()
    {
        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();
        Cards = workshop.Store(UserId).List(Unreadable);
        var tables = (await DataSets().AsNoTracking().OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, x.Name, WorkTable.FromStorage(x.Name, x.Content).Columns)).ToArray();
        Tables = tables.Select(x => (x.Id, x.Name)).ToArray();
        TableFields = tables.ToDictionary(x => $"{x.Id}", x => x.Columns);
        Server = workshop.Server(UserId);
        Job = jobs.Find(UserId);
        return Page();
    }

    private IQueryable<DprmTransformationDataSet> DataSets() => Db.DprmTransformationDataSets.Where(x => x.WorkspaceId == WorkspaceId);

    /// <summary>The progress of the work, asked by the page each second.</summary>
    public IActionResult OnGetJob() => new JsonResult(jobs.Find(UserId) is { } job ? new { job.State, job.Step, job.Progress } : new { State = AiJob.Done, Step = "", Progress = 1d });

    /// <summary>The language models that can answer now.</summary>
    public async Task<IActionResult> OnGetEnginesAsync(CancellationToken token)
    {
        var engines = await workshop.EnginesAsync(UserId, token);
        var server = workshop.Server(UserId) is { } known ? new Uri(known.Address).Host : string.Empty;
        return new JsonResult(new { engines.Ollama, engines.OllamaModels, engines.ServerModels, engines.Problem, Server = server });
    }

    public IActionResult OnPostStop(string? from)
    {
        jobs.Stop(UserId);
        return Back(from);
    }

    public IActionResult OnPostClose(string? from)
    {
        jobs.Close(UserId);
        return Back(from);
    }

    private RedirectToPageResult Back(string? from) => RedirectToPage(
        from is "/Workspace/Transformation" or "/Workspace/Datasets" ? from : "/Workspace/Models", new { workspaceId = WorkspaceId });

    /// <summary>Creates a model that learns from a table, or improves it when the name is known.</summary>
    public Task<IActionResult> OnPostTrainAsync(int table, string kind, string? name, string? purpose, string? text, string? label, int effort, int groups, bool keep) => DoAsync(async () =>
    {
        if (!Kinds.Contains(kind)) throw new TableException(T("Choose a kind of model."));
        name = ValidName(name);
        var dataSet = await DataSets().AsNoTracking().FirstOrDefaultAsync(x => x.Id == table) ?? throw new TableException(T("Choose a table."));
        var data = TableAi.ToTraining(WorkTable.FromStorage(dataSet.Name, dataSet.Content));
        var store = workshop.Store(UserId);
        var previous = keep && store.List().FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) is { } known ? store.Load(known) : null;
        jobs.Start(UserId, F("Training of {0}", name), WorkspaceId, (job, token) =>
        {
            var steps = new Steps(job);
            var trained = kind switch
            {
                CreationKind.Numbers => NumberModel.Train(data, label ?? "", effort switch { 0 => 100, 1 => 300, _ => 900 }, steps, token, previous as NumberModel),
                CreationKind.Sorter => TextSorterModel.Train(data.Pairs(text ?? "", label ?? ""), effort switch { 0 => 5, 1 => 15, _ => 45 }, steps, token, previous as TextSorterModel),
                CreationKind.Answers => AnswerModel.Train(data.Pairs(text ?? "", label ?? ""), previous as AnswerModel),
                _ => GroupModel.Train(data.Rows.Select(row => row[data.Place(text ?? "")]), groups, steps, token, previous as GroupModel)
            };
            store.Save(new CreationCard { Name = name, Purpose = purpose?.Trim() ?? string.Empty }, trained, dataSet.Name);
            return Task.FromResult(F("{0} is ready. {1}", name, trained.Quality));
        });
    });

    private sealed class Steps(AiJob job) : IProgress<TrainingStep>
    {
        public void Report(TrainingStep value) => (job.Progress, job.Step) = (value.Done, value.Text);
    }

    /// <summary>Gives a role and examples to a language model.</summary>
    public Task<IActionResult> OnPostSpecialistAsync(string? name, string? engine, string? role, int table, string? text, string? label, int examples) => DoAsync(async () =>
    {
        if (string.IsNullOrWhiteSpace(role)) throw new TableException(T("Write the role of the specialist."));
        IReadOnlyList<Labeled> chosen = [];
        if (examples is < 0 or > MostExamples) throw new TableException(F("Use from 0 to {0} examples.", MostExamples));
        if (examples > 0)
        {
            var dataSet = await DataSets().AsNoTracking().FirstOrDefaultAsync(x => x.Id == table) ?? throw new TableException(T("Choose a table."));
            chosen = TableAi.ToTraining(WorkTable.FromStorage(dataSet.Name, dataSet.Content)).Pairs(text ?? "", label ?? "")
                .Where(x => x.Text.Trim().Length > 0 && x.Label.Trim().Length > 0).Take(examples).ToArray();
        }
        var card = workshop.Store(UserId).SaveSpecialist(new CreationCard { Name = ValidName(name), Engine = engine ?? string.Empty, Role = role.Trim(), Examples = chosen });
        Tell(F("{0} is ready. {1}", card.Name, card.Versions[^1].Quality));
    });

    /// <summary>Downloads the ticked models of the catalog, or a name of the Ollama library.</summary>
    public Task<IActionResult> OnPostInstallAsync(string[] files, string? library) => DoAsync(() =>
    {
        var chosen = Catalog.Where(x => files.Contains(x.FileName)).ToArray();
        if (chosen.Length == 0 && string.IsNullOrWhiteSpace(library)) throw new TableException(T("Tick at least one model."));
        // Read now: the request is over when the work goes on.
        var userId = UserId;
        jobs.Start(userId, T("Download of the models"), WorkspaceId, (job, token) => workshop.InstallAsync(userId, chosen, library, job, token));
        return Task.CompletedTask;
    });

    public Task<IActionResult> OnPostDownloadAsync(string? address, string? sha256, string? name) => DoAsync(() =>
    {
        name = ValidName(name);
        if (!Uri.TryCreate(address?.Trim(), UriKind.Absolute, out var source) || source.Scheme is not ("http" or "https"))
        {
            throw new TableException(T("Only absolute HTTP(S) URLs are allowed."));
        }
        var userId = UserId;
        jobs.Start(userId, F("Download of {0}", name), WorkspaceId, (job, token) => workshop.DownloadAsync(userId, source, sha256, name, job, token));
        return Task.CompletedTask;
    });

    /// <summary>Adds a file of the user: .onnx (with its second file of weights), .model or .gguf.</summary>
    public Task<IActionResult> OnPostUploadAsync(List<IFormFile> files, string? name, CancellationToken token) => DoAsync(async () =>
    {
        name = ValidName(name);
        var names = files.Select(x => Path.GetFileName(x.FileName)).ToArray();
        if (names.Any(x => !PortableFile.IsSimpleName(x))) throw new TableException(T("The name of a file is not valid."));
        var main = names.FirstOrDefault(x => Path.GetExtension(x).ToLowerInvariant() is ".onnx" or ".model" or ".gguf") ?? throw new TableException(T("Choose a .onnx, .gguf or .model file."));
        var folder = workshop.NewTemporaryFolder(UserId);
        try
        {
            foreach (var (file, simple) in files.Zip(names))
            {
                await using var output = System.IO.File.Create(Path.Combine(folder, simple));
                await file.CopyToAsync(output, token);
            }
            Tell(await workshop.AddFileAsync(UserId, Path.Combine(folder, main), name, token));
        }
        finally
        {
            AiWorkshop.DeleteFolder(folder);
        }
    });

    public Task<IActionResult> OnPostDeleteAsync(string? name) => DoAsync(() =>
    {
        workshop.Store(UserId).Delete(name ?? string.Empty);
        Tell(F("Model deleted: {0}", name));
        return Task.CompletedTask;
    });

    /// <summary>The model as a file: for OmniAI Studio, or for any program that reads ONNX.</summary>
    public IActionResult OnGetFile(string? name, string? format)
    {
        try
        {
            var store = workshop.Store(UserId);
            var card = store.Find(name ?? string.Empty);
            var path = format == "onnx" ? store.OnnxPath(card.Name) : store.ModelPath(card.Name);
            return System.IO.File.Exists(path) ? PhysicalFile(Path.GetFullPath(path), "application/octet-stream", Path.GetFileName(path)) : NotFound();
        }
        catch (Exception exception) when (exception is InvalidDataException or KeyNotFoundException)
        {
            return NotFound();
        }
    }

    public Task<IActionResult> OnPostStartOllamaAsync(CancellationToken token) => DoAsync(async () =>
    {
        await workshop.StartOllamaAsync(token);
        Tell(T("Ollama is running."));
    });

    public Task<IActionResult> OnPostServerAsync(string? address, string? key) => DoAsync(() =>
    {
        workshop.SaveServer(UserId, address, key);
        Tell(string.IsNullOrWhiteSpace(address) ? T("The other server is removed.") : T("The other server is saved."));
        return Task.CompletedTask;
    });

    private async Task<IActionResult> DoAsync(Func<Task> action)
    {
        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();
        try
        {
            await action();
        }
        catch (Exception exception) when (AiJobs.IsExpected(exception))
        {
            Tell(AiJobs.Explain(exception), isError: true);
        }
        return RedirectToPage(new { workspaceId = WorkspaceId });
    }

    private static string ValidName(string? name)
    {
        CreationStore.CheckName(name?.Trim());
        return name!.Trim();
    }
}
