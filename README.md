# GBNEWS

This repository contains three .NET 11 applications: DPRMS, a web application
for data management, and LM Market Pulse and OmniAI Studio, two desktop
applications.

This repository is developed within the framework of a four-month internship
at [GB News](https://www.gbnews.ch/) toward becoming a software engineer
specializing in AI.

## DPRMS

DPRMS is an ASP.NET Core Razor Pages application for acquiring data from APIs,
transforming it, and exporting the results. Data is stored in a local SQLite
database.

Run it from the repository root:

```powershell
dotnet run --project DPRMS\GBNews_PRJ1.csproj
```

See [DPRMS/README.md](./DPRMS/README.md) for prerequisites, features, and build
commands.

## LM Market Pulse

LM Market Pulse is an Avalonia time-series forecasting application. Enter at
least two values or download daily history from Yahoo Finance or CoinGecko for
a period of one month to one year.

The app provides closing-price, OHLC, and volume views, and supports a range of
stock indices, commodities, metals, and cryptocurrencies. Yahoo Finance data
and CoinGecko cryptocurrency history are supplied by their respective services;
lists and rankings are embedded and are not refreshed automatically.

Forecast models include linear regression, moving averages, Holt exponential
smoothing, ARIMA, Chronos-Bolt-Tiny, and optional technical indicators. Models
can run together, and the app displays individual projections, a simple
average, and a projected impulse. Forecast horizons range from 1 to 24 periods,
and results are estimates that do not account for seasonality.

Run it from the repository root:

```powershell
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

## OmniAI Studio

OmniAI Studio is a cross-platform Avalonia desktop application for organizing
local AI projects and experimenting with text, vision, audio, and image/video
workflows. Its interface is organized into five areas:

- **Projects**: create a local project, open an existing project folder, and
  select a recent project. A project contains a dedicated SQLite database and
  datalake.
- **Chat & vision**: list Ollama models, select a model, send prompts, preserve
  conversation context, clear chat history, and optionally provide an image to
  a vision model.
- **Models**: pull an Ollama model, download a model file by URL, choose a model
  family, optionally verify a downloaded file against an expected SHA-256
  digest, and inspect model files in the active project.
- **Datasets**: import documents, corpora, images, or audio files into the
  project's `datalake/datasets` directory and inspect imported files.
- **Audio** and **ComfyUI**: transcribe WAV/PCM audio locally with Whisper.net,
  or submit an exported ComfyUI API workflow JSON to a running ComfyUI server.

Each project is isolated on disk and uses the following local layout:

```text
<project>/
├── project.sqlite3
└── datalake/
    ├── raw_models/
    │   ├── llm/
    │   ├── vision/
    │   ├── audio/
    │   ├── image-video/
    │   ├── embeddings/
    │   └── other/
    ├── datasets/
    ├── checkpoints/
    └── outputs/
```

By default, newly created projects are stored under
`%LOCALAPPDATA%\OmniAI Studio\Projects`.

### Architecture

The solution is split into four projects:

- `OmniAI.Core`: domain models, DTOs, exceptions, and service interfaces.
- `OmniAI.Data`: Entity Framework Core/SQLite persistence and project workspace
  management.
- `OmniAI.Engines`: Ollama and ComfyUI HTTP clients, resumable HTTP model
  downloads with SHA-256 verification, and Whisper.net transcription.
- `OmniAI.Desktop`: Avalonia UI and CommunityToolkit.Mvvm view models.

The desktop application targets .NET 10 in the current project configuration.

### Local services and prerequisites

For the corresponding features to work, start the required local service:

- **Ollama**: available at `http://localhost:11434/`.
- **ComfyUI**: available at `http://localhost:8188/`.
- **Whisper.net**: a compatible Whisper GGML model and an accepted audio file
  are required. On Windows, CPU transcription may require the Microsoft Visual
  C++ Redistributable x64 and a processor/runtime compatible with AVX/AVX2
  (or the NoAvx runtime for unsupported machines).

Run it from the repository root:

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

Build and test the OmniAI Studio solution:

```powershell
dotnet build OmniAIStudio.slnx
dotnet test OmniAIStudio.slnx
```

The Ollama and ComfyUI integrations are functional at the client/workflow level,
but ComfyUI progress tracking and generated-image retrieval are not yet
implemented. Core contracts for LLamaSharp and ONNX inference are present, but
their concrete adapters are not yet implemented.

See [OmniAIStudio/README.md](./OmniAIStudio/README.md) for the full project
documentation, datalake layout, integrations, and current limitations.
