using MCPSoftMaker.Core;

namespace MCPSoftMaker.Tests;

public class ImportTests
{
    private static string MakeExternal(string root, Action<string> fill)
    {
        var folder = Path.Combine(root, "external");
        Directory.CreateDirectory(folder);
        fill(folder);
        return folder;
    }

    private static void Write(string folder, string relative, string content)
    {
        var path = Path.Combine(folder, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }

    [Fact]
    public void Inspect_recognizes_a_Flask_project()
    {
        using var workspace = new TemporaryWorkspace();
        var folder = MakeExternal(workspace.Folder, external =>
        {
            Write(external, "requirements.txt", "flask==3.0\njinja2\n");
            Write(external, "app.py", "from flask import Flask\napp = Flask(__name__)\n");
            Write(external, "templates/index.html", "<h1>Hello</h1>");
            Write(external, ".env", "SECRET=should-not-be-copied");
            Write(external, "bin/junk.txt", "build output");
        });

        var found = ImportService.Inspect(folder);

        Assert.Equal(ImportVerdict.Compatible, found.Verdict);
        Assert.Equal("python", found.Language);
        Assert.Equal("flask", found.Framework);
        Assert.Equal(ProjectType.WebServer, found.Type);
        Assert.True(found.CanImport);
        Assert.Contains(found.Secrets, s => s.EndsWith(".env", StringComparison.Ordinal));
        // The secret and the build folder are not counted as source files to copy.
        Assert.DoesNotContain("build output", string.Join('\n', found.Reasons));
    }

    [Theory]
    [InlineData("package.json", "{ \"dependencies\": { \"react\": \"18\" } }", "typescript", "react", ProjectType.WebServer)]
    [InlineData("Cargo.toml", "[dependencies]\naxum = \"0.7\"\n", "rust", "axum", ProjectType.WebApi)]
    [InlineData("pom.xml", "<project><dependencies><artifactId>spring-boot-starter-web</artifactId></dependencies></project>", "java", "spring-api", ProjectType.WebApi)]
    public void Inspect_recognizes_languages(string marker, string content, string language, string framework, ProjectType type)
    {
        using var workspace = new TemporaryWorkspace();
        var folder = MakeExternal(workspace.Folder, external => Write(external, marker, content));
        var found = ImportService.Inspect(folder);
        Assert.Equal(language, found.Language);
        Assert.Equal(framework, found.Framework);
        Assert.Equal(type, found.Type);
    }

    [Fact]
    public void Inspect_refuses_an_unknown_language()
    {
        using var workspace = new TemporaryWorkspace();
        var folder = MakeExternal(workspace.Folder, external => Write(external, "main.go", "package main\nfunc main() {}\n"));
        var found = ImportService.Inspect(folder);
        Assert.Equal(ImportVerdict.Incompatible, found.Verdict);
        Assert.False(found.CanImport);
        Assert.Equal("", found.Language);
    }

    [Fact]
    public async Task Import_copies_the_program_without_its_secrets_and_records_it()
    {
        using var workspace = new TemporaryWorkspace();
        var folder = MakeExternal(workspace.Folder, external =>
        {
            Write(external, "requirements.txt", "flask\n");
            Write(external, "app.py", "print('hi')\n");
            Write(external, ".env", "SECRET=1");
            Write(external, "node_modules/left/out.js", "ignored");
        });
        var found = ImportService.Inspect(folder);
        var imports = new ImportService(workspace.Projects);

        var created = await imports.ImportAsync(new ImportOptions
        {
            SourceFolder = folder, Name = "Adopted", ParentFolder = Path.Combine(workspace.Folder, "projects"),
            Language = found.Language, Framework = found.Framework, Type = found.Type, AutoSync = false
        });

        var project = created.Project;
        Assert.Equal("python", project.Language);
        Assert.Equal("flask", project.Framework);
        Assert.True(File.Exists(Path.Combine(project.Folder, "app.py")));
        Assert.True(File.Exists(Path.Combine(project.Folder, "requirements.txt")));
        Assert.False(File.Exists(Path.Combine(project.Folder, ".env")));
        Assert.False(Directory.Exists(Path.Combine(project.Folder, "node_modules")));
        Assert.True(Directory.Exists(Path.Combine(project.Folder, ".git")));
        Assert.Contains(workspace.Store.Projects(), p => p.Id == project.Id);
        // A clean commit was made.
        Assert.Equal("", await TemporaryWorkspace.GitAsync(project.Folder, "status", "--porcelain"));
    }

    [Fact]
    public async Task Import_refuses_to_write_over_the_source_folder()
    {
        using var workspace = new TemporaryWorkspace();
        var folder = MakeExternal(workspace.Folder, external => Write(external, "requirements.txt", "flask\n"));
        var imports = new ImportService(workspace.Projects);
        await Assert.ThrowsAsync<InvalidOperationException>(() => imports.ImportAsync(new ImportOptions
        {
            SourceFolder = folder, Name = "external", ParentFolder = workspace.Folder,
            Language = "python", Framework = "flask", Type = ProjectType.WebServer, AutoSync = false
        }));
    }
}
