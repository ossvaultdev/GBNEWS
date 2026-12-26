using System.Globalization;
using MCPSoftMaker.WebServer.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    // The account pages need a signed-in customer.
    options.Conventions.AuthorizePage("/Account");
});
builder.Services.AddHttpClient();

// Homemade JSON string catalogue, shared by every request.
builder.Services.AddSingleton<Translations>();
// Reads the current request culture when a page asks for a string.
builder.Services.AddScoped<Loc>();

// The store's settings: price, currency and the payment accounts.
builder.Services.Configure<StoreOptions>(builder.Configuration.GetSection("Store"));
builder.Services.AddScoped<IPaymentGateway, PaymentGateway>();
// Every customer and order is kept in a SQLite database.
builder.Services.AddSingleton<Database>();

// Customers sign in with a cookie.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.LogoutPath = "/Logout";
        options.AccessDeniedPath = "/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var cultures = Translations.Cultures.Select(c => new CultureInfo(c)).ToList();
    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = cultures;
    options.SupportedUICultures = cultures;
    // A cookie set by the language picker wins; otherwise the browser's header.
    options.RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new CookieRequestCultureProvider(),
        new AcceptLanguageHeaderRequestCultureProvider(),
    };
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRequestLocalization();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
