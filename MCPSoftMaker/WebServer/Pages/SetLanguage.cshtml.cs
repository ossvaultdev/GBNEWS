using MCPSoftMaker.WebServer.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MCPSoftMaker.WebServer.Pages;

public sealed class SetLanguageModel : PageModel
{
    /// <summary>Stores the chosen culture in a cookie and returns to the page it came from.</summary>
    public IActionResult OnPost(string culture, string? returnUrl)
    {
        if (!Translations.Cultures.Contains(culture))
            culture = "en";

        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
            });

        // Only ever redirect inside this site.
        if (string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
            returnUrl = "/";
        return LocalRedirect(returnUrl);
    }
}
