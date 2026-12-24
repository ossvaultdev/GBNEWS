# DPRMS

A C# web application for data management, developed with ASP.NET Core Razor
Pages and SQLite. It acquires data from APIs, transforms it, and exports the
results.

## Features

- **Accounts and workspaces**: registration, login, and individual workspaces.
  Each user only sees their own workspaces, and the active one is remembered.
- **Automatic test login**: a button on the home page opens the `TEST` workspace
  of a local test user, without a password. It is available in every
  Debug build, and in a Release build only in the Development environment. Never
  put a Debug build online: anyone could sign in.
- **Data acquisition**: save HTTP(S) requests (`GET`, `POST`, `PUT`, `DELETE`) with
  headers and query parameters, then run them one by one or all together.
  Responses are saved and JSON tables are displayed.
- **Transformation**: inner and left joins, filters, aggregations (`SUM`, `AVG`,
  `COUNT`, `MIN`, `MAX`), and series operations (arithmetic calculations,
  cumulative sum, moving average, and difference from the previous row).
- **Data history**: each transformation creates a new dataset without modifying the original acquisition response.
- **Export**: export the latest transformed dataset or, if none exists, the latest
  acquisition in JSON, XML, or CSV format. The **DATABASE** button also downloads
  the dataset as a JSON file, not as a SQLite database.
- **Interface**: workflow organized into three steps: Acquisition, Transformation, and Exploitation.

## Limits

- A response can hold up to 2 million characters, and a request times out after
  30 seconds.
- When every request of a batch is a `GET`, up to four run at the same time.
  Otherwise, they run one after the other.
- Request bodies are not supported: `POST` and `PUT` requests are sent without
  content.
- The **Valid key**, **Start key**, and **End key** fields are saved with a request
  but are not used yet.
- A join or transformation result is limited to 50,000 rows.
- Pages preview the first 100 rows of a table; exports contain all of them.

## Technologies

- C# and .NET 11
- ASP.NET Core Razor Pages and ASP.NET Core Identity
- Entity Framework Core and SQLite
- HTML and CSS

## Project structure

- `Pages/`: Razor pages, UI, and server-side logic.
- `Data/`: models, Entity Framework context, and schema initialization.
- `App_Data/`: local SQLite database (`gbnews.db`), created at startup if necessary.
- `wwwroot/`: stylesheets and static resources.
- `Program.cs`: service, authentication, SQLite, and HTTP pipeline configuration.
- `GBNews_PRJ1.csproj`: project configuration and dependencies.

## Prerequisites

- .NET 11 SDK.
- Internet connection for sending requests to external APIs.
- On Windows, the Microsoft Visual C++ Redistributable 2015-2022 runtime for
  the architecture in use: [x64](https://aka.ms/vs/17/release/vc_redist.x64.exe)
  or [x86](https://aka.ms/vs/17/release/vc_redist.x86.exe). Restart the
  application after installation.

## Installation and launch

Run from a PowerShell terminal:

```powershell
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
dotnet restore DPRMS\GBNews_PRJ1.csproj
dotnet run --project DPRMS\GBNews_PRJ1.csproj
```

Open the local address displayed in the terminal (`http://localhost:5167` by
default), create an account, then create a workspace. Passwords need at least
8 characters with an uppercase letter, a lowercase letter, and a digit. Workspace
names use 4 to 15 letters, digits, `-`, or `_`.

The SQLite database and tables
are created on first launch. Configuration is in `appsettings.json`; the default
database path is `App_Data/gbnews.db`.

To build the project without running it:

```powershell
dotnet build DPRMS\GBNews_PRJ1.csproj
```

## Security

Request headers, including any API key or token, are stored unencrypted in the
local SQLite database. `App_Data/` is ignored by Git: do not share or publish it.
