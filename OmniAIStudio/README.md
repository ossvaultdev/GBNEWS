# OmniAI Studio

*Languages: **English** · [Français](README.fr.md)*

**OmniAI Studio is a desktop workshop for local AI projects.** Organise your work into projects, chat
with local models (text and vision), choose models in a catalog, prepare datasets, transcribe audio,
generate pictures and create your own models — on your own machine, with local **Ollama**, **ComfyUI** and **Whisper.net**. It is
cross‑platform, built in C# with Avalonia and .NET 11, in English and in French.

![The Projects screen](Documents/images/projects.png)

## Documents

| Document | English | Français |
| --- | --- | --- |
| Description, 3–4 pages | [Page](Documents/Description.md) · [PDF](Documents/Description.pdf) | [Page](Documents/fr/Description.md) · [PDF](Documents/fr/Description.pdf) |
| User guide, 4 pages | [Page](Documents/UserGuide.md) · [PDF](Documents/UserGuide.pdf) | [Page](Documents/fr/UserGuide.md) · [PDF](Documents/fr/UserGuide.pdf) |
| Installation | [Page](Installation/README.md) | [Page](Installation/README.fr.md) |
| Presentation | [PowerPoint](OmniAIStudio_Description_EN.pptx) · [PDF](OmniAIStudio_Description_EN.pdf) | [PowerPoint](OmniAIStudio_Description_FR.pptx) · [PDF](OmniAIStudio_Description_FR.pdf) |

## Install

One file installs OmniAI Studio, without .NET or administrator rights:
[Windows](Installation/WINDOWS/OmniAIStudioSetup.exe) ·
[Linux x64](Installation/LINUX/OmniAIStudioSetup) ·
[macOS Apple silicon](Installation/MACOS/OmniAIStudioSetup-AppleSilicon) ·
[macOS Intel](Installation/MACOS/OmniAIStudioSetup-Intel).
The [installation page](Installation/README.md) explains each step, the updates and the removal.

## The window

The window is a row of tabs — **Projects**, **Chat & vision**, **Models**, **Datasets**, **Audio**,
**Image generation**, **CREATION** — under a midnight blue header with the active project and the **FR** / **EN** buttons. The
language changes at once and is remembered. Projects, downloads and datasets work **without** Ollama or
ComfyUI.

## Projects

A project is a self‑contained workspace: a local folder with its own `project.sqlite3` database and a
*datalake* of sub‑folders for models, datasets, checkpoints and outputs. From the **Projects** tab you
can:

- open a **recent project** from the drop‑down, or point OmniAI at any folder that contains a
  `project.sqlite3`;
- create a **new project** by name — OmniAI builds the folder, the database and the datalake tree.

Everything you download or import afterwards is filed inside the active project, so different lines of
work stay separate.

## Chat & vision — chat with a local model

- **START OLLAMA** starts the local server and lists its models; **STOP** stops the server that the
  program started. No command to type.
- Choose a model, type a question and press **SEND**. The conversation keeps its context until **ERASE THE
  CONVERSATION** or the end of the program.
- For a model that reads images, add one (up to 20 MB) with **CHOOSE AN IMAGE…**.

![Chat & vision: Ollama started with one button, and an answer](Documents/images/chat.png)

**CONFIGURATION…** opens a window with:

- the server: Ollama, or a compatible one (LM Studio, Jan, GPT4All, llama.cpp, the OpenAI and Mistral
  services), its address, the path of the Ollama program, and an automatic start;
- the answers: role of the assistant, temperature, variety of the words (top‑p), length of the context and
  of the answer;
- twelve other models that Ollama installs with one button, from the Phi micro models of Microsoft to
  vision models.

![Configuration: the server and the answers](Documents/images/configuration.png)

![Configuration: other models for Ollama](Documents/images/configuration-models.png)

## Models — a catalog with a guided installation

**OPEN THE CATALOG…** proposes **18 files**: five Microsoft Phi micro models, and models of Alibaba, Meta,
Google, Hugging Face, OpenAI (Whisper) and Nomic AI. Each one shows its size, the memory needed, its license
and its use. **ADD TO THE PROJECT** downloads the file, checks its SHA‑256 and, if you want, adds it to Ollama
for the chat.

![The catalog: Microsoft Phi, Qwen, Llama, Gemma, Whisper…](Documents/images/catalog.png)

Another file (`.gguf`, `.onnx`…) can be downloaded from its address, with an optional SHA‑256. An interrupted
download goes on where it stopped.

![Models of the active project](Documents/images/models.png)

## Datasets

Copies a file or a whole folder into the project. Each setting is explained under its field:

- file types, subfolders, and duplicates ignored even under another name;
- a collection and a description, kept in `dataset.json`;
- texts cut into chunks, with their size and overlap, written in `chunks.jsonl`;
- the share of files set aside for validation and test.

![Datasets: what to import and where to store it](Documents/images/datasets.png)

![Datasets: the imported files and a preview](Documents/images/datasets-files.png)

## Audio — transcription

Transcribes a recording locally with **Whisper.net**, on the processor, with no network call.

- A Whisper model of the project, or a new one from the catalog with **GET A MODEL…**.
- Any WAV file, mono or stereo: it is converted automatically.
- Spoken language, format of the result (text, text with times, SRT or WebVTT subtitles), processor threads,
  temperature, helpful words and translation into English.
- The result is saved in the project, or elsewhere with **SAVE AS…**.

![Audio: the model and the recording](Documents/images/audio.png)

![Audio: the settings and a finished transcription](Documents/images/audio-result.png)

## Image generation — pictures with ComfyUI

Describe a picture and press **GENERATE**: the program sends the workflow, follows the drawing and saves the
pictures in the project. ComfyUI must run on your computer or on the network.

- **CHECK THE CONNECTION** tests the address and lists the image models.
- The text to image workflow of the program, or your own, exported with *Export (API)*.
- Description, what to avoid, size, number of pictures, steps, fidelity (CFG), change of the image (denoise),
  method (sampler), rhythm (scheduler) and seed.

![Image generation: the server, the workflow and the picture](Documents/images/comfyui.png)

![Image generation: the settings of the drawing](Documents/images/comfyui-settings.png)

## CREATION — your own models

Five steps — **scenario, data, training, evaluation, use** — lead from your files to a finished model. The
training runs on your computer, without any network, and a part of the data is kept aside to measure the
result.

![CREATION: the eight kinds of models](Documents/images/creation.png)

| Kind | Learns from | Gives |
| --- | --- | --- |
| **Text writer (small LM)** | Texts, at least 100,000 characters | A small transformer that continues a text, letter by letter |
| **Text sorter** | CSV: text, category | The category of a text, with a confidence |
| **Questions and answers** | CSV: question, answer | The answer of the nearest question, or "I do not know" |
| **Number prediction** | CSV: any columns | A number, with small decision trees |
| **Text groups** | CSV: text | The subject of a text, without prepared categories |
| **Specialist of a large model (LLM)** | A role and examples | A model of Ollama with one job; it can read images if the model does |
| **Existing ONNX model** | — | The values of any `.onnx` file with number or text inputs |
| **Combined model** | A drawing | Several models that work as one |

![CREATION: the measured quality and a try](Documents/images/creation-evaluation.png)

A **combined model** is drawn with boxes and links: the answer of a model goes to the next one, a word on a
link chooses the way, and a **VOTE** keeps the most frequent answer.

![CREATION: a sorter chooses between a technician and a list of answers](Documents/images/creation-combined.png)

Each model is saved in the project with its card (purpose, labels, versions, quality). You can try it, train it
again without losing what it knows, or delete it. Other programs use it in three ways:

- a standard **`.onnx`** file, for the text writer, the text sorter, the numbers and the groups;
- a **local REST server**, open to this computer only: `GET /models`, `POST /models/{name}`;
- **CREATE IT IN OLLAMA**, for a specialist.

![CREATION: the models of the project](Documents/images/creation-use.png)

## Technologies

- C# and .NET 11; Avalonia; CommunityToolkit.Mvvm;
- Entity Framework Core with SQLite;
- clients for Ollama, ComfyUI and Whisper.net;
- ONNX Runtime, to run the `.onnx` files. The training itself uses no other library.

The solution has four application projects and one test project.

## Build and run from the source code

In VS Code, run the **OmniAI Studio: Run** task, or from the repository root:

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

Build the solution (which also contains DPRM and LM Market Pulse) and run the tests:

```powershell
dotnet build OmniAIStudio.slnx
dotnet test OmniAIStudio.slnx
```

### Prerequisites

- .NET 11 SDK.
- [Ollama](https://ollama.com/download), for chat and vision.
- ComfyUI on port 8188, for image generation.
- A Whisper GGML model and, on Windows, the Microsoft Visual C++ Redistributable x64, for transcription.

## Projects

- `src/OmniAI.Core` — domain models, DTOs, contracts, and the training of the created models (`Creation`).
- `src/OmniAI.Data` — EF Core / SQLite persistence and project workspace creation.
- `src/OmniAI.Engines` — resumable HTTP downloads with SHA‑256 verification, the Ollama and ComfyUI
  clients, transcription with Whisper.net, ONNX Runtime, and the server of the created models.
- `src/OmniAI.Desktop` — the Avalonia interface and CommunityToolkit.Mvvm ViewModels.
- `Installation` — the installers for Windows, Linux and macOS.
- `tests/OmniAI.Data.Tests` — tests for projects, downloads, the catalog, datasets, audio, HTTP clients,
  the created models, their ONNX files and their server, and the languages.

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
    ├── created_models/<name>/{card.json,README.md,<name>.model,<name>.onnx}
    └── outputs/
```

## Integrations

- By default, **Ollama** is contacted at `http://127.0.0.1:11434/` and **ComfyUI** at
  `http://127.0.0.1:8188/`. Both addresses can be changed.
  When either refuses a request, its explanation is shown in the window.
- **Chat** keeps the conversation context until it is cleared or the app is closed; an image is sent
  once and stays part of the conversation.
- **Model downloads** accept any HTTP(S) address (such as a `.gguf` or `.onnx` file); an optional
  SHA‑256 hash is checked before the file is added. An interrupted download resumes when the same URL
  and file name are used again (unfinished files end with `.partial`).
- **Transcription** runs on the CPU, which must support AVX/AVX2.
- Downloads, answers and transcriptions can be cancelled with the **CANCEL** button.

## Current limitations

- The exchange with ComfyUI is covered by tests with a simulated server; it has not been tried yet with a real
  ComfyUI.
- Conversations are not saved.
- The LLamaSharp inference contract is defined in Core, but its adapter is not implemented yet.
- A text writer trained for a few minutes imitates the look of its texts; it knows no fact and often writes
  words that do not exist. For real answers, use a specialist of a large model.
