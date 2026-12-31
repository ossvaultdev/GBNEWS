using GBNews_PRJ1.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GBNews_PRJ1.Pages.Workspace.Frames;

public class HeaderModel(ApplicationDbContext db, UserManager<ApplicationUser> users) : WorkspacePageModel(db, users)
{
    [BindProperty(SupportsGet = true)]
    public string Stage { get; set; } = "Home";

    public Task OnGetAsync() => LoadWorkspaceAsync();
}
