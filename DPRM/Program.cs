using Microsoft.AspNetCore.Hosting.StaticWebAssets;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using GBNews_PRJ1;
using GBNews_PRJ1.Ai;
using GBNews_PRJ1.Data;
using GBNews_PRJ1.Localization;
using GBNews_PRJ1.Pages.Workspace;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Settings;
using OmniAI.Engines.Services;

var builder = WebApplication.CreateBuilder(args);


StaticWebAssetsLoader.UseStaticWebAssets(builder.Environment, builder.Configuration);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("The DefaultConnection connection string is missing.");
var sqliteConnection = new SqliteConnectionStringBuilder(connectionString);
if (!Path.IsPathRooted(sqliteConnection.DataSource))
{
    sqliteConnection.DataSource = Path.Combine(builder.Environment.ContentRootPath, sqliteConnection.DataSource);
}
var sqliteConnectionString = sqliteConnection.ToString();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(sqliteConnectionString));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddErrorDescriber<AccountErrors>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
    options.Cookie.Name = "GBNews.Auth";
    options.Cookie.HttpOnly = true;
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
});

builder.Services.AddLocalization();
builder.Services.AddRazorPages()
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (_, _) => new UiTextLocalizer());
// The accented letters are written as they are.
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));
builder.Services.AddHttpClient(AcquisitionModel.HttpClientName, client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    // Stop downloading oversized responses instead of buffering them entirely.
    client.MaxResponseContentBufferSize = AcquisitionModel.MaxResponseBytes;
});

// The AI models of the Transformation step, with the engines of OmniAI Studio.
OmniAI.Core.Localization.UiText.FollowsThread = true;
builder.Services.Configure<AiOptions>(builder.Configuration.GetSection("Ai"));
// A language model can think for minutes, and a model of several GB takes longer to arrive.
builder.Services.AddHttpClient(AiWorkshop.HttpClientName, client => client.Timeout = TimeSpan.FromHours(6));
builder.Services.AddSingleton<IOnnxInferenceEngine, OnnxInferenceEngine>();
builder.Services.AddSingleton<AiWorkshop>();
builder.Services.AddSingleton<AiJobs>();
builder.Services.AddSingleton(services =>
{
    var settings = new StudioSettings
    {
        OllamaAddress = services.GetRequiredService<Microsoft.Extensions.Options.IOptions<AiOptions>>().Value.OllamaAddress
    };
    return new OllamaLauncher(
        new OmniAI.Engines.Clients.OllamaClient(services.GetRequiredService<IHttpClientFactory>().CreateClient(AiWorkshop.HttpClientName), settings), settings);
});

var app = builder.Build();

var databaseDirectory = Path.GetDirectoryName(sqliteConnection.DataSource);
if (!string.IsNullOrEmpty(databaseDirectory))
{
    Directory.CreateDirectory(databaseDirectory);
}
await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
    await DatabaseSchemaInitializer.EnsureUserProfileColumnsAsync(dbContext);
    await DatabaseSchemaInitializer.EnsureDprmTablesAsync(dbContext);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRequestLocalization(options =>
{
    string[] cultures = [UiText.English, UiText.French];
    options.SetDefaultCulture(UiText.English).AddSupportedCultures(cultures).AddSupportedUICultures(cultures);
});

app.UseRouting();

// Legal notice gate: until the current notice is accepted (a cookie), every page is
// redirected to /Legal. Only the first use shows it; the cookie then lasts a year.
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? "/";
    static bool IsExempt(string p) =>
        p.StartsWith("/Legal", StringComparison.OrdinalIgnoreCase) ||
        p.StartsWith("/Language", StringComparison.OrdinalIgnoreCase) ||
        p.StartsWith("/Error", StringComparison.OrdinalIgnoreCase) ||
        p.StartsWith("/css", StringComparison.OrdinalIgnoreCase) ||
        p.StartsWith("/js", StringComparison.OrdinalIgnoreCase) ||
        p.StartsWith("/lib", StringComparison.OrdinalIgnoreCase) ||
        p.StartsWith("/_framework", StringComparison.OrdinalIgnoreCase) ||
        p.StartsWith("/favicon", StringComparison.OrdinalIgnoreCase) ||
        p.EndsWith(".css", StringComparison.OrdinalIgnoreCase) ||
        p.EndsWith(".js", StringComparison.OrdinalIgnoreCase);

    if (!IsExempt(path) && context.Request.Cookies[LegalNotice.CookieName] != LegalNotice.Version)
    {
        var returnUrl = context.Request.Path + context.Request.QueryString;
        context.Response.Redirect($"/Legal?returnUrl={Uri.EscapeDataString(returnUrl)}");
        return;
    }

    await next();
});

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

/// <summary>Visible to the tests.</summary>
public partial class Program;
