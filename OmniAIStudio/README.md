# OmniAI Studio

Application desktop multiplateforme C# / Avalonia, structurée en quatre
projets fonctionnels et un projet de tests. La solution cible .NET 10 et utilise
CommunityToolkit.Mvvm, EF Core SQLite et des clients pour les moteurs locaux.

## Démarrer avec VS Code

Ouvrir le dépôt dans VS Code, puis lancer la tâche **OmniAI Studio: Run** ou
exécuter depuis la racine du dépôt :

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

Compiler toute la solution :

```powershell
dotnet build OmniAIStudio.slnx
```

Exécuter les tests du datalake et des espaces projet :

```powershell
dotnet test OmniAIStudio.slnx
```

## Projets

- `src/OmniAI.Core` : domaine, DTOs et contrats indépendants de l'interface.
- `src/OmniAI.Data` : persistance EF Core / SQLite et création des espaces projet.
- `src/OmniAI.Engines` : téléchargement HTTP reprenable avec vérification SHA-256,
  client conversationnel/vision Ollama, client ComfyUI et transcription Whisper.net.
- `src/OmniAI.Desktop` : interface Avalonia et ViewModels CommunityToolkit.Mvvm.
- `tests/OmniAI.Data.Tests` : tests de création, ouverture et import de fichiers.

Les nouveaux projets sont créés par défaut sous
`%LOCALAPPDATA%\OmniAI Studio\Projects`. Chacun possède sa base
`project.sqlite3` et cette structure locale :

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

Ollama est configuré sur `http://localhost:11434/` et ComfyUI sur
`http://localhost:8188/`; leurs clients sont enregistrés dans l'injection de
dépendances. Le chat conserve le contexte de la conversation et permet
d'envoyer une image à un modèle de vision Ollama. Ollama peut aussi télécharger
un modèle à partir de son nom. Les fichiers modèles `.gguf`/`.onnx` sont
téléchargeables par URL directe; le SHA-256 peut être vérifié avant de les
ajouter au datalake.

L'onglet Audio utilise Whisper.net sur CPU. Il faut fournir un modèle Whisper
GGML et un fichier audio pris en charge par Whisper.cpp (WAV/PCM recommandé).
Sur Windows, Whisper CPU requiert le runtime Microsoft Visual C++ Redistributable
x64 et un processeur compatible AVX/AVX2 (utilisez un runtime NoAvx sur les
machines plus anciennes).
L'onglet ComfyUI envoie un workflow JSON au point d'accès `/prompt` et affiche
l'identifiant de tâche retourné. Le suivi de progression et la récupération des
images générées ne sont pas encore implémentés. Les contrats d'inférence locale
LLamaSharp et ONNX sont définis dans Core, mais leurs adaptateurs concrets
restent à développer.
