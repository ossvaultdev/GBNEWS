using GBNews_PRJ1.Ai;
using GBNews_PRJ1.Data;
using GBNews_PRJ1.Tables;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static GBNews_PRJ1.Localization.UiText;

namespace GBNews_PRJ1.Pages.Workspace;

/// <summary>
/// Works on a copy of the acquired tables. The acquisition stays unchanged, and VALIDATION opens Exploitation.
/// </summary>
public class TransformationModel(
    ApplicationDbContext db, UserManager<ApplicationUser> users, AiWorkshop workshop, AiJobs jobs, IServiceScopeFactory scopes)
    : WorkspacePageModel(db, users)
{
    public sealed record TableTab(int Id, long Version, WorkTable Table);

    public List<TableTab> Tabs { get; private set; } = [];
    public int ActiveTableId { get; private set; }

    /// <summary>True when an acquisition is newer than the tables that the user has changed.</summary>
    public bool HasNewAcquisition { get; private set; }

    /// <summary>The models of the user, for the assistant.</summary>
    public IReadOnlyList<OmniAI.Core.Creation.CreationCard> Models { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int? table)
    {
        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();

        await SynchronizeAsync();
        var dataSets = await DataSets().AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        Tabs = dataSets.Select(x => new TableTab(x.Id, x.CreatedAt.Ticks, WorkTable.FromStorage(x.Name, x.Content))).ToList();
        ActiveTableId = Tabs.Any(x => x.Id == table) ? table!.Value : Tabs.FirstOrDefault()?.Id ?? 0;
        var userId = Users.GetUserId(User)!;
        Models = workshop.Store(userId).List();
        Job = jobs.Find(userId);
        return Page();
    }

    /// <summary>Deletes what is ticked: the table, or some of its fields and rows.</summary>
    public Task<IActionResult> OnPostTransformAsync(int table, long version, bool deleteTable, string[] fields, int[] rows) =>
        ChangeAsync(table, version, async (dataSet, data) =>
        {
            if (deleteTable)
            {
                Db.DprmTransformationDataSets.Remove(dataSet);
                Tell(F("Table deleted: {0}", data.Name));
                return;
            }
            if (fields.Length + rows.Length == 0)
            {
                throw new TableException(T("Tick a table, fields or rows to delete first."));
            }
            TableFunctions.DeleteRows(data, rows);
            TableFunctions.DeleteFields(data, fields);
            await StoreAsync(dataSet, data);
            Tell(F("Deleted: {0} field(s), {1} row(s).", fields.Length, rows.Length));
        });

    public Task<IActionResult> OnPostRenameTableAsync(int table, long version, string? name) =>
        ChangeAsync(table, version, async (dataSet, data) =>
        {
            data.Name = ValidName(name);
            await StoreAsync(dataSet, data);
            Tell(F("Table renamed: {0}", data.Name));
        });

    public Task<IActionResult> OnPostRenameFieldAsync(int table, long version, string field, string? name) =>
        ChangeAsync(table, version, async (dataSet, data) =>
        {
            TableFunctions.RenameField(data, field, name);
            await StoreAsync(dataSet, data);
            Tell(F("Field renamed: {0}", name));
        });

    public Task<IActionResult> OnPostFieldFunctionAsync(
        int table, long version, string field, string function, string? operand, string? replacement, string? newField) =>
        ChangeAsync(table, version, async (dataSet, data) =>
        {
            TableFunctions.Calculate(data, field, function, operand, replacement, newField);
            await StoreAsync(dataSet, data);
            Tell(F("Function applied to the field {0}.", field));
        });

    public Task<IActionResult> OnPostTableFunctionAsync(
        int table, long version, string function, string? field, string? condition, string? value,
        string? aggregate, string? valueField, int otherTable, string? otherField, string? name) =>
        ChangeAsync(table, version, async (dataSet, data) =>
        {
            var before = data.Rows.Count;
            switch (function)
            {
                case "filter":
                    TableFunctions.Filter(data, field ?? "", condition ?? "", value);
                    await StoreAsync(dataSet, data);
                    Tell(F("Rows kept: {0} of {1}.", data.Rows.Count, before));
                    break;
                case "sort-ascending" or "sort-descending":
                    TableFunctions.Sort(data, field ?? "", function == "sort-descending");
                    await StoreAsync(dataSet, data);
                    Tell(F("Table sorted by {0}.", field));
                    break;
                case "duplicates":
                    var removed = TableFunctions.RemoveDuplicates(data);
                    await StoreAsync(dataSet, data);
                    Tell(F("Duplicate rows removed: {0}.", removed));
                    break;
                case "aggregate":
                    var grouped = TableFunctions.Aggregate(data, field ?? "", aggregate ?? "", valueField);
                    await AddTableAsync(grouped, name, "_AGGREGATE");
                    break;
                case "join-inner" or "join-left":
                    var other = await DataSets().AsNoTracking().FirstOrDefaultAsync(x => x.Id == otherTable)
                        ?? throw new TableException(T("Choose the second table."));
                    var joined = TableFunctions.Join(data, WorkTable.FromStorage(other.Name, other.Content),
                        field ?? "", otherField ?? "", function == "join-left");
                    await AddTableAsync(joined, name, "_CROSS");
                    break;
                case "duplicate":
                    await AddTableAsync(data, name, "_COPY");
                    break;
                default:
                    throw new TableException(T("Choose a function in the list."));
            }
        });

    /// <summary>Starts the models on the rows of a table. The page follows the work, which can take minutes.</summary>
    public async Task<IActionResult> OnPostApplyModelAsync(
        int table, long version, string[] models, string[] modelFields, string? instruction, string? newField,
        bool replace, bool asNumber, bool vote, bool trial, int rows)
    {
        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();
        try
        {
            var dataSet = await DataSets().AsNoTracking().FirstOrDefaultAsync(x => x.Id == table);
            if (dataSet is null || dataSet.CreatedAt.Ticks != version)
            {
                throw new TableException(T("This table has changed since the page was opened. Try again."));
            }
            if (rows < 0) throw new TableException(T("Enter a valid number."));
            var (userId, workspaceId) = (Users.GetUserId(User)!, WorkspaceId);
            var request = new AiRequest(
                models.Distinct().ToArray(), modelFields, instruction ?? string.Empty, newField ?? string.Empty, replace, asNumber, vote, trial ? 5 : rows);
            var title = F("{0} on the table {1}", string.Join(", ", request.Models.Select(TableAi.ShortName)), dataSet.Name);
            jobs.Start(userId, title, workspaceId, async (job, token) =>
            {
                var data = WorkTable.FromStorage(dataSet.Name, dataSet.Content);
                var columns = await TableAi.CalculateAsync(workshop, userId, data, request, job, token);
                var failures = columns.Failures == 0 ? string.Empty : " " + F("{0} row(s) without an answer. The first one: {1}", columns.Failures, columns.Problem);
                if (trial)
                {
                    var shown = request.Fields.Where(data.HasColumn).DefaultIfEmpty(data.Columns[0]).Take(3).ToArray();
                    job.Preview = new AiPreview([.. shown, .. columns.Names.Select(x => "→ " + x)], Enumerable.Range(0, columns.Rows)
                        .Select(row => (IReadOnlyList<string>)[.. shown.Select(x => WorkTable.Text(data.Rows[row], x)), .. columns.Values.Select(x => x[row].ToString())]).ToArray());
                    return T("Trial: the table was not changed. Open the assistant again to treat every row.") + failures;
                }

                TableAi.Write(data, columns);
                await using var scope = scopes.CreateAsyncScope();
                var database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var target = await database.DprmTransformationDataSets.FirstOrDefaultAsync(x => x.Id == table && x.WorkspaceId == workspaceId, token);
                var workspace = await database.DprmWorkspaces.FirstOrDefaultAsync(x => x.Id == workspaceId, token)
                    ?? throw new TableException(T("This workspace no longer exists."));
                var moved = target is null || target.CreatedAt.Ticks != version;
                if (moved)
                {
                    // The table changed while the models worked: their result goes beside it, and nothing is lost.
                    target = new DprmTransformationDataSet { WorkspaceId = workspaceId };
                    var name = data.Name + "_AI";
                    data.Name = name.Length > TableFunctions.NameLimit ? name[^TableFunctions.NameLimit..] : name;
                    database.DprmTransformationDataSets.Add(target);
                }
                await StoreAsync(target!, data);
                workspace.TablesModified = true;
                workspace.TransformationCompleted = false;
                await database.SaveChangesAsync(token);
                return F("Fields written: {0} ({1} rows).", string.Join(", ", columns.Names), columns.Rows)
                    + (moved ? " " + F("The table had changed: the result is in the table {0}.", data.Name) : string.Empty) + failures;
            });
        }
        catch (TableException exception)
        {
            Tell(exception.Message, isError: true);
        }
        return RedirectToPage(new { workspaceId = WorkspaceId, table });
    }

    /// <summary>Replaces every table by those of the last acquisition.</summary>
    public async Task<IActionResult> OnPostReloadAsync()
    {
        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();
        await LoadAcquisitionAsync(replace: true);
        Tell(T("The tables of the last acquisition are loaded."));
        return RedirectToPage(new { workspaceId = WorkspaceId });
    }

    /// <summary>Accepts the tables and opens Exploitation.</summary>
    public async Task<IActionResult> OnPostValidateAsync()
    {
        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();
        if (!await DataSets().AnyAsync())
        {
            Tell(T("There is no table to validate."), isError: true);
            return RedirectToPage(new { workspaceId = WorkspaceId });
        }
        Workspace!.TransformationCompleted = true;
        await Db.SaveChangesAsync();
        return RedirectToPage("/Workspace/Exploitation", new { workspaceId = WorkspaceId });
    }

    private IQueryable<DprmTransformationDataSet> DataSets() =>
        Db.DprmTransformationDataSets.Where(x => x.WorkspaceId == WorkspaceId);

    private async Task<IActionResult> ChangeAsync(
        int table, long version, Func<DprmTransformationDataSet, WorkTable, Task> change)
    {
        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();
        var dataSet = await DataSets().FirstOrDefaultAsync(x => x.Id == table);
        _nextTable = table;
        try
        {
            // The ticked rows are known by their position: the page must show the last state of the table.
            if (dataSet is null || dataSet.CreatedAt.Ticks != version)
            {
                throw new TableException(T("This table has changed since the page was opened. Try again."));
            }
            await change(dataSet, WorkTable.FromStorage(dataSet.Name, dataSet.Content));
            Workspace!.TablesModified = true;
            Workspace.TransformationCompleted = false;
            await Db.SaveChangesAsync();
            if (_added is not null) _nextTable = _added.Id;
        }
        catch (TableException ex)
        {
            Tell(ex.Message, isError: true);
        }
        return RedirectToPage(new { workspaceId = WorkspaceId, table = _nextTable });
    }

    private int _nextTable;
    private DprmTransformationDataSet? _added;

    private static Task StoreAsync(DprmTransformationDataSet dataSet, WorkTable table)
    {
        dataSet.Name = table.Name;
        dataSet.Content = table.ToStorage();
        dataSet.CreatedAt = DateTime.UtcNow;
        return Task.CompletedTask;
    }

    private async Task AddTableAsync(WorkTable table, string? name, string suffix)
    {
        var limit = TableFunctions.NameLimit - suffix.Length;
        table.Name = string.IsNullOrWhiteSpace(name)
            ? (table.Name.Length > limit ? table.Name[..limit] : table.Name) + suffix
            : ValidName(name);
        _added = new DprmTransformationDataSet { WorkspaceId = WorkspaceId, Name = table.Name };
        await StoreAsync(_added, table);
        Db.DprmTransformationDataSets.Add(_added);
        Tell(F("New table: {0} ({1} rows).", table.Name, table.Rows.Count));
    }

    private static string ValidName(string? name)
    {
        name = name?.Trim();
        return string.IsNullOrEmpty(name) || name.Length > TableFunctions.NameLimit
            ? throw new TableException(F("Enter a name of 1 to {0} characters.", TableFunctions.NameLimit))
            : name;
    }

    // Follows the last acquisition, but never replaces the tables that the user has changed.
    private async Task SynchronizeAsync()
    {
        var last = await LastAcquisitionAsync();
        if (last is null || last == Workspace!.TablesAcquiredAt) return;

        var hasTables = await DataSets().AnyAsync();
        if (!hasTables || (Workspace.TablesAcquiredAt is not null && !Workspace.TablesModified))
        {
            await LoadAcquisitionAsync(replace: true);
        }
        else if (Workspace.TablesAcquiredAt is null)
        {
            // Datasets made by an earlier version: they stay, and the acquired tables come next to them.
            await LoadAcquisitionAsync(replace: false);
        }
        else
        {
            HasNewAcquisition = true;
        }
    }

    private Task<DateTime?> LastAcquisitionAsync() => Db.DprmAcquisitionResults
        .Where(x => x.WorkspaceId == WorkspaceId)
        .MaxAsync(x => (DateTime?)x.ExecutedAt);

    private async Task LoadAcquisitionAsync(bool replace)
    {
        var results = await LastResultsAsync();
        await using var transaction = await Db.Database.BeginTransactionAsync();
        if (replace) await DataSets().ExecuteDeleteAsync();
        foreach (var table in results.SelectMany(x => TablesOf(x, results.Count)))
        {
            if (table.Name.Length > TableFunctions.NameLimit) table.Name = table.Name[..TableFunctions.NameLimit];
            var dataSet = new DprmTransformationDataSet { WorkspaceId = WorkspaceId };
            await StoreAsync(dataSet, table);
            Db.DprmTransformationDataSets.Add(dataSet);
        }
        Workspace!.TablesAcquiredAt = await LastAcquisitionAsync();
        Workspace.TablesModified = !replace;
        if (replace) Workspace.TransformationCompleted = false;
        await Db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
