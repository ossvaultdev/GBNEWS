using System.Text.Json;

namespace MCPSoftMaker.Core;

/// <summary>Writes the first files of a project: a small program that already starts.</summary>
public static class Scaffolder
{
    private const string Avalonia = "12.2.2";
    private static readonly string Dotnet = $"net{Environment.Version.Major}.0";

    /// <summary>Returns false when the folder already holds a program, whose files are then left alone.</summary>
    public static bool Write(SoftProject project, bool tests, bool ci, bool docker, string storage)
    {
        string[] documents = ["README.md", "LICENSE", "LICENSE.txt", "LICENSE.md", ".gitignore", ".gitattributes"];
        var empty = !Directory.EnumerateFileSystemEntries(project.Folder)
            .Select(Path.GetFileName)
            .Any(name => name != ".git" && !documents.Contains(name, StringComparer.OrdinalIgnoreCase));

        var files = Common(project, tests, ci && empty, docker && empty, storage);
        if (empty)
        {
            foreach (var (path, content) in Program(project, tests))
            {
                files[path] = content;
            }
        }
        foreach (var (path, content) in files)
        {
            var full = Path.Combine(project.Folder, path);
            if (File.Exists(full)) continue;
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            File.WriteAllText(full, content.ReplaceLineEndings("\n").TrimStart('\n'));
        }
        return empty;
    }

    private static bool Multiplatform(SoftProject p) => p.Type == ProjectType.Mobile || p.Framework == Catalog.MauiDesktop;

    private static Dictionary<string, string> Program(SoftProject p, bool tests) => Multiplatform(p) ? MobileScaffolder.Files(p, tests) : p.Language switch
    {
        "csharp" => CSharp(p, tests),
        "python" => Python(p, tests),
        "typescript" => TypeScript(p, tests),
        "rust" => RustScaffolder.Files(p, tests),
        "cpp" => Cpp(p, tests),
        _ => Java(p, tests)
    };

    private static Dictionary<string, string> Common(SoftProject p, bool tests, bool ci, bool docker, string storage)
    {
        var (install, start, test) = Commands(p);
        var server = Catalog.IsServer(p.Type);
        var files = new Dictionary<string, string>
        {
            ["README.md"] = $"""
                # {p.Name}

                {(p.Description.Length > 0 ? p.Description : Catalog.Describe(p.Type))}

                - Type: {Catalog.Describe(p.Type)}
                - Language: {Catalog.Language(p.Language).Name}
                - Framework: {Catalog.Framework(p.Framework).Display}

                ## Start

                ```
                {(install.Length > 0 ? install + "\n" : "")}{start}
                ```
                {(Multiplatform(p) ? $"\n## {(p.Type == ProjectType.Mobile ? "On a phone" : "On Windows and Mac")}\n\n{MobileScaffolder.Phone(p)}\n" : "")}{(tests ? $"\n## Test\n\n```\n{test}\n```\n" : "")}
                The design is described in `{DesignDocument.RelativePath}`, written by MCPSoftMaker.

                """,
            [".gitignore"] = """
                # Secrets
                .env
                *.pfx
                *.key

                # Local data
                *.db
                *.db-shm
                *.db-wal
                /staticfiles/

                # Build output
                bin/
                obj/
                dist/
                target/
                node_modules/
                __pycache__/
                .venv/
                .pytest_cache/
                .gradle/
                /build/
                /app/build/
                .expo/
                .buildozer/

                # Phones
                *.apk
                *.aab
                *.jks
                *.keystore
                local.properties

                # Editors
                .vs/
                .idea/
                *.user

                """,
            [".editorconfig"] = """
                root = true

                [*]
                charset = utf-8
                insert_final_newline = true
                trim_trailing_whitespace = true
                indent_style = space
                indent_size = 4

                [*.{ts,tsx,js,jsx,json,yml,html,css,csproj,xml}]
                indent_size = 2

                """,
            [".gitattributes"] = "* text=auto\n",
            [".vscode/extensions.json"] = JsonSerializer.Serialize(
                new { recommendations = EditorService.ExtensionsFor(p, docker, [storage]) },
                new JsonSerializerOptions { WriteIndented = true }) + "\n"
        };
        if (p.Language == "csharp")
        {
            // Visual Studio offers to install these components when it opens the solution.
            var workload = server || p.Framework == "pwa" ? "Microsoft.VisualStudio.Workload.NetWeb"
                : Multiplatform(p) ? "Microsoft.VisualStudio.Workload.NetCrossPlat" : "Microsoft.VisualStudio.Workload.ManagedDesktop";
            files[".vsconfig"] = $$"""
                {
                  "version": "1.0",
                  "components": [ "{{workload}}" ]
                }

                """;
        }
        if (p.License == "MIT")
        {
            files["LICENSE"] = Mit(p);
        }
        else if (p.License == "Proprietary")
        {
            files["LICENSE"] = $"Copyright (c) {DateTime.Now.Year} {Owner(p)}. All rights reserved.\n";
        }
        if (ci)
        {
            files[".github/workflows/build.yml"] = Workflow(p, tests);
        }
        if (docker && server)
        {
            files["Dockerfile"] = Dockerfile(p);
            files[".dockerignore"] = "**/bin\n**/obj\n**/node_modules\n**/target\n**/dist\n.git\n.env\n*.db\n";
        }
        return files;
    }

    internal static string Owner(SoftProject p) => p.Author.Length > 0 ? p.Author : $"The {p.Name} authors";

    internal static (string Install, string Start, string Test) Commands(SoftProject p) => Multiplatform(p) ? MobileScaffolder.Commands(p) : p.Language switch
    {
        "csharp" => ("", $"dotnet run --project src/{p.Name}", "dotnet test"),
        "python" when p.Framework == "django" => ("python -m pip install -r requirements.txt\npython manage.py migrate", "python manage.py runserver", "python -m pytest"),
        "python" => ("python -m pip install -r requirements.txt", p.Framework is "fastapi" or "fastapi-jinja2" or "litestar"
            ? "python -m uvicorn app.main:app --reload"
            : "python -m app.main", "python -m pytest"),
        "typescript" => ("npm install", "npm start", "npm test"),
        "rust" => ("", "cargo run", "cargo test"),
        "cpp" => ("cmake -S . -B build", "cmake --build build --target run", "ctest --test-dir build --output-on-failure"),
        _ => ("", p.Framework switch
        {
            "spring-thymeleaf" or "spring-api" => "mvn spring-boot:run",
            "javafx" => "mvn javafx:run",
            _ => "mvn compile exec:java"
        }, "mvn test")
    };

    // ---------------------------------------------------------------- C#

    private static Dictionary<string, string> CSharp(SoftProject p, bool tests)
    {
        var ns = Names.Identifier(p.Name);
        var root = $"src/{p.Name}/";
        var windows = p.Framework is "wpf" or "winforms";
        var target = windows ? Dotnet + "-windows" : Dotnet;
        var extra = p.Framework switch
        {
            "avalonia" => """

                    <OutputType>WinExe</OutputType>
                    <AvaloniaUseCompiledBindingsByDefault>true</AvaloniaUseCompiledBindingsByDefault>
                """,
            // Another system can then build the program, although only Windows starts it.
            "wpf" => "\n    <EnableWindowsTargeting>true</EnableWindowsTargeting>\n    <OutputType>WinExe</OutputType>\n    <UseWPF>true</UseWPF>",
            "winforms" => "\n    <EnableWindowsTargeting>true</EnableWindowsTargeting>\n    <OutputType>WinExe</OutputType>\n    <UseWindowsForms>true</UseWindowsForms>",
            _ => ""
        };
        var packages = p.Framework switch
        {
            "avalonia" => $"""

                 <ItemGroup>
                   <PackageReference Include="Avalonia" Version="{Avalonia}" />
                   <PackageReference Include="Avalonia.Desktop" Version="{Avalonia}" />
                   <PackageReference Include="Avalonia.Themes.Fluent2" Version="{Avalonia}" />
                   <PackageReference Include="Avalonia.Fonts.Inter" Version="{Avalonia}" />
                 </ItemGroup>

               """,
            "fastendpoints" => """

                 <ItemGroup>
                   <PackageReference Include="FastEndpoints" Version="5.33.0" />
                 </ItemGroup>

               """,
            _ => ""
        };
        var files = new Dictionary<string, string>
        {
            [$"{p.Name}.slnx"] = "<Solution>\n" +
                $"  <Project Path=\"src/{p.Name}/{p.Name}.csproj\" />\n" +
                (tests ? $"  <Project Path=\"tests/{p.Name}.Tests/{p.Name}.Tests.csproj\" />\n" : "") + "</Solution>\n",
            [root + $"{p.Name}.csproj"] = $"""
                <Project Sdk="Microsoft.NET.Sdk{(Catalog.IsServer(p.Type) ? ".Web" : "")}">

                  <PropertyGroup>
                    <TargetFramework>{target}</TargetFramework>{extra.TrimEnd()}
                    <RootNamespace>{ns}</RootNamespace>
                    <Nullable>enable</Nullable>
                    <ImplicitUsings>enable</ImplicitUsings>
                  </PropertyGroup>
                {packages}
                </Project>

                """,
            [root + "AppInfo.cs"] = $$"""
                namespace {{ns}};

                public static class AppInfo
                {
                    public const string Name = "{{p.Name}}";
                }

                """
        };
        if (tests)
        {
            files[$"tests/{p.Name}.Tests/{p.Name}.Tests.csproj"] = $"""
                <Project Sdk="Microsoft.NET.Sdk">

                  <PropertyGroup>
                    <TargetFramework>{target}</TargetFramework>
                    <Nullable>enable</Nullable>
                    <ImplicitUsings>enable</ImplicitUsings>
                    <IsPackable>false</IsPackable>
                  </PropertyGroup>

                  <ItemGroup>
                    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
                    <PackageReference Include="xunit" Version="2.9.3" />
                    <PackageReference Include="xunit.runner.visualstudio" Version="3.1.4" />
                    <ProjectReference Include="../../src/{p.Name}/{p.Name}.csproj" />
                  </ItemGroup>

                </Project>

                """;
            files[$"tests/{p.Name}.Tests/AppInfoTests.cs"] = $$"""
                using {{ns}};
                using Xunit;

                namespace {{ns}}.Tests;

                public class AppInfoTests
                {
                    [Fact]
                    public void Name_is_the_project_name() => Assert.Equal("{{p.Name}}", AppInfo.Name);
                }

                """;
        }

        if (Catalog.IsServer(p.Type))
        {
            // Without this file, "dotnet run" starts in production mode, where the script of Blazor is missing.
            files[root + "Properties/launchSettings.json"] = $$"""
                {
                  "profiles": {
                    "{{p.Name}}": {
                      "commandName": "Project",
                      "applicationUrl": "http://localhost:5000",
                      "environmentVariables": { "ASPNETCORE_ENVIRONMENT": "Development" }
                    }
                  }
                }

                """;
        }

        switch (p.Framework)
        {
            case FinanceService.Application:
                foreach (var (path, content) in FinanceService.ApplicationFiles(p)) files[root + path] = content;
                break;
            case "avalonia":
                files[root + "Program.cs"] = $$"""
                    using Avalonia;

                    namespace {{ns}};

                    internal static class Program
                    {
                        [STAThread]
                        public static void Main(string[] args) => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

                        public static AppBuilder BuildAvaloniaApp() =>
                            AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
                    }

                    """;
                files[root + "App.axaml"] = $"""
                    <Application xmlns="https://github.com/avaloniaui"
                                 xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                                 x:Class="{ns}.App"
                                 RequestedThemeVariant="Default">
                      <Application.Styles>
                        <Fluent2Theme />
                      </Application.Styles>
                    </Application>

                    """;
                files[root + "App.axaml.cs"] = $$"""
                    using Avalonia;
                    using Avalonia.Controls.ApplicationLifetimes;
                    using Avalonia.Markup.Xaml;

                    namespace {{ns}};

                    public partial class App : Application
                    {
                        public override void Initialize() => AvaloniaXamlLoader.Load(this);

                        public override void OnFrameworkInitializationCompleted()
                        {
                            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                            {
                                desktop.MainWindow = new MainWindow();
                            }
                            base.OnFrameworkInitializationCompleted();
                        }
                    }

                    """;
                files[root + "MainWindow.axaml"] = $"""
                    <Window xmlns="https://github.com/avaloniaui"
                            xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                            x:Class="{ns}.MainWindow"
                            Title="{p.Name}" Width="800" Height="500">
                      <TextBlock Text="{p.Name}" FontSize="24" HorizontalAlignment="Center" VerticalAlignment="Center" />
                    </Window>

                    """;
                files[root + "MainWindow.axaml.cs"] = $$"""
                    using Avalonia.Controls;

                    namespace {{ns}};

                    public partial class MainWindow : Window
                    {
                        public MainWindow() => InitializeComponent();
                    }

                    """;
                break;
            case "wpf":
                files[root + "App.xaml"] = $"""
                    <Application x:Class="{ns}.App"
                                 xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                                 xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                                 StartupUri="MainWindow.xaml" />

                    """;
                files[root + "App.xaml.cs"] = $"namespace {ns};\n\npublic partial class App : System.Windows.Application;\n";
                files[root + "MainWindow.xaml"] = $"""
                    <Window x:Class="{ns}.MainWindow"
                            xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                            xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                            Title="{p.Name}" Width="800" Height="500">
                      <TextBlock Text="{p.Name}" FontSize="24" HorizontalAlignment="Center" VerticalAlignment="Center" />
                    </Window>

                    """;
                files[root + "MainWindow.xaml.cs"] = $$"""
                    namespace {{ns}};

                    public partial class MainWindow : System.Windows.Window
                    {
                        public MainWindow() => InitializeComponent();
                    }

                    """;
                break;
            case "winforms":
                files[root + "Program.cs"] = $$"""
                    namespace {{ns}};

                    internal static class Program
                    {
                        [STAThread]
                        private static void Main()
                        {
                            ApplicationConfiguration.Initialize();
                            Application.Run(new MainWindow());
                        }
                    }

                    """;
                files[root + "MainWindow.cs"] = $$"""
                    namespace {{ns}};

                    public sealed class MainWindow : Form
                    {
                        public MainWindow()
                        {
                            Text = AppInfo.Name;
                            ClientSize = new Size(800, 500);
                            StartPosition = FormStartPosition.CenterScreen;{{(p.Navigation == NavigationMode.Mdi ? "\n        IsMdiContainer = true;" : "")}}
                        }
                    }

                    """;
                break;
            case "razor":
                files[root + "Program.cs"] = """
                    var builder = WebApplication.CreateBuilder(args);
                    builder.Services.AddRazorPages();

                    var app = builder.Build();
                    app.UseStaticFiles();
                    app.MapRazorPages();
                    app.Run();

                    """;
                files[root + "Pages/_ViewImports.cshtml"] = $"@using {ns}\n@namespace {ns}.Pages\n@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers\n";
                files[root + "Pages/_ViewStart.cshtml"] = "@{\n    Layout = \"_Layout\";\n}\n";
                files[root + "Pages/Shared/_Layout.cshtml"] = Layout();
                files[root + "Pages/Index.cshtml"] = "@page\n@{\n    ViewData[\"Title\"] = \"Home\";\n}\n\n<h1>@AppInfo.Name</h1>\n";
                files[root + "wwwroot/css/site.css"] = Css;
                break;
            case "mvc":
                files[root + "Program.cs"] = """
                    var builder = WebApplication.CreateBuilder(args);
                    builder.Services.AddControllersWithViews();

                    var app = builder.Build();
                    app.UseStaticFiles();
                    app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
                    app.Run();

                    """;
                files[root + "Controllers/HomeController.cs"] = $$"""
                    using Microsoft.AspNetCore.Mvc;

                    namespace {{ns}}.Controllers;

                    public class HomeController : Controller
                    {
                        public IActionResult Index() => View();
                    }

                    """;
                files[root + "Views/_ViewImports.cshtml"] = $"@using {ns}\n@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers\n";
                files[root + "Views/_ViewStart.cshtml"] = "@{\n    Layout = \"_Layout\";\n}\n";
                files[root + "Views/Shared/_Layout.cshtml"] = Layout();
                files[root + "Views/Home/Index.cshtml"] = "@{\n    ViewData[\"Title\"] = \"Home\";\n}\n\n<h1>@AppInfo.Name</h1>\n";
                files[root + "wwwroot/css/site.css"] = Css;
                break;
            case "blazor":
                files[root + "Program.cs"] = $"""
                    using {ns}.Components;

                    var builder = WebApplication.CreateBuilder(args);
                    builder.Services.AddRazorComponents().AddInteractiveServerComponents();

                    var app = builder.Build();
                    app.UseAntiforgery();
                    app.MapStaticAssets();
                    app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
                    app.Run();

                    """;
                files[root + "Components/_Imports.razor"] = $"""
                    @using Microsoft.AspNetCore.Components.Routing
                    @using Microsoft.AspNetCore.Components.Web
                    @using static Microsoft.AspNetCore.Components.Web.RenderMode
                    @using {ns}
                    @using {ns}.Components

                    """;
                files[root + "Components/App.razor"] = """
                    <!DOCTYPE html>
                    <html lang="en">
                    <head>
                        <meta charset="utf-8" />
                        <meta name="viewport" content="width=device-width, initial-scale=1.0" />
                        <base href="/" />
                        <link rel="stylesheet" href="css/site.css" />
                        <HeadOutlet @rendermode="InteractiveServer" />
                    </head>
                    <body>
                        <Routes @rendermode="InteractiveServer" />
                        <script src="_framework/blazor.web.js"></script>
                    </body>
                    </html>

                    """;
                files[root + "Components/Routes.razor"] = """
                    <Router AppAssembly="typeof(AppInfo).Assembly">
                        <Found Context="routeData">
                            <RouteView RouteData="routeData" />
                        </Found>
                    </Router>

                    """;
                files[root + "Components/Pages/Home.razor"] = "@page \"/\"\n\n<PageTitle>@AppInfo.Name</PageTitle>\n\n<h1>@AppInfo.Name</h1>\n";
                files[root + "wwwroot/css/site.css"] = Css;
                break;
            case "minimalapi":
                files[root + "Program.cs"] = $"""
                    using {ns};

                    var builder = WebApplication.CreateBuilder(args);

                    var app = builder.Build();
                    app.MapGet("/api/status", () => new Status(AppInfo.Name, "ok"));
                    app.Run();

                    internal sealed record Status(string Name, string State);

                    """;
                break;
            case "controllers":
                files[root + "Program.cs"] = """
                    var builder = WebApplication.CreateBuilder(args);
                    builder.Services.AddControllers();

                    var app = builder.Build();
                    app.MapControllers();
                    app.Run();

                    """;
                files[root + "Controllers/StatusController.cs"] = $$"""
                    using Microsoft.AspNetCore.Mvc;

                    namespace {{ns}}.Controllers;

                    [ApiController]
                    [Route("api/status")]
                    public class StatusController : ControllerBase
                    {
                        [HttpGet]
                        public object Get() => new { AppInfo.Name, State = "ok" };
                    }

                    """;
                break;
            case "fastendpoints":
                files[root + "Program.cs"] = """
                    using FastEndpoints;

                    var builder = WebApplication.CreateBuilder(args);
                    builder.Services.AddFastEndpoints();

                    var app = builder.Build();
                    app.UseFastEndpoints();
                    app.Run();

                    """;
                files[root + "Endpoints/StatusEndpoint.cs"] = $$"""
                    using FastEndpoints;

                    namespace {{ns}}.Endpoints;

                    public sealed class StatusEndpoint : EndpointWithoutRequest<object>
                    {
                        public override void Configure()
                        {
                            Get("/api/status");
                            AllowAnonymous();
                        }

                        public override Task HandleAsync(CancellationToken ct) =>
                            SendAsync(new { AppInfo.Name, State = "ok" });
                    }

                    """;
                break;
        }
        return files;
    }

    private static string Layout() => """
        <!DOCTYPE html>
        <html lang="en">
        <head>
            <meta charset="utf-8" />
            <meta name="viewport" content="width=device-width, initial-scale=1.0" />
            <title>@ViewData["Title"] - @AppInfo.Name</title>
            <link rel="stylesheet" href="~/css/site.css" />
        </head>
        <body>
            <main>
                @RenderBody()
            </main>
            @await RenderSectionAsync("Scripts", required: false)
        </body>
        </html>

        """;

    internal const string Css = "body {\n  margin: 0;\n  font-family: system-ui, sans-serif;\n}\n\nmain {\n  max-width: 1100px;\n  margin: 0 auto;\n  padding: 24px;\n}\n";

    // ------------------------------------------------------------ Python

    private static Dictionary<string, string> Python(SoftProject p, bool tests)
    {
        if (p.Framework == "django") return Django(p, tests);
        var requirements = p.Framework switch
        {
            "pyside6" => "PySide6>=6.10\n",
            "wxpython" => "wxPython>=4.2\n",
            "flask" => "Flask>=3.1\n",
            "bottle" => "bottle>=0.13\n",
            "litestar" => "litestar>=2.12\nuvicorn>=0.38\n",
            "fastapi" => "fastapi>=0.168\nuvicorn>=0.38\n",
            "fastapi-jinja2" => "fastapi>=0.168\nuvicorn>=0.38\nJinja2>=3.1\n",
            _ => ""
        };
        if (tests) requirements += "pytest>=9\n" + (p.Framework is "fastapi" or "fastapi-jinja2" ? "httpx2>=2.18\n" : p.Framework == "litestar" ? "httpx>=0.28\n" : "");
        var files = new Dictionary<string, string>
        {
            ["requirements.txt"] = requirements,
            ["app/__init__.py"] = $"APP_NAME = \"{p.Name}\"\n",
            ["app/main.py"] = p.Framework switch
            {
                "tkinter" => """
                    import tkinter as tk
                    from tkinter import ttk

                    from app import APP_NAME


                    def main() -> None:
                        window = tk.Tk()
                        window.title(APP_NAME)
                        window.geometry("800x500")
                        ttk.Label(window, text=APP_NAME, font=("", 18)).pack(expand=True)
                        window.mainloop()


                    if __name__ == "__main__":
                        main()

                    """,
                "pyside6" => """
                    import sys

                    from PySide6.QtCore import Qt
                    from PySide6.QtWidgets import QApplication, QLabel, QMainWindow

                    from app import APP_NAME


                    def main() -> int:
                        application = QApplication(sys.argv)
                        window = QMainWindow()
                        window.setWindowTitle(APP_NAME)
                        window.resize(800, 500)
                        label = QLabel(APP_NAME)
                        label.setAlignment(Qt.AlignmentFlag.AlignCenter)
                        window.setCentralWidget(label)
                        window.show()
                        return application.exec()


                    if __name__ == "__main__":
                        sys.exit(main())

                    """,
                "wxpython" => """
                    import wx

                    from app import APP_NAME


                    def main() -> None:
                        application = wx.App()
                        frame = wx.Frame(None, title=APP_NAME, size=(800, 500))
                        wx.StaticText(frame, label=APP_NAME, pos=(20, 20))
                        frame.Centre()
                        frame.Show()
                        application.MainLoop()


                    if __name__ == "__main__":
                        main()

                    """,
                "bottle" => """
                    import os

                    from bottle import Bottle

                    from app import APP_NAME

                    app = Bottle()


                    @app.get("/")
                    def home() -> str:
                        return (
                            '<!DOCTYPE html>\\n<html lang="en"><head><meta charset="utf-8">'
                            f"<title>{APP_NAME}</title></head><body><main><h1>{APP_NAME}</h1></main></body></html>"
                        )


                    if __name__ == "__main__":
                        app.run(host=os.environ.get("HOST", "127.0.0.1"), port=int(os.environ.get("PORT", "8080")))

                    """,
                "litestar" => """
                    from litestar import Litestar, get

                    from app import APP_NAME


                    @get("/api/status")
                    async def status() -> dict[str, str]:
                        return {"name": APP_NAME, "state": "ok"}


                    app = Litestar([status])

                    """,
                "flask" => """
                    from flask import Flask, render_template

                    from app import APP_NAME

                    app = Flask(__name__)


                    @app.get("/")
                    def home() -> str:
                        return render_template("home.html", name=APP_NAME)


                    if __name__ == "__main__":
                        app.run()

                    """,
                "fastapi-jinja2" => """
                    from pathlib import Path

                    from fastapi import FastAPI, Request
                    from fastapi.responses import HTMLResponse
                    from fastapi.staticfiles import StaticFiles
                    from fastapi.templating import Jinja2Templates

                    from app import APP_NAME

                    FOLDER = Path(__file__).parent

                    app = FastAPI(title=APP_NAME)
                    app.mount("/static", StaticFiles(directory=FOLDER / "static"), name="static")
                    templates = Jinja2Templates(directory=FOLDER / "templates")


                    @app.get("/", response_class=HTMLResponse)
                    def home(request: Request) -> HTMLResponse:
                        return templates.TemplateResponse(request, "home.html", {"name": APP_NAME})

                    """,
                _ => """
                    from fastapi import FastAPI

                    from app import APP_NAME

                    app = FastAPI(title=APP_NAME)


                    @app.get("/api/status")
                    def status() -> dict[str, str]:
                        return {"name": APP_NAME, "state": "ok"}

                    """
            }
        };
        if (p.Framework is "flask" or "fastapi-jinja2")
        {
            // Flask and FastAPI give another name to the path of a static file.
            files["app/templates/home.html"] = """
                <!DOCTYPE html>
                <html lang="en">
                <head>
                  <meta charset="utf-8">
                  <title>{{ name }}</title>
                  <link rel="stylesheet" href="{{ url_for('static', filename='site.css') }}">
                </head>
                <body>
                  <main><h1>{{ name }}</h1></main>
                </body>
                </html>

                """.Replace("filename='site.css')", p.Framework == "flask" ? "filename='site.css')" : "path='site.css').path");
            files["app/static/site.css"] = Css;
        }
        if (tests)
        {
            files["tests/test_app.py"] = p.Framework switch
            {
                "bottle" => "from app import APP_NAME\nfrom app.main import home\n\n\ndef test_home() -> None:\n    assert APP_NAME in home()\n",
                "litestar" => "from litestar.testing import TestClient\n\nfrom app.main import app\n\n\ndef test_status() -> None:\n    with TestClient(app=app) as client:\n        assert client.get(\"/api/status\").json()[\"state\"] == \"ok\"\n",
                "flask" => "from app.main import app\n\n\ndef test_home() -> None:\n    assert app.test_client().get(\"/\").status_code == 200\n",
                "fastapi-jinja2" => "from fastapi.testclient import TestClient\n\nfrom app import APP_NAME\nfrom app.main import app\n\n\ndef test_home() -> None:\n    client = TestClient(app)\n    assert APP_NAME in client.get(\"/\").text\n    assert client.get(\"/static/site.css\").status_code == 200\n",
                "fastapi" => "from fastapi.testclient import TestClient\n\nfrom app.main import app\n\n\ndef test_status() -> None:\n    assert TestClient(app).get(\"/api/status\").json()[\"state\"] == \"ok\"\n",
                _ => $"from app import APP_NAME\n\n\ndef test_name() -> None:\n    assert APP_NAME == \"{p.Name}\"\n"
            };
        }
        return files;
    }

    private static Dictionary<string, string> Django(SoftProject p, bool tests)
    {
        var files = new Dictionary<string, string>
        {
            ["requirements.txt"] = "Django>=6.1,<7\ngunicorn>=23; sys_platform != \"win32\"\nwhitenoise>=6.12\n" + (tests ? "pytest>=9\npytest-django>=4.12\n" : ""),
            ["manage.py"] = """
                import os
                import sys

                from django.core.management import execute_from_command_line

                if __name__ == "__main__":
                    os.environ.setdefault("DJANGO_SETTINGS_MODULE", "app.settings")
                    # The development server shows the errors. A real server starts from app/wsgi.py, which does not.
                    if "runserver" in sys.argv:
                        os.environ.setdefault("DJANGO_DEBUG", "1")
                    execute_from_command_line(sys.argv)

                """,
            ["app/__init__.py"] = $"APP_NAME = \"{p.Name}\"\n",
            ["app/settings.py"] = """
                import os
                from pathlib import Path

                from django.core.management.utils import get_random_secret_key

                BASE_DIR = Path(__file__).resolve().parent.parent

                DEBUG = os.environ.get("DJANGO_DEBUG") == "1"
                # Without DJANGO_SECRET_KEY, each start has a new key and signs the users out.
                SECRET_KEY = os.environ.get("DJANGO_SECRET_KEY") or get_random_secret_key()
                # The addresses of the site, separated by commas.
                ALLOWED_HOSTS = os.environ.get("DJANGO_ALLOWED_HOSTS", "localhost,127.0.0.1").split(",")
                # The same with https://, needed by the forms behind an HTTPS proxy.
                CSRF_TRUSTED_ORIGINS = [origin for origin in os.environ.get("DJANGO_TRUSTED_ORIGINS", "").split(",") if origin]

                INSTALLED_APPS = [
                    "django.contrib.admin",
                    "django.contrib.auth",
                    "django.contrib.contenttypes",
                    "django.contrib.sessions",
                    "django.contrib.messages",
                    "django.contrib.staticfiles",
                    "app",
                ]

                MIDDLEWARE = [
                    "django.middleware.security.SecurityMiddleware",
                    "whitenoise.middleware.WhiteNoiseMiddleware",
                    "django.contrib.sessions.middleware.SessionMiddleware",
                    "django.middleware.common.CommonMiddleware",
                    "django.middleware.csrf.CsrfViewMiddleware",
                    "django.contrib.auth.middleware.AuthenticationMiddleware",
                    "django.contrib.messages.middleware.MessageMiddleware",
                    "django.middleware.clickjacking.XFrameOptionsMiddleware",
                ]

                ROOT_URLCONF = "app.urls"
                WSGI_APPLICATION = "app.wsgi.application"

                TEMPLATES = [
                    {
                        "BACKEND": "django.template.backends.django.DjangoTemplates",
                        "APP_DIRS": True,
                        "OPTIONS": {
                            "context_processors": [
                                "django.template.context_processors.request",
                                "django.contrib.auth.context_processors.auth",
                                "django.contrib.messages.context_processors.messages",
                            ],
                        },
                    },
                ]

                DATABASES = {
                    "default": {
                        "ENGINE": "django.db.backends.sqlite3",
                        "NAME": os.environ.get("DJANGO_DATABASE", BASE_DIR / "site.db"),
                    },
                }

                AUTH_PASSWORD_VALIDATORS = [
                    {"NAME": f"django.contrib.auth.password_validation.{name}"}
                    for name in ("UserAttributeSimilarityValidator", "MinimumLengthValidator", "CommonPasswordValidator", "NumericPasswordValidator")
                ]

                LANGUAGE_CODE = "en-us"
                TIME_ZONE = "UTC"
                USE_TZ = True

                STATIC_URL = "static/"
                STATIC_ROOT = BASE_DIR / "staticfiles"

                """,
            ["app/urls.py"] = """
                from django.contrib import admin
                from django.urls import path

                from app import views

                urlpatterns = [
                    path("", views.home, name="home"),
                    path("admin/", admin.site.urls),
                ]

                """,
            ["app/views.py"] = """
                from django.http import HttpRequest, HttpResponse
                from django.shortcuts import render

                from app import APP_NAME


                def home(request: HttpRequest) -> HttpResponse:
                    return render(request, "home.html", {"name": APP_NAME})

                """,
            ["app/models.py"] = "from django.db import models  # noqa: F401\n",
            ["app/migrations/__init__.py"] = "",
            ["app/wsgi.py"] = """
                import os

                from django.core.wsgi import get_wsgi_application

                os.environ.setdefault("DJANGO_SETTINGS_MODULE", "app.settings")
                application = get_wsgi_application()

                """,
            ["app/templates/home.html"] = """
                {% load static %}<!DOCTYPE html>
                <html lang="en">
                <head>
                  <meta charset="utf-8">
                  <title>{{ name }}</title>
                  <link rel="stylesheet" href="{% static 'site.css' %}">
                </head>
                <body>
                  <main><h1>{{ name }}</h1></main>
                </body>
                </html>

                """,
            ["app/static/site.css"] = Css
        };
        if (tests)
        {
            files["pytest.ini"] = "[pytest]\nDJANGO_SETTINGS_MODULE = app.settings\npythonpath = .\n# The folder is written by \"collectstatic\", for a real server only.\nfilterwarnings = ignore:No directory at\n";
            files["tests/test_app.py"] = """
                import pytest
                from django.core.management import call_command

                from app import APP_NAME


                def test_home(client) -> None:
                    assert APP_NAME in client.get("/").content.decode()


                @pytest.mark.django_db
                def test_the_database_matches_the_models() -> None:
                    call_command("makemigrations", check=True, dry_run=True)

                """;
        }
        return files;
    }

    // ------------------------------------------------------------- React

    /// <summary>The pages run in the browser. Vite serves them during the work, then writes a web site in dist.</summary>
    private static Dictionary<string, string> React(SoftProject p, bool tests)
    {
        var typed = p.Framework == "react";
        var (script, page) = typed ? ("ts", "tsx") : ("js", "jsx");
        var files = new Dictionary<string, string>
        {
            ["package.json"] = $$"""
                {
                  "name": "{{p.Name.ToLowerInvariant()}}",
                  "version": "0.1.0",
                  "private": true,
                  "type": "module",
                  "scripts": {
                    "start": "vite",
                    "build": "{{(typed ? "tsc && " : "")}}vite build",
                    "preview": "vite preview"{{(tests ? ",\n    \"test\": \"vitest run\"" : "")}}
                  },
                  "dependencies": {
                    "react": "^19.3.1",
                    "react-dom": "^19.3.1"
                  },
                  "devDependencies": {{{(typed ? "\n    \"@types/react\": \"^19.3.4\",\n    \"@types/react-dom\": \"^19.3.0\"," : "")}}
                    "@vitejs/plugin-react": "^6.4.0",{{(typed ? "\n    \"typescript\": \"^7.1.2\"," : "")}}
                    "vite": "^8.4.6"{{(tests ? ",\n    \"vitest\": \"^5.1.2\"" : "")}}
                  }
                }

                """,
            [$"vite.config.{script}"] = """
                import react from "@vitejs/plugin-react";
                import { defineConfig } from "vite";

                export default defineConfig({ plugins: [react()] });

                """,
            ["index.html"] = $"""
                <!DOCTYPE html>
                <html lang="en">
                <head>
                  <meta charset="utf-8">
                  <meta name="viewport" content="width=device-width, initial-scale=1.0">
                  <link rel="icon" href="data:,">
                  <title>{p.Name}</title>
                </head>
                <body>
                  <div id="root"></div>
                  <script type="module" src="/src/main.{page}"></script>
                </body>
                </html>

                """,
            [$"src/info.{script}"] = $"export const appName = \"{p.Name}\";\n",
            [$"src/main.{page}"] = $$"""
                import { StrictMode } from "react";
                import { createRoot } from "react-dom/client";
                import { App } from "./App";
                import "./site.css";

                createRoot(document.getElementById("root"){{(typed ? "!" : "")}}).render(
                  <StrictMode>
                    <App />
                  </StrictMode>,
                );

                """,
            [$"src/App.{page}"] = """
                import { appName } from "./info";

                export function App() {
                  return (
                    <main>
                      <h1>{appName}</h1>
                    </main>
                  );
                }

                """,
            ["src/site.css"] = Css
        };
        if (typed)
        {
            files["tsconfig.json"] = """
                {
                  "compilerOptions": {
                    "target": "ES2023",
                    "lib": ["ES2023", "DOM", "DOM.Iterable"],
                    "module": "esnext",
                    "moduleResolution": "bundler",
                    "types": ["vite/client"],
                    "jsx": "react-jsx",
                    "strict": true,
                    "noEmit": true,
                    "skipLibCheck": true
                  },
                  "include": ["src", "tests"]
                }

                """;
        }
        if (tests)
        {
            files[$"tests/App.test.{page}"] = """
                import { renderToString } from "react-dom/server";
                import { expect, test } from "vitest";
                import { App } from "../src/App";
                import { appName } from "../src/info";

                test("the page shows the name", () => expect(renderToString(<App />)).toContain(appName));

                """;
        }
        return files;
    }

    // -------------------------------------------------------------- Vue

    /// <summary>A Vue single-page application served by Vite, like the React one.</summary>
    private static Dictionary<string, string> Vue(SoftProject p, bool tests)
    {
        var files = new Dictionary<string, string>
        {
            ["package.json"] = $$"""
                {
                  "name": "{{p.Name.ToLowerInvariant()}}",
                  "version": "0.1.0",
                  "private": true,
                  "type": "module",
                  "scripts": {
                    "start": "vite",
                    "build": "vue-tsc -b && vite build",
                    "preview": "vite preview"{{(tests ? ",\n    \"test\": \"vitest run\"" : "")}}
                  },
                  "dependencies": {
                    "vue": "^3.5.13"
                  },
                  "devDependencies": {
                    "@vitejs/plugin-vue": "^6.0.0",
                    "typescript": "^7.1.2",
                    "vue-tsc": "^2.2.0",
                    "vite": "^8.4.6"{{(tests ? ",\n    \"vitest\": \"^5.1.2\"" : "")}}
                  }
                }

                """,
            ["vite.config.ts"] = """
                import vue from "@vitejs/plugin-vue";
                import { defineConfig } from "vite";

                export default defineConfig({ plugins: [vue()] });

                """,
            ["index.html"] = $"""
                <!DOCTYPE html>
                <html lang="en">
                <head>
                  <meta charset="utf-8">
                  <meta name="viewport" content="width=device-width, initial-scale=1.0">
                  <link rel="icon" href="data:,">
                  <title>{p.Name}</title>
                </head>
                <body>
                  <div id="app"></div>
                  <script type="module" src="/src/main.ts"></script>
                </body>
                </html>

                """,
            ["tsconfig.json"] = """
                {
                  "compilerOptions": {
                    "target": "ES2023",
                    "lib": ["ES2023", "DOM", "DOM.Iterable"],
                    "module": "esnext",
                    "moduleResolution": "bundler",
                    "types": ["vite/client"],
                    "strict": true,
                    "noEmit": true,
                    "skipLibCheck": true
                  },
                  "include": ["src", "tests"]
                }

                """,
            ["src/shims-vue.d.ts"] = """
                declare module "*.vue" {
                  import type { DefineComponent } from "vue";
                  const component: DefineComponent<Record<string, never>, Record<string, never>, unknown>;
                  export default component;
                }

                """,
            ["src/info.ts"] = $"export const appName = \"{p.Name}\";\n",
            ["src/main.ts"] = """
                import { createApp } from "vue";
                import App from "./App.vue";
                import "./site.css";

                createApp(App).mount("#app");

                """,
            ["src/App.vue"] = """
                <script setup lang="ts">
                import { appName } from "./info";
                </script>

                <template>
                  <main>
                    <h1>{{ appName }}</h1>
                  </main>
                </template>

                """,
            ["src/site.css"] = Css
        };
        if (tests)
        {
            files["tests/info.test.ts"] = $"import {{ expect, test }} from \"vitest\";\nimport {{ appName }} from \"../src/info\";\n\ntest(\"the name is set\", () => expect(appName).toBe(\"{p.Name}\"));\n";
        }
        return files;
    }

    // -------------------------------------------------------- TypeScript

    private static Dictionary<string, string> TypeScript(SoftProject p, bool tests)
    {
        if (IsReact(p)) return React(p, tests);
        if (p.Framework == "vue") return Vue(p, tests);
        var electron = p.Framework == "electron";
        var dependencies = p.Framework switch
        {
            "electron" => "",
            "fastify" => "\"fastify\": \"^5.1.0\"",
            "express" => "\"express\": \"^5.3.0\"",
            _ => "\"ejs\": \"^7.0.2\", \"express\": \"^5.3.0\""
        };
        var development = "\"@types/node\": \"^26.6.12\", \"tsx\": \"^4.23.16\", \"typescript\": \"^7.1.2\"" +
                          (electron ? ", \"electron\": \"^45.8.2\"" : p.Framework is "express" or "express-ejs" ? ", \"@types/express\": \"^5.0.6\"" : "");
        var files = new Dictionary<string, string>
        {
            ["package.json"] = $$"""
                {
                  "name": "{{p.Name.ToLowerInvariant()}}",
                  "version": "0.1.0",
                  "private": true,
                  "main": "dist/main.js",
                  "scripts": {
                    "build": "tsc",
                    "start": "npm run build && {{(electron ? "electron ." : "node dist/main.js")}}",
                    "test": "node --import tsx --test tests/*.test.ts"
                  },
                  "dependencies": { {{dependencies}} },
                  "devDependencies": { {{development}} }
                }

                """,
            ["tsconfig.json"] = """
                {
                  "compilerOptions": {
                    "target": "ES2023",
                    "module": "node16",
                    "moduleResolution": "node16",
                    "types": ["node"],
                    "rootDir": "src",
                    "outDir": "dist",
                    "strict": true,
                    "esModuleInterop": true,
                    "skipLibCheck": true
                  },
                  "include": ["src"]
                }

                """,
            ["src/info.ts"] = $"export const appName = \"{p.Name}\";\n",
            ["src/main.ts"] = p.Framework switch
            {
                "electron" => """
                    import { app, BrowserWindow } from "electron";
                    import path from "node:path";
                    import { appName } from "./info";

                    app.whenReady().then(() => {
                      const window = new BrowserWindow({ width: 800, height: 500, title: appName });
                      void window.loadFile(path.join(__dirname, "../pages/index.html"));
                    });

                    app.on("window-all-closed", () => app.quit());

                    """,
                "express" => """
                    import express from "express";
                    import { appName } from "./info";

                    const app = express();
                    app.use(express.json());
                    app.get("/api/status", (_request, response) => {
                      response.json({ name: appName, state: "ok" });
                    });

                    const port = Number(process.env.PORT ?? 3000);
                    app.listen(port, () => console.log(`${appName}: http://localhost:${port}`));

                    """,
                "fastify" => """
                    import Fastify from "fastify";
                    import { appName } from "./info";

                    const app = Fastify({ logger: true });
                    app.get("/api/status", async () => ({ name: appName, state: "ok" }));

                    const port = Number(process.env.PORT ?? 3000);
                    app.listen({ host: "0.0.0.0", port }).catch((error) => {
                      app.log.error(error);
                      process.exit(1);
                    });

                    """,
                _ => """
                    import express from "express";
                    import path from "node:path";
                    import { appName } from "./info";

                    const app = express();
                    app.set("view engine", "ejs");
                    app.set("views", path.join(__dirname, "../views"));
                    app.use(express.static(path.join(__dirname, "../public")));
                    app.get("/", (_request, response) => {
                      response.render("home", { name: appName });
                    });

                    const port = Number(process.env.PORT ?? 3000);
                    app.listen(port, () => console.log(`${appName}: http://localhost:${port}`));

                    """
            }
        };
        if (electron)
        {
            files["pages/index.html"] = $"<!DOCTYPE html>\n<html lang=\"en\">\n<head>\n  <meta charset=\"utf-8\">\n  <title>{p.Name}</title>\n</head>\n<body>\n  <h1>{p.Name}</h1>\n</body>\n</html>\n";
        }
        else if (p.Framework == "express-ejs")
        {
            files["views/home.ejs"] = "<!DOCTYPE html>\n<html lang=\"en\">\n<head>\n  <meta charset=\"utf-8\">\n  <title><%= name %></title>\n  <link rel=\"stylesheet\" href=\"/site.css\">\n</head>\n<body>\n  <main><h1><%= name %></h1></main>\n</body>\n</html>\n";
            files["public/site.css"] = Css;
        }
        if (tests)
        {
            files["tests/info.test.ts"] = $"import assert from \"node:assert/strict\";\nimport test from \"node:test\";\nimport {{ appName }} from \"../src/info\";\n\ntest(\"name\", () => assert.equal(appName, \"{p.Name}\"));\n";
        }
        return files;
    }

    // -------------------------------------------------------------- Java

    private static readonly HashSet<string> JavaWords =
    [
        "assert", "boolean", "extends", "final", "implements", "import", "instanceof", "native", "package", "strictfp", "super", "synchronized", "throws", "transient",
        "abstract", "break", "byte", "case", "catch", "char", "class", "const", "continue", "default", "do", "double", "else", "enum", "false", "finally", "float", "for", "goto",
        "if", "int", "interface", "long", "new", "null", "private", "protected", "public", "return", "short", "static", "switch", "this", "throw", "true", "try", "void", "volatile", "while"
    ];

    /// <summary>The package of the Java code, also used to identify a program on a phone.</summary>
    internal static string JavaPackage(SoftProject p)
    {
        var name = p.Name.Replace('-', '_').ToLowerInvariant();
        return "app." + (JavaWords.Contains(name) ? name + "_app" : name);
    }

    private static Dictionary<string, string> Java(SoftProject p, bool tests)
    {
        var package = JavaPackage(p);
        var folder = "src/main/java/" + package.Replace('.', '/') + "/";
        var artifact = p.Name.ToLowerInvariant();
        var spring = p.Framework is "spring-thymeleaf" or "spring-api";
        var starters = p.Framework == "spring-thymeleaf" ? new[] { "webmvc", "thymeleaf" } : ["webmvc"];
        // Dependencies and build plugins for the frameworks that do not use the Spring parent.
        var javaDeps = p.Framework switch
        {
            "javalin" => "    <dependency>\n      <groupId>io.javalin</groupId>\n      <artifactId>javalin</artifactId>\n      <version>6.3.0</version>\n    </dependency>\n    <dependency>\n      <groupId>org.slf4j</groupId>\n      <artifactId>slf4j-simple</artifactId>\n      <version>2.0.16</version>\n    </dependency>\n",
            "javafx" => "    <dependency>\n      <groupId>org.openjfx</groupId>\n      <artifactId>javafx-controls</artifactId>\n      <version>23.0.1</version>\n    </dependency>\n",
            _ => ""
        };
        var javaPlugins = p.Framework switch
        {
            "javafx" => $"      <plugin>\n        <groupId>org.openjfx</groupId>\n        <artifactId>javafx-maven-plugin</artifactId>\n        <version>0.0.8</version>\n        <configuration>\n          <mainClass>{package}.Main</mainClass>\n        </configuration>\n      </plugin>\n",
            "javalin" => $"      <plugin>\n        <groupId>org.codehaus.mojo</groupId>\n        <artifactId>exec-maven-plugin</artifactId>\n        <version>3.6.1</version>\n      </plugin>\n      <plugin>\n        <groupId>org.apache.maven.plugins</groupId>\n        <artifactId>maven-shade-plugin</artifactId>\n        <version>3.6.0</version>\n        <executions>\n          <execution>\n            <phase>package</phase>\n            <goals>\n              <goal>shade</goal>\n            </goals>\n            <configuration>\n              <transformers>\n                <transformer implementation=\"org.apache.maven.plugins.shade.resource.ManifestResourceTransformer\">\n                  <mainClass>{package}.Main</mainClass>\n                </transformer>\n              </transformers>\n            </configuration>\n          </execution>\n        </executions>\n      </plugin>\n",
            _ => "      <plugin>\n        <groupId>org.codehaus.mojo</groupId>\n        <artifactId>exec-maven-plugin</artifactId>\n        <version>3.6.1</version>\n      </plugin>\n"
        };
        var pom = spring
            ? $"""
                <?xml version="1.0" encoding="UTF-8"?>
                <project xmlns="http://maven.apache.org/POM/4.0.0">
                  <modelVersion>4.0.0</modelVersion>
                  <parent>
                    <groupId>org.springframework.boot</groupId>
                    <artifactId>spring-boot-starter-parent</artifactId>
                    <version>4.2.1</version>
                  </parent>
                  <groupId>app</groupId>
                  <artifactId>{artifact}</artifactId>
                  <version>0.1.0</version>
                  <properties>
                    <java.version>21</java.version>
                  </properties>
                  <dependencies>
                {string.Concat(starters.Select(x => $"    <dependency>\n      <groupId>org.springframework.boot</groupId>\n      <artifactId>spring-boot-starter-{x}</artifactId>\n    </dependency>\n"))}    <dependency>
                      <groupId>org.springframework.boot</groupId>
                      <artifactId>spring-boot-starter-test</artifactId>
                      <scope>test</scope>
                    </dependency>
                  </dependencies>
                  <build>
                    <plugins>
                      <plugin>
                        <groupId>org.springframework.boot</groupId>
                        <artifactId>spring-boot-maven-plugin</artifactId>
                      </plugin>
                    </plugins>
                  </build>
                </project>

                """
            : $"""
                <?xml version="1.0" encoding="UTF-8"?>
                <project xmlns="http://maven.apache.org/POM/4.0.0">
                  <modelVersion>4.0.0</modelVersion>
                  <groupId>app</groupId>
                  <artifactId>{artifact}</artifactId>
                  <version>0.1.0</version>
                  <properties>
                    <maven.compiler.release>21</maven.compiler.release>
                    <project.build.sourceEncoding>UTF-8</project.build.sourceEncoding>
                    <exec.mainClass>{package}.Main</exec.mainClass>
                  </properties>
                  <dependencies>
                {javaDeps}    <dependency>
                      <groupId>org.junit.jupiter</groupId>
                      <artifactId>junit-jupiter</artifactId>
                      <version>5.13.4</version>
                      <scope>test</scope>
                    </dependency>
                  </dependencies>
                  <build>
                    <plugins>
                      <plugin>
                        <artifactId>maven-surefire-plugin</artifactId>
                        <version>3.5.4</version>
                      </plugin>
                {javaPlugins}    </plugins>
                  </build>
                </project>

                """;
        var files = new Dictionary<string, string>
        {
            ["pom.xml"] = pom,
            [folder + "AppInfo.java"] = $"package {package};\n\npublic final class AppInfo {{\n    public static final String NAME = \"{p.Name}\";\n\n    private AppInfo() {{\n    }}\n}}\n",
            [folder + "Main.java"] = p.Framework switch
            {
                "spring-thymeleaf" or "spring-api" => $$"""
                    package {{package}};

                    import org.springframework.boot.SpringApplication;
                    import org.springframework.boot.autoconfigure.SpringBootApplication;

                    @SpringBootApplication
                    public class Main {
                        public static void main(String[] args) {
                            SpringApplication.run(Main.class, args);
                        }
                    }

                    """,
                "javalin" => $$"""
                    package {{package}};

                    import java.util.Map;

                    import io.javalin.Javalin;

                    public final class Main {
                        public static void main(String[] args) {
                            Javalin app = Javalin.create();
                            app.get("/api/status", ctx -> ctx.json(Map.of("name", AppInfo.NAME, "state", "ok")));
                            app.start(8080);
                        }
                    }

                    """,
                "javafx" => $$"""
                    package {{package}};

                    import javafx.application.Application;
                    import javafx.scene.Scene;
                    import javafx.scene.control.Label;
                    import javafx.scene.layout.StackPane;
                    import javafx.stage.Stage;

                    public final class Main extends Application {
                        @Override
                        public void start(Stage stage) {
                            stage.setTitle(AppInfo.NAME);
                            stage.setScene(new Scene(new StackPane(new Label(AppInfo.NAME)), 800, 500));
                            stage.show();
                        }

                        public static void main(String[] args) {
                            launch(args);
                        }
                    }

                    """,
                _ => $$"""
                    package {{package}};

                    import javax.swing.JFrame;
                    import javax.swing.JLabel;
                    import javax.swing.SwingConstants;
                    import javax.swing.SwingUtilities;

                    public final class Main {
                        public static void main(String[] args) {
                            SwingUtilities.invokeLater(() -> {
                                JFrame window = new JFrame(AppInfo.NAME);
                                window.setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
                                window.add(new JLabel(AppInfo.NAME, SwingConstants.CENTER));
                                window.setSize(800, 500);
                                window.setLocationRelativeTo(null);
                                window.setVisible(true);
                            });
                        }
                    }

                    """
            }
        };
        if (p.Framework == "spring-thymeleaf")
        {
            files[folder + "HomeController.java"] = $$"""
                package {{package}};

                import org.springframework.stereotype.Controller;
                import org.springframework.ui.Model;
                import org.springframework.web.bind.annotation.GetMapping;

                @Controller
                public class HomeController {
                    @GetMapping("/")
                    public String home(Model model) {
                        model.addAttribute("name", AppInfo.NAME);
                        return "home";
                    }
                }

                """;
            files["src/main/resources/templates/home.html"] = "<!DOCTYPE html>\n<html lang=\"en\" xmlns:th=\"http://www.thymeleaf.org\">\n<head>\n  <meta charset=\"utf-8\">\n  <title th:text=\"${name}\"></title>\n  <link rel=\"stylesheet\" href=\"/site.css\">\n</head>\n<body>\n  <main><h1 th:text=\"${name}\"></h1></main>\n</body>\n</html>\n";
            files["src/main/resources/static/site.css"] = Css;
        }
        else if (p.Framework == "spring-api")
        {
            files[folder + "StatusController.java"] = $$"""
                package {{package}};

                import java.util.Map;
                import org.springframework.web.bind.annotation.GetMapping;
                import org.springframework.web.bind.annotation.RestController;

                @RestController
                public class StatusController {
                    @GetMapping("/api/status")
                    public Map<String, String> status() {
                        return Map.of("name", AppInfo.NAME, "state", "ok");
                    }
                }

                """;
        }
        if (tests)
        {
            files["src/test/java/" + package.Replace('.', '/') + "/AppInfoTest.java"] = $$"""
                package {{package}};

                import static org.junit.jupiter.api.Assertions.assertEquals;

                import org.junit.jupiter.api.Test;

                class AppInfoTest {
                    @Test
                    void nameIsTheProjectName() {
                        assertEquals("{{p.Name}}", AppInfo.NAME);
                    }
                }

                """;
        }
        return files;
    }

    // --------------------------------------------------------------- C++

    /// <summary>The Ubuntu packages a C++ framework needs, for the workflow and the Dockerfile.</summary>
    internal static string CppLinuxPackages(SoftProject p) => p.Framework switch
    {
        "qt" => "qt6-base-dev",
        "wxwidgets" => "libwxgtk3.2-dev",
        "drogon" => "libjsoncpp-dev uuid-dev zlib1g-dev libssl-dev",
        _ => ""
    };

    private static Dictionary<string, string> Cpp(SoftProject p, bool tests)
    {
        var exe = Names.Identifier(p.Name);
        var server = Catalog.IsServer(p.Type);
        // Each framework: how CMake finds it, and what the executable links against.
        var (find, link) = p.Framework switch
        {
            "qt" => ("""
                find_package(Qt6 REQUIRED COMPONENTS Widgets)
                set(CMAKE_AUTOMOC ON)
                """, "Qt6::Widgets"),
            "wxwidgets" => ("""
                find_package(wxWidgets REQUIRED COMPONENTS core base)
                include(${wxWidgets_USE_FILE})
                """, "${wxWidgets_LIBRARIES}"),
            "drogon" => ("""
                include(FetchContent)
                FetchContent_Declare(Drogon GIT_REPOSITORY https://github.com/drogonframework/drogon.git GIT_TAG v1.9.8 GIT_SHALLOW TRUE)
                FetchContent_MakeAvailable(Drogon)
                """, "Drogon::Drogon"),
            _ => ("""
                include(FetchContent)
                FetchContent_Declare(Crow GIT_REPOSITORY https://github.com/CrowCpp/Crow.git GIT_TAG v1.2.1.2 GIT_SHALLOW TRUE)
                FetchContent_MakeAvailable(Crow)
                """, "Crow::Crow")
        };
        var files = new Dictionary<string, string>
        {
            ["CMakeLists.txt"] = $"""
                cmake_minimum_required(VERSION 3.21)
                project({exe} CXX)

                set(CMAKE_CXX_STANDARD 20)
                set(CMAKE_CXX_STANDARD_REQUIRED ON)
                if(NOT CMAKE_BUILD_TYPE)
                  set(CMAKE_BUILD_TYPE Release)
                endif()

                {find.Trim()}

                add_executable({exe} src/main.cpp)
                target_include_directories({exe} PRIVATE src)
                target_link_libraries({exe} PRIVATE {link})

                # "cmake --build build --target run" starts the program.
                add_custom_target(run COMMAND $<TARGET_FILE:{exe}> DEPENDS {exe} USES_TERMINAL)
                {(tests ? $"""

                    enable_testing()
                    add_executable({exe}_tests tests/test_app.cpp)
                    target_include_directories({exe}_tests PRIVATE src)
                    add_test(NAME {exe}_tests COMMAND {exe}_tests)
                    """ : "")}
                """,
            ["src/app_info.hpp"] = $"""
                #pragma once

                inline constexpr const char *kAppName = "{p.Name}";
                """,
            ["src/main.cpp"] = p.Framework switch
            {
                "qt" => """
                    #include <QApplication>
                    #include <QLabel>
                    #include <Qt>

                    #include "app_info.hpp"

                    int main(int argc, char *argv[]) {
                        QApplication app(argc, argv);
                        QLabel label(QString::fromUtf8(kAppName));
                        label.setAlignment(Qt::AlignCenter);
                        label.setWindowTitle(QString::fromUtf8(kAppName));
                        label.resize(800, 500);
                        label.show();
                        return app.exec();
                    }
                    """,
                "wxwidgets" => """
                    #include <wx/wx.h>

                    #include "app_info.hpp"

                    class App : public wxApp {
                    public:
                        bool OnInit() override {
                            auto *frame = new wxFrame(nullptr, wxID_ANY, kAppName, wxDefaultPosition, wxSize(800, 500));
                            new wxStaticText(frame, wxID_ANY, kAppName, wxPoint(20, 20));
                            frame->Centre();
                            frame->Show(true);
                            return true;
                        }
                    };

                    wxIMPLEMENT_APP(App);
                    """,
                "drogon" => """
                    #include <drogon/drogon.h>

                    #include <functional>
                    #include <string>

                    #include "app_info.hpp"

                    int main() {
                        drogon::app().registerHandler(
                            "/",
                            [](const drogon::HttpRequestPtr &,
                               std::function<void(const drogon::HttpResponsePtr &)> &&callback) {
                                auto response = drogon::HttpResponse::newHttpResponse();
                                response->setContentTypeCode(drogon::CT_TEXT_HTML);
                                response->setBody(std::string("<!DOCTYPE html>\n<html lang=\"en\"><head>"
                                                              "<meta charset=\"utf-8\"><title>") +
                                                  kAppName + "</title></head><body><main><h1>" + kAppName +
                                                  "</h1></main></body></html>");
                                callback(response);
                            });
                        drogon::app().addListener("0.0.0.0", 8080).run();
                        return 0;
                    }
                    """,
                _ => """
                    #include <crow.h>

                    #include "app_info.hpp"

                    int main() {
                        crow::SimpleApp app;
                        CROW_ROUTE(app, "/api/status")([] {
                            crow::json::wvalue data;
                            data["name"] = kAppName;
                            data["state"] = "ok";
                            return data;
                        });
                        app.port(8080).multithreaded().run();
                    }
                    """
            }
        };
        if (tests)
        {
            files["tests/test_app.cpp"] = $$"""
                #include <cstring>

                #include "app_info.hpp"

                // A tiny test without a framework: it returns 0 when it passes.
                int main() {
                    return std::strcmp(kAppName, "{{p.Name}}") == 0 ? 0 : 1;
                }
                """;
        }
        return files;
    }

    // ------------------------------------------------------ Shared files

    private static string Workflow(SoftProject p, bool tests)
    {
        var os = p.Framework is "wpf" or "winforms" or Catalog.MauiDesktop ? "windows-latest" : "ubuntu-latest";
        var steps = p.Language switch
        {
            "csharp" => $"""
                      - uses: actions/setup-dotnet@v5
                        with:
                          dotnet-version: {Environment.Version.Major}.0.x
                      - run: {(p.Framework == Catalog.MauiDesktop ? $"dotnet workload install maui-windows && dotnet build src/{p.Name}{(tests ? $" && dotnet test tests/{p.Name}.Tests" : "")}" : p.Framework == "maui" ? tests ? $"dotnet test tests/{p.Name}.Tests" : $"dotnet workload install maui-android && dotnet build src/{p.Name}" : tests ? "dotnet test" : "dotnet build")}
                """,
            "python" => $"""
                      - uses: actions/setup-python@v6
                        with:
                          python-version: "3.13"
                      - run: python -m pip install -r requirements.txt
                      - run: python -m {(tests ? "pytest" : "compileall app")}
                """,
            "typescript" => $"""
                      - uses: actions/setup-node@v6
                        with:
                          node-version: 24
                      - run: npm install
                      - run: npm run build{(tests ? "\n      - run: npm test" : "")}
                """,
            // Rust is already installed on the computers of GitHub.
            "rust" => $"""
                      - run: rustup update stable --no-self-update
                {(RustScaffolder.LinuxPackages(p) is { Length: > 0 } packages ? $"      - run: sudo apt-get update && sudo apt-get install -y {packages}\n" : "")}      - run: cargo {(tests ? "test" : "build")}
                """,
            // CMake and a C++ compiler are already installed on the computers of GitHub.
            "cpp" => $"""
                      - run: sudo apt-get update && sudo apt-get install -y cmake g++{(CppLinuxPackages(p) is { Length: > 0 } packages ? " " + packages : "")}
                      - run: cmake -S . -B build && cmake --build build{(tests ? "\n      - run: ctest --test-dir build --output-on-failure" : "")}
                """,
            _ => $"""
                      - uses: actions/setup-java@v5
                        with:
                          distribution: temurin
                          java-version: 21
                      - run: {(p.Type == ProjectType.Mobile ? $"gradle --no-daemon {(tests ? "test" : "assembleDebug")}" : "mvn --batch-mode verify")}
                """
        };
        return $"""
            name: Build

            on:
              push:
              pull_request:

            permissions:
              contents: read

            jobs:
              build:
                runs-on: {os}
                steps:
                  - uses: actions/checkout@v5
            {steps}

            """;
    }

    private static bool IsReact(SoftProject p) => p.Framework is "react" or "react-jsx";

    private static string Dockerfile(SoftProject p)
    {
        var version = $"{Environment.Version.Major}.0";
        return p.Language switch
        {
            "csharp" => $"""
                FROM mcr.microsoft.com/dotnet/sdk:{version} AS build
                WORKDIR /source
                COPY . .
                RUN dotnet publish src/{p.Name} -c Release -o /app

                FROM mcr.microsoft.com/dotnet/aspnet:{version}
                WORKDIR /app
                COPY --from=build /app .
                USER $APP_UID
                EXPOSE 8080
                ENTRYPOINT ["dotnet", "{p.Name}.dll"]

                """,
            "python" when p.Framework == "django" => """
                FROM python:3.13-slim
                WORKDIR /app
                COPY . .
                RUN pip install --no-cache-dir -r requirements.txt && python manage.py collectstatic --no-input
                RUN useradd --create-home app && mkdir /data && chown app /data
                USER app
                ENV DJANGO_DATABASE=/data/site.db
                VOLUME /data
                EXPOSE 8000
                # Give DJANGO_SECRET_KEY and DJANGO_ALLOWED_HOSTS to the container.
                CMD ["sh", "-c", "python manage.py migrate --no-input && exec gunicorn app.wsgi --bind 0.0.0.0:8000"]

                """,
            "python" => $"""
                FROM python:3.13-slim
                WORKDIR /app
                COPY . .
                RUN pip install --no-cache-dir -r requirements.txt
                RUN useradd --create-home app
                USER app
                EXPOSE 8000
                {(p.Framework == "bottle" ? "ENV HOST=0.0.0.0 PORT=8000\n" : "")}CMD {(p.Framework == "flask"
                    ? "[\"python\", \"-m\", \"flask\", \"--app\", \"app.main\", \"run\", \"--host\", \"0.0.0.0\", \"--port\", \"8000\"]"
                    : p.Framework == "bottle"
                    ? "[\"python\", \"-m\", \"app.main\"]"
                    : "[\"python\", \"-m\", \"uvicorn\", \"app.main:app\", \"--host\", \"0.0.0.0\", \"--port\", \"8000\"]")}

                """,
            "rust" => $"""
                FROM rust:1-slim AS build
                WORKDIR /source
                COPY . .
                RUN cargo build --release

                FROM debian:stable-slim
                COPY --from=build /source/target/release/{RustScaffolder.Package(p)} /usr/local/bin/app
                USER 1000
                ENV {RustScaffolder.AddressVariable}=0.0.0.0:3000
                EXPOSE 3000
                ENTRYPOINT ["app"]

                """,
            "typescript" when IsReact(p) || p.Framework == "vue" => """
                FROM node:24-slim AS build
                WORKDIR /source
                COPY . .
                RUN npm install && npm run build

                FROM nginxinc/nginx-unprivileged:stable-alpine
                COPY --from=build /source/dist /usr/share/nginx/html
                EXPOSE 8080

                """,
            "typescript" => """
                FROM node:24-slim
                WORKDIR /app
                COPY . .
                RUN npm install && npm run build && npm prune --omit=dev
                USER node
                EXPOSE 3000
                CMD ["node", "dist/main.js"]

                """,
            "cpp" => $"""
                FROM ubuntu:24.04 AS build
                RUN apt-get update && apt-get install -y cmake g++ git{(CppLinuxPackages(p) is { Length: > 0 } packages ? " " + packages : "")} && rm -rf /var/lib/apt/lists/*
                WORKDIR /source
                COPY . .
                RUN cmake -S . -B build -DCMAKE_BUILD_TYPE=Release && cmake --build build

                FROM ubuntu:24.04
                RUN useradd --create-home app
                COPY --from=build /source/build/{Names.Identifier(p.Name)} /usr/local/bin/app
                USER app
                EXPOSE 8080
                ENTRYPOINT ["app"]

                """,
            _ => """
                FROM maven:3-eclipse-temurin-21 AS build
                WORKDIR /source
                COPY . .
                RUN mvn --batch-mode package -DskipTests

                FROM eclipse-temurin:21-jre
                WORKDIR /app
                COPY --from=build /source/target/*.jar app.jar
                USER 1000
                EXPOSE 8080
                ENTRYPOINT ["java", "-jar", "app.jar"]

                """
        };
    }

    private static string Mit(SoftProject p) => $"""
        MIT License

        Copyright (c) {DateTime.Now.Year} {Owner(p)}

        Permission is hereby granted, free of charge, to any person obtaining a copy
        of this software and associated documentation files (the "Software"), to deal
        in the Software without restriction, including without limitation the rights
        to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
        copies of the Software, and to permit persons to whom the Software is
        furnished to do so, subject to the following conditions:

        The above copyright notice and this permission notice shall be included in all
        copies or substantial portions of the Software.

        THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
        IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
        FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
        AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
        LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
        OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
        SOFTWARE.

        """;
}
