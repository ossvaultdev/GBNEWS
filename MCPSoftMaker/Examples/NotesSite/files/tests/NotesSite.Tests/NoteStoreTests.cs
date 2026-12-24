using NotesSite;
using Xunit;

namespace NotesSite.Tests;

public class NoteStoreTests
{
    [Fact]
    public void Notes_are_saved_found_changed_and_deleted()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var store = new NoteStore(Path.Combine(folder.FullName, "notes.json"));
            var note = new Note(Guid.NewGuid(), "Shopping", "Bread", DateTime.UtcNow);
            store.Save(note);
            store.Save(new Note(Guid.NewGuid(), "Work", "Report", DateTime.UtcNow));
            Assert.Equal("Shopping", Assert.Single(store.Search("bread")).Title);
            store.Save(note with { Text = "Milk" });
            Assert.Equal("Milk", store.Find(note.Id)!.Text);
            store.Delete(note.Id);
            Assert.Equal("Work", Assert.Single(store.Search()).Title);
        }
        finally
        {
            folder.Delete(true);
        }
    }
}
