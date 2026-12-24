using MCPSoftMaker.Core;

namespace MCPSoftMaker.Tests;

/// <summary>A database and a folder of their own, deleted after the test.</summary>
public sealed class TemporaryWorkspace : IDisposable
{
    public TemporaryWorkspace()
    {
        Folder = Directory.CreateTempSubdirectory("softmaker-").FullName;
        Store = new MetadataStore(Path.Combine(Folder, "metadata.db"));
        Design = new DesignService(Store);
        Projects = new ProjectService(Design);
    }

    public string Folder { get; }
    public MetadataStore Store { get; }
    public DesignService Design { get; }
    public ProjectService Projects { get; }

    public NewProjectOptions Options(string name, string framework, ProjectType type, string language = "csharp") => new()
    {
        Name = name, ParentFolder = Path.Combine(Folder, "projects"), Framework = framework, Type = type,
        Language = language, InstallExtensions = false
    };

    public async Task<SoftProject> CreateAsync(string name = "Sample", string framework = "avalonia", ProjectType type = ProjectType.Gui) =>
        (await Projects.CreateAsync(Options(name, framework, type))).Project;

    public static async Task<string> GitAsync(string folder, params string[] arguments)
    {
        var result = await ProcessRunner.RunAsync("git", arguments, folder);
        Assert.True(result.Success, result.Message);
        return result.Output.Trim();
    }

    public void Dispose()
    {
        Store.Dispose();
        // Git marks its files as read-only.
        foreach (var file in Directory.EnumerateFiles(Folder, "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(file, FileAttributes.Normal);
        }
        // Windows holds the file of a program for a moment after its end.
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                Directory.Delete(Folder, true);
                return;
            }
            catch (Exception exception) when (attempt < 20 && exception is IOException or UnauthorizedAccessException)
            {
                Thread.Sleep(500);
            }
        }
    }
}
