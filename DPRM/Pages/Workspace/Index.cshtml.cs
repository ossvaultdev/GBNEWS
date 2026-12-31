using GBNews_PRJ1.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBNews_PRJ1.Pages.Workspace;

/// <summary>The page of the user: four frames, for the header, the workspaces, the functions and the footer.</summary>
public class IndexModel(ApplicationDbContext db, UserManager<ApplicationUser> users) : WorkspacePageModel(db, users)
{
    public static readonly string[] Stages = ["Home", "Acquisition", "Transformation", "Exploitation"];

    [BindProperty(SupportsGet = true)]
    public string Stage { get; set; } = "Home";

    public async Task<IActionResult> OnGetAsync()
    {
        Stage = Stages.FirstOrDefault(x => x.Equals(Stage, StringComparison.OrdinalIgnoreCase)) ?? "Home";
        if (!await LoadWorkspaceAsync())
        {
            var userId = Users.GetUserId(User);
            Workspace = await Db.DprmWorkspaces
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();
            WorkspaceId = Workspace?.Id ?? 0;
        }

        if (Workspace is null) Stage = "Home";
        else RememberWorkspace(Workspace.Id);
        return Page();
    }
}
