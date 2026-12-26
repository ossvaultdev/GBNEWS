using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using MCPSoftMaker.WebServer.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MCPSoftMaker.WebServer.Pages;

public sealed class LoginModel : PageModel
{
    private readonly Database _db;
    private readonly Loc _loc;

    public LoginModel(Database db, Loc loc)
    {
        _db = db;
        _loc = loc;
    }

    [BindProperty, Required, EmailAddress] public string Email { get; set; } = "";
    [BindProperty, Required] public string Password { get; set; } = "";
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

    public string? Error { get; private set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var customer = _db.VerifyLogin(Email, Password);
        if (customer is null)
        {
            Error = _loc["login_failed"];
            return Page();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, customer.Id),
            new(ClaimTypes.Email, customer.Email),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        var target = !string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "/Account";
        return Redirect(target);
    }
}
