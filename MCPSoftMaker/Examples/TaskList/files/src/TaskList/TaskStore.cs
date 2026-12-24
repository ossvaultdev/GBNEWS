using System.Text.Json;

namespace TaskList;

public sealed class TaskItem
{
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }
}

/// <summary>Keeps the tasks in a JSON file.</summary>
public sealed class TaskStore(string path)
{
    public static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppInfo.Name, "tasks.json");

    public List<TaskItem> Load() => File.Exists(path) ? JsonSerializer.Deserialize<List<TaskItem>>(File.ReadAllText(path)) ?? [] : [];

    public void Save(IEnumerable<TaskItem> tasks)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        // Written beside, then moved: a failure in the middle never damages the saved tasks.
        var temporary = path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temporary, path, true);
    }
}
