# GBNEWS

## LM

Application de bureau multiplateforme en C# avec Avalonia (.NET 10). Le projet
contient un écran d'accueil de base pour démarrer le développement de l'interface.

Pour la lancer depuis la racine du dépôt :

```powershell
dotnet run --project LM\LM.csproj
```

## OmniAI Studio

Application Avalonia avec projets locaux SQLite, chat/vision Ollama, gestion et
téléchargement de modèles, import de datasets, transcription audio Whisper et
envoi de workflows ComfyUI. Pour la lancer :

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

Voir [OmniAIStudio/README.md](./OmniAIStudio/README.md) pour les prérequis, les
fonctionnalités et les commandes de test.
