# OmniAI Studio

*Langues : [English](README.md) · **Français***

**OmniAI Studio est un atelier de bureau pour vos projets d'IA locale.** Organisez votre travail en
projets, discutez avec des modèles locaux (texte et vision), téléchargez des fichiers de modèles,
constituez des jeux de données, transcrivez de l'audio et envoyez des workflows de génération
d'images — le tout sur votre machine, en dialoguant avec **Ollama**, **ComfyUI** et **Whisper.net**
en local. Multiplateforme, en C# avec Avalonia et .NET 11. *L'interface est en français.*

![L'écran Projets](Documents/images/projects.png)

## Fonctionnalités

- **Projets** — créez un projet, ouvrez un dossier existant ou choisissez un projet récent. Chaque
  liste affiche les fichiers du projet actif.
- **Chat & vision** — dialoguez avec un modèle Ollama, avec une image optionnelle (jusqu'à 20 Mo)
  pour les modèles de vision.
- **Modèles** — téléchargez un fichier de modèle depuis une URL, ou installez un modèle avec Ollama.
- **Jeux de données** — copiez des documents, des images ou des fichiers audio dans le projet.
- **Audio** — transcrivez un enregistrement avec Whisper.net.
- **ComfyUI** — envoyez un workflow exporté au format API.

Les projets, les téléchargements et les jeux de données fonctionnent **sans** Ollama ni ComfyUI.

## Technologies

- C# et .NET 11 ; Avalonia ; CommunityToolkit.Mvvm ;
- Entity Framework Core avec SQLite ;
- clients pour Ollama, ComfyUI et Whisper.net.

La solution comprend quatre projets d'application et un projet de tests.

## Compiler et lancer

Dans VS Code, lancez la tâche **OmniAI Studio: Run**, ou depuis la racine du dépôt :

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

Compiler la solution (qui contient aussi DPRMS et LM Market Pulse) et lancer les tests :

```powershell
dotnet build OmniAIStudio.slnx
dotnet test OmniAIStudio.slnx
```

### Prérequis

- Le SDK .NET 11.
- [Ollama](https://ollama.com/download) sur le port 11434, pour le chat et la vision.
- ComfyUI sur le port 8188, pour la génération d'images.
- Un modèle GGML Whisper et, sous Windows, le Microsoft Visual C++ Redistribuable x64, pour la transcription.

## Projets (code)

- `src/OmniAI.Core` — modèles du domaine, DTO et contrats.
- `src/OmniAI.Data` — persistance EF Core / SQLite et création des espaces de projet.
- `src/OmniAI.Engines` — téléchargements HTTP reprenables avec vérification SHA‑256, les clients
  Ollama et ComfyUI, et la transcription avec Whisper.net.
- `src/OmniAI.Desktop` — l'interface Avalonia et les ViewModels CommunityToolkit.Mvvm.
- `tests/OmniAI.Data.Tests` — tests des projets, des téléchargements, des clients HTTP et du ViewModel principal.

## Données des projets

Les nouveaux projets sont créés par défaut dans `%LOCALAPPDATA%\OmniAI Studio\Projects`. Chaque
projet contient une base `project.sqlite3` et un datalake :

```text
<projet>/
├── project.sqlite3
└── datalake/
    ├── raw_models/{llm,vision,audio,image-video,embeddings,other}/
    ├── datasets/
    ├── checkpoints/
    └── outputs/
```

## Intégrations

- **Ollama** est contacté sur `http://127.0.0.1:11434/` et **ComfyUI** sur `http://127.0.0.1:8188/`.
  Quand l'un refuse une requête, son explication s'affiche dans la fenêtre.
- **Chat** conserve le contexte de conversation jusqu'à son effacement ou la fermeture de
  l'application ; une image est envoyée une fois et reste dans la conversation.
- **Téléchargement de modèles** accepte toute adresse HTTP(S) (par exemple un fichier `.gguf` ou
  `.onnx`) ; un hachage SHA‑256 optionnel est vérifié avant l'ajout du fichier. Un téléchargement
  interrompu reprend si la même URL et le même nom de fichier sont réutilisés (les fichiers inachevés
  se terminent par `.partial`).
- **Transcription** s'exécute sur le CPU et accepte des fichiers WAV/PCM à 16 kHz ; essayez avec
  [ggml-tiny-q5_1.bin](https://huggingface.co/ggerganov/whisper.cpp/resolve/main/ggml-tiny-q5_1.bin)
  (31 Mo). Le processeur doit gérer AVX/AVX2 (sinon utilisez un runtime NoAvx).
- Les téléchargements, les réponses et les transcriptions s'annulent avec le bouton **Annuler**.

## Limites actuelles

- ComfyUI ne renvoie que l'identifiant de la tâche : le suivi de progression et la récupération des
  images générées ne sont pas implémentés.
- Les conversations ne sont pas enregistrées.
- Les contrats d'inférence LLamaSharp et ONNX sont définis dans Core, mais leurs adaptateurs ne sont
  pas encore implémentés.
