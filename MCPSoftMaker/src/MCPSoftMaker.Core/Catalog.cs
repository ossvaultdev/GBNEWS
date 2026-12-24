namespace MCPSoftMaker.Core;

/// <param name="Paid">True when a commercial license can be required.</param>
public sealed record FrameworkInfo(
    string Id, string Name, string Language, ProjectType Type, string License, bool Paid = false, string[]? Extensions = null)
{
    public string Display => $"{Name}  ({License})";
}

public sealed record LanguageInfo(string Id, string Name, string[] Extensions, string BuildCommand);

public sealed record ToolInfo(string Name, string Language, ProjectType[] Types, string License, bool Paid)
{
    public string Display => $"{Name}  ({(Paid ? "paid: " : "free: ")}{License})";
}

public sealed record ControlInfo(string Category, string Kind, double Width, double Height, string Event, string DefaultText = "");

public sealed record NodeInfo(string Kind, string Description);

/// <summary>Everything the user can choose from.</summary>
public static class Catalog
{
    private static readonly ProjectType[] Gui = [ProjectType.Gui];
    private static readonly ProjectType[] Web = [ProjectType.WebServer];
    private static readonly ProjectType[] Servers = [ProjectType.WebServer, ProjectType.WebApi];
    private static readonly ProjectType[] All = Enum.GetValues<ProjectType>();

    public static IReadOnlyList<LanguageInfo> Languages { get; } =
    [
        new("csharp", "C#", ["ms-dotnettools.csharp", "ms-dotnettools.csdevkit"], "dotnet build"),
        new("python", "Python", ["ms-python.python", "ms-python.vscode-pylance"], "python -m pytest"),
        new("typescript", "TypeScript", ["dbaeumer.vscode-eslint", "esbenp.prettier-vscode"], "npm run build"),
        new("java", "Java", ["vscjava.vscode-java-pack"], "mvn test")
    ];

    public static IReadOnlyList<FrameworkInfo> Frameworks { get; } =
    [
        new("avalonia", "Avalonia", "csharp", ProjectType.Gui, "MIT", Extensions: ["avaloniateam.vscode-avalonia"]),
        new(FinanceService.Application, "Financial application: prices, forecasts, news (Avalonia)", "csharp", ProjectType.Gui, "MIT", Extensions: ["avaloniateam.vscode-avalonia"]),
        new("wpf", "WPF (Windows only)", "csharp", ProjectType.Gui, "MIT"),
        new("winforms", "Windows Forms (Windows only)", "csharp", ProjectType.Gui, "MIT"),
        new("razor", "ASP.NET Core Razor Pages", "csharp", ProjectType.WebServer, "MIT"),
        new("mvc", "ASP.NET Core MVC", "csharp", ProjectType.WebServer, "MIT"),
        new("blazor", "Blazor Server", "csharp", ProjectType.WebServer, "MIT"),
        new("minimalapi", "ASP.NET Core Minimal API", "csharp", ProjectType.WebApi, "MIT"),
        new("controllers", "ASP.NET Core Controllers", "csharp", ProjectType.WebApi, "MIT"),
        new("tkinter", "Tkinter", "python", ProjectType.Gui, "PSF"),
        new("pyside6", "PySide6 (Qt)", "python", ProjectType.Gui, "LGPL-3.0"),
        new("flask", "Flask with Jinja2 pages", "python", ProjectType.WebServer, "BSD-3-Clause"),
        new("fastapi", "FastAPI", "python", ProjectType.WebApi, "MIT"),
        new("electron", "Electron", "typescript", ProjectType.Gui, "MIT"),
        new("express-ejs", "Express with EJS pages", "typescript", ProjectType.WebServer, "MIT / Apache-2.0"),
        new("express", "Express", "typescript", ProjectType.WebApi, "MIT"),
        new("swing", "Swing", "java", ProjectType.Gui, "GPL-2.0 with Classpath Exception"),
        new("spring-thymeleaf", "Spring Boot with Thymeleaf pages", "java", ProjectType.WebServer, "Apache-2.0"),
        new("spring-api", "Spring Boot REST", "java", ProjectType.WebApi, "Apache-2.0")
    ];

    /// <summary>
    /// Optional components. The choice is recorded and given to Claude Code, which adds the packages it needs.
    /// </summary>
    public static IReadOnlyList<ToolInfo> Tools { get; } =
    [
        new("CommunityToolkit.Mvvm", "csharp", Gui, "MIT", false),
        new("LiveCharts2", "csharp", Gui, "MIT", false),
        new("ML.NET", "csharp", All, "MIT", false),
        new("ONNX Runtime", "csharp", All, "MIT", false),
        new("LLamaSharp", "csharp", All, "MIT", false),
        new("Entity Framework Core", "csharp", All, "MIT", false),
        new("Serilog", "csharp", All, "Apache-2.0", false),
        new("Bootstrap", "csharp", Web, "MIT", false),
        new("MudBlazor", "csharp", Web, "MIT", false),
        new("Telerik UI", "csharp", [ProjectType.Gui, ProjectType.WebServer], "commercial", true),
        new("DevExpress", "csharp", [ProjectType.Gui, ProjectType.WebServer], "commercial", true),
        new("Syncfusion", "csharp", [ProjectType.Gui, ProjectType.WebServer], "commercial, free community edition under conditions", true),
        new("SQLAlchemy", "python", All, "MIT", false),
        new("Hugging Face Transformers", "python", All, "Apache-2.0", false),
        new("Matplotlib", "python", Gui, "PSF-based", false),
        new("Bootstrap", "python", Web, "MIT", false),
        new("Prisma ORM", "typescript", Servers, "Apache-2.0", false),
        new("Bootstrap", "typescript", Web, "MIT", false),
        new("AG Grid Enterprise", "typescript", [ProjectType.Gui, ProjectType.WebServer], "commercial", true),
        new("Hibernate ORM", "java", All, "Apache-2.0", false),
        new("LangChain4j", "java", All, "Apache-2.0", false),
        new("FlatLaf", "java", Gui, "Apache-2.0", false),
        new("Bootstrap", "java", Web, "MIT", false)
    ];

    public static IReadOnlyList<string> StorageKinds { get; } =
        ["SQLite", "PostgreSQL", "SQL Server", "MySQL", "JSON file", "CSV file", "XML file"];

    public static IReadOnlyList<string> Licenses { get; } = ["MIT", "Proprietary", "None"];

    private static readonly ControlInfo[] ScreenControls =
    [
        new("Display", "Label", 120, 24, "Click", "Label"),
        new("Action", "Button", 112, 32, "Click", "Button"),
        new("Input", "TextBox", 176, 32, "TextChanged"),
        new("Input", "PasswordBox", 176, 32, "TextChanged"),
        new("Input", "TextArea", 240, 96, "TextChanged"),
        new("Input", "CheckBox", 136, 24, "CheckedChanged", "Option"),
        new("Input", "RadioButton", 136, 24, "CheckedChanged", "Choice"),
        new("Input", "ComboBox", 176, 32, "SelectionChanged"),
        new("Data", "ListBox", 176, 128, "SelectionChanged"),
        new("Data", "DataGrid", 360, 168, "SelectionChanged"),
        new("Data", "TreeView", 176, 176, "SelectionChanged"),
        new("Input", "DatePicker", 176, 32, "DateChanged"),
        new("Input", "Slider", 176, 24, "ValueChanged"),
        new("Display", "ProgressBar", 176, 16, "ValueChanged"),
        new("Display", "Image", 160, 120, "Click"),
        new("Data", "Chart", 320, 184, "Click"),
        new("Display", "TextViewer", 240, 128, "TextChanged"),
        new("Structure", "Panel", 280, 184, "Loaded", "Panel"),
        new("Structure", "Tabs", 320, 200, "SelectionChanged", "Tab 1 | Tab 2"),
        new("Data", "FileViewer", 280, 152, "FileChanged"),
        new("Service", "Scheduler", 200, 40, "Tick", "Every 10 minutes"),
        new("Service", "WebRequest", 240, 40, "Response", "GET https://"),
        new("AI", "AiModel", 240, 40, "Answer", "AI model"),
        new("AI", "AiChat", 320, 240, "Answer", "Ask a question"),
        new("Finance", "InstrumentPicker", 200, 32, "InstrumentSelected", "Choose an instrument"),
        new("Finance", "MarketChart", 480, 240, "PointSelected", "Prices: line, OHLC or candlesticks"),
        new("Finance", "VolumeChart", 480, 96, "PointSelected", "Volume"),
        new("Finance", "IndicatorChart", 480, 136, "PointSelected", "RSI, MACD, Ichimoku, ADX"),
        new("Finance", "ForecastPanel", 280, 240, "ForecastReady", "Forecast models"),
        new("Finance", "NewsTable", 360, 184, "SelectionChanged", "Date | Headline | Sentiment"),
        new("Finance", "MacroTable", 360, 184, "SelectionChanged", "Date | Series | Value"),
        new("Finance", "CorporateActions", 360, 160, "SelectionChanged", "Date | Dividend or split")
    ];

    private static readonly ControlInfo[] GuiOnly =
    [
        new("Structure", "Menu", 400, 32, "Click", "File | Edit | Help"),
        new("Structure", "StatusBar", 400, 24, "Click", "Ready"),
        new("Action", "FileDialog", 112, 32, "FileSelected", "Open file")
    ];

    private static readonly ControlInfo[] WebOnly =
    [
        new("Action", "Link", 120, 24, "Click", "Link"),
        new("Structure", "NavBar", 560, 48, "Click", "Home | About"),
        new("Structure", "Form", 320, 224, "Submit", "Form"),
        new("Input", "FileUpload", 224, 32, "FileSelected"),
        new("Structure", "Footer", 560, 40, "Click", "Footer")
    ];

    private static readonly ControlInfo[] Endpoints =
        new[] { "GET", "POST", "PUT", "PATCH", "DELETE" }
            .Select(verb => new ControlInfo("Endpoint", verb, 360, 40, "Request", "/api/items" + (verb is "GET" or "POST" ? "" : "/{id}")))
            .ToArray();

    public static IReadOnlyList<NodeInfo> Nodes { get; } =
    [
        new("Event", "Starts the function: a control event, a request, the start of the program"),
        new("Read value", "Reads a control or a request parameter"),
        new("Set value", "Changes a control or the response"),
        new("Open screen", "Shows a screen or a page"),
        new("Close screen", "Closes a screen"),
        new("Read data", "Reads a database or a file"),
        new("Write data", "Adds or changes data"),
        new("Delete data", "Removes data"),
        new("Condition", "Chooses a path: name the links yes and no"),
        new("Loop", "Repeats the next steps"),
        new("Calculate", "Computes a result"),
        new("Call API", "Calls a web service"),
        new("Ask model", "Sends a text to an AI model of the project"),
        new("Market data", "Reads prices, an economic series, dividends or splits"),
        new("Forecast", "Estimates the next prices"),
        new("News sentiment", "Reads financial news and their sentiment"),
        new("Show message", "Informs the user"),
        new("Instruction", "Any other step, described in your own words")
    ];

    public static LanguageInfo Language(string id) => Languages.First(x => x.Id == id);

    public static FrameworkInfo Framework(string id) => Frameworks.First(x => x.Id == id);

    public static IReadOnlyList<FrameworkInfo> FrameworksFor(string language, ProjectType type) =>
        Frameworks.Where(x => x.Language == language && x.Type == type).ToArray();

    public static IReadOnlyList<ToolInfo> ToolsFor(string language, ProjectType type) =>
        Tools.Where(x => x.Language == language && x.Types.Contains(type)).ToArray();

    public static IReadOnlyList<ControlInfo> ControlsFor(ProjectType type) => type switch
    {
        ProjectType.Gui => [.. ScreenControls, .. GuiOnly],
        ProjectType.WebServer => [.. ScreenControls, .. WebOnly],
        _ => Endpoints
    };

    public static ControlInfo Control(string kind) =>
        ScreenControls.Concat(GuiOnly).Concat(WebOnly).Concat(Endpoints).First(x => x.Kind == kind);

    public static IReadOnlyList<string> ScreenKinds(ProjectType type) => type switch
    {
        ProjectType.Gui => ["Window", "MDI container", "MDI child", "Workspace", "Dialog"],
        ProjectType.WebServer => ["Page", "Layout", "Partial"],
        _ => ["Resource"]
    };

    public static IReadOnlyList<NavigationMode> NavigationFor(ProjectType type) => type switch
    {
        ProjectType.Gui => [NavigationMode.Windows, NavigationMode.Mdi, NavigationMode.Workspace],
        ProjectType.WebServer => [NavigationMode.Pages],
        _ => [NavigationMode.Resources]
    };

    public static string Describe(NavigationMode mode) => mode switch
    {
        NavigationMode.Windows => "Independent windows",
        NavigationMode.Mdi => "MDI: child windows inside a main window",
        NavigationMode.Workspace => "Workspaces inside one window",
        NavigationMode.Pages => "Web pages",
        _ => "API resources"
    };

    public static string Describe(ProjectType type) => type switch
    {
        ProjectType.Gui => "GUI application",
        ProjectType.WebServer => "Web server",
        _ => "Web API"
    };
}
