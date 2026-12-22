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

LM Market Pulse est une application Avalonia d’analyse et de prévision de
séries temporelles. Elle prend en charge la saisie manuelle, l’import de cours
Yahoo Finance et de cryptomonnaies CoinGecko, plusieurs horizons historiques,
ainsi que les vues cours, OHLC, volumes et graphiques.

Les fonctionnalités actuelles comprennent :

- catalogue intégré d’instruments et recherche ;
- données historiques mises en cache dans SQLite ;
- prévisions sur 1 à 24 périodes, pouvant être combinées : régression linéaire,
  moyenne mobile, EMA, Stochastic, MACD, RSI, Ichimoku, DMI, ADX, Holt,
  ARIMA (1,1,0) et Chronos-Bolt-Tiny ONNX ;
- prévisions depuis les valeurs absolues ou les variations en pourcentage ;
- graphiques Close, OHLC/barres ou chandeliers, volumes, volumes en pourcentage
  et indicateurs techniques ;
- moyenne mobile configurable et actualités propres à un instrument ;
- actualités financières mondiales Google News RSS ;
- détection de sous-jacents et analyse de sentiment lexical ou ONNX optionnelle.
- workspace CORPORATE avec données macroéconomiques téléchargeables et actions
  corporatives des instruments, enregistrées dans SQLite.

Sous Windows, les données de marché sont mises en cache dans
`%LOCALAPPDATA%\LMMarketPulse\market-data.sqlite3` et le modèle
Chronos-Bolt-Tiny dans `%LOCALAPPDATA%\LMMarketPulse\Models\`. Le modèle optionnel
de sentiment `Models/news-sentiment.onnx` est recherché séparément dans le
répertoire de sortie/déploiement de l’application.

Voir [LMMarketPulse/README.md](./LMMarketPulse/README.md) pour la documentation
complète, les modèles, les emplacements locaux, les prérequis et les commandes
de compilation.

Exécuter depuis la racine du dépôt :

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
