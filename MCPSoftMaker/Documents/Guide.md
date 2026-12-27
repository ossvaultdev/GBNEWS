# MCPSoftMaker: reference guide

**English** | [Français](fr/Guide.md) | [Deutsch](de/Guide.md) | [Italiano](it/Guide.md) | [Español](es/Guide.md) | [Português](pt/Guide.md) | [中文](zh/Guide.md) | [日本語](ja/Guide.md) | [العربية](ar/Guide.md) | [Русский](ru/Guide.md) | [हिन्दी](hi/Guide.md)

The description of MCPSoftMaker: every page and option, how it works inside, its files, its formats and its limits. To install it and learn to use it step by step, read the [user guide](UserGuide.md).

![A workspace](images/design.png)

*A workspace: the projects and pages on the left, then the tree, the palette, the drawing area and the properties.*

## 1. Overview

MCPSoftMaker is two programs in one:

Write what the program manages, look at its screens while you write, try them, then click RUN. MCPSoftMaker writes the source code by itself for the C# frameworks; Claude Code, or you, can write the rest or go further.

- a **desktop application**, where you draw a program with a visual screen;
- an **MCP server** for Claude Code, started with `--mcp`, with which Claude reads and changes the same designs.

Both work on the same SQLite database. The window looks for changes and shows what Claude has done within two seconds.

### From the drawing to the program

1. **Create** or **import**: MCPSoftMaker writes a real project on the disk, with a small program that starts, and a Git repository.
2. **Draw**: screens, links, functions and data are saved in the database.
3. **Describe**: the design is also written as text into `.softmaker/DESIGN.md`, inside the project.
4. **Generate**: Claude Code reads this file and writes the source code.
5. **Run and test**: the program starts from the RUN page, at any moment.
6. **Finalize**: the program is tested, built and added to APPLICATIONS.
7. **Export**: the project becomes one file, to keep or to share.

The project never depends on MCPSoftMaker: it is an ordinary project, with its own README and commands.

### The pages

| Place | Page | Purpose |
| --- | --- | --- |
| Left | NEW PROJECT | Creates a project |
| Left | PROJECTS | Opens, duplicates, renames, exports, imports and removes the projects |
| Left | EXAMPLES | Imports a ready project |
| Left | APPLICATIONS | Starts and manages the finalized programs |
| Workspace | DESIGN | Places the plugs on a screen |
| Workspace | LINKS | Links the screens, pages or resources |
| Workspace | FUNCTIONS | Describes what happens, step by step |
| Workspace | DATA | Describes databases and files |
| Workspace | MODELS | Creates a small language model or uses a large one |
| Workspace | AGENTS | Adds AI agents to the program |
| Workspace | CLAUDE TOOLS | Gives tools to Claude Code for this project |
| Workspace | CLAUDE CODE | Has the program written |
| Workspace | RUN | Starts, tests and finalizes the program |

A page that is working keeps its place: MCPSoftMaker asks you to stop the work, or to wait, before it opens another page.

## 2. The workspace

| Area | Purpose |
| --- | --- |
| List on the left | The projects, filtered by group |
| Black bar | The tabs |
| Header | Number, group, name, framework and folder, then OPEN EDITOR, FOLDER, SYNCHRONIZE and LOCK |
| SIMPLE, EXPERT | The view: only what a small program needs, or everything. At the top right |
| Language list | The language of the interface, at the top right |
| PROJECT | The tree of the whole project. A click opens the object in the right tab |
| PALETTE | What you can drag onto the drawing area. The list at the top chooses a field |
| PROPERTIES | The settings of the chosen object. A value is saved when you leave the field or press Enter. The list above them chooses a plug of the screen, and ACTIONS does the common work |
| Bottom bar | The result of the last action, or the reason for a refusal |

Choose the name of the project, at the top of the tree, to change its group and description, show the grid, ask for confirmation before each deletion, or synchronize after each generation.

**LOCK** refuses every change of the design, also from Claude.

### The language of the interface

The interface starts in English. The list at the top right changes it at once to French, German, Italian, Spanish, Portuguese, Chinese, Japanese, Arabic, Russian or Hindi. The choice is kept for the next time.

A translation takes the place of its English text, and is written a little smaller when it is longer: every page keeps the same layout in every language.

What you write, the content of the examples, the designs in the database, the answers of the MCP server and the output of the programs are not translated.

## 3. NEW PROJECT

![NEW PROJECT](images/new-project.png)

*NEW PROJECT.*

| Field | Rule |
| --- | --- |
| Name | 2 to 50 letters, digits, "-" or "_", beginning with a letter. Some names, such as System, are reserved. It becomes the name of the folder and of the code |
| Description | Free text, read by Claude Code |
| Workspace group | Sorts the list on the left |
| Author, Project license | MIT, Proprietary or None. The first two write a LICENSE file |
| Local folder | The project gets its own folder inside. A folder that holds something is refused |
| GitHub repository | Optional. It must exist. If it already holds a program, its files are kept |
| Screen system | Independent windows, MDI or workspaces for a desktop application; screens one on top of another, or tabs at the bottom, for a phone |
| Main data storage | SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV or XML |
| Optional components | Libraries that Claude Code adds when it writes the program. "Free only" hides the paid ones. Keep the pointer on a component to read what it is for |
| Security | The homemade security library, and for C# the obfuscation of the strings and the anti-tamper protection |
| Editor | Visual Studio Code, Cursor, Visual Studio or Rider, found on the computer. The extensions of the language are installed in the first two |

### Quick creation

In **What does the program manage?**, write one thing on each line, then its fields, or choose an example in the list. The screens appear at once on the right:

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker guesses the types and the links from the names: *Date* is a date, and *Customer* in *Orders* points to *Customers*. A type can follow a name, such as `Grade real`. It makes the tables, a menu, a list and a form for each table, and the functions that search, save and delete; for a web API, the routes. In a project that already exists, use **QUICK CREATION** in **DESIGN**.

### What is written

| File | Content |
| --- | --- |
| `src/<Name>` | The source code (`app` in Python, `src` in TypeScript, Java and Rust) |
| `tests` | The automated tests, if chosen |
| `README.md` | The commands to start and to test the program |
| `.gitignore`, `.gitattributes`, `.editorconfig` | The settings of Git and of the editors |
| `.github/workflows` | The build on GitHub, if chosen |
| `Dockerfile` | For a server, if chosen |
| `.softmaker/DESIGN.md` | The design as text |

The first version is recorded in Git at once.

### Parts in C# added to a project

| Project | Content |
| --- | --- |
| `<Name>.Models` | The trained models and the Ollama clients, without any package |
| `<Name>.Agents`, `<Name>.AgentApp` | The AI agents, and a program to run them in a terminal |
| `<Name>.Api` | The REST server for the two others |
| `<Name>.Security` | The homemade security library: ciphers, TCP, and the post-quantum ML-KEM, with no package |

A C# program uses them directly. A Python, TypeScript, Java or Rust program uses them through the REST server. The security library is also written for Rust, as a `security` module inside the project.

## 4. DESIGN

![A mobile screen](images/mobile.png)

*DESIGN: a mobile application, with the plugs of a phone.*

A **plug** is a control of a screen, or a request of a web API.

In the palette, each plug, step and kind carries a small icon that recalls what it does; the icon is left out where it would crowd the label.

| Action | How |
| --- | --- |
| Add | Drag it from the palette, double-click it, or press Enter on it |
| Move | Mouse, or arrow keys. Positions follow a grid |
| Change its size | Pull the square at the bottom right |
| Delete | Delete key, or DELETE |
| Link two plugs | Pull the orange point of the first onto the second. A function is created with both |
| Add a whole field | ADD READY-MADE SCREENS: the screens, their links and their functions |

| Type of project | Kinds of screens |
| --- | --- |
| GUI application | Window, MDI container, MDI child, Workspace, Dialog |
| Web server | Page, Layout, Partial |
| Web API | Resource |
| Mobile application | Screen, Tab, Modal |

The **name** of a plug becomes a name in the code: letters, digits and "_", beginning with a letter, once on each screen. **Text** is what the user sees: for a table, the columns separated by "|"; for a request, its route. **What it does** is the instruction for Claude Code.

The names of the plugs of each field are in appendix B.

### Properties and actions

The properties prepare the work before Claude Code writes the code, which respects them. The **ACTIONS** button, above the properties, does the common work at once, without Claude Code. Some examples:

| Object | PROPERTIES | ACTIONS |
| --- | --- | --- |
| Screen | **Title**, **Color theme**, **First screen**, **Sign-in required** | **DUPLICATE**, **ADD A SCREEN OPENED BY THIS ONE**, **WRITE THIS SCREEN WITH CLAUDE** |
| Plug | **Data shown**, **Required**, **Format to check**, **Text color**, **Keyboard shortcut** | **DUPLICATE**, **CENTER**, **FULL WIDTH**, **ADD ITS FUNCTION** |
| Link | **How it opens**, **Transition**, **Only when** | **REVERSE**, **ADD THE LINK BACK**, **ADD THE BUTTON THAT OPENS IT** |
| Function and step | **When it runs**, **Keep the result as**, **If it fails**, **Number of tries** | **DUPLICATE**, **ADD THE NEXT STEP**, **INSERT A STEP**, **ARRANGE THE STEPS** |
| Data | **First rows to add**, **Back up**, **Encrypted connection** | **DUPLICATE** |

### Try and define

- **VIEW SCREEN**, **VIEW PAGE** or **VIEW PROCESS**, at the bottom right, opens the live preview: the buttons, the lists and the functions work with example rows in memory. Nothing is written on the disk, and the preview follows your changes.
- **Start with**, at the bottom, chooses the first screen of the program. **RUN** opens it first.
- **VIEW**, above the tree, shows the hierarchy of the program from its first screen: what opens what, and the functions of each part.
- **DEFINITION**, at the bottom right, or a double click or a right click on an object, opens the window with all its properties, its links and its actions.
- In **LINKS**, the panel lists the actions of the program: the screen, what starts the action, the action and the screen that opens. A small label on each link says the same.
- Leave the pointer for two seconds on an action to read what it does, and on a set of ready-made screens to see its image.
- The line at the bottom proposes the next step, with a button that does it.

![VIEW SCREEN](images/preview.png)

*The live preview: the program works before its code is written.*

## 5. LINKS

![LINKS](images/links.png)

*LINKS: the map of the screens.*

Each box is a screen, with its number of plugs. A link means "opens". It has a label and, in **Opened by**, the plug that does it. A map with one column for each number of clicks is easy to read.

## 6. FUNCTIONS

![FUNCTIONS](images/functions.png)

*FUNCTIONS: the steps of Checkout.*

A function begins with an **Event** and continues along its links. Each step has a **kind**, an **object** of the project and a **detail**. The field **Objects of the project** of the palette holds your screens, plugs, data, models and agents.

A **Condition** has two links, named "yes" and "no". A **Loop** repeats the steps that follow. **Instruction** accepts any sentence. **WRITE WITH CLAUDE** prepares the request for the function on the screen. All the steps are in appendix C.

## 7. DATA

![DATA](images/data.png)

*DATA.*

| Kind | Where | CREATE THE FILE |
| --- | --- | --- |
| SQLite | File of the project | Creates the database and its tables |
| JSON, CSV, XML | File of the project | Creates an empty file with the fields |
| PostgreSQL, SQL Server, MySQL | Server | No: Claude Code writes the connection |

A table is one line: `Name: Field type, Field type`. The types are integer, real, text, boolean and date.

In the text of a table, these words can follow the type of a field: `key`, `required`, `unique`, `default` with a value, and `references` with another table and its field:

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

The editor of the tables is in the middle of the page:

| Button | What it does |
| --- | --- |
| STRUCTURE | The tables and their fields. |
| CONTENT | The rows of the file: read, add, change, delete. |
| SQL | The commands that create the tables, and your own commands. |
| READ THE FILE | Brings the tables of the file into the design. |
| UPDATE THE FILE | Makes the database follow the design. Its rows are kept, and a copy is made before. |
| WIDE VIEW | Hides or shows the panels beside the editor. |

A project can have several databases: click **NEW DATABASE**. A field can point to a table of another one, and a line that begins with `index` makes the search by these fields faster:

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

The database itself guarantees a link inside one file. For a link between two databases, the program does the check. **VIEWER** draws all the databases, their tables, their indexes and their links. **CREATE ITS SCREENS** makes the list, the form and the functions of the tables that have none yet.

![VIEWER](images/viewer.png)

*VIEWER: the tables of the databases, and the links between them.*

## 8. MODELS

![MODELS](images/models.png)

*MODELS: the five steps of the wizard.*

| Scenario | Result | Needs |
| --- | --- | --- |
| Text generation | A small model that writes in the style of your texts | Text files |
| Text classification | A model that sorts texts into categories | A CSV file with a text and a label |
| Ollama model | The client of a large model, which can also read pictures | Ollama, where the program runs |

| Size of a generator | Values | Time |
| --- | --- | --- |
| Small | About 100,000 | Quick to try |
| Medium | About 360,000 | 10 minutes or more |
| Large | About 1.3 million | An hour or more |

The training runs on your computer. It shows the error on texts kept aside, and STOP keeps the best result. The model becomes a C# class without any package.

A small model imitates: it knows no facts and does not answer questions. MCPSoftMaker does not create multimodal models: it uses those of Ollama.

## 9. AGENTS

![AGENTS](images/agents.png)

*AGENTS: a recursive agent and its limits.*

An agent receives a task, chooses its tools and works over several turns. A **recursive** agent also gives parts of its work to other agents. MCPSoftMaker writes its C# code and, if you want, its screen.

| Parameter | Purpose | Values |
| --- | --- | --- |
| Model runs with, Model, Effort | Claude, billed for each use, or Ollama, on your computer | |
| Instructions | What it does, and how | Text |
| Read, Write files | Access to one work folder. A person approves each file written | |
| Its own tools | One on each line: `name(parameter:type): description`. "!" before the colon asks for an approval. Claude Code writes their code | string, int, number, bool |
| Levels | Depth of the recursion | 1 to 5 |
| Agents in all | For a recursive agent | 2 to 100 |
| Turns | For each agent | 1 to 200 |
| Tokens for the whole task | Limits the cost | 1,000 to 100,000,000 |
| Tokens for one answer | | 256 to 32,000 |
| Minutes | | 1 to 240 |
| Questions at the same time | | 1 to 16 |

The agent stops at the first limit that it reaches. It runs in a terminal, from C#, or through the REST server, where the tools that need an approval are refused because nobody can answer.

A Claude agent needs `ANTHROPIC_API_KEY`. The Claude Code subscription is not used.

## 10. CLAUDE TOOLS

![CLAUDE TOOLS](images/claude-tools.png)

*CLAUDE TOOLS.*

These tools help Claude Code while it writes the program. The agents of the previous chapter work inside the program.

| Tool | Purpose | File |
| --- | --- | --- |
| Skill | A method that Claude follows when it is useful, or with /name | `.claude/skills` |
| Sub-agent | A separate assistant, with its own instructions and tools | `.claude/agents` |
| Hook | A command that runs by itself at a chosen moment | `.claude/settings.json` |
| MCP server | New tools for Claude: a new server in C#, a program or a remote server | `.mcp.json` |

A hook runs without asking: add only commands that you understand. Write a secret as `${NAME}`, so that it is read from an environment variable.

## 11. CLAUDE CODE

![CLAUDE CODE](images/claude-code.png)

*CLAUDE CODE.*

| Button | What it does |
| --- | --- |
| GENERATE | Runs Claude Code in the folder of the project, with the design and your request |
| STOP | Ends it. The files already written are kept |
| WHOLE DESIGN | Prepares a request for the whole program |
| LEAVE FOR CLAUDE CODE | Keeps the request for a session, which takes it with `/softmaker work` |
| Previous requests | The history, with each result |

The conversation continues from one request to the next. Claude Code may edit the files and run only these commands:

| Language | Commands |
| --- | --- |
| C# | `dotnet build`, `test`, `restore`, `add` |
| Python | `python -m pytest`, `pip install`, `py_compile`; for Django, `makemigrations`, `migrate` and `check` |
| TypeScript, JavaScript | `npm install`, `npm run build`, `npm test` |
| Java | `mvn test`, `compile`, `package` |
| Rust | `cargo build`, `check`, `test`, `clippy`, `fmt`, `add` |

MCPSoftMaker finds Claude Code in the PATH, in its usual folder, or in the extension of Visual Studio Code or Cursor. Set `MCPSOFTMAKER_CLAUDE` to use another one.

### Without Claude Code

For a C# project, **RUN** writes the program from the design before it starts it, and **WRITE THE PROGRAM** does it at any moment. No AI and no account are needed. This works with Avalonia (computer and mobile), WPF, Windows Forms, Razor Pages, MVC, Blazor Server, Minimal API, Controllers and FastEndpoints, and with SQLite, JSON and CSV.

| Folder | Content |
| --- | --- |
| `src/<Name>/Designed` | What MCPSoftMaker writes: tables, screens, links, functions, routes. It is written again after each change of the design. A file that you change here is kept as you leave it |
| `src/<Name>/Custom` | What is yours: who may sign in, special plugs, special steps. It is written once, then never changed |
| `tests/<Name>.Tests/DesignTests.cs` | The tests of the design |

The list under the buttons says what is left to complete, with the file. A condition or a calculation must be a formula, such as `Stock > 0` or `Price * Quantity`: a sentence is asked to the user. Everything that needs a sign-in or a role stays closed until you have written who has the right in `AppRights.cs`. For the other languages, for .NET MAUI and Blazor WebAssembly, and for XML files and database servers, use Claude Code or your editor.

## 12. RUN

![RUN](images/run.png)

*RUN: the output of the tests, and FINALIZE.*

### What happens when you click RUN

1. Python: the environment `.venv` is created in the project and `requirements.txt` is installed. Node.js: `npm install` runs. Both are done again only when the list of packages changes.
2. Django: `migrate` is applied.
3. The command of the README starts. Its output appears line by line; the last 200,000 characters are kept.
4. When a web program writes its address, **OPEN IN BROWSER** appears. Only an address of this computer is accepted.
5. **STOP** ends the program and everything that it started.

The commands are in appendix A. `<Name>.Api` can be started in the same way when the project has a REST server.

### What FINALIZE does

1. It runs the tests. A failure stops everything.
2. A C# or Rust program is built in Release into the folder `apps` of the data (chapter 19), apart from the project: you can go on changing the code while you use the finished version. The files that the previous version wrote in its folder are copied into the new one.
3. A Python, Node.js, Java or .NET MAUI program keeps its commands and starts from its project.
4. The version, the notes and the date are recorded.

If the build fails, the previous version stays as it was. .NET MAUI for phones, Expo and Android views cannot be finalized.

## 13. PROJECTS

![PROJECTS](images/projects.png)

*PROJECTS.*

### Duplicate and rename

A copy has its own folder, its own Git history and no GitHub address. The names in its source code do not change: MCPSoftMaker remembers them, and its commands still use them. Renaming works in the same way, and does not move the folder.

### Export

A `.softmaker` file is a ZIP archive:

| Content | Purpose |
| --- | --- |
| `project.json` | The design: screens, plugs, links, functions, data, models and agents. The objects refer to each other by name |
| `files/` | The source files, unless you exported the design only |

These files are left out:

- the ones that Git ignores: builds, packages, local databases;
- `.env` files, except `.env.example`; `secrets.json`; keys and certificates (`.pfx`, `.p12`, `.key`, `.pem`, `.jks`, `.keystore`). MCPSoftMaker lists them;
- symbolic links, which could bring in a file from elsewhere.

A secret written inside a source file cannot be recognized: check your code before you share it.

### Import

A package can come from anybody, so everything is checked before anything is written:

- the format, the framework, and each kind of screen, plug, step and data;
- the links between the objects;
- the path of each file, which must stay inside the project and outside `.git`;
- the number of files (50,000) and the total size (2 GB), measured while reading.

The folder must be new or empty. A failed import leaves nothing behind, neither in the database nor on the disk. A design exported alone receives new starting code. A trained model is not part of a design exported alone: create it again.

MCPSoftMaker does not run an imported program by itself. It warns you when the project holds hooks or MCP servers, which Claude Code would start.

### Remove

REMOVE deletes the project from the database, with its requests and its finalized program. The folder of the project and GitHub are not touched.

### DELETE

Deletes for good the design, the folder of the project and its repository on GitHub, after you have written the name of the project. Nothing can bring them back. To delete the repository, your sign-in to GitHub needs the right `delete_repo`; without it, the page of the repository opens.

## 14. EXAMPLES

![EXAMPLES](images/examples.png)

*EXAMPLES.*

65 examples cover every framework and these fields: getting started, artificial intelligence, business, finance, games, media, mobile applications, science and education, security, web APIs and web sites. 18 are working programs with their tests; 47 are designs. The complete list is in `MCPSoftMaker/Examples/README.md`.

An example is a folder with the same content as an exported project. To add yours:

1. Use **EXPORT DESIGN ONLY**, or **EXPORT** to include the code.
2. Extract the archive into a new folder of `MCPSoftMaker/Examples`.
3. Add `category`, `description` and `guide` in `project.json`.
4. Install MCPSoftMaker again.

## 15. APPLICATIONS

![APPLICATIONS](images/applications.png)

*APPLICATIONS.*

| Kind of program | How it runs |
| --- | --- |
| With a window | In its own window. It stays open when MCPSoftMaker closes |
| Web site or web API | Inside MCPSoftMaker, which shows its output and stops it when it closes |

A C# web program receives a free port when its usual one is taken. Each start is counted. **NEW VERSION** opens RUN, where FINALIZE replaces the version. **REMOVE** deletes the built program and the data that it wrote in its own folder; the project stays.

## 16. The REST API server

A small C# program beside yours, for any language and for phones.

| Request | Answer |
| --- | --- |
| `GET /api/status` | The server works |
| `GET /api/models` | The list of the models |
| `POST /api/models/{name}/classify`, `/generate` or `/chat` | The answer of a model |
| `POST /api/agents/{name}/run` | The result of an agent |

It listens to `http://127.0.0.1:5080`, for this computer only. With the variable `API_KEY`, each request must send it in the header `X-Api-Key`. Add a real sign-in and HTTPS before you publish it.

## 17. The MCP server

| Installation | Command |
| --- | --- |
| Windows (PowerShell) | `claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp` |
| Linux | `claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker/MCPSoftMaker --mcp` |
| macOS | `claude mcp add --scope user softmaker -- ~/Applications/MCPSoftMaker.app/Contents/MacOS/MCPSoftMaker --mcp` |

| Tool | What it does |
| --- | --- |
| `open_interface` | Opens the MCPSoftMaker graphical interface on the user's computer. |
| `list_projects` | Lists the projects with their folder, type and number of waiting requests. |
| `list_applications` | Lists the finalized programs that the user starts from the APPLICATIONS page. |
| `list_examples` | Lists the ready examples that import_project can bring in, with their framework and what they hold. |
| `import_project` | Creates a project from an example of list_examples, or from a .softmaker file exported by MCPSoftMaker. Never overwrites an existing folder. The code of a file can come from anybody: read it before running it. |
| `export_project` | Writes a project to one .softmaker file, to keep it or to give it to somebody. Files ignored by Git and files that hold secrets are left out. |
| `duplicate_project` | Copies a project, with its design and its source code, into a new folder beside the original. |
| `list_options` | Lists the languages, frameworks with their licenses, storage kinds, controls and function steps. |
| `get_design` | Returns the complete design of a project: screens, controls, links, data and functions. |
| `create_project` | Creates a project on the local disk, with its first files and a Git repository. Never overwrites an existing folder. |
| `add_screen` | Adds a window, web page or API resource to a design. |
| `add_control` | Places a control on a screen, or an endpoint in an API resource (kind is the HTTP method and text the route). Positions are in pixels from the top left corner. |
| `link_screens` | Links two screens, optionally through the control that opens the second one. |
| `add_data_source` | Adds a database or a file to a design. It does not create the file. |
| `add_function` | Adds a function made of steps that run one after the other. |
| `set_properties` | Sets the properties of a screen, a plug, a link, a function, a step or a data source. Without values, it lists the ones that this object can have. |
| `create_text_generator` | Trains a small language model on the user's own texts, on this computer, and adds it to the project as portable C# code. Takes the given number of minutes. It imitates a style: it does not know facts or answer questions. |
| `create_text_classifier` | Trains a model that sorts texts into categories, from a CSV file, and adds it to the project as portable C# code. |
| `add_ollama_model` | Adds the C# client of an existing large model (LLM, or multimodal) run by Ollama. It does not download the model. |
| `create_api_server` | Adds a C# REST API server to the project, with one route for each of its AI models, or updates these routes. |
| `quick_create` | Makes at once the tables, the screens or the routes, the links and the functions of a program, from what it manages. |
| `write_program` | Writes the source code of a C# program from its design, without any model, and returns what is left to complete. |
| `add_ready_screens` | Draws ready-made screens with their functions, to change afterwards: Science, Administration, Finance, Video and audio editing, Video game. |
| `create_agent` | Adds an AI agent to the user's program, as C# code: a simple one, or a recursive one that gives work to other agents. The same name changes its parameters. |
| `add_skill` | Adds a Claude Code skill to a project, in .claude/skills. Never replaces an existing one. |
| `add_subagent` | Adds a Claude Code sub-agent to a project, in .claude/agents. Never replaces an existing one. |
| `add_hook` | Adds a hook to .claude/settings.json: an action that Claude Code runs by itself at an event. Use it only when the user asked for it. |
| `add_mcp_server` | Declares an MCP server in .mcp.json: a new C# server written for the project (give serverTools), an existing program (give command) or a remote server (give url). |
| `get_next_request` | Takes the oldest request that the user left for Claude Code in the interface. Do the work in the project folder, then call complete_request. |
| `complete_request` | Records the result of a request taken with get_next_request. |

In the GBNEWS repository, `/softmaker` opens the window and `/softmaker work` does the waiting requests.

## 18. Git and GitHub

SYNCHRONIZE records the changes, gets those of GitHub, then sends yours. A conflict is never forced: the exchange is cancelled and must be resolved in an editor. MCPSoftMaker uses the Git sign-in of your computer and never sees your password.

## 19. Data and security

| Item | Place |
| --- | --- |
| Folder of the data on Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Folder of the data on Linux and other Unix | `~/.local/share/MCPSoftMaker` |
| Folder of the data on macOS | `~/Library/Application Support/MCPSoftMaker` |
| Database | `softmaker.db`, in the folder of the data, or the file named by `MCPSOFTMAKER_DB` |
| Finalized C# and Rust programs | `apps`, beside the database |
| Language of the interface | `language.txt`, beside the database |
| View of the interface | `view.txt`, beside the database |
| Installed program and examples | `%LOCALAPPDATA%\Programs\MCPSoftMaker` on Windows, `~/.local/opt/mcpsoftmaker` on Linux, `~/Applications/MCPSoftMaker.app` on macOS |
| Design read by Claude Code | `.softmaker/DESIGN.md`, in each project |
| Parameters of the agents | `.softmaker/agents`, in the project |
| Tools of Claude Code | `.claude` and `.mcp.json`, in the project |

| Table | Content |
| --- | --- |
| SoftProject | The projects, with their folder, framework and options |
| SoftApp | The finalized versions, their notes and their starts |
| Screen, ScreenControl, ScreenLink | The screens, their plugs and the links |
| SoftFunction, FunctionNode, NodeLink | The functions, their steps and the links |
| DataSource, AiModel | The data, the models and the agents |
| ClaudeRequest | The requests and their results |

- Nothing in the database is encrypted: never write a password in a design or a request. To protect the data of a finished program, give the project the security library and encrypt the data yourself.
- Programs are started without a shell, so a name is never read as a command.
- A database of an earlier version is updated at the first start.
- MCPSoftMaker sends nothing by itself. Claude Code, GitHub and the package managers use the Internet when you ask for them.

### Security, encryption and communication

A project can be given a homemade security library, with **no outside package**, written for C# and for Rust. It is copied into the project as `<Name>.Security` (a Rust module `security`), and the DESIGN and FUNCTIONS palettes gain security steps (encrypt, decrypt, hash, sign, check a signature, exchange a key, key from a password, and the TCP server, connect, send and receive).

| Part | Content |
| --- | --- |
| Ciphers | AES-256-GCM and ChaCha20-Poly1305 (authenticated), PBKDF2 passwords, SHA-2, HMAC; in C# also RSA-OAEP, ECDH and ECDSA |
| Post-quantum | ML-KEM-768 (FIPS 203), written from scratch on a homemade Keccak, with an envelope that joins it to a fast cipher. The C# and Rust builds agree byte for byte |
| Communication | A TCP client and server over IPv4 and IPv6 at once, with an optional secure mode: TLS in C#, an ML-KEM-keyed channel in Rust |

The common ciphers in C# use the cryptography built into the platform, which is vetted; the post-quantum ML-KEM and the hashes are homemade so a program depends on nothing outside. The homemade cryptography is provided for this product; audit it before a high-stakes use.

A C# project can also be **obfuscated and protected** when it is finalized. Obfuscate hides the plain text strings of the program, on a copy so your own source is never changed. Anti-tamper builds a hardened Release with no symbols, makes the program refuse to run under a debugger, and seals it with its own hash. A managed program cannot keep a true secret, so these stop casual tampering and ordinary debugging, not a patient reverse-engineer.

### Email

The FUNCTIONS palette has an **Email** group so a program can work with email as a client, as a server, or both. A client opens a mailbox and sends with SMTP, reads with IMAP or POP3, composes a message with its attachments, and delivers it. A server listens for messages over SMTP on IPv4 and IPv6 and takes them one by one. For the processing, a received message is parsed into its parts and incoming mail is filtered by rules on the sender, the subject or the content. Claude Code writes these with the mail library of the project, such as MailKit for C#; nothing is sent until the program is run, and the design only records the intent and the names, never an account or a password.

## 20. Structure of the source code

| Folder | Content |
| --- | --- |
| `src/MCPSoftMaker.Core` | The database, the design, the writing of the projects, the packages, RUN, the applications, models, agents, Git and Claude Code |
| `src/MCPSoftMaker` | The window (Avalonia) and the MCP server |
| `src/MCPSoftMaker/Languages` | The translations of the interface: one file for each language, where the English text is the key |
| `Examples` | The examples |
| `tests/MCPSoftMaker.Tests` | The tests |
| `Documents` | The documents in eleven languages, their images and `build.py`, which writes the PDF files |

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

For the quick tests only, add `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`.

## 21. Limits

- The design is not read back from the code: a change made by hand in the code does not appear in the interface.
- A GitHub repository must be created on GitHub first.
- The programs that MCPSoftMaker writes by itself have been built and tried with the C# frameworks listed in chapter 11. The mobile version has been tried on a computer only.
- MCPSoftMaker is built, installed and tested on Windows, Linux (Ubuntu) and macOS by GitHub Actions. On macOS, every test runs except the one that checks the layout is the same in every language, which depends on the text measurement of the system. On Linux and macOS, nobody has used its window by hand yet. Another Unix system, such as FreeBSD, needs a version of .NET 11 for it, and has not been tried.
- On Linux and macOS, **STOP** ends a finalized program with a window at once, without asking to save.
- The 18 working examples have been built, and their tests pass. The 47 designs have been imported; the programs that Claude Code writes from them have not been tested.
- RUN and FINALIZE have been tested with C#, Python and Rust projects. The commands for Node.js and Java are the ones of their README, but have not been tried from RUN.
- The Kivy window and the Android Java project have not been run. No application has been installed on a phone. .NET MAUI for computers has been started on Windows, not on a Mac.
- The Dockerfiles and the GitHub Actions workflows have not been run.
- The agents have been tested with simulated Claude and Ollama servers.
- The English interface and the English documents are the reference: the translations were written by Claude and have not been checked by native speakers.
- Always review and test the generated code before you publish it.

## Appendix A. Frameworks and their commands

| Id | Framework | Language | Type | License | Command |
| --- | --- | --- | --- | --- | --- |
| `avalonia` | Avalonia | C# | GUI application | MIT | `dotnet run --project src/App` |
| `wpf` | WPF (Windows only) | C# | GUI application | MIT | `dotnet run --project src/App` |
| `winforms` | Windows Forms (Windows only) | C# | GUI application | MIT | `dotnet run --project src/App` |
| `maui-desktop` | .NET MAUI: Windows and Mac | C# | GUI application | MIT | `dotnet run --project src/App` |
| `razor` | ASP.NET Core Razor Pages | C# | Web server | MIT | `dotnet run --project src/App` |
| `mvc` | ASP.NET Core MVC | C# | Web server | MIT | `dotnet run --project src/App` |
| `blazor` | Blazor Server | C# | Web server | MIT | `dotnet run --project src/App` |
| `minimalapi` | ASP.NET Core Minimal API | C# | Web API | MIT | `dotnet run --project src/App` |
| `controllers` | ASP.NET Core Controllers | C# | Web API | MIT | `dotnet run --project src/App` |
| `tkinter` | Tkinter | Python | GUI application | PSF | `python -m app.main` |
| `pyside6` | PySide6 (Qt) | Python | GUI application | LGPL-3.0 | `python -m app.main` |
| `flask` | Flask with Jinja2 pages | Python | Web server | BSD-3-Clause | `python -m app.main` |
| `django` | Django | Python | Web server | BSD-3-Clause | `python manage.py runserver` |
| `fastapi-jinja2` | FastAPI with Jinja2 pages | Python | Web server | MIT / BSD-3-Clause | `python -m uvicorn app.main:app --reload` |
| `fastapi` | FastAPI | Python | Web API | MIT | `python -m uvicorn app.main:app --reload` |
| `electron` | Electron | TypeScript | GUI application | MIT | `npm start` |
| `express-ejs` | Express with EJS pages | TypeScript | Web server | MIT / Apache-2.0 | `npm start` |
| `react` | React (TSX, TypeScript) | TypeScript | Web server | MIT | `npm start` |
| `react-jsx` | React (JSX, JavaScript) | TypeScript | Web server | MIT | `npm start` |
| `express` | Express | TypeScript | Web API | MIT | `npm start` |
| `swing` | Swing | Java | GUI application | GPL-2.0 with Classpath Exception | `mvn compile exec:java` |
| `spring-thymeleaf` | Spring Boot with Thymeleaf pages | Java | Web server | Apache-2.0 | `mvn spring-boot:run` |
| `spring-api` | Spring Boot REST | Java | Web API | Apache-2.0 | `mvn spring-boot:run` |
| `egui` | egui (eframe) | Rust | GUI application | MIT / Apache-2.0 | `cargo run` |
| `axum-askama` | Axum with Askama pages | Rust | Web server | MIT / Apache-2.0 | `cargo run` |
| `axum` | Axum | Rust | Web API | MIT | `cargo run` |
| `avalonia-mobile` | Avalonia: Android, iPhone and computer | C# | Mobile application | MIT | `dotnet run --project src/App.Desktop` |
| `maui` | .NET MAUI: Android and iPhone | C# | Mobile application | MIT | `dotnet build src/App -t:Run -f net11.0-android` |
| `pwa` | Blazor WebAssembly: web application that the phone installs | C# | Mobile application | MIT | `dotnet run --project src/App` |
| `kivy` | Kivy: Android, iPhone and computer | Python | Mobile application | MIT | `python -m app.main` |
| `expo` | React Native with Expo: Android and iPhone | TypeScript | Mobile application | MIT | `npm start` |
| `android-java` | Android views | Java | Mobile application | Apache-2.0 | `gradle installDebug` |
| `dioxus` | Dioxus: Android, iPhone and computer | Rust | Mobile application | MIT / Apache-2.0 | `cargo run` |

`App` is the name of the project. The packages of a Python or Node.js project are installed first: RUN does it by itself.

## Appendix B. Plugs

### Of a screen or a page

| Field | Plugs |
| --- | --- |
| Display | **Label**, **ProgressBar**, **Image**, **TextViewer** |
| Action | **Button**, **FileDialog** |
| Input | **TextBox**, **PasswordBox**, **TextArea**, **CheckBox**, **RadioButton**, **ComboBox**, **DatePicker**, **Slider** |
| Data | **ListBox**, **DataGrid**, **TreeView**, **Chart**, **FileViewer** |
| Structure | **Panel**, **Tabs**, **Menu**, **StatusBar** |
| Service | **Scheduler**, **WebRequest** |
| AI | **AiModel**, **AiChat** |
| Finance | **PortfolioTable** (Positions with their cost, value and gain), **BudgetTable** (Budget for each month, with the difference), **LedgerTable** (Accounting entries: the debits always equal the credits), **LoanCalculator** (Payments of a loan and its schedule), **CurrencyConverter** (Amount converted at the rate of a given date) |
| Science | **FunctionPlot** (Curves of one or more functions, with zoom and the value under the pointer), **ScatterPlot** (Measured points, with error bars and a fitted curve), **Histogram** (Distribution of a series, with the number of classes), **Heatmap** (Table of values shown as colors, with a scale), **SurfacePlot** (Surface in three dimensions that turns with the pointer), **SpectrumPlot** (Amplitude for each frequency of a signal), **FormulaEditor** (Formula written by the user, checked while typing. It is parsed, never run as code), **MatrixGrid** (Matrix that the user fills in), **UnitConverter** (Value with its unit, converted exactly), **StatisticsPanel** (Summary of a series: count, mean, median, deviation, quartiles), **SimulationView** (Drawing of a model that changes with time: start, pause, step and speed), **SensorInput** (Measurements read from an instrument, with their time and unit), **MoleculeViewer** (Molecule in three dimensions, read from a MOL or PDB file) |
| Administration | **LoginForm** (Name and password, with the errors and the sign-in in progress), **UserTable** (Users of the program: search, add, disable), **RoleMatrix** (Permissions of each role), **AuditLog** (Who did what and when. It is only read, never changed), **CalendarView** (Calendar with events: day, week or month), **ApprovalList** (Requests to approve or refuse, with a comment), **DocumentList** (Documents with their versions and search), **InvoiceEditor** (Invoice or quote: lines, taxes and total), **EmployeeTable** (Employees and their records), **StockTable** (Stock with an alert under the minimum), **SignatureBox** (Signature drawn with the pointer or the finger), **KpiTile** (One important figure with its change), **PrintPreview** (Pages as they will be printed or saved as PDF), **SettingsForm** (Settings of the program, checked before they are saved) |
| Video and audio | **VideoPlayer** (Video with play, pause, frame by frame and time), **Timeline** (Video and audio tracks: move, cut and trim the clips, with the play head), **MediaBin** (Imported files with a thumbnail and a duration, to drag onto the timeline), **WaveformView** (Shape of a sound, to choose a part of it), **AudioMixer** (Level, balance, mute and solo for each track), **Equalizer** (Level of each band of frequencies), **LevelMeter** (Level of the sound, with a sign when it is too loud), **EffectsPanel** (Effects for the chosen clip and their settings), **TransitionsPanel** (Transitions between two clips), **ColorPanel** (Colors of the image, with a before and after view), **SubtitleEditor** (Subtitles, read and saved as SRT or VTT), **RecorderPanel** (Records a source that the user has chosen and sees), **ExportPanel** (Writes the result, with its progress and a way to stop) |
| Games | **GameCanvas** (Area where the game is drawn, with a fixed time step), **SpriteView** (Image that moves, with its animations and its limits), **TileMap** (Map made of tiles, with the ones that stop the player), **Hud** (Information drawn over the game), **HealthBar** (Health or energy of a character), **Inventory** (Objects of the player: use, move, drop), **Minimap** (Small map with the place of the player), **DialogueBox** (Speech of a character and the answers of the player), **VirtualJoystick** (Joystick on a touch screen), **GameMenu** (First menu and pause menu), **LevelSelector** (Levels, with the ones that are still locked), **ScoreBoard** (Best scores) |

### Of a mobile application, in addition

| Field | Plugs |
| --- | --- |
| Mobile | **AppBar** (Bar at the top: back, title and actions), **BottomTabs** (Main screens, at the bottom), **Drawer** (Menu that slides from the side), **FloatingButton** (Main action of the screen), **SwipeList** (List to pull down for a refresh, with actions when an item slides), **CameraView** (Camera. The permission is asked when it is first used), **BarcodeScanner** (Reads a QR code or a bar code), **MapView** (Map with the place of the phone, if the user allows it), **MotionSensor** (Movement and direction of the phone), **Notification** (Notification, also when the application is closed), **BiometricLogin** (Sign-in with the finger or the face, through the system), **ShareButton** (Sends a text or a file to another application) |

### Of a web API

| Field | Plugs |
| --- | --- |
| Endpoint | **GET**, **POST**, **PUT**, **PATCH**, **DELETE** |

## Appendix C. Steps of a function

| Field | Step | What it does |
| --- | --- | --- |
| General | Event | Starts the function: a control event, a request, the start of the program |
| General | Read value | Reads a control or a request parameter |
| General | Set value | Changes a control or the response |
| General | Open screen | Shows a screen or a page |
| General | Close screen | Closes a screen |
| General | Read data | Reads a database or a file |
| General | Write data | Adds or changes data |
| General | Delete data | Removes data |
| General | Condition | Chooses a path: name the links yes and no |
| General | Loop | Repeats the next steps |
| General | Calculate | Computes a result |
| General | Call API | Calls a web service |
| General | Ask model | Sends a text to an AI model of the project |
| General | Run agent | Gives a task to an AI agent of the project |
| Science | Statistics | Mean, deviation, correlation, test |
| Science | Solve equation | Finds the values that solve an equation or a system |
| Science | Fit curve | Finds the curve nearest to the measured points |
| Science | Transform signal | Filter, spectrum, smoothing |
| Science | Simulate | Computes the next state of a model |
| Science | Convert units | Changes the unit of a value |
| Science | Read measurements | Reads an instrument or a file of measurements |
| Administration | Check permission | Stops when the user does not have the right |
| Administration | Approve or refuse | Records the decision and who made it |
| Administration | Write audit log | Records who did what and when |
| Administration | Create PDF | Writes a document to print or to send |
| Administration | Send email | Sends a message after the user has confirmed it |
| Administration | Schedule task | Runs the next steps later or regularly |
| Administration | Back up data | Copies the data and checks the copy |
| Finance | Calculate loan | Payments and schedule of a loan |
| Finance | Convert currency | Uses the rate of a given date |
| Finance | Value portfolio | Value, gain and risk of the positions |
| Finance | Post entry | Records an accounting entry: debits equal credits |
| Video and audio | Import media | Reads a video, a sound or an image, and its properties |
| Video and audio | Cut clip | Keeps a part of a clip, without changing the original file |
| Video and audio | Join clips | Puts clips one after another, with a transition |
| Video and audio | Apply effect | Changes the image or the sound of a clip |
| Video and audio | Mix audio | Combines sounds with their levels |
| Video and audio | Add subtitles | Adds texts with their times |
| Video and audio | Export media | Writes the final file, with its progress |
| Games | Game loop | Repeats the next steps at each time step |
| Games | Read player input | Keyboard, mouse, gamepad or touch |
| Games | Move object | Changes a place from a speed |
| Games | Detect collision | Tells which objects touch each other |
| Games | Create object | Adds an enemy, a shot or an item |
| Games | Change score | Points, lives, level |
| Games | Play sound | Music or effect |
| Games | Save game | Keeps the progress of the player |
| Mobile | Take picture | Camera or gallery of the phone |
| Mobile | Read position | Place of the phone, if the user allows it |
| Mobile | Send notification | Message on the phone, now or later |
| Mobile | Vibrate | Short signal in the hand |
| Mobile | Share | Gives a text or a file to another application |
| Security | Encrypt data | Encrypts a text or bytes, with a classic or a post-quantum cipher |
| Security | Decrypt data | Reads back data that was encrypted |
| Security | Hash data | Computes a fingerprint of the data with SHA-2 |
| Security | Sign data | Signs the data with a private key |
| Security | Check signature | Verifies a signature against a public key |
| Security | Exchange key | Agrees on a shared key with the other side |
| Security | Key from password | Derives a key from a password with PBKDF2 |
| Security | Start TCP server | Listens for connections over IPv4 and IPv6, with an optional secure mode |
| Security | Connect over TCP | Opens a connection to a server, with an optional secure mode |
| Security | Send over TCP | Sends a message on a connection |
| Security | Receive over TCP | Reads the next message from a connection |
| Email | Open mailbox | Connects to a mailbox as a client with SMTP, IMAP or POP3 |
| Email | Fetch email | Reads messages from the mailbox, with a filter |
| Email | Compose email | Builds a message with its body and attachments |
| Email | Deliver email | Sends a composed message through the connection |
| Email | Parse email | Reads a received message into its parts |
| Email | Filter email | Sorts incoming messages by rules |
| Email | Start email server | Receives messages over SMTP on IPv4 and IPv6 |
| Email | Receive email | Takes the next message the server has received |
| General | Show message | Informs the user |
| General | Instruction | Any other step, described in your own words |

## Appendix D. Optional components

| Language | Component | License |
| --- | --- | --- |
| C# | CommunityToolkit.Mvvm | MIT |
| C# | LiveCharts2 | MIT |
| C# | ML.NET | MIT |
| C# | ONNX Runtime | MIT |
| C# | LLamaSharp | MIT |
| C# | Entity Framework Core | MIT |
| C# | Serilog | Apache-2.0 |
| C# | Bootstrap | MIT |
| C# | MudBlazor | MIT |
| C# | Math.NET Numerics | MIT |
| C# | ScottPlot | MIT |
| C# | ClosedXML (Excel files) | MIT |
| C# | MailKit | MIT |
| C# | Quartz.NET | Apache-2.0 |
| C# | NAudio | MIT |
| C# | FFMpegCore (needs FFmpeg) | MIT, FFmpeg: LGPL or GPL |
| C# | LibVLCSharp | LGPL-2.1 |
| C# | MonoGame | MS-PL |
| C# | Raylib-cs | Zlib |
| C# | SkiaSharp | MIT |
| C# | ZXing.Net (bar codes) | Apache-2.0 |
| C# | QuestPDF | **Paid**: commercial, free community edition under conditions |
| C# | Telerik UI | **Paid**: commercial |
| C# | DevExpress | **Paid**: commercial |
| C# | Syncfusion | **Paid**: commercial, free community edition under conditions |
| Python | SQLAlchemy | MIT |
| Python | Hugging Face Transformers | Apache-2.0 |
| Python | Matplotlib | PSF-based |
| Python | NumPy | BSD-3-Clause |
| Python | SciPy | BSD-3-Clause |
| Python | pandas | BSD-3-Clause |
| Python | SymPy | BSD-3-Clause |
| Python | openpyxl (Excel files) | MIT |
| Python | ReportLab (PDF) | BSD-3-Clause |
| Python | MoviePy (needs FFmpeg) | MIT, FFmpeg: LGPL or GPL |
| Python | pygame | LGPL-2.1 |
| Python | Arcade | MIT |
| Python | Bootstrap | MIT |
| TypeScript | Prisma ORM | Apache-2.0 |
| TypeScript | Bootstrap | MIT |
| TypeScript | Plotly.js | MIT |
| TypeScript | Three.js | MIT |
| TypeScript | Phaser | MIT |
| TypeScript | PDFKit | MIT |
| TypeScript | AG Grid Enterprise | **Paid**: commercial |
| Java | Hibernate ORM | Apache-2.0 |
| Java | LangChain4j | Apache-2.0 |
| Java | Apache Commons Math | Apache-2.0 |
| Java | Apache POI (Excel files) | Apache-2.0 |
| Java | Apache PDFBox | Apache-2.0 |
| Java | JFreeChart | LGPL-2.1 |
| Java | libGDX | Apache-2.0 |
| Java | FlatLaf | Apache-2.0 |
| Java | Bootstrap | MIT |
| Rust | Serde | MIT / Apache-2.0 |
| Rust | Tokio | MIT |
| Rust | SQLx | MIT / Apache-2.0 |
| Rust | rusqlite | MIT |
| Rust | reqwest | MIT / Apache-2.0 |
| Rust | tracing | MIT |
| Rust | Polars | MIT |
| Rust | ndarray | MIT / Apache-2.0 |
| Rust | nalgebra | Apache-2.0 |
| Rust | Candle | MIT / Apache-2.0 |
| Rust | Rayon | MIT / Apache-2.0 |
| Rust | Plotters | MIT |
| Rust | egui_plot | MIT / Apache-2.0 |
| Rust | Bevy | MIT / Apache-2.0 |
| Rust | rodio | MIT / Apache-2.0 |
| Rust | rust_xlsxwriter (Excel files) | MIT / Apache-2.0 |
| Rust | printpdf | MIT |
| Rust | Bootstrap | MIT |

## Appendix E. The properties

The properties of each object, besides its name, its text and its size. An empty one leaves the choice to Claude Code.

| Object | PROPERTIES |
| --- | --- |
| Screen of a desktop application | **Title**, **Background color**, **Color theme**, **First screen**, **Sign-in required**, **Role allowed**, **When it opens**, **The user can resize it**, **Place at the opening**, **Maximized at the opening**, **Close button**, **Icon**, **Background image**, **Smallest width**, **Smallest height**, **Scroll bars when needed**, **When it closes**, **Ask before losing changes**, **Refresh every, in seconds**, **Write in the log**, **Remarks for the developer** |
| Link between screens | **How it opens**, **Close the first screen**, **The user can go back**, **Transition**, **Values to pass, one per line**, **Only when**, **Question before the action**, **Keyboard shortcut**, **Role allowed**, **Duration of the transition in milliseconds**, **Values to bring back, one per line**, **Load the second screen in advance**, **Message when it is refused**, **Write in the log**, **Remarks for the developer** |
| Every plug | **Font size**, **Bold**, **Alignment**, **Text color**, **Background color**, **When the window grows**, **Visible**, **Enabled**, **Tooltip**, **Tab order**, **Font**, **Italic**, **Border color**, **Border thickness**, **Rounded corners**, **Opacity in percent**, **Inner margin**, **Pointer**, **Visible only when**, **Enabled only when**, **Message when the value is refused**, **Keep the value for the next start**, **Name for screen readers**, **Identifier for the tests**, **Remarks for the developer** |
| Label | **Data shown**, **On several lines** |
| Button | **Question before the action**, **Keyboard shortcut**, **Started by Enter**, **Role allowed** |
| TextBox | **Data shown**, **Hint in the empty field**, **Required**, **Read only**, **Maximum length**, **Format to check** |
| PasswordBox | **Hint in the empty field**, **Required**, **Minimum length** |
| TextArea | **Data shown**, **Hint in the empty field**, **Required**, **Read only**, **Maximum length** |
| CheckBox | **Data shown**, **Checked at the start** |
| RadioButton | **Data shown**, **Checked at the start**, **Group** |
| ComboBox | **Data shown**, **Table**, **Items, one per line**, **Required**, **Other values allowed** |
| ListBox | **Table**, **Items, one per line**, **Several choices** |
| DataGrid | **Table**, **Columns, one per line**, **Sort by column**, **Filter**, **Read only**, **Several choices**, **Rows per page** |
| TreeView | **Table**, **Items, one per line**, **Several choices** |
| DatePicker | **Data shown**, **Required**, **First date**, **Last date** |
| Slider | **Data shown**, **Minimum**, **Maximum**, **Value at the start**, **Step size** |
| ProgressBar | **Data shown**, **Minimum**, **Maximum**, **Value at the start** |
| Image | **File**, **Size of the image**, **Description for screen readers** |
| Chart | **Table**, **Kind of chart**, **Horizontal axis**, **Vertical axis**, **Legend**, **Refresh every, in seconds** |
| TextViewer | **Data shown**, **Copy button** |
| Tabs | **Items, one per line** |
| FileViewer | **File extensions allowed** |
| Scheduler | **Repeat every, in seconds**, **Start with the program** |
| WebRequest | **Method**, **Address**, **Headers, one per line**, **Time limit in seconds** |
| AiModel | **Model**, **Instructions**, **Time limit in seconds** |
| AiChat | **Model**, **Instructions**, **Keep the conversation** |
| Finance | **Table**, **Read only**, **Currency**, **Decimals** |
| Science | **Table**, **Unit**, **Decimals**, **Horizontal axis**, **Vertical axis**, **Refresh every, in seconds** |
| Administration | **Table**, **Read only**, **Role allowed**, **Refresh every, in seconds** |
| Video and audio | **File**, **Start with the program**, **Repeat**, **Volume in percent** |
| Games | **File**, **Frames per second** |
| Menu | **Items, one per line** |
| FileDialog | **File extensions allowed**, **Several files** |
| Link | **Address**, **Open in a new tab** |
| NavBar | **Items, one per line** |
| Form | **Table**, **Question before the action** |
| FileUpload | **File extensions allowed**, **Several files**, **Maximum size in MB**, **Required** |
| Mobile | **Message when the permission is asked** |
| Request of a web API | **Sign-in required**, **Role allowed**, **Request body**, **Response**, **Success code**, **Requests per minute**, **Keep the answer, in seconds**, **Time limit in seconds**, **Format of the answer**, **Error answers**, **Query parameters, one per line**, **Maximum size in MB**, **Write in the log**, **Remarks for the developer** |
| Function | **When it runs**, **Repeat every, in seconds**, **In the background**, **Parameters, one per line**, **Result**, **Message when it fails**, **Time limit in seconds**, **Role allowed**, **Only one at a time**, **The user can stop it**, **Undo everything when it fails**, **Example of a call and its result**, **Write in the log**, **Remarks for the developer** |
| Every step | **Keep the result as**, **If it fails**, **Number of tries**, **Active**, **Only when**, **Wait before, in milliseconds**, **Message when it fails**, **Write in the log**, **Remarks for the developer** |
| Read value | **Required** |
| Set value | **Value** |
| Open screen | **Values to pass, one per line** |
| Read data | **Table**, **Condition**, **Sort by**, **Maximum number of rows** |
| Write data | **Table**, **What to write**, **Values to pass, one per line** |
| Delete data | **Table**, **Condition**, **Question before the action** |
| Condition | **Condition** |
| Loop | **For each**, **Number of times**, **Stop when** |
| Calculate | **Formula**, **Decimals** |
| Call API | **Method**, **Address**, **Headers, one per line**, **Request body**, **Time limit in seconds** |
| Ask model | **Question**, **Time limit in seconds** |
| Run agent | **Question**, **Time limit in seconds** |
| Check permission | **Role allowed** |
| Send email | **To**, **Subject**, **Question before the action** |
| Schedule task | **Repeat every, in seconds** |
| Compose email | **To**, **Subject** |
| Show message | **Message**, **Kind of message** |
| Link between steps | **Followed when**, **Condition**, **Priority**, **Wait in milliseconds**, **Values to pass, one per line**, **Active**, **Remarks for the developer** |
| File | **Back up**, **Copies to keep**, **Separator**, **Read only**, **Create the tables**, **First rows to add**, **Text encoding**, **Encrypted file**, **Write in the log**, **Remarks for the developer** |
| Database server | **Port**, **Schema**, **User name**, **Environment variable of the password**, **Encrypted connection**, **Maximum number of connections**, **Time limit in seconds**, **Read only**, **Create the tables**, **First rows to add**, **Text encoding**, **Encrypted file**, **Write in the log**, **Remarks for the developer** |
