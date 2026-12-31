using GBNews_PRJ1.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static GBNews_PRJ1.Localization.UiText;

namespace GBNews_PRJ1.Pages.Workspace.Frames;

public class NavigationModel(ApplicationDbContext db, UserManager<ApplicationUser> users) : WorkspacePageModel(db, users)
{
    public List<DprmWorkspace> Workspaces { get; private set; } = [];

    public async Task OnGetAsync()
    {
        await LoadWorkspaceAsync();
        var userId = Users.GetUserId(User);
        Workspaces = await Db.DprmWorkspaces
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync(string? name)
    {
        name = name?.Trim().ToUpperInvariant() ?? string.Empty;
        if (name.Length is < 4 or > 15 || name.Any(c => !char.IsLetterOrDigit(c) && c is not '_' and not '-'))
        {
            Tell(T("Use 4-15 characters: letters, digits, '-' or '_'."), isError: true);
            return RedirectToPage("/Workspace/Index");
        }

        var userId = Users.GetUserId(User)!;
        if (await Db.DprmWorkspaces.AnyAsync(x => x.UserId == userId && x.Name == name))
        {
            Tell(T("A workspace with this name already exists."), isError: true);
            return RedirectToPage("/Workspace/Index");
        }

        var workspace = new DprmWorkspace { Name = name, UserId = userId };
        Db.DprmWorkspaces.Add(workspace);
        await Db.SaveChangesAsync();
        return RedirectToPage("/Workspace/Index", new { workspaceId = workspace.Id, stage = "Acquisition" });
    }

    public async Task<IActionResult> OnPostDeleteAsync()
    {
        if (await LoadWorkspaceAsync())
        {
            Db.DprmWorkspaces.Remove(Workspace!);
            await Db.SaveChangesAsync();
            Tell(F("Workspace deleted: {0}", Workspace!.Name));
        }
        return RedirectToPage("/Workspace/Index");
    }
}
