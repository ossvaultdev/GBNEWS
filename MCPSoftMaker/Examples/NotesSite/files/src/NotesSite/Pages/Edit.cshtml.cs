using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NotesSite.Pages;

public class EditModel(NoteStore notes) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid? Id { get; set; }

    [BindProperty, Required, StringLength(100)]
    public string Title { get; set; } = "";

    [BindProperty, StringLength(20_000)]
    public string? Text { get; set; }

    public IActionResult OnGet()
    {
        if (Id is not { } id) return Page();
        if (notes.Find(id) is not { } note) return NotFound();
        (Title, Text) = (note.Title, note.Text);
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        notes.Save(new Note(Id ?? Guid.NewGuid(), Title.Trim(), Text ?? "", DateTime.UtcNow));
        return RedirectToPage("/Index");
    }

    public IActionResult OnPostDelete()
    {
        if (Id is { } id) notes.Delete(id);
        return RedirectToPage("/Index");
    }
}
