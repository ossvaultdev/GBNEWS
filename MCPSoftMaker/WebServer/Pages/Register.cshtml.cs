using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using MCPSoftMaker.WebServer.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace MCPSoftMaker.WebServer.Pages;

public sealed class RegisterModel : PageModel
{
    private readonly Database _db;
    private readonly StoreOptions _store;
    private readonly Loc _loc;

    public RegisterModel(Database db, IOptions<StoreOptions> store, Loc loc)
    {
        _db = db;
        _store = store.Value;
        _loc = loc;
    }

    [BindProperty, Required, EmailAddress] public string Email { get; set; } = "";
    [BindProperty, Required, MinLength(8)] public string Password { get; set; } = "";
    [BindProperty] public string Country { get; set; } = "";
    [BindProperty] public bool AcceptLegal { get; set; }
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

    public string? Error { get; private set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();
        if (!AcceptLegal)
        {
            Error = _loc["register_must_accept"];
            return Page();
        }
        if (_db.EmailTaken(Email))
        {
            Error = _loc["register_email_taken"];
            return Page();
        }

        var customer = _db.CreateCustomer(Email, Password, Country ?? "", _store.LegalVersion);
        await SignInAsync(customer);

        return Redirect(SafeReturn());
    }

    private async Task SignInAsync(Customer customer)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, customer.Id),
            new(ClaimTypes.Email, customer.Email),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }

    private string SafeReturn() =>
        !string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "/Buy";
}
