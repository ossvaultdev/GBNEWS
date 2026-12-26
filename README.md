# GBNEWS

![MCPSoftMaker](./MCPSoftMaker/Branding/linkedin-banner-1584x396.png)

This repository contains four independent .NET 11 applications:

| Project | Type | Purpose | Documentation |
| --- | --- | --- | --- |
| **DPRMS** | Web (ASP.NET Core Razor Pages) | Acquire data from APIs, transform it, and export it | [DPRMS/README.md](./DPRMS/README.md) |
| **LM Market Pulse** | Desktop (Avalonia) | Analyze and forecast market series, with news and macroeconomic data | [LMMarketPulse/README.md](./LMMarketPulse/README.md) |
| **OmniAI Studio** | Desktop (Avalonia) | Organize local AI projects and use local models | [OmniAIStudio/README.md](./OmniAIStudio/README.md) |
| **MCPSoftMaker** | Desktop (Avalonia) and MCP server | Design programs with a visual screen and have Claude Code write them | [MCPSoftMaker/README.md](./MCPSoftMaker/README.md) |

This repository is developed by Antonio Scrima.

## Getting started

You need the .NET 11 SDK. Each project's README lists its other prerequisites.

```powershell
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
```

`OmniAIStudio.slnx` contains all four applications. Build everything and run
the tests with:

```powershell
dotnet build OmniAIStudio.slnx
dotnet test OmniAIStudio.slnx
```

If a build runs out of memory, add `-m:1` to build one project at a time.

## DPRMS

DPRMS is an ASP.NET Core Razor Pages application organized into three steps:

- **Acquisition**: save HTTP requests in a workspace and run them one by one or
  all together.
- **Transformation**: join, filter, aggregate, and calculate on the received
  tables. Each operation creates a new dataset.
- **Exploitation**: export the latest dataset in JSON, XML, or CSV.

Each user signs in and only sees their own workspaces. Data is stored in a local
SQLite database.

```powershell
dotnet run --project DPRMS\GBNews_PRJ1.csproj
```

## LM Market Pulse

LM Market Pulse is an Avalonia application for exploring market series:

- daily history of indices, stocks, commodities, and cryptocurrencies from Yahoo
  Finance, with Binance as a backup for most cryptocurrencies;
- twelve forecasting models that can be combined, from linear regression to
  Chronos-Bolt-Tiny (ONNX);
- line, OHLC, and candlestick charts, volumes, and technical indicators;
- financial news from Google News with sentiment analysis;
- US macroeconomic series downloaded without an API key from the BEA, BLS,
  Census Bureau, Federal Reserve, and New York Fed, plus dividends and splits.

Downloaded data is stored in SQLite and stays available offline. Forecasts are
estimates, not investment advice.

```powershell
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

## OmniAI Studio

OmniAI Studio is an Avalonia application for working with AI models on your own
computer:

- isolated projects, each with its SQLite database and data folders;
- chat with Ollama models, including vision models;
- resumable model downloads with SHA-256 verification;
- dataset import;
- local audio transcription with Whisper.net;
- submission of workflows to ComfyUI.

Chat requires Ollama and image generation requires ComfyUI; both run separately.

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

## MCPSoftMaker

MCPSoftMaker is a desktop application (Avalonia) and an MCP server for Claude Code. You
draw a program with a visual screen, and Claude Code writes its source code in a real
project on your disk. It works on Windows, Linux and macOS, and everything but the "write
it for me" step works without Claude Code. You can also import a program written outside
MCPSoftMaker, after it checks that it is compatible.

![A shop drawn in MCPSoftMaker](./MCPSoftMaker/Documents/images/design.png)

### How it works

1. **Create** a project: choose the language, the type of program and the framework, or import
   one of the 53 [examples](./MCPSoftMaker/Examples/README.md), or bring in a program written
   outside MCPSoftMaker. MCPSoftMaker writes a small program that already starts, with a Git repository.
2. **Draw** the screens, the links between them, the functions and the data.
3. **Ask** Claude Code to write the program, from the interface or from a Claude Code
   session. It reads the design in `.softmaker/DESIGN.md`.
4. **Run** and test the program from the interface, then finalize it: it joins the list of your
   applications, where one click starts it.
5. **Open** the project in Visual Studio Code, Cursor, Visual Studio or Rider, and
   synchronize it with GitHub if you want.

### Languages and frameworks

| | C# | Python | TypeScript / JavaScript | Java | Rust | C++ |
| --- | --- | --- | --- | --- | --- | --- |
| **Desktop** | Avalonia, .NET MAUI, WPF, Windows Forms | Tkinter, PySide6, wxPython | Electron | Swing, JavaFX | egui, Iced | Qt Widgets, wxWidgets |
| **Web site** | Blazor, Razor Pages, MVC | Django, Flask, FastAPI with Jinja2, Bottle | React (TSX or JSX), Vue, Express with EJS | Spring Boot with Thymeleaf | Axum with Askama | Drogon |
| **Web API** | Minimal API, Controllers, FastEndpoints | FastAPI, Litestar | Express, Fastify | Spring Boot REST, Javalin | Axum | Crow |
| **Mobile** | Avalonia, .NET MAUI, Blazor PWA | Kivy | Expo (React Native) | Android views | Dioxus | — |

Each framework and component shows its license, and paid components are marked. Tests,
GitHub Actions and a Dockerfile (for web projects) can be added at creation.

### Main features

| Page | What it does |
| --- | --- |
| **DESIGN** | Places controls or API endpoints on a screen by drag and drop, and links them |
| **LINKS** | Shows the map of the windows, dialogs, pages or resources |
| **FUNCTIONS** | Describes what the program does, as steps linked to each other |
| **DATA** | Describes SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV or XML data |
| **MODELS** | Trains a small text generator or a text classifier on your computer, or adds an Ollama model |
| **AGENTS** | Adds simple or recursive AI agents, with Claude or Ollama, limits and approvals |
| **CLAUDE TOOLS** | Creates skills, sub-agents, hooks and MCP servers for Claude Code |
| **CLAUDE CODE** | Sends the design and your request to Claude Code |
| **RUN** | Starts, tests and finalizes the program |
| **PROJECTS** | Duplicates, renames, exports, imports (including a program made outside MCPSoftMaker) and removes the projects |
| **EXAMPLES** | Imports a ready example, with its description |
| **APPLICATIONS** | Starts and manages the finalized programs |

Ready-made screens and plugs exist for science, administration, finance, video and audio
editing, and video games. The financial functions of LM Market Pulse and a REST server
can be added to a project as C# code.

### Start

You need the .NET 11 SDK and Git. Claude Code, signed in to your account, is needed only to
have MCPSoftMaker write a program for you; everything else works without it. Each framework
also needs its own tools, such as Python, Node.js, Java, Rust, or CMake and a C++ compiler.

```
dotnet run --project MCPSoftMaker/src/MCPSoftMaker
```

On Windows, to install the program with an icon on the desktop:

```
powershell -ExecutionPolicy Bypass -File MCPSoftMaker/install.ps1
```

On Linux, macOS and other Unix systems, to install it with an icon among the applications:

```
./MCPSoftMaker/install.sh
```

A graphical, wizard-style installer for Windows, Linux and macOS, with a language picker and
options to register the tools in Claude Code, Claude Desktop, Visual Studio Code and Visual
Studio, is in [MCPSoftMaker/Install](./MCPSoftMaker/Install/README.md). The installer, and the
program on its first run, show a legal notice that must be accepted before use.

### Demo, license and the store

MCPSoftMaker starts as a free **demo**: you can design, run and try everything. Finalizing a
distributable program and exporting a project are unlocked by a **license key**. Entering the
key turns the demo into the **full version** in place — no reinstall. The key is bought on the
**store website** in [MCPSoftMaker/WebServer](./MCPSoftMaker/WebServer/README.md), a C# Razor
site (Windows and Linux, eleven languages) where a visitor registers, pays **$1** by card,
PayPal or bank transfer, and receives a license. It stores its customers and orders in a
database, and shows the legal notices for the sale.

To use it from Claude Code in this repository, build the server once, restart Claude Code,
approve the `softmaker` server, then type `/softmaker`:

```
dotnet build MCPSoftMaker/src/MCPSoftMaker -c Release
```

### Documentation

- [MCPSoftMaker/README.md](./MCPSoftMaker/README.md): all the features, the limits and
  the structure of the code.
- [User guide](./MCPSoftMaker/Documents/UserGuide.md): how to install and use it, step by step
  ([PDF](./MCPSoftMaker/Documents/UserGuide.pdf)).
- [Reference guide](./MCPSoftMaker/Documents/Guide.md): every page, option and format
  ([PDF](./MCPSoftMaker/Documents/MCPSoftMaker_Guide_EN.pdf)),
  also [in French](./MCPSoftMaker/Documents/fr/Guide.md) ([PDF](./MCPSoftMaker/Documents/fr/Guide.pdf)).

## License

Copyright (c) 2026 Antonio Scrima. All rights reserved.

The source code is available for viewing only. Using, copying, modifying or
distributing it requires prior written permission: see [LICENSE](./LICENSE).
Third-party components, such as Bootstrap and jQuery in DPRMS, remain under their
own licenses.
