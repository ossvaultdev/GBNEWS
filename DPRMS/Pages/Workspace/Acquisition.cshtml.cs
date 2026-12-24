using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using GBNews_PRJ1.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GBNews_PRJ1.Pages.Workspace;

[Authorize]
public class AcquisitionModel : PageModel
{
    public const string HttpClientName = "DprmApi";
    public const int MaxResponseBytes = 6_000_000;

    private const int MaxResponseCharacters = 2_000_000;
    private const int MaxParallelRequests = 4;
    private const int PreviewRowLimit = 100;
    private const string ResponseTooLarge = "The response exceeds the 2 MB storage limit.";

    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;
    private readonly IHttpClientFactory _httpClientFactory;

    public AcquisitionModel(
        ApplicationDbContext db,
        UserManager<ApplicationUser> users,
        IHttpClientFactory httpClientFactory)
    {
        _db = db;
        _users = users;
        _httpClientFactory = httpClientFactory;
    }

    [BindProperty(SupportsGet = true)]
    public int WorkspaceId { get; set; }

    [BindProperty]
    public ApiRequestInput Input { get; set; } = new();

    public DprmWorkspace? Workspace { get; private set; }
    public List<DprmApiRequest> Requests { get; private set; } = [];
    public List<DprmAcquisitionResult> Results { get; private set; } = [];
    public List<AcquisitionResultDisplay> ResultDisplays { get; private set; } = [];
    public string? Status { get; private set; }

    public async Task<IActionResult> OnGetAsync()
    {
        return await LoadAsync();
    }

    private async Task<IActionResult> LoadAsync()
    {
        var user = await _users.GetUserAsync(User);
        if (user is null) return Challenge();

        if (WorkspaceId == 0 && Request.Cookies.TryGetValue("DprmWorkspaceId", out var cookieId))
        {
            int.TryParse(cookieId, out var parsedId);
            WorkspaceId = parsedId;
        }

        Workspace = await _db.DprmWorkspaces
            .FirstOrDefaultAsync(x => x.Id == WorkspaceId && x.UserId == user.Id);
        if (Workspace is null) return RedirectToPage("/Workspace/Index");

        Requests = await _db.DprmApiRequests
            .AsNoTracking()
            .Where(x => x.WorkspaceId == Workspace.Id)
            .OrderBy(x => x.Id)
            .ToListAsync();
        Results = await _db.DprmAcquisitionResults
            .Where(x => x.WorkspaceId == Workspace.Id)
            .OrderByDescending(x => x.ExecutedAt)
            .Take(5)
            .Select(x => new DprmAcquisitionResult
            {
                Id = x.Id,
                RequestName = x.RequestName,
                StatusCode = x.StatusCode,
                TransformedContent = x.TransformedContent,
                ExecutedAt = x.ExecutedAt
            })
            .ToListAsync();
        ResultDisplays = Results
            .Select(CreateResultDisplay)
            .ToList();

        return Page();
    }

    private static AcquisitionResultDisplay CreateResultDisplay(DprmAcquisitionResult result)
    {
        var display = new AcquisitionResultDisplay
        {
            Result = result
        };

        try
        {
            using var document = JsonDocument.Parse(result.TransformedContent);
            ExtractTables(document.RootElement, string.Empty, display.Tables);
        }
        catch (JsonException)
        {
            display.RawContent = result.TransformedContent;
        }

        return display;
    }

    private static void ExtractTables(
        JsonElement element,
        string path,
        List<AcquisitionDataTable> tables)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                var childPath = string.IsNullOrEmpty(path)
                    ? property.Name
                    : $"{path}.{property.Name}";
                ExtractTables(property.Value, childPath, tables);
            }

            return;
        }

        if (element.ValueKind != JsonValueKind.Array)
        {
            return;
        }

        var tableName = string.IsNullOrEmpty(path) ? "data" : path;
        var table = tables.FirstOrDefault(x => x.Name == tableName);
        if (table is null)
        {
            table = new AcquisitionDataTable { Name = tableName };
            tables.Add(table);
        }

        foreach (var item in element.EnumerateArray())
        {
            if (item.ValueKind == JsonValueKind.Array)
            {
                ExtractTables(item, path, tables);
                continue;
            }

            // Every row is counted, but only the previewed ones are kept in memory.
            var row = table.RowCount < PreviewRowLimit
                ? new Dictionary<string, string>(StringComparer.Ordinal)
                : null;
            table.RowCount++;
            if (row is not null) table.Rows.Add(row);

            if (item.ValueKind != JsonValueKind.Object)
            {
                table.AddColumn("Value");
                if (row is not null) row["Value"] = item.ToString();
                continue;
            }

            foreach (var property in item.EnumerateObject())
            {
                table.AddColumn(property.Name);
                if (row is not null) row[property.Name] = property.Value.ToString();

                if (property.Value.ValueKind is JsonValueKind.Object or JsonValueKind.Array)
                {
                    var childPath = string.IsNullOrEmpty(path)
                        ? property.Name
                        : $"{path}.{property.Name}";
                    ExtractTables(property.Value, childPath, tables);
                }
            }
        }
    }

    public class AcquisitionResultDisplay
    {
        public required DprmAcquisitionResult Result { get; init; }
        public List<AcquisitionDataTable> Tables { get; } = [];
        public string? RawContent { get; set; }
    }

    public class AcquisitionDataTable
    {
        private readonly HashSet<string> _columnNames = new(StringComparer.Ordinal);

        public required string Name { get; init; }
        public List<string> Columns { get; } = [];
        public List<Dictionary<string, string>> Rows { get; } = [];
        public int RowCount { get; set; }

        public void AddColumn(string name)
        {
            if (_columnNames.Add(name)) Columns.Add(name);
        }
    }

    public async Task<IActionResult> OnPostSaveAsync(int? id)
    {
        if (!ModelState.IsValid)
        {
            Status = string.Join(" ", ModelState.Values
                .SelectMany(value => value.Errors)
                .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                    ? "One or more request fields are invalid."
                    : error.ErrorMessage));
            return await LoadAsync();
        }

        var user = await _users.GetUserAsync(User);
        if (user is null) return Challenge();

        Workspace = await _db.DprmWorkspaces
            .FirstOrDefaultAsync(x => x.Id == WorkspaceId && x.UserId == user.Id);
        if (Workspace is null) return RedirectToPage("/Workspace/Index");

        if (!Uri.TryCreate(Input.Url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            Status = "Only absolute HTTP(S) URLs are allowed.";
            return await LoadAsync();
        }

        DprmApiRequest? request;
        if (id.HasValue && id.Value > 0)
        {
            request = await _db.DprmApiRequests
                .FirstOrDefaultAsync(x => x.Id == id.Value && x.WorkspaceId == Workspace.Id);
            if (request is null)
            {
                Status = "This request no longer exists.";
                return await LoadAsync();
            }
        }
        else
        {
            request = new DprmApiRequest { WorkspaceId = Workspace.Id };
            _db.DprmApiRequests.Add(request);
        }

        request.Name = Input.Name.Trim();
        request.Url = Input.Url.Trim();
        request.Method = Input.Method.Trim().ToUpperInvariant();
        request.Headers = Input.Headers?.Trim() ?? string.Empty;
        request.Query = Input.Query?.Trim() ?? string.Empty;
        request.Description = Input.Description?.Trim() ?? string.Empty;
        request.ValidKey = Input.ValidKey?.Trim() ?? string.Empty;
        request.StartKey = Input.StartKey?.Trim() ?? string.Empty;
        request.EndKey = Input.EndKey?.Trim() ?? string.Empty;

        await _db.SaveChangesAsync();
        return RedirectToPage(new { workspaceId = WorkspaceId });
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var user = await _users.GetUserAsync(User);
        if (user is null) return Challenge();

        var request = await _db.DprmApiRequests
            .Include(x => x.Workspace)
            .FirstOrDefaultAsync(x => x.Id == id && x.Workspace!.UserId == user.Id);
        if (request is not null)
        {
            _db.DprmApiRequests.Remove(request);
            await _db.SaveChangesAsync();
        }

        return RedirectToPage(new { workspaceId = WorkspaceId });
    }

    public async Task<IActionResult> OnPostExecuteAllAsync()
    {
        var user = await _users.GetUserAsync(User);
        if (user is null) return Challenge();

        var workspace = await _db.DprmWorkspaces
            .FirstOrDefaultAsync(x => x.Id == WorkspaceId && x.UserId == user.Id);
        if (workspace is null) return RedirectToPage("/Workspace/Index");

        var requests = await _db.DprmApiRequests
            .AsNoTracking()
            .Where(x => x.WorkspaceId == workspace.Id)
            .OrderBy(x => x.Id)
            .ToListAsync();
        if (requests.Count == 0)
        {
            TempData["DprmStatus"] = "Add at least one API request before executing all.";
            return RedirectToPage(new { workspaceId = WorkspaceId });
        }

        // Only read-only requests run in parallel: the order of POST, PUT or DELETE calls can matter.
        var parallelism = requests.All(x => x.Method == "GET") ? MaxParallelRequests : 1;
        var client = _httpClientFactory.CreateClient(HttpClientName);
        var results = new DprmAcquisitionResult?[requests.Count];
        var errors = new string?[requests.Count];
        await Parallel.ForEachAsync(
            Enumerable.Range(0, requests.Count),
            new ParallelOptions { MaxDegreeOfParallelism = parallelism },
            async (index, _) =>
            {
                try
                {
                    results[index] = await FetchAsync(client, requests[index]);
                }
                catch (Exception ex)
                {
                    errors[index] = $"{requests[index].Name}: {ex.Message}";
                }
            });

        var succeeded = results.OfType<DprmAcquisitionResult>().ToList();
        if (succeeded.Count > 0)
        {
            _db.DprmAcquisitionResults.AddRange(succeeded);
            workspace.AcquisitionCompleted = true;
            await _db.SaveChangesAsync();
        }

        var failures = errors.OfType<string>().ToList();
        var status = $"{succeeded.Count} API request(s) executed.";
        if (failures.Count > 0)
        {
            status += $" {failures.Count} failed. Last error: {failures[^1]}";
        }
        TempData["DprmStatus"] = status;

        return RedirectToPage(new { workspaceId = WorkspaceId });
    }

    public async Task<IActionResult> OnPostExecuteAsync(int id)
    {
        var user = await _users.GetUserAsync(User);
        if (user is null) return Challenge();

        var request = await _db.DprmApiRequests
            .Include(x => x.Workspace)
            .FirstOrDefaultAsync(x => x.Id == id && x.Workspace!.UserId == user.Id);
        if (request is null) return RedirectToPage(new { workspaceId = WorkspaceId });

        try
        {
            var client = _httpClientFactory.CreateClient(HttpClientName);
            var result = await FetchAsync(client, request);
            _db.DprmAcquisitionResults.Add(result);
            request.Workspace!.AcquisitionCompleted = true;
            await _db.SaveChangesAsync();
            TempData["DprmStatus"] = $"Request executed: HTTP {result.StatusCode}.";
        }
        catch (Exception ex)
        {
            TempData["DprmStatus"] = $"Execution failed: {ex.Message}";
        }

        return RedirectToPage(new { workspaceId = WorkspaceId });
    }

    private static async Task<DprmAcquisitionResult> FetchAsync(HttpClient client, DprmApiRequest request)
    {
        var targetUrl = request.Url;
        if (!string.IsNullOrWhiteSpace(request.Query))
        {
            var uri = new UriBuilder(request.Url);
            var existingQuery = uri.Query.TrimStart('?');
            var query = request.Query.Trim().TrimStart('?');
            uri.Query = string.IsNullOrEmpty(existingQuery)
                ? query
                : $"{existingQuery}&{query}";
            targetUrl = uri.Uri.AbsoluteUri;
        }

        using var message = new HttpRequestMessage(new HttpMethod(request.Method), targetUrl);
        foreach (var line in request.Headers.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = line.IndexOf(':');
            if (separator <= 0) continue;

            var name = line[..separator].Trim();
            var value = line[(separator + 1)..].Trim();
            if (!message.Headers.TryAddWithoutValidation(name, value))
            {
                // An empty byte content has no default Content-Type that would clash with the user's one.
                message.Content ??= new ByteArrayContent([]);
                message.Content.Headers.TryAddWithoutValidation(name, value);
            }
        }

        try
        {
            using var response = await client.SendAsync(message);
            var content = await response.Content.ReadAsStringAsync();
            if (content.Length > MaxResponseCharacters)
            {
                throw new InvalidOperationException(ResponseTooLarge);
            }

            return new DprmAcquisitionResult
            {
                WorkspaceId = request.WorkspaceId,
                RequestId = request.Id,
                RequestName = request.Name,
                StatusCode = (int)response.StatusCode,
                Content = content,
                TransformedContent = content
            };
        }
        catch (HttpRequestException ex) when (ex.HttpRequestError == HttpRequestError.ConfigurationLimitExceeded)
        {
            throw new InvalidOperationException(ResponseTooLarge, ex);
        }
    }

    public class ApiRequestInput
    {
        [Required, StringLength(25, MinimumLength = 4)]
        public string Name { get; set; } = string.Empty;

        [Required, Url, StringLength(2048)]
        public string Url { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Method { get; set; } = "GET";

        [StringLength(2000)]
        public string? Headers { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Query { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; } = string.Empty;

        [StringLength(500)]
        public string? ValidKey { get; set; } = string.Empty;

        [StringLength(500)]
        public string? StartKey { get; set; } = string.Empty;

        [StringLength(500)]
        public string? EndKey { get; set; } = string.Empty;
    }
}
