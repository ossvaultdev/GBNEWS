using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GBNews_PRJ1.Pages;

[AllowAnonymous]
public class LegalModel : PageModel
{
    public string ReturnUrl { get; private set; } = "/";
    public bool Declined { get; private set; }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = Safe(returnUrl);
    }

    public IActionResult OnPostAccept(string? returnUrl = null)
    {
        Response.Cookies.Append(LegalNotice.CookieName, LegalNotice.Version, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
        });
        return LocalRedirect(Safe(returnUrl));
    }

    public IActionResult OnPostDecline()
    {
        Response.Cookies.Delete(LegalNotice.CookieName);
        Declined = true;
        ReturnUrl = "/";
        return Page();
    }

    private string Safe(string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : "/";
}
