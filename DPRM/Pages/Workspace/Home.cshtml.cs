using GBNews_PRJ1.Data;
using Microsoft.AspNetCore.Identity;

namespace GBNews_PRJ1.Pages.Workspace;

public class HomeModel(ApplicationDbContext db, UserManager<ApplicationUser> users) : WorkspacePageModel(db, users)
{
    public Task OnGetAsync() => LoadWorkspaceAsync();
}
