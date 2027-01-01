using System.Text;
using System.Text.Json;
using GBNews_PRJ1.Ai;
using GBNews_PRJ1.Data;
using GBNews_PRJ1.Tables;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OmniAI.Core;
using OmniAI.Core.Creation;
using static GBNews_PRJ1.Localization.UiText;

namespace GBNews_PRJ1.Pages.Workspace;

/// <summary>Imports files as tables, and prepares the tables for a training.</summary>
[RequestSizeLimit(MostBytes)]
[RequestFormLimits(MultipartBodyLengthLimit = MostBytes)]
public class DatasetsModel(ApplicationDbContext db, UserManager<ApplicationUser> users, AiJobs jobs) : WorkspacePageModel(db, users)
{
    private const long MostBytes = 200_000_000;
    private const long MostTextBytes = 50_000_000;

    /// <summary>What a field holds, to know whether it can teach something.</summary>
    public sealed record Profile(string Field, string Type, int Filled, int Different, string Details);

    public sealed record DataSetView(int Id, string Name, int Rows, IReadOnlyList<Profile> Fields);

    public IReadOnlyList<DataSetView> Items { get; private set; } = [];
    public IReadOnlyDictionary<string, IReadOnlyList<string>> TableFields { get; private set; } = new Dictionary<string, IReadOnlyList<string>>();

    private IQueryable<DprmTransformationDataSet> DataSets() => Db.DprmTransformationDataSets.Where(x => x.WorkspaceId == WorkspaceId);

    public async Task<IActionResult> OnGetAsync()
    {
        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();
        var tables = (await DataSets().AsNoTracking().OrderBy(x => x.Id).ToListAsync()).Select(x => (x.Id, Table: WorkTable.FromStorage(x.Name, x.Content))).ToArray();
        Items = tables.Select(x => new DataSetView(x.Id, x.Table.Name, x.Table.Rows.Count, x.Table.Columns.Select(column => Describe(x.Table, column)).ToArray())).ToArray();
        TableFields = tables.ToDictionary(x => $"{x.Id}", x => x.Table.Columns);
        Job = jobs.Find(Users.GetUserId(User)!);
        return Page();
    }

    public static Profile Describe(WorkTable table, string field)
    {
        var texts = table.Rows.Select(row => WorkTable.Text(row, field)).Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
        var numbers = texts.Select(x => TableFunctions.TryNumber(x, out var number) ? number : (double?)null).OfType<double>().ToArray();
        var different = texts.Distinct(StringComparer.Ordinal).Count();
        if (texts.Length == 0) return new Profile(field, T("empty"), 0, 0, string.Empty);
        if (numbers.Length == texts.Length)
        {
            return new Profile(field, T("number"), texts.Length, different, F("from {0} to {1}, average {2}", numbers.Min().ToString("0.###"), numbers.Max().ToString("0.###"), numbers.Average().ToString("0.###")));
        }
        var frequent = texts.CountBy(x => x).OrderByDescending(x => x.Value).Take(3).Select(x => $"{(x.Key.Length > 30 ? x.Key[..30] + "…" : x.Key)} ({x.Value})");
        return new Profile(field, different <= Math.Max(2, texts.Length / 5) ? T("category") : T("text"), texts.Length, different, string.Join(", ", frequent));
    }

    /// <param name="texts">For the .txt and .md files: "file", "lines" or "chunks" for each row.</param>
    public Task<IActionResult> OnPostImportAsync(List<IFormFile> files, string texts, int size, int overlap, bool unique, CancellationToken token) => DoAsync(async () =>
    {
        if (files.Count == 0) throw new TableException(T("Choose at least one file."));
        var tables = new List<WorkTable>();
        WorkTable? written = null;
        foreach (var file in files)
        {
            var name = Path.GetFileName(file.FileName);
            if (!PortableFile.IsSimpleName(name)) throw new TableException(T("The name of a file is not valid."));
            var title = Path.GetFileNameWithoutExtension(name);
            switch (Path.GetExtension(name).ToLowerInvariant())
            {
                case ".csv" or ".tsv":
                    tables.Add(await ReadCsvAsync(file, title, token));
                    break;
                case ".json" or ".xml":
                    var found = TableExtractor.FromContent(await ReadAsync(file, token));
                    if (found.Count == 0) throw new TableException(F("{0} holds no table that can be read.", name));
                    foreach (var table in found) table.Name = found.Count == 1 ? title : $"{title} / {table.Name}";
                    tables.AddRange(found);
                    break;
                case ".jsonl":
                    var lines = (await ReadAsync(file, token)).Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                    var read = TableExtractor.FromContent($"[{string.Join(',', lines)}]");
                    if (read.Count == 0) throw new TableException(F("{0} holds no table that can be read.", name));
                    foreach (var table in read) table.Name = read.Count == 1 ? title : $"{title} / {table.Name}";
                    tables.AddRange(read);
                    break;
                case ".txt" or ".md":
                    if (written is null)
                    {
                        written = new WorkTable { Name = files.Count == 1 ? title : "TEXTS" };
                        written.AddColumn("FILE");
                        written.AddColumn("TEXT");
                        tables.Add(written);
                    }
                    var text = await ReadAsync(file, token);
                    foreach (var line in texts == "lines" ? text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries) : [text.Trim()])
                    {
                        written.Rows.Add(new Dictionary<string, JsonElement>(StringComparer.Ordinal)
                        {
                            ["FILE"] = JsonSerializer.SerializeToElement(name), ["TEXT"] = JsonSerializer.SerializeToElement(line)
                        });
                    }
                    break;
                default:
                    throw new TableException(F("{0}: use CSV, TSV, JSON, JSONL, XML, TXT or MD files.", name));
            }
        }
        if (written is not null && texts == "chunks") tables[tables.IndexOf(written)] = TableAi.Chunk(written, "TEXT", size, overlap);

        var removed = unique ? tables.Sum(TableFunctions.RemoveDuplicates) : 0;
        foreach (var table in tables)
        {
            if (table.Rows.Count > TableFunctions.RowLimit) throw new TableException(F("The result exceeds the limit of {0} rows.", TableFunctions.RowLimit));
            Add(table);
        }
        Tell(F("Imported: {0} table(s), {1} rows.", tables.Count, tables.Sum(x => x.Rows.Count)) + (removed > 0 ? " " + F("Duplicate rows removed: {0}.", removed) : string.Empty));
    });

    private static async Task<WorkTable> ReadCsvAsync(IFormFile file, string title, CancellationToken token)
    {
        // The reader of OmniAI Studio finds the separator and the encoding by itself.
        var path = Path.GetTempFileName();
        try
        {
            await using (var output = System.IO.File.Create(path)) await file.CopyToAsync(output, token);
            var read = DataTable.Read(path);
            var header = read.Header.Select((name, index) => name.Length == 0 ? $"FIELD_{index + 1}" : name.Length > TableFunctions.NameLimit ? name[..TableFunctions.NameLimit] : name).ToArray();
            var table = new WorkTable { Name = title };
            foreach (var name in header) table.AddColumn(name);
            foreach (var row in read.Rows)
            {
                table.Rows.Add(header.Zip(row).ToDictionary(x => x.First, x => TableAi.Cell(x.Second), StringComparer.Ordinal));
            }
            return table;
        }
        finally
        {
            System.IO.File.Delete(path);
        }
    }

    private static async Task<string> ReadAsync(IFormFile file, CancellationToken token)
    {
        if (file.Length > MostTextBytes) throw new TableException(F("{0} is too large: 50 MB at most.", file.FileName));
        using var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8);
        return await reader.ReadToEndAsync(token);
    }

    /// <summary>Prepares a table: split, chunks or empty cells.</summary>
    public Task<IActionResult> OnPostPrepareAsync(int table, string action, string? field, string? name, int validation, int test, int size, int overlap, string? method, string? value) => DoAsync(async () =>
    {
        var dataSet = await DataSets().FirstOrDefaultAsync(x => x.Id == table) ?? throw new TableException(T("Choose a table."));
        var data = WorkTable.FromStorage(dataSet.Name, dataSet.Content);
        switch (action)
        {
            case "split":
                TableAi.Split(data, name ?? string.Empty, validation, test);
                Store(dataSet, data);
                Tell(F("The table {0} is split: the new field says which rows learn, check and test.", data.Name));
                break;
            case "chunk":
                var chunks = TableAi.Chunk(data, field ?? string.Empty, size, overlap);
                chunks.Name = Shorten(data.Name + "_CHUNKS");
                Add(chunks);
                Tell(F("New table: {0} ({1} rows).", chunks.Name, chunks.Rows.Count));
                break;
            case "fill":
                var count = TableAi.FillEmpty(data, field ?? string.Empty, method ?? string.Empty, value);
                Store(dataSet, data);
                Tell(F("Empty cells filled: {0}.", count));
                break;
            default:
                throw new TableException(T("Choose a function in the list."));
        }
    });

    private static string Shorten(string name) => name.Length > TableFunctions.NameLimit ? name[^TableFunctions.NameLimit..] : name;

    private void Add(WorkTable table)
    {
        table.Name = Shorten(table.Name);
        var dataSet = new DprmTransformationDataSet { WorkspaceId = WorkspaceId };
        Store(dataSet, table);
        Db.DprmTransformationDataSets.Add(dataSet);
    }

    private static void Store(DprmTransformationDataSet dataSet, WorkTable table)
    {
        dataSet.Name = table.Name;
        dataSet.Content = table.ToStorage();
        dataSet.CreatedAt = DateTime.UtcNow;
    }

    private async Task<IActionResult> DoAsync(Func<Task> action)
    {
        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();
        try
        {
            await action();
            Workspace!.TablesModified = true;
            Workspace.TransformationCompleted = false;
            await Db.SaveChangesAsync();
        }
        catch (Exception exception) when (AiJobs.IsExpected(exception) && exception is not DbUpdateException)
        {
            Tell(exception.Message, isError: true);
        }
        return RedirectToPage(new { workspaceId = WorkspaceId });
    }
}
