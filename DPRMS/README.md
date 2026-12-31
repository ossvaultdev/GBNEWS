# DPRMS — Data Product Refined Management

*Languages: **English** · [Français](README.fr.md)*

**DPRMS turns scattered web‑API data into clean, ready‑to‑use datasets.** Acquire data from any
HTTP API, refine it with joins, filters, aggregations and series calculations, then export the
result as JSON, XML or CSV. It is a C# web application built with ASP.NET Core Razor Pages and
SQLite, organised around a simple three‑step workflow: **Acquisition → Transformation → Exploitation**.

![The DPRMS home page](Documents/images/home.png)

Each user signs in, works in private workspaces, and keeps a full history of every step — a
transformation never overwrites the data it came from.

## The three‑step workflow

A **workspace** is one data product. Inside it you move through three stages, shown as a toolbar at
the top of every page; each stage unlocks the next:

1. **Acquisition** — collect raw data by calling web APIs.
2. **Transformation** — refine that data into derived datasets.
3. **Exploitation** — export the result in the format your applications need.

The stages are sequential: **Transformation** opens once an acquisition request has run, and
**Exploitation** opens once a transformation has produced a dataset.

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
- Responses are stored, and a JSON array of records is shown as a table with its row count. The HTTP
  status and execution time are kept for each run.
- Running a request marks the acquisition as complete and unlocks **Transformation**.

![Acquisition: a saved request and its execution result, shown as a 100‑row table](Documents/images/acquisition.png)

## Transformation — refine into datasets

Every operation reads a source table (an acquisition result or an earlier derived dataset) and saves
a **new dataset**, leaving the original untouched. The source tables list their fields, so you always
know which columns you can work on:

- **Cross tables** — inner or left **join** of two tables on their key columns.
- **Calculated series** — a new numeric column from a field: add, subtract, multiply or divide by a
  constant, cumulative sum, moving average, or difference from the previous row, following row order
  or an optional sort column.
- **Group and aggregate** — group rows by a field and compute `SUM`, `AVG`, `COUNT`, `MIN` or `MAX`.
- **Filter rows** — keep the rows whose field contains a given value.

Each derived dataset appears in the sidebar and can be reused as the source of the next operation, so
you can chain transformations. A join or transformation result is limited to 50,000 rows; pages
preview the first 100, while exports contain all of them.

![Transformation: the join, calculated‑series, aggregate and filter tools over the acquired table](Documents/images/transformation.png)

## Exploitation — export the result

Export the latest transformed dataset — or, if none exists, the latest acquisition — in the format
your applications need:

- **JSON**, **XML** or **CSV** files;
- **DATABASE**, which downloads the dataset as a JSON file.

![Exploitation: the latest dataset and the JSON, XML, CSV and DATABASE export buttons](Documents/images/exploitation.png)

## Technologies

- C# and .NET 11
- ASP.NET Core Razor Pages and ASP.NET Core Identity
- Entity Framework Core and SQLite
- HTML and CSS (Bootstrap)

## Build and run

```powershell
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
dotnet restore DPRMS\GBNews_PRJ1.csproj
dotnet run --project DPRMS\GBNews_PRJ1.csproj
```

Open the address shown in the terminal (`http://localhost:5167` by default), create an account,
then a workspace. The SQLite database and its tables are created on first launch
(`App_Data/gbnews.db` by default, set in `appsettings.json`).

Build without running:

```powershell
dotnet build DPRMS\GBNews_PRJ1.csproj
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
- A join or transformation result is limited to 50,000 rows; pages preview the first 100 rows, while
  exports contain all of them.
- The **Valid key**, **Start key** and **End key** fields are saved with a request but not used yet.

## Security

Request headers — including any API key or token — are stored **unencrypted** in the local SQLite
database. `App_Data/` is ignored by Git: do not share or publish it.

## Project structure

- `Pages/` — Razor pages, UI and server‑side logic.
- `Data/` — models, the Entity Framework context and schema initialisation.
- `App_Data/` — the local SQLite database (`gbnews.db`), created at startup if needed.
- `wwwroot/` — stylesheets and static resources.
- `Program.cs` — services, authentication, SQLite and the HTTP pipeline.
- `GBNews_PRJ1.csproj` — project configuration and dependencies.
