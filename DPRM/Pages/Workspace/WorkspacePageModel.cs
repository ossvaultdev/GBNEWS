using GBNews_PRJ1.Ai;
using GBNews_PRJ1.Data;
using GBNews_PRJ1.Tables;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GBNews_PRJ1.Pages.Workspace;

/// <summary>What the pages and the frames of a workspace share.</summary>
[Authorize]
public abstract class WorkspacePageModel(ApplicationDbContext db, UserManager<ApplicationUser> users) : PageModel
{
    public const int PreviewRowLimit = 100;
    private const string WorkspaceCookie = "DprmWorkspaceId";

    protected ApplicationDbContext Db { get; } = db;
    protected UserManager<ApplicationUser> Users { get; } = users;

    [BindProperty(SupportsGet = true)]
    public int WorkspaceId { get; set; }

    public DprmWorkspace? Workspace { get; protected set; }

    /// <summary>The work of a model that the page shows: in progress, or just finished.</summary>
    public AiJob? Job { get; protected set; }

    /// <summary>A problem found while the page is made. The messages of a finished action use <see cref="Tell"/>.</summary>
    public string? Status { get; protected set; }

    /// <summary>Loads the workspace of the address or, without one, the last workspace used.</summary>
    protected async Task<bool> LoadWorkspaceAsync()
    {
        if (WorkspaceId == 0 && Request.Cookies.TryGetValue(WorkspaceCookie, out var cookie) &&
            int.TryParse(cookie, out var id))
        {
            WorkspaceId = id;
        }

        var userId = Users.GetUserId(User);
        Workspace = await Db.DprmWorkspaces.FirstOrDefaultAsync(x => x.Id == WorkspaceId && x.UserId == userId);
        return Workspace is not null;
    }

    protected void RememberWorkspace(int id) =>
        Response.Cookies.Append(WorkspaceCookie, id.ToString(), new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Strict
        });

    protected IActionResult RedirectToWorkspaces() => RedirectToPage("/Workspace/Home");

    /// <summary>Shows a message on the next page.</summary>
    protected void Tell(string message, bool isError = false)
    {
        TempData["DprmStatus"] = message;
        TempData["DprmStatusIsError"] = isError;
    }

    // The earlier versions kept every execution: only the last ones are read.
    protected async Task<List<DprmAcquisitionResult>> LastResultsAsync()
    {
        var results = await Db.DprmAcquisitionResults
            .AsNoTracking()
            .Where(x => x.WorkspaceId == WorkspaceId)
            .OrderByDescending(x => x.Id)
            .Take(20)
            .ToListAsync();
        results.Reverse();
        return results;
    }

    /// <summary>The tables of a response. With several responses, the name of the request comes first.</summary>
    protected static List<WorkTable> TablesOf(DprmAcquisitionResult result, int resultCount)
    {
        var tables = TableExtractor.FromContent(result.Content);
        if (resultCount > 1)
        {
            foreach (var table in tables) table.Name = $"{result.RequestName} / {table.Name}";
        }
        return tables;
    }
}
