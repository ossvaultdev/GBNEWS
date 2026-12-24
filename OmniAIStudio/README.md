# OmniAI Studio

A cross-platform desktop application developed in C# with Avalonia. The
solution targets .NET 11 and includes four application projects and one test
project. It uses CommunityToolkit.Mvvm, Entity Framework Core with SQLite, and
clients for Ollama, ComfyUI, and Whisper.net.

## Features

- **Projets** (Projects): create a project, open an existing folder, or choose a
  recent project. The lists always show the files of the active project.
- **Chat & vision**: talk to an Ollama model, with an optional image (up to
  20 MB) for vision models.
- **Modèles** (Models): download a model file from a URL or install a model with
  Ollama.
- **Jeux de données** (Datasets): copy documents, images, or audio files into the
  project.
- **Audio**: transcribe a recording on your computer with Whisper.net.
- **ComfyUI**: send a workflow exported in API format.

The interface is in French.

## Prerequisites

- .NET 11 SDK.
- [Ollama](https://ollama.com/download) running on port 11434, for chat and vision.
- ComfyUI running on port 8188, for image generation.
- A Whisper GGML model and, on Windows, the Microsoft Visual C++ Redistributable
  x64, for transcription.

Projects, downloads, and datasets work without Ollama or ComfyUI.

## Launch

In VS Code, run the **OmniAI Studio: Run** task, or run the following command
from the repository root:

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

Build the solution, which also contains DPRMS and LM Market Pulse:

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

## Integrations

**Ollama** is contacted at `http://127.0.0.1:11434/` and **ComfyUI** at
`http://127.0.0.1:8188/`. When either one refuses a request, its explanation is
shown in the window.

**Chat** keeps the conversation context until it is cleared or the application is
closed. An image is sent once and stays part of the conversation.

**Model downloads** accept any HTTP or HTTPS address, such as a `.gguf` or `.onnx`
file. An optional SHA-256 hash is checked before the file is added to the project.
An interrupted or cancelled download resumes when the same URL and file name are
used again; it restarts from the beginning if the file has changed on the server.
Unfinished files end with `.partial` and are not listed.

**Transcription** runs on the CPU and only accepts 16 kHz WAV/PCM files. You can
test it with
[ggml-tiny-q5_1.bin](https://huggingface.co/ggerganov/whisper.cpp/resolve/main/ggml-tiny-q5_1.bin)
(31 MB), downloaded with the `audio` family. The processor must support AVX/AVX2;
use a NoAvx runtime on incompatible machines.

Downloads, answers, and transcriptions can be cancelled with the **Annuler**
button.

## Current limitations

- ComfyUI only returns the task identifier: progress tracking and retrieval of
  generated images are not implemented.
- Conversations are not saved.
- LLamaSharp and ONNX inference contracts are defined in Core, but their adapters
  have not been implemented.
