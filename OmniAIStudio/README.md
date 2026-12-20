# OmniAI Studio

Application de bureau multiplateforme développée en C# avec Avalonia. La
solution cible .NET 11 et comprend quatre projets applicatifs et un projet de
tests. Elle utilise CommunityToolkit.Mvvm, Entity Framework Core avec SQLite et
des clients pour Ollama, ComfyUI et Whisper.net.

## Lancement

Dans VS Code, lancez la tâche **OmniAI Studio: Run**, ou exécutez depuis la
racine du dépôt :

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

Compiler la solution :

```powershell
dotnet build OmniAIStudio.slnx
```

Exécuter les tests :

```powershell
dotnet test OmniAIStudio.slnx
```

## Projets

- `src/OmniAI.Core` : modèles de domaine, DTO et contrats.
- `src/OmniAI.Data` : persistance EF Core / SQLite et création des espaces projet.
- `src/OmniAI.Engines` : téléchargement HTTP reprenable avec vérification SHA-256,
  clients Ollama et ComfyUI, et transcription avec Whisper.net.
- `src/OmniAI.Desktop` : interface Avalonia et ViewModels CommunityToolkit.Mvvm.
- `tests/OmniAI.Data.Tests` : tests de création, d’ouverture et d’import de fichiers.

## Données des projets

Les nouveaux projets sont créés par défaut dans
`%LOCALAPPDATA%\OmniAI Studio\Projects`. Chaque projet contient une base
`project.sqlite3` et un datalake organisé ainsi :

```text
<projet>/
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

## Intégrations et limites actuelles

Ollama utilise `http://localhost:11434/` et ComfyUI utilise
`http://localhost:8188/`. Le chat conserve le contexte de la conversation et
peut envoyer une image à un modèle de vision Ollama. Ollama peut télécharger
un modèle à partir de son nom. Les fichiers `.gguf` et `.onnx` peuvent être
téléchargés par URL; leur SHA-256 peut être vérifié avant leur ajout au datalake.

L’onglet Audio utilise Whisper.net sur CPU. Il nécessite un modèle Whisper GGML
et un fichier audio pris en charge par Whisper.cpp (WAV/PCM recommandé). Sous
Windows, Whisper CPU nécessite le runtime Microsoft Visual C++ Redistributable
x64 et un processeur compatible AVX/AVX2. Utilisez un runtime NoAvx sur les
machines non compatibles.

L’onglet ComfyUI envoie un workflow JSON au point d’accès `/prompt` et affiche
l’identifiant de tâche. Le suivi de progression et la récupération des images
générées ne sont pas implémentés. Les contrats d’inférence locale LLamaSharp et
ONNX sont définis dans Core; leurs adaptateurs ne sont pas encore implémentés.
