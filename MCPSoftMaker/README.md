# MCPSoftMaker

MCPSoftMaker is a graphical program and an MCP server for Claude Code. You draw a
program with the mouse, and Claude Code writes its source code in a real project
on your disk.

User guide with screenshots, in French: [Documents/MCPSoftMaker_Guide.pdf](Documents/MCPSoftMaker_Guide.pdf).

## Features

- **New project**: desktop application, web server or web API in C#, Python,
  TypeScript or Java. Each framework shows its license, and paid components are
  marked. Tests, GitHub Actions, Dockerfile, license and README are optional or
  included.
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
- **CLAUDE CODE**: a prompt that sends the design and your request to Claude Code.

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
sources and functions, read a design, and process the requests saved with
**LEAVE FOR CLAUDE CODE**. The open interface shows its changes within two seconds.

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
- The generated TypeScript and Java projects, and the PySide6 window, have not been
  run yet. The C# projects, Tkinter, Flask and FastAPI have been built or tested.
- Server databases are described in the design; Claude Code writes the connection.

## Storage and security

Workspaces are stored in `%LOCALAPPDATA%\MCPSoftMaker\softmaker.db` (SQLite). Set
`MCPSOFTMAKER_DB` to use another file. Never write a password in a prompt or in a
data source: neither is encrypted. The design is also written to
`.softmaker/DESIGN.md` in the project, so it is sent to its GitHub repository.

## Structure

- `src/MCPSoftMaker.Core`: metadata, project files, Git, editors and Claude Code.
- `src/MCPSoftMaker`: Avalonia interface, and MCP server with `--mcp`.
- `tests/MCPSoftMaker.Tests`: core, interface (simulated mouse) and MCP server tests.

```powershell
dotnet test MCPSoftMaker\tests\MCPSoftMaker.Tests
```
