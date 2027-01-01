# DPRM: description

*[Français](fr/Description.md) · [User guide](UserGuide.md)*

DPRM (Data Product Refined Management) collects data from web APIs and from your files, turns it into clean tables, completes it with AI models and exports it for your applications. It is a web application that you run on your own computer or server. Each user signs in and works in private workspaces.

![The DPRM home page](images/home.png)

## What it is for

Many services publish their data through a web API, but the answer is often a deep JSON text that no spreadsheet can open. DPRM reads this answer, splits it into linked tables, lets you correct them without writing a program, and gives you a file that is ready to use.

| Step | What you do | What you get |
| --- | --- | --- |
| **Acquisition** | Save web requests and run them | One table for each level of the answer |
| **Transformation** | Rename, calculate, filter, group, cross, delete, and apply AI models | Clean and enriched tables, without changing the acquired data |
| **Exploitation** | Choose a format | A SQLite database, XML, JSON or CSV |

## One screen, four areas

The page keeps the same frame in every step. The header holds the account, the language and the three steps. The left column chooses the workspace. The center shows the current step, and the footer recalls the active workspace. Each area scrolls by itself, so the steps and the workspaces are always visible.

## Acquisition: every table of the answer

A request has a name, an address, a method (GET, POST, PUT or DELETE), headers and parameters. You can run one request, or all of them together. Each run replaces the previous result, so the screen only shows the current data.

When an answer holds nested data, DPRM makes one table for each level and shows them as tabs. In the example below, the users give four tables: the users, their addresses, the coordinates of the addresses, and their companies. The `KEY_LINK_ID` field links a nested table to its parent.

![The tables of an answer, one tab for each](images/tables.png)

## Transformation: prepare the data

Transformation shows the same tabs, on a copy of the acquired data. On each table and on each field, **RENAME**, **FUNCTION** and **AI** are one click away. Tick rows, fields or a whole table to delete them.

![The tables in Transformation](images/transformation.png)

| Functions on a field | Functions on a table |
| --- | --- |
| Add, subtract, multiply, divide, round | Filter the rows, on six conditions |
| Cumulative sum, moving average, difference from the previous row | Sort, remove the duplicate rows, duplicate the table |
| Upper case, lower case, remove spaces, replace a text, convert to a number | Group and summarize: count, sum, average, minimum, maximum |
| Result in the same field or in a new one | Cross with another table, with the matching rows only or with every row |

**VALIDATION** then sends the tables to Exploitation.

## AI models: a new field in three steps

A calculation cannot say whether a comment is happy, or guess a missing price. An AI model can. An assistant asks three questions: which models, which fields they read, and where the answer goes. Tick several models to compare them side by side. A trial on five rows shows the answers before anything changes.

![A trial with two models: an opinion and a price](images/ai-trial.png)

| Where the model comes from | What it can do | What it needs |
| --- | --- | --- |
| **Created from your own table** | Predict a number, sort texts, find groups, answer questions | Nothing else |
| **A file**, .onnx or .model | What its author trained it for | Nothing else |
| **A language model (LLM)** of the catalog | Summarize, translate, classify, extract several values from a text | Ollama, free, or another server |
| **A specialist** | The same, with your role and your examples | Ollama or another server |

When DPRM creates a model, it keeps one row in five aside, then tells you in plain words how often the model is right on them.

![The AI MODELS page](images/ai-models.png)

## Datasets: your own files

**DATASETS** adds CSV, TSV, JSON, JSONL, XML, TXT and MD files beside the acquired data. It shows what each field really contains, and prepares the tables that train a model: split between training, validation and test, long texts cut into chunks, empty cells filled.

![The DATASETS page](images/datasets.png)

## Exploitation: use the result

You can export all the tables in one file, or a single table.

- **DATABASE** gives a real SQLite file, with one table for each tab.
- **XML** and **JSON** give one structured file.
- **CSV** gives one file, or a ZIP with one CSV for each table.

![The export formats, for all the tables or for one table](images/exploitation.png)

## Languages, technology and limits

The interface is in English and in French. The **FR** and **EN** buttons of the header change it at any time, and the choice is remembered.

One [installer](../Installation/README.md) for each system, Windows, Linux and macOS, puts DPRM on your computer without .NET or administrator rights.

DPRM is written in C# with .NET 11, ASP.NET Core Razor Pages, ASP.NET Core Identity, Entity Framework Core, SQLite and ONNX Runtime.

- A table holds up to 50,000 rows. The screen shows the first 100; the exports hold all of them.
- An answer holds up to 2 million characters, and a request stops after 30 seconds.
- POST and PUT requests are sent without a body.
- An AI model can be wrong: read its answers before you use them. With an online server, the values of the chosen fields leave your computer.
- The headers of the requests, including API keys, are stored without encryption in the local database. Do not share the `App_Data` folder.
