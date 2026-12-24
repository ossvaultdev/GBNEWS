using BooksApi;
using Xunit;

namespace BooksApi.Tests;

public class LibraryTests
{
    [Fact]
    public void A_book_is_lent_to_one_person_at_a_time()
    {
        var library = new Library();
        var book = library.Add(new BookInput { Title = "Emma", Writer = "Jane Austen", Year = 1815 });
        Assert.Equal(LoanResult.Refused, library.Return(book.Id));
        Assert.Equal(LoanResult.Done, library.Lend(book.Id, "Ada"));
        Assert.Equal(LoanResult.Refused, library.Lend(book.Id, "Alan"));
        Assert.Empty(library.List(null, true, 1, 20));
        Assert.Equal(LoanResult.Done, library.Return(book.Id));
        Assert.Single(library.List("austen", true, 1, 20));
        Assert.Equal(LoanResult.Unknown, library.Lend(99, "Ada"));
    }
}
