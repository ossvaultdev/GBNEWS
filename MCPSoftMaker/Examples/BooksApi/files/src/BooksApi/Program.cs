using BooksApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<Library>();

var app = builder.Build();
app.MapControllers();
app.Run();
