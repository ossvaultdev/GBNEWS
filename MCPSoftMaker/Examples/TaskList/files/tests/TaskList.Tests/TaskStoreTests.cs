using TaskList;
using Xunit;

namespace TaskList.Tests;

public class TaskStoreTests
{
    [Fact]
    public void Saved_tasks_are_read_again()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var store = new TaskStore(Path.Combine(folder.FullName, "data", "tasks.json"));
            Assert.Empty(store.Load());
            store.Save([new TaskItem { Title = "Write", IsDone = true }, new TaskItem { Title = "Test" }]);
            var tasks = store.Load();
            Assert.Equal(["Write", "Test"], tasks.Select(t => t.Title));
            Assert.True(tasks[0].IsDone);
        }
        finally
        {
            folder.Delete(true);
        }
    }
}
