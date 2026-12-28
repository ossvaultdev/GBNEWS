# MCPSoftMaker

![MCPSoftMaker](Branding/linkedin-banner-1584x396.png)

**English** | [Français](Documents/fr/README.md) | [Deutsch](Documents/de/README.md) | [Italiano](Documents/it/README.md) | [Español](Documents/es/README.md) | [Português](Documents/pt/README.md) | [中文](Documents/zh/README.md) | [日本語](Documents/ja/README.md) | [العربية](Documents/ar/README.md) | [Русский](Documents/ru/README.md) | [हिन्दी](Documents/hi/README.md)

MCPSoftMaker is a graphical program and an MCP server for Claude Code. You draw a
program with a visual screen, and MCPSoftMaker by itself, or Claude Code, writes its source
code in a real project on your disk. It works on Windows, Linux and macOS.

![A shop drawn in MCPSoftMaker: the design, the palette and the properties](Documents/images/design.png)

| Document | Content |
| --- | --- |
| [Installation guide](Documents/Installation.md) ([PDF](Documents/Installation.pdf)) | How to download and install the program, and connect it to Claude |
| [User guide](Documents/UserGuide.md) ([PDF](Documents/UserGuide.pdf)) | How to install and use the program, step by step |
| [Reference guide](Documents/Guide.md) ([PDF](Documents/MCPSoftMaker_Guide_EN.pdf)) | Every page, option, format and limit |
| [Examples](Examples/README.md) | 77 projects to import |
| [All the languages](Documents/README.md) | The documents in eleven languages |

**Demo version.** These installers hold the demo version of MCPSoftMaker: every function, for 10 minutes. Then you wait 10 minutes before you start it again. The 10 minutes go on when the window is closed, and the MCP server shares them. Your projects are saved, and the programs that you make have no time limit.

## Create a program in minutes, with or without Claude Code

Write what the program manages, look at its screens while you write, try them, then click RUN. MCPSoftMaker
writes the source code by itself for the C# frameworks and for Python (Tkinter, Flask, Bottle, FastAPI);
Claude Code, or you, can write the rest or go further.

- **QUICK CREATION**: one line for each thing to manage, such as `Customers: Name, Email`. The tables, their
  links, the screens or the routes, and the functions are made at once.
- **Preview**: VIEW SCREEN, VIEW PAGE or VIEW PROCESS, at the bottom right, runs the design with example rows
  before any code exists.
- **WRITE THE PROGRAM**: the design becomes real C# or Python code, without any AI. Your own code is never changed.
- **Another language**: in RUN, the same design also starts in the other languages of its type of program, such as Python for a C# window.
- **PACKAGE**: makes installers for Windows, Linux and macOS, signed if you want, with the same pages as the one of MCPSoftMaker.
- **First screen**: choose the screen that opens first, also with RUN. VIEW redraws the tree of the project
  from it.
- **DEFINITION**: a double click or a right click on an object shows what it is, its links, all its properties
  and its actions.
- **Several databases**: links between their tables, indexes for a faster reading, and a VIEWER that draws
  them all.
- **Ready-made screens**: 127 sets in twelve fields, among them finance, system, network, OS and communication.
  The pointer shows an image of each one. Each of the twelve fields has at least ten sets.
- **Science and messages**: plugs, steps and ready-made screens for mathematics, physics, biology and communication, with formulas that really compute.
- **Four themes**: light, dark, light blue and dark blue, with the small drawing at the top right.
- **Devices and maps**: read a sensor or drive a board over USB, a serial port or MQTT, with a simulated device to begin; show GPS points on a map and measure distances.
- **DELETE**: removes a project, its folder and its GitHub repository, after a confirmation.

![VIEW SCREEN](Documents/images/preview.png)

![VIEW SCREEN](Documents/images/devices-preview.png)

*The example SensorStation in the preview, with a simulated device. Map: © OpenStreetMap contributors.*

## A tour in images

**1. Start from an example, or from a new project.** 30 examples are complete programs with their tests, and 47
are designs to change and to have written.

![The EXAMPLES page](Documents/images/examples.png)

**2. Draw the screens and say what happens.** A function is a chain of steps; a condition has two paths.

![The FUNCTIONS page](Documents/images/functions.png)

**3. Ask Claude Code to write the program.** It reads the design, writes the code, builds it and tests it.

![The CODE AGENT page](Documents/images/claude-code.png)

**4. Run it, test it and finalize it.** At any moment, from the first minute of the project.

![The RUN page](Documents/images/run.png)

**5. Give it to other people.** PACKAGE makes the installers, with a signature if you want one.

![PACKAGE](Documents/images/package.png)

**6. Use the finished programs.** One click starts them, and web programs show their output.

![The APPLICATIONS page](Documents/images/applications.png)

**7. Manage all the projects.** Duplicate, rename, export to one file, import and remove.

![The PROJECTS page](Documents/images/projects.png)

## Features

- **New project**: desktop application, web server, web API or mobile application in
  C#, Python, TypeScript, JavaScript, Java, Rust or C++. Each framework shows its license, and
  paid components are marked. Tests, GitHub Actions, Dockerfile, license and README are
  optional or included.
- **Import a program**: bring in a program written outside MCPSoftMaker. It recognizes the
  language and framework, checks that MCPSoftMaker can build it, shows a validation window,
  and on your confirmation copies it into a new project, starts a Git repository and can push
  to GitHub. Build output, caches and files that can hold secrets are left out. Its screens, links, functions, data and models are read from its code and drawn in MCPSoftMaker.
- **With or without Claude Code**: designing, trying, writing C# and Python programs from the design, running, exporting
  and importing all work without Claude Code. It writes the programs in the other languages, and what the
  design does not say.
- **Local first**: the project lives in a local folder with a Git repository. An
  existing GitHub repository can be connected and synchronized.
- **Editor**: finds Visual Studio Code, Cursor, Visual Studio and Rider, and
  installs the extensions of the language in Visual Studio Code and Cursor.
- **Workspaces**: one workspace per project, in groups. A tree shows the whole
  project. A workspace can be locked.
- **EASY, SIMPLE and EXPERT**: three buttons at the top right choose the view. EASY is for somebody who has never made a program: each page explains itself, and **EASY ASSISTANCE** makes things with you, one question at a time, with examples and the help of an AI when there is one. SIMPLE, shown at the first start, holds only what a small program needs. EXPERT shows every page and option.
- **DESIGN**: drag plugs (controls or endpoints) onto a screen, move and resize
  them, then drag from an orange point to another plug to link them.
- **LINKS**: map of the windows, MDI children, workspaces, dialogs, pages or
  resources, and of the links between them.
- **FUNCTIONS**: steps linked to each other and to the objects of the project.
- **Properties and actions**: screens, plugs, links, functions, steps and data have their own properties, set
  before Claude Code writes the code. The ACTIONS menu does the common work at once: duplicate, align, reverse
  a link, insert a step, arrange.
- **DATA**: SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV or XML, with tables.
  SQLite and file storage can be created in the project folder.
  An editor builds the tables, shows and changes the rows of the file, and runs SQL commands.
- **MODELS**: a wizard (Scenario, Data, Train, Evaluate, Use) that trains a small model on your computer: text generation, text classification, questions and answers, number prediction or groups of texts. It also uses the models of Ollama and 24 micro models of Microsoft and other companies, trains a model again, and combines several models into one.
- **AGENTS**: simple or recursive AI agents for your program, with Claude or Ollama.
- **CLAUDE TOOLS**: skills, sub-agents, hooks and MCP servers for Claude Code.
- **CODE AGENT**: a prompt that sends the design and your request to Claude Code.
- **Choice of the agent**: at any moment, the list on the left chooses who writes the code: Claude Code, Codex (ChatGPT), Mistral Vibe, GitHub Copilot, Gemini CLI, Cursor and 16 others, your own command, or a web page such as ChatGPT or Le Chat.
- **COLORS**: ready-made themes, or your own colors for the background, the texts and the buttons, for one plug, one screen or the whole program, in windows and web pages.
- **RUN**: starts and tests the program at any moment, installs the packages of Python and
  Node.js projects, and opens a web program in the browser. After a failure, one click
  prepares the request that asks Claude Code to correct it. A list starts the same design in another
  language, and PACKAGE makes the installers of the program.
- **APPLICATIONS**: the finalized programs, with their version and notes, to launch, stop,
  update or remove.
- **PROJECTS**: duplicate, rename, export, import or remove the projects of the database.
  An exported project is one `.softmaker` file, with or without its source code. Secrets
  and files ignored by Git stay out of it.
- **Eleven languages**: the interface starts in English. The list at the top right changes it to French, German,
  Italian, Spanish, Portuguese, Chinese, Japanese, Arabic, Russian or Hindi, and every page keeps the same layout.
- **EXAMPLES**: 77 projects for every framework, in the [Examples](Examples/README.md) folder.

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
mathematics, physics, biology, communication, administration, finance, video and audio, games, email and mobile. **ADD READY-MADE
SCREENS** draws the screens, links and functions of a whole field, which you change as you like.

![DESIGN: Physics](Documents/images/science.png)

![DESIGN: Colors](Documents/images/colors.png)

### C# code added to the project

This code needs neither MCPSoftMaker nor Windows. A program in another language calls
it through the REST server.

| Project | Content |
| --- | --- |
| `<Name>.Models` | The trained models and the Ollama clients, without any package |
| `<Name>.Agents` | The AI agents, with their limits (turns, levels, agents, tokens, minutes) and approvals |
| `<Name>.Api` | REST server for the models and the agents |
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

Download the installer of your system from the [Installation](Installation) folder, then follow the [installation guide](Documents/Installation.md). The source code is in a private repository.

## Use from Claude Code

Claude can open the interface, import an example, create, duplicate and export projects, add screens, controls, links, data
sources, functions, ready-made screens, models, agents, a REST server and Claude Code
tools, read a design, and process the requests saved with **LEAVE FOR THE AGENT**. The open interface shows its changes within two seconds.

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
- The programs that MCPSoftMaker writes by itself have been built and tried with the C# frameworks. The mobile
  version has been tried on a computer only.
- The programs that Claude Code writes from the 47 design examples have not been tested.
- An imported project holds code that somebody else may have written: run it only if you trust
  its author.
- The GitHub repository must already exist: MCPSoftMaker does not create it.
- A synchronization conflict is never forced: it is cancelled and must be resolved
  in an editor.
- The design is read from the code when a program is imported. Later changes made in the code do not appear in the interface.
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
- The REST server answers only the local computer and has no sign-in. Add one, with
  HTTPS, before you publish it.
- Server databases are described in the design; Claude Code writes the connection.
- The Python programs that MCPSoftMaker writes have been tried on Windows, with Python 3.13.
- The installers of PACKAGE have been made on Windows for the three systems. Those of Windows have been tried: install and uninstall. Those of Linux and macOS have not been started, those of Rust programs have not been made, and the signature of Apple has not been tried.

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

- `src/MCPSoftMaker.Core`: metadata, project files, packages, run, applications, models, agents, Git,
  editors and Claude Code. `Portable` and `Templates` hold the code copied into projects.
- `src/MCPSoftMaker`: Avalonia interface, and MCP server with `--mcp`.
- `Examples`: one folder for each example, copied beside the program.
- `Install`: the graphical wizard installer for Windows, Linux and macOS.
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
