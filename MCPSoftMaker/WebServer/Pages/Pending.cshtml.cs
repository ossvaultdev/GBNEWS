using MCPSoftMaker.WebServer.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace MCPSoftMaker.WebServer.Pages;

public sealed class PendingModel : PageModel
{
    private readonly Database _db;
    private readonly StoreOptions _store;

    public PendingModel(Database db, IOptions<StoreOptions> store)
    {
        _db = db;
        _store = store.Value;
    }

    public Order? Order { get; private set; }
    public BankOptions Bank => _store.Bank;
    public string Price => _store.DisplayPrice;

    public void OnGet(string? order)
    {
        if (!string.IsNullOrEmpty(order))
            Order = _db.FindOrder(order);
    }
}
