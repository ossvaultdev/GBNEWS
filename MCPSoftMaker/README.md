# MCPSoftMaker

MCPSoftMaker is a graphical program and an MCP server for Claude Code. You draw a
program with the mouse, and Claude Code writes its source code in a real project
on your disk.

User guide with screenshots: [English](Documents/MCPSoftMaker_Guide_EN.pdf),
[French](Documents/MCPSoftMaker_Guide_FR.pdf).

## Features

- **New project**: desktop application, web server, web API or mobile application in
  C#, Python, TypeScript, JavaScript or Java. Each framework shows its license, and
  paid components are marked. Tests, GitHub Actions, Dockerfile, license and README are
  optional or included.
- **Local first**: the project lives in a local folder with a Git repository. An
  existing GitHub repository can be connected and synchronized.
- **Editor**: finds Visual Studio Code, Cursor, Visual Studio and Rider, and
  installs the extensions of the language in Visual Studio Code and Cursor.
- **Workspaces**: one workspace per project, in groups. A tree shows the whole
  project. A workspace can be locked.
- **DESIGN**: drag plugs (controls or endpoints) onto a screen, move and resize
  them, then drag from an orange point to another plug to link them.
- **LINKS**: map of the windows, MDI children, workspaces, dialogs, pages or
  resources, and of the links between them.
- **FUNCTIONS**: steps linked to each other and to the objects of the project.
- **DATA**: SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV or XML, with tables.
  SQLite and file storage can be created in the project folder.
- **MODELS**: a wizard (Scenario, Data, Train, Evaluate, Use) that trains a small
  text generator or a text classifier on your computer, or adds an existing Ollama
  model (LLM or multimodal).
- **AGENTS**: simple or recursive AI agents for your program, with Claude or Ollama.
- **CLAUDE TOOLS**: skills, sub-agents, hooks and MCP servers for Claude Code.
- **CLAUDE CODE**: a prompt that sends the design and your request to Claude Code.

### Desktop applications

| Language | Frameworks |
| --- | --- |
| C# | Avalonia, .NET MAUI (Windows and Mac), WPF, Windows Forms |
| Python | Tkinter, PySide6 |
| TypeScript | Electron |
| Java | Swing |

A .NET MAUI project needs one more installation, which asks for administrator rights:
`dotnet workload install maui-windows`.

### Web sites and web APIs

| Language | Web site | Web API |
| --- | --- | --- |
| C# | Blazor Server, Razor Pages, MVC | Minimal API, Controllers |
| Python | Django, Flask with Jinja2, FastAPI with Jinja2 | FastAPI |
| TypeScript or JavaScript | React (TSX or JSX), Express with EJS | Express |
| Java | Spring Boot with Thymeleaf | Spring Boot REST |

- **Django** comes with its administration site and SQLite. On a real server, set
  `DJANGO_SECRET_KEY`, `DJANGO_ALLOWED_HOSTS` and, behind HTTPS, `DJANGO_TRUSTED_ORIGINS`.
- **React** uses Vite. The pages run in the browser: their data comes from a web API.
  The Dockerfile serves them with nginx.

### Mobile applications

| Framework | Language | Runs on |
| --- | --- | --- |
| Avalonia | C# | Android, iPhone and computer |
| .NET MAUI | C# | Android and iPhone |
| Blazor PWA | C# | The browser of any phone, without a store |
| Kivy | Python | Android and iPhone |
| Expo | TypeScript | Android and iPhone |
| Android | Java | Android |

The README of each project gives the commands for a phone. Android needs the Android
SDK and Java; an iPhone needs a Mac with Xcode.

### Plugs by field and ready-made screens

The palettes of DESIGN and FUNCTIONS have plugs and steps for science,
administration, finance, video and audio, games and mobile. **ADD READY-MADE
SCREENS** draws the screens, links and functions of a whole field. They are a design:
Claude Code then writes their code.

### C# code added to the project

This code needs neither MCPSoftMaker nor Windows. A program in another language calls
it through the REST server.

| Project | Content |
| --- | --- |
| `<Name>.Models` | The trained models and the Ollama clients, without any package |
| `<Name>.Finance` | The functions of LM Market Pulse: prices, indicators, forecasts, news, economic series, dividends and splits |
| `<Name>.Agents` | The AI agents, with their limits (turns, levels, agents, tokens, minutes) and approvals |
| `<Name>.Api` | REST server for the models, the financial functions and the agents |

A Claude agent uses the Claude API, which is billed separately from Claude Code:

```powershell
ant auth login   # or set ANTHROPIC_API_KEY, ant CLI: https://platform.claude.com/docs/en/cli-sdks-libraries/cli/quickstart
```

Its default model, Claude Opus 5.6, needs 30-day data retention. If Claude declines a
request, a fallback model may answer.

## Start

You need the .NET 11 SDK, Git, and Claude Code (or its Visual Studio Code
extension) signed in to your account.

```powershell
dotnet run --project MCPSoftMaker\src\MCPSoftMaker\MCPSoftMaker.csproj
```

To install the program with an icon on the desktop:

```powershell
powershell -ExecutionPolicy Bypass -File MCPSoftMaker\install.ps1
```

## Use from Claude Code

In this repository, `.mcp.json` declares the `softmaker` server. Build it once,
restart Claude Code, approve the server, then type `/softmaker`:

```powershell
dotnet build MCPSoftMaker\src\MCPSoftMaker\MCPSoftMaker.csproj -c Release
```

To use it from any folder, install it with `install.ps1 -ClaudeCode`.

Claude can open the interface, create projects, add screens, controls, links, data
sources, functions, ready-made screens, models, agents, a REST server and Claude Code
tools, read a design, and process the requests saved with **LEAVE FOR CLAUDE CODE**. The open interface shows its changes within two seconds.

## What Claude Code may do

**GENERATE** runs Claude Code in the project folder, with your account and its
usage limits. It may edit files and run the build, test and package commands of the
language. Other commands are refused. Review the code before you publish it.

## Limits

- The GitHub repository must already exist: MCPSoftMaker does not create it.
- A synchronization conflict is never forced: it is cancelled and must be resolved
  in an editor.
- The design is not read back from the source code. Changes made in the code do not
  appear in the interface.
- The C#, Django, Flask, FastAPI, React, Express, Swing and Spring Boot projects, Tkinter,
  the desktop version of Avalonia mobile, the PWA and Expo have been built or tested. The
  PySide6, Electron and Kivy windows and the Android Java project have not been run yet.
- The Dockerfiles and the GitHub Actions workflows have not been run yet.
- No application has been installed on a phone yet. The Android, iPhone and mobile MAUI
  code compiles, but the packages to install have not been built.
- .NET MAUI for computers has been built and started on Windows, not on a Mac.
- The agents have been tested with simulated Claude and Ollama servers, not with the
  real services.
- A small trained model imitates the style of your texts: it knows no facts. Multimodal
  models are used through Ollama, not created.
- A forecast is not financial advice.
- The REST server answers only the local computer and has no sign-in. Add one, with
  HTTPS, before you publish it.
- Server databases are described in the design; Claude Code writes the connection.

## Storage and security

Workspaces are stored in `%LOCALAPPDATA%\MCPSoftMaker\softmaker.db` (SQLite). Set
`MCPSOFTMAKER_DB` to use another file. Never write a password in a prompt or in a
data source: neither is encrypted. The design is also written to
`.softmaker/DESIGN.md` in the project, so it is sent to its GitHub repository.

## Structure

- `src/MCPSoftMaker.Core`: metadata, project files, models, agents, finance, Git,
  editors and Claude Code. `Portable` and `Templates` hold the code copied into projects.
- `src/MCPSoftMaker`: Avalonia interface, and MCP server with `--mcp`.
- `tests/MCPSoftMaker.Tests`: core, interface (simulated mouse), MCP server and
  generated code tests.

```powershell
dotnet test MCPSoftMaker\tests\MCPSoftMaker.Tests
```

The `GeneratedCodeTests` build real projects and take a few minutes. For the quick tests
only, add `--filter "FullyQualifiedName!~GeneratedCode"`.
