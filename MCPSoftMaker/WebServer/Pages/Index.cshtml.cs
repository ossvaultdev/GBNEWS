using MCPSoftMaker.WebServer.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace MCPSoftMaker.WebServer.Pages;

public sealed class IndexModel : PageModel
{
    public string Price { get; private set; } = "$1";

    public IndexModel(IOptions<StoreOptions> store) => Price = store.Value.DisplayPrice;

    public void OnGet() { }
}
