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

## LM Market Pulse

LM Market Pulse est une application Avalonia de prévision de séries temporelles
par régression linéaire.
Elle permet de saisir une série d’au moins deux valeurs ou de récupérer des cours
de clôture quotidiens depuis Yahoo Finance, sur une période de 1 mois à 1 an.
Les marchés proposés sont le Dow Jones 30, le Nasdaq-100 (101 titres, incluant
les deux classes d’actions Alphabet), le SMI (20), le CAC 40, le DAX 40, le FTSE
100, le FTSE MIB (40), les métaux précieux (or, argent, platine et palladium)
et les matières premières (pétrole brut WTI, Brent, gaz naturel, charbon et
uranium). Le charbon est représenté par un ETF et l’uranium par un fonds
d’uranium physique, faute de séries historiques exploitables pour leurs contrats
à terme dans Yahoo Finance. La liste des instruments peut être filtrée par nom
ou symbole. Les constituants sont embarqués et ne sont pas actualisés
automatiquement.
Le modèle extrapole une tendance linéaire sur 1 à 24 périodes et ne tient pas
compte de la saisonnalité.

Pour la lancer depuis la racine du dépôt :

```powershell
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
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
