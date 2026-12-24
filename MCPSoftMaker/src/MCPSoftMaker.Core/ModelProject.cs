using System.Reflection;

namespace MCPSoftMaker.Core;

/// <summary>
/// The C# projects written for the models: a library without any package (Name.Models), and an optional
/// REST server (Name.Api). They stand beside the program, so they also serve one written in another language.
/// </summary>
public static class ModelProject
{
    private static readonly string Dotnet = $"net{Environment.Version.Major}.0";
    private static readonly string[] Portable = ["TextGenerator.cs", "TextGeneratorTrainer.cs", "TextClassifier.cs", "OllamaChat.cs"];
    private const string Replaced = "// Written by MCPSoftMaker, which replaces this file when the models change. Write your code in another file.\n";

    private static readonly HashSet<string> Reserved = new(StringComparer.OrdinalIgnoreCase)
    {
        "TextGenerator", "TextGeneratorTrainer", "TextGeneratorOptions", "TextGeneratorProgress", "TrainedTextGenerator",
        "TextClassifier", "TrainedTextClassifier", "TextPrediction", "LabeledText", "OllamaChat", "Models", "Api", "Finance", "System", "Microsoft"
    };

    private static string Library(SoftProject p) => $"src/{p.Name}.Models/";
    private static string Server(SoftProject p) => $"src/{p.Name}.Api/";
    private static string Namespace(SoftProject p) => Names.Identifier(p.Name) + ".Models";

    public static bool HasServer(SoftProject project) => File.Exists(Path.Combine(project.Folder, Server(project), "Program.cs"));

    public static bool HasFinance(SoftProject project) => File.Exists(Path.Combine(project.Folder, Finance(project), "Market.cs"));

    private static string Finance(SoftProject p) => $"src/{p.Name}.Finance/";
    public static string FinanceNamespace(SoftProject p) => Names.Identifier(p.Name) + ".Finance";

    /// <summary>The name of a model is the name of a C# class.</summary>
    public static string ClassName(SoftProject project, string name)
    {
        name = Names.Item(name);
        name = char.ToUpperInvariant(name[0]) + name[1..];
        return !Reserved.Contains(name) && !name.Equals(Names.Identifier(project.Name), StringComparison.OrdinalIgnoreCase)
            ? name
            : throw new InvalidOperationException($"The name \"{name}\" is reserved. Choose another one, such as {name}Model.");
    }

    /// <summary>How to call a model from the program.</summary>
    public static string Usage(SoftProject project, AiModel model) => $"{Namespace(project)}.{model.Name}." + model.Kind switch
    {
        ModelService.Generation => "Generate(\"Once upon a time\", length: 200)",
        ModelService.Classification => "Predict(\"text to sort\").Label",
        _ => "Start().AskAsync(\"question\")"
    };

    public static string Route(AiModel model) => $"/api/models/{model.Name}/" + model.Kind switch
    {
        ModelService.Generation => "generate",
        ModelService.Classification => "classify",
        _ => "chat"
    };

    public static void WriteModel(SoftProject project, AiModel model, byte[]? content)
    {
        WriteLibrary(project);
        var folder = Library(project);
        if (content is not null) File.WriteAllBytes(Path.Combine(project.Folder, folder, model.Name + ".model"), content);
        var type = model.Kind == ModelService.Generation ? "TextGenerator" : "TextClassifier";
        var body = model.Kind == ModelService.Ollama
            ? $$"""
              /// <summary>The large model {{model.Source}}, run by Ollama.</summary>
              public static class {{model.Name}}
              {
                  /// <summary>Starts a conversation. Dispose it when it is finished.</summary>
                  public static OllamaChat Start(string address = "http://127.0.0.1:11434/") => new("{{model.Source}}", address);
              }

              """
            : $$"""
              /// <summary>{{model.Kind}}, created on {{model.CreatedAt:yyyy-MM-dd}}. The model is inside the assembly: there is no file to install.</summary>
              public static class {{model.Name}}
              {
                  private static readonly Lazy<{{type}}> Loaded = new(() =>
                  {
                      using var stream = typeof({{model.Name}}).Assembly.GetManifestResourceStream("{{model.Name}}.model")
                          ?? throw new InvalidOperationException("The model {{model.Name}} is missing.");
                      return {{type}}.Load(stream);
                  });

                  public static {{type}} Model => Loaded.Value;

              {{(model.Kind == ModelService.Generation
                  ? "    /// <summary>Continues a text. The same seed gives the same answer.</summary>\n" +
                    "    public static string Generate(string prompt, int length = 200, double temperature = 0.7, int? seed = null, CancellationToken cancellationToken = default) =>\n" +
                    "        Model.Generate(prompt, length, temperature, seed, cancellationToken);"
                  : "    /// <summary>Finds the category of a text.</summary>\n" +
                    "    public static TextPrediction Predict(string text) => Model.Predict(text);")}}
              }

              """;
        Write(project, folder + model.Name + ".cs", $"{Replaced}namespace {Namespace(project)};\n\n{body}");
    }

    /// <summary>Program.cs and appsettings.json are written once: they belong to the user.</summary>
    public static string WriteServer(SoftProject project, IReadOnlyList<AiModel> models)
    {
        WriteLibrary(project);
        var (folder, name) = (Server(project), Names.Identifier(project.Name));
        if (Directory.Exists(Path.Combine(project.Folder, folder)) && !HasServer(project))
        {
            throw new InvalidOperationException($"{folder} already exists and was not written by MCPSoftMaker.");
        }
        WriteOnce(project, folder + $"{project.Name}.Api.csproj", $"""
            <Project Sdk="Microsoft.NET.Sdk.Web">

              <PropertyGroup>
                <TargetFramework>{Dotnet}</TargetFramework>
                <RootNamespace>{name}.Api</RootNamespace>
                <Nullable>enable</Nullable>
                <ImplicitUsings>enable</ImplicitUsings>
              </PropertyGroup>

              <ItemGroup>
                <ProjectReference Include="../{project.Name}.Models/{project.Name}.Models.csproj" />
              </ItemGroup>

            </Project>

            """);
        WriteOnce(project, folder + "appsettings.json", """
            {
              "Urls": "http://127.0.0.1:5080",
              "Logging": { "LogLevel": { "Default": "Information", "Microsoft.AspNetCore": "Warning" } }
            }

            """);
        WriteOnce(project, folder + "Program.cs", $$"""
            using System.Security.Cryptography;
            using System.Text;
            using {{name}}.Api;

            var builder = WebApplication.CreateBuilder(args);
            builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 1_000_000);
            var app = builder.Build();

            // Set the environment variable API_KEY before opening the server to other computers:
            // each request must then send it in the X-Api-Key header.
            if (Environment.GetEnvironmentVariable("API_KEY") is { Length: > 0 } key)
            {
                app.Use(async (context, next) =>
                {
                    var given = context.Request.Headers["X-Api-Key"].ToString();
                    if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(given), Encoding.UTF8.GetBytes(key)))
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return;
                    }
                    await next(context);
                });
            }

            app.MapGet("/api/status", () => new { status = "ok" });
            app.MapModels();
            app.Run();

            """);

        var finance = HasFinance(project);
        if (finance)
        {
            AddReference(Path.Combine(project.Folder, folder, $"{project.Name}.Api.csproj"), $"{project.Name}.Finance");
            Write(project, folder + "FinanceEndpoints.cs", FinanceRoutes(name));
        }

        var routes = string.Concat(models.Select(m => m.Kind switch
        {
            ModelService.Generation => $$"""
                        app.MapPost("{{Route(m)}}", (GenerateRequest request, CancellationToken token) =>
                            request.Prompt is not { Length: <= MaximumText } || request.Length is < 1 or > MaximumLength || request.Temperature is < 0 or > 5
                                ? Refused
                                : Results.Ok(new { text = Models.{{m.Name}}.Generate(request.Prompt, request.Length, request.Temperature, request.Seed, token) }));

                """,
            ModelService.Classification => $$"""
                        app.MapPost("{{Route(m)}}", (ClassifyRequest request) =>
                            request.Text is not { Length: <= MaximumText } ? Refused : Results.Ok(Models.{{m.Name}}.Predict(request.Text)));

                """,
            _ => $$"""
                        app.MapPost("{{Route(m)}}", async (ChatRequest request, CancellationToken token) =>
                        {
                            if (request.Question is not { Length: > 0 and <= MaximumText } || string.IsNullOrWhiteSpace(request.Question)) return Refused;
                            try
                            {
                                using var chat = Models.{{m.Name}}.Start();
                                return Results.Ok(new { answer = await chat.AskAsync(request.Question, cancellationToken: token) });
                            }
                            catch (InvalidOperationException exception)
                            {
                                return Results.Problem(exception.Message, statusCode: StatusCodes.Status502BadGateway);
                            }
                        });

                """
        }));
        var list = string.Join(", ", models.Select(m => $"new ModelInfo(\"{m.Name}\", \"{m.Kind}\", \"{Route(m)}\")"));
        Write(project, folder + "ModelEndpoints.cs", $$"""
            {{Replaced.TrimEnd()}}
            namespace {{name}}.Api;

            public sealed record ModelInfo(string Name, string Kind, string Route);
            public sealed record GenerateRequest(string? Prompt, int Length = 200, double Temperature = 0.7, int? Seed = null);
            public sealed record ClassifyRequest(string? Text);
            public sealed record ChatRequest(string? Question);

            public static class ModelEndpoints
            {
                private const int MaximumText = 20_000;
                private const int MaximumLength = 2_000;
                private static readonly ModelInfo[] List = [{{list}}];
                private static readonly IResult Refused = Results.BadRequest(new { error = $"Send a text of {MaximumText} characters at most and a valid length (1 to {MaximumLength})." });

                public static void MapModels(this WebApplication app)
                {
                    app.MapGet("/api/models", () => List);{{(finance ? "\n        app.MapFinance();" : "")}}
            {{routes.TrimEnd()}}
                }
            }

            """);
        Write(project, folder + "requests.http",
            "# Examples to send from Visual Studio, or from Visual Studio Code with the REST Client extension.\n" +
            "@server = http://127.0.0.1:5080\n\nGET {{server}}/api/status\n\n###\nGET {{server}}/api/models\n" +
            string.Concat(models.Select(m => $"\n###\nPOST {{{{server}}}}{Route(m)}\nContent-Type: application/json\n\n" + m.Kind switch
            {
                ModelService.Generation => "{ \"prompt\": \"Once upon a time\", \"length\": 200 }\n",
                ModelService.Classification => "{ \"text\": \"text to sort\" }\n",
                _ => "{ \"question\": \"Hello\" }\n"
            })) + (finance ? "\n###\nGET {{server}}/api/market/AAPL/forecast?model=Average&steps=5\n\n###\nGET {{server}}/api/market/AAPL/news\n\n###\nGET {{server}}/api/macro/UNRATE\n" : ""));
        AddToSolution(project, $"{folder}{project.Name}.Api.csproj");
        return Path.GetFullPath(Path.Combine(project.Folder, folder));
    }

    private static void WriteLibrary(SoftProject project)
    {
        if (!Directory.Exists(project.Folder)) throw new InvalidOperationException($"The folder {project.Folder} no longer exists.");
        var folder = Library(project);
        var file = $"{project.Name}.Models.csproj";
        WriteOnce(project, folder + file, $"""
            <Project Sdk="Microsoft.NET.Sdk">

              <PropertyGroup>
                <TargetFramework>{Dotnet}</TargetFramework>
                <RootNamespace>{Namespace(project)}</RootNamespace>
                <Nullable>enable</Nullable>
                <ImplicitUsings>enable</ImplicitUsings>
              </PropertyGroup>

              <ItemGroup>
                <EmbeddedResource Include="*.model" LogicalName="%(Filename)%(Extension)" />
              </ItemGroup>

            </Project>

            """);
        foreach (var source in Portable)
        {
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(source)!;
            using var reader = new StreamReader(stream);
            Write(project, folder + source, Replaced + reader.ReadToEnd().Replace("MCPSoftMaker.Core.Portable", Namespace(project)));
        }
        AddToSolution(project, folder + file);
        AddReference(Program(project), $"{project.Name}.Models");
    }

    /// <summary>Writes the library of financial functions.</summary>
    public static void WriteFinance(SoftProject project, IReadOnlyDictionary<string, string> files)
    {
        if (!Directory.Exists(project.Folder)) throw new InvalidOperationException($"The folder {project.Folder} no longer exists.");
        var folder = Finance(project);
        var file = $"{project.Name}.Finance.csproj";
        WriteOnce(project, folder + file, $"""
            <Project Sdk="Microsoft.NET.Sdk">

              <PropertyGroup>
                <TargetFramework>{Dotnet}</TargetFramework>
                <RootNamespace>{FinanceNamespace(project)}</RootNamespace>
                <Nullable>enable</Nullable>
                <ImplicitUsings>enable</ImplicitUsings>
              </PropertyGroup>

              <ItemGroup>
            {FinanceService.LibraryPackages().TrimEnd()}
              </ItemGroup>

            </Project>

            """);
        foreach (var (path, content) in files) Write(project, folder + path, Replaced + content);
        AddToSolution(project, folder + file);
        AddReference(Program(project), $"{project.Name}.Finance");
    }

    /// <summary>Writes a new MCP server, in C# whatever the language of the program. Its files belong to the user.</summary>
    /// <returns>Its folder in the project.</returns>
    public static string WriteMcpServer(SoftProject project, string server, string description, IReadOnlyList<McpToolInfo> tools)
    {
        var name = $"{project.Name}.{Names.Identifier(server)}.Mcp";
        var folder = $"src/{name}";
        if (Directory.Exists(Path.Combine(project.Folder, folder))) throw new InvalidOperationException($"{folder} already exists. Choose another name for the server.");
        var space = Names.Identifier(project.Name) + "." + Names.Identifier(server) + "Server";
        Write(project, $"{folder}/{name}.csproj", $"""
            <Project Sdk="Microsoft.NET.Sdk">

              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>{Dotnet}</TargetFramework>
                <RootNamespace>{space}</RootNamespace>
                <Nullable>enable</Nullable>
                <ImplicitUsings>enable</ImplicitUsings>
              </PropertyGroup>

              <ItemGroup>
                <PackageReference Include="Microsoft.Extensions.Hosting" Version="11.0.1" />
                <PackageReference Include="ModelContextProtocol" Version="2.5.0" />
              </ItemGroup>

            </Project>

            """);
        var instructions = description.Length == 0 ? "" : $"options => options.ServerInstructions = {Literal(description)}";
        Write(project, $"{folder}/Program.cs", $$"""
            using Microsoft.Extensions.DependencyInjection;
            using Microsoft.Extensions.Hosting;
            using Microsoft.Extensions.Logging;
            using {{space}};

            var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { Args = args, ContentRootPath = AppContext.BaseDirectory });
            // The standard output carries the protocol: never write to it, and send the messages to the standard error.
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);
            builder.Logging.SetMinimumLevel(LogLevel.Warning);
            builder.Services
                .AddMcpServer({{instructions}})
                .WithStdioServerTransport()
                .WithTools<ServerTools>();
            await builder.Build().RunAsync();

            """);
        var methods = tools.Select(t => $$"""
                [McpServerTool(Name = "{{t.Name}}"), Description({{Literal(t.Description)}})]
                public static string {{(t.MethodName is "ServerTools" ? "RunServerTools" : t.MethodName)}}({{string.Join(", ", t.Parameters.Select(p => $"{p.Type}{(p.Optional ? "?" : "")} @{p.Name}{(p.Optional ? " = null" : "")}"))}})
                {
                    // To do: write the work of this tool. Check the values: they come from a model.
                    return "{{t.Name}} answers, but its work is not written yet.";
                }

            """);
        Write(project, $"{folder}/ServerTools.cs", $$"""
            using System.ComponentModel;
            using ModelContextProtocol.Server;

            namespace {{space}};

            /// <summary>The tools that Claude can call. Each description tells Claude when to use the tool.</summary>
            [McpServerToolType]
            public sealed class ServerTools
            {
            {{string.Join("\n", methods).TrimEnd()}}
            }

            """);
        AddToSolution(project, $"{folder}/{name}.csproj");
        return folder;
    }

    /// <summary>A C# text: a JSON text without special characters is one.</summary>
    private static string Literal(string text) => System.Text.Json.JsonSerializer.Serialize(text);

    private static string FinanceRoutes(string name) => $$"""
        {{Replaced.TrimEnd()}}
        using System.Text.Json;
        using {{name}}.Finance;

        namespace {{name}}.Api;

        public static class FinanceEndpoints
        {
            public static void MapFinance(this WebApplication app)
            {
                var api = app.MapGroup("/api").AddEndpointFilter(async (context, next) =>
                {
                    try
                    {
                        return await next(context);
                    }
                    catch (ArgumentException exception)
                    {
                        return Results.BadRequest(new { error = exception.Message });
                    }
                    catch (Exception exception) when (exception is HttpRequestException or InvalidOperationException or JsonException
                                                      || exception is OperationCanceledException && !context.HttpContext.RequestAborted.IsCancellationRequested)
                    {
                        return Results.Problem(exception.Message, statusCode: StatusCodes.Status502BadGateway);
                    }
                });
                api.MapGet("/market/instruments", (string? search) => Market.Search(search ?? ""));
                api.MapGet("/market/{symbol}/history", (string symbol, string? range, CancellationToken token) =>
                    Market.HistoryAsync(symbol, range ?? "1y", token));
                api.MapGet("/market/{symbol}/forecast", async (string symbol, string? model, int? steps, string? range, CancellationToken token) =>
                    await Market.ForecastAsync(await Market.HistoryAsync(symbol, range ?? "1y", token), model ?? "Average", steps ?? 5, token));
                api.MapGet("/market/{symbol}/news", (string symbol, CancellationToken token) => Market.NewsAsync(symbol, cancellationToken: token));
                api.MapGet("/market/{symbol}/actions", (string symbol, CancellationToken token) => Market.CorporateActionsAsync(symbol, token));
                api.MapGet("/macro", () => Market.MacroSeries);
                api.MapGet("/macro/{code}", (string code, CancellationToken token) => Market.MacroAsync(code, token));
            }
        }

        """;

    private static string Program(SoftProject project) => Path.Combine(project.Folder, "src", project.Name, project.Name + ".csproj");

    /// <summary>Lets a C# program call a library that stands beside it.</summary>
    private static void AddReference(string program, string library)
    {
        if (!File.Exists(program)) return;
        var text = File.ReadAllText(program);
        var end = text.LastIndexOf("</Project>", StringComparison.Ordinal);
        if (end < 0 || text.Contains(library + ".csproj", StringComparison.OrdinalIgnoreCase)) return;
        File.WriteAllText(program, text.Insert(end,
            $"  <ItemGroup>\n    <ProjectReference Include=\"../{library}/{library}.csproj\" />\n  </ItemGroup>\n\n"));
    }

    private static void AddToSolution(SoftProject project, string path)
    {
        var solution = Directory.EnumerateFiles(project.Folder, "*.slnx").FirstOrDefault() ?? Path.Combine(project.Folder, project.Name + ".slnx");
        var text = File.Exists(solution) ? File.ReadAllText(solution) : "<Solution>\n</Solution>\n";
        var end = text.LastIndexOf("</Solution>", StringComparison.Ordinal);
        if (end < 0 || text.Replace('\\', '/').Contains(path, StringComparison.OrdinalIgnoreCase)) return;
        File.WriteAllText(solution, text.Insert(end, $"  <Project Path=\"{path}\" />\n"));
    }

    private static void WriteOnce(SoftProject project, string path, string content)
    {
        if (!File.Exists(Path.Combine(project.Folder, path))) Write(project, path, content);
    }

    internal static void Write(SoftProject project, string path, string content)
    {
        var full = Path.Combine(project.Folder, path);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllText(full, content.ReplaceLineEndings("\n"));
    }
}
