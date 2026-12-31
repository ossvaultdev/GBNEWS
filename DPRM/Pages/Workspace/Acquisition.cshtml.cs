using System.ComponentModel.DataAnnotations;
using GBNews_PRJ1.Data;
using GBNews_PRJ1.Tables;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using static GBNews_PRJ1.Localization.UiText;

namespace GBNews_PRJ1.Pages.Workspace;

[Authorize]
public class AcquisitionModel : WorkspacePageModel
{
    public const string HttpClientName = "DprmApi";
    public const int MaxResponseBytes = 6_000_000;

    private const int MaxResponseCharacters = 2_000_000;
    private const int MaxParallelRequests = 4;
    private readonly IHttpClientFactory _httpClientFactory;

    public AcquisitionModel(
        ApplicationDbContext db,
        UserManager<ApplicationUser> users,
        IHttpClientFactory httpClientFactory)
        : base(db, users)
    {
        _httpClientFactory = httpClientFactory;
    }

    [BindProperty]
    public ApiRequestInput Input { get; set; } = new();

    public List<DprmApiRequest> Requests { get; private set; } = [];

    /// <summary>The tables of the last execution, one tab for each.</summary>
    public List<WorkTable> Tables { get; private set; } = [];

    /// <summary>The responses that hold no table, shown as text after the tables.</summary>
    public List<RawResponse> RawResponses { get; private set; } = [];

    /// <summary>The requests of the last execution, with their HTTP status.</summary>
    public List<DprmAcquisitionResult> Results { get; private set; } = [];

    public sealed record RawResponse(string Name, string Content);

    public async Task<IActionResult> OnGetAsync() => await LoadAsync();

    private async Task<IActionResult> LoadAsync()
    {
        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();

        Requests = await Db.DprmApiRequests
            .AsNoTracking()
            .Where(x => x.WorkspaceId == WorkspaceId)
            .OrderBy(x => x.Id)
            .ToListAsync();
        Results = await LastResultsAsync();
        foreach (var result in Results)
        {
            var tables = TablesOf(result, Results.Count);
            Tables.AddRange(tables);
            if (tables.Count == 0) RawResponses.Add(new(result.RequestName, result.Content));
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync(int? id)
    {
        if (!ModelState.IsValid)
        {
            Status = string.Join(" ", ModelState.Values
                .SelectMany(value => value.Errors)
                .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                    ? T("One or more request fields are invalid.")
                    : error.ErrorMessage));
            return await LoadAsync();
        }

        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();

        if (!Uri.TryCreate(Input.Url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            Status = T("Only absolute HTTP(S) URLs are allowed.");
            return await LoadAsync();
        }

        DprmApiRequest? request;
        if (id.HasValue && id.Value > 0)
        {
            request = await Db.DprmApiRequests
                .FirstOrDefaultAsync(x => x.Id == id.Value && x.WorkspaceId == WorkspaceId);
            if (request is null)
            {
                Status = T("This request no longer exists.");
                return await LoadAsync();
            }
        }
        else
        {
            request = new DprmApiRequest { WorkspaceId = WorkspaceId };
            Db.DprmApiRequests.Add(request);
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

        await Db.SaveChangesAsync();
        return RedirectToPage(new { workspaceId = WorkspaceId });
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();

        var request = await Db.DprmApiRequests
            .FirstOrDefaultAsync(x => x.Id == id && x.WorkspaceId == WorkspaceId);
        if (request is not null)
        {
            Db.DprmApiRequests.Remove(request);
            await Db.SaveChangesAsync();
        }

        return RedirectToPage(new { workspaceId = WorkspaceId });
    }

    public async Task<IActionResult> OnPostExecuteAllAsync()
    {
        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();

        var requests = await Db.DprmApiRequests
            .AsNoTracking()
            .Where(x => x.WorkspaceId == WorkspaceId)
            .OrderBy(x => x.Id)
            .ToListAsync();
        if (requests.Count == 0)
        {
            Tell(T("Add at least one API request before executing all."), isError: true);
            return RedirectToPage(new { workspaceId = WorkspaceId });
        }

        await ClearResultsAsync();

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
        await SaveResultsAsync(succeeded);

        var failures = errors.OfType<string>().ToList();
        var status = F("{0} API request(s) executed.", succeeded.Count);
        if (failures.Count > 0)
        {
            status += " " + F("{0} failed. Last error: {1}", failures.Count, failures[^1]);
        }
        Tell(status, isError: failures.Count > 0);

        return RedirectToPage(new { workspaceId = WorkspaceId });
    }

    public async Task<IActionResult> OnPostExecuteAsync(int id)
    {
        if (!await LoadWorkspaceAsync()) return RedirectToWorkspaces();

        var request = await Db.DprmApiRequests
            .FirstOrDefaultAsync(x => x.Id == id && x.WorkspaceId == WorkspaceId);
        if (request is null) return RedirectToPage(new { workspaceId = WorkspaceId });

        await ClearResultsAsync();
        try
        {
            var client = _httpClientFactory.CreateClient(HttpClientName);
            var result = await FetchAsync(client, request);
            await SaveResultsAsync([result]);
            Tell(F("Request executed: HTTP {0}.", result.StatusCode), isError: result.StatusCode >= 400);
        }
        catch (Exception ex)
        {
            Tell(F("Execution failed: {0}", ex.Message), isError: true);
        }

        return RedirectToPage(new { workspaceId = WorkspaceId });
    }

    // Each execution starts from an empty result: the responses never pile up.
    private async Task ClearResultsAsync()
    {
        await Db.DprmAcquisitionResults.Where(x => x.WorkspaceId == WorkspaceId).ExecuteDeleteAsync();
        Workspace!.AcquisitionCompleted = false;
        await Db.SaveChangesAsync();
    }

    private async Task SaveResultsAsync(IReadOnlyCollection<DprmAcquisitionResult> results)
    {
        if (results.Count == 0) return;
        Db.DprmAcquisitionResults.AddRange(results);
        Workspace!.AcquisitionCompleted = true;
        await Db.SaveChangesAsync();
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
                throw new InvalidOperationException(TooLarge());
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
            throw new InvalidOperationException(TooLarge(), ex);
        }
    }

    private static string TooLarge() => T("The response is larger than the limit of 2 million characters.");

    public class ApiRequestInput
    {
        [Required(ErrorMessage = Validation.Required), StringLength(25, MinimumLength = 4, ErrorMessage = Validation.LengthBetween), Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = Validation.Required), Url(ErrorMessage = Validation.Url), StringLength(2048, ErrorMessage = Validation.Length), Display(Name = "HTTP(S) URL")]
        public string Url { get; set; } = string.Empty;

        [Required(ErrorMessage = Validation.Required), RegularExpression("GET|POST|PUT|DELETE", ErrorMessage = Validation.Invalid), Display(Name = "Method")]
        public string Method { get; set; } = "GET";

        [StringLength(2000, ErrorMessage = Validation.Length), Display(Name = "Headers")]
        public string? Headers { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = Validation.Length), Display(Name = "Query")]
        public string? Query { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = Validation.Length), Display(Name = "Description")]
        public string? Description { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = Validation.Length), Display(Name = "Valid key")]
        public string? ValidKey { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = Validation.Length), Display(Name = "Start key")]
        public string? StartKey { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = Validation.Length), Display(Name = "End key")]
        public string? EndKey { get; set; } = string.Empty;
    }
}
