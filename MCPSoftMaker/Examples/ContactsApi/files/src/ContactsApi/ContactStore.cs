using System.Collections.Concurrent;
using System.Net.Mail;

namespace ContactsApi;

public sealed record ContactInput(string? Name, string? Email, string? Phone);
public sealed record Contact(int Id, string Name, string Email, string Phone);

/// <summary>Holds the contacts in memory: they are lost when the server stops. Replace it with a database for real use.</summary>
public sealed class ContactStore
{
    private readonly ConcurrentDictionary<int, Contact> _contacts = new();
    private int _last;

    public IEnumerable<Contact> Search(string? words) => _contacts.Values
        .Where(c => string.IsNullOrWhiteSpace(words) || $"{c.Name} {c.Email}".Contains(words.Trim(), StringComparison.OrdinalIgnoreCase))
        .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase);

    public Contact? Find(int id) => _contacts.GetValueOrDefault(id);

    public Contact Add(ContactInput input) => Put(Interlocked.Increment(ref _last), input);

    public Contact? Change(int id, ContactInput input) => _contacts.ContainsKey(id) ? Put(id, input) : null;

    public bool Delete(int id) => _contacts.TryRemove(id, out _);

    /// <summary>The errors by field, in the form that an API returns.</summary>
    public static Dictionary<string, string[]> Check(ContactInput input)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(input.Name) || input.Name.Length > 100) errors["name"] = ["Enter a name of 1 to 100 characters."];
        if (!MailAddress.TryCreate(input.Email, out _)) errors["email"] = ["Enter an e-mail address."];
        return errors;
    }

    private Contact Put(int id, ContactInput input) => _contacts[id] = new Contact(id, input.Name!.Trim(), input.Email!.Trim(), input.Phone?.Trim() ?? "");
}
