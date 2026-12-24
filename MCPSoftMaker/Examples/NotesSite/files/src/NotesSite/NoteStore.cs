using System.Text.Json;

namespace NotesSite;

public sealed record Note(Guid Id, string Title, string Text, DateTime ChangedAt);

/// <summary>Keeps the notes in a JSON file. One lock is enough for a small site.</summary>
public sealed class NoteStore(string path)
{
    private readonly Lock _lock = new();

    public IReadOnlyList<Note> Search(string? words = null)
    {
        lock (_lock)
        {
            return Load().Where(n => string.IsNullOrWhiteSpace(words) || $"{n.Title} {n.Text}".Contains(words.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(n => n.ChangedAt).ToArray();
        }
    }

    public Note? Find(Guid id) => Search().FirstOrDefault(n => n.Id == id);

    public void Save(Note note) => Change(notes =>
    {
        notes.RemoveAll(n => n.Id == note.Id);
        notes.Add(note);
    });

    public void Delete(Guid id) => Change(notes => notes.RemoveAll(n => n.Id == id));

    private void Change(Action<List<Note>> change)
    {
        lock (_lock)
        {
            var notes = Load();
            change(notes);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(notes));
            File.Move(path + ".tmp", path, true);
        }
    }

    private List<Note> Load() => File.Exists(path) ? JsonSerializer.Deserialize<List<Note>>(File.ReadAllText(path)) ?? [] : [];
}
