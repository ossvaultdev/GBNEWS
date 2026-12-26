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

public sealed record ControlInfo(string Category, string Kind, double Width, double Height, string Event, string DefaultText = "", string Description = "");

public sealed record NodeInfo(string Kind, string Description, string Category = "General");

/// <summary>Everything the user can choose from.</summary>
public static class Catalog
{
    /// <summary>.NET MAUI for computers. "maui" is the version for phones.</summary>
    public const string MauiDesktop = "maui-desktop";

    private static readonly ProjectType[] Gui = [ProjectType.Gui];
    private static readonly ProjectType[] Web = [ProjectType.WebServer];
    private static readonly ProjectType[] Servers = [ProjectType.WebServer, ProjectType.WebApi];
    private static readonly ProjectType[] Screens = [ProjectType.Gui, ProjectType.WebServer, ProjectType.Mobile];
    private static readonly ProjectType[] GuiMobile = [ProjectType.Gui, ProjectType.Mobile];
    private static readonly ProjectType[] NotMobile = [ProjectType.Gui, ProjectType.WebServer, ProjectType.WebApi];
    private static readonly ProjectType[] All = Enum.GetValues<ProjectType>();

    public static IReadOnlyList<LanguageInfo> Languages { get; } =
    [
        new("csharp", "C#", ["ms-dotnettools.csharp", "ms-dotnettools.csdevkit"], "dotnet build"),
        new("python", "Python", ["ms-python.python", "ms-python.vscode-pylance"], "python -m pytest"),
        new("typescript", "TypeScript", ["dbaeumer.vscode-eslint", "esbenp.prettier-vscode"], "npm run build"),
        new("java", "Java", ["vscjava.vscode-java-pack"], "mvn test"),
        new("rust", "Rust", ["rust-lang.rust-analyzer", "tamasfe.even-better-toml"], "cargo build"),
        new("cpp", "C++", ["ms-vscode.cpptools", "ms-vscode.cmake-tools"], "cmake --build build")
    ];

    public static IReadOnlyList<FrameworkInfo> Frameworks { get; } =
    [
        new("avalonia", "Avalonia", "csharp", ProjectType.Gui, "MIT", Extensions: ["avaloniateam.vscode-avalonia"]),
        new(FinanceService.Application, "Financial application: prices, forecasts, news (Avalonia)", "csharp", ProjectType.Gui, "MIT", Extensions: ["avaloniateam.vscode-avalonia"]),
        new("wpf", "WPF (Windows only)", "csharp", ProjectType.Gui, "MIT"),
        new("winforms", "Windows Forms (Windows only)", "csharp", ProjectType.Gui, "MIT"),
        new(MauiDesktop, ".NET MAUI: Windows and Mac", "csharp", ProjectType.Gui, "MIT", Extensions: ["ms-dotnettools.dotnet-maui"]),
        new("razor", "ASP.NET Core Razor Pages", "csharp", ProjectType.WebServer, "MIT"),
        new("mvc", "ASP.NET Core MVC", "csharp", ProjectType.WebServer, "MIT"),
        new("blazor", "Blazor Server", "csharp", ProjectType.WebServer, "MIT"),
        new("minimalapi", "ASP.NET Core Minimal API", "csharp", ProjectType.WebApi, "MIT"),
        new("controllers", "ASP.NET Core Controllers", "csharp", ProjectType.WebApi, "MIT"),
        new("tkinter", "Tkinter", "python", ProjectType.Gui, "PSF"),
        new("pyside6", "PySide6 (Qt)", "python", ProjectType.Gui, "LGPL-3.0"),
        new("flask", "Flask with Jinja2 pages", "python", ProjectType.WebServer, "BSD-3-Clause"),
        new("django", "Django", "python", ProjectType.WebServer, "BSD-3-Clause", Extensions: ["batisteo.vscode-django"]),
        new("fastapi-jinja2", "FastAPI with Jinja2 pages", "python", ProjectType.WebServer, "MIT / BSD-3-Clause"),
        new("fastapi", "FastAPI", "python", ProjectType.WebApi, "MIT"),
        new("electron", "Electron", "typescript", ProjectType.Gui, "MIT"),
        new("express-ejs", "Express with EJS pages", "typescript", ProjectType.WebServer, "MIT / Apache-2.0"),
        new("react", "React (TSX, TypeScript)", "typescript", ProjectType.WebServer, "MIT"),
        new("react-jsx", "React (JSX, JavaScript)", "typescript", ProjectType.WebServer, "MIT"),
        new("express", "Express", "typescript", ProjectType.WebApi, "MIT"),
        new("swing", "Swing", "java", ProjectType.Gui, "GPL-2.0 with Classpath Exception"),
        new("spring-thymeleaf", "Spring Boot with Thymeleaf pages", "java", ProjectType.WebServer, "Apache-2.0"),
        new("spring-api", "Spring Boot REST", "java", ProjectType.WebApi, "Apache-2.0"),
        new("egui", "egui (eframe)", "rust", ProjectType.Gui, "MIT / Apache-2.0"),
        new("axum-askama", "Axum with Askama pages", "rust", ProjectType.WebServer, "MIT / Apache-2.0"),
        new("axum", "Axum", "rust", ProjectType.WebApi, "MIT"),
        new("avalonia-mobile", "Avalonia: Android, iPhone and computer", "csharp", ProjectType.Mobile, "MIT", Extensions: ["avaloniateam.vscode-avalonia"]),
        new("maui", ".NET MAUI: Android and iPhone", "csharp", ProjectType.Mobile, "MIT", Extensions: ["ms-dotnettools.dotnet-maui"]),
        new("pwa", "Blazor WebAssembly: web application that the phone installs", "csharp", ProjectType.Mobile, "MIT"),
        new("kivy", "Kivy: Android, iPhone and computer", "python", ProjectType.Mobile, "MIT"),
        new("expo", "React Native with Expo: Android and iPhone", "typescript", ProjectType.Mobile, "MIT", Extensions: ["expo.vscode-expo-tools"]),
        new("android-java", "Android views", "java", ProjectType.Mobile, "Apache-2.0", Extensions: ["vscjava.vscode-gradle"]),
        new("dioxus", "Dioxus: Android, iPhone and computer", "rust", ProjectType.Mobile, "MIT / Apache-2.0", Extensions: ["dioxuslabs.dioxus"]),
        new("qt", "Qt Widgets (CMake)", "cpp", ProjectType.Gui, "LGPL-3.0 / commercial"),
        new("wxwidgets", "wxWidgets (CMake)", "cpp", ProjectType.Gui, "wxWindows Licence"),
        new("drogon", "Drogon with CSP pages (CMake)", "cpp", ProjectType.WebServer, "MIT"),
        new("crow", "Crow (CMake)", "cpp", ProjectType.WebApi, "BSD-3-Clause"),
        // More frameworks, one more choice per language and type.
        new("bottle", "Bottle", "python", ProjectType.WebServer, "MIT"),
        new("litestar", "Litestar", "python", ProjectType.WebApi, "MIT"),
        new("wxpython", "wxPython", "python", ProjectType.Gui, "wxWindows Licence"),
        new("fastify", "Fastify", "typescript", ProjectType.WebApi, "MIT"),
        new("vue", "Vue (Vite)", "typescript", ProjectType.WebServer, "MIT"),
        new("javalin", "Javalin", "java", ProjectType.WebApi, "Apache-2.0"),
        new("javafx", "JavaFX", "java", ProjectType.Gui, "GPL-2.0 with Classpath Exception"),
        new("iced", "Iced", "rust", ProjectType.Gui, "MIT"),
        new("fastendpoints", "ASP.NET Core with FastEndpoints", "csharp", ProjectType.WebApi, "MIT / Apache-2.0")
    ];

    public static bool IsServer(ProjectType type) => type is ProjectType.WebServer or ProjectType.WebApi;

    /// <summary>
    /// Optional components. The choice is recorded and given to Claude Code, which adds the packages it needs.
    /// </summary>
    public static IReadOnlyList<ToolInfo> Tools { get; } =
    [
        new("CommunityToolkit.Mvvm", "csharp", GuiMobile, "MIT", false),
        new("LiveCharts2", "csharp", Gui, "MIT", false),
        new("ML.NET", "csharp", All, "MIT", false),
        new("ONNX Runtime", "csharp", All, "MIT", false),
        new("LLamaSharp", "csharp", All, "MIT", false),
        new("Entity Framework Core", "csharp", All, "MIT", false),
        new("Serilog", "csharp", All, "Apache-2.0", false),
        new("Bootstrap", "csharp", Web, "MIT", false),
        new("MudBlazor", "csharp", Web, "MIT", false),
        new("Math.NET Numerics", "csharp", All, "MIT", false),
        new("ScottPlot", "csharp", Gui, "MIT", false),
        new("ClosedXML (Excel files)", "csharp", NotMobile, "MIT", false),
        new("MailKit", "csharp", All, "MIT", false),
        new("Quartz.NET", "csharp", NotMobile, "Apache-2.0", false),
        new("NAudio", "csharp", Gui, "MIT", false),
        new("FFMpegCore (needs FFmpeg)", "csharp", NotMobile, "MIT, FFmpeg: LGPL or GPL", false),
        new("LibVLCSharp", "csharp", GuiMobile, "LGPL-2.1", false),
        new("MonoGame", "csharp", GuiMobile, "MS-PL", false),
        new("Raylib-cs", "csharp", Gui, "Zlib", false),
        new("SkiaSharp", "csharp", All, "MIT", false),
        new("ZXing.Net (bar codes)", "csharp", All, "Apache-2.0", false),
        new("QuestPDF", "csharp", NotMobile, "commercial, free community edition under conditions", true),
        new("Telerik UI", "csharp", [ProjectType.Gui, ProjectType.WebServer], "commercial", true),
        new("DevExpress", "csharp", [ProjectType.Gui, ProjectType.WebServer], "commercial", true),
        new("Syncfusion", "csharp", [ProjectType.Gui, ProjectType.WebServer], "commercial, free community edition under conditions", true),
        new("SQLAlchemy", "python", All, "MIT", false),
        new("Hugging Face Transformers", "python", All, "Apache-2.0", false),
        new("Matplotlib", "python", NotMobile, "PSF-based", false),
        new("NumPy", "python", All, "BSD-3-Clause", false),
        new("SciPy", "python", NotMobile, "BSD-3-Clause", false),
        new("pandas", "python", NotMobile, "BSD-3-Clause", false),
        new("SymPy", "python", All, "BSD-3-Clause", false),
        new("openpyxl (Excel files)", "python", All, "MIT", false),
        new("ReportLab (PDF)", "python", NotMobile, "BSD-3-Clause", false),
        new("MoviePy (needs FFmpeg)", "python", NotMobile, "MIT, FFmpeg: LGPL or GPL", false),
        new("pygame", "python", Gui, "LGPL-2.1", false),
        new("Arcade", "python", Gui, "MIT", false),
        new("Bootstrap", "python", Web, "MIT", false),
        new("Prisma ORM", "typescript", Servers, "Apache-2.0", false),
        new("Bootstrap", "typescript", Web, "MIT", false),
        new("Plotly.js", "typescript", [ProjectType.Gui, ProjectType.WebServer], "MIT", false),
        new("Three.js", "typescript", Screens, "MIT", false),
        new("Phaser", "typescript", [ProjectType.Gui, ProjectType.WebServer], "MIT", false),
        new("PDFKit", "typescript", NotMobile, "MIT", false),
        new("AG Grid Enterprise", "typescript", [ProjectType.Gui, ProjectType.WebServer], "commercial", true),
        new("Hibernate ORM", "java", All, "Apache-2.0", false),
        new("LangChain4j", "java", All, "Apache-2.0", false),
        new("Apache Commons Math", "java", All, "Apache-2.0", false),
        new("Apache POI (Excel files)", "java", NotMobile, "Apache-2.0", false),
        new("Apache PDFBox", "java", NotMobile, "Apache-2.0", false),
        new("JFreeChart", "java", Gui, "LGPL-2.1", false),
        new("libGDX", "java", GuiMobile, "Apache-2.0", false),
        new("FlatLaf", "java", Gui, "Apache-2.0", false),
        new("Bootstrap", "java", Web, "MIT", false),
        new("Serde", "rust", All, "MIT / Apache-2.0", false),
        new("Tokio", "rust", All, "MIT", false),
        new("SQLx", "rust", NotMobile, "MIT / Apache-2.0", false),
        new("rusqlite", "rust", All, "MIT", false),
        new("reqwest", "rust", All, "MIT / Apache-2.0", false),
        new("tracing", "rust", All, "MIT", false),
        new("Polars", "rust", NotMobile, "MIT", false),
        new("ndarray", "rust", All, "MIT / Apache-2.0", false),
        new("nalgebra", "rust", All, "Apache-2.0", false),
        new("Candle", "rust", NotMobile, "MIT / Apache-2.0", false),
        new("Rayon", "rust", All, "MIT / Apache-2.0", false),
        new("Plotters", "rust", NotMobile, "MIT", false),
        new("egui_plot", "rust", Gui, "MIT / Apache-2.0", false),
        new("Bevy", "rust", Gui, "MIT / Apache-2.0", false),
        new("rodio", "rust", Gui, "MIT / Apache-2.0", false),
        new("rust_xlsxwriter (Excel files)", "rust", NotMobile, "MIT / Apache-2.0", false),
        new("printpdf", "rust", NotMobile, "MIT", false),
        new("Bootstrap", "rust", Web, "MIT", false)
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
        new("Finance", "CorporateActions", 360, 160, "SelectionChanged", "Date | Dividend or split"),
        new("Finance", "PortfolioTable", 480, 184, "SelectionChanged", "Symbol | Quantity | Price | Value", "Positions with their cost, value and gain"),
        new("Finance", "BudgetTable", 480, 200, "CellChanged", "Category | Planned | Actual", "Budget for each month, with the difference"),
        new("Finance", "LedgerTable", 480, 200, "SelectionChanged", "Date | Account | Debit | Credit", "Accounting entries: the debits always equal the credits"),
        new("Finance", "LoanCalculator", 320, 200, "Calculated", "Amount | Rate | Years", "Payments of a loan and its schedule"),
        new("Finance", "CurrencyConverter", 280, 64, "ValueChanged", "EUR | USD | CHF", "Amount converted at the rate of a given date"),

        new("Science", "FunctionPlot", 480, 280, "PointSelected", "y = f(x)", "Curves of one or more functions, with zoom and the value under the pointer"),
        new("Science", "ScatterPlot", 400, 280, "PointSelected", "Points: x, y", "Measured points, with error bars and a fitted curve"),
        new("Science", "Histogram", 400, 240, "BarSelected", "Distribution", "Distribution of a series, with the number of classes"),
        new("Science", "Heatmap", 360, 280, "CellSelected", "Matrix of values", "Table of values shown as colors, with a scale"),
        new("Science", "SurfacePlot", 400, 320, "PointSelected", "z = f(x, y)", "Surface in three dimensions that turns with the pointer"),
        new("Science", "SpectrumPlot", 480, 200, "PointSelected", "Frequencies", "Amplitude for each frequency of a signal"),
        new("Science", "FormulaEditor", 320, 48, "FormulaChanged", "a * sin(b * x)", "Formula written by the user, checked while typing. It is parsed, never run as code"),
        new("Science", "MatrixGrid", 280, 200, "CellChanged", "3 x 3", "Matrix that the user fills in"),
        new("Science", "UnitConverter", 280, 64, "ValueChanged", "m | km | ft", "Value with its unit, converted exactly"),
        new("Science", "StatisticsPanel", 280, 184, "Refreshed", "Mean | Median | Deviation", "Summary of a series: count, mean, median, deviation, quartiles"),
        new("Science", "SimulationView", 480, 320, "Step", "Simulation", "Drawing of a model that changes with time: start, pause, step and speed"),
        new("Science", "SensorInput", 240, 40, "Measured", "Serial port or network", "Measurements read from an instrument, with their time and unit"),
        new("Science", "MoleculeViewer", 320, 280, "AtomSelected", "Molecule", "Molecule in three dimensions, read from a MOL or PDB file"),

        new("Administration", "LoginForm", 304, 200, "SignedIn", "Sign in", "Name and password, with the errors and the sign-in in progress"),
        new("Administration", "UserTable", 480, 200, "SelectionChanged", "Name | Role | Active", "Users of the program: search, add, disable"),
        new("Administration", "RoleMatrix", 400, 200, "PermissionChanged", "Role | Read | Write | Admin", "Permissions of each role"),
        new("Administration", "AuditLog", 480, 200, "SelectionChanged", "Date | User | Action", "Who did what and when. It is only read, never changed"),
        new("Administration", "CalendarView", 480, 320, "DaySelected", "Month", "Calendar with events: day, week or month"),
        new("Administration", "ApprovalList", 400, 200, "Decided", "Request | Asked by | Decision", "Requests to approve or refuse, with a comment"),
        new("Administration", "DocumentList", 400, 200, "DocumentOpened", "Document | Version | Date", "Documents with their versions and search"),
        new("Administration", "InvoiceEditor", 560, 320, "Saved", "Item | Quantity | Price | Tax", "Invoice or quote: lines, taxes and total"),
        new("Administration", "EmployeeTable", 480, 200, "SelectionChanged", "Name | Department | Start", "Employees and their records"),
        new("Administration", "StockTable", 480, 200, "SelectionChanged", "Item | Quantity | Minimum", "Stock with an alert under the minimum"),
        new("Administration", "SignatureBox", 280, 96, "Signed", "Sign here", "Signature drawn with the pointer or the finger"),
        new("Administration", "KpiTile", 160, 96, "Click", "Title | Value | Trend", "One important figure with its change"),
        new("Administration", "PrintPreview", 360, 440, "Printed", "Page 1", "Pages as they will be printed or saved as PDF"),
        new("Administration", "SettingsForm", 400, 280, "Saved", "Settings", "Settings of the program, checked before they are saved"),

        new("Video and audio", "VideoPlayer", 480, 272, "PositionChanged", "Preview", "Video with play, pause, frame by frame and time"),
        new("Video and audio", "Timeline", 720, 200, "ClipSelected", "V1 | V2 | A1 | A2", "Video and audio tracks: move, cut and trim the clips, with the play head"),
        new("Video and audio", "MediaBin", 240, 272, "ClipSelected", "Imported files", "Imported files with a thumbnail and a duration, to drag onto the timeline"),
        new("Video and audio", "WaveformView", 560, 96, "RangeSelected", "Sound", "Shape of a sound, to choose a part of it"),
        new("Video and audio", "AudioMixer", 320, 240, "LevelChanged", "Track 1 | Track 2 | Master", "Level, balance, mute and solo for each track"),
        new("Video and audio", "Equalizer", 320, 160, "BandChanged", "60 Hz | 1 kHz | 12 kHz", "Level of each band of frequencies"),
        new("Video and audio", "LevelMeter", 40, 240, "Overload", "dB", "Level of the sound, with a sign when it is too loud"),
        new("Video and audio", "EffectsPanel", 240, 240, "EffectSelected", "Fade | Blur | Echo", "Effects for the chosen clip and their settings"),
        new("Video and audio", "TransitionsPanel", 240, 160, "TransitionSelected", "Cut | Dissolve | Wipe", "Transitions between two clips"),
        new("Video and audio", "ColorPanel", 280, 200, "ColorChanged", "Light | Contrast | Saturation", "Colors of the image, with a before and after view"),
        new("Video and audio", "SubtitleEditor", 400, 200, "SubtitleChanged", "Start | End | Text", "Subtitles, read and saved as SRT or VTT"),
        new("Video and audio", "RecorderPanel", 280, 120, "Recorded", "Microphone | Camera | Screen", "Records a source that the user has chosen and sees"),
        new("Video and audio", "ExportPanel", 280, 200, "Exported", "Format | Size | Quality", "Writes the result, with its progress and a way to stop"),

        new("Games", "GameCanvas", 640, 360, "Frame", "Game", "Area where the game is drawn, with a fixed time step"),
        new("Games", "SpriteView", 64, 64, "Collision", "Character", "Image that moves, with its animations and its limits"),
        new("Games", "TileMap", 480, 320, "TileSelected", "Level map", "Map made of tiles, with the ones that stop the player"),
        new("Games", "Hud", 640, 40, "Refreshed", "Lives | Score | Time", "Information drawn over the game"),
        new("Games", "HealthBar", 160, 16, "Empty", "Health", "Health or energy of a character"),
        new("Games", "Inventory", 240, 200, "ItemSelected", "Items", "Objects of the player: use, move, drop"),
        new("Games", "Minimap", 160, 160, "Click", "Map", "Small map with the place of the player"),
        new("Games", "DialogueBox", 560, 96, "ChoiceMade", "Text | Choice 1 | Choice 2", "Speech of a character and the answers of the player"),
        new("Games", "VirtualJoystick", 120, 120, "Moved", "Move", "Joystick on a touch screen"),
        new("Games", "GameMenu", 280, 280, "Click", "Play | Load | Settings | Quit", "First menu and pause menu"),
        new("Games", "LevelSelector", 400, 240, "LevelSelected", "1 | 2 | 3", "Levels, with the ones that are still locked"),
        new("Games", "ScoreBoard", 320, 240, "SelectionChanged", "Rank | Player | Score", "Best scores")
    ];

    private static readonly ControlInfo[] MobileOnly =
    [
        new("Mobile", "AppBar", 390, 56, "Click", "Title", "Bar at the top: back, title and actions"),
        new("Mobile", "BottomTabs", 390, 64, "SelectionChanged", "Home | Search | Profile", "Main screens, at the bottom"),
        new("Mobile", "Drawer", 288, 560, "SelectionChanged", "Home | Settings | About", "Menu that slides from the side"),
        new("Mobile", "FloatingButton", 56, 56, "Click", "+", "Main action of the screen"),
        new("Mobile", "SwipeList", 358, 320, "ItemSwiped", "Items", "List to pull down for a refresh, with actions when an item slides"),
        new("Mobile", "CameraView", 358, 320, "PictureTaken", "Camera", "Camera. The permission is asked when it is first used"),
        new("Mobile", "BarcodeScanner", 358, 240, "CodeRead", "Scan a code", "Reads a QR code or a bar code"),
        new("Mobile", "MapView", 358, 320, "PlaceSelected", "Map", "Map with the place of the phone, if the user allows it"),
        new("Mobile", "MotionSensor", 240, 40, "Moved", "Movement", "Movement and direction of the phone"),
        new("Mobile", "Notification", 358, 72, "Opened", "Message", "Notification, also when the application is closed"),
        new("Mobile", "BiometricLogin", 240, 48, "SignedIn", "Fingerprint or face", "Sign-in with the finger or the face, through the system"),
        new("Mobile", "ShareButton", 56, 48, "Click", "Share", "Sends a text or a file to another application")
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
        new("Run agent", "Gives a task to an AI agent of the project"),
        new("Market data", "Reads prices, an economic series, dividends or splits", "Finance"),
        new("Forecast", "Estimates the next prices", "Finance"),
        new("News sentiment", "Reads financial news and their sentiment", "Finance"),
        new("Statistics", "Mean, deviation, correlation, test", "Science"),
        new("Solve equation", "Finds the values that solve an equation or a system", "Science"),
        new("Fit curve", "Finds the curve nearest to the measured points", "Science"),
        new("Transform signal", "Filter, spectrum, smoothing", "Science"),
        new("Simulate", "Computes the next state of a model", "Science"),
        new("Convert units", "Changes the unit of a value", "Science"),
        new("Read measurements", "Reads an instrument or a file of measurements", "Science"),
        new("Check permission", "Stops when the user does not have the right", "Administration"),
        new("Approve or refuse", "Records the decision and who made it", "Administration"),
        new("Write audit log", "Records who did what and when", "Administration"),
        new("Create PDF", "Writes a document to print or to send", "Administration"),
        new("Send email", "Sends a message after the user has confirmed it", "Administration"),
        new("Schedule task", "Runs the next steps later or regularly", "Administration"),
        new("Back up data", "Copies the data and checks the copy", "Administration"),
        new("Calculate loan", "Payments and schedule of a loan", "Finance"),
        new("Convert currency", "Uses the rate of a given date", "Finance"),
        new("Value portfolio", "Value, gain and risk of the positions", "Finance"),
        new("Post entry", "Records an accounting entry: debits equal credits", "Finance"),
        new("Import media", "Reads a video, a sound or an image, and its properties", "Video and audio"),
        new("Cut clip", "Keeps a part of a clip, without changing the original file", "Video and audio"),
        new("Join clips", "Puts clips one after another, with a transition", "Video and audio"),
        new("Apply effect", "Changes the image or the sound of a clip", "Video and audio"),
        new("Mix audio", "Combines sounds with their levels", "Video and audio"),
        new("Add subtitles", "Adds texts with their times", "Video and audio"),
        new("Export media", "Writes the final file, with its progress", "Video and audio"),
        new("Game loop", "Repeats the next steps at each time step", "Games"),
        new("Read player input", "Keyboard, mouse, gamepad or touch", "Games"),
        new("Move object", "Changes a place from a speed", "Games"),
        new("Detect collision", "Tells which objects touch each other", "Games"),
        new("Create object", "Adds an enemy, a shot or an item", "Games"),
        new("Change score", "Points, lives, level", "Games"),
        new("Play sound", "Music or effect", "Games"),
        new("Save game", "Keeps the progress of the player", "Games"),
        new("Take picture", "Camera or gallery of the phone", "Mobile"),
        new("Read position", "Place of the phone, if the user allows it", "Mobile"),
        new("Send notification", "Message on the phone, now or later", "Mobile"),
        new("Vibrate", "Short signal in the hand", "Mobile"),
        new("Share", "Gives a text or a file to another application", "Mobile"),
        new("Encrypt data", "Hides data with AES-GCM or ChaCha20-Poly1305, or seals it for an ML-KEM public key (post-quantum)", "Security"),
        new("Decrypt data", "Reveals data that was encrypted, and checks it was not changed", "Security"),
        new("Hash data", "Computes a SHA-256 or SHA-512 fingerprint of data", "Security"),
        new("Sign data", "Signs data with a private key so a change is caught and the author is proven", "Security"),
        new("Check signature", "Verifies a signature against a public key", "Security"),
        new("Exchange key", "Agrees on a shared secret with ML-KEM (post-quantum) or ECDH", "Security"),
        new("Key from password", "Turns a password into a key with PBKDF2, with a salt", "Security"),
        new("Start TCP server", "Listens for connections over IPv4 and IPv6, with an optional secure (TLS) mode", "Security"),
        new("Connect over TCP", "Opens a connection to a server, with an optional secure (TLS) mode", "Security"),
        new("Send over TCP", "Sends a whole message on an open connection", "Security"),
        new("Receive over TCP", "Waits for the next whole message on an open connection", "Security"),
        new("Open mailbox", "Connects to a mailbox as a client: SMTP to send, IMAP or POP3 to read", "Email"),
        new("Fetch email", "Reads messages from the mailbox, filtered by sender, subject or date", "Email"),
        new("Compose email", "Builds a message: recipients, subject, a text or HTML body and attachments", "Email"),
        new("Deliver email", "Sends a composed message through the connection", "Email"),
        new("Parse email", "Reads a received message into its sender, subject, body and attachments", "Email"),
        new("Filter email", "Sorts incoming messages by rules on the sender, the subject or the content", "Email"),
        new("Start email server", "Runs a mail server that receives messages over SMTP on IPv4 and IPv6", "Email"),
        new("Receive email", "Takes the next message the mail server has received", "Email"),
        new("Show message", "Informs the user"),
        new("Instruction", "Any other step, described in your own words")
    ];

    /// <summary>The steps offered for a type of project: the ones of a phone only for a phone.</summary>
    public static IReadOnlyList<NodeInfo> NodesFor(ProjectType type) => Nodes.Where(n => n.Category != "Mobile" || type == ProjectType.Mobile).ToArray();

    /// <summary>The group a control or a step belongs to, used to choose its icon; empty when the kind is unknown.</summary>
    public static string CategoryOf(string kind)
    {
        foreach (var c in ScreenControls) if (c.Kind == kind) return c.Category;
        foreach (var n in Nodes) if (n.Kind == kind) return n.Category;
        return "";
    }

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
        ProjectType.Mobile => [.. MobileOnly, .. ScreenControls],
        _ => Endpoints
    };

    public static ControlInfo Control(string kind) =>
        ScreenControls.Concat(GuiOnly).Concat(WebOnly).Concat(MobileOnly).Concat(Endpoints).First(x => x.Kind == kind);

    public static IReadOnlyList<string> ScreenKinds(ProjectType type) => type switch
    {
        ProjectType.Gui => ["Window", "MDI container", "MDI child", "Workspace", "Dialog"],
        ProjectType.WebServer => ["Page", "Layout", "Partial"],
        ProjectType.Mobile => ["Screen", "Tab", "Modal"],
        _ => ["Resource"]
    };

    public static IReadOnlyList<NavigationMode> NavigationFor(ProjectType type) => type switch
    {
        ProjectType.Gui => [NavigationMode.Windows, NavigationMode.Mdi, NavigationMode.Workspace],
        ProjectType.WebServer => [NavigationMode.Pages],
        ProjectType.Mobile => [NavigationMode.Stack, NavigationMode.BottomTabs],
        _ => [NavigationMode.Resources]
    };

    public static string Describe(NavigationMode mode) => mode switch
    {
        NavigationMode.Windows => "Independent windows",
        NavigationMode.Mdi => "MDI: child windows inside a main window",
        NavigationMode.Workspace => "Workspaces inside one window",
        NavigationMode.Pages => "Web pages",
        NavigationMode.Stack => "Phone screens, one on top of another",
        NavigationMode.BottomTabs => "Phone screens with tabs at the bottom",
        _ => "API resources"
    };

    public static string Describe(ProjectType type) => type switch
    {
        ProjectType.Gui => "GUI application",
        ProjectType.WebServer => "Web server",
        ProjectType.Mobile => "Mobile application",
        _ => "Web API"
    };
}
