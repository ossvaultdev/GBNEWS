using System.Reflection;

namespace MCPSoftMaker.Core;

/// <summary>Writes the first files of a Rust project: a library that holds the program, tested apart, and a short main.rs.</summary>
internal static class RustScaffolder
{
    /// <summary>Copies the homemade security module into a Rust project and declares it in the library.</summary>
    internal static void WriteSecurity(SoftProject project)
    {
        using var reader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("security.rs")!);
        ModelProject.Write(project, "src/security.rs", reader.ReadToEnd());
        var libPath = Path.Combine(project.Folder, "src", "lib.rs");
        var text = File.Exists(libPath) ? File.ReadAllText(libPath).ReplaceLineEndings("\n") : "";
        if (!text.Contains("pub mod security;", StringComparison.Ordinal))
        {
            ModelProject.Write(project, "src/lib.rs", "pub mod security;\n" + text);
        }
    }

    /// <summary>Where a web program listens, unless this variable says otherwise.</summary>
    internal const string AddressVariable = "APP_ADDRESS";

    // The words of the language, the folders of Cargo and the packages used below.
    private static readonly HashSet<string> Taken =
    [
        "abstract", "as", "async", "await", "become", "box", "break", "const", "continue", "crate", "do", "dyn", "else", "enum", "extern", "false", "final", "fn", "for",
        "gen", "if", "impl", "in", "let", "loop", "macro", "match", "mod", "move", "mut", "override", "priv", "pub", "ref", "return", "self", "static", "struct", "super",
        "trait", "true", "try", "type", "typeof", "unsafe", "unsized", "use", "virtual", "where", "while", "yield",
        "alloc", "app", "core", "proc-macro", "std", "build", "deps", "examples", "incremental",
        "askama", "askama_web", "axum", "dioxus", "eframe", "egui", "http-body-util", "iced", "serde", "serde_json", "tokio", "tower"
    ];

    /// <summary>The name of the package, which is also the one of its program.</summary>
    internal static string Package(SoftProject p)
    {
        var name = p.Name.ToLowerInvariant();
        return Taken.Contains(name) ? name + "-app" : name;
    }

    public static Dictionary<string, string> Files(SoftProject p, bool tests)
    {
        var (dependencies, development) = p.Framework switch
        {
            "egui" => ("eframe = \"0.38\"\n", ""),
            "iced" => ("iced = \"0.13\"\n", ""),
            "axum-askama" => ("askama = \"0.16\"\naskama_web = { version = \"0.16\", features = [\"axum-0.8\"] }\naxum = \"0.8\"\n" + Tokio, Requests),
            "axum" => ("axum = \"0.8\"\nserde = { version = \"1\", features = [\"derive\"] }\n" + Tokio, Requests + "serde_json = \"1\"\n"),
            _ => ("dioxus = \"0.7\"\n", "")
        };
        var files = new Dictionary<string, string>
        {
            ["Cargo.toml"] = $"""
                [package]
                name = "{Package(p)}"
                version = "0.1.0"
                edition = "2024"
                publish = false

                [lib]
                name = "app"

                [dependencies]
                {dependencies}
                """ + (tests && development.Length > 0 ? "\n[dev-dependencies]\n" + development : "") + (p.Framework == "dioxus" ? """

                [features]
                default = ["desktop"]
                desktop = ["dioxus/desktop"]
                mobile = ["dioxus/mobile"]

                """ : ""),
            ["src/lib.rs"] = $"pub const APP_NAME: &str = \"{p.Name}\";\n",
            ["src/main.rs"] = Server
        };
        switch (p.Framework)
        {
            case "egui":
                files["src/main.rs"] = """
                    // The finished program opens no console on Windows.
                    #![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

                    use app::APP_NAME;
                    use eframe::egui;

                    #[derive(Default)]
                    struct MainWindow;

                    impl eframe::App for MainWindow {
                        fn ui(&mut self, ui: &mut egui::Ui, _frame: &mut eframe::Frame) {
                            egui::CentralPanel::default().show(ui, |ui| {
                                ui.centered_and_justified(|ui| ui.heading(APP_NAME));
                            });
                        }
                    }

                    /// DirectX on Windows: with OpenGL or Vulkan, some graphics drivers block the window.
                    fn graphics() -> eframe::egui_wgpu::WgpuConfiguration {
                        #[allow(unused_mut)]
                        let mut graphics = eframe::egui_wgpu::WgpuConfiguration::default();
                        #[cfg(windows)]
                        if let eframe::egui_wgpu::WgpuSetup::CreateNew(setup) = &mut graphics.wgpu_setup {
                            setup.instance_descriptor.backends = eframe::wgpu::Backends::DX12;
                        }
                        graphics
                    }

                    fn main() -> eframe::Result {
                        let options = eframe::NativeOptions {
                            viewport: egui::ViewportBuilder::default().with_inner_size([800.0, 500.0]),
                            wgpu_options: graphics(),
                            ..Default::default()
                        };
                        eframe::run_native(APP_NAME, options, Box::new(|_| Ok(Box::new(MainWindow))))
                    }

                    """;
                break;
            case "iced":
                files["src/main.rs"] = """
                    // The finished program opens no console on Windows.
                    #![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

                    use app::APP_NAME;
                    use iced::widget::{center, text};
                    use iced::{Element, Size, Theme};

                    #[derive(Default)]
                    struct MainWindow;

                    #[derive(Debug, Clone)]
                    enum Message {}

                    impl MainWindow {
                        fn update(&mut self, _message: Message) {}

                        fn view(&self) -> Element<'_, Message> {
                            center(text(APP_NAME).size(32)).into()
                        }
                    }

                    fn main() -> iced::Result {
                        iced::application(APP_NAME, MainWindow::update, MainWindow::view)
                            .theme(|_| Theme::Light)
                            .window_size(Size::new(800.0, 500.0))
                            .run()
                    }

                    """;
                break;
            case "axum-askama":
                files["src/lib.rs"] += """

                    use askama::Template;
                    use askama_web::WebTemplate;
                    use axum::{Router, http::header, response::IntoResponse, routing::get};

                    #[derive(Template, WebTemplate)]
                    #[template(path = "home.html")]
                    struct Home {
                        name: &'static str,
                    }

                    async fn home() -> Home {
                        Home { name: APP_NAME }
                    }

                    async fn style() -> impl IntoResponse {
                        (
                            [(header::CONTENT_TYPE, "text/css; charset=utf-8")],
                            include_str!("../static/site.css"),
                        )
                    }

                    pub fn router() -> Router {
                        Router::new()
                            .route("/", get(home))
                            .route("/site.css", get(style))
                    }

                    """;
                files["templates/home.html"] = "<!DOCTYPE html>\n<html lang=\"en\">\n<head>\n  <meta charset=\"utf-8\">\n  <title>{{ name }}</title>\n  <link rel=\"stylesheet\" href=\"/site.css\">\n</head>\n<body>\n  <main><h1>{{ name }}</h1></main>\n</body>\n</html>\n";
                files["static/site.css"] = Scaffolder.Css;
                break;
            case "axum":
                files["src/lib.rs"] += """

                    use axum::{Json, Router, routing::get};
                    use serde::Serialize;

                    #[derive(Serialize)]
                    struct Status {
                        name: &'static str,
                        state: &'static str,
                    }

                    async fn status() -> Json<Status> {
                        Json(Status {
                            name: APP_NAME,
                            state: "ok",
                        })
                    }

                    pub fn router() -> Router {
                        Router::new().route("/api/status", get(status))
                    }

                    """;
                break;
            default:
                files["src/main.rs"] = """
                    // The finished program opens no console on Windows.
                    #![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

                    use app::APP_NAME;
                    use dioxus::prelude::*;

                    const STYLE: &str = include_str!("../assets/site.css");

                    fn main() {
                        let builder = LaunchBuilder::new();
                        // A window with the size of a phone, to work on the computer.
                        #[cfg(feature = "desktop")]
                        let builder = {
                            use dioxus::desktop::{Config, LogicalSize, WindowBuilder};
                            builder.with_cfg(
                                Config::new().with_menu(None).with_window(
                                    WindowBuilder::new()
                                        .with_title(APP_NAME)
                                        .with_inner_size(LogicalSize::new(390.0, 780.0)),
                                ),
                            )
                        };
                        builder.launch(Home);
                    }

                    #[component]
                    fn Home() -> Element {
                        rsx! {
                            style { {STYLE} }
                            main {
                                h1 { {APP_NAME} }
                            }
                        }
                    }

                    """;
                files["assets/site.css"] = Scaffolder.Css;
                files["Dioxus.toml"] = $"""
                    [application]
                    name = "{p.Name}"

                    [bundle]
                    identifier = "{Scaffolder.JavaPackage(p)}"
                    publisher = "{Scaffolder.Owner(p).Replace("\\", "").Replace("\"", "")}"

                    """;
                break;
        }
        if (tests)
        {
            files["tests/app.rs"] = p.Framework switch
            {
                "axum-askama" => """
                    use app::{APP_NAME, router};
                    use axum::{body::Body, http::Request};
                    use http_body_util::BodyExt;
                    use tower::ServiceExt;

                    async fn page(address: &str) -> String {
                        let request = Request::get(address).body(Body::empty()).unwrap();
                        let response = router().oneshot(request).await.unwrap();
                        assert!(response.status().is_success());
                        let body = response.into_body().collect().await.unwrap().to_bytes();
                        String::from_utf8(body.to_vec()).unwrap()
                    }

                    #[tokio::test]
                    async fn home_shows_the_name() {
                        assert!(page("/").await.contains(APP_NAME));
                        assert!(page("/site.css").await.contains("body"));
                    }

                    """,
                "axum" => """
                    use app::{APP_NAME, router};
                    use axum::{body::Body, http::Request};
                    use http_body_util::BodyExt;
                    use tower::ServiceExt;

                    #[tokio::test]
                    async fn status_is_ok() {
                        let request = Request::get("/api/status").body(Body::empty()).unwrap();
                        let response = router().oneshot(request).await.unwrap();
                        let body = response.into_body().collect().await.unwrap().to_bytes();
                        let status: serde_json::Value = serde_json::from_slice(&body).unwrap();
                        assert_eq!(status["name"], APP_NAME);
                        assert_eq!(status["state"], "ok");
                    }

                    """,
                _ => $"use app::APP_NAME;\n\n#[test]\nfn name_is_the_project_name() {{\n    assert_eq!(APP_NAME, \"{p.Name}\");\n}}\n"
            };
        }
        return files;
    }

    private const string Tokio = "tokio = { version = \"1\", features = [\"macros\", \"net\", \"rt-multi-thread\"] }\n";

    private const string Requests = "http-body-util = \"0.1\"\ntower = { version = \"0.5\", features = [\"util\"] }\n";

    private const string Server = $$"""
        use std::env;

        use tokio::net::TcpListener;

        #[tokio::main]
        async fn main() -> std::io::Result<()> {
            // Only this computer can reach it. With 0.0.0.0:3000, the network can too.
            let address = env::var("{{AddressVariable}}").unwrap_or_else(|_| "127.0.0.1:3000".into());
            let listener = TcpListener::bind(address).await?;
            println!("Listening on http://{}", listener.local_addr()?);
            axum::serve(listener, app::router()).await
        }

        """;

    /// <summary>What Linux needs to build a program with a window.</summary>
    internal static string LinuxPackages(SoftProject p) => p.Framework switch
    {
        "dioxus" => "libwebkit2gtk-4.1-dev libxdo-dev libssl-dev libayatana-appindicator3-dev librsvg2-dev",
        _ => ""
    };
}
