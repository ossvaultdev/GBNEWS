namespace MCPSoftMaker.WebServer.Services;

/// <summary>
/// The store's settings, read from <c>appsettings.json</c> under "Store" or
/// from environment variables (e.g. <c>Store__Stripe__SecretKey</c>). No secret
/// is ever committed: keys and account details are supplied by the server it
/// runs on.
/// </summary>
public sealed class StoreOptions
{
    /// <summary>The price in the currency's smallest unit. 100 = $1.00.</summary>
    public long PriceCents { get; set; } = 100;

    /// <summary>ISO currency code.</summary>
    public string Currency { get; set; } = "usd";

    /// <summary>Where the paid, full version is downloaded from.</summary>
    public string FullDownloadUrl { get; set; } = "https://github.com/ossvaultdev/GBNEWS/releases";

    /// <summary>Where the free demo is downloaded from.</summary>
    public string DemoDownloadUrl { get; set; } = "https://github.com/ossvaultdev/GBNEWS";

    /// <summary>The version string of the legal terms a customer must accept.</summary>
    public string LegalVersion { get; set; } = "2026-12";

    /// <summary>The SQLite file that stores every customer and order.</summary>
    public string DatabasePath { get; set; } = "store.db";

    public StripeOptions Stripe { get; set; } = new();
    public PayPalOptions PayPal { get; set; } = new();
    public BankOptions Bank { get; set; } = new();

    /// <summary>The price shown to people, e.g. "$1".</summary>
    public string DisplayPrice => Currency.ToLowerInvariant() switch
    {
        "usd" => "$" + Whole,
        "eur" => Whole + " €",
        "gbp" => "£" + Whole,
        "chf" => "CHF " + Whole,
        _ => Whole + " " + Currency.ToUpperInvariant(),
    };

    private string Whole =>
        PriceCents % 100 == 0 ? (PriceCents / 100).ToString()
                              : (PriceCents / 100m).ToString("0.00");

    /// <summary>The payment methods the server is configured to accept.</summary>
    public IReadOnlyList<string> EnabledMethods
    {
        get
        {
            var list = new List<string>();
            if (Stripe.Enabled) list.Add("stripe");
            if (PayPal.Enabled) list.Add("paypal");
            if (Bank.Enabled) list.Add("iban");
            return list;
        }
    }

    /// <summary>With no real method configured, the store runs in demo mode.</summary>
    public bool DemoMode => EnabledMethods.Count == 0;
}

public sealed class StripeOptions
{
    public string SecretKey { get; set; } = "";
    public bool Enabled => SecretKey.Length > 0;
}

public sealed class PayPalOptions
{
    /// <summary>The PayPal business account email that receives the payment.</summary>
    public string BusinessEmail { get; set; } = "";

    /// <summary>Optional PayPal.Me handle, used if the business email is not set.</summary>
    public string PayPalMe { get; set; } = "";

    public bool Enabled => BusinessEmail.Length > 0 || PayPalMe.Length > 0;
}

public sealed class BankOptions
{
    public string AccountHolder { get; set; } = "";
    public string Iban { get; set; } = "";
    public string Bic { get; set; } = "";
    public string BankName { get; set; } = "";
    public bool Enabled => Iban.Length > 0;
}
