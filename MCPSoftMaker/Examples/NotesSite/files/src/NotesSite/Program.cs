using NotesSite;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddSingleton(new NoteStore(Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppInfo.Name, "notes.json")));

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
app.Run();
