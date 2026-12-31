# DPRMS — Data Product Refined Management

*Langues : [English](README.md) · **Français***

**DPRMS transforme des données d'API web éparpillées en jeux de données propres et prêts à l'emploi.**
Acquérez des données depuis n'importe quelle API HTTP, affinez‑les par des jointures, des filtres,
des agrégations et des calculs de séries, puis exportez le résultat en JSON, XML ou CSV. C'est une
application web en C#, bâtie avec ASP.NET Core Razor Pages et SQLite, organisée autour d'un flux
simple en trois étapes : **Acquisition → Transformation → Exploitation**.

![La page d'accueil de DPRMS](Documents/images/home.png)

Chaque utilisateur se connecte, travaille dans des espaces privés et conserve tout l'historique de
chaque étape — une transformation n'écrase jamais les données dont elle est issue.

## Le flux en trois étapes

Un **espace de travail** est un produit de données. On y avance en trois étapes, présentées sous
forme de barre d'outils en haut de chaque page ; chaque étape débloque la suivante :

1. **Acquisition** — collecter des données brutes en appelant des API web.
2. **Transformation** — affiner ces données en jeux de données dérivés.
3. **Exploitation** — exporter le résultat dans le format attendu par vos applications.

Les étapes sont séquentielles : la **Transformation** s'ouvre dès qu'une requête d'acquisition a été
exécutée, et l'**Exploitation** dès qu'une transformation a produit un jeu de données.

## Comptes et espaces de travail

L'inscription et la connexion utilisent ASP.NET Core Identity. Chaque utilisateur ne voit que ses
propres espaces, et l'espace actif est mémorisé d'une visite à l'autre. Les mots de passe exigent au
moins 8 caractères avec une majuscule, une minuscule et un chiffre ; les noms d'espace comptent 4 à
15 lettres, chiffres, `-` ou `_`.

Un bouton **Automatic test login** ouvre un espace `TEST` prêt à l'emploi sans mot de passe — mais
seulement dans les builds Debug, et en Release uniquement sous l'environnement Development. Ne mettez
jamais un build Debug en ligne.

## Acquisition — collecter des données d'API web

Enregistrez des requêtes HTTP(S) et exécutez‑les, une par une ou toutes à la fois.

- Chaque requête a un **nom**, une **URL**, une **méthode** (`GET`, `POST`, `PUT`, `DELETE`), des
  **en‑têtes** optionnels (un `nom:valeur` par ligne), une **query** et une **description**.
- **EXECUTE** lance une requête ; **EXECUTE ALL** lance toutes les requêtes de l'espace. Quand elles
  sont toutes en `GET`, jusqu'à quatre s'exécutent en parallèle ; sinon elles s'enchaînent.
- Les réponses sont stockées, et un tableau JSON d'enregistrements s'affiche sous forme de table avec
  son nombre de lignes. Le statut HTTP et l'heure d'exécution sont conservés pour chaque exécution.
- Exécuter une requête marque l'acquisition comme terminée et débloque la **Transformation**.

![Acquisition : une requête enregistrée et son résultat d'exécution, affiché en table de 100 lignes](Documents/images/acquisition.png)

## Transformation — affiner en jeux de données

Chaque opération lit une table source (un résultat d'acquisition ou un jeu dérivé antérieur) et
enregistre un **nouveau jeu de données**, sans toucher à l'original. Les tables sources listent leurs
champs, pour toujours savoir sur quelles colonnes travailler :

- **Cross tables** — **jointure** interne ou gauche de deux tables sur leurs colonnes clés.
- **Calculated series** — une nouvelle colonne numérique à partir d'un champ : ajouter, soustraire,
  multiplier ou diviser par une constante, somme cumulée, moyenne mobile, ou différence avec la ligne
  précédente, selon l'ordre des lignes ou une colonne de tri optionnelle.
- **Group and aggregate** — regrouper les lignes par un champ et calculer `SUM`, `AVG`, `COUNT`,
  `MIN` ou `MAX`.
- **Filter rows** — garder les lignes dont le champ contient une valeur donnée.

Chaque jeu dérivé apparaît dans la barre latérale et peut servir de source à l'opération suivante :
on enchaîne ainsi les transformations. Un résultat de jointure ou de transformation est limité à
50 000 lignes ; les pages en prévisualisent les 100 premières, tandis que les exports les
contiennent toutes.

![Transformation : les outils de jointure, série calculée, agrégation et filtre sur la table acquise](Documents/images/transformation.png)

## Exploitation — exporter le résultat

Exportez le dernier jeu de données transformé — ou, à défaut, la dernière acquisition — dans le
format attendu par vos applications :

- fichiers **JSON**, **XML** ou **CSV** ;
- **DATABASE**, qui télécharge le jeu de données en fichier JSON.

![Exploitation : le dernier jeu de données et les boutons d'export JSON, XML, CSV et DATABASE](Documents/images/exploitation.png)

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

Ouvrez l'adresse affichée dans le terminal (`http://localhost:5167` par défaut), créez un compte,
puis un espace de travail. La base SQLite et ses tables sont créées au premier lancement
(`App_Data/gbnews.db` par défaut, défini dans `appsettings.json`).

Compiler sans lancer :

```powershell
dotnet build DPRMS\GBNews_PRJ1.csproj
```

### Prérequis

- Le SDK .NET 11.
- Une connexion internet, pour envoyer les requêtes aux API externes.
- Sous Windows, le Microsoft Visual C++ 2015–2022 Redistributable
  ([x64](https://aka.ms/vs/17/release/vc_redist.x64.exe) ou
  [x86](https://aka.ms/vs/17/release/vc_redist.x86.exe)) ; redémarrez l'application après l'avoir installé.

## Bon à savoir

- Une réponse peut contenir jusqu'à 2 millions de caractères, et une requête expire après 30 secondes.
- Les corps de requête ne sont pas encore pris en charge : `POST` et `PUT` sont envoyés sans contenu.
- Un résultat de jointure ou de transformation est limité à 50 000 lignes ; les pages en
  prévisualisent les 100 premières, tandis que les exports les contiennent toutes.
- Les champs **Valid key**, **Start key** et **End key** sont enregistrés avec une requête mais pas
  encore utilisés.

## Sécurité

Les en‑têtes de requête — y compris toute clé d'API ou jeton — sont stockés **non chiffrés** dans la
base SQLite locale. `App_Data/` est ignoré par Git : ne le partagez pas et ne le publiez pas.

## Structure du projet

- `Pages/` — pages Razor, interface et logique côté serveur.
- `Data/` — modèles, contexte Entity Framework et initialisation du schéma.
- `App_Data/` — la base SQLite locale (`gbnews.db`), créée au démarrage si besoin.
- `wwwroot/` — feuilles de style et ressources statiques.
- `Program.cs` — services, authentification, SQLite et le pipeline HTTP.
- `GBNews_PRJ1.csproj` — configuration du projet et dépendances.
