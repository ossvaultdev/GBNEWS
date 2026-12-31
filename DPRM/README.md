# DPRM — Data Product Refined Management

*Languages: **English** · [Français](README.fr.md)*

**DPRM turns scattered web‑API data into clean, ready‑to‑use tables.** Acquire data from any HTTP
API, refine it with calculations, filters, groups and joins, then export the result as a SQLite
database, XML, JSON or CSV. It is a C# web application built with ASP.NET Core Razor Pages and
SQLite, in English and in French, organised around three steps:
**Acquisition → Transformation → Exploitation**.

![The DPRM home page](Documents/images/home.png)

Each user signs in and works in private workspaces. The transformation works on a copy: the acquired
data never changes.

## Documents

| Document | English | Français |
| --- | --- | --- |
| Description, 3–4 pages | [Page](Documents/Description.md) · [PDF](Documents/Description.pdf) | [Page](Documents/fr/Description.md) · [PDF](Documents/fr/Description.pdf) |
| User guide, 4 pages | [Page](Documents/UserGuide.md) · [PDF](Documents/UserGuide.pdf) | [Page](Documents/fr/UserGuide.md) · [PDF](Documents/fr/UserGuide.pdf) |
| Installation | [Page](Installation/README.md) | [Page](Installation/README.fr.md) |
| Presentation | [PowerPoint](DPRM_Description_EN.pptx) · [PDF](DPRM_Description_EN.pdf) | [PowerPoint](DPRM_Description_FR.pptx) · [PDF](DPRM_Description_FR.pdf) |

## Install

One file installs DPRM, without .NET or administrator rights:
[Windows](Installation/WINDOWS/DPRMSetup.exe) ·
[Linux x64](Installation/LINUX/DPRMSetup) ·
[macOS Apple silicon](Installation/MACOS/DPRMSetup-AppleSilicon) ·
[macOS Intel](Installation/MACOS/DPRMSetup-Intel).
The [installation page](Installation/README.md) explains each step, the updates and the removal.

## The three‑step workflow

A **workspace** is one data product. Inside it you move through three stages, shown as a toolbar at
the top of every page; each stage unlocks the next:

1. **Acquisition** — collect raw data by calling web APIs.
2. **Transformation** — refine that data into derived datasets.
3. **Exploitation** — export the result in the format your applications need.

**Transformation** opens once an acquisition request has run, and **Exploitation** once the tables are
validated.

The page is a frame of four areas that scroll separately: the header (account, language, the three
steps), the workspaces on the left, the current step in the center, and the footer with the active
workspace. The **FR** and **EN** buttons change the language at any time; the choice is remembered.

## Accounts and workspaces

Registration and login use ASP.NET Core Identity. Each user sees only their own workspaces, and the
active one is remembered between visits. Passwords need at least 8 characters with an uppercase
letter, a lowercase letter and a digit; workspace names use 4–15 letters, digits, `-` or `_`.

An **Automatic test login** button opens a ready `TEST` workspace without a password — but only in
Debug builds, and in Release only under the Development environment. Never put a Debug build online.

## Acquisition — collect web‑API data

Save HTTP(S) requests and run them, one by one or all at once.

- Each request has a **name**, a **URL**, a **method** (`GET`, `POST`, `PUT`, `DELETE`), optional
  **headers** (one `name:value` per line), a **query** string and a **description**.
- **EXECUTE** runs a single request; **EXECUTE ALL** runs every request in the workspace. When they
  are all `GET`, up to four run in parallel; otherwise they run one after another.
- Each run **replaces** the previous result: nothing accumulates on the screen.
- A JSON or XML answer is split into **one table for each level**, shown as tabs with their number of
  rows. The `KEY_LINK_ID` field links a nested table to its parent table. The HTTP status and the time
  of each run are shown.

![Acquisition: two saved requests and their five tables, one tab for each](Documents/images/tables.png)

## Transformation — prepare the tables

Transformation shows the same tabs, on a copy of the acquired tables.

- **RENAME** changes the name of a table or of a field.
- **FUNCTION on a field**: add, subtract, multiply, divide, round; cumulative sum, moving average,
  difference from the previous row; upper or lower case, remove the spaces, replace a text, convert to
  a number. The result replaces the field or goes into a new one.
- **FUNCTION on a table**: filter (contains, does not contain, equal, greater, less, not empty), sort,
  remove the duplicates, group and summarize (count, sum, average, minimum, maximum), cross with
  another table (matching rows or every row), duplicate.
- **TRANSFORM** deletes the ticked rows, fields or table.
- **RELOAD THE ACQUISITION** starts again from the acquired data. If you run the requests again, your
  changed tables are kept until you press it.
- **VALIDATION** sends the tables to Exploitation.

![Transformation: the tables in tabs, with RENAME and FUNCTION on each field](Documents/images/transformation.png)

![A function on a table](Documents/images/function.png)

## Exploitation — export the result

Export all the validated tables together, or a single one:

- **DATABASE**: a real SQLite file, with one table for each tab;
- **XML** or **JSON**: one structured file;
- **CSV**: one file for a table, or a ZIP with one file for each table.

![Exploitation: export all the tables or one table as DATABASE, XML, JSON or CSV](Documents/images/exploitation.png)

## Technologies

- C# and .NET 11
- ASP.NET Core Razor Pages and ASP.NET Core Identity
- Entity Framework Core and SQLite
- HTML and CSS (Bootstrap)

## Build and run from the source code

```powershell
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
dotnet restore DPRM\GBNews_PRJ1.csproj
dotnet run --project DPRM\GBNews_PRJ1.csproj
```

Open the address shown in the terminal (`http://localhost:5167` by default), create an account,
then a workspace. The SQLite database and its tables are created on first launch
(`App_Data/gbnews.db` by default, set in `appsettings.json`).

Build without running:

```powershell
dotnet build DPRM\GBNews_PRJ1.csproj
```

Run the tests:

```powershell
dotnet test DPRM\tests\DPRM.Tests
```

### Prerequisites

- .NET 11 SDK.
- An internet connection, to send requests to external APIs.
- On Windows, the Microsoft Visual C++ 2015–2022 Redistributable
  ([x64](https://aka.ms/vs/17/release/vc_redist.x64.exe) or
  [x86](https://aka.ms/vs/17/release/vc_redist.x86.exe)); restart the application after installing it.

## Good to know

- A response can hold up to 2 million characters, and a request times out after 30 seconds.
- Request bodies are not supported yet: `POST` and `PUT` are sent without content.
- A table is limited to 50,000 rows; pages show the first 100, while exports contain all of them.
- The **Valid key**, **Start key** and **End key** fields are saved with a request but not used yet.

## Security

Request headers — including any API key or token — are stored **unencrypted** in the local SQLite
database. `App_Data/` is ignored by Git: do not share or publish it.

## Project structure

- `Pages/` — Razor pages, UI and server‑side logic.
- `Data/` — models, the Entity Framework context and schema initialisation.
- `Tables/` — reading the answers into tables, the functions and the exports.
- `Localization/` — the English and French texts.
- `tests/DPRM.Tests` — tests of the tables, the pages and the languages.
- `Documents/` — description, user guide and pictures.
- `Installation/` — the installers for Windows, Linux and macOS.
- `App_Data/` — the local SQLite database (`gbnews.db`), created at startup if needed.
- `wwwroot/` — stylesheets and static resources.
- `Program.cs` — services, authentication, SQLite and the HTTP pipeline.
- `GBNews_PRJ1.csproj` — project configuration and dependencies.
