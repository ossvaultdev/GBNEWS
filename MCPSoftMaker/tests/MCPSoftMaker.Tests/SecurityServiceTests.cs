using MCPSoftMaker.Core;

namespace MCPSoftMaker.Tests;

public sealed class SecurityServiceTests
{
    [Fact]
    public async Task Prepare_writes_the_library_with_the_project_namespace()
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync("Guarded");
        project.Security = "library";
        SecurityService.PrepareProject(project);

        var folder = Path.Combine(project.Folder, "src", "Guarded.Security");
        Assert.True(File.Exists(Path.Combine(folder, "MlKem.cs")));
        Assert.True(File.Exists(Path.Combine(folder, "Crypto.cs")));
        var crypto = await File.ReadAllTextAsync(Path.Combine(folder, "Crypto.cs"));
        Assert.Contains("namespace Guarded.Security;", crypto);
        Assert.DoesNotContain("MCPSoftMaker.Core.Secure", crypto);

        // The program references the library.
        var program = await File.ReadAllTextAsync(Path.Combine(project.Folder, "src", "Guarded", "Guarded.csproj"));
        Assert.Contains("Guarded.Security", program);
    }

    [Fact]
    public async Task Hardening_is_written_only_for_security_projects()
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync("Hardened");
        project.Security = "antitamper";
        SecurityService.PrepareProject(project);

        var props = await File.ReadAllTextAsync(Path.Combine(project.Folder, "Directory.Build.props"));
        Assert.Contains("'$(Configuration)' == 'Release'", props);
        Assert.Contains("<DebugType>none</DebugType>", props);
    }

    [Fact]
    public async Task Obfuscation_hides_strings_and_seal_writes_the_hash()
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync("Hidden");
        project.Security = "obfuscate,antitamper";
        SecurityService.PrepareProject(project);

        var sourceFolder = Path.Combine(project.Folder, "src", "Hidden");
        Directory.CreateDirectory(sourceFolder);
        await File.WriteAllTextAsync(Path.Combine(sourceFolder, "Sample.cs"),
            "class Sample { void M() { var greeting = \"hello there\"; System.Console.WriteLine(greeting); } }\n");

        var hidden = SecurityService.ObfuscateSources(project);
        Assert.True(hidden >= 1);
        var source = await File.ReadAllTextAsync(Path.Combine(sourceFolder, "Sample.cs"));
        Assert.Contains("global::Hidden.Security.Protection.Hidden(\"", source);
        Assert.DoesNotContain("\"hello there\"", source);

        // A second pass makes no further change.
        Assert.Equal(0, SecurityService.ObfuscateSources(project));

        // Seal writes a real hash into the guard.
        var anyAssembly = typeof(SecurityServiceTests).Assembly.Location;
        Assert.True(SecurityService.Seal(project, anyAssembly));
        var protection = await File.ReadAllTextAsync(Path.Combine(project.Folder, "src", "Hidden.Security", "Protection.cs"));
        Assert.DoesNotContain("public const string ExpectedHash = \"\";", protection);
    }
}
