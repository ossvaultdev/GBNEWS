# MCPSoftMaker

![MCPSoftMaker](Branding/linkedin-banner-1584x396.png)

**English** | [Français](Documents/fr/README.md) | [Deutsch](Documents/de/README.md) | [Italiano](Documents/it/README.md) | [Español](Documents/es/README.md) | [Português](Documents/pt/README.md) | [中文](Documents/zh/README.md) | [日本語](Documents/ja/README.md) | [العربية](Documents/ar/README.md) | [Русский](Documents/ru/README.md) | [हिन्दी](Documents/hi/README.md)

MCPSoftMaker is a graphical program and an MCP server for Claude Code. You draw a
program with a visual screen, and Claude Code writes its source code in a real
project on your disk. It works on Windows, Linux and macOS.

![A shop drawn in MCPSoftMaker: the design, the palette and the properties](Documents/images/design.png)

| Document | Content |
| --- | --- |
| [User guide](Documents/UserGuide.md) ([PDF](Documents/UserGuide.pdf)) | How to install and use the program, step by step |
| [Reference guide](Documents/Guide.md) ([PDF](Documents/MCPSoftMaker_Guide_EN.pdf)) | Every page, option, format and limit |
| [Examples](Examples/README.md) | 53 projects to import |
| [All the languages](Documents/README.md) | The documents in eleven languages |

## A tour in images

**1. Start from an example, or from a new project.** 18 examples are complete programs with their tests, and 35
are designs to change and to have written.

![The EXAMPLES page](Documents/images/examples.png)

**2. Draw the screens and say what happens.** A function is a chain of steps; a condition has two paths.

![The FUNCTIONS page](Documents/images/functions.png)

**3. Ask Claude Code to write the program.** It reads the design, writes the code, builds it and tests it.

![The CLAUDE CODE page](Documents/images/claude-code.png)

**4. Run it, test it and finalize it.** At any moment, from the first minute of the project.

![The RUN page](Documents/images/run.png)

**5. Use the finished programs.** One click starts them, and web programs show their output.

![The APPLICATIONS page](Documents/images/applications.png)

**6. Manage all the projects.** Duplicate, rename, export to one file, import and remove.

![The PROJECTS page](Documents/images/projects.png)

## Features

- **New project**: desktop application, web server, web API or mobile application in
  C#, Python, TypeScript, JavaScript, Java, Rust or C++. Each framework shows its license, and
  paid components are marked. Tests, GitHub Actions, Dockerfile, license and README are
  optional or included.
- **Import a program**: bring in a program written outside MCPSoftMaker. It recognizes the
  language and framework, checks that MCPSoftMaker can build it, shows a validation window,
  and on your confirmation copies it into a new project, starts a Git repository and can push
  to GitHub. Build output, caches and files that can hold secrets are left out.
- **With or without Claude Code**: designing, scaffolding, editing in your own editor,
  running, exporting and importing all work without Claude Code. It is needed only to have
  MCPSoftMaker write a program for you from the CLAUDE CODE page.
- **Local first**: the project lives in a local folder with a Git repository. An
  existing GitHub repository can be connected and synchronized.
- **Demo and full version**: MCPSoftMaker starts as a free demo; a license key bought on the
  store unlocks the full version in place, which finalizing and exporting a program need. A
  legal notice, shown by the installer and on first run, must be accepted before use.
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
- **RUN**: starts and tests the program at any moment, installs the packages of Python and
  Node.js projects, and opens a web program in the browser. After a failure, one click
  prepares the request that asks Claude Code to correct it.
- **APPLICATIONS**: the finalized programs, with their version and notes, to launch, stop,
  update or remove.
- **PROJECTS**: duplicate, rename, export, import or remove the projects of the database.
  An exported project is one `.softmaker` file, with or without its source code. Secrets
  and files ignored by Git stay out of it.
- **Eleven languages**: the interface starts in English. The list at the top right changes it to French, German,
  Italian, Spanish, Portuguese, Chinese, Japanese, Arabic, Russian or Hindi, and every page keeps the same layout.
- **EXAMPLES**: 53 projects for every framework, in the [Examples](Examples/README.md) folder.

### Desktop applications

| Language | Frameworks |
| --- | --- |
| C# | Avalonia, .NET MAUI (Windows and Mac), WPF, Windows Forms |
| Python | Tkinter, PySide6, wxPython |
| TypeScript | Electron |
| Java | Swing, JavaFX |
| Rust | egui, Iced |
| C++ | Qt Widgets (CMake), wxWidgets (CMake) |

WPF and Windows Forms programs only start on Windows. Linux and macOS can still build them. A .NET MAUI project needs one more installation, which asks for administrator rights:
`dotnet workload install maui-windows`.

### Web sites and web APIs

| Language | Web site | Web API |
| --- | --- | --- |
| C# | Blazor Server, Razor Pages, MVC | Minimal API, Controllers, FastEndpoints |
| Python | Django, Flask with Jinja2, FastAPI with Jinja2, Bottle | FastAPI, Litestar |
| TypeScript or JavaScript | React (TSX or JSX), Vue (Vite), Express with EJS | Express, Fastify |
| Java | Spring Boot with Thymeleaf | Spring Boot REST, Javalin |
| Rust | Axum with Askama | Axum |
| C++ | Drogon with CSP pages (CMake) | Crow (CMake) |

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
| Dioxus | Rust | Android, iPhone and computer |

The README of each project gives the commands for a phone. Android needs the Android
SDK and Java; an iPhone needs a Mac with Xcode.

### Plugs by field and ready-made screens

The palettes of DESIGN and FUNCTIONS have plugs and steps for science,
administration, finance, video and audio, games, email and mobile. **ADD READY-MADE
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
| `<Name>.Security` | The homemade security library: ciphers, TCP, and the post-quantum ML-KEM, with no package |

A Claude agent uses the Claude API, which is billed separately from Claude Code:

```
ant auth login   # or set ANTHROPIC_API_KEY, ant CLI: https://platform.claude.com/docs/en/cli-sdks-libraries/cli/quickstart
```

Its default model, Claude Opus 5.6, needs 30-day data retention. If Claude declines a
request, a fallback model may answer.

### Security, encryption and communication

A project can be given a homemade security library, with **no outside package**, written
for C# and for Rust. It is copied into the project as `<Name>.Security` (a Rust module
`security`), and the DESIGN and FUNCTIONS palettes gain security steps (encrypt, decrypt,
hash, sign, check a signature, exchange a key, key from a password, and the TCP server,
connect, send and receive).

| Part | Content |
| --- | --- |
| Ciphers | AES-256-GCM and ChaCha20-Poly1305 (authenticated), PBKDF2 passwords, SHA-2, HMAC; in C# also RSA-OAEP, ECDH and ECDSA |
| Post-quantum | ML-KEM-768 (FIPS 203), written from scratch on a homemade Keccak, with an envelope that joins it to a fast cipher. The C# and Rust builds agree byte for byte |
| Communication | A TCP client and server over IPv4 and IPv6 at once, with an optional secure mode: TLS in C#, an ML-KEM-keyed channel in Rust |

The common ciphers in C# use the cryptography built into the platform, which is vetted; the
post-quantum ML-KEM and the hashes are homemade so a program depends on nothing outside. The
homemade cryptography is provided for this product; audit it before a high-stakes use.

A C# project can also be **obfuscated and protected** when it is finalized:

- **Obfuscate** hides the plain text strings of the program. The work is done on a copy, so
  your own source is never changed, and places where a string cannot become a call (constants,
  attributes, `case` labels, interpolated, verbatim and raw strings) are left alone.
- **Anti-tamper** builds a hardened Release (no symbols, no debugger support), makes the
  finished program refuse to run under a debugger, and seals it with its own hash so a later
  change to the file is noticed. A managed program cannot keep a true secret, so these stop
  casual tampering and ordinary debugging, not a patient reverse-engineer.

Choose the options when you create a project, or add them later with the `add_security` tool.

### Email

The FUNCTIONS palette has an **Email** group so a program can work with email as a client,
as a server, or both: open a mailbox and deliver with SMTP, fetch and read with IMAP or
POP3, compose a message with its attachments, run a server that receives over SMTP on IPv4
and IPv6, and process the incoming mail by parsing it and filtering it by rules. Claude Code
writes these with the mail library of the project, such as MailKit for C#; the design only
records the intent and the names, never an account or a password.

## Start

You need the .NET 11 SDK and Git. Claude Code (or its Visual Studio Code extension),
signed in to your account, is needed only to have MCPSoftMaker write a program for you;
everything else works without it. Each framework also needs its own tools, such as
Python, Node.js, Java, Rust, or CMake and a C++ compiler for a C++ project.

These commands are the same on Windows, Linux and macOS:

```
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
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

### Graphical installers

For people who do not build from source, the [Install](Install/README.md) folder holds a
wizard-style installer, written in C# and Avalonia, that runs on Windows, Linux and macOS.
It installs, repairs or uninstalls MCPSoftMaker for the current user, with a language picker
for the eleven languages at the top right, and can register the MCPSoftMaker tools in
Claude Code, Claude Desktop, Visual Studio Code and Visual Studio. Each build bundles the
MCPSoftMaker program compiled for its own operating system, so the user needs nothing else.

## Use from Claude Code

In this repository, `.mcp.json` declares the `softmaker` server. Build it once,
restart Claude Code, approve the server, then type `/softmaker`:

```
dotnet build MCPSoftMaker/src/MCPSoftMaker -c Release
```

To use it from any folder, install it with `install.ps1 -ClaudeCode` on Windows, or `install.sh --claude-code` on Linux and macOS.

Claude can open the interface, import an example, create, duplicate and export projects, add screens, controls, links, data
sources, functions, ready-made screens, models, agents, a REST server and Claude Code
tools, read a design, and process the requests saved with **LEAVE FOR CLAUDE CODE**. The open interface shows its changes within two seconds.

## What Claude Code may do

**GENERATE** runs Claude Code in the project folder, with your account and its
usage limits. It may edit files and run the build, test and package commands of the
language. Other commands are refused. Review the code before you publish it.

## Limits

- MCPSoftMaker is built, installed and tested on Windows, Linux (Ubuntu) and macOS by GitHub Actions. On macOS, every test runs except the one that checks the layout is the same in every language, which depends on the text measurement of the system. On Linux and macOS, nobody has used
  its window by hand yet. Another Unix system, such as FreeBSD, needs a version of .NET 11 for it, and has not been tried.
- On Linux and macOS, **STOP** ends a finalized program with a window at once, without asking to save.
- RUN and FINALIZE have been tested with C#, Python and Rust projects. The commands for Node.js and
  Java have not been tried from RUN. An application for a phone cannot be finalized.
- The programs that Claude Code writes from the 35 design examples have not been tested.
- An imported project holds code that somebody else may have written: run it only if you trust
  its author.
- The GitHub repository must already exist: MCPSoftMaker does not create it.
- A synchronization conflict is never forced: it is cancelled and must be resolved
  in an editor.
- The design is not read back from the source code. Changes made in the code do not
  appear in the interface.
- The C#, Django, Flask, FastAPI, React, Express, Swing and Spring Boot projects, Tkinter,
  PySide6, Electron, the desktop version of Avalonia mobile, the PWA, Expo and Rust projects have been
  built or tested. The Kivy window and the Android Java project have not been run yet.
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

Workspaces are stored in `softmaker.db` (SQLite), in the folder of the data:

| System | Folder of the data |
| --- | --- |
| Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Linux and other Unix | `~/.local/share/MCPSoftMaker` |
| macOS | `~/Library/Application Support/MCPSoftMaker` |

Set `MCPSOFTMAKER_DB` to use another file. The finalized C# and Rust programs are in the `apps` folder beside it. Never write a password in a prompt or in a
data source: neither is encrypted. The design is also written to
`.softmaker/DESIGN.md` in the project, so it is sent to its GitHub repository.

## Structure

- `src/MCPSoftMaker.Core`: metadata, project files, packages, run, applications, models, agents, finance, Git,
  editors and Claude Code. `Portable` and `Templates` hold the code copied into projects.
- `src/MCPSoftMaker`: Avalonia interface, and MCP server with `--mcp`.
- `Examples`: one folder for each example, copied beside the program.
- `Install`: the graphical wizard installer for Windows, Linux and macOS.
- `WebServer`: a C# Razor website to sell MCPSoftMaker, for a Windows or Linux server.
- `Documents`: the documents in eleven languages, one folder for each translation.
  `python build.py` writes their PDF files.
- `tests/MCPSoftMaker.Tests`: core, packages, interface (simulated mouse), MCP server,
  generated code and examples. `Screenshots.cs` draws the images of the guides again.

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

The `GeneratedCodeTests` and the `ExampleRunTests` build and run real projects, and take
several minutes. The second ones need Python 3, and Rust for its examples. GitHub Actions runs all the tests on Windows, Linux and macOS. For the quick tests only, add
`--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`.
