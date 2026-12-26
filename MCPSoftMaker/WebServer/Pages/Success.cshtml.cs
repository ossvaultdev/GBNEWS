using System.Security.Claims;
using MCPSoftMaker.WebServer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace MCPSoftMaker.WebServer.Pages;

public sealed class SuccessModel : PageModel
{
    private readonly Database _db;
    private readonly StoreOptions _store;

    public SuccessModel(Database db, IOptions<StoreOptions> store)
    {
        _db = db;
        _store = store.Value;
    }

    public Order? Order { get; private set; }
    public bool Demo { get; private set; }
    public string DownloadUrl => _store.FullDownloadUrl;

    public IActionResult OnGet(string? order)
    {
        Demo = _store.DemoMode;

        if (!string.IsNullOrEmpty(order))
        {
            var found = _db.FindOrder(order);
            // The buyer is back from the payment page (or this is a demo order):
            // record the payment and hand over the license. A production server
            // would confirm this from a Stripe/PayPal webhook, not the return URL.
            if (found is { IsPaid: false } && found.Method is "stripe" or "paypal" or "demo")
                found = _db.MarkPaid(order);
            Order = found;
        }

        return Page();
    }
}
