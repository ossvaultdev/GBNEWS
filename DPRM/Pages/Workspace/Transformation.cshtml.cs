using System.Globalization;
using System.Text.Json;
using GBNews_PRJ1.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GBNews_PRJ1.Pages.Workspace;

[Authorize]
public class TransformationModel : PageModel
{
    private const int PreviewRowLimit = 100;
    private const int TransformationRowLimit = 50_000;
    private const int DataSetNameLimit = 100;

    private static readonly JsonElement NullElement = JsonSerializer.SerializeToElement<object?>(null);

    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public TransformationModel(ApplicationDbContext db, UserManager<ApplicationUser> users)
    {
        _db = db;
        _users = users;
    }

    [BindProperty(SupportsGet = true)]
    public int WorkspaceId { get; set; }

    public DprmWorkspace? Workspace { get; private set; }
    public List<SourceTable> SourceTables { get; private set; } = [];
    public List<DprmTransformationDataSet> SavedDataSets { get; private set; } = [];
    public DprmTransformationDataSet? ActiveDataSet { get; private set; }
    public List<string> PreviewColumns { get; private set; } = [];
    public List<Dictionary<string, JsonElement>> PreviewRows { get; private set; } = [];
    public int ActiveRowCount { get; private set; }
    public string Status { get; private set; } = string.Empty;

    [BindProperty]
    public JoinInput Join { get; set; } = new();

    [BindProperty]
    public CalculationInput Calculation { get; set; } = new();

    [BindProperty]
    public AggregateInput Aggregate { get; set; } = new();

    [BindProperty]
    public FilterInput Filter { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? datasetId)
    {
        var user = await _users.GetUserAsync(User);
        if (user is null) return Challenge();

        if (WorkspaceId == 0 && Request.Cookies.TryGetValue("DprmWorkspaceId", out var cookieId))
        {
            WorkspaceId = int.TryParse(cookieId, out var parsedId) ? parsedId : 0;
        }

        Workspace = await _db.DprmWorkspaces
            .FirstOrDefaultAsync(x => x.Id == WorkspaceId && x.UserId == user.Id);
        if (Workspace is null) return RedirectToPage("/Workspace/Index");

        Status = TempData["TransformationStatus"] as string ?? string.Empty;
        await LoadSourcesAsync();

        ActiveDataSet = datasetId.HasValue
            ? SavedDataSets.FirstOrDefault(x => x.Id == datasetId.Value)
            : SavedDataSets.FirstOrDefault();
        if (ActiveDataSet is not null)
        {
            BuildPreview(ActiveDataSet.Content);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostJoinAsync()
    {
        var workspace = await GetOwnedWorkspaceAsync();
        if (workspace is null) return RedirectToPage("/Workspace/Index");

        var left = await FindSourceAsync(Join.SourceA);
        var right = Join.SourceB == Join.SourceA ? left : await FindSourceAsync(Join.SourceB);
        if (left is null || right is null)
        {
            return Fail("Select two tables acquired in this workspace.");
        }
        if (string.IsNullOrWhiteSpace(Join.KeyA) ||
            string.IsNullOrWhiteSpace(Join.KeyB) ||
            !left.Columns.Contains(Join.KeyA) ||
            !right.Columns.Contains(Join.KeyB))
        {
            return Fail("Choose a valid join key from each table.");
        }
        if (Join.Mode is not ("inner" or "left"))
        {
            return Fail("Choose an inner or left join.");
        }

        SourceTable joined;
        try
        {
            joined = JoinTables(left, right, Join.KeyA, Join.KeyB, Join.Mode);
        }
        catch (InvalidOperationException ex)
        {
            return Fail(ex.Message);
        }

        var name = string.IsNullOrWhiteSpace(Join.Name)
            ? DefaultName($"{left.Name}_{right.Name}", "_JOIN")
            : Join.Name.Trim();
        return await SaveAndRedirectAsync(workspace, name, joined, joined.SourceResultIds);
    }

    public async Task<IActionResult> OnPostCalculateAsync()
    {
        var workspace = await GetOwnedWorkspaceAsync();
        if (workspace is null) return RedirectToPage("/Workspace/Index");

        var source = await FindSourceAsync(Calculation.Source);
        if (source is null) return Fail("Select a source table.");
        if (!source.Columns.Contains(Calculation.Column))
        {
            return Fail("Choose a valid column from the selected table.");
        }
        if (string.IsNullOrWhiteSpace(Calculation.NewColumn) ||
            Calculation.NewColumn.Length > 100)
        {
            return Fail("Enter a new column name of at most 100 characters.");
        }
        if (source.Columns.Contains(Calculation.NewColumn, StringComparer.OrdinalIgnoreCase))
        {
            return Fail("The new column name already exists in the source table.");
        }
        if (Calculation.Function is not ("add" or "subtract" or "multiply" or "divide" or
            "cumulative" or "moving-average" or "difference"))
        {
            return Fail("Choose a supported calculation.");
        }
        if (Calculation.Function is "add" or "subtract" or "multiply" or "divide" &&
            !double.TryParse(Calculation.Operand, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
        {
            return Fail("Enter a valid numeric operand.");
        }
        if (Calculation.Function == "moving-average" &&
            (Calculation.WindowSize < 1 || Calculation.WindowSize > 1000))
        {
            return Fail("The moving average window must be between 1 and 1000 rows.");
        }
        if (!string.IsNullOrWhiteSpace(Calculation.SortBy) &&
            !source.Columns.Contains(Calculation.SortBy))
        {
            return Fail("Choose a valid column to order the series.");
        }

        SourceTable calculated;
        try
        {
            calculated = CalculateColumn(source, Calculation);
        }
        catch (InvalidOperationException ex)
        {
            return Fail(ex.Message);
        }
        return await SaveAndRedirectAsync(workspace,
            string.IsNullOrWhiteSpace(Calculation.Name) ? DefaultName(source.Name, "_CALCULATED") : Calculation.Name.Trim(),
            calculated,
            source.SourceResultIds);
    }

    public async Task<IActionResult> OnPostAggregateAsync()
    {
        var workspace = await GetOwnedWorkspaceAsync();
        if (workspace is null) return RedirectToPage("/Workspace/Index");

        var source = await FindSourceAsync(Aggregate.Source);
        if (source is null) return Fail("Select a source table.");
        if (!source.Columns.Contains(Aggregate.GroupColumn))
        {
            return Fail("Choose a valid group column.");
        }
        if (Aggregate.Function != "count" && !source.Columns.Contains(Aggregate.ValueColumn))
        {
            return Fail("Choose a valid numeric value column.");
        }
        if (Aggregate.Function is not ("count" or "sum" or "average" or "min" or "max"))
        {
            return Fail("Choose a supported aggregate function.");
        }

        try
        {
            var grouped = AggregateRows(source, Aggregate);
            return await SaveAndRedirectAsync(workspace,
                string.IsNullOrWhiteSpace(Aggregate.Name) ? DefaultName(source.Name, "_AGGREGATED") : Aggregate.Name.Trim(),
                grouped,
                source.SourceResultIds);
        }

        catch (InvalidOperationException ex)
        {
            return Fail(ex.Message);
        }
    }

    public async Task<IActionResult> OnPostFilterAsync()
    {
        var workspace = await GetOwnedWorkspaceAsync();
        if (workspace is null) return RedirectToPage("/Workspace/Index");

        var source = await FindSourceAsync(Filter.Source);
        if (source is null) return Fail("Select a source table.");
        if (!source.Columns.Contains(Filter.Column))
        {
            return Fail("Choose a valid column to filter.");
        }

        // Model binding turns an empty form field into null; an empty text matches every row.
        var text = Filter.Contains ?? string.Empty;
        var filtered = CopyHeader(source);
        filtered.Rows.AddRange(source.Rows.Where(row =>
            row.TryGetValue(Filter.Column, out var value) &&
            value.ToString().Contains(text, StringComparison.OrdinalIgnoreCase)));

        return await SaveAndRedirectAsync(workspace,
            string.IsNullOrWhiteSpace(Filter.Name) ? DefaultName(source.Name, "_FILTERED") : Filter.Name.Trim(),
            filtered,
            source.SourceResultIds);
    }

    private async Task<DprmWorkspace?> GetOwnedWorkspaceAsync()
    {
        var user = await _users.GetUserAsync(User);
        if (user is null) return null;

        return await _db.DprmWorkspaces
            .FirstOrDefaultAsync(x => x.Id == WorkspaceId && x.UserId == user.Id);
    }

    // Lists the available tables with their columns and row counts, without keeping the rows.
    private async Task LoadSourcesAsync()
    {
        var results = await _db.DprmAcquisitionResults
            .Where(x => x.WorkspaceId == WorkspaceId)
            .OrderByDescending(x => x.ExecutedAt)
            .Take(20)
            .Select(x => new { x.Id, x.RequestName, x.Content })
            .ToListAsync();

        SourceTables = [];
        foreach (var result in results)
        {
            try
            {
                SourceTables.AddRange(ParseResult(result.Id, result.RequestName, result.Content, includeRows: false));
            }
            catch (JsonException)
            {
                AddStatus($"Acquisition result '{result.RequestName}' contains invalid JSON and was skipped.");
            }
        }

        SavedDataSets = await _db.DprmTransformationDataSets
            .AsNoTracking()
            .Where(x => x.WorkspaceId == WorkspaceId)
            .OrderByDescending(x => x.CreatedAt)
            .Take(20)
            .ToListAsync();
        foreach (var dataSet in SavedDataSets)
        {
            try
            {
                SourceTables.Add(ParseDataSet(dataSet, includeRows: false));
            }
            catch (JsonException)
            {
                AddStatus($"Saved dataset '{dataSet.Name}' contains invalid JSON and was skipped.");
            }
        }
    }

    // Loads only the table that an operation uses. Keys are "dataset|id" or "resultId|path".
    private async Task<SourceTable?> FindSourceAsync(string? key)
    {
        var parts = key?.Split('|', 2);
        if (parts is not { Length: 2 }) return null;

        try
        {
            if (parts[0] == "dataset")
            {
                if (!int.TryParse(parts[1], out var dataSetId)) return null;
                var dataSet = await _db.DprmTransformationDataSets
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == dataSetId && x.WorkspaceId == WorkspaceId);
                return dataSet is null ? null : ParseDataSet(dataSet, includeRows: true);
            }

            if (!int.TryParse(parts[0], out var resultId)) return null;
            var result = await _db.DprmAcquisitionResults
                .Where(x => x.Id == resultId && x.WorkspaceId == WorkspaceId)
                .Select(x => new { x.Id, x.RequestName, x.Content })
                .FirstOrDefaultAsync();
            return result is null
                ? null
                : ParseResult(result.Id, result.RequestName, result.Content, includeRows: true)
                    .FirstOrDefault(x => x.Key == key);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static List<SourceTable> ParseResult(int resultId, string requestName, string content, bool includeRows)
    {
        var tables = new List<SourceTable>();
        var tablesByPath = new Dictionary<string, SourceTable>(StringComparer.Ordinal);
        Extract(JsonElement.Parse(content), string.Empty);
        return tables.Where(x => x.Columns.Count > 0).ToList();

        void Extract(JsonElement element, string path)
        {
            if (element.ValueKind == JsonValueKind.Object)
            {
                foreach (var property in element.EnumerateObject())
                {
                    Extract(property.Value, ChildPath(path, property.Name));
                }
                return;
            }

            if (element.ValueKind != JsonValueKind.Array) return;

            // Arrays found at the same path under different parents belong to one table.
            if (!tablesByPath.TryGetValue(path, out var table))
            {
                table = new SourceTable { Key = $"{resultId}|{path}", Name = $"{requestName} / {path}" };
                table.SourceResultIds.Add(resultId);
                tablesByPath.Add(path, table);
                tables.Add(table);
            }

            foreach (var item in element.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.Array)
                {
                    Extract(item, path);
                    continue;
                }

                if (item.ValueKind == JsonValueKind.Object)
                {
                    table.AddRow(item, includeRows);
                    foreach (var property in item.EnumerateObject())
                    {
                        if (property.Value.ValueKind is JsonValueKind.Array or JsonValueKind.Object)
                        {
                            Extract(property.Value, ChildPath(path, property.Name));
                        }
                    }
                }
                else
                {
                    table.AddValue(item, includeRows);
                }
            }
        }

        static string ChildPath(string path, string name) =>
            string.IsNullOrEmpty(path) ? name : $"{path}.{name}";
    }

    private static SourceTable JoinTables(
        SourceTable left,
        SourceTable right,
        string keyA,
        string keyB,
        string mode)
    {
        var joined = new SourceTable
        {
            Name = $"{left.Name} + {right.Name}"
        };
        joined.SourceResultIds.AddRange(left.SourceResultIds.Concat(right.SourceResultIds).Distinct());
        var leftColumns = left.Columns.Select(column => (Source: column, Output: $"left.{column}")).ToList();
        var rightColumns = right.Columns.Select(column => (Source: column, Output: $"right.{column}")).ToList();
        joined.Columns.AddRange(leftColumns.Concat(rightColumns).Select(column => column.Output));

        var rightByKey = right.Rows
            .Where(row => row.TryGetValue(keyB, out var value) && !string.IsNullOrEmpty(value.ToString()))
            .GroupBy(row => row[keyB].ToString(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.ToList(), StringComparer.OrdinalIgnoreCase);

        foreach (var leftRow in left.Rows)
        {
            var matchKey = leftRow.TryGetValue(keyA, out var value) ? value.ToString() : string.Empty;
            var matches = matchKey.Length > 0 && rightByKey.TryGetValue(matchKey, out var found)
                ? found
                : [];

            if (matches.Count == 0 && mode == "left")
            {
                if (joined.Rows.Count >= TransformationRowLimit)
                {
                    throw new InvalidOperationException(
                        $"The join exceeds the {TransformationRowLimit:N0}-row processing limit.");
                }
                joined.Rows.Add(CreateJoinedRow(leftColumns, leftRow, rightColumns, null));
                continue;
            }

            foreach (var rightRow in matches)
            {
                if (joined.Rows.Count >= TransformationRowLimit)
                {
                    throw new InvalidOperationException(
                        $"The join exceeds the {TransformationRowLimit:N0}-row processing limit.");
                }
                joined.Rows.Add(CreateJoinedRow(leftColumns, leftRow, rightColumns, rightRow));
            }
        }

        return joined;
    }

    private static Dictionary<string, JsonElement> CreateJoinedRow(
        List<(string Source, string Output)> leftColumns,
        Dictionary<string, JsonElement> leftRow,
        List<(string Source, string Output)> rightColumns,
        Dictionary<string, JsonElement>? rightRow)
    {
        var output = new Dictionary<string, JsonElement>(
            leftColumns.Count + rightColumns.Count, StringComparer.Ordinal);
        foreach (var column in leftColumns)
        {
            output[column.Output] = leftRow.TryGetValue(column.Source, out var value) ? value : NullElement;
        }
        foreach (var column in rightColumns)
        {
            output[column.Output] = rightRow is not null && rightRow.TryGetValue(column.Source, out var value)
                ? value
                : NullElement;
        }
        return output;
    }

    private static SourceTable CalculateColumn(SourceTable source, CalculationInput input)
    {
        var output = CopyHeader(source);
        var rows = OrderRows(source.Rows, input.SortBy, input.SortDescending);
        var operand = double.TryParse(input.Operand, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedOperand)
            ? parsedOperand
            : 0;
        var runningTotal = 0d;
        var history = new Queue<double>();
        double? previous = null;

        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            if (!row.TryGetValue(input.Column, out var rawValue) ||
                !double.TryParse(rawValue.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ||
                !double.IsFinite(value))
            {
                throw new InvalidOperationException($"Column '{input.Column}' contains a non-numeric or empty value.");
            }

            double result;
            switch (input.Function)
            {
                case "add":
                    result = value + operand;
                    break;
                case "subtract":
                    result = value - operand;
                    break;
                case "multiply":
                    result = value * operand;
                    break;
                case "divide":
                    if (operand == 0) throw new InvalidOperationException("Cannot divide by zero.");
                    result = value / operand;
                    break;
                case "cumulative":
                    runningTotal += value;
                    result = runningTotal;
                    break;
                case "moving-average":
                    history.Enqueue(value);
                    if (history.Count > input.WindowSize) history.Dequeue();
                    result = history.Average();
                    break;
                case "difference":
                    result = previous.HasValue ? value - previous.Value : double.NaN;
                    break;
                default:
                    throw new InvalidOperationException("Unsupported calculation.");
            }

            if (double.IsInfinity(result) ||
                (double.IsNaN(result) && input.Function != "difference"))
            {
                throw new InvalidOperationException("The calculation produced a non-finite value.");
            }

            row[input.NewColumn] = double.IsNaN(result)
                ? NullElement
                : JsonSerializer.SerializeToElement(result);
            previous = value;
        }

        output.Rows.AddRange(rows);
        output.Columns.Add(input.NewColumn);
        return output;
    }

    private static SourceTable AggregateRows(SourceTable source, AggregateInput input)
    {
        var output = new SourceTable { Name = source.Name };
        output.SourceResultIds.AddRange(source.SourceResultIds);
        var aggregateColumn = input.Function == "count" ? "count" : $"{input.Function}_{input.ValueColumn}";
        if (aggregateColumn == input.GroupColumn) aggregateColumn += "_value";
        output.Columns.Add(input.GroupColumn);
        output.Columns.Add(aggregateColumn);

        foreach (var group in source.Rows.GroupBy(
                     row => row.TryGetValue(input.GroupColumn, out var key) ? key.ToString() : string.Empty,
                     StringComparer.Ordinal))
        {
            var row = new Dictionary<string, JsonElement>(StringComparer.Ordinal)
            {
                [input.GroupColumn] = JsonSerializer.SerializeToElement(group.Key)
            };

            double aggregateValue;
            if (input.Function == "count")
            {
                aggregateValue = group.Count();
            }
            else
            {
                var values = group
                    .Where(item => item.TryGetValue(input.ValueColumn, out _))
                    .Select(item => item[input.ValueColumn].ToString())
                    .Select(value => double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
                        ? number
                        : throw new InvalidOperationException($"Column '{input.ValueColumn}' contains a non-numeric value."))
                    .ToList();
                if (values.Count == 0)
                {
                    throw new InvalidOperationException($"Group '{group.Key}' has no values to aggregate.");
                }

                aggregateValue = input.Function switch
                {
                    "sum" => values.Sum(),
                    "average" => values.Average(),
                    "min" => values.Min(),
                    "max" => values.Max(),
                    _ => throw new InvalidOperationException("Unsupported aggregate function.")
                };
            }

            if (!double.IsFinite(aggregateValue))
            {
                throw new InvalidOperationException("The aggregate produced a non-finite value.");
            }

            row[aggregateColumn] = JsonSerializer.SerializeToElement(aggregateValue);
            output.Rows.Add(row);
        }

        return output;
    }

    private static List<Dictionary<string, JsonElement>> OrderRows(
        List<Dictionary<string, JsonElement>> rows,
        string sortBy,
        bool descending)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            return rows.Select(row => new Dictionary<string, JsonElement>(row, StringComparer.Ordinal)).ToList();
        }

        var values = rows.Select(row => row.TryGetValue(sortBy, out var value) ? value.ToString() : string.Empty).ToList();
        var allNumeric = values.All(value =>
            double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _));
        List<Dictionary<string, JsonElement>> orderedRows;
        if (allNumeric)
        {
            orderedRows = rows.OrderBy(row => double.Parse(row[sortBy].ToString(), CultureInfo.InvariantCulture)).ToList();
        }
        else
        {
            orderedRows = rows.OrderBy(row => row.TryGetValue(sortBy, out var value) ? value.ToString() : string.Empty,
                StringComparer.OrdinalIgnoreCase).ToList();
        }
        if (descending) orderedRows.Reverse();
        return orderedRows.Select(row => new Dictionary<string, JsonElement>(row, StringComparer.Ordinal)).ToList();
    }

    private static SourceTable CopyHeader(SourceTable source)
    {
        var copy = new SourceTable { Name = source.Name };
        copy.SourceResultIds.AddRange(source.SourceResultIds);
        copy.Columns.AddRange(source.Columns);
        return copy;
    }

    // Keeps generated names within the dataset name limit, even after many chained operations.
    private static string DefaultName(string name, string suffix)
    {
        var maxLength = DataSetNameLimit - suffix.Length;
        return (name.Length > maxLength ? name[..maxLength] : name) + suffix;
    }

    private async Task<IActionResult> SaveAndRedirectAsync(
        DprmWorkspace workspace,
        string name,
        SourceTable table,
        IReadOnlyCollection<int> sourceResultIds)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > DataSetNameLimit)
        {
            return Fail("Enter a dataset name of at most 100 characters.");
        }

        if (table.Rows.Count > TransformationRowLimit)
        {
            return Fail($"The result exceeds the {TransformationRowLimit:N0}-row processing limit.");
        }

        var dataSet = new DprmTransformationDataSet
        {
            WorkspaceId = workspace.Id,
            Name = name,
            Content = JsonSerializer.Serialize(table.Rows),
            SourceResultIds = string.Join(",", sourceResultIds.Distinct()),
            CreatedAt = DateTime.UtcNow
        };
        _db.DprmTransformationDataSets.Add(dataSet);
        workspace.TransformationCompleted = true;
        await _db.SaveChangesAsync();

        return RedirectToPage(new { workspaceId = workspace.Id, datasetId = dataSet.Id });
    }

    private IActionResult Fail(string message)
    {
        TempData["TransformationStatus"] = message;
        return RedirectToPage(new { workspaceId = WorkspaceId });
    }

    private void AddStatus(string message)
    {
        Status = string.IsNullOrEmpty(Status) ? message : $"{Status} {message}";
    }

    private void BuildPreview(string content)
    {
        try
        {
            using var document = JsonDocument.Parse(content);
            if (document.RootElement.ValueKind != JsonValueKind.Array) return;

            var columnNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var row in document.RootElement.EnumerateArray())
            {
                if (row.ValueKind != JsonValueKind.Object) continue;
                foreach (var property in row.EnumerateObject())
                {
                    if (columnNames.Add(property.Name))
                    {
                        PreviewColumns.Add(property.Name);
                    }
                }
                if (PreviewRows.Count < PreviewRowLimit)
                {
                    PreviewRows.Add(row.EnumerateObject()
                        .ToDictionary(property => property.Name, property => property.Value.Clone(), StringComparer.Ordinal));
                }
                ActiveRowCount++;
            }
        }
        catch (JsonException)
        {
            PreviewColumns = [];
            PreviewRows = [];
            ActiveRowCount = 0;
            AddStatus("The selected saved dataset contains invalid JSON and cannot be previewed.");
        }
    }

    private static SourceTable ParseDataSet(DprmTransformationDataSet dataSet, bool includeRows)
    {
        var table = new SourceTable
        {
            Key = $"dataset|{dataSet.Id}",
            Name = dataSet.Name,
            LabelPrefix = "TRANSFORMED / "
        };
        table.SourceResultIds.AddRange(dataSet.SourceResultIds
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(value => int.TryParse(value, out var id) ? id : 0)
            .Where(id => id > 0));

        var root = JsonElement.Parse(dataSet.Content);
        if (root.ValueKind != JsonValueKind.Array) return table;
        foreach (var row in root.EnumerateArray())
        {
            if (row.ValueKind == JsonValueKind.Object) table.AddRow(row, includeRows);
        }
        return table;
    }

    public class SourceTable
    {
        private readonly HashSet<string> _columnNames = new(StringComparer.Ordinal);

        public string Key { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string LabelPrefix { get; init; } = string.Empty;
        public string Label => $"{LabelPrefix}{Name} ({RowCount} rows; fields: {string.Join(", ", Columns)})";
        public int RowCount { get; private set; }
        public List<int> SourceResultIds { get; } = [];
        public List<string> Columns { get; } = [];
        public List<Dictionary<string, JsonElement>> Rows { get; } = [];

        public void AddRow(JsonElement item, bool keepRow)
        {
            var row = keepRow ? new Dictionary<string, JsonElement>(StringComparer.Ordinal) : null;
            foreach (var property in item.EnumerateObject())
            {
                AddColumn(property.Name);
                if (row is not null) row[property.Name] = property.Value;
            }
            RowCount++;
            if (row is not null) Rows.Add(row);
        }

        public void AddValue(JsonElement value, bool keepRow)
        {
            AddColumn("Value");
            RowCount++;
            if (keepRow)
            {
                Rows.Add(new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["Value"] = value });
            }
        }

        private void AddColumn(string name)
        {
            if (_columnNames.Add(name)) Columns.Add(name);
        }
    }

    public class JoinInput
    {
        public string SourceA { get; set; } = string.Empty;
        public string SourceB { get; set; } = string.Empty;
        public string KeyA { get; set; } = string.Empty;
        public string KeyB { get; set; } = string.Empty;
        public string Mode { get; set; } = "inner";
        public string Name { get; set; } = string.Empty;
    }

    public class CalculationInput
    {
        public string Source { get; set; } = string.Empty;
        public string Column { get; set; } = string.Empty;
        public string NewColumn { get; set; } = string.Empty;
        public string Function { get; set; } = "add";
        public string Operand { get; set; } = "0";
        public string SortBy { get; set; } = string.Empty;
        public bool SortDescending { get; set; }
        public int WindowSize { get; set; } = 3;
        public string Name { get; set; } = string.Empty;
    }

    public class AggregateInput
    {
        public string Source { get; set; } = string.Empty;
        public string GroupColumn { get; set; } = string.Empty;
        public string ValueColumn { get; set; } = string.Empty;
        public string Function { get; set; } = "sum";
        public string Name { get; set; } = string.Empty;
    }

    public class FilterInput
    {
        public string Source { get; set; } = string.Empty;
        public string Column { get; set; } = string.Empty;
        public string? Contains { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
