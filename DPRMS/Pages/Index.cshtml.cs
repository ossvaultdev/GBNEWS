using GBNews_PRJ1.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GBNews_PRJ1.Pages;

public class IndexModel : PageModel
{
    // Not an email address, so the registration page can never create this user name.
    private const string TestUserName = "test-user";
    private const string TestWorkspaceName = "TEST";

    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public IndexModel(
        ApplicationDbContext db,
        UserManager<ApplicationUser> users,
        SignInManager<ApplicationUser> signInManager,
        IWebHostEnvironment environment)
    {
        _db = db;
        _users = users;
        _signInManager = signInManager;
#if DEBUG
        IsTestLoginEnabled = true;
#else
        IsTestLoginEnabled = environment.IsDevelopment();
#endif
    }

    /// <summary>
    /// The test login needs no password: a Release build only offers it in the Development environment.
    /// Never put a Debug build online.
    /// </summary>
    public bool IsTestLoginEnabled { get; }

    public IActionResult OnGet()
    {
        return User.Identity?.IsAuthenticated == true
            ? RedirectToPage("/Workspace/Index")
            : Page();
    }

    public async Task<IActionResult> OnPostTestLoginAsync()
    {
        if (!IsTestLoginEnabled)
        {
            return NotFound();
        }

        var user = await _users.FindByNameAsync(TestUserName);
        if (user is null)
        {
            // Created without a password: the sign-in page cannot open this account.
            user = new ApplicationUser
            {
                UserName = TestUserName,
                Email = "test-user@dprm.invalid",
                FirstName = "Test",
                LastName = "User"
            };
            var result = await _users.CreateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return Page();
            }
        }

        var workspace = await _db.DprmWorkspaces
            .FirstOrDefaultAsync(x => x.UserId == user.Id && x.Name == TestWorkspaceName);
        if (workspace is null)
        {
            workspace = new DprmWorkspace { Name = TestWorkspaceName, UserId = user.Id };
            _db.DprmWorkspaces.Add(workspace);
            await _db.SaveChangesAsync();
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToPage("/Workspace/Index", new { workspaceId = workspace.Id });
    }
}
