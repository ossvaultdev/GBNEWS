using System.Security.Claims;
using MCPSoftMaker.WebServer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace MCPSoftMaker.WebServer.Pages;

public sealed class BuyModel : PageModel
{
    private readonly IPaymentGateway _payments;
    private readonly StoreOptions _store;
    private readonly Database _db;

    public BuyModel(IPaymentGateway payments, IOptions<StoreOptions> store, Database db)
    {
        _payments = payments;
        _store = store.Value;
        _db = db;
    }

    public string Price => _store.DisplayPrice;
    public bool DemoMode => _store.DemoMode;
    public IReadOnlyList<string> Methods => _store.EnabledMethods;
    public bool AlreadyOwned { get; private set; }

    [BindProperty]
    public string Method { get; set; } = "";

    public IActionResult OnGet()
    {
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (customerId is null)
            return RedirectToPage("/Register", new { returnUrl = "/Buy" });

        AlreadyOwned = _db.HasPaidOrder(customerId);
        if (Methods.Count > 0) Method = Methods[0];
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken token)
    {
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (customerId is null)
            return RedirectToPage("/Register", new { returnUrl = "/Buy" });

        var customer = _db.FindCustomer(customerId);
        if (customer is null)
            return RedirectToPage("/Login");

        var success = Url.Page("/Success", null, null, Request.Scheme)!;
        var cancel = Url.Page("/Buy", null, null, Request.Scheme)!;

        var result = await _payments.StartAsync(customer, Method, success, cancel, token);

        return result.Action switch
        {
            CheckoutAction.Redirect when result.Url is not null => Redirect(result.Url),
            CheckoutAction.ShowBankInstructions => RedirectToPage("/Pending", new { order = result.Order.Id }),
            _ => RedirectToPage("/Success", new { order = result.Order.Id }),
        };
    }
}
