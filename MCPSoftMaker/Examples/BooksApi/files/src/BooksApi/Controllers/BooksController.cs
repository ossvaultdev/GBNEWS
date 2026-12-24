using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace BooksApi.Controllers;

public sealed record Loan([Required, StringLength(100)] string Borrower);

[ApiController]
[Route("api/books")]
public class BooksController(Library library) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<Book> List(string? search, bool? available, [Range(1, 100_000)] int page = 1, [Range(1, 100)] int size = 20) =>
        library.List(search, available, page, size);

    [HttpGet("{id:int}")]
    public ActionResult<Book> Find(int id) => library.Find(id) is { } book ? book : NotFound();

    [HttpPost]
    public ActionResult<Book> Add(BookInput input)
    {
        var book = library.Add(input);
        return CreatedAtAction(nameof(Find), new { id = book.Id }, book);
    }

    [HttpPut("{id:int}/loan")]
    public IActionResult Lend(int id, Loan loan) => Answer(library.Lend(id, loan.Borrower), "This book is already lent.");

    [HttpDelete("{id:int}/loan")]
    public IActionResult Return(int id) => Answer(library.Return(id), "This book is not lent.");

    private IActionResult Answer(LoanResult result, string refusal) => result switch
    {
        LoanResult.Done => NoContent(),
        LoanResult.Unknown => NotFound(),
        _ => Problem(refusal, statusCode: StatusCodes.Status409Conflict)
    };
}
