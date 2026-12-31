# OmniAI Studio: user guide

*[Français](fr/UserGuide.md) · [Description](Description.md)*

This guide goes from the first project to a chat, a dataset, a transcription, a picture and your own model.

## 1. Install, start and create a project

Take the installer of your system in [OmniAIStudio/Installation](../Installation/README.md): one file for Windows, Linux or macOS, which needs neither .NET nor administrator rights. Choose your language, click **Install**, then start OmniAI Studio from your desktop.

From the source code, with the .NET 11 SDK and from the root of the repository:

```
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

1. Accept the notice, then choose **FR** or **EN** at the top right.
2. In **Projects**, type a name and press **CREATE AND OPEN THE PROJECT**.
3. The name of the open project stays at the top right. **OPEN THE FOLDER** shows its files.

## 2. Get a model

Open **Models** and press **OPEN THE CATALOG…**.

![The catalog](images/catalog.png)

1. Search by name or use, or filter by family.
2. Read the memory needed. For a first try, *Qwen2.5 0.5B* is only 491 MB; for better answers, *Phi-4 mini* needs about 4 GB of free memory.
3. Leave the box about Ollama ticked, to use the model in the chat at once.
4. Press **ADD TO THE PROJECT**. If the download stops, press it again: it goes on.

For a file that is not in the catalog, open *Download another file from its address*, on the same tab.

## 3. Chat

Install [Ollama](https://ollama.com/download) once. Then, in **Chat & vision**:

1. Press **START OLLAMA**, and choose a model in the list.
2. Type your question and press **SEND**.
3. To ask about an image, choose a model that reads images, such as `gemma3:4b`, then **CHOOSE AN IMAGE…** (20 MB at most).
4. **ERASE THE CONVERSATION** starts again without the previous messages.

**CONFIGURATION…** changes the server and the answers.

![The configuration window](images/configuration.png)

| Setting | Advice |
| --- | --- |
| **Role of the assistant** | An instruction for the whole conversation, such as "answer in three sentences" |
| **Temperature** | 0.2 for facts, 0.8 or more for ideas |
| **Context** | Longer for long conversations; it uses more memory |
| **Start Ollama when OmniAI Studio opens** | Saves a click each day |

## 4. Prepare a dataset

![The Datasets tab](images/datasets.png)

1. Choose a **FILE…** or a **FOLDER…**, and the types of files to keep.
2. Give the name of a collection, and describe where the data comes from.
3. Choose whether the texts are cut into chunks, and the share of files for validation and test.
4. Press **IMPORT**. Your original files never change. The chunks are written in `chunks.jsonl`.

## 5. Transcribe a recording

1. In **Audio**, choose a Whisper model. **GET A MODEL…** opens the catalog: *small* is recommended for French.
2. Choose a WAV file. Its duration appears under the field.
3. Choose the spoken language and the format of the result, then press **TRANSCRIBE**.
4. **SAVE AS…** writes the text or the subtitles where you want.

## 6. Draw a picture

Start ComfyUI with at least one image model. In the **Image generation** tab, press **CHECK THE CONNECTION**, describe the picture, then press **GENERATE**.

![The settings of the drawing](images/comfyui-settings.png)

Keep the default values for a first picture. Use 512 × 512 for an SD 1.5 model and 1024 × 1024 for SDXL. To get the same picture again, clear the random seed and keep the same number.

## 7. Create your own model

Open **CREATION** and follow the five steps with **NEXT**. Example: a model that finds the subject of a message.

1. **Scenario**: choose *Text sorter*.
2. **Data**: choose a CSV file, then **CHECK**. One column holds the messages, another one their subject. Several hundred rows give a useful model.
3. **Training**: press **START THE TRAINING**. **STOP** cancels it; for the text writer, it keeps the best model found so far.
4. **Evaluation**: read the share of right answers on the examples kept aside, then **TRY** your own text.
5. **Use**: give a name such as `MessageSorter`, then **ADD TO THE PROJECT**.

![The evaluation of a text sorter](images/creation-evaluation.png)

- **A specialist**: choose a model of Ollama, write its role and a few examples. **CREATE IT IN OLLAMA** also makes it available in the chat.
- **A combined model**: click your models to add their boxes, then drag from an orange point to the next box. On a link, write the word that the answer must hold, or `other` for the remaining cases.
- **Later**: **TRAIN AGAIN OR CHANGE** makes a new version that keeps the earlier examples. **CARD** shows the versions and how to ask the model from another program, once you press **START THE SERVER**.

## 8. If something goes wrong

| What you see | What to do |
| --- | --- |
| Ollama is not found | Give the path of `ollama.exe` in **CONFIGURATION…** |
| The answer is very slow | Choose a smaller model, or shorten the context |
| The transcription repeats itself | Raise the temperature a little, or take a larger model |
| A created model is often wrong | Add examples, above all where it fails, then train it again |
| ComfyUI does not answer | Check that it runs at `http://127.0.0.1:8188` |
