# OmniAI Studio

*Langues : [English](README.md) · **Français***

**OmniAI Studio est un atelier de bureau pour les projets d'IA locaux.** Organisez votre travail en
projets, discutez avec des modèles locaux (texte et vision), téléchargez des fichiers de modèles,
constituez des jeux de données, transcrivez de l'audio et envoyez des workflows de génération
d'images — le tout sur votre machine, en dialoguant avec **Ollama**, **ComfyUI** et **Whisper.net**
en local. Multiplateforme, en C# avec Avalonia et .NET 11. *L'interface est en français.*

![L'écran Projets](Documents/images/projects.png)

La fenêtre est une barre d'onglets — **Projets**, **Chat & vision**, **Modèles**, **Jeux de
données**, **Audio**, **ComfyUI** — au‑dessus d'un en‑tête qui affiche toujours le projet actif (ou
*Aucun projet ouvert*). Les projets, téléchargements et jeux de données fonctionnent **sans** Ollama
ni ComfyUI ; seuls le chat, l'installation de modèles et la génération d'images ont besoin de ces
services.

## Projets

Un projet est un espace de travail autonome : un dossier local avec sa propre base `project.sqlite3`
et un *datalake* de sous‑dossiers pour les modèles, les jeux de données, les points de contrôle et
les sorties. Depuis l'onglet **Projets**, vous pouvez :

- ouvrir un **projet récent** depuis la liste déroulante, ou pointer OmniAI vers n'importe quel
  dossier contenant un `project.sqlite3` ;
- créer un **nouveau projet** par son nom — OmniAI construit le dossier, la base et l'arborescence du
  datalake.

Tout ce que vous téléchargez ou importez ensuite est rangé dans le projet actif : vos différents
chantiers restent séparés.

## Chat & vision — discuter avec un modèle local

Dialoguez avec un modèle Ollama, avec une image optionnelle pour les modèles vision.

- **Actualiser les modèles** liste les modèles installés dans Ollama ; choisissez‑en un dans la liste.
- Saisissez une instruction et cliquez **Envoyer** ; la réponse s'ajoute à la conversation, qui
  conserve son contexte jusqu'à **Effacer la conversation** ou la fermeture de l'application.
- Pour un modèle vision, joignez une image (jusqu'à 20 Mo) avec **Choisir une image…** ; elle est
  envoyée une fois et reste dans la conversation.
- Une requête en cours s'arrête avec **Annuler**. Ollama doit tourner sur `localhost:11434`.

![Chat & vision : choix du modèle, zone de saisie et image optionnelle pour les modèles vision](Documents/images/chat.png)

## Modèles — modèles locaux

Amenez des fichiers de modèles dans le datalake du projet actif, de deux façons :

- **Télécharger un fichier modèle** depuis n'importe quelle URL directe HTTP(S) (par exemple un
  `.gguf` ou `.onnx`) : donnez l'URL, un nom de fichier et une famille de modèle, et un **SHA‑256**
  optionnel vérifié avant de conserver le fichier. Les téléchargements sont reprenables — un transfert
  interrompu repart avec la même URL et le même nom de fichier (les fichiers inachevés finissent en
  `.partial`), avec une barre de progression et un bouton **Annuler**.
- **Installer depuis Ollama** par son nom (par exemple `llama3.2`, `qwen2.5:7b` ou `llava`).

Les fichiers déjà présents dans le projet actif sont listés sous les formulaires.

![Modèles : télécharger un fichier modèle par URL avec SHA‑256, ou l'installer depuis Ollama](Documents/images/models.png)

## Jeux de données

Importez des documents, corpus, images ou fichiers audio dans le dossier `datasets` du projet, pour
garder votre matière première à côté des modèles et des sorties. Choisissez un fichier avec
**Parcourir…** et **Importer**‑le ; les fichiers du projet sont listés en dessous.

![Jeux de données : importer des fichiers dans le dossier datasets du projet](Documents/images/datasets.png)

## Audio — transcription

Transcrivez un enregistrement en local avec **Whisper.net**, sur le processeur, sans appel réseau.

- Choisissez un **modèle GGML** Whisper (`.bin`) — téléchargez‑en un d'abord dans la famille de
  modèles *audio*, par exemple
  [ggml-tiny-q5_1.bin](https://huggingface.co/ggerganov/whisper.cpp/resolve/main/ggml-tiny-q5_1.bin)
  (31 Mo).
- Choisissez un fichier audio **WAV/PCM à 16 kHz** et cliquez **Transcrire**.
- Le processeur doit gérer AVX/AVX2 (sinon utilisez un runtime NoAvx).

![Audio : choisir un modèle GGML Whisper et un fichier WAV, puis transcrire](Documents/images/audio.png)

## ComfyUI — génération d'images

Envoyez un workflow de génération d'images à un ComfyUI en marche. Démarrez ComfyUI sur
`localhost:8188`, exportez un workflow au **format API** (un fichier `.json`), choisissez‑le et
cliquez **Envoyer le workflow**. ComfyUI ne renvoie pour l'instant que l'identifiant de la tâche ; le
suivi de progression et la récupération des images générées ne sont pas encore implémentés.

![ComfyUI : envoyer un workflow exporté au format API](Documents/images/comfyui.png)

## Technologies

- C# et .NET 11 ; Avalonia ; CommunityToolkit.Mvvm ;
- Entity Framework Core avec SQLite ;
- clients pour Ollama, ComfyUI et Whisper.net.

La solution compte quatre projets d'application et un projet de tests.

## Compiler et lancer

Dans VS Code, lancez la tâche **OmniAI Studio: Run**, ou depuis la racine du dépôt :

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

Compilez la solution (qui contient aussi DPRMS et LM Market Pulse) et lancez les tests :

```powershell
dotnet build OmniAIStudio.slnx
dotnet test OmniAIStudio.slnx
```

### Prérequis

- Le SDK .NET 11.
- [Ollama](https://ollama.com/download) sur le port 11434, pour le chat et la vision.
- ComfyUI sur le port 8188, pour la génération d'images.
- Un modèle GGML Whisper et, sous Windows, le Microsoft Visual C++ Redistributable x64, pour la transcription.

## Projets (code)

- `src/OmniAI.Core` — modèles du domaine, DTO et contrats.
- `src/OmniAI.Data` — persistance EF Core / SQLite et création de l'espace de travail du projet.
- `src/OmniAI.Engines` — téléchargements HTTP reprenables avec vérification SHA‑256, les clients
  Ollama et ComfyUI, et la transcription avec Whisper.net.
- `src/OmniAI.Desktop` — l'interface Avalonia et les ViewModels CommunityToolkit.Mvvm.
- `tests/OmniAI.Data.Tests` — tests des projets, téléchargements, clients HTTP et du ViewModel principal.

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
- **Le chat** conserve le contexte de la conversation jusqu'à son effacement ou la fermeture de
  l'application ; une image est envoyée une fois et reste dans la conversation.
- **Les téléchargements de modèles** acceptent toute adresse HTTP(S) (par exemple un `.gguf` ou
  `.onnx`) ; un SHA‑256 optionnel est vérifié avant l'ajout du fichier. Un téléchargement interrompu
  reprend avec la même URL et le même nom de fichier (fichiers inachevés en `.partial`).
- **La transcription** tourne sur le processeur et accepte les fichiers WAV/PCM à 16 kHz.
- Les téléchargements, réponses et transcriptions s'annulent avec le bouton **Annuler**.

## Limites actuelles

- ComfyUI ne renvoie que l'identifiant de la tâche : le suivi de progression et la récupération des
  images générées ne sont pas implémentés.
- Les conversations ne sont pas sauvegardées.
- Les contrats d'inférence LLamaSharp et ONNX sont définis dans Core, mais leurs adaptateurs ne sont
  pas encore implémentés.
