# OmniAI Studio

*Languages: **English** · [Français](README.fr.md)*

**OmniAI Studio is a desktop workbench for local AI projects.** Organise your work into projects,
chat with local models (text and vision), download model files, build datasets, transcribe audio and
send image‑generation workflows — all on your own machine, talking to local **Ollama**, **ComfyUI**
and **Whisper.net**. It is cross‑platform, built in C# with Avalonia and .NET 11. *The interface is in French.*

![The Projects screen](Documents/images/projects.png)

## Features

- **Projets** (Projects) — create a project, open an existing folder, or pick a recent one. Every
  list shows the files of the active project.
- **Chat & vision** — talk to an Ollama model, with an optional image (up to 20 MB) for vision models.
- **Modèles** (Models) — download a model file from a URL, or install a model with Ollama.
- **Jeux de données** (Datasets) — copy documents, images or audio files into the project.
- **Audio** — transcribe a recording with Whisper.net.
- **ComfyUI** — send a workflow exported in API format.

Projects, downloads and datasets work **without** Ollama or ComfyUI.

## Technologies

- C# and .NET 11; Avalonia; CommunityToolkit.Mvvm;
- Entity Framework Core with SQLite;
- clients for Ollama, ComfyUI and Whisper.net.

The solution has four application projects and one test project.

## Build and run

In VS Code, run the **OmniAI Studio: Run** task, or from the repository root:

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

Build the solution (which also contains DPRMS and LM Market Pulse) and run the tests:

```powershell
dotnet build OmniAIStudio.slnx
dotnet test OmniAIStudio.slnx
```

### Prerequisites

- .NET 11 SDK.
- [Ollama](https://ollama.com/download) on port 11434, for chat and vision.
- ComfyUI on port 8188, for image generation.
- A Whisper GGML model and, on Windows, the Microsoft Visual C++ Redistributable x64, for transcription.

## Projects

- `src/OmniAI.Core` — domain models, DTOs and contracts.
- `src/OmniAI.Data` — EF Core / SQLite persistence and project workspace creation.
- `src/OmniAI.Engines` — resumable HTTP downloads with SHA‑256 verification, the Ollama and ComfyUI
  clients, and transcription with Whisper.net.
- `src/OmniAI.Desktop` — the Avalonia interface and CommunityToolkit.Mvvm ViewModels.
- `tests/OmniAI.Data.Tests` — tests for projects, downloads, HTTP clients and the main ViewModel.

## Project data

New projects are created by default in `%LOCALAPPDATA%\OmniAI Studio\Projects`. Each project holds a
`project.sqlite3` database and a datalake:

```text
<project>/
├── project.sqlite3
└── datalake/
    ├── raw_models/{llm,vision,audio,image-video,embeddings,other}/
    ├── datasets/
    ├── checkpoints/
    └── outputs/
```

## Integrations

- **Ollama** is contacted at `http://127.0.0.1:11434/` and **ComfyUI** at `http://127.0.0.1:8188/`.
  When either refuses a request, its explanation is shown in the window.
- **Chat** keeps the conversation context until it is cleared or the app is closed; an image is sent
  once and stays part of the conversation.
- **Model downloads** accept any HTTP(S) address (such as a `.gguf` or `.onnx` file); an optional
  SHA‑256 hash is checked before the file is added. An interrupted download resumes when the same URL
  and file name are used again (unfinished files end with `.partial`).
- **Transcription** runs on the CPU and accepts 16 kHz WAV/PCM files; try it with
  [ggml-tiny-q5_1.bin](https://huggingface.co/ggerganov/whisper.cpp/resolve/main/ggml-tiny-q5_1.bin)
  (31 MB). The processor must support AVX/AVX2 (use a NoAvx runtime otherwise).
- Downloads, answers and transcriptions can be cancelled with the **Annuler** button.

## Current limitations

- ComfyUI only returns the task identifier: progress tracking and retrieval of generated images are
  not implemented.
- Conversations are not saved.
- LLamaSharp and ONNX inference contracts are defined in Core, but their adapters are not implemented yet.
