# OmniAI Studio: description

*[Français](fr/Description.md) · [User guide](UserGuide.md)*

OmniAI Studio is a desktop workshop for artificial intelligence projects on your own computer. It chats with local models, installs them for you, prepares datasets, transcribes recordings, asks for pictures and creates your own models, and it files everything in projects. Nothing has to leave your computer.

![The Chat & vision tab](images/chat.png)

## One project, one folder

A project is an ordinary folder. It holds a SQLite database and one place for each kind of file: models, datasets, checkpoints and outputs. You can copy it, save it or move it like any other folder.

| Tab | What it does | What it needs |
| --- | --- | --- |
| **Projects** | Creates and opens the projects | Nothing |
| **Chat & vision** | Talks with a model, also about an image | Ollama or a compatible server |
| **Models** | Proposes, downloads and checks models | Internet |
| **Datasets** | Copies, sorts and cuts your documents | Nothing |
| **Audio** | Writes what is said in a recording | A Whisper model, from the catalog |
| **Image generation** | Draws pictures from a text | ComfyUI |
| **CREATION** | Creates models from your files, and combines them | Nothing; Ollama for the specialists |

## Chat: start in one click

**START OLLAMA** starts the local server and lists its models; there is no command to type. The **CONFIGURATION** window chooses the server and sets the answers: role of the assistant, temperature, variety of the words, length of the context and of the answer. It also proposes twelve models that Ollama installs with one button.

Other servers can answer in place of Ollama: LM Studio, Jan, GPT4All or llama.cpp on your computer, or the OpenAI and Mistral services online. The window warns you when a service receives your messages.

![The configuration: other models for Ollama](images/configuration-models.png)

## Models: a catalog that guides you

The catalog proposes 18 files: five micro models of Microsoft (Phi), then models of Alibaba, Meta, Google, Hugging Face, OpenAI (Whisper) and Nomic AI. For each one it shows the size, the memory needed, the license and the use, in plain words.

One button downloads the model into the project, checks its SHA-256 fingerprint and adds it to Ollama. An interrupted download goes on where it stopped.

![The model catalog](images/catalog.png)

## Datasets, audio and pictures: settings explained

In these three tabs, each setting has a line that says what it does and which value is usual.

- **Datasets** copies a file or a whole folder into a collection. It ignores duplicates, cuts the texts into chunks for a search or a training, and sets files aside for validation and test.
- **Audio** reads any WAV file, detects or uses the spoken language, translates into English if you ask, and writes a text, a text with times, or SRT and WebVTT subtitles.
- **Image generation** sends your description with its size, steps, fidelity, method and seed, follows the drawing and saves the pictures in the project. The drawing is made by ComfyUI. A ready workflow is included; you can use your own.

![The settings of a transcription and its result](images/audio-result.png)

## CREATION: your own models

Five steps lead from your files to a finished model: scenario, data, training, evaluation, use. The training runs on your computer, and a part of the data is kept aside to measure the model honestly.

| Model | What it does | Other programs can use it as |
| --- | --- | --- |
| **Text writer (small LM)** | Continues a text in the style of yours | ONNX, server |
| **Text sorter** | Puts a text in a category | ONNX, server |
| **Questions and answers** | Answers from your own list, or says that it does not know | Server |
| **Number prediction** | Finds a price or a duration from the other columns | ONNX, server |
| **Text groups** | Finds the subjects of your texts by itself | ONNX, server |
| **Specialist of a large model (LLM)** | Gives a role and examples to a model of Ollama | Ollama model, server |
| **Existing ONNX model** | Runs a .onnx file made elsewhere | Server |
| **Combined model** | Joins several models in a drawing | Server |

In a combined model, the answer of one model goes to the next, chooses which one answers, or counts as a vote.

![A combined model: a sorter chooses between a technician and a list of answers](images/creation-combined.png)

## Languages, technology and limits

The interface is in English and in French, with the **FR** and **EN** buttons of the header. Dark texts on light cards, under a midnight blue header, keep every label readable.

One [installer](../Installation/README.md) for each system, Windows, Linux and macOS, puts OmniAI Studio on your computer without .NET or administrator rights.

OmniAI Studio is written in C# with .NET 11, Avalonia, Entity Framework Core, SQLite, Whisper.net and ONNX Runtime.

- Ollama and ComfyUI are separate programs that you install yourself.
- The conversations are not saved.
- The answers of a small model can be wrong: check what matters. A text writer trained for a few minutes imitates a style, but knows no fact.
- The ComfyUI exchange is covered by automatic tests with a simulated server; it has not been tried yet with a real ComfyUI.
