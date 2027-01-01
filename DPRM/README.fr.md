# DPRM — Data Product Refined Management

*Langues : [English](README.md) · **Français***

**DPRM transforme des données d'API web éparpillées en tables propres et prêtes à l'emploi.** Acquérez
des données depuis n'importe quelle API HTTP ou depuis vos fichiers, affinez‑les par des calculs, des
filtres, des regroupements, des croisements et des **modèles d'IA**, puis exportez le résultat en base SQLite, XML, JSON ou CSV. C'est
une application web en C#, bâtie avec ASP.NET Core Razor Pages et SQLite, en français et en anglais,
organisée en trois étapes : **Acquisition → Transformation → Exploitation**.

![La page d'accueil de DPRM](Documents/images/home.fr.png)

Chaque utilisateur se connecte et travaille dans des espaces privés. La transformation agit sur une
copie : les données acquises ne changent jamais.

## Documents

| Document | Français | English |
| --- | --- | --- |
| Description, 5 pages | [Page](Documents/fr/Description.md) · [PDF](Documents/fr/Description.pdf) | [Page](Documents/Description.md) · [PDF](Documents/Description.pdf) |
| Guide d'utilisation, 6 pages | [Page](Documents/fr/UserGuide.md) · [PDF](Documents/fr/UserGuide.pdf) | [Page](Documents/UserGuide.md) · [PDF](Documents/UserGuide.pdf) |
| Installation | [Page](Installation/README.fr.md) | [Page](Installation/README.md) |
| Présentation | [PowerPoint](DPRM_Description_FR.pptx) · [PDF](DPRM_Description_FR.pdf) | [PowerPoint](DPRM_Description_EN.pptx) · [PDF](DPRM_Description_EN.pdf) |

## Installer

Un seul fichier installe DPRM, sans .NET ni droits d'administrateur :
[Windows](Installation/WINDOWS/DPRMSetup.exe) ·
[Linux x64](Installation/LINUX/DPRMSetup) ·
[macOS puce Apple](Installation/MACOS/DPRMSetup-AppleSilicon) ·
[macOS Intel](Installation/MACOS/DPRMSetup-Intel).
La [page d'installation](Installation/README.fr.md) explique chaque étape, les mises à jour et la suppression.

## Le flux en trois étapes

Un **espace de travail** est un produit de données. On y avance en trois étapes, présentées sous
forme de barre d'outils en haut de chaque page ; chaque étape débloque la suivante :

1. **Acquisition** — collecter des données brutes en appelant des API web.
2. **Transformation** — affiner ces données en jeux de données dérivés.
3. **Exploitation** — exporter le résultat dans le format attendu par vos applications.

La **Transformation** s'ouvre dès qu'un espace existe, car on peut aussi y importer des fichiers, et l'**Exploitation**
dès que les tables sont validées.

La page est un cadre de quatre zones qui défilent séparément : l'en‑tête (compte, langue, les trois
étapes), les espaces de travail à gauche, l'étape en cours au centre, et le pied de page avec l'espace
actif. Les boutons **FR** et **EN** changent la langue à tout moment ; le choix est mémorisé.

## Comptes et espaces de travail

L'inscription et la connexion utilisent ASP.NET Core Identity. Chaque utilisateur ne voit que ses
propres espaces, et l'espace actif est mémorisé d'une visite à l'autre. Les mots de passe exigent au
moins 8 caractères avec une majuscule, une minuscule et un chiffre ; les noms d'espace comptent 4 à
15 lettres, chiffres, `-` ou `_`.

Un bouton **Connexion de test automatique** ouvre un espace `TEST` prêt à l'emploi sans mot de passe — mais
seulement dans les builds Debug, et en Release uniquement sous l'environnement Development. Ne mettez
jamais un build Debug en ligne.

## Acquisition — collecter des données d'API web

Enregistrez des requêtes HTTP(S) et exécutez‑les, une par une ou toutes à la fois.

- Chaque requête a un **nom**, une **URL**, une **méthode** (`GET`, `POST`, `PUT`, `DELETE`), des
  **en‑têtes** optionnels (un `nom:valeur` par ligne), des **paramètres** et une **description**.
- **EXÉCUTER** lance une requête ; **TOUT EXÉCUTER** lance toutes les requêtes de l'espace. Quand elles
  sont toutes en `GET`, jusqu'à quatre s'exécutent en parallèle ; sinon elles s'enchaînent.
- Chaque exécution **remplace** le résultat précédent : rien ne s'accumule à l'écran.
- Une réponse JSON ou XML est découpée en **une table par niveau**, affichée dans un onglet avec son
  nombre de lignes. Le champ `KEY_LINK_ID` relie une table imbriquée à sa table parente. Le statut HTTP
  et l'heure de chaque exécution sont affichés.

![Acquisition : deux requêtes enregistrées et leurs cinq tables, une par onglet](Documents/images/tables.fr.png)

## Transformation — préparer les tables

La Transformation a trois pages : **TABLES**, **MODÈLES D'IA** et **JEUX DE DONNÉES**. TABLES montre une copie
des tables acquises.

- **RENOMMER** change le nom d'une table ou d'un champ.
- **FONCTION sur un champ** : ajouter, soustraire, multiplier, diviser, arrondir ; somme cumulée,
  moyenne mobile, différence avec la ligne précédente ; majuscules ou minuscules, retirer les espaces,
  remplacer un texte, convertir en nombre. Le résultat remplace le champ ou va dans un nouveau.
- **FONCTION sur une table** : filtrer (contient, ne contient pas, égal, supérieur, inférieur, non
  vide), trier, supprimer les doublons, regrouper et résumer (nombre, somme, moyenne, minimum, maximum),
  croiser avec une autre table (lignes communes ou toutes les lignes), dupliquer.
- **TRANSFORMER** supprime les lignes, les champs ou la table cochés.
- **RECHARGER L'ACQUISITION** repart des données acquises. Si vous exécutez de nouveau les requêtes, vos
  tables modifiées sont gardées tant que vous ne cliquez pas dessus.
- **VALIDATION** envoie les tables à l'Exploitation.

![Transformation : les tables en onglets, avec RENOMMER, FONCTION et IA sur chaque champ](Documents/images/transformation.fr.png)

![Une fonction sur une table](Documents/images/function.fr.png)

### Modèles d'IA — de nouveaux champs écrits par un modèle

**MODÈLE D'IA…** sur une table, ou **IA** sur un champ, ouvre un assistant en trois étapes : les modèles, ce
qu'ils lisent, et le résultat. Chaque modèle ajoute son propre champ, ou remplace un champ. Cochez plusieurs
modèles pour les comparer, et ajoutez si vous voulez un champ avec leur réponse la plus fréquente. **ESSAYER
SUR 5 LIGNES** montre les réponses sans changer la table.

![L'assistant d'IA : un ou plusieurs modèles](Documents/images/ai-apply.fr.png)

![Un essai avec deux modèles : un avis et un prix](Documents/images/ai-trial.fr.png)

La page **MODÈLES D'IA** gère les modèles, qui servent dans tous vos espaces :

- **Créer un modèle** à partir d'une table, sur cet ordinateur : prédire un nombre, trier des textes, trouver
  des groupes, répondre à des questions. Une ligne sur cinq est mise de côté pour mesurer honnêtement la qualité.
- **Télécharger des modèles de langage (LLM)** : le catalogue d'OmniAI Studio (Microsoft Phi, Qwen, Llama,
  Gemma…), pour Ollama. Chaque fichier est vérifié avec son SHA-256.
- **Ajouter un fichier de modèle** : `.onnx`, `.gguf`, ou `.model` d'OmniAI Studio, depuis un fichier ou une adresse.
- **Créer un spécialiste** : un rôle et des exemples de vos tables donnés à un modèle de langage.
- **Un autre serveur** qui parle le protocole d'OpenAI peut répondre à la place : LM Studio, Jan, llama.cpp ou
  un service en ligne.

![La page MODÈLES D'IA](Documents/images/ai-models.fr.png)

### Jeux de données — vos propres fichiers

**JEUX DE DONNÉES** importe des fichiers CSV, TSV, JSON, JSONL, XML, TXT et MD sous forme de tables, et montre
le contenu de chaque champ : type, cellules remplies, valeurs différentes, minimum, maximum et moyenne.
**PRÉPARER…** répartit les lignes entre apprentissage, validation et test, découpe les longs textes en morceaux
ou remplit les cellules vides.

![La page JEUX DE DONNÉES](Documents/images/datasets.fr.png)

## Exploitation — exporter le résultat

Exportez toutes les tables validées ensemble, ou une seule :

- **BASE DE DONNÉES** : un vrai fichier SQLite, avec une table par onglet ;
- **XML** ou **JSON** : un fichier structuré ;
- **CSV** : un fichier pour une table, ou un ZIP avec un fichier par table.

![Exploitation : exporter toutes les tables ou une seule en base de données, XML, JSON ou CSV](Documents/images/exploitation.fr.png)

## Technologies

- C# et .NET 11
- ASP.NET Core Razor Pages et ASP.NET Core Identity
- Entity Framework Core et SQLite
- ONNX Runtime, et Ollama pour les modèles de langage ; le code des modèles est partagé avec OmniAI Studio
- HTML et CSS (Bootstrap)

## Compiler et lancer depuis le code source

```powershell
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
dotnet restore DPRM\GBNews_PRJ1.csproj
dotnet run --project DPRM\GBNews_PRJ1.csproj
```

Ouvrez l'adresse affichée dans le terminal (`http://localhost:5167` par défaut), créez un compte,
puis un espace de travail. La base SQLite et ses tables sont créées au premier lancement
(`App_Data/gbnews.db` par défaut, défini dans `appsettings.json`).

Compiler sans lancer :

```powershell
dotnet build DPRM\GBNews_PRJ1.csproj
```

Lancer les tests :

```powershell
dotnet test DPRM\tests\DPRM.Tests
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
- Une table est limitée à 50 000 lignes ; les pages montrent les 100 premières, tandis que les exports
  les contiennent toutes.
- Un modèle d'IA peut se tromper : essayez-le sur cinq lignes, et lisez ses réponses avant de les utiliser.
- Un modèle de langage demande [Ollama](https://ollama.com/download) ou un autre serveur, et prend jusqu'à
  quelques secondes par ligne. Les modèles que vous créez et les fichiers `.onnx` ne demandent rien d'autre.
- Avec un serveur en ligne, les valeurs des champs choisis quittent votre ordinateur. Avec Ollama, elles y restent.
- Les champs **Clé de validation**, **Clé de début** et **Clé de fin** sont enregistrés avec une requête mais pas
  encore utilisés.

## Sécurité

Les en‑têtes de requête — y compris toute clé d'API ou jeton — sont stockés **non chiffrés** dans la
base SQLite locale. La clé d'un autre serveur d'IA est chiffrée. `App_Data/` est ignoré par Git :
ne le partagez pas et ne le publiez pas.

## Structure du projet

- `Pages/` — pages Razor, interface et logique côté serveur.
- `Data/` — modèles, contexte Entity Framework et initialisation du schéma.
- `Ai/` — les modèles d'IA, leurs travaux et la préparation des jeux de données.
- `Tables/` — lecture des réponses en tables, fonctions et exports.
- `Localization/` — les textes anglais et français.
- `tests/DPRM.Tests` — tests des tables, des pages et des langues.
- `Documents/` — description, guide d'utilisation et images.
- `Installation/` — les installateurs pour Windows, Linux et macOS.
- `App_Data/` — la base SQLite locale (`gbnews.db`) et les modèles d'IA de chaque utilisateur (`ai/`), créés au besoin.
- `wwwroot/` — feuilles de style et ressources statiques.
- `Program.cs` — services, authentification, SQLite et le pipeline HTTP.
- `GBNews_PRJ1.csproj` — configuration du projet et dépendances.
