namespace MCPSoftMaker.Tests;

public class SingleInterfaceTests
{
    [Fact]
    public async Task A_second_start_shows_the_first_window()
    {
        using var workspace = new TemporaryWorkspace();
        Assert.True(SingleInterface.TryOpen(workspace.Folder, out var first));
        var shown = new SemaphoreSlim(0);
        var listening = first!.ListenAsync(() => shown.Release());
        for (var i = 0; i < 2; i++)
        {
            Assert.False(await Task.Run(() => SingleInterface.TryOpen(workspace.Folder, out _)));
            Assert.True(await shown.WaitAsync(TimeSpan.FromSeconds(10)));
        }

        // Another folder of data has its own window, and a closed window leaves its place.
        Assert.True(SingleInterface.TryOpen(Path.Combine(workspace.Folder, "other"), out var other));
        other!.Dispose();
        first.Dispose();
        await listening;
        Assert.True(SingleInterface.TryOpen(workspace.Folder, out var next));
        next!.Dispose();
    }
}
