namespace MCPSoftMaker.Core;

public sealed record DomainPlug(string Kind, string Name, double X, double Y, double Width, double Height, string? Text = null);
public sealed record DomainScreen(string Name, string Notes, params DomainPlug[] Plugs);
/// <param name="Target">Empty, the name of a screen, or a screen and a plug: "LabScreen.ResultPlot".</param>
public sealed record DomainStep(string Kind, string Target, string Detail);
public sealed record DomainFunction(string Name, string Start, params DomainStep[] Steps);
public sealed record DomainRoute(string Verb, string Name, string Route);

/// <param name="Resource">The name of the resource drawn in a web API, instead of the screens.</param>
public sealed record Domain(
    string Name, string Description, string Resource, DomainScreen[] Screens, (string From, string To, string Label)[] Links,
    DomainFunction[] Functions, DomainRoute[] Routes);

/// <summary>Draws ready-made screens for one field of work: the user changes them, then Claude Code writes the program.</summary>
public sealed class DomainService(DesignService design)
{
    public const string Science = "Science", Administration = "Administration", Finance = "Finance", Media = "Video and audio editing", Game = "Video game";
    private const double PhoneMargin = 16;

    public static IReadOnlyList<Domain> Domains { get; } =
    [
        new(Science, "Measurements, statistics, curves and simulation", "Laboratory",
        [
            new("LabScreen", "Reads measurements, describes them and finds the curve nearest to them.",
                new("Button", "LoadButton", 24, 24, 160, 32, "Load measurements"), new("FormulaEditor", "FormulaBox", 200, 24, 440, 32),
                new("Button", "FitButton", 656, 24, 112, 32, "Fit"), new("DataGrid", "MeasurementGrid", 24, 72, 280, 544),
                new("ScatterPlot", "ResultPlot", 320, 72, 616, 344), new("StatisticsPanel", "StatisticsPanel", 320, 432, 616, 184)),
            new("SimulationScreen", "Computes a model step by step.",
                new("Button", "StartButton", 24, 24, 112, 32, "Start"), new("Button", "PauseButton", 152, 24, 112, 32, "Pause"),
                new("Slider", "SpeedSlider", 280, 28, 240, 24), new("SimulationView", "ModelView", 24, 72, 912, 336), new("SpectrumPlot", "SpectrumPlot", 24, 424, 912, 192))
        ],
        [("LabScreen", "SimulationScreen", "Simulation")],
        [
            new("LoadMeasurements", "LabScreen.LoadButton", new("Read measurements", "", "File chosen by the user"), new("Set value", "LabScreen.MeasurementGrid", "Values and units"),
                new("Statistics", "", "Mean, deviation, quartiles"), new("Set value", "LabScreen.StatisticsPanel", "Summary")),
            new("FitMeasurements", "LabScreen.FitButton", new("Read value", "LabScreen.FormulaBox", "Formula and its unknowns"), new("Fit curve", "", "Least squares, with the error"),
                new("Set value", "LabScreen.ResultPlot", "Points and curve")),
            new("RunSimulation", "SimulationScreen.StartButton", new("Read value", "SimulationScreen.SpeedSlider", "Time step"), new("Simulate", "", "Next state, until Pause"),
                new("Set value", "SimulationScreen.ModelView", "State"), new("Transform signal", "", "Spectrum of the last values"), new("Set value", "SimulationScreen.SpectrumPlot", "Spectrum"))
        ],
        [
            new("GET", "GetMeasurements", "/api/measurements"), new("POST", "AddMeasurement", "/api/measurements"), new("GET", "GetStatistics", "/api/measurements/statistics"),
            new("POST", "FitCurve", "/api/curves"), new("POST", "RunSimulation", "/api/simulations")
        ]),
        new(Administration, "Sign-in, dashboard, users and rights, invoices", "Administration",
        [
            new("DashboardScreen", "What the user must see and decide first.",
                new("KpiTile", "SalesTile", 24, 24, 216, 96, "Sales"), new("KpiTile", "InvoicesTile", 256, 24, 216, 96, "Unpaid invoices"),
                new("KpiTile", "RequestsTile", 488, 24, 216, 96, "Requests"), new("KpiTile", "StockTile", 720, 24, 216, 96, "Stock alerts"),
                new("CalendarView", "CalendarView", 24, 136, 448, 480), new("ApprovalList", "ApprovalList", 488, 136, 448, 480)),
            new("SignInScreen", "Shown first. Nothing else opens before the sign-in.", new DomainPlug("LoginForm", "LoginForm", 328, 184, 304, 240)),
            new("UsersScreen", "For administrators only.",
                new("UserTable", "UserTable", 24, 24, 448, 288), new("RoleMatrix", "RoleMatrix", 488, 24, 448, 288), new("AuditLog", "AuditLog", 24, 328, 912, 288)),
            new("InvoiceScreen", "Writes an invoice, then its PDF.",
                new("InvoiceEditor", "InvoiceEditor", 24, 72, 560, 544), new("PrintPreview", "PrintPreview", 600, 72, 336, 544), new("Button", "SaveInvoiceButton", 24, 24, 160, 32, "Save and create PDF"))
        ],
        [("SignInScreen", "DashboardScreen", "Signed in"), ("DashboardScreen", "UsersScreen", "Users"), ("DashboardScreen", "InvoiceScreen", "Invoices")],
        [
            new("SignIn", "SignInScreen.LoginForm", new("Check permission", "", "Name, password and active user"), new("Write audit log", "", "Success or refusal, never the password"),
                new("Open screen", "DashboardScreen", "")),
            new("DecideRequest", "DashboardScreen.ApprovalList", new("Check permission", "", "The person may decide this request"), new("Approve or refuse", "", "With the comment"),
                new("Write audit log", "", "Decision")),
            new("SaveInvoice", "InvoiceScreen.SaveInvoiceButton", new("Read value", "InvoiceScreen.InvoiceEditor", "Lines and taxes"), new("Calculate", "", "Totals, rounded to the cent"),
                new("Write data", "", "Invoice with the next number"), new("Create PDF", "", "Invoice"), new("Set value", "InvoiceScreen.PrintPreview", "PDF"))
        ],
        [
            new("POST", "SignIn", "/api/session"), new("GET", "GetUsers", "/api/users"), new("POST", "AddUser", "/api/users"), new("PATCH", "DecideRequest", "/api/requests/{id}"),
            new("POST", "AddInvoice", "/api/invoices"), new("GET", "GetInvoicePdf", "/api/invoices/{id}/pdf"), new("GET", "GetAuditLog", "/api/audit")
        ]),
        new(Finance, "Prices, forecasts, news and economy, with the functions of LM Market Pulse", "Market",
        [
            new("MarketScreen", "Prices of an instrument and their forecast.",
                new("InstrumentPicker", "MarketInstrument", 24, 24, 240, 32), new("ComboBox", "RangeBox", 280, 24, 120, 32, "1mo | 3mo | 6mo | 1y | all"),
                new("Button", "LoadButton", 416, 24, 112, 32, "Load"), new("MarketChart", "PriceChart", 24, 72, 616, 280), new("VolumeChart", "VolumeChart", 24, 368, 616, 96),
                new("IndicatorChart", "IndicatorChart", 24, 480, 616, 136), new("ForecastPanel", "ForecastPanel", 656, 72, 280, 392), new("Button", "ForecastButton", 656, 480, 280, 32, "Forecast")),
            new("NewsScreen", "Headlines with their sentiment, from -10 to +10.",
                new("InstrumentPicker", "NewsInstrument", 24, 24, 240, 32), new("Button", "RefreshNewsButton", 280, 24, 112, 32, "Refresh"),
                new("MarketChart", "NewsChart", 24, 72, 912, 240), new("NewsTable", "NewsTable", 24, 328, 912, 288)),
            new("CorporateScreen", "Economic series, dividends and splits.",
                new("ComboBox", "SeriesBox", 24, 24, 240, 32, "GDP | CPIAUCSL | UNRATE"), new("Button", "LoadSeriesButton", 280, 24, 112, 32, "Load"),
                new("MacroTable", "MacroTable", 24, 72, 448, 544), new("InstrumentPicker", "CorporateInstrument", 488, 24, 240, 32),
                new("MarketChart", "CorporateChart", 488, 72, 448, 264), new("CorporateActions", "ActionsTable", 488, 352, 448, 264))
        ],
        [("MarketScreen", "NewsScreen", "News"), ("MarketScreen", "CorporateScreen", "Corporate")],
        [
            new("LoadPrices", "MarketScreen.LoadButton", new("Read value", "MarketScreen.MarketInstrument", "Symbol"), new("Read value", "MarketScreen.RangeBox", "Range"),
                new("Market data", "", "Market.HistoryAsync"), new("Set value", "MarketScreen.PriceChart", "Prices")),
            new("ForecastPrices", "MarketScreen.ForecastButton", new("Forecast", "", "Market.ForecastAsync with the chosen models"), new("Set value", "MarketScreen.ForecastPanel", "One line per model"),
                new("Set value", "MarketScreen.PriceChart", "Forecast after the last price")),
            new("RefreshNews", "NewsScreen.RefreshNewsButton", new("Read value", "NewsScreen.NewsInstrument", "Symbol"), new("News sentiment", "", "Market.NewsAsync"),
                new("Set value", "NewsScreen.NewsTable", "Headlines and sentiment")),
            new("LoadSeries", "CorporateScreen.LoadSeriesButton", new("Read value", "CorporateScreen.SeriesBox", "Code"), new("Market data", "", "Market.MacroAsync"),
                new("Set value", "CorporateScreen.MacroTable", "Values"))
        ],
        [
            new("GET", "SearchInstruments", "/api/market/instruments?search=apple"), new("GET", "GetHistory", "/api/market/{symbol}/history?range=1y"),
            new("GET", "GetForecast", "/api/market/{symbol}/forecast?model=Average&steps=5"), new("GET", "GetNews", "/api/market/{symbol}/news"),
            new("GET", "GetActions", "/api/market/{symbol}/actions"), new("GET", "GetMacro", "/api/macro/{code}")
        ]),
        new(Media, "Timeline, preview, sound, subtitles and export", "Media",
        [
            new("EditorScreen", "The edit is a list of clips. The original files never change.",
                new("Button", "ImportButton", 24, 24, 112, 32, "Import"), new("Button", "CutButton", 152, 24, 112, 32, "Cut"), new("Button", "ExportButton", 824, 24, 112, 32, "Export"),
                new("MediaBin", "MediaBin", 24, 72, 208, 312), new("VideoPlayer", "Preview", 248, 72, 448, 312), new("EffectsPanel", "EffectsPanel", 712, 72, 168, 312),
                new("LevelMeter", "LevelMeter", 896, 72, 40, 312), new("Timeline", "Timeline", 24, 400, 912, 216)),
            new("SoundScreen", "Records and mixes the sound.",
                new("RecorderPanel", "RecorderPanel", 24, 24, 280, 120), new("WaveformView", "WaveformView", 320, 24, 616, 120), new("AudioMixer", "AudioMixer", 24, 160, 448, 456),
                new("Equalizer", "Equalizer", 488, 160, 448, 216)),
            new("ExportScreen", "Subtitles and final file.",
                new("SubtitleEditor", "SubtitleEditor", 24, 24, 560, 592), new("ExportPanel", "ExportPanel", 600, 24, 336, 320))
        ],
        [("EditorScreen", "SoundScreen", "Sound"), ("EditorScreen", "ExportScreen", "Export")],
        [
            new("ImportFiles", "EditorScreen.ImportButton", new("Import media", "", "Files chosen by the user"), new("Set value", "EditorScreen.MediaBin", "Thumbnail and duration")),
            new("CutAtPlayHead", "EditorScreen.CutButton", new("Read value", "EditorScreen.Timeline", "Chosen clip and play head"), new("Cut clip", "", "Two clips of the same file"),
                new("Set value", "EditorScreen.Timeline", "New clips, with undo")),
            new("ExportVideo", "ExportScreen.ExportPanel", new("Read value", "EditorScreen.Timeline", "Clips in order"), new("Mix audio", "", "Levels of the mixer"),
                new("Add subtitles", "", "Texts of the editor"), new("Export media", "", "Progress and stop"))
        ],
        [
            new("POST", "AddMedia", "/api/media"), new("GET", "GetMedia", "/api/media/{id}"), new("PUT", "SaveEdit", "/api/edits/{id}"), new("POST", "StartExport", "/api/edits/{id}/export"),
            new("GET", "GetExport", "/api/exports/{id}")
        ]),
        new(Game, "Menu, game, levels and scores", "Game",
        [
            new("MenuScreen", "First screen, also used for the pause.", new DomainPlug("GameMenu", "MainMenu", 328, 128, 304, 336)),
            new("PlayScreen", "The game.", new("Hud", "GameHud", 24, 16, 912, 40), new("GameCanvas", "GameCanvas", 24, 64, 912, 512), new("HealthBar", "HealthBar", 24, 592, 240, 24)),
            new("LevelScreen", "Choice of the level.", new DomainPlug("LevelSelector", "LevelSelector", 24, 24, 912, 592)),
            new("ScoreScreen", "Best scores.", new DomainPlug("ScoreBoard", "ScoreBoard", 280, 64, 400, 480))
        ],
        [("MenuScreen", "LevelScreen", "Play"), ("LevelScreen", "PlayScreen", "Level chosen"), ("PlayScreen", "ScoreScreen", "End of the game")],
        [
            new("PlayGame", "LevelScreen.LevelSelector", new("Open screen", "PlayScreen", ""), new("Game loop", "", "60 steps each second"), new("Read player input", "", "Keyboard, gamepad or touch"),
                new("Move object", "", "Player and enemies"), new("Detect collision", "", "Walls, enemies, items"), new("Change score", "", "Points and lives"),
                new("Set value", "PlayScreen.GameHud", "Lives, score, time")),
            new("EndGame", "PlayScreen.HealthBar", new("Save game", "", "Score and unlocked levels"), new("Open screen", "ScoreScreen", ""))
        ],
        [
            new("GET", "GetScores", "/api/scores"), new("POST", "AddScore", "/api/scores"), new("GET", "GetProgress", "/api/players/{id}/progress"), new("PUT", "SaveProgress", "/api/players/{id}/progress")
        ])
    ];

    /// <summary>What Claude Code must respect when the design uses the plugs of a category.</summary>
    public static IReadOnlyDictionary<string, string> Rules { get; } = new Dictionary<string, string>
    {
        ["Science"] = "Keep the unit and the error of each measurement. Prove each calculation with a test on a known result. Parse the formulas of the user, never run them as code.",
        ["Administration"] = "Check the rights where the data is, not only in the screens. Store passwords only as a salted hash made by a known library. The audit log is never changed. Ask before a message is sent or data is deleted.",
        ["Finance"] = "Use decimal numbers for money and name the currency and the rounding. Show the date and the source of each price. A forecast is an estimate, not advice: say so on the screen.",
        ["Video and audio"] = "Never change the original files: an edit is a list of clips, with undo. Give arguments to FFmpeg as a list, never as one text. Long work runs in the background, with its progress and a way to stop. Record only while the user sees it.",
        ["Games"] = "Separate the rules of the game from the drawing, so that tests can run them. Use a fixed time step. Load the images and sounds before the game starts, and use only files whose license allows it.",
        ["Mobile"] = "Ask for a permission when it is first needed, and keep working when it is refused. Save the state when the application leaves the screen. Buttons are at least 44 points high. Follow the text size and the dark theme of the phone. " +
                     "Never put an API key or a password in the application: anybody can read it there. Call the REST server instead."
    };

    public static Domain Find(string name) => Domains.FirstOrDefault(d => d.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase))
        ?? throw new InvalidOperationException($"Ready-made screens: {string.Join(", ", Domains.Select(d => d.Name))}.");

    /// <summary>The kind of screen that suits the navigation of the project.</summary>
    public static string ScreenKind(SoftProject project) => project.Navigation switch
    {
        NavigationMode.Pages => "Page", NavigationMode.Resources => "Resource", NavigationMode.Workspace => "Workspace", NavigationMode.Mdi => "MDI child",
        NavigationMode.Stack or NavigationMode.BottomTabs => "Screen", _ => "Window"
    };

    /// <summary>Adds the screens of a domain and returns the first one. Screens and functions that already exist are kept.</summary>
    public Screen AddScreens(SoftProject project, string name)
    {
        design.EnsureUnlocked(project.Id);
        var domain = Find(name);
        return domain.Name == Finance ? new FinanceService(design).AddFrame(project) : Draw(project, domain);
    }

    internal Screen Draw(SoftProject project, Domain domain)
    {
        var screens = design.Store.Screens(project.Id).ToDictionary(s => s.Name, StringComparer.OrdinalIgnoreCase);
        if (project.Type == ProjectType.WebApi)
        {
            if (screens.TryGetValue(domain.Resource, out var existing)) return existing;
            var resource = design.AddScreen(project, "Resource", domain.Resource, domain.Description + ".");
            Resize(resource, 800, Math.Max(500, 80 + domain.Routes.Length * 56));
            for (var i = 0; i < domain.Routes.Length; i++)
            {
                var route = domain.Routes[i];
                design.AddControl(project, resource, route.Verb, 40, 40 + i * 56, route.Name, route.Route, 520, 40);
            }
            return resource;
        }

        var added = new HashSet<string>();
        foreach (var definition in domain.Screens.Where(s => !screens.ContainsKey(s.Name)))
        {
            var screen = design.AddScreen(project, ScreenKind(project), definition.Name, definition.Notes);
            if (project.Type != ProjectType.Mobile) Resize(screen, 960, 640);
            Place(project, screen, definition.Plugs);
            screens[definition.Name] = screen;
            added.Add(definition.Name);
        }
        foreach (var (from, to, label) in domain.Links.Where(l => added.Contains(l.From) || added.Contains(l.To))) design.LinkScreens(project, screens[from], screens[to], null, label);

        var functions = design.Store.Functions(project.Id).Select(f => f.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var definition in domain.Functions.Where(f => !functions.Contains(f.Name)))
        {
            // The user may have removed a plug of a screen that already existed.
            if (Target(definition.Start) is not { } start) continue;
            var function = design.AddFunction(project, definition.Name);
            var kind = domain.Screens.SelectMany(s => s.Plugs.Select(p => (Name: $"{s.Name}.{p.Name}", p.Kind))).First(p => p.Name == definition.Start).Kind;
            var previous = design.AddNode(function, "Event", 40, 40, start, Catalog.Control(kind).Event);
            for (var i = 0; i < definition.Steps.Length; i++)
            {
                var step = definition.Steps[i];
                var node = design.AddNode(function, step.Kind, 40 + (i + 1) % 4 * 220, 40 + (i + 1) / 4 * 120, Target(step.Target) ?? "", step.Detail);
                design.LinkNodes(function, previous, node);
                previous = node;
            }
        }
        return screens[domain.Screens[0].Name];

        string? Target(string name)
        {
            var parts = name.Split('.');
            if (!screens.TryGetValue(parts[0], out var screen)) return null;
            if (parts.Length == 1) return $"screen:{screen.Id}";
            return design.Store.Controls(screen.Id).FirstOrDefault(c => c.Name == parts[1]) is { } control ? $"control:{control.Id}" : null;
        }
    }

    /// <summary>Puts plugs where they were drawn, or one below another on a phone, in a screen that scrolls.</summary>
    internal IReadOnlyList<ScreenControl> Place(SoftProject project, Screen screen, IReadOnlyList<DomainPlug> plugs)
    {
        if (project.Type == ProjectType.Mobile)
        {
            var width = screen.Width - 2 * PhoneMargin;
            var top = PhoneMargin;
            var phone = new List<DomainPlug>();
            // From the top to the bottom, then from the left to the right.
            foreach (var plug in plugs.OrderBy(p => p.Y).ThenBy(p => p.X))
            {
                var height = plug.Height <= 32 ? 44 : Math.Min(plug.Height, 280);
                phone.Add(plug with { X = PhoneMargin, Y = top, Width = width, Height = height });
                top += height + 12;
            }
            plugs = phone;
            Resize(screen, screen.Width, Math.Max(screen.Height, top));
        }
        return plugs.Select(p => design.AddControl(project, screen, p.Kind, p.X, p.Y, p.Name, p.Text, p.Width, p.Height)).ToArray();
    }

    private void Resize(Screen screen, double width, double height)
    {
        (screen.Width, screen.Height) = (width, height);
        design.Store.Update(screen);
    }
}
