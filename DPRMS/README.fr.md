# DPRMS — Data Product Refined Management

*Langues : [English](README.md) · **Français***

**DPRMS transforme des données d'API web éparses en jeux de données propres et prêts à l'emploi.**
Récupérez des données depuis n'importe quelle API HTTP, affinez‑les avec des jointures, des filtres,
des agrégations et des calculs de séries, puis exportez le résultat en JSON, XML ou CSV. C'est une
application web en C#, construite avec ASP.NET Core Razor Pages et SQLite, organisée autour d'un
flux simple en trois étapes : **Acquisition → Transformation → Exploitation**.

![La page d'accueil de DPRMS](Documents/images/home.png)

Chaque utilisateur se connecte, travaille dans des espaces de travail privés et conserve l'historique
complet de chaque étape — une transformation n'écrase jamais les données dont elle est issue.

![Un espace de travail, avec la barre des trois étapes](Documents/images/workspace.png)

## Ce qu'il fait

- **Comptes et espaces de travail** — inscription, connexion et espaces privés. Chaque utilisateur
  ne voit que les siens, et l'espace actif est mémorisé. Un bouton **Connexion de test automatique**
  ouvre un espace `TEST` prêt à l'emploi, sans mot de passe, dans les versions Debug (et en Release
  uniquement en environnement Development — ne mettez jamais une version Debug en ligne).
- **Acquisition** — enregistrez des requêtes HTTP(S) (`GET`, `POST`, `PUT`, `DELETE`) avec leurs
  en‑têtes et paramètres, puis exécutez‑les une par une ou toutes ensemble. Les réponses sont
  stockées et les tables JSON affichées.
- **Transformation** — jointures internes et gauches, filtres, agrégations (`SUM`, `AVG`, `COUNT`,
  `MIN`, `MAX`) et opérations de séries (calcul arithmétique, somme cumulée, moyenne mobile,
  différence avec la ligne précédente). Chaque transformation crée un **nouveau jeu de données** et
  laisse l'original intact.
- **Exploitation** — exportez le dernier jeu transformé, ou la dernière acquisition, en **JSON, XML
  ou CSV**. Le bouton **DATABASE** télécharge le jeu de données sous forme de fichier JSON.

## Technologies

- C# et .NET 11
- ASP.NET Core Razor Pages et ASP.NET Core Identity
- Entity Framework Core et SQLite
- HTML et CSS (Bootstrap)

## Compiler et lancer

```powershell
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
dotnet restore DPRMS\GBNews_PRJ1.csproj
dotnet run --project DPRMS\GBNews_PRJ1.csproj
```

Ouvrez l'adresse affichée dans le terminal (`http://localhost:5167` par défaut), créez un compte
puis un espace de travail. Les mots de passe font au moins 8 caractères avec une majuscule, une
minuscule et un chiffre ; les noms d'espace utilisent 4 à 15 lettres, chiffres, `-` ou `_`. La base
SQLite et ses tables sont créées au premier lancement (`App_Data/gbnews.db` par défaut, réglé dans
`appsettings.json`).

Compiler sans lancer :

```powershell
dotnet build DPRMS\GBNews_PRJ1.csproj
```

### Prérequis

- Le SDK .NET 11.
- Une connexion Internet, pour envoyer les requêtes aux API externes.
- Sous Windows, le runtime Microsoft Visual C++ 2015–2022 Redistribuable
  ([x64](https://aka.ms/vs/17/release/vc_redist.x64.exe) ou
  [x86](https://aka.ms/vs/17/release/vc_redist.x86.exe)) ; redémarrez l'application après l'installation.

## Bon à savoir

- Une réponse peut contenir jusqu'à 2 millions de caractères, et une requête expire après 30 secondes.
- Quand toutes les requêtes d'un lot sont des `GET`, jusqu'à quatre s'exécutent en même temps ;
  sinon, elles s'enchaînent une à une.
- Les corps de requête ne sont pas encore pris en charge : `POST` et `PUT` sont envoyés sans contenu.
- Le résultat d'une jointure ou d'une transformation est limité à 50 000 lignes ; les pages
  prévisualisent les 100 premières lignes, tandis que les exports les contiennent toutes.
- Les champs **Valid key**, **Start key** et **End key** sont enregistrés avec une requête mais pas
  encore utilisés.

## Sécurité

Les en‑têtes de requête — y compris toute clé d'API ou jeton — sont stockés **en clair** dans la
base SQLite locale. `App_Data/` est ignoré par Git : ne le partagez pas et ne le publiez pas.

## Structure du projet

- `Pages/` — pages Razor, interface et logique côté serveur.
- `Data/` — modèles, contexte Entity Framework et initialisation du schéma.
- `App_Data/` — la base SQLite locale (`gbnews.db`), créée au démarrage si nécessaire.
- `wwwroot/` — feuilles de style et ressources statiques.
- `Program.cs` — services, authentification, SQLite et le pipeline HTTP.
- `GBNews_PRJ1.csproj` — configuration du projet et dépendances.
