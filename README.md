# GBNEWS

Ce dépôt contient trois applications .NET 10 : DPRMS, une application web de
gestion de données, ainsi que LM et OmniAI Studio, deux applications de bureau.

## DPRMS

Application ASP.NET Core Razor Pages pour acquérir des données depuis des API,
les transformer et exporter les résultats. Les données sont stockées dans une
base SQLite locale.

Pour la lancer depuis la racine du dépôt :

```powershell
dotnet run --project DPRMS\GBNews_PRJ1.csproj
```

Voir [DPRMS/README.md](./DPRMS/README.md) pour les prérequis, les fonctions et
les commandes de compilation.

## LM

Application Avalonia de prévision de séries temporelles par régression linéaire.
Elle accepte une série d’au moins deux valeurs et prévoit de 1 à 24 périodes.
Les cours de clôture quotidiens de Boeing (BA) ou Citigroup (C) peuvent être
récupérés depuis Yahoo Finance pour des historiques de 1 mois à 1 an. Le modèle
extrapole une tendance linéaire et ne prend pas en compte la saisonnalité.

Pour la lancer depuis la racine du dépôt :

```powershell
dotnet run --project LM\LM.csproj
```

## OmniAI Studio

Application de bureau Avalonia pour gérer des projets et des modèles locaux.
Elle inclut des intégrations avec Ollama, ComfyUI et Whisper.net.

Pour la lancer depuis la racine du dépôt :

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

Voir [OmniAIStudio/README.md](./OmniAIStudio/README.md) pour les prérequis, les
fonctions et les commandes de test.
