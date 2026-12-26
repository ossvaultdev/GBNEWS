using Microsoft.Extensions.Options;

namespace MCPSoftMaker.WebServer.Services;

/// <summary>What the Buy page should do after an order is started.</summary>
public enum CheckoutAction
{
    /// <summary>Send the buyer to an external page (Stripe or PayPal).</summary>
    Redirect,
    /// <summary>Show bank-transfer instructions; the order stays pending.</summary>
    ShowBankInstructions,
    /// <summary>Demo order: already "paid", go straight to the download.</summary>
    Done,
}

public sealed record CheckoutResult(CheckoutAction Action, string? Url, Order Order);

public interface IPaymentGateway
{
    /// <summary>
    /// Start a payment for one license, in the method the customer chose.
    /// </summary>
    Task<CheckoutResult> StartAsync(Customer customer, string method, string successUrl, string cancelUrl, CancellationToken token);
}

/// <summary>
/// Handles the three payment methods without bundling any payment SDK:
/// Stripe (a plain HTTPS call to Checkout), PayPal (a redirect to the seller's
/// business account or PayPal.Me) and bank transfer (the seller's IBAN with a
/// reference). With none configured it records a demo order.
/// </summary>
public sealed class PaymentGateway : IPaymentGateway
{
    private readonly StoreOptions _store;
    private readonly Database _db;
    private readonly IHttpClientFactory _http;

    public PaymentGateway(IOptions<StoreOptions> store, Database db, IHttpClientFactory http)
    {
        _store = store.Value;
        _db = db;
        _http = http;
    }

    public async Task<CheckoutResult> StartAsync(Customer customer, string method, string successUrl, string cancelUrl, CancellationToken token)
    {
        if (_store.DemoMode)
        {
            var demo = _db.CreateOrder(customer.Id, "demo", _store.PriceCents, _store.Currency, "paid", "");
            return new CheckoutResult(CheckoutAction.Done, null, demo);
        }

        if (!_store.EnabledMethods.Contains(method))
            method = _store.EnabledMethods[0];

        return method switch
        {
            "stripe" => await StripeAsync(customer, successUrl, cancelUrl, token),
            "paypal" => PayPal(customer),
            "iban" => Bank(customer),
            _ => Bank(customer),
        };
    }

    private async Task<CheckoutResult> StripeAsync(Customer customer, string successUrl, string cancelUrl, CancellationToken token)
    {
        var order = _db.CreateOrder(customer.Id, "stripe", _store.PriceCents, _store.Currency, "pending", "");
        var form = new List<KeyValuePair<string, string>>
        {
            new("mode", "payment"),
            new("success_url", successUrl),
            new("cancel_url", cancelUrl),
            new("client_reference_id", order.Id),
            new("customer_email", customer.Email),
            new("line_items[0][quantity]", "1"),
            new("line_items[0][price_data][currency]", _store.Currency),
            new("line_items[0][price_data][unit_amount]", _store.PriceCents.ToString()),
            new("line_items[0][price_data][product_data][name]", "MCPSoftMaker license"),
        };

        using var client = _http.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.stripe.com/v1/checkout/sessions")
        {
            Content = new FormUrlEncodedContent(form),
        };
        request.Headers.Add("Authorization", "Bearer " + _store.Stripe.SecretKey);

        using var response = await client.SendAsync(request, token);
        var body = await response.Content.ReadAsStringAsync(token);
        response.EnsureSuccessStatusCode();

        using var json = System.Text.Json.JsonDocument.Parse(body);
        var url = json.RootElement.GetProperty("url").GetString();
        return new CheckoutResult(CheckoutAction.Redirect, url, order);
    }

    private CheckoutResult PayPal(Customer customer)
    {
        var order = _db.CreateOrder(customer.Id, "paypal", _store.PriceCents, _store.Currency, "pending", "");
        var amount = (_store.PriceCents / 100m).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        string url;
        if (_store.PayPal.BusinessEmail.Length > 0)
        {
            var q = new Dictionary<string, string>
            {
                ["cmd"] = "_xclick",
                ["business"] = _store.PayPal.BusinessEmail,
                ["item_name"] = "MCPSoftMaker license",
                ["amount"] = amount,
                ["currency_code"] = _store.Currency.ToUpperInvariant(),
                ["custom"] = order.Id,
            };
            url = "https://www.paypal.com/cgi-bin/webscr?" +
                  string.Join("&", q.Select(kv => $"{kv.Key}={Uri.EscapeDataString(kv.Value)}"));
        }
        else
        {
            url = $"https://www.paypal.com/paypalme/{Uri.EscapeDataString(_store.PayPal.PayPalMe)}/{amount}";
        }
        return new CheckoutResult(CheckoutAction.Redirect, url, order);
    }

    private CheckoutResult Bank(Customer customer)
    {
        // A short, human-friendly reference the buyer puts on the transfer.
        var reference = "MSM-" + customer.Id[..6].ToUpperInvariant();
        var order = _db.CreateOrder(customer.Id, "iban", _store.PriceCents, _store.Currency, "pending", reference);
        return new CheckoutResult(CheckoutAction.ShowBankInstructions, null, order);
    }
}
