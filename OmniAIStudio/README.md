# OmniAI Studio

A cross-platform desktop application developed in C# with Avalonia. The
solution targets .NET 11 and includes four application projects and one test
project. It uses CommunityToolkit.Mvvm, Entity Framework Core with SQLite, and
clients for Ollama, ComfyUI, and Whisper.net.

## Launch

In VS Code, run the **OmniAI Studio: Run** task, or run the following command
from the repository root:

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

Build the solution:

```powershell
dotnet build OmniAIStudio.slnx
```

Run the tests:

```powershell
dotnet test OmniAIStudio.slnx
```

## Projects

- `src/OmniAI.Core`: domain models, DTOs, and contracts.
- `src/OmniAI.Data`: EF Core/SQLite persistence and project workspace creation.
- `src/OmniAI.Engines`: resumable HTTP downloads with SHA-256 verification,
  Ollama and ComfyUI clients, and transcription with Whisper.net.
- `src/OmniAI.Desktop`: Avalonia interface and CommunityToolkit.Mvvm ViewModels.
- `tests/OmniAI.Data.Tests`: tests for projects, downloads, HTTP clients, and the
  main ViewModel.

## Project data

New projects are created by default in
`%LOCALAPPDATA%\OmniAI Studio\Projects`. Each project contains a
`project.sqlite3` database and a datalake organized as follows:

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

## Integrations and current limitations

Ollama uses `http://127.0.0.1:11434/`, and ComfyUI uses
`http://127.0.0.1:8188/`. Chat preserves conversation context and can send an
image to an Ollama vision model. Ollama can download a model from its name.
`.gguf` and `.onnx` files can be downloaded by URL; their SHA-256 hashes can be
verified before they are added to the datalake. An interrupted download resumes
when the same URL and file name are used again. Downloads, answers, and
transcriptions can be cancelled.

The Audio tab uses Whisper.net on the CPU. It requires a Whisper GGML model and
a 16 kHz WAV/PCM audio file. On Windows,
Whisper CPU requires the Microsoft Visual C++ Redistributable x64 runtime and
an AVX/AVX2-compatible processor. Use a NoAvx runtime on incompatible machines.

The ComfyUI tab sends a JSON workflow to the `/prompt` endpoint and displays
the task identifier. Progress tracking and retrieval of generated images are
not implemented. Local LLamaSharp and ONNX inference contracts are defined in
Core; their adapters have not yet been implemented.
