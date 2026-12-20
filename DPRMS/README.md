# DPRMS

A C# web application for data management, developed with ASP.NET Core Razor
Pages and SQLite. It acquires data from APIs, transforms it, and exports the
results.

## Features

- **Accounts and workspaces**: registration, login, and individual workspaces.
- **Data acquisition**: create and run HTTP queries; responses are saved and JSON tables are displayed.
- **Transformation**: inner and left joins, filters, aggregations (`SUM`, `AVG`, `COUNT`, `MIN`, `MAX`), and series operations (arithmetic calculations, cumulative sum, moving average, and difference from the previous row).
- **Data history**: each transformation creates a new dataset without modifying the original acquisition response.
- **Export**: export the latest transformed dataset or, if none exists, the latest acquisition in JSON, XML, or CSV format.
- **Interface**: workflow organized into three steps: Acquisition, Transformation, and Exploitation.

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

Open the local address displayed in the terminal. The SQLite database and tables
are created on first launch. Configuration is in `appsettings.json`; the default
database path is `App_Data/gbnews.db`.

To build the project without running it:

```powershell
dotnet build DPRMS\GBNews_PRJ1.csproj
```
