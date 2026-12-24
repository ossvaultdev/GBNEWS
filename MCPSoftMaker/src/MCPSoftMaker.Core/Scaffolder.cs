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

                [*.{ts,js,json,yml,html,csproj,xml}]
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

    private static string Owner(SoftProject p) => p.Author.Length > 0 ? p.Author : $"The {p.Name} authors";

    private static (string Install, string Start, string Test) Commands(SoftProject p) => Multiplatform(p) ? MobileScaffolder.Commands(p) : p.Language switch
    {
        "csharp" => ("", $"dotnet run --project src/{p.Name}", "dotnet test"),
        "python" => ("python -m pip install -r requirements.txt", p.Framework == "fastapi"
            ? "python -m uvicorn app.main:app --reload"
            : "python -m app.main", "python -m pytest"),
        "typescript" => ("npm install", "npm start", "npm test"),
        _ => ("", p.Framework == "swing" ? "mvn compile exec:java" : "mvn spring-boot:run", "mvn test")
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
            "wpf" => "\n    <OutputType>WinExe</OutputType>\n    <UseWPF>true</UseWPF>",
            "winforms" => "\n    <OutputType>WinExe</OutputType>\n    <UseWindowsForms>true</UseWindowsForms>",
            _ => ""
        };
        var packages = p.Framework == "avalonia"
            ? $"""

                 <ItemGroup>
                   <PackageReference Include="Avalonia" Version="{Avalonia}" />
                   <PackageReference Include="Avalonia.Desktop" Version="{Avalonia}" />
                   <PackageReference Include="Avalonia.Themes.Fluent2" Version="{Avalonia}" />
                   <PackageReference Include="Avalonia.Fonts.Inter" Version="{Avalonia}" />
                 </ItemGroup>

               """
            : "";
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

    private const string Css = "body {\n  margin: 0;\n  font-family: system-ui, sans-serif;\n}\n\nmain {\n  max-width: 1100px;\n  margin: 0 auto;\n  padding: 24px;\n}\n";

    // ------------------------------------------------------------ Python

    private static Dictionary<string, string> Python(SoftProject p, bool tests)
    {
        var requirements = p.Framework switch
        {
            "pyside6" => "PySide6>=6.10\n",
            "flask" => "Flask>=3.1\n",
            "fastapi" => "fastapi>=0.120\nuvicorn>=0.38\n",
            _ => ""
        };
        if (tests) requirements += "pytest>=9\n" + (p.Framework == "fastapi" ? "httpx>=0.28\n" : "");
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
        if (p.Framework == "flask")
        {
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

                """;
            files["app/static/site.css"] = Css;
        }
        if (tests)
        {
            files["tests/test_app.py"] = p.Framework switch
            {
                "flask" => "from app.main import app\n\n\ndef test_home() -> None:\n    assert app.test_client().get(\"/\").status_code == 200\n",
                "fastapi" => "from fastapi.testclient import TestClient\n\nfrom app.main import app\n\n\ndef test_status() -> None:\n    assert TestClient(app).get(\"/api/status\").json()[\"state\"] == \"ok\"\n",
                _ => $"from app import APP_NAME\n\n\ndef test_name() -> None:\n    assert APP_NAME == \"{p.Name}\"\n"
            };
        }
        return files;
    }

    // -------------------------------------------------------- TypeScript

    private static Dictionary<string, string> TypeScript(SoftProject p, bool tests)
    {
        var electron = p.Framework == "electron";
        var dependencies = p.Framework switch
        {
            "electron" => "",
            "express" => "\"express\": \"^5.3.0\"",
            _ => "\"ejs\": \"^7.0.2\", \"express\": \"^5.3.0\""
        };
        var development = "\"@types/node\": \"^26.6.12\", \"tsx\": \"^4.23.16\", \"typescript\": \"^7.1.2\"" +
                          (electron ? ", \"electron\": \"^45.8.2\"" : ", \"@types/express\": \"^5.0.6\"");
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
        var spring = p.Framework != "swing";
        var starters = p.Framework == "spring-thymeleaf" ? new[] { "webmvc", "thymeleaf" } : ["webmvc"];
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
                    <dependency>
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
                      <plugin>
                        <groupId>org.codehaus.mojo</groupId>
                        <artifactId>exec-maven-plugin</artifactId>
                        <version>3.6.1</version>
                      </plugin>
                    </plugins>
                  </build>
                </project>

                """;
        var files = new Dictionary<string, string>
        {
            ["pom.xml"] = pom,
            [folder + "AppInfo.java"] = $"package {package};\n\npublic final class AppInfo {{\n    public static final String NAME = \"{p.Name}\";\n\n    private AppInfo() {{\n    }}\n}}\n",
            [folder + "Main.java"] = spring
                ? $$"""
                    package {{package}};

                    import org.springframework.boot.SpringApplication;
                    import org.springframework.boot.autoconfigure.SpringBootApplication;

                    @SpringBootApplication
                    public class Main {
                        public static void main(String[] args) {
                            SpringApplication.run(Main.class, args);
                        }
                    }

                    """
                : $$"""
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
            "python" => $"""
                FROM python:3.13-slim
                WORKDIR /app
                COPY . .
                RUN pip install --no-cache-dir -r requirements.txt
                RUN useradd --create-home app
                USER app
                EXPOSE 8000
                CMD {(p.Framework == "flask"
                    ? "[\"python\", \"-m\", \"flask\", \"--app\", \"app.main\", \"run\", \"--host\", \"0.0.0.0\", \"--port\", \"8000\"]"
                    : "[\"python\", \"-m\", \"uvicorn\", \"app.main:app\", \"--host\", \"0.0.0.0\", \"--port\", \"8000\"]")}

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
