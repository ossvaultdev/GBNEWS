# OmniAI Studio

Application desktop multiplateforme C# / Avalonia, structurée en quatre
projets. La solution cible .NET 10 et utilise CommunityToolkit.Mvvm, EF Core
SQLite et des clients HTTP pour les moteurs locaux.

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

## Projets

- `src/OmniAI.Core` : domaine, DTOs et contrats indépendants de l'interface.
- `src/OmniAI.Data` : persistance EF Core / SQLite et création des espaces projet.
- `src/OmniAI.Engines` : téléchargement HTTP reprenable avec vérification SHA-256,
  client Ollama et client ComfyUI.
- `src/OmniAI.Desktop` : interface Avalonia et ViewModels CommunityToolkit.Mvvm.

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
dépendances. Les contrats d'inférence locale LLamaSharp, Whisper.net et ONNX
sont définis dans Core, mais leurs adaptateurs concrets et leurs dépendances
spécifiques aux plateformes ne sont pas encore intégrés. Les workflows de
modèle, d'audio et de génération restent à implémenter.
