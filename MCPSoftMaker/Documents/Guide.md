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
| Workspace | CODE AGENT | Has the program written |
| Workspace | RUN | Starts, tests and finalizes the program |

A page that is working keeps its place: MCPSoftMaker asks you to stop the work, or to wait, before it opens another page.

## 2. The workspace

| Area | Purpose |
| --- | --- |
| List on the left | The projects, filtered by group |
| Black bar | The tabs |
| Header | Number, group, name, framework and folder, then OPEN EDITOR, SOURCE FOLDER, SYNCHRONIZE and LOCK |
| EASY, SIMPLE, EXPERT | The view: a guided one for a beginner, only what a small program needs, or everything. At the top right |
| EASY ASSISTANCE | Opens the assistant of the page: one question at a time, with examples and the help of an AI (EASY view only) |
| Language list | The language of the interface, at the top right |
| PROJECT | The tree of the whole project. A click opens the object in the right tab |
| PALETTE | What you can drag onto the drawing area. The list at the top chooses a field. Pull its right edge to make it wider and read the long names. Each field has at least eight plugs or steps |
| List above the drawing | Chooses a screen in DESIGN, a link in LINKS or a function in FUNCTIONS. DELETE SCREEN, DELETE LINK or DELETE FUNCTION, beside it, removes the chosen one |
| Show the links | Shows or hides the lines between the plugs in DESIGN |
| PROPERTIES | The settings of the chosen object. A value is saved when you leave the field or press Enter. The list above them chooses a plug of the screen, and ACTIONS does the common work |
| List above the properties | The objects of the open page: the plugs of the screen, the objects of the link, the steps of the function, the data or the models. The properties and the actions follow your choice. It is in DESIGN, LINKS, FUNCTIONS, DATA and MODELS |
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
| Add a whole field | ADD READY-MADE SCREENS: the screens, their links and their functions. Each of the twelve fields has at least ten sets. |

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
| Screen | **Title**, **Color theme**, **First screen**, **Sign-in required** | **DUPLICATE**, **ADD A SCREEN OPENED BY THIS ONE**, **WRITE THIS SCREEN WITH AI** |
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

### Colors

The **COLORS** button of DESIGN changes the colors of the screens and the web pages, in SIMPLE and in EXPERT:

- Choose a theme: Light, Night, Ocean, Forest, Sunset, Rose, Violet, Sand, Slate or High contrast.
- Or choose the color of the background, of the texts and of the buttons yourself. **On every screen** changes the whole program at once.
- A plug has its own **Text color** and **Background color** in its properties. **USE THESE COLORS EVERYWHERE** gives them to the others of its kind.

![DESIGN](images/colors.png)

*DESIGN with the Ocean colors.*

A text without a color of its own stays readable: MCPSoftMaker chooses a dark or a light one for its background. The preview and the program that MCPSoftMaker writes use the same colors.

## 5. LINKS

![LINKS](images/links.png)

*LINKS: the map of the screens.*

Each box is a screen, with its number of plugs. A link means "opens". It has a label and, in **Opened by**, the plug that does it. A map with one column for each number of clicks is easy to read.

## 6. FUNCTIONS

![FUNCTIONS](images/functions.png)

*FUNCTIONS: the steps of Checkout.*

A function begins with an **Event** and continues along its links. Each step has a **kind**, an **object** of the project and a **detail**. The field **Objects of the project** of the palette holds your screens, plugs, data, models and agents.

A **Condition** has two links, named "yes" and "no". A **Loop** repeats the steps that follow. **Instruction** accepts any sentence. **WRITE WITH AI** prepares the request for the function on the screen. All the steps are in appendix C.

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
| Questions and answers | A model that finds the closest answer in your file | A CSV file with a question and an answer |
| Number prediction | A model that estimates a number, such as a price | A CSV file with columns of values |
| Text groups | A model that puts similar texts together | Texts, without any label |
| Combined model | One model made of several others | At least one model of the project |

| Size of a generator | Values | Time |
| --- | --- | --- |
| Small | About 100,000 | Quick to try |
| Medium | About 360,000 | 10 minutes or more |
| Large | About 1.3 million | An hour or more |

The training runs on your computer. It shows the error on texts kept aside, and STOP keeps the best result. The model becomes a C# class without any package.

A text generator imitates: it knows no facts and does not answer questions. For that, choose **Questions and answers**, a micro model or a large model. MCPSoftMaker does not create multimodal models: it uses those of Ollama.

- **Micro models**: a list gives 24 small models of Microsoft, Google, Meta, IBM and others, which an ordinary computer runs with Ollama. **OPEN ITS PAGE** and **OPEN IT IN OLLAMA** open their links. A role and a few examples make a specialist of it.
- **TRAIN AGAIN OR CHANGE**: a model learns new data and keeps what it knows. The result compares the two versions on the same data.
- **CARD**: each model has its labels, its versions, its measured quality and how to use it.
- **PLUG IT IN A SCREEN** and **TOOL OF THE AGENTS**: the model becomes a plug with its own screen, or a tool that the agents of the program call.
- **Combined model**: put the models in a drawing area and link their boxes. The answer of one goes to the next, a word on a link chooses the way, and **VOTE** keeps the most frequent answer. The result is one model.

![MODELS](images/combine.png)

*MODELS: several models combined into one.*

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

## 11. CODE AGENT

![CODE AGENT](images/claude-code.png)

*CODE AGENT.*

| Button | What it does |
| --- | --- |
| GENERATE | Runs Claude Code in the folder of the project, with the design and your request |
| STOP | Ends it. The files already written are kept |
| WHOLE DESIGN | Prepares a request for the whole program |
| LEAVE FOR THE AGENT | Keeps the request for a session, which takes it with `/softmaker work` |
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

### Choose the agent

The list **Agent that writes the code**, on the left of every page, chooses the agent. You can change it at any moment: the design and the code stay, and the next agent goes on from them.

Each agent is a program of its maker, with its own account, price and limits. When it is not installed, the CODE AGENT page shows how to install it:

| Agent | Maker | Installation |
| --- | --- | --- |
| [Claude Code](https://claude.com/product/claude-code) | Anthropic | Windows: `irm https://claude.ai/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://claude.ai/install.sh \| bash` |
| [Codex (ChatGPT)](https://developers.openai.com/codex/cli) | OpenAI | `npm install -g @openai/codex` |
| [Mistral Vibe](https://docs.mistral.ai/mistral-vibe/introduction) | Mistral AI | `uv tool install mistral-vibe` |
| [GitHub Copilot](https://github.com/features/copilot/cli) | GitHub | `npm install -g @github/copilot` |
| [Cursor](https://cursor.com/cli) | Anysphere | Windows: `irm 'https://cursor.com/install?win32=true' \| iex`; Linux, macOS: `curl https://cursor.com/install -fsS \| bash` |
| [Antigravity (Gemini)](https://antigravity.google) | Google | Linux, macOS: `curl -fsSL https://antigravity.google/cli/install.sh \| bash`; Windows: See its website |
| [Gemini CLI](https://github.com/google-gemini/gemini-cli) | Google | `npm install -g @google/gemini-cli` |
| [Qwen Code](https://github.com/QwenLM/qwen-code) | Alibaba | `npm install -g @qwen-code/qwen-code` |
| [Grok Build](https://x.ai/cli) | xAI | Windows: `irm https://x.ai/cli/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://x.ai/cli/install.sh \| bash` |
| [OpenCode](https://opencode.ai) | Anomaly | `npm install -g opencode-ai` |
| [Aider](https://aider.chat) | Aider | `python -m pip install aider-install; aider-install` |
| [Goose](https://goose-docs.ai) | Agentic AI Foundation | Linux, macOS: `curl -fsSL https://github.com/aaif-goose/goose/releases/download/stable/download_cli.sh \| bash`; Windows: See its website |
| [Cline](https://cline.bot) | Cline | `npm install -g cline` |
| [Kilo Code](https://kilo.ai) | Kilo | `npm install -g @kilocode/cli` |
| [Kimi Code](https://www.kimi.com/code) | Moonshot AI | See its website |
| [Factory Droid](https://factory.ai) | Factory | `npm install -g droid` |
| [Crush](https://github.com/charmbracelet/crush) | Charm | `npm install -g @charmland/crush` |
| [Kiro](https://kiro.dev/cli) | Amazon | Linux, macOS: `curl -fsSL https://cli.kiro.dev/install \| bash`; Windows: See its website |
| [Auggie](https://www.augmentcode.com) | Augment Code | `npm install -g @augmentcode/auggie` |
| [Continue](https://www.continue.dev) | Continue | `npm install -g @continuedev/cli` |
| [OpenHands](https://openhands.dev) | OpenHands | `uv tool install openhands` |
| [Junie](https://www.jetbrains.com/junie) | JetBrains | Linux, macOS: `curl -fsSL https://junie.jetbrains.com/install.sh \| bash`; Windows: See its website |

**Another agent** starts your own command: `{file}` is replaced by the file of the request, and `{prompt}` by a sentence that points to it.

ChatGPT, Le Chat, Claude, Gemini, Copilot, DeepSeek, Grok, Perplexity, Qwen and Kimi can also be used as web pages. They cannot read your folder: MCPSoftMaker copies the request and the design, you paste them in the page, then you put the files of the answer in the source folder.

Some agents can only work when they may run any command without asking. MCPSoftMaker does not start them until you tick the box that allows it. Do so only in a project that you can get back with Git.

Only Claude Code has been tried with MCPSoftMaker. The other agents are started as the documentation of their makers said in December 2026, and may change.

An agent that accepts MCP servers can also use the tools of MCPSoftMaker: give it the command `MCPSoftMaker --mcp`, with the whole path of the program.

### Without Claude Code

For a C# project, **RUN** writes the program from the design before it starts it, and **WRITE THE PROGRAM** does it at any moment. No AI and no account are needed. This works with Avalonia (computer and mobile), WPF, Windows Forms, Razor Pages, MVC, Blazor Server, Minimal API, Controllers and FastEndpoints, and with SQLite, JSON and CSV.

| Folder | Content |
| --- | --- |
| `src/<Name>/Designed` | What MCPSoftMaker writes: tables, screens, links, functions, routes. It is written again after each change of the design. A file that you change here is kept as you leave it |
| `src/<Name>/Custom` | What is yours: who may sign in, special plugs, special steps. It is written once, then never changed |
| `tests/<Name>.Tests/DesignTests.cs` | The tests of the design |

The list under the buttons says what is left to complete, with the file. A condition or a calculation must be a formula, such as `Stock > 0` or `Price * Quantity`: a sentence is asked to the user. Everything that needs a sign-in or a role stays closed until you have written who has the right in `AppRights.cs`. For the other languages, for .NET MAUI and Blazor WebAssembly, and for XML files and database servers, use Claude Code or your editor.

**Python too.** The same works with Tkinter, Flask, Bottle and FastAPI (pages or routes), with the Python of the computer (3.10 or later). The folders are then `app/designed` and `app/custom`, and the tests are in `tests/test_designed.py`.

The program follows these properties too: **First rows to add**, **Value at the start**, **Started by Enter** and **Keyboard shortcut**.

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

### The same program in another language

The first list of **RUN** holds every framework that makes the same type of program, the one of the project first. For a C# window, choose for example **Python - Tkinter**, then click **RUN**: the program is written, built and started in `versions/<framework>`. The design and the data are the same, and the first program is not changed.

![RUN](images/run-language.png)

*RUN: the same design, ready to start in Python.*

MCPSoftMaker writes the whole program in C# and in Python, with the frameworks listed in chapter 11. For the others, it writes the first files, and **WRITE WITH AI** prepares the request. **FINALIZE** works on the language of the project only.

### Give the program to other people: PACKAGE

**PACKAGE**, at the right of **STOP**, makes installers. They have the same pages as the installer of MCPSoftMaker, in eleven languages: install, repair and uninstall.

![PACKAGE](images/package.png)

*PACKAGE: the systems, the texts of the installer and the signature.*

1. Choose **WINDOWS**, **LINUX**, **MACOS** or all of them.
2. Check the name, the version, the publisher, the notice to accept and the icon.
3. Choose a signature if you have a certificate, then click **CREATE**. The tests do not run, unless you tick **Run the tests of the program first**. No console window appears during the installation, nor when the program starts.

| Program | Systems | What its user needs |
| --- | --- | --- |
| C# | Windows, Linux, macOS (WPF and Windows Forms: Windows only) | Nothing |
| Python | Windows, Linux, macOS | Python 3.10 or later, and Internet at the first start for its packages |
| Rust | The system of your computer | Nothing |
| Other languages, phones | None | Choose C# or Python in RUN: the design is the same |

The installers and their `SHA256SUMS` are in `dist/installers` of the project, or in the folder that you choose. Your data, your `.env` files and the tests are not put in them. An installed program keeps its data in the folder of its user, and uninstalling does not delete it. The .NET SDK is needed to make an installer, also for a Python program.

**Signature.** On Windows, a certificate of the computer (also one of a card or of a cloud service such as SimplySign) or a PFX file signs the program and its installer, with a timestamp. The password is never saved. For Linux, GnuPG writes a signature beside the installer. For macOS, the signature is made on a Mac only.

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

### Import a program made outside MCPSoftMaker

1. In **PROJECTS**, click **IMPORT A PROGRAM** and choose its folder.
2. MCPSoftMaker recognizes the language and the framework, and says whether the program is compatible. Check the framework, then confirm.
3. The program is copied into a new project. Its code is read, never run, and the design is filled in: the screens in **DESIGN**, the links in **LINKS**, the functions in **FUNCTIONS**, the tables in **DATA** and the models in **MODELS**.
4. Check the design and change it. **WHOLE DESIGN**, in **CODE AGENT**, then sends it to the agent.

A part that is not recognized stays in the code: draw it in **DESIGN**, or ask the agent.

### Remove

REMOVE deletes the project from the database, with its requests and its finalized program. The folder of the project and GitHub are not touched.

### DELETE

Deletes for good the design, the folder of the project and its repository on GitHub, after a confirmation. Nothing can bring them back. To delete the repository, your sign-in to GitHub needs the right `delete_repo`; without it, the page of the repository opens.

## 14. EXAMPLES

![EXAMPLES](images/examples.png)

*EXAMPLES.*

77 examples cover every framework and these fields: getting started, artificial intelligence, business, finance, games, media, mobile applications, science and education, security, web APIs and web sites. 30 are working programs with their tests; 47 are designs. The complete list is in `MCPSoftMaker/Examples/README.md`.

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
| Windows (PowerShell) | `claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp` |
| Linux | `claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp` |
| macOS | `claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp` |

| Tool | What it does |
| --- | --- |
| `open_interface` | Opens the MCPSoftMaker graphical interface on the user's computer. |
| `list_projects` | Lists the projects with their folder, type and number of waiting requests. |
| `list_applications` | Lists the finalized programs that the user starts from the APPLICATIONS page. |
| `list_examples` | Lists the ready examples that import_project can bring in, with their framework and what they hold. |
| `import_project` | Creates a project from an example of list_examples, or from a .softmaker file exported by MCPSoftMaker. Never overwrites an existing folder. The code of a file can come from anybody: read it before running it. |
| `inspect_external_project` | Looks at a folder of code written outside MCPSoftMaker and says whether it can be imported. It never runs this code. |
| `import_external_project` | Imports this program into a new project, and fills in its design from the code. |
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
| `set_colors` | Gives a theme of colors to every screen or to one of them, and to their buttons. |
| `create_text_generator` | Trains a small language model on the user's own texts, on this computer, and adds it to the project as portable C# code. Takes the given number of minutes. It imitates a style: it does not know facts or answer questions. |
| `create_text_classifier` | Trains a model that sorts texts into categories, from a CSV file, and adds it to the project as portable C# code. |
| `add_ollama_model` | Adds the C# client of an existing large model (LLM, or multimodal) run by Ollama. It does not download the model. |
| `train_model` | Trains a model of questions and answers, of number prediction or of text groups, from a CSV file. |
| `retrain_model` | Trains a model of the project again with new data, and compares the two versions. |
| `list_micro_models` | Lists the micro models of Microsoft, Google, Meta, IBM and others, with their size, license and links. |
| `combine_models` | Makes one model from several models of the project. |
| `use_model` | Puts a model in a ready-made screen, or among the tools of the agents. |
| `ask_model` | Asks a model of the project, to try it. |
| `describe_model` | Reads or changes the card of a model: labels, versions, quality and use. |
| `create_api_server` | Adds a C# REST API server to the project, with one route for each of its AI models, or updates these routes. |
| `quick_create` | Makes at once the tables, the screens or the routes, the links and the functions of a program, from what it manages. |
| `write_program` | Writes the source code of a C# or Python program from its design, without any model, and returns what is left to complete. |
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
| Installed program and examples | `%LOCALAPPDATA%\Programs\MCPSoftMaker Demo` on Windows, `~/.local/opt/mcpsoftmaker-demo` on Linux, `~/Applications/MCPSoftMaker Demo.app` on macOS |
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

### Devices: USB, serial port and MQTT

The **IoT** plugs connect a program to a board or an instrument: Arduino, ESP32, GPS receiver, scale. **SerialConnection** chooses the port and its speed, and **SerialMonitor** shows the lines that arrive: each one can start a function. **SensorGauge** shows a value, **DeviceSwitch** sends an order and **DeviceTable** lists the objects.

- **Read sensor value** takes a number by its name: `temp` in the line `temp=21.5;hum=48`.
- The port **Simulator** is a device that does not exist. It sends a temperature, a humidity, a light and a GPS position, to try the program without the hardware.
- **Send over MQTT** and **Read from MQTT** talk to connected objects through a server: `mqtt://` or, encrypted, `mqtts://`. The password stays in an environment variable.
- A phone gives no serial port to its applications: use MQTT there. MCPSoftMaker writes these parts in C# and Python; in another language, the agent writes them.

![SensorStation](images/devices.png)

*DESIGN: SensorStation.*

### Maps and GPS positions

**MapView** shows the points of a table on a map that the user moves and enlarges. Give it the fields of the latitude, the longitude and the name. **GpsInput** checks a typed position, **Read GPS position** reads a receiver, **Distance between points** gives the kilometers and **Show on map** marks a place.

- The background comes from OpenStreetMap and needs the Internet. **Address of another background** takes the address of another map server, with `{z}`, `{x}` and `{y}`. With **None**, the points are drawn alone.
- Keep the words “© OpenStreetMap contributors” on the map, and read the conditions of use of its server before you give your program to many people.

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

- The design is read from the code when a program is imported. Later changes made in the code do not appear in the interface.
- A GitHub repository must be created on GitHub first.
- The programs that MCPSoftMaker writes by itself have been built and tried with the C# frameworks listed in chapter 11. The mobile version has been tried on a computer only.
- MCPSoftMaker is built, installed and tested on Windows, Linux (Ubuntu) and macOS by GitHub Actions. On macOS, every test runs except the one that checks the layout is the same in every language, which depends on the text measurement of the system. On Linux and macOS, nobody has used its window by hand yet. Another Unix system, such as FreeBSD, needs a version of .NET 11 for it, and has not been tried.
- On Linux and macOS, **STOP** ends a finalized program with a window at once, without asking to save.
- The 30 working examples have been built, and their tests pass. The 47 designs have been imported; the programs that Claude Code writes from them have not been tested.
- RUN and FINALIZE have been tested with C#, Python and Rust projects. The commands for Node.js and Java are the ones of their README, but have not been tried from RUN.
- The Kivy window and the Android Java project have not been run. No application has been installed on a phone. .NET MAUI for computers has been started on Windows, not on a Mac.
- The Dockerfiles and the GitHub Actions workflows have not been run.
- The agents have been tested with simulated Claude and Ollama servers.
- The English interface and the English documents are the reference: the translations were written by Claude and have not been checked by native speakers.
- The Python programs that MCPSoftMaker writes have been tried on Windows, with Python 3.13.
- The serial port has been tried with a simulated device, and MQTT with a test server: no real board and no GPS receiver have been connected.
- The installers of PACKAGE have been made on Windows for the three systems. Those of Windows have been tried: install and uninstall. Those of Linux and macOS have not been started, those of Rust programs have not been made, and the signature of Apple has not been tried.
- Only Claude Code has been tried with MCPSoftMaker. The other agents are started as the documentation of their makers said in December 2026, and may change.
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
| Display | **Label**, **ProgressBar**, **Image**, **TextViewer**, **Heading** (Title of a page or of a part of it), **Badge** (Short word that shows a state), **Avatar** (Small picture of a person or of a company), **Note** (Advice or explanation that the user only reads) |
| Action | **Button**, **FileDialog**, **AddButton** (Starts the function that adds something), **SaveButton** (Starts the function that saves the form), **DeleteButton** (Starts the function that removes the chosen row), **SearchButton** (Starts the function that finds rows), **RefreshButton** (Reads the data again), **PrintButton** (Starts the function that prints), **ExportButton** (Starts the function that writes a file) |
| Input | **TextBox**, **PasswordBox**, **TextArea**, **CheckBox**, **RadioButton**, **ComboBox**, **DatePicker**, **Slider** |
| Data | **ListBox**, **DataGrid**, **TreeView**, **Chart**, **FileViewer**, **SummaryTable** (Short table with the totals), **RecentList** (The last rows of a table), **FavoriteList** (The rows that the user has chosen to keep) |
| Structure | **Panel**, **Tabs**, **Menu**, **StatusBar**, **CardPanel** (Frame around things that go together), **GroupBox** (Fields of the same subject, with their title), **Sidebar** (Area at the side of the screen), **Header** (Area at the top of the screen), **Toolbar** (Area for the buttons that are used most), **DetailPane** (Area that shows the chosen row) |
| Service | **Scheduler**, **WebRequest**, **ServiceSwitch** (Turns a service of the program on or off), **ConnectionState** (Tells whether the service answers), **ServerAddress** (Address of the service, typed by the user), **SyncButton** (Asks the service for the last data), **ServiceLog** (What the service has answered), **ServiceTable** (Services that the program uses, from a table) |
| AI | **AiModel**, **AiChat**, **PromptBox** (Question or order for the AI), **AnswerBox** (Answer of the AI), **AskButton** (Sends the question to the AI), **ModelPicker** (Model that answers), **AnswerHistory** (Questions and answers of before), **CreativitySlider** (How free the answers may be) |
| Finance | **PortfolioTable** (Positions with their cost, value and gain), **BudgetTable** (Budget for each month, with the difference), **LedgerTable** (Accounting entries: the debits always equal the credits), **LoanCalculator** (Payments of a loan and its schedule), **CurrencyConverter** (Amount converted at the rate of a given date), **AmountInput** (Amount of money, checked while typing), **TransactionTable** (Payments that came in and went out), **ExpenseTable** (Expenses with their date and their kind) |
| Science | **FunctionPlot** (Curves of one or more functions, with zoom and the value under the pointer), **ScatterPlot** (Measured points, with error bars and a fitted curve), **Histogram** (Distribution of a series, with the number of classes), **Heatmap** (Table of values shown as colors, with a scale), **SurfacePlot** (Surface in three dimensions that turns with the pointer), **SpectrumPlot** (Amplitude for each frequency of a signal), **FormulaEditor** (Formula written by the user, checked while typing. It is parsed, never run as code), **MatrixGrid** (Matrix that the user fills in), **UnitConverter** (Value with its unit, converted exactly), **StatisticsPanel** (Summary of a series: count, mean, median, deviation, quartiles), **SimulationView** (Drawing of a model that changes with time: start, pause, step and speed), **SensorInput** (Measurements read from an instrument, with their time and unit), **MoleculeViewer** (Molecule in three dimensions, read from a MOL or PDB file) |
| Administration | **LoginForm** (Name and password, with the errors and the sign-in in progress), **UserTable** (Users of the program: search, add, disable), **RoleMatrix** (Permissions of each role), **AuditLog** (Who did what and when. It is only read, never changed), **CalendarView** (Calendar with events: day, week or month), **ApprovalList** (Requests to approve or refuse, with a comment), **DocumentList** (Documents with their versions and search), **InvoiceEditor** (Invoice or quote: lines, taxes and total), **EmployeeTable** (Employees and their records), **StockTable** (Stock with an alert under the minimum), **SignatureBox** (Signature drawn with the pointer or the finger), **KpiTile** (One important figure with its change), **PrintPreview** (Pages as they will be printed or saved as PDF), **SettingsForm** (Settings of the program, checked before they are saved) |
| Video and audio | **VideoPlayer** (Video with play, pause, frame by frame and time), **Timeline** (Video and audio tracks: move, cut and trim the clips, with the play head), **MediaBin** (Imported files with a thumbnail and a duration, to drag onto the timeline), **WaveformView** (Shape of a sound, to choose a part of it), **AudioMixer** (Level, balance, mute and solo for each track), **Equalizer** (Level of each band of frequencies), **LevelMeter** (Level of the sound, with a sign when it is too loud), **EffectsPanel** (Effects for the chosen clip and their settings), **TransitionsPanel** (Transitions between two clips), **ColorPanel** (Colors of the image, with a before and after view), **SubtitleEditor** (Subtitles, read and saved as SRT or VTT), **RecorderPanel** (Records a source that the user has chosen and sees), **ExportPanel** (Writes the result, with its progress and a way to stop) |
| Games | **GameCanvas** (Area where the game is drawn, with a fixed time step), **SpriteView** (Image that moves, with its animations and its limits), **TileMap** (Map made of tiles, with the ones that stop the player), **Hud** (Information drawn over the game), **HealthBar** (Health or energy of a character), **Inventory** (Objects of the player: use, move, drop), **Minimap** (Small map with the place of the player), **DialogueBox** (Speech of a character and the answers of the player), **VirtualJoystick** (Joystick on a touch screen), **GameMenu** (First menu and pause menu), **LevelSelector** (Levels, with the ones that are still locked), **ScoreBoard** (Best scores) |
| Mathematics | **NumberInput** (Number typed by the user, checked while typing), **ResultBox** (Result of a calculation, which is only read), **EquationEditor** (Equation written by the user and shown as in a book), **GeometryCanvas** (Points, lines, circles and angles that the user moves), **VectorGrid** (Vectors that the user fills in), **GraphCanvas** (Graph of points and lines between them, with the shortest way), **PercentInput** (Percentage, checked while typing), **NumberSeries** (Numbers of a series, one per line) |
| Physics | **QuantityInput** (Physical quantity: a number with its unit in the hint), **CircuitEditor** (Electric circuit: parts, wires, voltage and current), **OscilloscopeView** (Signal drawn against time, with its period and its amplitude), **TrajectoryView** (Path of a moving body, with its speed and its forces), **OpticsBench** (Rays of light through lenses and mirrors), **InstrumentDial** (Dial of an instrument, with its limits and an alert), **MeasurementTable** (Measured values with their time), **QuantitySlider** (Quantity to change with the mouse, between two limits) |
| Biology | **SequenceEditor** (DNA, RNA or protein sequence typed or pasted by the user), **SequenceAlignment** (Aligned sequences, with their differences in color), **SpeciesTree** (Tree of the relationship between species or sequences), **MicroscopeView** (Microscope image with its scale, to measure and count the cells), **PlateGrid** (Plate of wells, with the sample and the value of each one), **PopulationPlot** (Growth of one or more populations against time), **SampleTable** (Samples with their date and their origin), **SpeciesPicker** (Species to choose in a table) |
| Communication | **ConversationList** (Conversations of the user, the last one first), **MessageList** (Messages of a conversation, in the order of time), **MessageBox** (Message that the user writes, on several lines), **ContactPicker** (Person to choose among the contacts), **CallPanel** (Voice or video call, with its duration), **PresenceLight** (Tells who is online, busy or away), **SubjectBox** (Subject of the message), **AttachmentList** (Files that go with the message) |
| IoT | **SensorGauge** (Level of a sensor between its minimum and its maximum), **DeviceSwitch** (Turns a lamp, a motor or a relay of the device on or off), **DeviceTable** (Connected objects, from a table), **SerialConnection** (Chooses the serial or USB port of a device and connects it: Arduino, ESP32, GPS receiver, instrument), **SerialMonitor** (Lines that the device sends. Each one can start a function), **DevicePicker** (Device to choose among the known ones), **CommandBox** (Order to send to the device), **ThresholdSlider** (Limit from which an alert starts), **BatteryLevel** (Charge that is left in the device), **AlarmLight** (Tells whether a limit is passed) |
| Maps | **MapView** (Map with the GPS points of a table. The user moves it, enlarges it, chooses a point or marks a place), **GpsInput** (GPS position typed by the user: latitude and longitude, checked), **PlacePicker** (Place to choose among the saved ones), **PlaceList** (Saved places, from a table), **RouteTable** (Steps of a journey, with their distance), **AddressInput** (Postal address typed by the user), **DistanceBox** (Distance in kilometers), **RadiusSlider** (How far around a place to search) |

### Of a mobile application, in addition

| Field | Plugs |
| --- | --- |
| Mobile | **AppBar** (Bar at the top: back, title and actions), **BottomTabs** (Main screens, at the bottom), **Drawer** (Menu that slides from the side), **FloatingButton** (Main action of the screen), **SwipeList** (List to pull down for a refresh, with actions when an item slides), **CameraView** (Camera. The permission is asked when it is first used), **BarcodeScanner** (Reads a QR code or a bar code), **MotionSensor** (Movement and direction of the phone), **Notification** (Notification, also when the application is closed), **BiometricLogin** (Sign-in with the finger or the face, through the system), **ShareButton** (Sends a text or a file to another application) |

### Of a web API

| Field | Plugs |
| --- | --- |
| Endpoint | **GET**, **POST**, **PUT**, **PATCH**, **DELETE**, **HEAD**, **SEARCH**, **OPTIONS** |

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
| Science | Compute average | Mean of values: (First + Second) / 2 |
| Administration | Check permission | Stops when the user does not have the right |
| Administration | Approve or refuse | Records the decision and who made it |
| Administration | Write audit log | Records who did what and when |
| Administration | Create PDF | Writes a document to print or to send |
| Administration | Send email | Sends a message after the user has confirmed it |
| Administration | Schedule task | Runs the next steps later or regularly |
| Administration | Back up data | Copies the data and checks the copy |
| Administration | Create task | Adds a task to a table, with its date |
| Finance | Calculate loan | Payments and schedule of a loan |
| Finance | Convert currency | Uses the rate of a given date |
| Finance | Value portfolio | Value, gain and risk of the positions |
| Finance | Post entry | Records an accounting entry: debits equal credits |
| Finance | Compute tax | Tax on an amount: Amount * Rate / 100 |
| Finance | Compute discount | Price after a discount: Price * (1 - Discount / 100) |
| Finance | Record payment | Adds a payment to a table |
| Finance | Find invoices | Finds the invoices that suit a condition |
| Video and audio | Import media | Reads a video, a sound or an image, and its properties |
| Video and audio | Cut clip | Keeps a part of a clip, without changing the original file |
| Video and audio | Join clips | Puts clips one after another, with a transition |
| Video and audio | Apply effect | Changes the image or the sound of a clip |
| Video and audio | Mix audio | Combines sounds with their levels |
| Video and audio | Add subtitles | Adds texts with their times |
| Video and audio | Export media | Writes the final file, with its progress |
| Video and audio | Add to playlist | Adds a file to the table of the playlist |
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
| Mobile | Load from server | Reads the last data of a web service |
| Mobile | Save on the phone | Keeps the values, also without a network |
| Mobile | Show alert | Informs the user over the screen |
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
| Mathematics | Evaluate formula | Computes the formula that the user has typed in the step before |
| Mathematics | Derive or integrate | Slope of a function, or the area under its curve |
| Mathematics | Compute matrices | Product, inverse and determinant, after a check of the sizes |
| Mathematics | Find shortest way | Nearest path between two points of a graph |
| Mathematics | Draw random numbers | Numbers drawn between two limits, for a trial or a game |
| Mathematics | Compute percentage | Part of a whole: Part / Total * 100 |
| Mathematics | Round number | Fewer digits: round(Price, 2) |
| Mathematics | Compare numbers | The largest or the smallest: max(First, Second) |
| Physics | Compute motion | Next place and speed of a body from its forces |
| Physics | Compute circuit | Voltage and current in each part of a circuit |
| Physics | Trace light | Way of the light through lenses and mirrors |
| Physics | Compute wave | Height of a wave at each place and time |
| Physics | Compute force | Mass multiplied by acceleration: Mass * 9.81 |
| Physics | Compute energy | Energy of a moving body: 0.5 * Mass * Speed ^ 2 |
| Physics | Compute pressure | Force on a surface: Force / Area |
| Physics | Convert temperature | Celsius to Fahrenheit: Celsius * 9 / 5 + 32 |
| Biology | Read sequence | Reads a DNA, RNA or protein sequence, such as a FASTA file |
| Biology | Align sequences | Finds what two sequences have in common |
| Biology | Translate sequence | Turns DNA into RNA and into a protein |
| Biology | Count cells | Counts and measures the cells of an image |
| Biology | Compute growth | Next size of a population from its growth and its limit |
| Biology | Record observation | Keeps what was seen, with its date, in a table |
| Biology | Find sample | Finds the samples that suit a condition |
| Biology | Compute concentration | Quantity in a volume: Mass / Volume |
| Communication | Send message | Sends a message to a person or a group, on an encrypted connection |
| Communication | Receive messages | Reads the new messages of a conversation |
| Communication | Start call | Calls a person, after the user has allowed the microphone and the camera |
| Communication | Send file | Sends a file that the user has chosen, with its progress |
| Communication | Add contact | Adds a person to the table of the contacts |
| Communication | Find contact | Finds a person in the table of the contacts |
| Communication | Delete message | Removes the chosen message |
| Communication | Invite by email | Opens the mail program with an invitation |
| IoT | List serial ports | Names of the serial and USB ports of the computer, one per line |
| IoT | Open serial port | Connects a device: Arduino, ESP32, GPS receiver, scale, instrument |
| IoT | Close serial port | Disconnects the device |
| IoT | Send over serial | Sends a line to the device, such as LED ON |
| IoT | Read serial line | The line that has arrived, or the next one |
| IoT | Read sensor value | Takes a number in what the device has sent, such as temp=21.5 |
| IoT | Send over MQTT | Sends a message to connected objects through an MQTT server |
| IoT | Read from MQTT | Waits for the next message of a connected object |
| IoT | Record measurement | Keeps the value of a sensor in a table |
| IoT | Read last measurements | Reads the values that were kept |
| IoT | Convert measurement | Raw value to a unit: Raw * 3.3 / 4095 |
| IoT | Call device | Asks a device that has a web address |
| IoT | Switch device | Turns a device on or off through an MQTT server |
| Maps | Read GPS position | Latitude and longitude from a GPS receiver, a line or a typed position |
| Maps | Distance between points | Kilometers between two GPS positions, along the surface of the Earth |
| Maps | Show on map | Marks a position on a map and shows it |
| Maps | Save place | Keeps a position with its name in a table |
| Maps | Find places | Reads the saved places that suit a condition |
| Maps | Delete place | Removes the chosen place |
| Maps | Compute travel time | Hours of a journey: Distance / Speed |
| Maps | Convert distance | Kilometers to miles: Kilometers * 0.621371 |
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
| C# | System.IO.Ports (serial and USB) | MIT |
| C# | System.Device.Gpio (.NET IoT) | MIT |
| C# | MQTTnet | MIT |
| C# | Mapsui | MIT |
| C# | Leaflet | BSD-2-Clause |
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
| Python | pySerial (serial and USB) | BSD-3-Clause |
| Python | Eclipse Paho MQTT | EPL-2.0 / BSD-3-Clause |
| Python | gpiozero (Raspberry Pi) | BSD-3-Clause |
| Python | Folium | MIT |
| Python | GeoPy | MIT |
| Python | Leaflet | BSD-2-Clause |
| TypeScript | Prisma ORM | Apache-2.0 |
| TypeScript | Bootstrap | MIT |
| TypeScript | Plotly.js | MIT |
| TypeScript | Three.js | MIT |
| TypeScript | Phaser | MIT |
| TypeScript | PDFKit | MIT |
| TypeScript | SerialPort (serial and USB) | MIT |
| TypeScript | MQTT.js | MIT |
| TypeScript | Johnny-Five (robots) | MIT |
| TypeScript | Leaflet | BSD-2-Clause |
| TypeScript | MapLibre GL JS | BSD-3-Clause |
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
| Java | jSerialComm (serial and USB) | Apache-2.0 / LGPL-3.0 |
| Java | Eclipse Paho MQTT | EPL-2.0 / BSD-3-Clause |
| Java | JXMapViewer2 | LGPL-2.1 |
| Java | Leaflet | BSD-2-Clause |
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
| Rust | serialport (serial and USB) | MPL-2.0 |
| Rust | rumqttc (MQTT) | Apache-2.0 |
| Rust | Walkers | MIT |
| Rust | Leaflet | BSD-2-Clause |

## Appendix E. The properties

The properties of each object, besides its name, its text and its size. An empty one leaves the choice to Claude Code.

| Object | PROPERTIES |
| --- | --- |
| Screen of a desktop application | **Title**, **Background color**, **Color theme**, **First screen**, **Sign-in required**, **Role allowed**, **When it opens**, **The user can resize it**, **Place at the opening**, **Maximized at the opening**, **Close button**, **Icon**, **Background image**, **Smallest width**, **Smallest height**, **Scroll bars when needed**, **When it closes**, **Ask before losing changes**, **Refresh every, in seconds**, **Write in the log**, **Remarks for the developer** |
| Link between screens | **How it opens**, **Close the first screen**, **The user can go back**, **Transition**, **Values to pass, one per line**, **Only when**, **Question before the action**, **Keyboard shortcut**, **Role allowed**, **Duration of the transition in milliseconds**, **Values to bring back, one per line**, **Load the second screen in advance**, **Message when it is refused**, **Write in the log**, **Remarks for the developer** |
| Every plug | **Font size**, **Bold**, **Alignment**, **Text color**, **Background color**, **When the window grows**, **Visible**, **Enabled**, **Tooltip**, **Tab order**, **Font**, **Italic**, **Border color**, **Border thickness**, **Rounded corners**, **Opacity in percent**, **Inner margin**, **Pointer**, **Visible only when**, **Enabled only when**, **Message when the value is refused**, **Keep the value for the next start**, **Name for screen readers**, **Identifier for the tests**, **Remarks for the developer** |
| Label | **Data shown**, **On several lines** |
| Button | **Question before the action**, **Keyboard shortcut**, **Started by Enter**, **Role allowed** |
| TextBox | **Data shown**, **Value at the start**, **Hint in the empty field**, **Required**, **Read only**, **Maximum length**, **Format to check** |
| PasswordBox | **Hint in the empty field**, **Required**, **Minimum length** |
| TextArea | **Data shown**, **Value at the start**, **Hint in the empty field**, **Required**, **Read only**, **Maximum length** |
| CheckBox | **Data shown**, **Checked at the start** |
| RadioButton | **Data shown**, **Checked at the start**, **Group** |
| ComboBox | **Data shown**, **Table**, **Items, one per line**, **Value at the start**, **Required**, **Other values allowed** |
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
| SensorGauge | **Data shown**, **Minimum**, **Maximum**, **Value at the start** |
| DeviceSwitch | **Data shown**, **Checked at the start** |
| DeviceTable | **Table**, **Columns, one per line**, **Sort by column**, **Filter**, **Read only**, **Several choices**, **Rows per page** |
| SerialConnection | **Speed in bauds**, **Role allowed** |
| MapView | **Table**, **Latitude field**, **Longitude field**, **Name field**, **Position at the start**, **Line between the points**, **Map background**, **Address of another background** |
| GpsInput | **Data shown**, **Value at the start**, **Hint in the empty field**, **Required**, **Read only** |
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
| Open serial port | **Port name**, **Speed in bauds** |
| Send over serial | **Text to send** |
| Read serial line | **Time limit in seconds** |
| Read sensor value | **Name of the value**, **Time limit in seconds** |
| Send over MQTT | **Address**, **Topic**, **Text to send**, **User name**, **Environment variable of the password**, **Time limit in seconds** |
| Read from MQTT | **Address**, **Topic**, **User name**, **Environment variable of the password**, **Time limit in seconds** |
| Read GPS position | **Time limit in seconds** |
| Distance between points | **From**, **To** |
| Show on map | **Position** |
| Show message | **Message**, **Kind of message** |
| Link between steps | **Followed when**, **Condition**, **Priority**, **Wait in milliseconds**, **Values to pass, one per line**, **Active**, **Remarks for the developer** |
| File | **Back up**, **Copies to keep**, **Separator**, **Read only**, **Create the tables**, **First rows to add**, **Text encoding**, **Encrypted file**, **Write in the log**, **Remarks for the developer** |
| Database server | **Port**, **Schema**, **User name**, **Environment variable of the password**, **Encrypted connection**, **Maximum number of connections**, **Time limit in seconds**, **Read only**, **Create the tables**, **First rows to add**, **Text encoding**, **Encrypted file**, **Write in the log**, **Remarks for the developer** |
