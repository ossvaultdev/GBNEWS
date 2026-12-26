using System.Security.Cryptography;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;

namespace MCPSoftMaker.WebServer.Services;

public sealed record Customer(string Id, string Email, string Country, string AcceptedLegal, DateTimeOffset Created);

public sealed record Order(
    string Id, string CustomerId, string Method, long AmountCents, string Currency,
    string Status, string License, string Reference, DateTimeOffset Created, DateTimeOffset? Paid)
{
    public bool IsPaid => Status == "paid";
}

/// <summary>
/// Stores every customer and every order in a SQLite database, so the full
/// version can only be downloaded by someone who has registered and paid.
/// Passwords are kept as a PBKDF2 hash with a per-customer salt, never in clear.
/// </summary>
public sealed class Database
{
    private readonly string _connectionString;

    public Database(IOptions<StoreOptions> store, IWebHostEnvironment env)
    {
        var path = store.Value.DatabasePath;
        if (!Path.IsPathRooted(path))
            path = Path.Combine(env.ContentRootPath, path);
        _connectionString = new SqliteConnectionStringBuilder { DataSource = path }.ToString();
        Initialize();
    }

    private SqliteConnection Open()
    {
        var c = new SqliteConnection(_connectionString);
        c.Open();
        return c;
    }

    private void Initialize()
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS customers (
                Id TEXT PRIMARY KEY,
                Email TEXT NOT NULL UNIQUE COLLATE NOCASE,
                PasswordHash TEXT NOT NULL,
                PasswordSalt TEXT NOT NULL,
                Country TEXT NOT NULL DEFAULT '',
                AcceptedLegal TEXT NOT NULL DEFAULT '',
                Created TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS orders (
                Id TEXT PRIMARY KEY,
                CustomerId TEXT NOT NULL,
                Method TEXT NOT NULL,
                AmountCents INTEGER NOT NULL,
                Currency TEXT NOT NULL,
                Status TEXT NOT NULL,
                License TEXT NOT NULL,
                Reference TEXT NOT NULL DEFAULT '',
                Created TEXT NOT NULL,
                Paid TEXT
            );
            """;
        cmd.ExecuteNonQuery();
    }

    // ---- Customers --------------------------------------------------------

    public bool EmailTaken(string email)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT 1 FROM customers WHERE Email = $e LIMIT 1";
        cmd.Parameters.AddWithValue("$e", email);
        return cmd.ExecuteScalar() is not null;
    }

    public Customer CreateCustomer(string email, string password, string country, string acceptedLegal)
    {
        var (hash, salt) = HashPassword(password);
        var id = NewId();
        var created = DateTimeOffset.UtcNow;
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            INSERT INTO customers (Id, Email, PasswordHash, PasswordSalt, Country, AcceptedLegal, Created)
            VALUES ($id, $e, $h, $s, $country, $legal, $created)
            """;
        cmd.Parameters.AddWithValue("$id", id);
        cmd.Parameters.AddWithValue("$e", email);
        cmd.Parameters.AddWithValue("$h", hash);
        cmd.Parameters.AddWithValue("$s", salt);
        cmd.Parameters.AddWithValue("$country", country);
        cmd.Parameters.AddWithValue("$legal", acceptedLegal);
        cmd.Parameters.AddWithValue("$created", created.ToString("o"));
        cmd.ExecuteNonQuery();
        return new Customer(id, email, country, acceptedLegal, created);
    }

    public Customer? VerifyLogin(string email, string password)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT Id, Email, PasswordHash, PasswordSalt, Country, AcceptedLegal, Created FROM customers WHERE Email = $e";
        cmd.Parameters.AddWithValue("$e", email);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        var hash = r.GetString(2);
        var salt = r.GetString(3);
        if (!CheckPassword(password, hash, salt)) return null;
        return new Customer(r.GetString(0), r.GetString(1), r.GetString(4), r.GetString(5), DateTimeOffset.Parse(r.GetString(6)));
    }

    public Customer? FindCustomer(string id)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT Id, Email, Country, AcceptedLegal, Created FROM customers WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new Customer(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), DateTimeOffset.Parse(r.GetString(4)));
    }

    // ---- Orders -----------------------------------------------------------

    public Order CreateOrder(string customerId, string method, long amountCents, string currency, string status, string reference)
    {
        var id = NewId();
        var license = "MSM-" + Guid.NewGuid().ToString("N")[..16].ToUpperInvariant();
        var created = DateTimeOffset.UtcNow;
        DateTimeOffset? paid = status == "paid" ? created : null;
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            INSERT INTO orders (Id, CustomerId, Method, AmountCents, Currency, Status, License, Reference, Created, Paid)
            VALUES ($id, $cid, $m, $a, $cur, $st, $lic, $ref, $created, $paid)
            """;
        cmd.Parameters.AddWithValue("$id", id);
        cmd.Parameters.AddWithValue("$cid", customerId);
        cmd.Parameters.AddWithValue("$m", method);
        cmd.Parameters.AddWithValue("$a", amountCents);
        cmd.Parameters.AddWithValue("$cur", currency);
        cmd.Parameters.AddWithValue("$st", status);
        cmd.Parameters.AddWithValue("$lic", license);
        cmd.Parameters.AddWithValue("$ref", reference);
        cmd.Parameters.AddWithValue("$created", created.ToString("o"));
        cmd.Parameters.AddWithValue("$paid", (object?)paid?.ToString("o") ?? DBNull.Value);
        cmd.ExecuteNonQuery();
        return new Order(id, customerId, method, amountCents, currency, status, license, reference, created, paid);
    }

    public Order? FindOrder(string id)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT Id, CustomerId, Method, AmountCents, Currency, Status, License, Reference, Created, Paid FROM orders WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Read(r) : null;
    }

    public Order MarkPaid(string id)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "UPDATE orders SET Status = 'paid', Paid = $p WHERE Id = $id AND Status <> 'paid'";
        cmd.Parameters.AddWithValue("$p", DateTimeOffset.UtcNow.ToString("o"));
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
        return FindOrder(id)!;
    }

    public IReadOnlyList<Order> OrdersOf(string customerId)
    {
        var list = new List<Order>();
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT Id, CustomerId, Method, AmountCents, Currency, Status, License, Reference, Created, Paid FROM orders WHERE CustomerId = $cid ORDER BY Created DESC";
        cmd.Parameters.AddWithValue("$cid", customerId);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(Read(r));
        return list;
    }

    public bool HasPaidOrder(string customerId)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT 1 FROM orders WHERE CustomerId = $cid AND Status = 'paid' LIMIT 1";
        cmd.Parameters.AddWithValue("$cid", customerId);
        return cmd.ExecuteScalar() is not null;
    }

    private static Order Read(SqliteDataReader r) => new(
        r.GetString(0), r.GetString(1), r.GetString(2), r.GetInt64(3), r.GetString(4),
        r.GetString(5), r.GetString(6), r.GetString(7), DateTimeOffset.Parse(r.GetString(8)),
        r.IsDBNull(9) ? null : DateTimeOffset.Parse(r.GetString(9)));

    // ---- Passwords --------------------------------------------------------

    private static string NewId() => Guid.NewGuid().ToString("N");

    private static (string hash, string salt) HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120_000, HashAlgorithmName.SHA256, 32);
        return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
    }

    private static bool CheckPassword(string password, string hash, string salt)
    {
        var expected = Convert.FromBase64String(hash);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(salt), 120_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}
