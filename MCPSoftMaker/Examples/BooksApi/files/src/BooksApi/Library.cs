using System.ComponentModel.DataAnnotations;

namespace BooksApi;

public sealed record BookInput
{
    [Required, StringLength(200)] public string Title { get; init; } = "";
    [Required, StringLength(100)] public string Writer { get; init; } = "";
    [Range(1450, 2100)] public int Year { get; init; }
}

public sealed record Book(int Id, string Title, string Writer, int Year, string? Borrower);

public enum LoanResult { Done, Unknown, Refused }

/// <summary>The books and their loans, in memory. The rules are here, not in the controller.</summary>
public sealed class Library
{
    private readonly Lock _lock = new();
    private readonly SortedDictionary<int, Book> _books = [];

    public Book Add(BookInput input)
    {
        lock (_lock)
        {
            var id = _books.Count == 0 ? 1 : _books.Keys.Max() + 1;
            return _books[id] = new Book(id, input.Title.Trim(), input.Writer.Trim(), input.Year, null);
        }
    }

    public Book? Find(int id)
    {
        lock (_lock) return _books.GetValueOrDefault(id);
    }

    public IReadOnlyList<Book> List(string? search, bool? available, int page, int size)
    {
        lock (_lock)
        {
            return _books.Values.Where(b => string.IsNullOrWhiteSpace(search) || $"{b.Title} {b.Writer}".Contains(search, StringComparison.OrdinalIgnoreCase))
                .Where(b => available is null || b.Borrower is null == available)
                .Skip((page - 1) * size).Take(size).ToArray();
        }
    }

    public LoanResult Lend(int id, string borrower) => Change(id, book => book.Borrower is null ? book with { Borrower = borrower } : null);

    public LoanResult Return(int id) => Change(id, book => book.Borrower is not null ? book with { Borrower = null } : null);

    private LoanResult Change(int id, Func<Book, Book?> change)
    {
        lock (_lock)
        {
            if (!_books.TryGetValue(id, out var book)) return LoanResult.Unknown;
            if (change(book) is not { } changed) return LoanResult.Refused;
            _books[id] = changed;
            return LoanResult.Done;
        }
    }
}
