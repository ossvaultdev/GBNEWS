# OmniAI Studio

*Languages: **English** · [Français](README.fr.md)*

**OmniAI Studio is a desktop workbench for local AI projects.** Organise your work into projects,
chat with local models (text and vision), download model files, build datasets, transcribe audio and
send image‑generation workflows — all on your own machine, talking to local **Ollama**, **ComfyUI**
and **Whisper.net**. It is cross‑platform, built in C# with Avalonia and .NET 11. *The interface is
in French; the screens below are labelled in English.*

![The Projects screen](Documents/images/projects.png)

The window is a row of tabs — **Projets**, **Chat & vision**, **Modèles**, **Jeux de données**,
**Audio**, **ComfyUI** — over a header that always shows the active project (or *Aucun projet ouvert*,
"no project open"). Projects, downloads and datasets work **without** Ollama or ComfyUI; only chat,
model pulls and image generation need those services running.

## Projets — projects

A project is a self‑contained workspace: a local folder with its own `project.sqlite3` database and a
*datalake* of sub‑folders for models, datasets, checkpoints and outputs. From the **Projets** tab you
can:

- open a **recent project** from the drop‑down, or point OmniAI at any folder that contains a
  `project.sqlite3`;
- create a **new project** by name — OmniAI builds the folder, the database and the datalake tree.

Everything you download or import afterwards is filed inside the active project, so different lines of
work stay separate.

## Chat & vision — chat with a local model

Talk to an Ollama model, with an optional image for vision models.

- **Actualiser les modèles** lists the models installed in Ollama; pick one from the drop‑down.
- Type a prompt and press **Envoyer**; the reply is added to the conversation, which keeps its context
  until you press **Effacer la conversation** or close the app.
- For a vision model, attach an image (up to 20 MB) with **Choisir une image…**; it is sent once and
  stays part of the conversation.
- A running request can be stopped with **Annuler**. Ollama must be running on `localhost:11434`.

![Chat & vision: model picker, prompt box and optional image for vision models](Documents/images/chat.png)

## Modèles — local models

Bring model files into the active project's datalake, two ways:

- **Download a model file** from any direct HTTP(S) URL (such as a `.gguf` or `.onnx`): give the URL,
  a file name and a model family, and an optional **SHA‑256** that is checked before the file is kept.
  Downloads are resumable — an interrupted transfer continues when the same URL and file name are used
  again (unfinished files end with `.partial`), with a progress bar and an **Annuler** button.
- **Install from Ollama** by name (for example `llama3.2`, `qwen2.5:7b` or `llava`).

The files already present in the active project are listed below the forms.

![Modèles: download a model file by URL with SHA‑256, or pull one from Ollama](Documents/images/models.png)

## Jeux de données — datasets

Import documents, corpora, images or audio files into the project's `datasets` folder, so your source
material lives alongside the models and outputs. Pick a file with **Parcourir…** and **Importer** it;
the project's files are listed below.

![Jeux de données: import files into the project's datasets folder](Documents/images/datasets.png)

## Audio — transcription

Transcribe a recording locally with **Whisper.net**, on the CPU, with no network call.

- Choose a Whisper **GGML model** (`.bin`) — download one into the *audio* model family first, for
  example [ggml-tiny-q5_1.bin](https://huggingface.co/ggerganov/whisper.cpp/resolve/main/ggml-tiny-q5_1.bin)
  (31 MB).
- Choose a **16 kHz WAV/PCM** audio file and press **Transcrire**.
- The processor must support AVX/AVX2 (use a NoAvx runtime otherwise).

![Audio: pick a Whisper GGML model and a WAV file, then transcribe](Documents/images/audio.png)

## ComfyUI — image generation

Send an image‑generation workflow to a running ComfyUI. Start ComfyUI on `localhost:8188`, export a
workflow in **API format** (a `.json` file), choose it and press **Envoyer le workflow**. ComfyUI
currently returns the task identifier only; progress tracking and retrieval of the generated images
are not implemented yet.

![ComfyUI: submit a workflow exported in API format](Documents/images/comfyui.png)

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
- **Transcription** runs on the CPU and accepts 16 kHz WAV/PCM files.
- Downloads, answers and transcriptions can be cancelled with the **Annuler** button.

## Current limitations

- ComfyUI only returns the task identifier: progress tracking and retrieval of generated images are
  not implemented.
- Conversations are not saved.
- LLamaSharp and ONNX inference contracts are defined in Core, but their adapters are not implemented yet.
