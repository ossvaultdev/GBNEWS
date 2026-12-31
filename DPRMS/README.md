# DPRMS — Data Product Refined Management

*Languages: **English** · [Français](README.fr.md)*

**DPRMS turns scattered web‑API data into clean, ready‑to‑use datasets.** Acquire data from any
HTTP API, refine it with joins, filters, aggregations and series calculations, then export the
result as JSON, XML or CSV. It is a C# web application built with ASP.NET Core Razor Pages and
SQLite, organised around a simple three‑step workflow: **Acquisition → Transformation → Exploitation**.

![The DPRMS home page](Documents/images/home.png)

Each user signs in, works in private workspaces, and keeps a full history of every step — a
transformation never overwrites the data it came from.

![A workspace, with the three‑step toolbar](Documents/images/workspace.png)

## What it does

- **Accounts and workspaces** — registration, login and private workspaces. Each user sees only
  their own, and the active workspace is remembered. An **Automatic test login** button opens a
  ready `TEST` workspace without a password in Debug builds (and in Release only under the
  Development environment — never put a Debug build online).
- **Acquisition** — save HTTP(S) requests (`GET`, `POST`, `PUT`, `DELETE`) with their headers and
  query parameters, then run them one by one or all at once. Responses are stored and JSON tables
  are displayed.
- **Transformation** — inner and left joins, filters, aggregations (`SUM`, `AVG`, `COUNT`, `MIN`,
  `MAX`) and series operations (arithmetic, cumulative sum, moving average, difference from the
  previous row). Every transformation creates a **new dataset** and leaves the original untouched.
- **Exploitation** — export the latest transformed dataset, or the latest acquisition, as **JSON,
  XML or CSV**. The **DATABASE** button downloads the dataset as a JSON file.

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
then a workspace. Passwords need at least 8 characters with an uppercase letter, a lowercase letter
and a digit; workspace names use 4–15 letters, digits, `-` or `_`. The SQLite database and its
tables are created on first launch (`App_Data/gbnews.db` by default, set in `appsettings.json`).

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
- When every request in a batch is a `GET`, up to four run at the same time; otherwise they run one
  after another.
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
