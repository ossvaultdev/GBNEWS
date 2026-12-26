using System.Security.Claims;
using MCPSoftMaker.WebServer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace MCPSoftMaker.WebServer.Pages;

public sealed class AccountModel : PageModel
{
    private readonly Database _db;
    private readonly StoreOptions _store;

    public AccountModel(Database db, IOptions<StoreOptions> store)
    {
        _db = db;
        _store = store.Value;
    }

    public Customer? Customer { get; private set; }
    public IReadOnlyList<Order> Orders { get; private set; } = Array.Empty<Order>();
    public bool Owns { get; private set; }
    public string FullDownloadUrl => _store.FullDownloadUrl;
    public string DemoDownloadUrl => _store.DemoDownloadUrl;
    public string Price => _store.DisplayPrice;

    public IActionResult OnGet()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (id is null) return RedirectToPage("/Login");

        Customer = _db.FindCustomer(id);
        if (Customer is null) return RedirectToPage("/Login");

        Orders = _db.OrdersOf(id);
        Owns = _db.HasPaidOrder(id);
        return Page();
    }
}
