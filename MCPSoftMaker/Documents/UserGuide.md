# MCPSoftMaker: user guide

**English** | [Français](fr/UserGuide.md) | [Deutsch](de/UserGuide.md) | [Italiano](it/UserGuide.md) | [Español](es/UserGuide.md) | [Português](pt/UserGuide.md) | [中文](zh/UserGuide.md) | [日本語](ja/UserGuide.md) | [العربية](ar/UserGuide.md) | [Русский](ru/UserGuide.md) | [हिन्दी](hi/UserGuide.md)

How to install MCPSoftMaker, then create, run, share and use your programs, step by step. For the description of every page, option and format, read the [reference guide](Guide.md).

![The DESIGN page of a project](images/design.png)

*A workspace: the projects, the tree of the design, the palette, the drawn screen and the properties.*

## 1. What you can do with it

MCPSoftMaker makes programs without writing their code yourself. You draw the screens, the links and the functions with a visual screen. Claude Code then writes the source code in a real project on your disk, which you can run, test, change and publish.

Write what the program manages, look at its screens while you write, try them, then click RUN. MCPSoftMaker writes the source code by itself for the C# frameworks; Claude Code, or you, can write the rest or go further.

| You want to | Read |
| --- | --- |
| Install the program | Chapter 2 |
| See a program work in five minutes | Chapter 3 |
| Make your own program | Chapters 4 to 7 |
| Keep, copy or share a project | Chapter 8 |
| Use your finished programs every day | Chapter 9 |
| Work from a conversation with Claude | Chapter 10 |
| Solve a problem | Chapter 12 |

## 2. Install

### 2.1 What you need

| Tool | Needed for | Check in a terminal |
| --- | --- | --- |
| Windows 10 or 11, Linux with a graphical desktop, or macOS | MCPSoftMaker | |
| .NET 11 SDK, https://dotnet.microsoft.com | The C# projects | `dotnet --version` |
| Git, https://git-scm.com | The history of each project | `git --version` |
| Claude Code, or its Visual Studio Code extension, signed in | Writing the programs. The working examples do not need it | `claude --version` |

Each language needs its own tools. Install only the ones that you use:

| Language | Install |
| --- | --- |
| C# | Nothing more. For .NET MAUI on a computer, run once as an administrator: `dotnet workload install maui-windows` |
| Python | Python 3 from https://www.python.org |
| TypeScript or JavaScript | Node.js from https://nodejs.org |
| Java | A Java JDK and Maven, https://maven.apache.org |
| Rust | Rust from https://rustup.rs. On Windows, its installer also offers the C++ tools of Visual Studio: accept them |
| Android application | Android Studio, which brings Java and the Android SDK |
| Local language models | Ollama, https://ollama.com |

**You do not have to install them yourself.** When you choose a language that is missing, in **NEW PROJECT** or in the list of **RUN**, a window shows what is missing, who publishes it, about how much is downloaded and the exact command. Click **INSTALL NOW** to install it, or **NOT NOW** to go on without it: **CREATE PROJECT** and **RUN** work as before, and **RUN** proposes it again.

![INSTALL NOW](images/language-setup.png)

*The window shows what will be installed before anything starts.*

MCPSoftMaker uses winget on Windows, Homebrew on a Mac, and the package manager of the system on Linux; your system can ask for your agreement or your password. When this tool is missing, **WEBSITE** opens the page of the publisher. The C++ tools of Microsoft are large: about 2.5 GB. Android Studio is not installed by this window.

Tell Git who you are, once for each computer:

```
git config --global user.name "Your name"
git config --global user.email "you@example.com"
```

### 2.2 Get the program

Download the installer of your system from the [Installation](../Installation) folder, then follow the [installation guide](Installation.md). The source code is in a private repository.

**Demo and license key.** These installers hold the normal version of MCPSoftMaker. Without a license key it is a demo: every function, for 10 minutes. Then you wait 10 minutes before you start it again. The 10 minutes go on when the window is closed, and the MCP server shares them. Your projects are saved, and the programs that you make have no time limit. With a license key, entered at the start, there is no time limit. If you have the older program “MCPSoftMaker Demo”, uninstall it: your projects stay.

### 2.3 Install it with an icon

Once MCPSoftMaker is installed, start it from its icon:

| System | Icon | Folder of the program |
| --- | --- | --- |
| Windows | On the desktop | `%LOCALAPPDATA%\Programs\MCPSoftMaker` |
| Linux and other Unix | In the menu of the applications. In a terminal: `~/.local/opt/mcpsoftmaker/MCPSoftMaker` | `~/.local/opt/mcpsoftmaker` |
| macOS | In the Applications folder of your home | `~/Applications/MCPSoftMaker.app` |

### 2.4 Choose your language

Open the list at the top right of the window: English, French, German, Italian, Spanish, Portuguese, Chinese, Japanese, Arabic, Russian or Hindi. The whole interface changes at once, and your choice is kept for the next time.

What you write, the examples and the designs stay as they are. The documents give the words of the interface in English, as in their images; Appendix E of each translated [reference guide](Guide.md) gives them in its language.

The button with a small drawing (sun, moon, cloud or star), beside the language list, opens the four themes of the window: **Light mode**, **Dark mode**, **Light blue** and **Dark blue**. Your choice is kept too.

![DESIGN](images/design-sky.png)

*The Light blue theme.*

![DESIGN](images/design-night.png)

*The Dark blue theme.*

### 2.5 Connect it to Claude Code

This is optional: it lets you create and change designs from a conversation (chapter 10).

The installer does it when **Claude Code** is checked. To do it yourself:

```

# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/bin/mcpsoftmaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

Restart Claude Code, then ask: "open MCPSoftMaker".

### 2.6 Update

Close MCPSoftMaker and the Claude Code sessions that use it, then install the new version.

Your projects are kept. The database of an earlier version is updated by itself at the first start.

### 2.7 Remove

1. Start the installer and click **Uninstall**: it removes the program, its icon and the MCP server.
2. To also delete the list of your projects, their designs and the finalized programs, delete the folder of the data: `%LOCALAPPDATA%\MCPSoftMaker` on Windows, `~/.local/share/MCPSoftMaker` on Linux, `~/Library/Application Support/MCPSoftMaker` on macOS. The folders of your projects are elsewhere and stay.

## 3. First steps: run an example in five minutes

![The EXAMPLES page](images/examples.png)

*The examples, with what to do with each one and what it holds.*

1. Click **EXAMPLES** on the left.
2. Choose **Working programs** in the first list, then **ContactsApi**. The right side explains the example.
3. Keep the name or enter yours, choose the **local folder** and click **IMPORT THIS EXAMPLE**. The project gets its own folder inside.
4. The workspace of the project opens. Click **RUN** in the black bar, then the button **RUN**.
5. The first build takes a little longer. When the server is ready, **OPEN IN BROWSER** appears: click it.
6. Click **STOP** when you have finished.

There are 77 examples:

- **WORKING PROGRAM** (30): the code and its tests are included. They need no Claude account.
- **DESIGN** (47): the screens, links, functions and data are drawn, and the project starts with an empty first screen. Change the design as you like, then let Claude Code write the program (chapter 6).

A **DESIGN** example is a structure, not a finished program. After the import, open **CODE AGENT**, click **WHOLE DESIGN**, then **GENERATE**, to get the finished program. MCPSoftMaker reminds you of it.

![Two examples in the browser](images/example-sites.png)

*Two working examples: PollSite (C#, Blazor) and QuizSite (Python, FastAPI).*

Good examples to begin with:

| Example | You learn |
| --- | --- |
| Calculator, TaskList, TextEditor | How a small desktop program is organized |
| NotesSite, Guestbook | A web site that keeps data |
| ContactsApi, WeatherStationApi | A web API and its tests |
| InventoryAdmin | A site with an administration page. Create your account first: see its guide |
| PointOfSale | A complete design, with a condition that has two paths |
| DocumentAssistant, ResearchTeam | An AI agent in a program |

The [list of the examples](../Examples/README.md) describes them all.

## 4. Create your own project

![The NEW PROJECT page](images/new-project.png)

*NEW PROJECT: the name, the place, the technology and the options.*

1. Click **NEW PROJECT**.
2. Enter a **name**: 2 to 50 letters, digits, "-" or "_", beginning with a letter.
3. Write a **description** in one or two sentences. Claude Code reads it: say who uses the program and for what.
4. Choose the **local folder**. MCPSoftMaker refuses a project folder that already holds something, so nothing of yours is overwritten.
5. A **GitHub repository** is optional. It must already exist, preferably empty.
6. Choose the **language**, the **type of project** and the **framework**.
7. Tick the options that you need and click **CREATE PROJECT**.

The project is a small program that already starts. You can check it at once: click **RUN**.

### EASY, SIMPLE or EXPERT

![The SIMPLE view](images/new-project-simple.png)

*NEW PROJECT in the SIMPLE view.*

Three buttons at the top right of the window choose the view:

- **EASY**: For somebody who has never made a program. NEW PROJECT asks only for the name, what the program manages and its type. Each page then says in simple words what it is for, and offers the **EASY ASSISTANCE** button.
- **SIMPLE**: The view of the first start. It asks only for the name, the description, the folder, the language, the type and the storage, and has five pages: DESIGN, LINKS, DATA, CODE AGENT and RUN. MCPSoftMaker chooses the rest.
- **EXPERT**: Every option and every page. This guide describes this view.

You can change at any moment: nothing is lost, and the choice is kept for the next time. Leave the pointer for two seconds on a framework or on a component to read what it is for. The options for GitHub are not ticked at first: tick them when the project is on GitHub.

### EASY ASSISTANCE

The **EASY ASSISTANCE** button opens an assistant that makes things with you in the open page, one question at a time. It is in the nine pages: DESIGN, LINKS, FUNCTIONS, DATA, MODELS, AGENTS, CLAUDE TOOLS, CODE AGENT and RUN. The button is shown in the EASY view only.

![EASY](images/easy.png)

*The EASY view: the page explains itself.*

1. Click **EASY ASSISTANCE** and choose what you want to do. A choice that is not possible yet says what is missing.
2. Answer the question, or click an example and change it, then click **NEXT**. **BACK** returns to the question before.
3. Read the summary, then click the button at the bottom right. Nothing changes in the project before this click.
4. Click **GO TO THE NEXT PAGE** to go on, or **MAKE SOMETHING ELSE HERE** to stay.

![EASY ASSISTANCE](images/easy-assistance.png)

*EASY ASSISTANCE: a question, its examples, and the help of an AI.*

On the right, **Ask an AI for help** answers your questions about the page. It uses the AI found on this computer: your code agent, or a model of Ollama. It is told about the page, the description of your program, the names of your screens and tables, and your answers, and it changes nothing. **PUT IT IN THE FIELD** copies its proposal into your answer. Without an AI on this computer, the question is copied for the AI of your browser. The assistant also works without any AI.

### Quick creation

In **What does the program manage?**, write one thing on each line, then its fields, or choose an example in the list. The screens appear at once on the right:

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker guesses the types and the links from the names: *Date* is a date, and *Customer* in *Orders* points to *Customers*. A type can follow a name, such as `Grade real`. It makes the tables, a menu, a list and a form for each table, and the functions that search, save and delete; for a web API, the routes. In a project that already exists, use **QUICK CREATION** in **DESIGN**.

### Which type and framework?

| You want | Choose |
| --- | --- |
| A program for Windows, Linux and Mac | GUI application, C#, Avalonia |
| A Windows program | GUI application, C#, WPF or Windows Forms |
| A fast program in one small file | GUI application, web server or web API, in Rust |
| A simple program in Python | GUI application, Python, Tkinter |
| A web site with little JavaScript | Web server, C# Razor Pages, or Python Django |
| Pages that change without reloading | Web server, Blazor or React |
| A service for other programs | Web API, ASP.NET Core Minimal API or FastAPI |
| An application for any phone, without a store | Mobile application, C#, Blazor WebAssembly |
| An application for Android and iPhone | Mobile application, Avalonia, .NET MAUI or Expo |

### Options

| Option | Tick it when |
| --- | --- |
| Automated tests | Always, if you can: RUN and FINALIZE use them to check the program |
| Build on GitHub at each push | The project is on GitHub |
| Dockerfile | You will publish a web server in a container |
| REST API server in C# | Another program or a phone must use your models or agents |
| Ready-made screens | A field suits you: science, administration, finance, video and audio, games |
| AI agents, Claude Code tools | You already know which ones you want. Both can be added later |
| Security library | Your program must encrypt data, talk over TCP, or use post-quantum cryptography |
| Obfuscate, Anti-tamper (C#) | The finished C# program should hide its strings and refuse to run under a debugger |

## 5. Draw the program

Everything is saved while you work: there is no save button.

### 5.1 Screens and plugs: DESIGN

1. Choose a screen in the **PROJECT** tree.
2. Drag a plug, such as a button or a table, from the **PALETTE** onto the screen. A double-click adds it too. The list above the palette chooses a field.
3. Move it with the mouse or the arrow keys. Pull the square at its bottom right corner to change its size. **Delete** removes it.
4. On the right, give it a clear **name** (`SaveButton`, not `Button7`) and write **what it does** in one sentence. This sentence is what Claude Code follows.
5. **ADD READY-MADE SCREENS** draws the screens of a whole field, which you then change. Each of the twelve fields has at least ten sets.

### 5.2 From one screen to another: LINKS

![The LINKS page](images/links.png)

*LINKS: the first screen opens three others.*

1. Drag a kind of screen from the palette to add a screen.
2. Pull the orange point of a screen onto another one: a link is created.
3. Click the link to name it and to choose the button that opens it.

### 5.3 What happens: FUNCTIONS

![The FUNCTIONS page](images/functions.png)

*FUNCTIONS: an event, then the steps. The condition has two paths, "yes" and "no".*

1. Click **NEW FUNCTION** and name it, for example `SaveCustomer`.
2. Drag the steps from the palette and link them, from the orange point to the next step.
3. For each step, choose the object that it uses, on the right, and write the detail.
4. After a **Condition**, name the links `yes` and `no`.
5. When no step fits, use **Instruction** and describe it in your own words.

The list above the drawing gives every function of the project, and **DELETE FUNCTION** removes the chosen one. DESIGN and LINKS have the same list for the screens and the links.

### 5.4 Data: DATA

![The DATA page](images/data.png)

*DATA: a SQLite database and its tables.*

Drag a kind of storage into the area, then describe one table on each line:

```
Customers: Id integer, Name text, Email text, Active boolean
Orders: Id integer, CustomerId integer, Total real, Day date
```

The types are integer, real, text, boolean and date. **CREATE THE FILE** writes the SQLite database, or the JSON, CSV or XML file. It never replaces an existing file.

The editor of the tables is in the middle of the page:

| Button | What it does |
| --- | --- |
| STRUCTURE | The tables and their fields. |
| CONTENT | The rows of the file: read, add, change, delete. |
| SQL | The commands that create the tables, and your own commands. |
| READ THE FILE | Brings the tables of the file into the design. |
| UPDATE THE FILE | Makes the database follow the design. Its rows are kept, and a copy is made before. |
| WIDE VIEW | Hides or shows the panels beside the editor. |

![The editor of the rows](images/data-content.png)

*CONTENT: the rows of a table, changed in place.*

In the text of a table, these words can follow the type of a field: `key`, `required`, `unique`, `default` with a value, and `references` with another table and its field:

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

Never write a password here, nor in a request: these texts are not encrypted, and the design goes to GitHub with the project.

A project can have several databases: click **NEW DATABASE**. A field can point to a table of another one, and a line that begins with `index` makes the search by these fields faster:

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

The database itself guarantees a link inside one file. For a link between two databases, the program does the check. **VIEWER** draws all the databases, their tables, their indexes and their links. **CREATE ITS SCREENS** makes the list, the form and the functions of the tables that have none yet.

![VIEWER](images/viewer.png)

*VIEWER: the tables of the databases, and the links between them.*

### 5.5 A model or an agent

- **MODELS**: a wizard (Scenario, Data, Train, Evaluate, Use) that trains a small model on your computer: text generation, text classification, questions and answers, number prediction or groups of texts. It also uses the models of Ollama and 24 micro models of Microsoft and other companies, trains a model again, and combines several models into one.
- **Micro models**: a list gives 24 small models of Microsoft, Google, Meta, IBM and others, which an ordinary computer runs with Ollama. **OPEN ITS PAGE** and **OPEN IT IN OLLAMA** open their links. A role and a few examples make a specialist of it.
- **TRAIN AGAIN OR CHANGE**: a model learns new data and keeps what it knows. The result compares the two versions on the same data.
- **CARD**: each model has its labels, its versions, its measured quality and how to use it.
- **PLUG IT IN A SCREEN** and **TOOL OF THE AGENTS**: the model becomes a plug with its own screen, or a tool that the agents of the program call.
- **Combined model**: put the models in a drawing area and link their boxes. The answer of one goes to the next, a word on a link chooses the way, and **VOTE** keeps the most frequent answer. The result is one model.
- **AGENTS** adds an AI agent. Choose **Assistant** or **Researcher** in **Start from**, change its instructions and its limits, then add it.

![MODELS](images/combine.png)

*MODELS: several models combined into one.*

A Claude agent is billed for each use, with a key in the variable `ANTHROPIC_API_KEY`. An Ollama agent runs on your computer without any cost.

### 5.6 Properties and actions

The properties prepare the work before Claude Code writes the code, which respects them. The **ACTIONS** button, above the properties, does the common work at once, without Claude Code. Some examples:

| Object | PROPERTIES | ACTIONS |
| --- | --- | --- |
| Screen | **Title**, **Color theme**, **First screen**, **Sign-in required** | **DUPLICATE**, **ADD A SCREEN OPENED BY THIS ONE**, **WRITE THIS SCREEN WITH AI** |
| Plug | **Data shown**, **Required**, **Format to check**, **Text color**, **Keyboard shortcut** | **DUPLICATE**, **CENTER**, **FULL WIDTH**, **ADD ITS FUNCTION** |
| Link | **How it opens**, **Transition**, **Only when** | **REVERSE**, **ADD THE LINK BACK**, **ADD THE BUTTON THAT OPENS IT** |
| Function and step | **When it runs**, **Keep the result as**, **If it fails**, **Number of tries** | **DUPLICATE**, **ADD THE NEXT STEP**, **INSERT A STEP**, **ARRANGE THE STEPS** |
| Data | **First rows to add**, **Back up**, **Encrypted connection** | **DUPLICATE** |

### 5.7 Try and define

- **VIEW SCREEN**, **VIEW PAGE** or **VIEW PROCESS**, at the bottom right, opens the live preview: the buttons, the lists and the functions work with example rows in memory. Nothing is written on the disk, and the preview follows your changes.
- **Start with**, at the bottom, chooses the first screen of the program. **RUN** opens it first.
- **VIEW**, above the tree, shows the hierarchy of the program from its first screen: what opens what, and the functions of each part.
- **DEFINITION**, at the bottom right, or a double click or a right click on an object, opens the window with all its properties, its links and its actions.
- In **LINKS**, the panel lists the actions of the program: the screen, what starts the action, the action and the screen that opens. A small label on each link says the same.
- Leave the pointer for two seconds on an action to read what it does, and on a set of ready-made screens to see its image.
- The line at the bottom proposes the next step, with a button that does it.

![DEFINITION](images/definition.png)

![VIEW SCREEN](images/preview.png)

*The live preview: the program works before its code is written.*

### 5.8 Colors

The **COLORS** button of DESIGN changes the colors of the screens and the web pages, in SIMPLE and in EXPERT:

- Choose a theme: Light, Night, Ocean, Forest, Sunset, Rose, Violet, Sand, Slate or High contrast.
- Or choose the color of the background, of the texts and of the buttons yourself. **On every screen** changes the whole program at once.
- A plug has its own **Text color** and **Background color** in its properties. **USE THESE COLORS EVERYWHERE** gives them to the others of its kind.

![DESIGN](images/colors.png)

*DESIGN with the Ocean colors.*

A text without a color of its own stays readable: MCPSoftMaker chooses a dark or a light one for its background. The preview and the program that MCPSoftMaker writes use the same colors.

### 5.9 A device or a map

To read a board such as an Arduino over USB:

1. In DESIGN, place **SerialConnection**, **SensorGauge** and **SerialMonitor**. Or click **ADD READY-MADE SCREENS** and take **Sensor station** in Science.
2. In FUNCTIONS, the step **Read sensor value** takes the number after a name: `temp` in the line `temp=21.5`.
3. Click **VIEW SCREEN**: the preview uses a simulated device. In the finished program, choose the port of your board, or **Simulator**.

![VIEW SCREEN](images/devices-preview.png)

*The example SensorStation in the preview, with a simulated device. Map: © OpenStreetMap contributors.*

To show places on a map, give **MapView** a table with a latitude, a longitude and a name. The ready-made set **Places on a map**, in Administration, does it for you.

![VIEW SCREEN](images/map-preview.png)

*The example PlacesMap. Map: © OpenStreetMap contributors.*

## 6. Have Claude Code write the program

![The CODE AGENT page](images/claude-code.png)

*CODE AGENT: your request, then the answer.*

1. Open **CODE AGENT**.
2. Click **WHOLE DESIGN** to ask for the whole program, or write a smaller request, such as: "Write the function Checkout and its tests".
3. Click **GENERATE**. Claude Code reads the design, writes the files, builds and tests.
4. Read its answer: it says what works and what remains.
5. Open **RUN** and try the program (chapter 7).

Advice:

- Ask for one function at a time. The result is easier to check, and it costs less.
- Say what you expect: "An empty name must be refused with a message".
- **STOP** ends the work. The files already written are kept.
- Read the code before you publish it.

Claude Code may change the files of the project and run its build, test and package commands. Any other command is refused. It uses your Claude account and its limits.

### Choose the agent

The list **Agent that writes the code**, on the left of every page, chooses the agent. You can change it at any moment: the design and the code stay, and the next agent goes on from them.

Some agents can only work when they may run any command without asking. MCPSoftMaker does not start them until you tick the box that allows it. Do so only in a project that you can get back with Git.

ChatGPT, Le Chat, Claude, Gemini, Copilot, DeepSeek, Grok, Perplexity, Qwen and Kimi can also be used as web pages. They cannot read your folder: MCPSoftMaker copies the request and the design, you paste them in the page, then you put the files of the answer in the source folder.

The other agents are started as the documentation of their makers said in December 2026, and may change.

The table of the agents, with their installation, is in chapter 11 of the [reference guide](Guide.md).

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

## 7. Run, test and finalize

![The RUN page](images/run.png)

*RUN: the tests of a web API have passed.*

You can open **RUN** at any moment, from the first minute of the project.

| Button | What it does |
| --- | --- |
| RUN | Builds and starts the program. The first time, it also installs the packages of a Python or Node.js project, inside its folder |
| TEST | Runs the automated tests |
| STOP | Ends the program. Closing its window does the same |
| PACKAGE | Makes the installers of the program for Windows, Linux and macOS |
| OPEN IN BROWSER | Appears when a web program is ready |
| ASK AI TO FIX | Appears after a failure. It prepares a request with the end of the output: read it, then click GENERATE |

If the project has a REST API server, the list on the left of **RUN** chooses what to start.

While a program runs, its workspace stays open: stop it before you open another page.

### Finalize

When the program is ready:

1. Enter a **version**, such as `1.0`, and what is new in it.
2. Click **FINALIZE**. The tests run first: if one fails, nothing is finalized.
3. The program appears in **APPLICATIONS** (chapter 9).

If you asked for obfuscation or anti-tamper, a C# program is hardened here: its strings are hidden on a copy, so your own source is never changed, and the finished program refuses to run under a debugger and is sealed with its own hash.

A phone application cannot be finalized, because it runs on a phone. The PWA and the computer version of an Avalonia mobile application can.

### The same program in another language

The first list of **RUN** holds every framework that makes the same type of program, the one of the project first. For a C# window, choose for example **Python - Tkinter**, then click **RUN**: the program is written, built and started in `versions/<framework>`. The design and the data are the same, and the first program is not changed.

![RUN](images/run-language.png)

*RUN: the same design, ready to start in Python.*

MCPSoftMaker writes the whole program in C# and in Python, with the frameworks listed in chapter 6. For the others, it writes the first files, and **WRITE WITH AI** prepares the request. **FINALIZE** works on the language of the project only.

### Give the program to other people: PACKAGE

**PACKAGE**, at the right of **STOP**, makes installers. They have the same pages as the installer of MCPSoftMaker, in eleven languages: install, repair and uninstall.

![PACKAGE](images/package.png)

*PACKAGE: the systems, the texts of the installer and the signature.*

1. Choose **WINDOWS**, **LINUX**, **MACOS** or all of them.
2. Check the name, the version, the publisher, the notice to accept and the icon.
3. Choose a signature if you have a certificate, then click **CREATE**. The tests do not run, unless you tick **Run the tests of the program first**. No console window appears during the installation, nor when the program starts. For a C# program, tick **Encrypt the strings in the source code** to encrypt the texts of the program (AES-256-GCM). It is done on a copy: your own source does not change. Constants, attributes and composed texts (`$"…"`) stay readable.

| Program | Systems | What its user needs |
| --- | --- | --- |
| C# | Windows, Linux, macOS (WPF and Windows Forms: Windows only) | Nothing |
| Python | Windows, Linux, macOS | Python 3.10 or later, and Internet at the first start for its packages |
| Rust | The system of your computer | Nothing |
| Other languages, phones | None | Choose C# or Python in RUN: the design is the same |

The installers and their `SHA256SUMS` are in `dist/installers` of the project, or in the folder that you choose. Your data, your `.env` files and the tests are not put in them. An installed program keeps its data in the folder of its user, and uninstalling does not delete it. The .NET SDK is needed to make an installer, also for a Python program.

**Signature.** On Windows, a certificate of the computer (also one of a card or of a cloud service such as SimplySign) or a PFX file signs the program and its installer, with a timestamp. The password is never saved. For Linux, GnuPG writes a signature beside the installer. For macOS, the signature is made on a Mac only.

## 8. Manage your projects

![The PROJECTS page](images/projects.png)

*PROJECTS: every project of the database, with its state.*

Click **PROJECTS**, then choose a project. The search box finds a name, a group, a framework or a state.

| Button | What it does | What it does not do |
| --- | --- | --- |
| OPEN | Opens the workspace. A double-click does it too | |
| DUPLICATE | Copies the design and the files into a new folder, beside the original | The copy has no GitHub repository |
| RENAME | Changes the name in MCPSoftMaker | The folder and the names in the code stay the same |
| EXPORT | Writes one `.softmaker` file with the design and the source code | Secrets and files that Git ignores are left out |
| EXPORT DESIGN ONLY | Writes a small file without the source code | |
| REMOVE | Deletes the project from the database, with its finalized program | The files of the project and GitHub are not touched |
| DELETE | Deletes for good the design, the folder of the project and its repository on GitHub, after a confirmation | Nothing can bring them back. To delete the repository, your sign-in to GitHub needs the right `delete_repo`; without it, the page of the repository opens |

| State | Meaning |
| --- | --- |
| IN PROGRESS | You are working on it |
| LOCKED | Its design cannot be changed. UNLOCK is in its workspace |
| FINALIZED 1.0 | This version is in APPLICATIONS |
| FOLDER MISSING | Its folder was moved or deleted. You can still export its design, or remove it |

### Give a project to somebody

1. Choose the project and click **EXPORT**. The bottom bar lists the files left out because they can hold secrets.
2. Send the `.softmaker` file.
3. The other person clicks **PROJECTS**, **IMPORT A PROJECT**, chooses the file, then a name.

A project holds code that runs on your computer. Import and run only the projects of people you trust, and read **CLAUDE TOOLS** when the bottom bar tells you that the project holds hooks or MCP servers.

### Import a program made outside MCPSoftMaker

1. In **PROJECTS**, click **IMPORT A PROGRAM** and choose its folder.
2. MCPSoftMaker recognizes the language and the framework, and says whether the program is compatible. Check the framework, then confirm.
3. The program is copied into a new project. Its code is read, never run, and the design is filled in: the screens in **DESIGN**, the links in **LINKS**, the functions in **FUNCTIONS**, the tables in **DATA** and the models in **MODELS**.
4. Check the design and change it. **WHOLE DESIGN**, in **CODE AGENT**, then sends it to the agent.

A part that is not recognized stays in the code: draw it in **DESIGN**, or ask the agent.

### Make a backup

**EXPORT** a project before a large change or before you remove it. To save everything, also copy the folder of the data (chapter 2.7) while MCPSoftMaker is closed.

## 9. Use your applications

![The APPLICATIONS page](images/applications.png)

*APPLICATIONS: a web API is running.*

Click **APPLICATIONS**. The list shows each finalized program, its version, its notes and when it was last started.

| Button | What it does |
| --- | --- |
| LAUNCH | Starts the program. A program with a window opens by itself and stays open when MCPSoftMaker closes |
| STOP | Closes it |
| OPEN IN BROWSER | Opens the page of a web program |
| OPEN WORKSPACE | Goes to its design |
| NEW VERSION | Opens RUN, where FINALIZE replaces this version |
| REMOVE | Takes it off the list. The project is kept |

- A web program stops when you close MCPSoftMaker.
- Two C# or Rust web programs can run together: the second one gets another port by itself.
- The files that a C# or Rust program wrote in its own folder are kept when you finalize a new version. **REMOVE** deletes them.
- A Python, Node.js or Java program starts from the folder of its project: do not move this folder.

## 10. Work from a conversation with Claude

When MCPSoftMaker is connected to Claude Code (chapter 2.5), ask in your own words. The open window shows each change within two seconds.

| You say | What happens |
| --- | --- |
| "Open MCPSoftMaker" | The window opens |
| "Which MCPSoftMaker examples are about finance?" | Claude reads the list |
| "Import the example BankApi in C:\Projects as MyBank" | The project is created |
| "Create a WPF project named Shop with a workspace for the sales" | The project and its screens are created |
| "Add a SQLite database with customers and orders" | The data appears in DATA |
| "Duplicate Shop as ShopTest", "Export Shop to D:\Backup\shop.softmaker" | The project is copied or exported |
| "/softmaker work", in the GBNEWS repository | Claude does the requests that you left with LEAVE FOR THE AGENT |

## 11. Send your project to GitHub

1. Create an empty repository on GitHub.
2. Enter its address in **NEW PROJECT**.
3. Click **SYNCHRONIZE**: your changes are recorded, those of GitHub are received, then yours are sent. Without a repository, only a local version is recorded.

If the same lines changed on both sides, the exchange is cancelled and nothing is lost. Resolve the conflict in your editor, then synchronize again.

## 12. Solve a problem

| Message or situation | Solution |
| --- | --- |
| Close MCPSoftMaker... before installing | Close the window and the Claude Code sessions that use it |
| Claude Code was not found | Install Claude Code or its Visual Studio Code extension, then sign in |
| Python, npm, Maven or Rust was not found | Install the tool of the language (chapter 2.1), then restart MCPSoftMaker |
| No example was found | Install again: the examples are copied beside the program |
| The project folder is not empty | Choose another name or another folder |
| A project is already named... | Choose another name, or rename the first one in PROJECTS |
| The workspace is locked | Click UNLOCK in its header |
| RUN: a port or an address is already in use | Another program uses it. Stop it, in APPLICATIONS or in its own window |
| RUN: the build fails | Click ASK AI TO FIX, or open the editor |
| A test fails, the application was not finalized | Correct the program, then finalize again |
| The previous version is still running | Close the program, then finalize again |
| The package is damaged, or was not exported by MCPSoftMaker | Export the project again: the file may have been cut during its transfer |
| This package was made by a newer version | Update MCPSoftMaker (chapter 2.6) |
| Git asks for a name and an e-mail | See chapter 2.1 |
| An Ollama model does not answer | Start Ollama and download the model, for example `ollama pull llama3.2` |
| A Claude agent does not start | Set `ANTHROPIC_API_KEY`, then start the program again |
| The build runs out of memory | Close other programs |

## 13. Good habits

- Try the program in **RUN** after each request to Claude Code.
- **DUPLICATE** a project before you try a large change.
- Keep secrets in environment variables, never in a design, a request or the code.
- Add a sign-in and HTTPS before you publish a web program for other people.
- An AI can be wrong: check the results that matter.
