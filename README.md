# GBNEWS

This repository contains four independent .NET 11 applications:

| Project | Type | Purpose | Documentation |
| --- | --- | --- | --- |
| **DPRMS** | Web (ASP.NET Core Razor Pages) | Acquire data from APIs, transform it, and export it | [DPRMS/README.md](./DPRMS/README.md) |
| **LM Market Pulse** | Desktop (Avalonia) | Analyze and forecast market series, with news and macroeconomic data | [LMMarketPulse/README.md](./LMMarketPulse/README.md) (in French) |
| **OmniAI Studio** | Desktop (Avalonia) | Organize local AI projects and use local models | [OmniAIStudio/README.md](./OmniAIStudio/README.md) |
| **MCPSoftMaker** | Desktop (Avalonia) and MCP server | Design programs with the mouse and have Claude Code write them | [MCPSoftMaker/README.md](./MCPSoftMaker/README.md) |

This repository is developed within the framework of a four-month internship
at [GB News](https://www.gbnews.ch/) toward becoming a software engineer
specializing in AI.

## Getting started

You need the .NET 11 SDK. Each project's README lists its other prerequisites.

```powershell
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
```

`OmniAIStudio.slnx` contains all four applications. Build everything and run
the tests with:

```powershell
dotnet build OmniAIStudio.slnx
dotnet test OmniAIStudio.slnx
```

If a build runs out of memory, add `-m:1` to build one project at a time.

## DPRMS

DPRMS is an ASP.NET Core Razor Pages application organized into three steps:

- **Acquisition**: save HTTP requests in a workspace and run them one by one or
  all together.
- **Transformation**: join, filter, aggregate, and calculate on the received
  tables. Each operation creates a new dataset.
- **Exploitation**: export the latest dataset in JSON, XML, or CSV.

Each user signs in and only sees their own workspaces. Data is stored in a local
SQLite database.

```powershell
dotnet run --project DPRMS\GBNews_PRJ1.csproj
```

## LM Market Pulse

LM Market Pulse is an Avalonia application for exploring market series:

- daily history of indices, stocks, commodities, and cryptocurrencies from Yahoo
  Finance, with Binance as a backup for most cryptocurrencies;
- twelve forecasting models that can be combined, from linear regression to
  Chronos-Bolt-Tiny (ONNX);
- line, OHLC, and candlestick charts, volumes, and technical indicators;
- financial news from Google News with sentiment analysis;
- US macroeconomic series downloaded without an API key from the BEA, BLS,
  Census Bureau, Federal Reserve, and New York Fed, plus dividends and splits.

Downloaded data is stored in SQLite and stays available offline. Forecasts are
estimates, not investment advice.

```powershell
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

## OmniAI Studio

OmniAI Studio is an Avalonia application for working with AI models on your own
computer:

- isolated projects, each with its SQLite database and data folders;
- chat with Ollama models, including vision models;
- resumable model downloads with SHA-256 verification;
- dataset import;
- local audio transcription with Whisper.net;
- submission of workflows to ComfyUI.

Chat requires Ollama and image generation requires ComfyUI; both run separately.

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

## MCPSoftMaker

MCPSoftMaker is an Avalonia application and an MCP server for Claude Code:

- creates desktop, web, web API and mobile projects in C#, Python, TypeScript or Java,
  locally and optionally in a GitHub repository;
- draws screens, links, functions and data sources by drag and drop, with plugs and
  ready-made screens for science, administration, finance, video and audio, and games;
- adds small language models, AI agents, financial functions and a REST server, as
  portable C# code;
- adds skills, sub-agents, hooks and MCP servers for Claude Code;
- sends the design to Claude Code, which writes the program.

```powershell
dotnet run --project MCPSoftMaker\src\MCPSoftMaker\MCPSoftMaker.csproj
```

User guide: [English](./MCPSoftMaker/Documents/MCPSoftMaker_Guide_EN.pdf),
[French](./MCPSoftMaker/Documents/MCPSoftMaker_Guide_FR.pdf).
