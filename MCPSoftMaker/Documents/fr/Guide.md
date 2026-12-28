# MCPSoftMaker : guide de référence

[English](../Guide.md) | **Français** | [Deutsch](../de/Guide.md) | [Italiano](../it/Guide.md) | [Español](../es/Guide.md) | [Português](../pt/Guide.md) | [中文](../zh/Guide.md) | [日本語](../ja/Guide.md) | [العربية](../ar/Guide.md) | [Русский](../ru/Guide.md) | [हिन्दी](../hi/Guide.md)

> L'interface et les documents anglais font référence : les traductions ont été écrites par Claude et n'ont pas été vérifiées par des personnes de langue maternelle.

La description de MCPSoftMaker : chaque page et option, son fonctionnement interne, ses fichiers, ses formats et ses limites. Pour l'installer et apprendre à l'utiliser pas à pas, lisez le [guide d'utilisation](UserGuide.md).

![Un espace de travail](design.png)

*Un espace de travail : les projets et les pages à gauche, puis l'arbre, la palette, la zone de dessin et les propriétés.*

## 1. Vue d'ensemble

MCPSoftMaker réunit deux programmes en un :

Écrivez ce que le programme gère, regardez ses écrans pendant que vous écrivez, essayez-les, puis cliquez sur RUN. MCPSoftMaker écrit lui-même le code source pour les frameworks C# ; Claude Code, ou vous, pouvez écrire le reste ou aller plus loin.

- une **application de bureau**, où vous dessinez un programme avec un écran de visualisation ;
- un **serveur MCP** pour Claude Code, démarré avec `--mcp`, avec lequel Claude lit et modifie les mêmes designs.

Les deux travaillent sur la même base de données SQLite. La fenêtre cherche les changements et montre ce que Claude a fait en moins de deux secondes.

### Du dessin au programme

1. **Créer** ou **importer** : MCPSoftMaker écrit un vrai projet sur le disque, avec un petit programme qui démarre et un dépôt Git.
2. **Dessiner** : les écrans, liens, fonctions et données sont enregistrés dans la base de données.
3. **Décrire** : le design est aussi écrit en texte dans `.softmaker/DESIGN.md`, à l'intérieur du projet.
4. **Générer** : Claude Code lit ce fichier et écrit le code source.
5. **Lancer et tester** : le programme démarre depuis la page RUN, à tout moment.
6. **Finaliser** : le programme est testé, compilé et ajouté à APPLICATIONS.
7. **Exporter** : le projet devient un seul fichier, à garder ou à partager.

Le projet ne dépend jamais de MCPSoftMaker : c'est un projet ordinaire, avec son propre README et ses commandes.

### Les pages

| Emplacement | Page | Rôle |
| --- | --- | --- |
| Gauche | NEW PROJECT | Crée un projet |
| Gauche | PROJECTS | Ouvre, duplique, renomme, exporte, importe et retire les projets |
| Gauche | EXAMPLES | Importe un projet prêt à l'emploi |
| Gauche | APPLICATIONS | Démarre et gère les programmes finalisés |
| Espace de travail | DESIGN | Place les plugs sur un écran |
| Espace de travail | LINKS | Relie les écrans, pages ou ressources |
| Espace de travail | FUNCTIONS | Décrit ce qui se passe, étape par étape |
| Espace de travail | DATA | Décrit les bases de données et les fichiers |
| Espace de travail | MODELS | Crée un petit modèle de langage ou en utilise un grand |
| Espace de travail | AGENTS | Ajoute des agents IA au programme |
| Espace de travail | CLAUDE TOOLS | Donne des outils à Claude Code pour ce projet |
| Espace de travail | CODE AGENT | Fait écrire le programme |
| Espace de travail | RUN | Démarre, teste et finalise le programme |

Une page qui travaille garde sa place : MCPSoftMaker vous demande d'arrêter le travail, ou d'attendre, avant d'ouvrir une autre page.

## 2. L'espace de travail

| Zone | Rôle |
| --- | --- |
| Liste à gauche | Les projets, filtrés par groupe |
| Barre noire | Les onglets |
| En-tête | Numéro, groupe, nom, framework et dossier, puis OPEN EDITOR, SOURCE FOLDER, SYNCHRONIZE et LOCK |
| EASY, SIMPLE, EXPERT | La vue : guidée pour un débutant, seulement ce qu'il faut à un petit programme, ou tout. En haut à droite |
| EASY ASSISTANCE | Ouvre l'assistant de la page : une question à la fois, avec des exemples et l'aide d'une IA (dans la vue EASY seulement) |
| Liste des langues | La langue de l'interface, en haut à droite |
| PROJECT | L'arbre de tout le projet. Un clic ouvre l'objet dans le bon onglet |
| PALETTE | Ce que vous pouvez faire glisser dans la zone de dessin. La liste en haut choisit un domaine. Tirez son bord droit pour l'élargir et lire les noms longs. Chaque domaine a au moins huit plugs ou étapes |
| Liste au-dessus du dessin | Choisit un écran dans DESIGN, un lien dans LINKS ou une fonction dans FUNCTIONS. À côté, DELETE SCREEN, DELETE LINK ou DELETE FUNCTION supprime l'objet choisi |
| Show the links<br>Afficher les liens | Montre ou cache les lignes entre les plugs dans DESIGN |
| PROPERTIES | Les réglages de l'objet choisi. Une valeur est enregistrée quand vous quittez le champ ou appuyez sur Entrée. La liste au-dessus choisit un plug de l'écran, et ACTIONS fait les travaux courants |
| Liste au-dessus des propriétés | Les objets de la page ouverte : les plugs de l'écran, les objets du lien, les étapes de la fonction, les données ou les modèles. Les propriétés et les actions suivent votre choix. Elle est dans DESIGN, LINKS, FUNCTIONS, DATA et MODELS |
| Barre du bas | Le résultat de la dernière action, ou la raison d'un refus |

Choisissez le nom du projet, en haut de l'arbre, pour changer son groupe et sa description, afficher la grille, demander une confirmation avant chaque suppression, ou synchroniser après chaque génération.

**LOCK** refuse tout changement du design, même venant de Claude.

### La langue de l'interface

L'interface démarre en anglais. La liste en haut à droite la change aussitôt en français, allemand, italien, espagnol, portugais, chinois, japonais, arabe, russe ou hindi. Le choix est gardé pour la prochaine fois.

Une traduction prend la place de son texte anglais, et s'écrit un peu plus petit quand elle est plus longue : chaque page garde la même disposition dans toutes les langues.

Ce que vous écrivez, le contenu des exemples, les designs de la base de données, les réponses du serveur MCP et la sortie des programmes ne sont pas traduits.

## 3. NEW PROJECT

![NEW PROJECT](../images/new-project.png)

*NEW PROJECT.*

| Champ | Règle |
| --- | --- |
| Name<br>Nom | 2 à 50 lettres, chiffres, "-" ou "_", en commençant par une lettre. Certains noms, comme System, sont réservés. Il devient le nom du dossier et celui du code |
| Description | Texte libre, lu par Claude Code |
| Workspace group<br>Groupe d'espaces de travail | Trie la liste de gauche |
| Author, Project license<br>Auteur, licence du projet | MIT, Proprietary (propriétaire) ou None (aucune). Les deux premières écrivent un fichier LICENSE |
| Local folder<br>Dossier local | Le projet reçoit son propre dossier à l'intérieur. Un dossier qui contient quelque chose est refusé |
| GitHub repository<br>Dépôt GitHub | Facultatif. Il doit exister. S'il contient déjà un programme, ses fichiers sont conservés |
| Screen system<br>Système d'écrans | Fenêtres indépendantes, MDI ou espaces de travail pour une application de bureau ; écrans superposés ou onglets en bas pour un téléphone |
| Main data storage<br>Stockage principal des données | SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV ou XML |
| Optional components<br>Composants facultatifs | Bibliothèques que Claude Code ajoute quand il écrit le programme. « Free only » cache celles qui sont payantes. Laissez le pointeur sur un composant pour lire à quoi il sert |
| Security<br>Sécurité | La bibliothèque de sécurité maison, et pour C# l'obscurcissement des chaînes et la protection anti-altération |
| Editor<br>Éditeur | Visual Studio Code, Cursor, Visual Studio ou Rider, trouvé sur l'ordinateur. Les extensions du langage sont installées dans les deux premiers |

### Création rapide

Dans **What does the program manage?**, écrivez une chose par ligne, puis ses champs, ou choisissez un exemple dans la liste. Les écrans apparaissent aussitôt à droite :

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker devine les types et les liens d'après les noms : *Date* est une date, et *Customer* dans *Orders* pointe vers *Customers*. Un type peut suivre un nom, comme `Grade real`. Il crée les tables, un menu, une liste et un formulaire pour chaque table, et les fonctions qui cherchent, enregistrent et suppriment ; pour une API web, les routes. Dans un projet qui existe déjà, utilisez **QUICK CREATION** dans **DESIGN**.

### Ce qui est écrit

| Fichier | Contenu |
| --- | --- |
| `src/<Name>` | Le code source (`app` en Python, `src` en TypeScript, Java et Rust) |
| `tests` | Les tests automatiques, si choisis |
| `README.md` | Les commandes pour démarrer et tester le programme |
| `.gitignore`, `.gitattributes`, `.editorconfig` | Les réglages de Git et des éditeurs |
| `.github/workflows` | La compilation sur GitHub, si choisie |
| `Dockerfile` | Pour un serveur, si choisi |
| `.softmaker/DESIGN.md` | Le design en texte |

La première version est enregistrée tout de suite dans Git.

### Parties en C# ajoutées à un projet

| Projet | Contenu |
| --- | --- |
| `<Name>.Models` | Les modèles entraînés et les clients Ollama, sans aucun paquet |
| `<Name>.Agents`, `<Name>.AgentApp` | Les agents IA, et un programme pour les lancer dans un terminal |
| `<Name>.Api` | Le serveur REST pour les deux autres |
| `<Name>.Security` | La bibliothèque de sécurité maison : chiffrements, TCP et le ML-KEM post-quantique, sans aucun paquet |

Un programme C# les utilise directement. Un programme Python, TypeScript, Java ou Rust les utilise via le serveur REST. La bibliothèque de sécurité est aussi écrite pour Rust, sous la forme d'un module `security` dans le projet.

## 4. DESIGN

![Un écran mobile](../images/mobile.png)

*DESIGN : une application mobile, avec les plugs d'un téléphone.*

Un **plug** est un contrôle d'un écran, ou une requête d'une API web.

Dans la palette, chaque plug, étape et type porte une petite icône qui rappelle ce qu'il fait ; l'icône est omise là où elle gênerait la lecture du label.

| Action | Comment |
| --- | --- |
| Ajouter | Faites-le glisser depuis la palette, double-cliquez dessus, ou appuyez sur Entrée |
| Déplacer | Souris ou flèches. Les positions suivent une grille |
| Changer sa taille | Tirez le carré en bas à droite |
| Supprimer | Touche Suppr, ou DELETE |
| Relier deux plugs | Tirez le point orange du premier vers le second. Une fonction est créée avec les deux |
| Ajouter tout un domaine | ADD READY-MADE SCREENS : les écrans, leurs liens et leurs fonctions. Chacun des douze domaines a au moins dix ensembles. |

| Type de projet | Types d'écrans |
| --- | --- |
| GUI application | Window, MDI container, MDI child, Workspace, Dialog |
| Web server | Page, Layout, Partial |
| API web | Resource |
| Mobile application | Screen, Tab, Modal |

Le nom (**name**) d'un plug devient un nom dans le code : lettres, chiffres et "_", en commençant par une lettre, unique sur chaque écran. **Text** est ce que voit l'utilisateur : pour un tableau, les colonnes séparées par "|" ; pour une requête, sa route. **What it does** est l'instruction pour Claude Code.

Les noms des plugs de chaque domaine sont dans l'annexe B.

### Propriétés et actions

Les propriétés préparent le travail avant que Claude Code écrive le code, et il les respecte. Le bouton **ACTIONS**, au-dessus des propriétés, fait tout de suite les travaux courants, sans Claude Code. Quelques exemples :

| Objet | PROPERTIES | ACTIONS |
| --- | --- | --- |
| Écran | **Title** (Titre), **Color theme** (Thème de couleurs), **First screen** (Premier écran), **Sign-in required** (Connexion obligatoire) | **DUPLICATE** (DUPLIQUER), **ADD A SCREEN OPENED BY THIS ONE** (AJOUTER UN ÉCRAN OUVERT PAR CELUI-CI), **WRITE THIS SCREEN WITH AI** (ÉCRIRE CET ÉCRAN AVEC L'IA) |
| Plug | **Data shown** (Donnée affichée), **Required** (Obligatoire), **Format to check** (Format à vérifier), **Text color** (Couleur du texte), **Keyboard shortcut** (Raccourci clavier) | **DUPLICATE** (DUPLIQUER), **CENTER** (CENTRER), **FULL WIDTH** (PLEINE LARGEUR), **ADD ITS FUNCTION** (AJOUTER SA FONCTION) |
| Lien | **How it opens** (Façon de l'ouvrir), **Transition**, **Only when** (Seulement si) | **REVERSE** (INVERSER), **ADD THE LINK BACK** (AJOUTER LE LIEN DE RETOUR), **ADD THE BUTTON THAT OPENS IT** (AJOUTER LE BOUTON QUI L'OUVRE) |
| Fonction et étape | **When it runs** (Quand elle s'exécute), **Keep the result as** (Garder le résultat sous), **If it fails** (En cas d'échec), **Number of tries** (Nombre d'essais) | **DUPLICATE** (DUPLIQUER), **ADD THE NEXT STEP** (AJOUTER L'ÉTAPE SUIVANTE), **INSERT A STEP** (INSÉRER UNE ÉTAPE), **ARRANGE THE STEPS** (RANGER LES ÉTAPES) |
| Données | **First rows to add** (Premières lignes à ajouter), **Back up** (Sauvegarder), **Encrypted connection** (Connexion chiffrée) | **DUPLICATE** (DUPLIQUER) |

### Essayer et définir

- **VIEW SCREEN**, **VIEW PAGE** ou **VIEW PROCESS**, en bas à droite, ouvre l'aperçu en direct : les boutons, les listes et les fonctions marchent avec des lignes d'exemple en mémoire. Rien n'est écrit sur le disque, et l'aperçu suit vos modifications.
- **Start with**, en bas, choisit le premier écran du programme. **RUN** l'ouvre d'abord.
- **VIEW**, au-dessus de l'arbre, montre la hiérarchie du programme depuis son premier écran : ce qui ouvre quoi, et les fonctions de chaque partie.
- **DEFINITION**, en bas à droite, ou un double clic ou un clic droit sur un objet, ouvre la fenêtre avec toutes ses propriétés, ses liens et ses actions.
- Dans **LINKS**, le panneau donne la liste des actions du programme : l'écran, ce qui lance l'action, l'action et l'écran qui s'ouvre. Une petite étiquette sur chaque lien dit la même chose.
- Laissez le pointeur deux secondes sur une action pour lire ce qu'elle fait, et sur un ensemble d'écrans prêts pour voir son image.
- La ligne du bas propose l'étape suivante, avec un bouton qui la fait.

![VIEW SCREEN](../images/preview.png)

*L'aperçu en direct : le programme marche avant que son code soit écrit.*

### Couleurs

Le bouton **COLORS** (COULEURS) de DESIGN change les couleurs des écrans et des pages web, en SIMPLE et en EXPERT :

- Choisissez un thème : clair, nuit, océan, forêt, coucher de soleil, rose, violet, sable, ardoise ou fort contraste.
- Ou choisissez vous-même la couleur du fond, des textes et des boutons. **On every screen** (sur tous les écrans) change tout le programme d'un coup.
- Un plug a sa propre couleur du texte (**Text color**) et du fond (**Background color**) dans ses propriétés. **USE THESE COLORS EVERYWHERE** les donne aux autres du même genre.

![DESIGN](../images/colors.png)

*DESIGN avec les couleurs Océan.*

Un texte sans couleur propre reste lisible : MCPSoftMaker en choisit une foncée ou claire selon le fond. L'aperçu et le programme écrit par MCPSoftMaker utilisent les mêmes couleurs.

## 5. LINKS

![LINKS](../images/links.png)

*LINKS : la carte des écrans.*

Chaque boîte est un écran, avec son nombre de plugs. Un lien veut dire « ouvre ». Il a un libellé et, dans **Opened by**, le plug qui le fait. Une carte avec une colonne pour chaque nombre de clics est facile à lire.

## 6. FUNCTIONS

![FUNCTIONS](../images/functions.png)

*FUNCTIONS : les étapes de Checkout.*

Une fonction commence par un **Event** et continue le long de ses liens. Chaque étape a un type (**kind**), un objet (**object**) du projet et un détail (**detail**). Le domaine **Objects of the project** de la palette contient vos écrans, plugs, données, modèles et agents.

Une **Condition** a deux liens, nommés « yes » et « no ». Une boucle (**Loop**) répète les étapes qui suivent. **Instruction** accepte n'importe quelle phrase. **WRITE WITH AI** prépare la demande pour la fonction affichée. Toutes les étapes sont dans l'annexe C.

## 7. DATA

![DATA](../images/data.png)

*DATA.*

| Type | Où | CREATE THE FILE |
| --- | --- | --- |
| SQLite | Fichier du projet | Crée la base de données et ses tables |
| JSON, CSV, XML | Fichier du projet | Crée un fichier vide avec les champs |
| PostgreSQL, SQL Server, MySQL | Serveur | Non : Claude Code écrit la connexion |

Une table tient sur une ligne : `Name: Field type, Field type`. Les types sont integer, real, text, boolean et date.

Dans le texte d'une table, ces mots peuvent suivre le type d'un champ : `key` (clé), `required` (obligatoire), `unique`, `default` avec une valeur, et `references` avec une autre table et son champ :

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

L'éditeur des tables se trouve au milieu de la page :

| Bouton | Ce qu'il fait |
| --- | --- |
| STRUCTURE | Les tables et leurs champs. |
| CONTENT | Les lignes du fichier : lire, ajouter, modifier, supprimer. |
| SQL | Les commandes qui créent les tables, et vos propres commandes. |
| READ THE FILE | Reprend les tables du fichier dans le dessin. |
| UPDATE THE FILE | Aligne la base de données sur le dessin. Ses lignes sont gardées, et une copie est faite avant. |
| WIDE VIEW | Cache ou montre les panneaux à côté de l'éditeur. |

Un projet peut avoir plusieurs bases de données : cliquez sur **NEW DATABASE**. Un champ peut pointer vers une table d'une autre base, et une ligne qui commence par `index` accélère la recherche par ces champs :

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

La base de données garantit elle-même un lien à l'intérieur d'un fichier. Pour un lien entre deux bases, c'est le programme qui vérifie. **VIEWER** dessine toutes les bases, leurs tables, leurs index et leurs liens. **CREATE ITS SCREENS** crée la liste, le formulaire et les fonctions des tables qui n'en ont pas encore.

![VIEWER](../images/viewer.png)

*VIEWER : les tables des bases de données, et les liens entre elles.*

## 8. MODELS

![MODELS](../images/models.png)

*MODELS : les cinq étapes de l'assistant.*

| Scénario | Résultat | Nécessite |
| --- | --- | --- |
| Text generation<br>Génération de texte | Un petit modèle qui écrit dans le style de vos textes | Des fichiers texte |
| Text classification<br>Classification de texte | Un modèle qui range des textes par catégories | Un fichier CSV avec un texte et une étiquette |
| Ollama model<br>Modèle Ollama | Le client d'un grand modèle, qui peut aussi lire des images | Ollama, là où le programme fonctionne |
| Questions and answers (questions et réponses) | Un modèle qui trouve la réponse la plus proche dans votre fichier | Un fichier CSV avec une question et une réponse |
| Number prediction (prédiction d'un nombre) | Un modèle qui estime un nombre, comme un prix | Un fichier CSV avec des colonnes de valeurs |
| Text groups (groupes de textes) | Un modèle qui rassemble les textes semblables | Des textes, sans étiquette |
| Combined model (modèle combiné) | Un seul modèle fait de plusieurs autres | Au moins un modèle du projet |

| Taille d'un générateur | Valeurs | Durée |
| --- | --- | --- |
| Small (petit) | Environ 100 000 | Rapide à essayer |
| Medium (moyen) | Environ 360 000 | 10 minutes ou plus |
| Large (grand) | Environ 1,3 million | Une heure ou plus |

L'entraînement se fait sur votre ordinateur. Il montre l'erreur sur des textes mis de côté, et STOP garde le meilleur résultat. Le modèle devient une classe C# sans aucun paquet.

Un générateur de texte imite : il ne connaît aucun fait et ne répond pas aux questions. Pour cela, choisissez **Questions and answers**, un micro-modèle ou un grand modèle. MCPSoftMaker ne crée pas de modèles multimodaux : il utilise ceux d'Ollama.

- **Micro models** : une liste donne 24 petits modèles de Microsoft, Google, Meta, IBM et d'autres, qu'un ordinateur ordinaire exécute avec Ollama. **OPEN ITS PAGE** et **OPEN IT IN OLLAMA** ouvrent leurs liens. Un rôle et quelques exemples en font un spécialiste.
- **TRAIN AGAIN OR CHANGE** : un modèle apprend de nouvelles données et garde ce qu'il sait. Le résultat compare les deux versions sur les mêmes données.
- **CARD** : chaque modèle a ses étiquettes, ses versions, sa qualité mesurée et son mode d'emploi.
- **PLUG IT IN A SCREEN** et **TOOL OF THE AGENTS** : le modèle devient un plug avec son propre écran, ou un outil que les agents du programme appellent.
- **Combined model** : placez les modèles dans une zone de dessin et reliez leurs boîtes. La réponse de l'un va au suivant, un mot sur un lien choisit le chemin, et **VOTE** garde la réponse la plus fréquente. Le résultat est un seul modèle.

![MODELS](../images/combine.png)

*MODELS : plusieurs modèles combinés en un seul.*

## 9. AGENTS

![AGENTS](../images/agents.png)

*AGENTS : un agent récursif et ses limites.*

Un agent reçoit une tâche, choisit ses outils et travaille en plusieurs tours. Un agent **récursif** confie aussi des parties de son travail à d'autres agents. MCPSoftMaker écrit son code C# et, si vous le voulez, son écran.

| Paramètre | Rôle | Valeurs |
| --- | --- | --- |
| Model runs with, Model, Effort<br>Service du modèle, modèle, effort | Claude, facturé à chaque utilisation, ou Ollama, sur votre ordinateur |  |
| Instructions | Ce qu'il fait, et comment | Texte |
| Read, Write files<br>Lire, écrire des fichiers | Accès à un seul dossier de travail. Une personne approuve chaque fichier écrit |  |
| Its own tools<br>Ses propres outils | Un par ligne : `name(parameter:type): description`. "!" avant les deux-points demande une approbation. Claude Code écrit leur code | string, int, number, bool |
| Levels<br>Niveaux | Profondeur de la récursion | 1 à 5 |
| Agents in all<br>Agents en tout | Pour un agent récursif | 2 à 100 |
| Turns<br>Tours | Pour chaque agent | 1 à 200 |
| Tokens for the whole task<br>Tokens pour toute la tâche | Limite le coût | 1 000 à 100 000 000 |
| Tokens for one answer<br>Tokens pour une réponse |  | 256 à 32 000 |
| Minutes |  | 1 à 240 |
| Questions at the same time<br>Questions en même temps |  | 1 à 16 |

L'agent s'arrête à la première limite atteinte. Il fonctionne dans un terminal, depuis C#, ou par le serveur REST, où les outils qui demandent une approbation sont refusés parce que personne ne peut répondre.

Un agent Claude a besoin de `ANTHROPIC_API_KEY`. L'abonnement Claude Code n'est pas utilisé.

## 10. CLAUDE TOOLS

![CLAUDE TOOLS](../images/claude-tools.png)

*CLAUDE TOOLS.*

Ces outils aident Claude Code pendant qu'il écrit le programme. Les agents du chapitre précédent travaillent dans le programme.

| Outil | Rôle | Fichier |
| --- | --- | --- |
| Skill | Une méthode que Claude suit quand elle est utile, ou avec /name | `.claude/skills` |
| Sous-agent | Un assistant séparé, avec ses propres instructions et outils | `.claude/agents` |
| Hook | Une commande qui s'exécute toute seule à un moment choisi | `.claude/settings.json` |
| Serveur MCP | De nouveaux outils pour Claude : un nouveau serveur en C#, un programme ou un serveur distant | `.mcp.json` |

Un hook s'exécute sans demander : n'ajoutez que des commandes que vous comprenez. Écrivez un secret sous la forme `${NAME}`, pour qu'il soit lu dans une variable d'environnement.

## 11. CODE AGENT

![CODE AGENT](../images/claude-code.png)

*CODE AGENT.*

| Bouton | Ce qu'il fait |
| --- | --- |
| GENERATE | Lance Claude Code dans le dossier du projet, avec le design et votre demande |
| STOP | L'arrête. Les fichiers déjà écrits sont conservés |
| WHOLE DESIGN | Prépare une demande pour tout le programme |
| LEAVE FOR THE AGENT | Garde la demande pour une session, qui la prend avec `/softmaker work` |
| Demandes précédentes | L'historique, avec chaque résultat |

La conversation continue d'une demande à la suivante. Claude Code peut modifier les fichiers et lancer seulement ces commandes :

| Langage | Commandes |
| --- | --- |
| C# | `dotnet build`, `test`, `restore`, `add` |
| Python | `python -m pytest`, `pip install`, `py_compile` ; pour Django, `makemigrations`, `migrate` et `check` |
| TypeScript, JavaScript | `npm install`, `npm run build`, `npm test` |
| Java | `mvn test`, `compile`, `package` |
| Rust | `cargo build`, `check`, `test`, `clippy`, `fmt`, `add` |

MCPSoftMaker trouve Claude Code dans le PATH, dans son dossier habituel, ou dans l'extension de Visual Studio Code ou de Cursor. Définissez `MCPSOFTMAKER_CLAUDE` pour en utiliser un autre.

### Choisir l'agent

La liste **Agent that writes the code** (Agent qui écrit le code), à gauche de chaque page, choisit l'agent. Vous pouvez en changer à tout moment : le design et le code restent, et l'agent suivant continue à partir d'eux.

Chaque agent est un programme de son éditeur, avec son compte, son prix et ses limites. S'il n'est pas installé, la page CODE AGENT montre comment l'installer :

| Agent | Éditeur | Installation |
| --- | --- | --- |
| [Claude Code](https://claude.com/product/claude-code) | Anthropic | Windows: `irm https://claude.ai/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://claude.ai/install.sh \| bash` |
| [Codex (ChatGPT)](https://developers.openai.com/codex/cli) | OpenAI | `npm install -g @openai/codex` |
| [Mistral Vibe](https://docs.mistral.ai/mistral-vibe/introduction) | Mistral AI | `uv tool install mistral-vibe` |
| [GitHub Copilot](https://github.com/features/copilot/cli) | GitHub | `npm install -g @github/copilot` |
| [Cursor](https://cursor.com/cli) | Anysphere | Windows: `irm 'https://cursor.com/install?win32=true' \| iex`; Linux, macOS: `curl https://cursor.com/install -fsS \| bash` |
| [Antigravity (Gemini)](https://antigravity.google) | Google | Linux, macOS: `curl -fsSL https://antigravity.google/cli/install.sh \| bash`; Windows: Voir son site web |
| [Gemini CLI](https://github.com/google-gemini/gemini-cli) | Google | `npm install -g @google/gemini-cli` |
| [Qwen Code](https://github.com/QwenLM/qwen-code) | Alibaba | `npm install -g @qwen-code/qwen-code` |
| [Grok Build](https://x.ai/cli) | xAI | Windows: `irm https://x.ai/cli/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://x.ai/cli/install.sh \| bash` |
| [OpenCode](https://opencode.ai) | Anomaly | `npm install -g opencode-ai` |
| [Aider](https://aider.chat) | Aider | `python -m pip install aider-install; aider-install` |
| [Goose](https://goose-docs.ai) | Agentic AI Foundation | Linux, macOS: `curl -fsSL https://github.com/aaif-goose/goose/releases/download/stable/download_cli.sh \| bash`; Windows: Voir son site web |
| [Cline](https://cline.bot) | Cline | `npm install -g cline` |
| [Kilo Code](https://kilo.ai) | Kilo | `npm install -g @kilocode/cli` |
| [Kimi Code](https://www.kimi.com/code) | Moonshot AI | Voir son site web |
| [Factory Droid](https://factory.ai) | Factory | `npm install -g droid` |
| [Crush](https://github.com/charmbracelet/crush) | Charm | `npm install -g @charmland/crush` |
| [Kiro](https://kiro.dev/cli) | Amazon | Linux, macOS: `curl -fsSL https://cli.kiro.dev/install \| bash`; Windows: Voir son site web |
| [Auggie](https://www.augmentcode.com) | Augment Code | `npm install -g @augmentcode/auggie` |
| [Continue](https://www.continue.dev) | Continue | `npm install -g @continuedev/cli` |
| [OpenHands](https://openhands.dev) | OpenHands | `uv tool install openhands` |
| [Junie](https://www.jetbrains.com/junie) | JetBrains | Linux, macOS: `curl -fsSL https://junie.jetbrains.com/install.sh \| bash`; Windows: Voir son site web |

**Another agent** (Autre agent) lance votre propre commande : `{file}` est remplacé par le fichier de la demande, et `{prompt}` par une phrase qui y renvoie.

ChatGPT, Le Chat, Claude, Gemini, Copilot, DeepSeek, Grok, Perplexity, Qwen et Kimi s'utilisent aussi comme pages web. Elles ne peuvent pas lire votre dossier : MCPSoftMaker copie la demande et le design, vous les collez dans la page, puis vous mettez les fichiers de la réponse dans le dossier du code source.

Certains agents ne peuvent travailler que s'ils ont le droit de lancer n'importe quelle commande sans demander. MCPSoftMaker ne les démarre pas tant que vous n'avez pas coché la case qui l'autorise. Ne le faites que dans un projet que vous pouvez récupérer avec Git.

Seul Claude Code a été essayé avec MCPSoftMaker. Les autres agents sont lancés comme l'indiquait la documentation de leurs éditeurs en décembre 2026, et peuvent changer.

Un agent qui accepte les serveurs MCP peut aussi utiliser les outils de MCPSoftMaker : donnez-lui la commande `MCPSoftMaker --mcp`, avec le chemin complet du programme.

### Sans Claude Code

Pour un projet C#, **RUN** écrit le programme à partir du dessin avant de le lancer, et **WRITE THE PROGRAM** le fait à tout moment. Aucune IA et aucun compte ne sont nécessaires. Cela marche avec Avalonia (ordinateur et mobile), WPF, Windows Forms, Razor Pages, MVC, Blazor Server, Minimal API, Controllers et FastEndpoints, et avec SQLite, JSON et CSV.

| Dossier | Contenu |
| --- | --- |
| `src/<Name>/Designed` | Ce que MCPSoftMaker écrit : tables, écrans, liens, fonctions, routes. C'est réécrit après chaque modification du dessin. Un fichier que vous modifiez ici est gardé tel quel |
| `src/<Name>/Custom` | Ce qui est à vous : qui peut se connecter, plugs spéciaux, étapes spéciales. C'est écrit une fois, puis jamais modifié |
| `tests/<Name>.Tests/DesignTests.cs` | Les tests du dessin |

La liste sous les boutons dit ce qui reste à compléter, avec le fichier. Une condition ou un calcul doit être une formule, comme `Stock > 0` ou `Price * Quantity` : une phrase devient une question à l'utilisateur. Tout ce qui demande une connexion ou un rôle reste fermé tant que vous n'avez pas écrit qui a le droit dans `AppRights.cs`. Pour les autres langages, pour .NET MAUI et Blazor WebAssembly, et pour les fichiers XML et les serveurs de base de données, utilisez Claude Code ou votre éditeur.

**Python aussi.** La même chose marche avec Tkinter, Flask, Bottle et FastAPI (pages ou routes), avec le Python de l'ordinateur (3.10 ou plus récent). Les dossiers sont alors `app/designed` et `app/custom`, et les tests sont dans `tests/test_designed.py`.

Le programme suit aussi ces propriétés : **First rows to add**, **Value at the start**, **Started by Enter** et **Keyboard shortcut**.

## 12. RUN

![RUN](../images/run.png)

*RUN : la sortie des tests, et FINALIZE.*

### Ce qui se passe quand vous cliquez sur RUN

1. Python : l'environnement `.venv` est créé dans le projet et `requirements.txt` est installé. Node.js : `npm install` est lancé. Les deux ne sont refaits que si la liste des paquets change.
2. Django : `migrate` est appliqué.
3. La commande du README démarre. Sa sortie apparaît ligne par ligne ; les 200 000 derniers caractères sont conservés.
4. Quand un programme web écrit son adresse, **OPEN IN BROWSER** apparaît. Seule une adresse de cet ordinateur est acceptée.
5. **STOP** arrête le programme et tout ce qu'il a démarré.

Les commandes sont dans l'annexe A. `<Name>.Api` peut être démarré de la même façon quand le projet a un serveur REST.

### Ce que fait FINALIZE

1. Il lance les tests. Un échec arrête tout.
2. Un programme C# ou Rust est compilé en Release dans le dossier `apps` des données (chapitre 19), à part du projet : vous pouvez continuer à changer le code pendant que vous utilisez la version finie. Les fichiers que la version précédente a écrits dans son dossier sont copiés dans le nouveau.
3. Un programme Python, Node.js, Java ou .NET MAUI garde ses commandes et démarre depuis son projet.
4. La version, les notes et la date sont enregistrées.

Si la compilation échoue, la version précédente reste comme elle était. .NET MAUI pour téléphones, Expo et Android views ne peuvent pas être finalisés.

### Le même programme dans un autre langage

La première liste de **RUN** contient tous les frameworks qui font le même type de programme, celui du projet en premier. Pour une fenêtre C#, choisissez par exemple **Python - Tkinter**, puis cliquez sur **RUN** : le programme est écrit, compilé et démarré dans `versions/<framework>`. Le dessin et les données sont les mêmes, et le premier programme n'est pas modifié.

![RUN](../images/run-language.png)

*RUN : le même dessin, prêt à démarrer en Python.*

MCPSoftMaker écrit tout le programme en C# et en Python, avec les frameworks cités au chapitre 11. Pour les autres, il écrit les premiers fichiers, et **WRITE WITH AI** prépare la demande. **FINALIZE** agit seulement sur le langage du projet.

### Donner le programme à d'autres personnes : PACKAGE

**PACKAGE**, à droite de **STOP**, crée des installateurs. Ils ont les mêmes pages que l'installateur de MCPSoftMaker, en onze langues : installer, réparer et désinstaller.

![PACKAGE](../images/package.png)

*PACKAGE : les systèmes, les textes de l'installateur et la signature.*

1. Choisissez **WINDOWS**, **LINUX**, **MACOS** ou les trois à la fois.
2. Vérifiez le nom, la version, l'éditeur, l'avis à accepter et l'icône.
3. Choisissez une signature si vous avez un certificat, puis cliquez sur **CREATE**. Les tests ne sont pas lancés, sauf si vous cochez **Run the tests of the program first**. Aucune fenêtre de console n'apparaît pendant l'installation ni au démarrage du programme.

| Programme | Systèmes | Ce qu'il faut à son utilisateur |
| --- | --- | --- |
| C# | Windows, Linux, macOS (WPF et Windows Forms : Windows seulement) | Rien |
| Python | Windows, Linux, macOS | Python 3.10 ou plus récent, et Internet au premier démarrage pour ses paquets |
| Rust | Le système de votre ordinateur | Rien |
| Autres langages, téléphones | Aucun | Choisissez C# ou Python dans RUN : le dessin est le même |

Les installateurs et leur `SHA256SUMS` sont dans `dist/installers` du projet, ou dans le dossier que vous choisissez. Vos données, vos fichiers `.env` et les tests n'y sont pas mis. Un programme installé garde ses données dans le dossier de son utilisateur, et la désinstallation ne les supprime pas. Il faut le SDK .NET pour créer un installateur, même pour un programme Python.

**Signature.** Sous Windows, un certificat de l'ordinateur (aussi celui d'une carte ou d'un service en ligne comme SimplySign) ou un fichier PFX signe le programme et son installateur, avec un horodatage. Le mot de passe n'est jamais enregistré. Pour Linux, GnuPG écrit une signature à côté de l'installateur. Pour macOS, la signature se fait seulement sur un Mac.

## 13. PROJECTS

![PROJECTS](../images/projects.png)

*PROJECTS.*

### Dupliquer et renommer

Une copie a son propre dossier, son propre historique Git et aucune adresse GitHub. Les noms dans son code source ne changent pas : MCPSoftMaker s'en souvient, et ses commandes les utilisent toujours. Renommer fonctionne de la même façon, et ne déplace pas le dossier.

### Exporter

Un fichier `.softmaker` est une archive ZIP :

| Contenu | Rôle |
| --- | --- |
| `project.json` | Le design : écrans, plugs, liens, fonctions, données, modèles et agents. Les objets se désignent entre eux par leur nom |
| `files/` | Les fichiers source, sauf si vous avez exporté le design seul |

Ces fichiers sont laissés de côté :

- ceux que Git ignore : compilations, paquets, bases de données locales ;
- les fichiers `.env`, sauf `.env.example` ; `secrets.json` ; les clés et certificats (`.pfx`, `.p12`, `.key`, `.pem`, `.jks`, `.keystore`). MCPSoftMaker en donne la liste ;
- les liens symboliques, qui pourraient apporter un fichier venu d'ailleurs.

Un secret écrit dans un fichier source ne peut pas être reconnu : vérifiez votre code avant de le partager.

### Importer

Un paquet peut venir de n'importe qui, donc tout est vérifié avant d'écrire quoi que ce soit :

- le format, le framework, et chaque type d'écran, de plug, d'étape et de données ;
- les liens entre les objets ;
- le chemin de chaque fichier, qui doit rester dans le projet et hors de `.git` ;
- le nombre de fichiers (50 000) et la taille totale (2 Go), mesurés pendant la lecture.

Le dossier doit être nouveau ou vide. Un import qui échoue ne laisse rien, ni dans la base de données ni sur le disque. Un design exporté seul reçoit un nouveau code de départ. Un modèle entraîné ne fait pas partie d'un design exporté seul : créez-le à nouveau.

MCPSoftMaker ne lance pas tout seul un programme importé. Il vous avertit quand le projet contient des hooks ou des serveurs MCP, que Claude Code démarrerait.

### Importer un programme fait en dehors de MCPSoftMaker

1. Dans **PROJECTS**, cliquez sur **IMPORT A PROGRAM** et choisissez son dossier.
2. MCPSoftMaker reconnaît le langage et le framework, et dit si le programme est compatible. Vérifiez le framework, puis confirmez.
3. Le programme est copié dans un nouveau projet. Son code est lu, jamais exécuté, et le design est rempli : les écrans dans **DESIGN**, les liens dans **LINKS**, les fonctions dans **FUNCTIONS**, les tables dans **DATA** et les modèles dans **MODELS**.
4. Vérifiez le design et modifiez-le. **WHOLE DESIGN**, dans **CODE AGENT**, l'envoie ensuite à l'agent.

Une partie qui n'est pas reconnue reste dans le code : dessinez-la dans **DESIGN**, ou demandez à l'agent.

### Retirer

REMOVE retire le projet de la base de données, avec ses demandes et son programme finalisé. Le dossier du projet et GitHub ne sont pas touchés.

### DELETE

Supprime définitivement le dessin, le dossier du projet et son dépôt sur GitHub, après une confirmation. Rien ne peut les faire revenir. Pour supprimer le dépôt, votre connexion à GitHub doit avoir le droit `delete_repo` ; sinon, la page du dépôt s'ouvre.

## 14. EXAMPLES

![EXAMPLES](../images/examples.png)

*EXAMPLES.*

77 exemples couvrent tous les frameworks et ces domaines : premiers pas, intelligence artificielle, entreprise, finance, jeux, médias, applications mobiles, science et éducation, sécurité, API web et sites web. 30 sont des programmes complets avec leurs tests ; 47 sont des designs. La liste complète est dans `MCPSoftMaker/Examples/README.md`.

Un exemple est un dossier avec le même contenu qu'un projet exporté. Pour ajouter le vôtre :

1. Utilisez **EXPORT DESIGN ONLY**, ou **EXPORT** pour inclure le code.
2. Extrayez l'archive dans un nouveau dossier de `MCPSoftMaker/Examples`.
3. Ajoutez `category`, `description` et `guide` dans `project.json`.
4. Installez MCPSoftMaker à nouveau.

## 15. APPLICATIONS

![APPLICATIONS](../images/applications.png)

*APPLICATIONS.*

| Type de programme | Comment il fonctionne |
| --- | --- |
| Avec une fenêtre | Dans sa propre fenêtre. Il reste ouvert quand MCPSoftMaker se ferme |
| Site web ou API web | Dans MCPSoftMaker, qui montre sa sortie et l'arrête en se fermant |

Un programme web C# reçoit un port libre quand son port habituel est pris. Chaque démarrage est compté. **NEW VERSION** ouvre RUN, où FINALIZE remplace la version. **REMOVE** supprime le programme compilé et les données qu'il a écrites dans son propre dossier ; le projet reste.

## 16. Le serveur d'API REST

Un petit programme C# à côté du vôtre, pour tous les langages et pour les téléphones.

| Requête | Réponse |
| --- | --- |
| `GET /api/status` | Le serveur fonctionne |
| `GET /api/models` | La liste des modèles |
| `POST /api/models/{name}/classify`, `/generate` ou `/chat` | La réponse d'un modèle |
| `POST /api/agents/{name}/run` | Le résultat d'un agent |

Il écoute sur `http://127.0.0.1:5080`, pour cet ordinateur seulement. Avec la variable `API_KEY`, chaque requête doit l'envoyer dans l'en-tête `X-Api-Key`. Ajoutez une vraie connexion par compte et HTTPS avant de le publier.

## 17. Le serveur MCP

| Installation | Commande |
| --- | --- |
| Windows (PowerShell) | `claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp` |
| Linux | `claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp` |
| macOS | `claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp` |

| Outil | Ce qu'il fait |
| --- | --- |
| `open_interface` | Ouvre l'interface graphique de MCPSoftMaker sur l'ordinateur de l'utilisateur. |
| `list_projects` | Donne la liste des projets avec leur dossier, leur type et le nombre de demandes en attente. |
| `list_applications` | Donne la liste des programmes finalisés que l'utilisateur démarre depuis la page APPLICATIONS. |
| `list_examples` | Donne la liste des exemples que import_project peut importer, avec leur framework et leur contenu. |
| `import_project` | Crée un projet à partir d'un exemple de list_examples, ou d'un fichier .softmaker exporté par MCPSoftMaker. N'écrase jamais un dossier existant. Le code d'un fichier peut venir de n'importe qui : lisez-le avant de le lancer. |
| `inspect_external_project` | Examine un dossier de code écrit en dehors de MCPSoftMaker et dit s'il peut être importé. Il n'exécute jamais ce code. |
| `import_external_project` | Importe ce programme dans un nouveau projet, et remplit son design à partir du code. |
| `export_project` | Écrit un projet dans un seul fichier .softmaker, pour le garder ou le donner. Les fichiers ignorés par Git et ceux qui contiennent des secrets sont laissés de côté. |
| `duplicate_project` | Copie un projet, avec son design et son code source, dans un nouveau dossier à côté de l'original. |
| `list_options` | Donne la liste des langages, des frameworks avec leurs licences, des types de stockage, des contrôles et des étapes de fonction. |
| `get_design` | Renvoie le design complet d'un projet : écrans, contrôles, liens, données et fonctions. |
| `create_project` | Crée un projet sur le disque local, avec ses premiers fichiers et un dépôt Git. N'écrase jamais un dossier existant. |
| `add_screen` | Ajoute une fenêtre, une page web ou une ressource d'API à un design. |
| `add_control` | Place un contrôle sur un écran, ou un point d'accès dans une ressource d'API (kind est la méthode HTTP et text la route). Les positions sont en pixels depuis le coin en haut à gauche. |
| `link_screens` | Relie deux écrans, si besoin par le contrôle qui ouvre le second. |
| `add_data_source` | Ajoute une base de données ou un fichier à un design. Ne crée pas le fichier. |
| `add_function` | Ajoute une fonction faite d'étapes qui s'exécutent l'une après l'autre. |
| `set_properties` | Règle les propriétés d'un écran, d'un plug, d'un lien, d'une fonction, d'une étape ou d'une source de données. Sans valeurs, donne la liste de celles que cet objet peut avoir. |
| `set_colors` | Donne un thème de couleurs à tous les écrans ou à l'un d'eux, et à leurs boutons. |
| `create_text_generator` | Entraîne un petit modèle de langage sur les textes de l'utilisateur, sur cet ordinateur, et l'ajoute au projet en code C# portable. Prend le nombre de minutes donné. Il imite un style : il ne connaît pas de faits et ne répond pas aux questions. |
| `create_text_classifier` | Entraîne un modèle qui range des textes par catégories, à partir d'un fichier CSV, et l'ajoute au projet en code C# portable. |
| `add_ollama_model` | Ajoute le client C# d'un grand modèle existant (LLM ou multimodal) exécuté par Ollama. Ne télécharge pas le modèle. |
| `train_model` | Entraîne un modèle de questions et réponses, de prédiction d'un nombre ou de groupes de textes, à partir d'un fichier CSV. |
| `retrain_model` | Réentraîne un modèle du projet avec de nouvelles données, et compare les deux versions. |
| `list_micro_models` | Donne la liste des micro-modèles de Microsoft, Google, Meta, IBM et d'autres, avec leur taille, leur licence et leurs liens. |
| `combine_models` | Fait un seul modèle à partir de plusieurs modèles du projet. |
| `use_model` | Place un modèle dans un écran prêt, ou parmi les outils des agents. |
| `ask_model` | Interroge un modèle du projet, pour l'essayer. |
| `describe_model` | Lit ou change la fiche d'un modèle : étiquettes, versions, qualité et utilisation. |
| `create_api_server` | Ajoute au projet un serveur d'API REST en C#, avec une route pour chacun de ses modèles IA, ou met ces routes à jour. |
| `quick_create` | Crée d'un coup les tables, les écrans ou les routes, les liens et les fonctions d'un programme, d'après ce qu'il gère. |
| `write_program` | Écrit le code source d'un programme C# ou Python à partir de son dessin, sans aucun modèle, et rend la liste de ce qui reste à compléter. |
| `add_ready_screens` | Dessine des écrans prêts à l'emploi avec leurs fonctions, à modifier ensuite : science, administration, finance, montage vidéo et audio, jeu vidéo. |
| `create_agent` | Ajoute un agent IA au programme de l'utilisateur, en code C# : un agent simple, ou un agent récursif qui confie du travail à d'autres agents. Le même nom change ses paramètres. |
| `add_skill` | Ajoute un skill Claude Code à un projet, dans .claude/skills. Ne remplace jamais un skill existant. |
| `add_subagent` | Ajoute un sous-agent Claude Code à un projet, dans .claude/agents. Ne remplace jamais un sous-agent existant. |
| `add_hook` | Ajoute un hook à .claude/settings.json : une action que Claude Code exécute tout seul lors d'un événement. À utiliser seulement si l'utilisateur l'a demandé. |
| `add_mcp_server` | Déclare un serveur MCP dans .mcp.json : un nouveau serveur C# écrit pour le projet (donnez serverTools), un programme existant (donnez command) ou un serveur distant (donnez url). |
| `get_next_request` | Prend la plus ancienne demande que l'utilisateur a laissée pour Claude Code dans l'interface. Faites le travail dans le dossier du projet, puis appelez complete_request. |
| `complete_request` | Enregistre le résultat d'une demande prise avec get_next_request. |

Dans le dépôt GBNEWS, `/softmaker` ouvre la fenêtre et `/softmaker work` traite les demandes en attente.

## 18. Git et GitHub

SYNCHRONIZE enregistre les changements, reçoit ceux de GitHub, puis envoie les vôtres. Un conflit n'est jamais forcé : l'échange est annulé et le conflit doit être résolu dans un éditeur. MCPSoftMaker utilise la connexion Git de votre ordinateur et ne voit jamais votre mot de passe.

## 19. Données et sécurité

| Élément | Emplacement |
| --- | --- |
| Dossier des données sous Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Dossier des données sous Linux et autres Unix | `~/.local/share/MCPSoftMaker` |
| Dossier des données sous macOS | `~/Library/Application Support/MCPSoftMaker` |
| Base de données | `softmaker.db`, dans le dossier des données, ou le fichier indiqué par `MCPSOFTMAKER_DB` |
| Programmes C# et Rust finalisés | `apps`, à côté de la base de données |
| Langue de l'interface | `language.txt`, à côté de la base de données |
| Vue de l'interface | `view.txt`, à côté de la base de données |
| Programme installé et exemples | `%LOCALAPPDATA%\Programs\MCPSoftMaker Demo` sous Windows, `~/.local/opt/mcpsoftmaker-demo` sous Linux, `~/Applications/MCPSoftMaker Demo.app` sous macOS |
| Design lu par Claude Code | `.softmaker/DESIGN.md`, dans chaque projet |
| Paramètres des agents | `.softmaker/agents`, dans le projet |
| Outils de Claude Code | `.claude` et `.mcp.json`, dans le projet |

| Table | Contenu |
| --- | --- |
| SoftProject | Les projets, avec leur dossier, leur framework et leurs options |
| SoftApp | Les versions finalisées, leurs notes et leurs démarrages |
| Screen, ScreenControl, ScreenLink | Les écrans, leurs plugs et les liens |
| SoftFunction, FunctionNode, NodeLink | Les fonctions, leurs étapes et les liens |
| DataSource, AiModel | Les données, les modèles et les agents |
| ClaudeRequest | Les demandes et leurs résultats |

- Rien n'est chiffré dans la base de données : n'écrivez jamais de mot de passe dans un design ou une demande. Pour protéger les données d'un programme fini, donnez au projet la bibliothèque de sécurité et chiffrez les données vous-même.
- Les programmes sont démarrés sans shell, donc un nom n'est jamais lu comme une commande.
- La base de données d'une version antérieure est mise à jour au premier démarrage.
- MCPSoftMaker n'envoie rien de lui-même. Claude Code, GitHub et les gestionnaires de paquets utilisent Internet quand vous les demandez.

### Sécurité, chiffrement et communication

Un projet peut recevoir une bibliothèque de sécurité maison, **sans paquet externe**, écrite pour C# et pour Rust. Elle est copiée dans le projet sous le nom `<Name>.Security` (un module Rust `security`), et les palettes DESIGN et FUNCTIONS reçoivent des étapes de sécurité (chiffrer, déchiffrer, hacher, signer, vérifier une signature, échanger une clé, dériver une clé d'un mot de passe, ainsi que le serveur TCP, connecter, envoyer et recevoir).

| Partie | Contenu |
| --- | --- |
| Chiffrements | AES-256-GCM et ChaCha20-Poly1305 (authentifiés), mots de passe PBKDF2, SHA-2, HMAC ; en C# aussi RSA-OAEP, ECDH et ECDSA |
| Post-quantique | ML-KEM-768 (FIPS 203), écrit de zéro sur un Keccak maison, avec une enveloppe qui le combine à un chiffrement rapide. Les versions C# et Rust concordent octet pour octet |
| Communication | Un client et un serveur TCP sur IPv4 et IPv6 à la fois, avec un mode sécurisé en option : TLS en C#, un canal chiffré par ML-KEM en Rust |

Les chiffrements courants en C# utilisent la cryptographie intégrée à la plateforme, qui est éprouvée ; le ML-KEM post-quantique et les empreintes sont maison, pour qu'un programme ne dépende de rien d'extérieur. La cryptographie maison est fournie pour ce produit ; auditez-la avant un usage à fort enjeu.

Un projet C# peut aussi être **obscurci et protégé** au moment de la finalisation. L'obscurcissement masque les chaînes de texte en clair du programme, sur une copie pour que votre propre source ne soit jamais modifiée. L'anti-altération construit une version Release durcie sans symboles, fait que le programme refuse de s'exécuter sous un débogueur, et le scelle avec sa propre empreinte. Un programme managé ne peut pas garder un vrai secret : cela arrête donc l'altération occasionnelle et le débogage ordinaire, pas un rétro-ingénieur patient.

### E-mail

La palette FUNCTIONS possède un groupe **Email** pour qu'un programme traite le courrier électronique comme client, comme serveur, ou les deux. Un client ouvre une boîte aux lettres et envoie en SMTP, lit en IMAP ou POP3, compose un message avec ses pièces jointes et le remet. Un serveur écoute les messages en SMTP sur IPv4 et IPv6 et les prend un par un. Pour le traitement, un message reçu est analysé en ses parties et le courrier entrant est filtré par des règles sur l'expéditeur, le sujet ou le contenu. Claude Code les écrit avec la bibliothèque de courrier du projet, comme MailKit pour C# ; rien n'est envoyé tant que le programme n'est pas lancé, et le design n'enregistre que l'intention et les noms, jamais un compte ni un mot de passe.

### Appareils : USB, port série et MQTT

Les plugs **IoT** relient un programme à une carte électronique ou à un instrument : Arduino, ESP32, récepteur GPS, balance. **SerialConnection** choisit le port et sa vitesse, et **SerialMonitor** montre les lignes qui arrivent : chacune peut lancer une fonction. **SensorGauge** montre une valeur, **DeviceSwitch** envoie un ordre et **DeviceTable** liste les objets.

- **Read sensor value** prend un nombre par son nom : `temp` dans la ligne `temp=21.5;hum=48`.
- Le port **Simulator** est un appareil qui n'existe pas. Il envoie une température, une humidité, une lumière et une position GPS, pour essayer le programme sans le matériel.
- **Send over MQTT** et **Read from MQTT** dialoguent avec les objets connectés par un serveur : `mqtt://` ou, chiffré, `mqtts://`. Le mot de passe reste dans une variable d'environnement.
- Un téléphone ne donne pas de port série à ses applications : utilisez-y MQTT. MCPSoftMaker écrit ces parties en C# et en Python ; dans un autre langage, l'agent les écrit.

![SensorStation](../images/devices.png)

*DESIGN: SensorStation.*

### Cartes et positions GPS

**MapView** montre les points d'une table sur une carte que l'utilisateur déplace et agrandit. Donnez-lui les champs de la latitude, de la longitude et du nom. **GpsInput** vérifie une position saisie, **Read GPS position** lit un récepteur, **Distance between points** donne les kilomètres et **Show on map** marque un lieu.

- Le fond vient d'OpenStreetMap et demande Internet. **Address of another background** prend l'adresse d'un autre serveur de cartes, avec `{z}`, `{x}` et `{y}`. Avec **None**, les points sont dessinés seuls.
- Gardez la mention « © OpenStreetMap contributors » sur la carte, et lisez les conditions d'utilisation de son serveur avant de donner votre programme à beaucoup de monde.

## 20. Structure du code source

| Dossier | Contenu |
| --- | --- |
| `src/MCPSoftMaker.Core` | La base de données, le design, l'écriture des projets, les paquets, RUN, les applications, les modèles, les agents, Git et Claude Code |
| `src/MCPSoftMaker` | La fenêtre (Avalonia) et le serveur MCP |
| `src/MCPSoftMaker/Languages` | Les traductions de l'interface : un fichier par langue, où le texte anglais est la clé |
| `Examples` | Les exemples |
| `tests/MCPSoftMaker.Tests` | Les tests |
| `Documents` | Les documents en onze langues, leurs images et `build.py`, qui écrit les fichiers PDF |

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

Pour les tests rapides seulement, ajoutez `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`.

## 21. Limites

- Le design est lu dans le code quand un programme est importé. Les changements faits ensuite dans le code n'apparaissent pas dans l'interface.
- Un dépôt GitHub doit d'abord être créé sur GitHub.
- Les programmes que MCPSoftMaker écrit lui-même ont été construits et essayés avec les frameworks C# cités au chapitre 11. La version mobile n'a été essayée que sur un ordinateur.
- MCPSoftMaker est compilé, installé et testé sous Windows, Linux (Ubuntu) et macOS par GitHub Actions. Sous macOS, tous les tests tournent sauf celui qui vérifie que la disposition est la même dans toutes les langues, qui dépend de la mesure du texte du système. Sous Linux et macOS, personne n'a encore utilisé sa fenêtre à la main. Un autre système Unix, comme FreeBSD, demande une version de .NET 11 pour lui, et n'a pas été essayé.
- Sous Linux et macOS, **STOP** arrête aussitôt un programme finalisé qui a une fenêtre, sans proposer d'enregistrer.
- Les 30 exemples complets ont été compilés, et leurs tests réussissent. Les 47 designs ont été importés ; les programmes que Claude Code en écrit n'ont pas été testés.
- RUN et FINALIZE ont été testés avec des projets C#, Python et Rust. Les commandes pour Node.js et Java sont celles de leur README, mais n'ont pas été essayées depuis RUN.
- La fenêtre Kivy et le projet Android Java n'ont pas été lancés. Aucune application n'a été installée sur un téléphone. .NET MAUI pour ordinateur a été démarré sous Windows, pas sur un Mac.
- Les Dockerfiles et les workflows GitHub Actions n'ont pas été lancés.
- Les agents ont été testés avec des serveurs Claude et Ollama simulés.
- L'interface et les documents anglais font référence : les traductions ont été écrites par Claude et n'ont pas été vérifiées par des personnes de langue maternelle.
- Les programmes Python que MCPSoftMaker écrit ont été essayés sous Windows, avec Python 3.13.
- Le port série a été essayé avec un appareil simulé, et MQTT avec un serveur de test : aucune vraie carte électronique ni aucun récepteur GPS n'a été branché.
- Les installateurs de PACKAGE ont été créés sous Windows pour les trois systèmes. Ceux de Windows ont été essayés : installation et désinstallation. Ceux de Linux et de macOS n'ont pas été démarrés, ceux des programmes Rust n'ont pas été créés, et la signature d'Apple n'a pas été essayée.
- Seul Claude Code a été essayé avec MCPSoftMaker. Les autres agents sont lancés comme l'indiquait la documentation de leurs éditeurs en décembre 2026, et peuvent changer.
- Relisez et testez toujours le code généré avant de le publier.

## Annexe A. Les frameworks et leurs commandes

| Id | Framework | Langage | Type | Licence | Commande |
| --- | --- | --- | --- | --- | --- |
| `avalonia` | Avalonia | C# | GUI application | MIT | `dotnet run --project src/App` |
| `wpf` | WPF (Windows only) | C# | GUI application | MIT | `dotnet run --project src/App` |
| `winforms` | Windows Forms (Windows only) | C# | GUI application | MIT | `dotnet run --project src/App` |
| `maui-desktop` | .NET MAUI: Windows and Mac | C# | GUI application | MIT | `dotnet run --project src/App` |
| `razor` | ASP.NET Core Razor Pages | C# | Web server | MIT | `dotnet run --project src/App` |
| `mvc` | ASP.NET Core MVC | C# | Web server | MIT | `dotnet run --project src/App` |
| `blazor` | Blazor Server | C# | Web server | MIT | `dotnet run --project src/App` |
| `minimalapi` | ASP.NET Core Minimal API | C# | API web | MIT | `dotnet run --project src/App` |
| `controllers` | ASP.NET Core Controllers | C# | API web | MIT | `dotnet run --project src/App` |
| `tkinter` | Tkinter | Python | GUI application | PSF | `python -m app.main` |
| `pyside6` | PySide6 (Qt) | Python | GUI application | LGPL-3.0 | `python -m app.main` |
| `flask` | Flask with Jinja2 pages | Python | Web server | BSD-3-Clause | `python -m app.main` |
| `django` | Django | Python | Web server | BSD-3-Clause | `python manage.py runserver` |
| `fastapi-jinja2` | FastAPI with Jinja2 pages | Python | Web server | MIT / BSD-3-Clause | `python -m uvicorn app.main:app --reload` |
| `fastapi` | FastAPI | Python | API web | MIT | `python -m uvicorn app.main:app --reload` |
| `electron` | Electron | TypeScript | GUI application | MIT | `npm start` |
| `express-ejs` | Express with EJS pages | TypeScript | Web server | MIT / Apache-2.0 | `npm start` |
| `react` | React (TSX, TypeScript) | TypeScript | Web server | MIT | `npm start` |
| `react-jsx` | React (JSX, JavaScript) | TypeScript | Web server | MIT | `npm start` |
| `express` | Express | TypeScript | API web | MIT | `npm start` |
| `swing` | Swing | Java | GUI application | GPL-2.0 with Classpath Exception | `mvn compile exec:java` |
| `spring-thymeleaf` | Spring Boot with Thymeleaf pages | Java | Web server | Apache-2.0 | `mvn spring-boot:run` |
| `spring-api` | Spring Boot REST | Java | API web | Apache-2.0 | `mvn spring-boot:run` |
| `egui` | egui (eframe) | Rust | GUI application | MIT / Apache-2.0 | `cargo run` |
| `axum-askama` | Axum avec pages Askama | Rust | Web server | MIT / Apache-2.0 | `cargo run` |
| `axum` | Axum | Rust | API web | MIT | `cargo run` |
| `avalonia-mobile` | Avalonia: Android, iPhone and computer | C# | Mobile application | MIT | `dotnet run --project src/App.Desktop` |
| `maui` | .NET MAUI: Android and iPhone | C# | Mobile application | MIT | `dotnet build src/App -t:Run -f net11.0-android` |
| `pwa` | Blazor WebAssembly: web application that the phone installs | C# | Mobile application | MIT | `dotnet run --project src/App` |
| `kivy` | Kivy: Android, iPhone and computer | Python | Mobile application | MIT | `python -m app.main` |
| `expo` | React Native with Expo: Android and iPhone | TypeScript | Mobile application | MIT | `npm start` |
| `android-java` | Android views | Java | Mobile application | Apache-2.0 | `gradle installDebug` |
| `dioxus` | Dioxus : Android, iPhone et ordinateur | Rust | Mobile application | MIT / Apache-2.0 | `cargo run` |

`App` est le nom du projet. Les paquets d'un projet Python ou Node.js sont installés d'abord : RUN le fait tout seul.

## Annexe B. Les plugs

### D'un écran ou d'une page

| Champ | Plugs |
| --- | --- |
| Display | **Label**, **ProgressBar**, **Image**, **TextViewer**, **Heading** (Titre d'une page ou d'une de ses parties), **Badge** (Mot court qui montre un état), **Avatar** (Petite image d'une personne ou d'une entreprise), **Note** (Conseil ou explication que l'utilisateur lit seulement) |
| Action | **Button**, **FileDialog**, **AddButton** (Lance la fonction qui ajoute quelque chose), **SaveButton** (Lance la fonction qui enregistre le formulaire), **DeleteButton** (Lance la fonction qui retire la ligne choisie), **SearchButton** (Lance la fonction qui trouve des lignes), **RefreshButton** (Relit les données), **PrintButton** (Lance la fonction qui imprime), **ExportButton** (Lance la fonction qui écrit un fichier) |
| Input | **TextBox**, **PasswordBox**, **TextArea**, **CheckBox**, **RadioButton**, **ComboBox**, **DatePicker**, **Slider** |
| Data | **ListBox**, **DataGrid**, **TreeView**, **Chart**, **FileViewer**, **SummaryTable** (Petit tableau avec les totaux), **RecentList** (Les dernières lignes d'une table), **FavoriteList** (Les lignes que l'utilisateur a choisi de garder) |
| Structure | **Panel**, **Tabs**, **Menu**, **StatusBar**, **CardPanel** (Cadre autour de ce qui va ensemble), **GroupBox** (Champs du même sujet, avec leur titre), **Sidebar** (Zone sur le côté de l'écran), **Header** (Zone en haut de l'écran), **Toolbar** (Zone des boutons les plus utilisés), **DetailPane** (Zone qui montre la ligne choisie) |
| Service | **Scheduler**, **WebRequest**, **ServiceSwitch** (Met en marche ou arrête un service du programme), **ConnectionState** (Dit si le service répond), **ServerAddress** (Adresse du service, tapée par l'utilisateur), **SyncButton** (Demande au service les dernières données), **ServiceLog** (Ce que le service a répondu), **ServiceTable** (Services que le programme utilise, depuis une table) |
| AI | **AiModel**, **AiChat**, **PromptBox** (Question ou ordre pour l'IA), **AnswerBox** (Réponse de l'IA), **AskButton** (Envoie la question à l'IA), **ModelPicker** (Modèle qui répond), **AnswerHistory** (Questions et réponses d'avant), **CreativitySlider** (Liberté laissée aux réponses) |
| Finance | **PortfolioTable** (Positions avec leur coût, leur valeur et leur gain), **BudgetTable** (Budget de chaque mois, avec l'écart), **LedgerTable** (Écritures comptables : les débits sont toujours égaux aux crédits), **LoanCalculator** (Mensualités d'un prêt et son échéancier), **CurrencyConverter** (Montant converti au taux d'une date donnée), **AmountInput** (Montant d'argent, vérifié pendant la saisie), **TransactionTable** (Paiements reçus et versés), **ExpenseTable** (Dépenses avec leur date et leur genre) |
| Science | **FunctionPlot** (Courbes d'une ou plusieurs fonctions, avec zoom et valeur sous le pointeur), **ScatterPlot** (Points mesurés, avec barres d'erreur et courbe ajustée), **Histogram** (Distribution d'une série, avec le nombre de classes), **Heatmap** (Tableau de valeurs affichées en couleurs, avec une échelle), **SurfacePlot** (Surface en trois dimensions qui tourne avec le pointeur), **SpectrumPlot** (Amplitude pour chaque fréquence d'un signal), **FormulaEditor** (Formule écrite par l'utilisateur, vérifiée pendant la frappe. Elle est analysée, jamais exécutée comme du code), **MatrixGrid** (Matrice que l'utilisateur remplit), **UnitConverter** (Valeur avec son unité, convertie exactement), **StatisticsPanel** (Résumé d'une série : nombre, moyenne, médiane, écart type, quartiles), **SimulationView** (Dessin d'un modèle qui change avec le temps : démarrer, pause, pas et vitesse), **SensorInput** (Mesures lues sur un instrument, avec leur heure et leur unité), **MoleculeViewer** (Molécule en trois dimensions, lue dans un fichier MOL ou PDB) |
| Administration | **LoginForm** (Nom et mot de passe, avec les erreurs et la connexion en cours), **UserTable** (Utilisateurs du programme : chercher, ajouter, désactiver), **RoleMatrix** (Permissions de chaque rôle), **AuditLog** (Qui a fait quoi et quand. Il est seulement lu, jamais modifié), **CalendarView** (Calendrier avec des événements : jour, semaine ou mois), **ApprovalList** (Demandes à approuver ou à refuser, avec un commentaire), **DocumentList** (Documents avec leurs versions et une recherche), **InvoiceEditor** (Facture ou devis : lignes, taxes et total), **EmployeeTable** (Employés et leurs dossiers), **StockTable** (Stock avec une alerte sous le minimum), **SignatureBox** (Signature dessinée avec le pointeur ou le doigt), **KpiTile** (Un chiffre important avec son évolution), **PrintPreview** (Pages telles qu'elles seront imprimées ou enregistrées en PDF), **SettingsForm** (Réglages du programme, vérifiés avant d'être enregistrés) |
| Video and audio | **VideoPlayer** (Vidéo avec lecture, pause, image par image et temps), **Timeline** (Pistes vidéo et audio : déplacer, couper et raccourcir les clips, avec la tête de lecture), **MediaBin** (Fichiers importés avec une miniature et une durée, à faire glisser sur la timeline), **WaveformView** (Forme d'un son, pour en choisir une partie), **AudioMixer** (Niveau, balance, muet et solo pour chaque piste), **Equalizer** (Niveau de chaque bande de fréquences), **LevelMeter** (Niveau du son, avec un signal quand il est trop fort), **EffectsPanel** (Effets du clip choisi et leurs réglages), **TransitionsPanel** (Transitions entre deux clips), **ColorPanel** (Couleurs de l'image, avec une vue avant et après), **SubtitleEditor** (Sous-titres, lus et enregistrés en SRT ou VTT), **RecorderPanel** (Enregistre une source que l'utilisateur a choisie et qu'il voit), **ExportPanel** (Écrit le résultat, avec sa progression et un moyen de l'arrêter) |
| Games | **GameCanvas** (Zone où le jeu est dessiné, avec un pas de temps fixe), **SpriteView** (Image qui bouge, avec ses animations et ses limites), **TileMap** (Carte faite de tuiles, avec celles qui arrêtent le joueur), **Hud** (Informations dessinées par-dessus le jeu), **HealthBar** (Santé ou énergie d'un personnage), **Inventory** (Objets du joueur : utiliser, déplacer, poser), **Minimap** (Petite carte avec la position du joueur), **DialogueBox** (Paroles d'un personnage et réponses du joueur), **VirtualJoystick** (Joystick sur un écran tactile), **GameMenu** (Premier menu et menu de pause), **LevelSelector** (Niveaux, avec ceux qui sont encore verrouillés), **ScoreBoard** (Meilleurs scores) |
| Mathematics | **NumberInput** (Nombre tapé par l'utilisateur, vérifié pendant la frappe), **ResultBox** (Résultat d'un calcul, en lecture seule), **EquationEditor** (Équation écrite par l'utilisateur et affichée comme dans un livre), **GeometryCanvas** (Points, droites, cercles et angles que l'utilisateur déplace), **VectorGrid** (Vecteurs que l'utilisateur remplit), **GraphCanvas** (Graphe de points reliés par des traits, avec le chemin le plus court), **PercentInput** (Pourcentage, vérifié pendant la saisie), **NumberSeries** (Nombres d'une suite, un par ligne) |
| Physics | **QuantityInput** (Grandeur physique : un nombre avec son unité dans l'indication), **CircuitEditor** (Circuit électrique : composants, fils, tension et courant), **OscilloscopeView** (Signal tracé en fonction du temps, avec sa période et son amplitude), **TrajectoryView** (Trajet d'un corps en mouvement, avec sa vitesse et ses forces), **OpticsBench** (Rayons de lumière à travers des lentilles et des miroirs), **InstrumentDial** (Cadran d'un instrument, avec ses limites et une alerte), **MeasurementTable** (Valeurs mesurées avec leur heure), **QuantitySlider** (Grandeur à changer à la souris, entre deux limites) |
| Biology | **SequenceEditor** (Séquence d'ADN, d'ARN ou de protéine tapée ou collée par l'utilisateur), **SequenceAlignment** (Séquences alignées, avec leurs différences en couleur), **SpeciesTree** (Arbre de parenté entre espèces ou séquences), **MicroscopeView** (Image de microscope avec son échelle, pour mesurer et compter les cellules), **PlateGrid** (Plaque de puits, avec l'échantillon et la valeur de chacun), **PopulationPlot** (Croissance d'une ou de plusieurs populations dans le temps), **SampleTable** (Échantillons avec leur date et leur origine), **SpeciesPicker** (Espèce à choisir dans une table) |
| Communication | **ConversationList** (Conversations de l'utilisateur, la dernière en premier), **MessageList** (Messages d'une conversation, dans l'ordre du temps), **MessageBox** (Message que l'utilisateur écrit, sur plusieurs lignes), **ContactPicker** (Personne à choisir parmi les contacts), **CallPanel** (Appel vocal ou vidéo, avec sa durée), **PresenceLight** (Indique qui est en ligne, occupé ou absent), **SubjectBox** (Sujet du message), **AttachmentList** (Fichiers qui vont avec le message) |
| IoT | **SensorGauge** (Niveau d'un capteur entre son minimum et son maximum), **DeviceSwitch** (Allume ou éteint une lampe, un moteur ou un relais de l'appareil), **DeviceTable** (Objets connectés, à partir d'une table), **SerialConnection** (Choisit le port série ou USB d'un appareil et le connecte : Arduino, ESP32, récepteur GPS, instrument), **SerialMonitor** (Lignes que l'appareil envoie. Chacune peut lancer une fonction), **DevicePicker** (Appareil à choisir parmi ceux connus), **CommandBox** (Ordre à envoyer à l'appareil), **ThresholdSlider** (Limite à partir de laquelle une alerte commence), **BatteryLevel** (Charge qui reste dans l'appareil), **AlarmLight** (Dit si une limite est dépassée) |
| Maps | **MapView** (Carte avec les points GPS d'une table. L'utilisateur la déplace, l'agrandit, choisit un point ou marque un lieu), **GpsInput** (Position GPS saisie par l'utilisateur : latitude et longitude, vérifiées), **PlacePicker** (Lieu à choisir parmi ceux enregistrés), **PlaceList** (Lieux enregistrés, depuis une table), **RouteTable** (Étapes d'un trajet, avec leur distance), **AddressInput** (Adresse postale tapée par l'utilisateur), **DistanceBox** (Distance en kilomètres), **RadiusSlider** (Distance de recherche autour d'un lieu) |

### D'une application mobile, en plus

| Champ | Plugs |
| --- | --- |
| Mobile | **AppBar** (Barre en haut : retour, titre et actions), **BottomTabs** (Écrans principaux, en bas), **Drawer** (Menu qui glisse depuis le côté), **FloatingButton** (Action principale de l'écran), **SwipeList** (Liste à tirer vers le bas pour l'actualiser, avec des actions quand un élément glisse), **CameraView** (Appareil photo. L'autorisation est demandée à la première utilisation), **BarcodeScanner** (Lit un QR code ou un code-barres), **MotionSensor** (Mouvement et direction du téléphone), **Notification** (Notification, même quand l'application est fermée), **BiometricLogin** (Connexion par le doigt ou le visage, avec le système), **ShareButton** (Envoie un texte ou un fichier à une autre application) |

### D'une API web

| Champ | Plugs |
| --- | --- |
| Endpoint | **GET**, **POST**, **PUT**, **PATCH**, **DELETE**, **HEAD**, **SEARCH**, **OPTIONS** |

## Annexe C. Les étapes d'une fonction

| Champ | Étape | Ce qu'il fait |
| --- | --- | --- |
| General | Event | Démarre la fonction : un événement d'un contrôle, une requête, le démarrage du programme |
| General | Read value | Lit un contrôle ou un paramètre de requête |
| General | Set value | Change un contrôle ou la réponse |
| General | Open screen | Montre un écran ou une page |
| General | Close screen | Ferme un écran |
| General | Read data | Lit une base de données ou un fichier |
| General | Write data | Ajoute ou modifie des données |
| General | Delete data | Supprime des données |
| General | Condition | Choisit un chemin : nommez les liens yes et no |
| General | Loop | Répète les étapes suivantes |
| General | Calculate | Calcule un résultat |
| General | Call API | Appelle un service web |
| General | Ask model | Envoie un texte à un modèle IA du projet |
| General | Run agent | Donne une tâche à un agent IA du projet |
| Science | Statistics | Moyenne, écart type, corrélation, test |
| Science | Solve equation | Trouve les valeurs qui résolvent une équation ou un système |
| Science | Fit curve | Trouve la courbe la plus proche des points mesurés |
| Science | Transform signal | Filtre, spectre, lissage |
| Science | Simulate | Calcule l'état suivant d'un modèle |
| Science | Convert units | Change l'unité d'une valeur |
| Science | Read measurements | Lit un instrument ou un fichier de mesures |
| Science | Compute average | Moyenne de valeurs : (First + Second) / 2 |
| Administration | Check permission | S'arrête quand l'utilisateur n'a pas le droit |
| Administration | Approve or refuse | Enregistre la décision et qui l'a prise |
| Administration | Write audit log | Enregistre qui a fait quoi et quand |
| Administration | Create PDF | Écrit un document à imprimer ou à envoyer |
| Administration | Send email | Envoie un message après la confirmation de l'utilisateur |
| Administration | Schedule task | Exécute les étapes suivantes plus tard ou régulièrement |
| Administration | Back up data | Copie les données et vérifie la copie |
| Administration | Create task | Ajoute une tâche à une table, avec sa date |
| Finance | Calculate loan | Mensualités et échéancier d'un prêt |
| Finance | Convert currency | Utilise le taux d'une date donnée |
| Finance | Value portfolio | Valeur, gain et risque des positions |
| Finance | Post entry | Enregistre une écriture comptable : débits égaux aux crédits |
| Finance | Compute tax | Taxe sur un montant : Amount * Rate / 100 |
| Finance | Compute discount | Prix après une remise : Price * (1 - Discount / 100) |
| Finance | Record payment | Ajoute un paiement à une table |
| Finance | Find invoices | Trouve les factures qui remplissent une condition |
| Video and audio | Import media | Lit une vidéo, un son ou une image, et ses propriétés |
| Video and audio | Cut clip | Garde une partie d'un clip, sans changer le fichier original |
| Video and audio | Join clips | Met des clips l'un après l'autre, avec une transition |
| Video and audio | Apply effect | Change l'image ou le son d'un clip |
| Video and audio | Mix audio | Combine des sons avec leurs niveaux |
| Video and audio | Add subtitles | Ajoute des textes avec leurs temps |
| Video and audio | Export media | Écrit le fichier final, avec sa progression |
| Video and audio | Add to playlist | Ajoute un fichier à la table de la liste de lecture |
| Games | Game loop | Répète les étapes suivantes à chaque pas de temps |
| Games | Read player input | Clavier, souris, manette ou écran tactile |
| Games | Move object | Change une position à partir d'une vitesse |
| Games | Detect collision | Dit quels objets se touchent |
| Games | Create object | Ajoute un ennemi, un tir ou un objet |
| Games | Change score | Points, vies, niveau |
| Games | Play sound | Musique ou effet |
| Games | Save game | Garde la progression du joueur |
| Mobile | Take picture | Appareil photo ou galerie du téléphone |
| Mobile | Read position | Position du téléphone, si l'utilisateur l'autorise |
| Mobile | Send notification | Message sur le téléphone, maintenant ou plus tard |
| Mobile | Vibrate | Court signal dans la main |
| Mobile | Share | Donne un texte ou un fichier à une autre application |
| Mobile | Load from server | Lit les dernières données d'un service web |
| Mobile | Save on the phone | Garde les valeurs, même sans réseau |
| Mobile | Show alert | Informe l'utilisateur par-dessus l'écran |
| Security | Encrypt data | Chiffre un texte ou des octets, avec un chiffrement classique ou post-quantique |
| Security | Decrypt data | Relit des données qui ont été chiffrées |
| Security | Hash data | Calcule une empreinte des données avec SHA-2 |
| Security | Sign data | Signe les données avec une clé privée |
| Security | Check signature | Vérifie une signature avec une clé publique |
| Security | Exchange key | Convient d'une clé partagée avec l'autre partie |
| Security | Key from password | Dérive une clé d'un mot de passe avec PBKDF2 |
| Security | Start TCP server | Écoute les connexions sur IPv4 et IPv6, avec un mode sécurisé en option |
| Security | Connect over TCP | Ouvre une connexion vers un serveur, avec un mode sécurisé en option |
| Security | Send over TCP | Envoie un message sur une connexion |
| Security | Receive over TCP | Lit le message suivant d'une connexion |
| Email | Open mailbox | Se connecte à une boîte aux lettres comme client avec SMTP, IMAP ou POP3 |
| Email | Fetch email | Lit les messages de la boîte aux lettres, avec un filtre |
| Email | Compose email | Construit un message avec son corps et ses pièces jointes |
| Email | Deliver email | Envoie un message composé par la connexion |
| Email | Parse email | Analyse un message reçu en ses parties |
| Email | Filter email | Trie les messages entrants par des règles |
| Email | Start email server | Reçoit des messages en SMTP sur IPv4 et IPv6 |
| Email | Receive email | Prend le message suivant reçu par le serveur |
| Mathematics | Evaluate formula | Calcule la formule que l'utilisateur a tapée à l'étape précédente |
| Mathematics | Derive or integrate | Pente d'une fonction, ou aire sous sa courbe |
| Mathematics | Compute matrices | Produit, inverse et déterminant, après contrôle des tailles |
| Mathematics | Find shortest way | Chemin le plus court entre deux points d'un graphe |
| Mathematics | Draw random numbers | Nombres tirés entre deux limites, pour un essai ou un jeu |
| Mathematics | Compute percentage | Part d'un tout : Part / Total * 100 |
| Mathematics | Round number | Moins de chiffres : round(Price, 2) |
| Mathematics | Compare numbers | Le plus grand ou le plus petit : max(First, Second) |
| Physics | Compute motion | Position et vitesse suivantes d'un corps d'après ses forces |
| Physics | Compute circuit | Tension et courant dans chaque partie d'un circuit |
| Physics | Trace light | Trajet de la lumière à travers des lentilles et des miroirs |
| Physics | Compute wave | Hauteur d'une onde en chaque lieu et à chaque instant |
| Physics | Compute force | Masse multipliée par l'accélération : Mass * 9.81 |
| Physics | Compute energy | Énergie d'un corps en mouvement : 0.5 * Mass * Speed ^ 2 |
| Physics | Compute pressure | Force sur une surface : Force / Area |
| Physics | Convert temperature | Celsius en Fahrenheit : Celsius * 9 / 5 + 32 |
| Biology | Read sequence | Lit une séquence d'ADN, d'ARN ou de protéine, comme un fichier FASTA |
| Biology | Align sequences | Trouve ce que deux séquences ont en commun |
| Biology | Translate sequence | Transforme l'ADN en ARN puis en protéine |
| Biology | Count cells | Compte et mesure les cellules d'une image |
| Biology | Compute growth | Taille suivante d'une population d'après sa croissance et sa limite |
| Biology | Record observation | Garde ce qui a été vu, avec sa date, dans une table |
| Biology | Find sample | Trouve les échantillons qui remplissent une condition |
| Biology | Compute concentration | Quantité dans un volume : Mass / Volume |
| Communication | Send message | Envoie un message à une personne ou à un groupe, par une connexion chiffrée |
| Communication | Receive messages | Lit les nouveaux messages d'une conversation |
| Communication | Start call | Appelle une personne, après l'accord de l'utilisateur pour le micro et la caméra |
| Communication | Send file | Envoie un fichier choisi par l'utilisateur, avec sa progression |
| Communication | Add contact | Ajoute une personne à la table des contacts |
| Communication | Find contact | Trouve une personne dans la table des contacts |
| Communication | Delete message | Retire le message choisi |
| Communication | Invite by email | Ouvre le programme de courrier avec une invitation |
| IoT | List serial ports | Noms des ports série et USB de l'ordinateur, un par ligne |
| IoT | Open serial port | Connecte un appareil : Arduino, ESP32, récepteur GPS, balance, instrument |
| IoT | Close serial port | Déconnecte l'appareil |
| IoT | Send over serial | Envoie une ligne à l'appareil, par exemple LED ON |
| IoT | Read serial line | La ligne qui vient d'arriver, ou la suivante |
| IoT | Read sensor value | Prend un nombre dans ce que l'appareil a envoyé, par exemple temp=21.5 |
| IoT | Send over MQTT | Envoie un message aux objets connectés par un serveur MQTT |
| IoT | Read from MQTT | Attend le prochain message d'un objet connecté |
| IoT | Record measurement | Garde la valeur d'un capteur dans une table |
| IoT | Read last measurements | Lit les valeurs qui ont été gardées |
| IoT | Convert measurement | Valeur brute en unité : Raw * 3.3 / 4095 |
| IoT | Call device | Interroge un appareil qui a une adresse web |
| IoT | Switch device | Allume ou éteint un appareil par un serveur MQTT |
| Maps | Read GPS position | Latitude et longitude d'un récepteur GPS, d'une ligne ou d'une position saisie |
| Maps | Distance between points | Kilomètres entre deux positions GPS, à la surface de la Terre |
| Maps | Show on map | Marque une position sur une carte et l'affiche |
| Maps | Save place | Garde une position avec son nom dans une table |
| Maps | Find places | Lit les lieux enregistrés qui remplissent une condition |
| Maps | Delete place | Retire le lieu choisi |
| Maps | Compute travel time | Heures d'un trajet : Distance / Speed |
| Maps | Convert distance | Kilomètres en miles : Kilometers * 0.621371 |
| General | Show message | Informe l'utilisateur |
| General | Instruction | Toute autre étape, décrite avec vos mots |

## Annexe D. Composants facultatifs

| Langage | Composant | Licence |
| --- | --- | --- |
| C# | CommunityToolkit.Mvvm | MIT |
| C# | LiveCharts2 | MIT |
| C# | ML.NET | MIT |
| C# | ONNX Runtime | MIT |
| C# | LLamaSharp | MIT |
| C# | Entity Framework Core | MIT |
| C# | Serilog | Apache-2.0 |
| C# | Bootstrap | MIT |
| C# | MudBlazor | MIT |
| C# | Math.NET Numerics | MIT |
| C# | ScottPlot | MIT |
| C# | ClosedXML (Excel files) | MIT |
| C# | MailKit | MIT |
| C# | Quartz.NET | Apache-2.0 |
| C# | NAudio | MIT |
| C# | FFMpegCore (needs FFmpeg) | MIT, FFmpeg: LGPL or GPL |
| C# | LibVLCSharp | LGPL-2.1 |
| C# | MonoGame | MS-PL |
| C# | Raylib-cs | Zlib |
| C# | SkiaSharp | MIT |
| C# | ZXing.Net (bar codes) | Apache-2.0 |
| C# | System.IO.Ports (serial and USB) | MIT |
| C# | System.Device.Gpio (.NET IoT) | MIT |
| C# | MQTTnet | MIT |
| C# | Mapsui | MIT |
| C# | Leaflet | BSD-2-Clause |
| C# | QuestPDF | **Payant** : commercial, édition communautaire gratuite sous conditions |
| C# | Telerik UI | **Payant** : commercial |
| C# | DevExpress | **Payant** : commercial |
| C# | Syncfusion | **Payant** : commercial, édition communautaire gratuite sous conditions |
| Python | SQLAlchemy | MIT |
| Python | Hugging Face Transformers | Apache-2.0 |
| Python | Matplotlib | PSF-based |
| Python | NumPy | BSD-3-Clause |
| Python | SciPy | BSD-3-Clause |
| Python | pandas | BSD-3-Clause |
| Python | SymPy | BSD-3-Clause |
| Python | openpyxl (Excel files) | MIT |
| Python | ReportLab (PDF) | BSD-3-Clause |
| Python | MoviePy (needs FFmpeg) | MIT, FFmpeg: LGPL or GPL |
| Python | pygame | LGPL-2.1 |
| Python | Arcade | MIT |
| Python | Bootstrap | MIT |
| Python | pySerial (serial and USB) | BSD-3-Clause |
| Python | Eclipse Paho MQTT | EPL-2.0 / BSD-3-Clause |
| Python | gpiozero (Raspberry Pi) | BSD-3-Clause |
| Python | Folium | MIT |
| Python | GeoPy | MIT |
| Python | Leaflet | BSD-2-Clause |
| TypeScript | Prisma ORM | Apache-2.0 |
| TypeScript | Bootstrap | MIT |
| TypeScript | Plotly.js | MIT |
| TypeScript | Three.js | MIT |
| TypeScript | Phaser | MIT |
| TypeScript | PDFKit | MIT |
| TypeScript | SerialPort (serial and USB) | MIT |
| TypeScript | MQTT.js | MIT |
| TypeScript | Johnny-Five (robots) | MIT |
| TypeScript | Leaflet | BSD-2-Clause |
| TypeScript | MapLibre GL JS | BSD-3-Clause |
| TypeScript | AG Grid Enterprise | **Payant** : commercial |
| Java | Hibernate ORM | Apache-2.0 |
| Java | LangChain4j | Apache-2.0 |
| Java | Apache Commons Math | Apache-2.0 |
| Java | Apache POI (Excel files) | Apache-2.0 |
| Java | Apache PDFBox | Apache-2.0 |
| Java | JFreeChart | LGPL-2.1 |
| Java | libGDX | Apache-2.0 |
| Java | FlatLaf | Apache-2.0 |
| Java | Bootstrap | MIT |
| Java | jSerialComm (serial and USB) | Apache-2.0 / LGPL-3.0 |
| Java | Eclipse Paho MQTT | EPL-2.0 / BSD-3-Clause |
| Java | JXMapViewer2 | LGPL-2.1 |
| Java | Leaflet | BSD-2-Clause |
| Rust | Serde | MIT / Apache-2.0 |
| Rust | Tokio | MIT |
| Rust | SQLx | MIT / Apache-2.0 |
| Rust | rusqlite | MIT |
| Rust | reqwest | MIT / Apache-2.0 |
| Rust | tracing | MIT |
| Rust | Polars | MIT |
| Rust | ndarray | MIT / Apache-2.0 |
| Rust | nalgebra | Apache-2.0 |
| Rust | Candle | MIT / Apache-2.0 |
| Rust | Rayon | MIT / Apache-2.0 |
| Rust | Plotters | MIT |
| Rust | egui_plot | MIT / Apache-2.0 |
| Rust | Bevy | MIT / Apache-2.0 |
| Rust | rodio | MIT / Apache-2.0 |
| Rust | rust_xlsxwriter (Excel files) | MIT / Apache-2.0 |
| Rust | printpdf | MIT |
| Rust | Bootstrap | MIT |
| Rust | serialport (serial and USB) | MPL-2.0 |
| Rust | rumqttc (MQTT) | Apache-2.0 |
| Rust | Walkers | MIT |
| Rust | Leaflet | BSD-2-Clause |

## Annexe E. Les mots de l'interface

Les mots de l'interface en anglais, comme dans les images, et en français, quand cette langue est choisie en haut à droite.

| English | Français |
| --- | --- |
| ACTIONS | ACTIONS |
| ADD OR CHANGE | AJOUTER / MODIFIER |
| ADD READY-MADE SCREENS | AJOUTER DES ÉCRANS PRÊTS |
| ADD TO PROJECT | AJOUTER AU PROJET |
| ADD TO THE NEW PROJECT | AJOUTER AU NOUVEAU PROJET |
| ADD TO THE PROJECT | AJOUTER AU PROJET |
| AGENTS | AGENTS |
| AI | IA |
| ALL GROUPS | TOUS LES GROUPES |
| ANOTHER QUESTION | AUTRE QUESTION |
| APPLICATIONS | APPLICATIONS |
| ASK AI TO FIX | CORRIGER PAR L'IA |
| Ask an AI for help | Demander de l'aide à une IA |
| BACK | RETOUR |
| Biology | Biologie |
| BROWSE | PARCOURIR |
| CallPanel | Panneau d'appel |
| CANCEL | ANNULER |
| CHECK | VÉRIFIER |
| CircuitEditor | Éditeur de circuit |
| CODE AGENT | AGENT DE CODE |
| COLORS | COULEURS |
| CLAUDE TOOLS | OUTILS CLAUDE |
| CLOSE | FERMER |
| Communication | Communication |
| ContactPicker | Choix d'un contact |
| CONTENT | CONTENU |
| ConversationList | Liste de conversations |
| CREATE ITS SCREENS | CRÉER SES ÉCRANS |
| CREATE PROJECT | CRÉER LE PROJET |
| CREATE REST API SERVER | CRÉER LE SERVEUR REST |
| CREATE THE FILE | CRÉER LE FICHIER |
| CREATE | CRÉER |
| Dark blue | Bleu nuit |
| Dark mode | Mode sombre |
| DATA | DONNÉES |
| DECLINE AND QUIT | REFUSER ET QUITTER |
| DEFINITION | DÉFINITION |
| DELETE FUNCTION | EFFACER FONCTION |
| DELETE LINK | EFFACER LE LIEN |
| DELETE SCREEN | EFFACER L'ÉCRAN |
| DELETE THE TABLE | SUPPRIMER LA TABLE |
| DELETE | SUPPRIMER |
| DESIGN | DESSIN |
| DeviceSwitch | Interrupteur d'appareil |
| DeviceTable | Tableau des appareils |
| DUPLICATE | DUPLIQUER |
| EASY | FACILE |
| EASY ASSISTANCE | ASSISTANCE FACILE |
| EquationEditor | Éditeur d'équation |
| EXAMPLES | EXEMPLES |
| EXECUTE | EXÉCUTER |
| EXPERT | EXPERT |
| EXPORT DESIGN ONLY | EXPORTER LE DESSIN SEUL |
| EXPORT | EXPORTER |
| FILE | FICHIER |
| FINALIZE | FINALISER |
| FOLDER MISSING | DOSSIER ABSENT |
| FUNCTIONS | FONCTIONS |
| GENERATE | GÉNÉRER |
| GeometryCanvas | Figure géométrique |
| GO TO THE NEXT PAGE | ALLER À LA PAGE SUIVANTE |
| GpsInput | Saisie GPS |
| GraphCanvas | Graphe |
| I ACCEPT | J'ACCEPTE |
| IMPORT A PROGRAM | IMPORTER UN PROGRAMME |
| Light blue | Bleu clair |
| Light mode | Mode clair |
| MAKE SOMETHING ELSE HERE | CRÉER AUTRE CHOSE ICI |
| Maps | Cartes |
| NEW MODEL | NOUVEAU |
| CARD | FICHE |
| PUT IT IN THE FIELD | METTRE DANS LE CHAMP |
| SensorGauge | Jauge de capteur |
| SerialConnection | Connexion série |
| SerialMonitor | Moniteur série |
| Show the links | Afficher les liens |
| TRAIN AGAIN OR CHANGE | RÉENTRAÎNER OU MODIFIER |
| PLUG IT IN A SCREEN | METTRE DANS UN ÉCRAN |
| TOOL OF THE AGENTS | OUTIL DES AGENTS |
| OPEN ITS PAGE | OUVRIR SA PAGE |
| OPEN IT IN OLLAMA | VOIR SUR OLLAMA |
| VOTE | VOTE |
| Run the tests of the program first | Lancer d'abord les tests du programme |
| IMPORT A PROJECT | IMPORTER UN PROJET |
| IMPORT THIS EXAMPLE | IMPORTER CET EXEMPLE |
| IMPORT | IMPORTER |
| IN PROGRESS | EN COURS |
| INSTALL | INSTALLER |
| InstrumentDial | Cadran d'instrument |
| LAUNCH | LANCER |
| LEAVE FOR THE AGENT | LAISSER À L'AGENT |
| LINKS | LIENS |
| LIST INSTALLED | VOIR LES INSTALLÉS |
| LIVE PREVIEW | APERÇU EN DIRECT |
| LOCK | BLOQUER |
| LOCKED | VERROUILLÉ |
| Mathematics | Mathématiques |
| MessageBox | Zone de message |
| MessageList | Liste de messages |
| MicroscopeView | Vue au microscope |
| MODELS | MODÈLES |
| NEW DATABASE | NOUVELLE BASE |
| NEW FIELD | NOUVEAU CHAMP |
| NEW FUNCTION | CRÉER FONCTION |
| NEW INDEX | NOUVEL INDEX |
| NEW PROJECT | NOUVEAU PROJET |
| NEW TABLE | NOUVELLE TABLE |
| NEW VERSION | MISE À JOUR |
| NEXT | SUIVANT |
| NO | NON |
| NumberInput | Champ de nombre |
| OPEN EDITOR | OUVRIR L'ÉDITEUR |
| OPEN IN BROWSER | OUVRIR LE NAVIGATEUR |
| OPEN WORKSPACE | OUVRIR LE PROJET |
| OPEN | OUVRIR |
| OpticsBench | Banc d'optique |
| OscilloscopeView | Oscilloscope |
| PACKAGE | PAQUET |
| PALETTE | PALETTE |
| Physics | Physique |
| PlateGrid | Plaque de puits |
| PopulationPlot | Courbe de population |
| PresenceLight | Voyant de présence |
| PROJECT | PROJET |
| PROJECTS | PROJETS |
| PROPERTIES | PROPRIÉTÉS |
| QuantityInput | Champ de grandeur |
| QUICK CREATION | CRÉATION RAPIDE |
| READ THE FILE | LIRE LE FICHIER |
| REFRESH | ACTUALISER |
| REMOVE | RETIRER |
| RENAME | RENOMMER |
| ResultBox | Résultat |
| RUN | LANCER |
| RUNNING | EN MARCHE |
| SAVE | ENREGISTRER |
| SequenceAlignment | Alignement |
| SequenceEditor | Éditeur de séquence |
| SIMPLE | SIMPLE |
| SOURCE FOLDER | DOSSIER SOURCE |
| SpeciesTree | Arbre des espèces |
| SQL OF THE DESIGN | SQL DU DESSIN |
| SQL | SQL |
| START AGAIN | RECOMMENCER |
| START TRAINING | ENTRAÎNER |
| START WITH THIS SCREEN | COMMENCER PAR CET ÉCRAN |
| STOP | ARRÊTER |
| STRUCTURE | STRUCTURE |
| SYNCHRONIZE | SYNCHRONISER |
| TEST | TESTER |
| TrajectoryView | Trajectoire |
| TRY THIS FUNCTION | ESSAYER CETTE FONCTION |
| TRY THIS SCREEN | ESSAYER CET ÉCRAN |
| TRY | ESSAYER |
| UNLOCK | DÉBLOQUER |
| UPDATE THE FILE | ADAPTER LE FICHIER |
| VectorGrid | Grille de vecteurs |
| VIEW PAGE | VOIR LA PAGE |
| VIEW PROCESS | VOIR LE PROCESSUS |
| VIEW SCREEN | VOIR L'ÉCRAN |
| VIEW | VUE |
| VIEWER | VISIONNEUSE |
| WHOLE DESIGN | TOUT LE DESSIN |
| WIDE VIEW | VUE LARGE |
| WORKING PROGRAM | PROGRAMME COMPLET |
| WRITE THE PROGRAM | ÉCRIRE LE PROGRAMME |
| WRITE WITH AI | ÉCRIRE AVEC L'IA |
| YES | OUI |
| AiChat | Conversation IA |
| AiModel | Modèle IA |
| AppBar | Barre d'application |
| ApprovalList | Approbations |
| AudioMixer | Mixeur audio |
| AuditLog | Journal d'audit |
| BarcodeScanner | Lecteur de codes |
| BiometricLogin | Connexion biométrique |
| BottomTabs | Onglets du bas |
| BudgetTable | Budget |
| Button | Bouton |
| CalendarView | Calendrier |
| CameraView | Appareil photo |
| Chart | Graphique |
| CheckBox | Case à cocher |
| ColorPanel | Couleurs |
| ComboBox | Liste déroulante |
| Condition | Condition |
| CurrencyConverter | Convertisseur de devises |
| DataGrid | Tableau |
| DatePicker | Date |
| DialogueBox | Dialogue |
| DocumentList | Documents |
| Drawer | Menu latéral |
| EffectsPanel | Effets |
| EmployeeTable | Employés |
| Equalizer | Égaliseur |
| Event | Événement |
| ExportPanel | Panneau d'export |
| FileDialog | Choix de fichier |
| FileViewer | Lecteur de fichier |
| Finalize | Finaliser |
| FloatingButton | Bouton flottant |
| FormulaEditor | Éditeur de formule |
| FunctionPlot | Courbe de fonction |
| GameCanvas | Zone de jeu |
| GameMenu | Menu du jeu |
| GitHub repository | Dépôt GitHub |
| HealthBar | Barre de vie |
| Heatmap | Carte de chaleur |
| Histogram | Histogramme |
| Hud | Infos de jeu |
| Image | Image |
| Instruction | Instruction |
| Inventory | Inventaire |
| InvoiceEditor | Éditeur de facture |
| KpiTile | Indicateur clé |
| Label | Étiquette |
| LedgerTable | Journal comptable |
| LevelMeter | Niveau sonore |
| LevelSelector | Choix du niveau |
| ListBox | Liste |
| LoanCalculator | Calcul de prêt |
| LoginForm | Connexion |
| Loop | Boucle |
| MCP server | Serveur MCP |
| MapView | Carte |
| MatrixGrid | Matrice |
| MediaBin | Fichiers importés |
| Menu | Menu |
| Minimap | Mini-carte |
| MoleculeViewer | Molécule |
| MotionSensor | Capteur de mouvement |
| Notification | Notification |
| Objects of the project | Objets du projet |
| Opened by | Ouvert par |
| Panel | Panneau |
| PasswordBox | Mot de passe |
| PortfolioTable | Portefeuille |
| PrintPreview | Aperçu d'impression |
| ProgressBar | Barre de progression |
| RadioButton | Bouton d'option |
| RecorderPanel | Enregistreur |
| RoleMatrix | Matrice des rôles |
| ScatterPlot | Nuage de points |
| Scheduler | Planificateur |
| ScoreBoard | Meilleurs scores |
| SensorInput | Capteur |
| SettingsForm | Réglages |
| ShareButton | Bouton de partage |
| SignatureBox | Signature |
| SimulationView | Vue de simulation |
| Slider | Curseur |
| SpectrumPlot | Spectre |
| SpriteView | Personnage |
| Start from | Partir de |
| StatisticsPanel | Statistiques |
| StatusBar | Barre d'état |
| StockTable | Stock |
| SubtitleEditor | Éditeur de sous-titres |
| SurfacePlot | Surface 3D |
| SwipeList | Liste à glisser |
| Tabs | Onglets |
| Text | Texte |
| TextArea | Texte long |
| TextBox | Zone de texte |
| TextViewer | Lecteur de texte |
| TileMap | Carte de tuiles |
| Timeline | Timeline |
| TransitionsPanel | Transitions |
| TreeView | Arborescence |
| UnitConverter | Convertisseur d'unités |
| UserTable | Utilisateurs |
| VideoPlayer | Lecteur vidéo |
| VirtualJoystick | Joystick virtuel |
| WaveformView | Forme d'onde |
| WebRequest | Requête web |
| What it does | Ce qu'il fait |
| Working programs | Programmes complets |

## Annexe F. Les propriétés

Les propriétés de chaque objet, en plus de son nom, de son texte et de sa taille. Une propriété vide laisse le choix à Claude Code.

| Objet | PROPERTIES |
| --- | --- |
| Écran d'une application de bureau | **Title** (Titre), **Background color** (Couleur du fond), **Color theme** (Thème de couleurs), **First screen** (Premier écran), **Sign-in required** (Connexion obligatoire), **Role allowed** (Rôle autorisé), **When it opens** (À son ouverture), **The user can resize it** (L'utilisateur peut changer sa taille), **Place at the opening** (Place à l'ouverture), **Maximized at the opening** (Agrandi à l'ouverture), **Close button** (Bouton de fermeture), **Icon** (Icône), **Background image** (Image de fond), **Smallest width** (Largeur minimale), **Smallest height** (Hauteur minimale), **Scroll bars when needed** (Barres de défilement si nécessaire), **When it closes** (À la fermeture), **Ask before losing changes** (Demander avant de perdre les modifications), **Refresh every, in seconds** (Actualiser toutes les, en secondes), **Write in the log** (Écrire dans le journal), **Remarks for the developer** (Remarques pour le développeur) |
| Lien entre écrans | **How it opens** (Façon de l'ouvrir), **Close the first screen** (Fermer le premier écran), **The user can go back** (L'utilisateur peut revenir), **Transition**, **Values to pass, one per line** (Valeurs à passer, une par ligne), **Only when** (Seulement si), **Question before the action** (Question avant l'action), **Keyboard shortcut** (Raccourci clavier), **Role allowed** (Rôle autorisé), **Duration of the transition in milliseconds** (Durée de la transition en millisecondes), **Values to bring back, one per line** (Valeurs à rapporter, une par ligne), **Load the second screen in advance** (Charger le second écran à l'avance), **Message when it is refused** (Message en cas de refus), **Write in the log** (Écrire dans le journal), **Remarks for the developer** (Remarques pour le développeur) |
| Tous les plugs | **Font size** (Taille du texte), **Bold** (Gras), **Alignment** (Alignement), **Text color** (Couleur du texte), **Background color** (Couleur du fond), **When the window grows** (Quand la fenêtre grandit), **Visible**, **Enabled** (Activé), **Tooltip** (Infobulle), **Tab order** (Ordre de tabulation), **Font** (Police), **Italic** (Italique), **Border color** (Couleur de la bordure), **Border thickness** (Épaisseur de la bordure), **Rounded corners** (Coins arrondis), **Opacity in percent** (Opacité en pour cent), **Inner margin** (Marge intérieure), **Pointer** (Pointeur), **Visible only when** (Visible seulement si), **Enabled only when** (Activé seulement si), **Message when the value is refused** (Message quand la valeur est refusée), **Keep the value for the next start** (Garder la valeur pour le prochain démarrage), **Name for screen readers** (Nom pour les lecteurs d'écran), **Identifier for the tests** (Identifiant pour les tests), **Remarks for the developer** (Remarques pour le développeur) |
| Label<br>Étiquette | **Data shown** (Donnée affichée), **On several lines** (Sur plusieurs lignes) |
| Button<br>Bouton | **Question before the action** (Question avant l'action), **Keyboard shortcut** (Raccourci clavier), **Started by Enter** (Lancé par Entrée), **Role allowed** (Rôle autorisé) |
| TextBox<br>Zone de texte | **Data shown** (Donnée affichée), **Value at the start** (Valeur au départ), **Hint in the empty field** (Aide dans le champ vide), **Required** (Obligatoire), **Read only** (Lecture seule), **Maximum length** (Longueur maximale), **Format to check** (Format à vérifier) |
| PasswordBox<br>Mot de passe | **Hint in the empty field** (Aide dans le champ vide), **Required** (Obligatoire), **Minimum length** (Longueur minimale) |
| TextArea<br>Texte long | **Data shown** (Donnée affichée), **Value at the start** (Valeur au départ), **Hint in the empty field** (Aide dans le champ vide), **Required** (Obligatoire), **Read only** (Lecture seule), **Maximum length** (Longueur maximale) |
| CheckBox<br>Case à cocher | **Data shown** (Donnée affichée), **Checked at the start** (Coché au départ) |
| RadioButton<br>Bouton d'option | **Data shown** (Donnée affichée), **Checked at the start** (Coché au départ), **Group** (Groupe) |
| ComboBox<br>Liste déroulante | **Data shown** (Donnée affichée), **Table**, **Items, one per line** (Éléments, un par ligne), **Value at the start** (Valeur au départ), **Required** (Obligatoire), **Other values allowed** (Autres valeurs permises) |
| ListBox<br>Liste | **Table**, **Items, one per line** (Éléments, un par ligne), **Several choices** (Plusieurs choix) |
| DataGrid<br>Tableau | **Table**, **Columns, one per line** (Colonnes, une par ligne), **Sort by column** (Trier par colonne), **Filter** (Filtre), **Read only** (Lecture seule), **Several choices** (Plusieurs choix), **Rows per page** (Lignes par page) |
| TreeView<br>Arborescence | **Table**, **Items, one per line** (Éléments, un par ligne), **Several choices** (Plusieurs choix) |
| DatePicker<br>Date | **Data shown** (Donnée affichée), **Required** (Obligatoire), **First date** (Première date), **Last date** (Dernière date) |
| Slider<br>Curseur | **Data shown** (Donnée affichée), **Minimum**, **Maximum**, **Value at the start** (Valeur au départ), **Step size** (Pas) |
| ProgressBar<br>Barre de progression | **Data shown** (Donnée affichée), **Minimum**, **Maximum**, **Value at the start** (Valeur au départ) |
| Image | **File** (Fichier), **Size of the image** (Taille de l'image), **Description for screen readers** (Description pour les lecteurs d'écran) |
| Chart<br>Graphique | **Table**, **Kind of chart** (Sorte de graphique), **Horizontal axis** (Axe horizontal), **Vertical axis** (Axe vertical), **Legend** (Légende), **Refresh every, in seconds** (Actualiser toutes les, en secondes) |
| TextViewer<br>Lecteur de texte | **Data shown** (Donnée affichée), **Copy button** (Bouton de copie) |
| Tabs<br>Onglets | **Items, one per line** (Éléments, un par ligne) |
| FileViewer<br>Lecteur de fichier | **File extensions allowed** (Extensions de fichier permises) |
| Scheduler<br>Planificateur | **Repeat every, in seconds** (Répéter toutes les, en secondes), **Start with the program** (Démarrer avec le programme) |
| WebRequest<br>Requête web | **Method** (Méthode), **Address** (Adresse), **Headers, one per line** (En-têtes, un par ligne), **Time limit in seconds** (Limite de temps en secondes) |
| AiModel<br>Modèle IA | **Model** (Modèle), **Instructions**, **Time limit in seconds** (Limite de temps en secondes) |
| AiChat<br>Conversation IA | **Model** (Modèle), **Instructions**, **Keep the conversation** (Garder la conversation) |
| Finance | **Table**, **Read only** (Lecture seule), **Currency** (Monnaie), **Decimals** (Décimales) |
| Science | **Table**, **Unit** (Unité), **Decimals** (Décimales), **Horizontal axis** (Axe horizontal), **Vertical axis** (Axe vertical), **Refresh every, in seconds** (Actualiser toutes les, en secondes) |
| Administration | **Table**, **Read only** (Lecture seule), **Role allowed** (Rôle autorisé), **Refresh every, in seconds** (Actualiser toutes les, en secondes) |
| Video and audio<br>Vidéo et audio | **File** (Fichier), **Start with the program** (Démarrer avec le programme), **Repeat** (Répéter), **Volume in percent** (Volume en pour cent) |
| Games<br>Jeux | **File** (Fichier), **Frames per second** (Images par seconde) |
| SensorGauge<br>Jauge de capteur | **Data shown** (Donnée affichée), **Minimum**, **Maximum**, **Value at the start** (Valeur au départ) |
| DeviceSwitch<br>Interrupteur d'appareil | **Data shown** (Donnée affichée), **Checked at the start** (Coché au départ) |
| DeviceTable<br>Tableau des appareils | **Table**, **Columns, one per line** (Colonnes, une par ligne), **Sort by column** (Trier par colonne), **Filter** (Filtre), **Read only** (Lecture seule), **Several choices** (Plusieurs choix), **Rows per page** (Lignes par page) |
| SerialConnection<br>Connexion série | **Speed in bauds** (Vitesse en bauds), **Role allowed** (Rôle autorisé) |
| MapView<br>Carte | **Table**, **Latitude field** (Champ de la latitude), **Longitude field** (Champ de la longitude), **Name field** (Champ du nom), **Position at the start** (Position au départ), **Line between the points** (Ligne entre les points), **Map background** (Fond de carte), **Address of another background** (Adresse d'un autre fond) |
| GpsInput<br>Saisie GPS | **Data shown** (Donnée affichée), **Value at the start** (Valeur au départ), **Hint in the empty field** (Aide dans le champ vide), **Required** (Obligatoire), **Read only** (Lecture seule) |
| Menu | **Items, one per line** (Éléments, un par ligne) |
| FileDialog<br>Choix de fichier | **File extensions allowed** (Extensions de fichier permises), **Several files** (Plusieurs fichiers) |
| Link<br>Lien | **Address** (Adresse), **Open in a new tab** (Ouvrir dans un nouvel onglet) |
| NavBar<br>Barre de navigation | **Items, one per line** (Éléments, un par ligne) |
| Form<br>Formulaire | **Table**, **Question before the action** (Question avant l'action) |
| FileUpload<br>Envoi de fichier | **File extensions allowed** (Extensions de fichier permises), **Several files** (Plusieurs fichiers), **Maximum size in MB** (Taille maximale en Mo), **Required** (Obligatoire) |
| Mobile | **Message when the permission is asked** (Message à la demande d'autorisation) |
| Requête d'une API web | **Sign-in required** (Connexion obligatoire), **Role allowed** (Rôle autorisé), **Request body** (Corps de la requête), **Response** (Réponse), **Success code** (Code de réussite), **Requests per minute** (Requêtes par minute), **Keep the answer, in seconds** (Garder la réponse, en secondes), **Time limit in seconds** (Limite de temps en secondes), **Format of the answer** (Format de la réponse), **Error answers** (Réponses d'erreur), **Query parameters, one per line** (Paramètres de requête, un par ligne), **Maximum size in MB** (Taille maximale en Mo), **Write in the log** (Écrire dans le journal), **Remarks for the developer** (Remarques pour le développeur) |
| Fonction | **When it runs** (Quand elle s'exécute), **Repeat every, in seconds** (Répéter toutes les, en secondes), **In the background** (En arrière-plan), **Parameters, one per line** (Paramètres, un par ligne), **Result** (Résultat), **Message when it fails** (Message en cas d'échec), **Time limit in seconds** (Limite de temps en secondes), **Role allowed** (Rôle autorisé), **Only one at a time** (Une seule à la fois), **The user can stop it** (L'utilisateur peut l'arrêter), **Undo everything when it fails** (Tout annuler en cas d'échec), **Example of a call and its result** (Exemple d'appel et son résultat), **Write in the log** (Écrire dans le journal), **Remarks for the developer** (Remarques pour le développeur) |
| Toutes les étapes | **Keep the result as** (Garder le résultat sous), **If it fails** (En cas d'échec), **Number of tries** (Nombre d'essais), **Active** (Actif), **Only when** (Seulement si), **Wait before, in milliseconds** (Attendre avant, en millisecondes), **Message when it fails** (Message en cas d'échec), **Write in the log** (Écrire dans le journal), **Remarks for the developer** (Remarques pour le développeur) |
| Read value<br>Lire une valeur | **Required** (Obligatoire) |
| Set value<br>Changer une valeur | **Value** (Valeur) |
| Open screen<br>Ouvrir un écran | **Values to pass, one per line** (Valeurs à passer, une par ligne) |
| Read data<br>Lire des données | **Table**, **Condition**, **Sort by** (Trier par), **Maximum number of rows** (Nombre maximal de lignes) |
| Write data<br>Écrire des données | **Table**, **What to write** (Que faut-il écrire), **Values to pass, one per line** (Valeurs à passer, une par ligne) |
| Delete data<br>Supprimer des données | **Table**, **Condition**, **Question before the action** (Question avant l'action) |
| Condition | **Condition** |
| Loop<br>Boucle | **For each** (Pour chaque), **Number of times** (Nombre de fois), **Stop when** (Arrêter quand) |
| Calculate<br>Calculer | **Formula** (Formule), **Decimals** (Décimales) |
| Call API<br>Appeler une API | **Method** (Méthode), **Address** (Adresse), **Headers, one per line** (En-têtes, un par ligne), **Request body** (Corps de la requête), **Time limit in seconds** (Limite de temps en secondes) |
| Ask model<br>Interroger un modèle | **Question**, **Time limit in seconds** (Limite de temps en secondes) |
| Run agent<br>Lancer un agent | **Question**, **Time limit in seconds** (Limite de temps en secondes) |
| Check permission<br>Vérifier un droit | **Role allowed** (Rôle autorisé) |
| Send email<br>Envoyer un e-mail | **To** (À), **Subject** (Objet), **Question before the action** (Question avant l'action) |
| Schedule task<br>Planifier une tâche | **Repeat every, in seconds** (Répéter toutes les, en secondes) |
| Compose email | **To** (À), **Subject** (Objet) |
| Open serial port<br>Ouvrir le port série | **Port name** (Nom du port), **Speed in bauds** (Vitesse en bauds) |
| Send over serial<br>Envoyer sur le port série | **Text to send** (Texte à envoyer) |
| Read serial line<br>Lire une ligne série | **Time limit in seconds** (Limite de temps en secondes) |
| Read sensor value<br>Lire la valeur d'un capteur | **Name of the value** (Nom de la valeur), **Time limit in seconds** (Limite de temps en secondes) |
| Send over MQTT<br>Envoyer par MQTT | **Address** (Adresse), **Topic** (Sujet MQTT), **Text to send** (Texte à envoyer), **User name** (Nom d'utilisateur), **Environment variable of the password** (Variable d'environnement du mot de passe), **Time limit in seconds** (Limite de temps en secondes) |
| Read from MQTT<br>Lire depuis MQTT | **Address** (Adresse), **Topic** (Sujet MQTT), **User name** (Nom d'utilisateur), **Environment variable of the password** (Variable d'environnement du mot de passe), **Time limit in seconds** (Limite de temps en secondes) |
| Read GPS position<br>Lire la position GPS | **Time limit in seconds** (Limite de temps en secondes) |
| Distance between points<br>Distance entre deux points | **From** (De), **To** (À) |
| Show on map<br>Afficher sur la carte | **Position** |
| Show message<br>Afficher un message | **Message**, **Kind of message** (Sorte de message) |
| Lien entre étapes | **Followed when** (Suivi quand), **Condition**, **Priority** (Priorité), **Wait in milliseconds** (Attente en millisecondes), **Values to pass, one per line** (Valeurs à passer, une par ligne), **Active** (Actif), **Remarks for the developer** (Remarques pour le développeur) |
| Fichier | **Back up** (Sauvegarder), **Copies to keep** (Copies à garder), **Separator** (Séparateur), **Read only** (Lecture seule), **Create the tables** (Créer les tables), **First rows to add** (Premières lignes à ajouter), **Text encoding** (Encodage du texte), **Encrypted file** (Fichier chiffré), **Write in the log** (Écrire dans le journal), **Remarks for the developer** (Remarques pour le développeur) |
| Serveur de base de données | **Port**, **Schema** (Schéma), **User name** (Nom d'utilisateur), **Environment variable of the password** (Variable d'environnement du mot de passe), **Encrypted connection** (Connexion chiffrée), **Maximum number of connections** (Nombre maximal de connexions), **Time limit in seconds** (Limite de temps en secondes), **Read only** (Lecture seule), **Create the tables** (Créer les tables), **First rows to add** (Premières lignes à ajouter), **Text encoding** (Encodage du texte), **Encrypted file** (Fichier chiffré), **Write in the log** (Écrire dans le journal), **Remarks for the developer** (Remarques pour le développeur) |
