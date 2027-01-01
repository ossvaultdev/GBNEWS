# GBNEWS

![MCPSoftMaker](./MCPSoftMaker/Branding/linkedin-banner-1584x396.png)

This repository contains four independent .NET 11 applications:

| Project | Type | Purpose | Documentation |
| --- | --- | --- | --- |
| **DPRM** | Web (ASP.NET Core Razor Pages) | Acquire data from APIs or files, transform it, also with AI models, and export it | [English](./DPRM/README.md) · [Français](./DPRM/README.fr.md) |
| **LM Market Pulse** | Desktop (Avalonia) | Analyze and forecast market series, with news and macroeconomic data | [English](./LMMarketPulse/README.md) · [Français](./LMMarketPulse/README.fr.md) |
| **OmniAI Studio** | Desktop (Avalonia) | Organize local AI projects, use local models and create your own | [English](./OmniAIStudio/README.md) · [Français](./OmniAIStudio/README.fr.md) |
| **MCPSoftMaker** | Desktop (Avalonia) and MCP server | Design programs with a visual screen, try them at once, and have them written with or without Claude Code | [MCPSoftMaker/README.md](./MCPSoftMaker/README.md) |

DPRM, LM Market Pulse and OmniAI Studio are in English and in French: the **FR** and **EN** buttons change the
language at any time. The texts of LM Market Pulse, OmniAI Studio
and MCPSoftMaker keep a strong contrast, which their tests measure.

Each project has its installers for Windows, Linux and macOS, which need neither .NET nor administrator rights:
[DPRM](./DPRM/Installation/README.md) · [LM Market Pulse](./LMMarketPulse/Installation/README.md) ·
[OmniAI Studio](./OmniAIStudio/Installation/README.md) · [MCPSoftMaker](./MCPSoftMaker/Installation/README.md).

This repository is developed by Antonio Scrima.

## Getting started

To build the programs from the source code, you need the .NET 11 SDK. Each project's README lists its other prerequisites.

```powershell
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
```

`OmniAIStudio.slnx` contains DPRM, LM Market Pulse and OmniAI Studio. The source code of MCPSoftMaker
is in a private repository. Build everything and run
the tests with:

```powershell
dotnet build OmniAIStudio.slnx
dotnet test OmniAIStudio.slnx
```

If a build runs out of memory, add `-m:1` to build one project at a time.

## DPRM

DPRM is an ASP.NET Core Razor Pages application that turns the answers of web APIs, or your files, into clean
tables, in three steps:

- **Acquisition**: save HTTP requests in a workspace and run them one by one or all together. Each level
  of the answer becomes a table, in its own tab.
- **Transformation**: on a copy of these tables, rename, calculate, filter, sort, group, cross and delete.
  **AI models** write new fields: a predicted number, a category, a summary, or values taken from a text. Create them
  from your tables, add ONNX, GGUF or OmniAI Studio files, or use language models with Ollama or another server. An
  assistant leads each task and tries the models on five rows first. **Datasets** imports CSV, TSV, JSON, JSONL, XML,
  TXT and MD files, and prepares them: split, chunks, empty cells.
- **Exploitation**: export all the tables, or one, as a SQLite database, XML, JSON or CSV.

![The tables of an API answer in DPRM](./DPRM/Documents/images/tables.png)

![Two AI models tried on a table in DPRM](./DPRM/Documents/images/ai-trial.png)

Each user signs in and only sees their own workspaces. Data is stored in a local
SQLite database.

Documents: [description](./DPRM/Documents/Description.md) ([PDF](./DPRM/Documents/Description.pdf)) ·
[user guide](./DPRM/Documents/UserGuide.md) ([PDF](./DPRM/Documents/UserGuide.pdf)) ·
[PowerPoint](./DPRM/DPRM_Description_EN.pptx) —
en français : [description](./DPRM/Documents/fr/Description.md) ([PDF](./DPRM/Documents/fr/Description.pdf)) ·
[guide](./DPRM/Documents/fr/UserGuide.md) ([PDF](./DPRM/Documents/fr/UserGuide.pdf)) ·
[PowerPoint](./DPRM/DPRM_Description_FR.pptx)

Installers: [Windows](./DPRM/Installation/WINDOWS/DPRMSetup.exe) · [Linux x64](./DPRM/Installation/LINUX/DPRMSetup) ·
[macOS Apple silicon](./DPRM/Installation/MACOS/DPRMSetup-AppleSilicon) · [macOS Intel](./DPRM/Installation/MACOS/DPRMSetup-Intel) —
[how to install](./DPRM/Installation/README.md) · [comment installer](./DPRM/Installation/README.fr.md)

From the source code:

```powershell
dotnet run --project DPRM\GBNews_PRJ1.csproj
```

## LM Market Pulse

LM Market Pulse is an Avalonia application for exploring market series:

- daily history of indices, stocks, commodities, and cryptocurrencies from Yahoo
  Finance, with Binance as a backup for most cryptocurrencies;
- twelve forecasting models that can be combined, from linear regression to
  Chronos-Bolt-Tiny (ONNX);
- line, OHLC, and candlestick charts, with the volumes and the indicators aligned under the price of the same
  day, and a marked **FORECAST** zone;
- financial news from Google News with sentiment analysis;
- US macroeconomic series downloaded without an API key from the BEA, BLS,
  Census Bureau, Federal Reserve, and New York Fed, plus dividends and splits.

![Prices, models and forecast in LM Market Pulse](./LMMarketPulse/Documents/images/forecasting.png)

Downloaded data is stored in SQLite and stays available offline. Forecasts are
estimates, not investment advice.

Documents: [description](./LMMarketPulse/Documents/Description.md) ([PDF](./LMMarketPulse/Documents/Description.pdf)) ·
[user guide](./LMMarketPulse/Documents/UserGuide.md) ([PDF](./LMMarketPulse/Documents/UserGuide.pdf)) ·
[PowerPoint](./LMMarketPulse/LMMarketPulse_Description_EN.pptx) —
en français : [description](./LMMarketPulse/Documents/fr/Description.md) ([PDF](./LMMarketPulse/Documents/fr/Description.pdf)) ·
[guide](./LMMarketPulse/Documents/fr/UserGuide.md) ([PDF](./LMMarketPulse/Documents/fr/UserGuide.pdf)) ·
[PowerPoint](./LMMarketPulse/LMMarketPulse_Description_FR.pptx)

Installers: [Windows](./LMMarketPulse/Installation/WINDOWS/LMMarketPulseSetup.exe) · [Linux x64](./LMMarketPulse/Installation/LINUX/LMMarketPulseSetup) ·
[macOS Apple silicon](./LMMarketPulse/Installation/MACOS/LMMarketPulseSetup-AppleSilicon) · [macOS Intel](./LMMarketPulse/Installation/MACOS/LMMarketPulseSetup-Intel) —
[how to install](./LMMarketPulse/Installation/README.md) · [comment installer](./LMMarketPulse/Installation/README.fr.md)

From the source code:

```powershell
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

## OmniAI Studio

OmniAI Studio is an Avalonia application for working with AI models on your own
computer:

- isolated projects, each with its SQLite database and data folders;
- chat with Ollama models, including vision models: Ollama starts with one button, and a configuration window
  sets the answers or chooses another server;
- a catalog of 18 models, with the micro models of Microsoft and others, downloaded, checked and installed for
  you;
- datasets with collections, duplicates, chunks and validation or test files;
- local audio transcription with Whisper.net, as text or subtitles;
- image generation with ComfyUI, with explained settings;
- creation of your own models from your files, in five steps: a small language model, a text sorter, questions and
  answers, numbers, groups, a specialist of an Ollama model, ONNX files, or several models that work as one.

![A chat with a local model in OmniAI Studio](./OmniAIStudio/Documents/images/chat.png)

![A model made of several models in the CREATION tab](./OmniAIStudio/Documents/images/creation-combined.png)

Chat requires Ollama and image generation requires ComfyUI; both run separately.

Documents: [description](./OmniAIStudio/Documents/Description.md) ([PDF](./OmniAIStudio/Documents/Description.pdf)) ·
[user guide](./OmniAIStudio/Documents/UserGuide.md) ([PDF](./OmniAIStudio/Documents/UserGuide.pdf)) ·
[PowerPoint](./OmniAIStudio/OmniAIStudio_Description_EN.pptx) —
en français : [description](./OmniAIStudio/Documents/fr/Description.md) ([PDF](./OmniAIStudio/Documents/fr/Description.pdf)) ·
[guide](./OmniAIStudio/Documents/fr/UserGuide.md) ([PDF](./OmniAIStudio/Documents/fr/UserGuide.pdf)) ·
[PowerPoint](./OmniAIStudio/OmniAIStudio_Description_FR.pptx)

Installers: [Windows](./OmniAIStudio/Installation/WINDOWS/OmniAIStudioSetup.exe) · [Linux x64](./OmniAIStudio/Installation/LINUX/OmniAIStudioSetup) ·
[macOS Apple silicon](./OmniAIStudio/Installation/MACOS/OmniAIStudioSetup-AppleSilicon) · [macOS Intel](./OmniAIStudio/Installation/MACOS/OmniAIStudioSetup-Intel) —
[how to install](./OmniAIStudio/Installation/README.md) · [comment installer](./OmniAIStudio/Installation/README.fr.md)

From the source code:

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

## MCPSoftMaker

MCPSoftMaker is a desktop application (Avalonia) and an MCP server for Claude Code. You
draw a program with a visual screen, try it at once in a live preview, and get its source
code in a real project on your disk. For most C# frameworks and for Python, MCPSoftMaker writes
the program by itself; Claude Code writes it for every other framework, and adds what a design cannot say.
It works on Windows, Linux and macOS. You can also import a program written outside
MCPSoftMaker, after it checks that it is compatible.

![A shop drawn in MCPSoftMaker](./MCPSoftMaker/Documents/images/design.png)

### How it works

1. **Create** a project: choose the language, the type of program and the framework, or import
   one of the 75 [examples](./MCPSoftMaker/Examples/README.md), or bring in a program written
   outside MCPSoftMaker. MCPSoftMaker writes a small program that already starts, with a Git repository.
2. **Draw** the screens, the links between them, the functions and the data.
3. **Write** the program with **WRITE THE PROGRAM** (most C# frameworks and Python, without Claude Code), or ask Claude
   Code, from the interface or from its own session. It reads the design in `.softmaker/DESIGN.md`.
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
| **DATA** | Describes one or several databases, with their indexes and their links: SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV or XML data |
| **MODELS** | Trains a small text generator or a text classifier on your computer, or adds an Ollama model |
| **AGENTS** | Adds simple or recursive AI agents, with Claude or Ollama, limits and approvals |
| **CLAUDE TOOLS** | Creates skills, sub-agents, hooks and MCP servers for Claude Code |
| **Preview** | Runs the design with example rows before the program is written |
| **WRITE THE PROGRAM** | Writes the C# or Python code of the program from the design, without Claude Code |
| **CODE AGENT** | Sends the design and your request to Claude Code |
| **RUN** | Starts, tests and finalizes the program, also in another language of the same type of program |
| **PACKAGE** | Makes the installers of the program for Windows, Linux and macOS, signed if you want |
| **COLORS** | Changes the colors of the background, the texts and the buttons, with ready-made themes or your own |
| **AGENT** | Chooses who writes the code, at any moment: Claude Code, Codex (ChatGPT), Mistral Vibe, GitHub Copilot, Gemini CLI, Cursor, 16 others, or your own command |
| **PROJECTS** | Duplicates, renames, exports, imports (including a program made outside MCPSoftMaker), removes and deletes the projects |
| **EXAMPLES** | Imports a ready example, with its description |
| **APPLICATIONS** | Starts and manages the finalized programs |

Ready-made screens and plugs exist for science, mathematics, physics, biology, administration, finance, video and audio
editing, video games, system, network, OS and communication. A REST server can be added to a project as C# code.

Two buttons at the top right choose the view: **SIMPLE**, the first one, shows only what a small
program needs, and **EXPERT** shows every page and option. In both, each object can be prepared
before the code is written: in EXPERT with its properties, in both with the **ACTIONS**
menu. **DATA** has an editor for the tables and the rows of the database.

With **QUICK CREATION**, you write what the program manages, one thing on each line, and the
tables, the screens and the functions are made at once. For most C# frameworks and for Python, MCPSoftMaker then
writes the whole program by itself: Claude Code is optional.

### Start

Download the installer of your system: one program installs MCPSoftMaker and connects it to
Claude Code. .NET is not needed, nor are administrator rights.

| System | Installer |
| --- | --- |
| Windows | [MCPSoftMakerSetup.exe](./MCPSoftMaker/Installation/WINDOWS/MCPSoftMakerSetup.exe) |
| Linux (x64) | [MCPSoftMakerSetup](./MCPSoftMaker/Installation/LINUX/MCPSoftMakerSetup) |
| macOS | [Apple silicon](./MCPSoftMaker/Installation/MACOS/MCPSoftMakerSetup-AppleSilicon) or [Intel](./MCPSoftMaker/Installation/MACOS/MCPSoftMakerSetup-Intel) |

**Demo and license key.** These installers hold the normal version of MCPSoftMaker. Without a license key it is a demo: every function, for 10 minutes. Then you wait 10 minutes before you start it again. The 10 minutes go on when the window is closed, and the MCP server shares them. Your projects are saved, and the programs that you make have no time limit. With a license key, entered at the start, there is no time limit. If you have the older program “MCPSoftMaker Demo”, uninstall it: your projects stay.

Then follow the [installation guide](./MCPSoftMaker/Documents/Installation.md). The source code
of MCPSoftMaker is in a private repository.

### Documentation

- [MCPSoftMaker/README.md](./MCPSoftMaker/README.md): all the features, the limits and
  the structure of the code.
- [Installation guide](./MCPSoftMaker/Documents/Installation.md): how to install it and connect it to Claude
  ([PDF](./MCPSoftMaker/Documents/Installation.pdf)).
- [User guide](./MCPSoftMaker/Documents/UserGuide.md): how to use it, step by step
  ([PDF](./MCPSoftMaker/Documents/UserGuide.pdf)).
- [Reference guide](./MCPSoftMaker/Documents/Guide.md): every page, option and format
  ([PDF](./MCPSoftMaker/Documents/MCPSoftMaker_Guide_EN.pdf)),
  also [in French](./MCPSoftMaker/Documents/fr/Guide.md) ([PDF](./MCPSoftMaker/Documents/fr/Guide.pdf)).

## License

Copyright (c) 2026 Antonio Scrima. All rights reserved.

The source code is available for viewing only. Using, copying, modifying or
distributing it requires prior written permission: see [LICENSE](./LICENSE).
As an exception, you may install and use the four programs from their published installers
([MCPSoftMaker](./MCPSoftMaker/Installation), [DPRM](./DPRM/Installation),
[LM Market Pulse](./LMMarketPulse/Installation), [OmniAI Studio](./OmniAIStudio/Installation)),
for personal use or to evaluate them. Professional use requires prior written permission.
Third-party components, such as Bootstrap and jQuery in DPRM, remain under their
own licenses.
