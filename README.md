# GBNEWS

## LM

Application de bureau multiplateforme en C# avec Avalonia (.NET 10). Elle
propose une prévision de série temporelle par régression linéaire : saisissez au
moins deux valeurs, puis choisissez un horizon de 1 à 24 périodes. Les nombres
peuvent être séparés par des points-virgules, des virgules ou des retours à la
ligne. Avec des décimales françaises, utilisez le point-virgule comme séparateur.
L’application peut aussi télécharger des cours de clôture quotidiens depuis
Yahoo Finance pour Boeing (BA) ou Citigroup (C), sur une période de 1 mois à 1 an.
Ce modèle de démonstration extrapole la tendance et ne modélise pas la saisonnalité.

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
