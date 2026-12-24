using ContactsApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ContactStore>();

var app = builder.Build();
app.MapGet("/api/status", () => new Status(AppInfo.Name, "ok"));

var contacts = app.MapGroup("/api/contacts");
contacts.MapGet("/", (ContactStore store, string? search) => store.Search(search));
contacts.MapGet("/{id:int}", (ContactStore store, int id) => store.Find(id) is { } contact ? Results.Ok(contact) : Results.NotFound());
contacts.MapPost("/", (ContactStore store, ContactInput input) =>
{
    if (ContactStore.Check(input) is { Count: > 0 } errors) return Results.ValidationProblem(errors);
    var contact = store.Add(input);
    return Results.Created($"/api/contacts/{contact.Id}", contact);
});
contacts.MapPut("/{id:int}", (ContactStore store, int id, ContactInput input) =>
    ContactStore.Check(input) is { Count: > 0 } errors ? Results.ValidationProblem(errors)
    : store.Change(id, input) is { } contact ? Results.Ok(contact) : Results.NotFound());
contacts.MapDelete("/{id:int}", (ContactStore store, int id) => store.Delete(id) ? Results.NoContent() : Results.NotFound());
app.Run();

internal sealed record Status(string Name, string State);
