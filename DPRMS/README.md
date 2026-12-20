# DPRMS

Application web de gestion de données, développée en C# avec ASP.NET Core Razor
Pages et SQLite. Elle permet d’acquérir des données depuis des API, de les
transformer et d’exporter les résultats.

## Fonctions

- **Comptes et espaces de travail** : inscription, connexion et espaces de travail individuels.
- **Acquisition** : création et exécution de requêtes HTTP; les réponses sont enregistrées et les tableaux JSON sont affichés.
- **Transformation** : jointures internes et gauches, filtres, agrégations (`SUM`, `AVG`, `COUNT`, `MIN`, `MAX`) et opérations sur des séries (calculs arithmétiques, somme cumulée, moyenne mobile et différence avec la ligne précédente).
- **Historique des données** : chaque transformation crée un nouveau jeu de données sans modifier la réponse d’acquisition d’origine.
- **Export** : export du jeu transformé le plus récent ou, à défaut, de la dernière acquisition, en JSON, XML ou CSV.
- **Interface** : parcours organisé en trois étapes, Acquisition, Transformation et Exploitation.

## Technologies

- C# et .NET 11
- ASP.NET Core Razor Pages et ASP.NET Core Identity
- Entity Framework Core et SQLite
- HTML et CSS

## Structure du projet

- `Pages/` : pages Razor, interface et logique serveur.
- `Data/` : modèles, contexte Entity Framework et initialisation du schéma.
- `App_Data/` : base SQLite locale (`gbnews.db`), créée au démarrage si nécessaire.
- `wwwroot/` : feuilles de style et ressources statiques.
- `Program.cs` : configuration des services, de l’authentification, de SQLite et du pipeline HTTP.
- `GBNews_PRJ1.csproj` : configuration et dépendances du projet.

## Prérequis

- SDK .NET 11.
- Connexion Internet pour envoyer des requêtes aux API externes.
- Sous Windows, runtime Microsoft Visual C++ Redistributable 2015–2022 pour
  l’architecture utilisée : [x64](https://aka.ms/vs/17/release/vc_redist.x64.exe)
  ou [x86](https://aka.ms/vs/17/release/vc_redist.x86.exe). Redémarrez
  l’application après l’installation.

## Installation et lancement

Depuis un terminal PowerShell :

```powershell
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
dotnet restore DPRMS\GBNews_PRJ1.csproj
dotnet run --project DPRMS\GBNews_PRJ1.csproj
```

Ouvrez l’adresse locale affichée dans le terminal. La base et les tables SQLite
sont créées au premier lancement. La configuration se trouve dans
`appsettings.json`; le chemin par défaut de la base est `App_Data/gbnews.db`.

Pour compiler le projet sans le lancer :

```powershell
dotnet build DPRMS\GBNews_PRJ1.csproj
```
