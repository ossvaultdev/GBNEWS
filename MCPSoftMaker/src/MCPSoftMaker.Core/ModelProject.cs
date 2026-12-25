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
        "TextClassifier", "TrainedTextClassifier", "TextPrediction", "LabeledText", "OllamaChat", "Models", "Api", "Finance", "Agents",
        "Agent", "AgentArguments", "AgentCall", "AgentCallResult", "AgentOptions", "AgentParameter", "AgentResult", "AgentStep", "AgentTool", "AgentTurn",
        "ClaudeAgentModel", "OllamaAgentModel", "Program", "Task", "Lazy", "Action", "Func", "System", "Microsoft"
    };

    private static string Library(SoftProject p) => $"src/{p.Code}.Models/";
    private static string Server(SoftProject p) => $"src/{p.Code}.Api/";
    private static string Agents(SoftProject p) => $"src/{p.Code}.Agents/";
    private static string AgentsNamespace(SoftProject p) => Names.Identifier(p.Code) + ".Agents";
    private static string Namespace(SoftProject p) => Names.Identifier(p.Code) + ".Models";

    public static bool HasServer(SoftProject project) => File.Exists(Path.Combine(project.Folder, Server(project), "Program.cs"));

    public static bool HasFinance(SoftProject project) => File.Exists(Path.Combine(project.Folder, Finance(project), "Market.cs"));

    private static string Finance(SoftProject p) => $"src/{p.Code}.Finance/";
    public static string FinanceNamespace(SoftProject p) => Names.Identifier(p.Code) + ".Finance";

    /// <summary>The name of a model is the name of a C# class.</summary>
    public static string ClassName(SoftProject project, string name)
    {
        name = Names.Item(name);
        name = char.ToUpperInvariant(name[0]) + name[1..];
        return !Reserved.Contains(name) && !name.Equals(Names.Identifier(project.Code), StringComparison.OrdinalIgnoreCase)
            ? name
            : throw new InvalidOperationException($"The name \"{name}\" is reserved. Choose another one, such as {name}Model.");
    }

    /// <summary>How to call a model from the program.</summary>
    public static string Usage(SoftProject project, AiModel model) => AgentService.IsAgent(model)
        ? $"await {AgentsNamespace(project)}.{model.Name}.Create(progress, approve).RunAsync(\"task\", cancellationToken)"
        : $"{Namespace(project)}.{model.Name}." + model.Kind switch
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
    public static string WriteServer(SoftProject project, IReadOnlyList<AiModel> all)
    {
        WriteLibrary(project);
        var models = all.Where(m => !AgentService.IsAgent(m)).ToArray();
        var agents = all.Where(AgentService.IsAgent).ToArray();
        var (folder, name) = (Server(project), Names.Identifier(project.Code));
        if (Directory.Exists(Path.Combine(project.Folder, folder)) && !HasServer(project))
        {
            throw new InvalidOperationException($"{folder} already exists and was not written by MCPSoftMaker.");
        }
        WriteOnce(project, folder + $"{project.Code}.Api.csproj", $"""
            <Project Sdk="Microsoft.NET.Sdk.Web">

              <PropertyGroup>
                <TargetFramework>{Dotnet}</TargetFramework>
                <RootNamespace>{name}.Api</RootNamespace>
                <Nullable>enable</Nullable>
                <ImplicitUsings>enable</ImplicitUsings>
              </PropertyGroup>

              <ItemGroup>
                <ProjectReference Include="../{project.Code}.Models/{project.Code}.Models.csproj" />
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
            AddReference(Path.Combine(project.Folder, folder, $"{project.Code}.Api.csproj"), $"{project.Code}.Finance");
            Write(project, folder + "FinanceEndpoints.cs", FinanceRoutes(name));
        }

        if (agents.Length > 0) AddReference(Path.Combine(project.Folder, folder, $"{project.Code}.Api.csproj"), $"{project.Code}.Agents");
        if (agents.Length > 0) Write(project, folder + "AgentEndpoints.cs", AgentRoutes(project, agents));
        else File.Delete(Path.Combine(project.Folder, folder, "AgentEndpoints.cs"));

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
                    app.MapGet("/api/models", () => List);{{(finance ? "\n        app.MapFinance();" : "")}}{{(agents.Length > 0 ? "\n        app.MapAgents();" : "")}}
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
            })) + (finance ? "\n###\nGET {{server}}/api/market/AAPL/forecast?model=Average&steps=5\n\n###\nGET {{server}}/api/market/AAPL/news\n\n###\nGET {{server}}/api/macro/UNRATE\n" : "") +
            string.Concat(agents.Select(a => $"\n###\nPOST {{{{server}}}}{AgentRoute(a)}\nContent-Type: application/json\n\n{{ \"task\": \"What can you do?\" }}\n")));
        AddToSolution(project, $"{folder}{project.Code}.Api.csproj");
        return Path.GetFullPath(Path.Combine(project.Folder, folder));
    }

    private static void WriteLibrary(SoftProject project)
    {
        if (!Directory.Exists(project.Folder)) throw new InvalidOperationException($"The folder {project.Folder} no longer exists.");
        var folder = Library(project);
        var file = $"{project.Code}.Models.csproj";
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
        AddReference(Program(project), $"{project.Code}.Models");
    }

    /// <summary>Writes the library of financial functions.</summary>
    public static void WriteFinance(SoftProject project, IReadOnlyDictionary<string, string> files)
    {
        if (!Directory.Exists(project.Folder)) throw new InvalidOperationException($"The folder {project.Folder} no longer exists.");
        var folder = Finance(project);
        var file = $"{project.Code}.Finance.csproj";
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
        // A phone cannot run this library: it asks the REST server.
        if (project.Type != ProjectType.Mobile) AddReference(Program(project), $"{project.Code}.Finance");
    }

    // ------------------------------------------------------------ Security

    private static readonly string[] SecuritySources = ["Keccak.cs", "MlKem.cs", "ChaChaPoly.cs", "Crypto.cs", "TcpChannel.cs", "Protection.cs"];

    private static string Security(SoftProject p) => $"src/{p.Code}.Security/";
    public static string SecurityNamespace(SoftProject p) => Names.Identifier(p.Code) + ".Security";
    public static bool HasSecurity(SoftProject project) => File.Exists(Path.Combine(project.Folder, Security(project), "Crypto.cs"));

    /// <summary>
    /// Writes the homemade security library into the project: the ciphers, the TCP channel, the post-quantum
    /// ML-KEM and the anti-debug guard, with no outside package. A phone asks the REST server instead of holding it.
    /// </summary>
    public static void WriteSecurity(SoftProject project)
    {
        if (!Directory.Exists(project.Folder)) throw new InvalidOperationException($"The folder {project.Folder} no longer exists.");
        var (folder, space) = (Security(project), SecurityNamespace(project));
        var file = $"{project.Code}.Security.csproj";
        WriteOnce(project, folder + file, $"""
            <Project Sdk="Microsoft.NET.Sdk">

              <PropertyGroup>
                <TargetFramework>{Dotnet}</TargetFramework>
                <RootNamespace>{space}</RootNamespace>
                <Nullable>enable</Nullable>
                <ImplicitUsings>enable</ImplicitUsings>
              </PropertyGroup>

            </Project>

            """);
        foreach (var source in SecuritySources)
        {
            using var reader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(source)!);
            Write(project, folder + source, reader.ReadToEnd().Replace("MCPSoftMaker.Core.Secure", space));
        }
        AddToSolution(project, folder + file);
        if (project.Type != ProjectType.Mobile) AddReference(Program(project), $"{project.Code}.Security");
    }

    // ------------------------------------------------------------ Agents

    public static string AgentRoute(AiModel agent) => $"/api/agents/{agent.Name}/run";

    /// <summary>Writes the library of the agents and one of them. The file of its own tools belongs to the user: only missing tools are added to it.</summary>
    public static void WriteAgent(SoftProject project, AgentDefinition d)
    {
        if (!Directory.Exists(project.Folder)) throw new InvalidOperationException($"The folder {project.Folder} no longer exists.");
        var (folder, space) = (Agents(project), AgentsNamespace(project));
        WriteOnce(project, $"{folder}{project.Code}.Agents.csproj", $"""
            <Project Sdk="Microsoft.NET.Sdk">

              <PropertyGroup>
                <TargetFramework>{Dotnet}</TargetFramework>
                <RootNamespace>{space}</RootNamespace>
                <Nullable>enable</Nullable>
                <ImplicitUsings>enable</ImplicitUsings>
              </PropertyGroup>

              <ItemGroup>
                <PackageReference Include="Anthropic" Version="13.25.0" />
              </ItemGroup>

            </Project>

            """);
        foreach (var source in new[] { "Agent.cs", "OllamaAgentModel.cs", "ClaudeAgentModel.cs" })
        {
            using var reader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(source)!);
            Write(project, folder + source, Replaced + reader.ReadToEnd().Replace("MCPSoftMaker.Core.Portable", space).Replace("LMMarketPulse", space));
        }

        var own = AgentService.ParseTools(d);
        var tools = new List<string> { "AgentTools.CurrentTime" };
        if (d.ReadFiles) tools.Add($".. AgentTools.ReadFiles({Literal(d.Folder)})");
        if (d.WriteFiles) tools.Add($"AgentTools.WriteFile({Literal(d.Folder)})");
        tools.AddRange(own.Select(t =>
            $"new({Literal(t.Name)}, {Literal(t.Description)}, [{string.Join(", ", t.Parameters.Select(p => $"new(\"{p.Name}\", \"{(p.Type == "double" ? "number" : p.Type)}\"{(p.Optional ? ", true" : "")})"))}],\n" +
            $"            (arguments, token) => {d.Name}Tools.{t.MethodName}({string.Concat(t.Parameters.Select(p => $"arguments.{Reader(p)}(\"{p.Name}\"), "))}token){(t.NeedsApproval ? ", NeedsApproval: true" : "")})"));
        var model = d.Provider == AgentService.Claude
            ? $"new ClaudeAgentModel({Literal(d.Model)}, {d.AnswerTokens}, {Literal(d.Effort)})"
            : $"new OllamaAgentModel({Literal(d.Model)}, {d.AnswerTokens})";
        Write(project, $"{folder}{d.Name}.cs", $$"""
            {{Replaced.TrimEnd()}}
            namespace {{space}};

            /// <summary>{{(d.Recursive ? "A recursive AI agent: it can give parts of its work to other agents." : "A simple AI agent.")}}</summary>
            public static class {{d.Name}}
            {
                private static readonly Lazy<IAgentModel> Model = new(() => {{model}});

                public static AgentOptions Options { get; } = new()
                {
                    Instructions = {{Literal(d.Instructions)}},
                    MaxTurns = {{d.MaxTurns}}, MaxDepth = {{(d.Recursive ? d.MaxDepth : 0)}}, MaxAgents = {{(d.Recursive ? d.MaxAgents : 1)}}, MaxTokens = {{d.TotalTokens}},
                    TimeLimit = TimeSpan.FromMinutes({{d.Minutes}}), MaxParallel = {{d.Parallel}}
                };

                public static IReadOnlyList<AgentTool> Tools { get; } =
                [
                    {{string.Join(",\n        ", tools)}}
                ];

                /// <param name="progress">Receives each step, possibly from several threads.</param>
                /// <param name="approve">Asks the person before a sensitive tool runs. Without it, these tools are refused.</param>
                public static Agent Create(Action<AgentStep>? progress = null, Func<AgentCall, CancellationToken, Task<bool>>? approve = null) =>
                    new(Model.Value, Options, Tools) { Progress = progress, Approve = approve };
            }

            """);

        if (own.Count > 0)
        {
            var path = $"{folder}{d.Name}Tools.cs";
            WriteOnce(project, path, $"namespace {space};\n\n/// <summary>The own tools of {d.Name}. This file is yours: MCPSoftMaker only adds the missing tools to it.</summary>\npublic static class {d.Name}Tools\n{{\n}}\n");
            var text = File.ReadAllText(Path.Combine(project.Folder, path)).ReplaceLineEndings("\n");
            foreach (var tool in own.Where(t => !text.Contains($" {t.MethodName}(", StringComparison.Ordinal)))
            {
                var end = text.LastIndexOf('}');
                if (end < 0) throw new InvalidOperationException($"{path} is not complete: correct it first.");
                text = text.Insert(end, $$"""

                        /// <summary>{{System.Security.SecurityElement.Escape(tool.Description)}}</summary>
                        public static Task<string> {{tool.MethodName}}({{string.Concat(tool.Parameters.Select(p => $"{p.Type}{(p.Optional ? "?" : "")} @{p.Name}, "))}}CancellationToken cancellationToken)
                        {
                            // To do: write the work of this tool. Check the values: they come from a model.
                            throw new NotImplementedException("{{tool.Name}} is not written yet.");
                        }

                    """.ReplaceLineEndings("\n"));
            }
            Write(project, path, text);
        }
        AddToSolution(project, $"{folder}{project.Code}.Agents.csproj");
        if (project.Type != ProjectType.Mobile) AddReference(Program(project), $"{project.Code}.Agents");

        static string Reader(McpParameter p) => p.Type switch { "int" => "Integer", "double" => "Number", "bool" => "Flag", _ => "Text" } + (p.Optional ? "OrNull" : "");
    }

    public static void DeleteAgent(SoftProject project, string name) => File.Delete(Path.Combine(project.Folder, Agents(project), name + ".cs"));

    /// <summary>Writes the program that runs the agents in a terminal.</summary>
    public static void WriteAgentProgram(SoftProject project, IReadOnlyList<AiModel> agents)
    {
        var name = $"{project.Code}.AgentApp";
        var folder = $"src/{name}/";
        WriteOnce(project, $"{folder}{name}.csproj", $"""
            <Project Sdk="Microsoft.NET.Sdk">

              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>{Dotnet}</TargetFramework>
                <RootNamespace>{Names.Identifier(project.Code)}.AgentApp</RootNamespace>
                <Nullable>enable</Nullable>
                <ImplicitUsings>enable</ImplicitUsings>
              </PropertyGroup>

              <ItemGroup>
                <ProjectReference Include="../{project.Code}.Agents/{project.Code}.Agents.csproj" />
              </ItemGroup>

            </Project>

            """);
        Write(project, folder + "Program.cs", $$"""
            {{Replaced.TrimEnd()}}
            using System.Text;
            using {{AgentsNamespace(project)}};

            var agents = new Dictionary<string, Func<Action<AgentStep>, Func<AgentCall, CancellationToken, Task<bool>>, Agent>>(StringComparer.OrdinalIgnoreCase)
            {
                {{string.Join(",\n    ", agents.Select(a => $"[\"{a.Name}\"] = {a.Name}.Create"))}}
            };
            Console.OutputEncoding = Encoding.UTF8;
            if (args.Length == 0 || !agents.TryGetValue(args[0], out var create))
            {
                Console.Error.WriteLine($"Usage: dotnet run --project src/{{name}} -- <agent> [task]\nAgents: {string.Join(", ", agents.Keys)}");
                return 2;
            }

            using var stop = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true;
                stop.Cancel();
            };
            var screen = new Lock();
            var agent = create(Show, Ask);
            if (args.Length > 1) return await RunAsync(string.Join(' ', args.Skip(1)));

            Console.WriteLine("Write a task, or nothing to leave.");
            while (Console.ReadLine() is { } task && !string.IsNullOrWhiteSpace(task) && !stop.IsCancellationRequested) await RunAsync(task);
            return 0;

            async Task<int> RunAsync(string task)
            {
                try
                {
                    var result = await agent.RunAsync(task, stop.Token);
                    Console.WriteLine(result.Answer);
                    Console.Error.WriteLine($"[{(result.Finished ? "Finished" : $"Not finished: {result.Reason}")} {result.Agents} agents, {result.Turns} turns, {result.Tokens} tokens]");
                    return result.Finished ? 0 : 1;
                }
                catch (InvalidOperationException exception)
                {
                    Console.Error.WriteLine(exception.Message);
                    return 1;
                }
                catch (OperationCanceledException)
                {
                    Console.Error.WriteLine("Stopped.");
                    return 1;
                }
            }

            void Show(AgentStep step)
            {
                if (step.Kind is "task" or "answer" && step.Depth == 0) return;
                var text = step.Text.ReplaceLineEndings(" ");
                lock (screen) Console.Error.WriteLine($"{new string(' ', step.Depth * 2)}[{step.Agent}] {step.Kind}: {(text.Length > 200 ? text[..200] + "..." : text)}");
            }

            Task<bool> Ask(AgentCall call, CancellationToken token)
            {
                lock (screen) Console.Error.Write($"Allow {call.Tool} {string.Join(", ", call.Arguments.Select(a => $"{a.Key}={a.Value}"))}? (y/n) ");
                return Task.FromResult(Console.ReadLine()?.Trim().StartsWith("y", StringComparison.OrdinalIgnoreCase) == true);
            }

            """);
        AddToSolution(project, $"{folder}{name}.csproj");
    }

    private static string AgentRoutes(SoftProject project, IReadOnlyList<AiModel> agents) => $$"""
        {{Replaced.TrimEnd()}}
        using {{AgentsNamespace(project)}};

        namespace {{Names.Identifier(project.Code)}}.Api;

        public sealed record AgentRequest(string? Task);

        public static class AgentEndpoints
        {
            private const int MaximumText = 20_000;

            /// <summary>Nobody can approve an action here: the tools that need an approval are refused.</summary>
            public static void MapAgents(this WebApplication app)
            {
        {{string.Join("\n", agents.Select(a => $"        app.MapPost(\"{AgentRoute(a)}\", (AgentRequest request, CancellationToken token) => RunAsync({a.Name}.Create(), request, token));"))}}
            }

            private static async Task<IResult> RunAsync(Agent agent, AgentRequest request, CancellationToken token)
            {
                if (string.IsNullOrWhiteSpace(request.Task) || request.Task.Length > MaximumText)
                    return Results.BadRequest(new { error = $"Send a task of {MaximumText} characters at most." });
                try
                {
                    return Results.Ok(await agent.RunAsync(request.Task, token));
                }
                catch (InvalidOperationException exception)
                {
                    return Results.Problem(exception.Message, statusCode: StatusCodes.Status502BadGateway);
                }
            }
        }

        """;

    /// <summary>Writes a new MCP server, in C# whatever the language of the program. Its files belong to the user.</summary>
    /// <returns>Its folder in the project.</returns>
    public static string WriteMcpServer(SoftProject project, string server, string description, IReadOnlyList<McpToolInfo> tools)
    {
        var name = $"{project.Code}.{Names.Identifier(server)}.Mcp";
        var folder = $"src/{name}";
        if (Directory.Exists(Path.Combine(project.Folder, folder))) throw new InvalidOperationException($"{folder} already exists. Choose another name for the server.");
        var space = Names.Identifier(project.Code) + "." + Names.Identifier(server) + "Server";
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

    private static string Program(SoftProject project) => Path.Combine(project.Folder, "src", project.Code, project.Code + ".csproj");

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
        var solution = Directory.EnumerateFiles(project.Folder, "*.slnx").FirstOrDefault() ?? Path.Combine(project.Folder, project.Code + ".slnx");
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
