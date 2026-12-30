# MCPSoftMaker : guide d'utilisation

[English](../UserGuide.md) | **Français** | [Deutsch](../de/UserGuide.md) | [Italiano](../it/UserGuide.md) | [Español](../es/UserGuide.md) | [Português](../pt/UserGuide.md) | [中文](../zh/UserGuide.md) | [日本語](../ja/UserGuide.md) | [العربية](../ar/UserGuide.md) | [Русский](../ru/UserGuide.md) | [हिन्दी](../hi/UserGuide.md)

> L'interface et les documents anglais font référence : les traductions ont été écrites par Claude et n'ont pas été vérifiées par des personnes de langue maternelle.

Comment installer MCPSoftMaker, puis créer, lancer, partager et utiliser vos programmes, pas à pas. Pour la description de chaque page, option et format, lisez le [guide de référence](Guide.md).

![La page DESIGN d'un projet](design.png)

*Un espace de travail : les projets, l'arbre du design, la palette, l'écran dessiné et les propriétés.*

## 1. Ce que vous pouvez en faire

MCPSoftMaker fabrique des programmes sans que vous écriviez leur code. Vous dessinez les écrans, les liens et les fonctions avec un écran de visualisation. Claude Code écrit ensuite le code source dans un vrai projet sur votre disque, que vous pouvez lancer, tester, modifier et publier.

Écrivez ce que le programme gère, regardez ses écrans pendant que vous écrivez, essayez-les, puis cliquez sur RUN. MCPSoftMaker écrit lui-même le code source pour les frameworks C# ; Claude Code, ou vous, pouvez écrire le reste ou aller plus loin.

| Vous voulez | Lisez |
| --- | --- |
| Installer le programme | Chapitre 2 |
| Voir un programme fonctionner en cinq minutes | Chapitre 3 |
| Faire votre propre programme | Chapitres 4 à 7 |
| Garder, copier ou partager un projet | Chapitre 8 |
| Utiliser vos programmes terminés tous les jours | Chapitre 9 |
| Travailler depuis une conversation avec Claude | Chapitre 10 |
| Résoudre un problème | Chapitre 12 |

## 2. Installer

### 2.1 Ce qu'il vous faut

| Outil | Nécessaire pour | Vérifier dans un terminal |
| --- | --- | --- |
| Windows 10 ou 11, Linux avec un bureau graphique, ou macOS | MCPSoftMaker |  |
| SDK .NET 11, https://dotnet.microsoft.com | Les projets C# | `dotnet --version` |
| Git, https://git-scm.com | L'historique de chaque projet | `git --version` |
| Claude Code, ou son extension Visual Studio Code, connecté à votre compte | Écrire les programmes. Les exemples complets n'en ont pas besoin | `claude --version` |

Chaque langage a besoin de ses propres outils. N'installez que ceux que vous utilisez :

| Langage | Installez |
| --- | --- |
| C# | Rien de plus. Pour .NET MAUI sur ordinateur, lancez une fois en administrateur : `dotnet workload install maui-windows` |
| Python | Python 3 depuis https://www.python.org |
| TypeScript ou JavaScript | Node.js depuis https://nodejs.org |
| Java | Un JDK Java et Maven, https://maven.apache.org |
| Rust | Rust depuis https://rustup.rs. Sous Windows, son installateur propose aussi les outils C++ de Visual Studio : acceptez-les |
| Android application | Android Studio, qui apporte Java et le SDK Android |
| Local language models | Ollama, https://ollama.com |

**Vous n'avez pas à les installer vous-même.** Quand vous choisissez un langage absent, dans **NEW PROJECT** ou dans la liste de **RUN**, une fenêtre montre ce qui manque, qui le publie, la taille approximative du téléchargement et la commande exacte. Cliquez sur **INSTALL NOW** pour l'installer, ou sur **NOT NOW** pour continuer sans lui : **CREATE PROJECT** et **RUN** fonctionnent comme avant, et **RUN** le propose de nouveau.

![INSTALL NOW](../images/language-setup.png)

*La fenêtre montre ce qui sera installé avant que rien ne commence.*

MCPSoftMaker utilise winget sous Windows, Homebrew sur un Mac et le gestionnaire de paquets du système sous Linux ; votre système peut demander votre accord ou votre mot de passe. Si cet outil manque, **WEBSITE** ouvre la page de l'éditeur. Les outils C++ de Microsoft sont volumineux : environ 2,5 Go. Cette fenêtre n'installe pas Android Studio.

Dites à Git qui vous êtes, une fois par ordinateur :

```
git config --global user.name "Your name"
git config --global user.email "you@example.com"
```

### 2.2 Obtenir le programme

Téléchargez l'installateur de votre système dans le dossier [Installation](../../Installation), puis suivez le [guide d'installation](Installation.md). Le code source est dans un dépôt privé.

**Démonstration et clé de licence.** Ces installateurs contiennent la version normale de MCPSoftMaker. Sans clé de licence, c'est une démonstration : toutes les fonctions, pendant 10 minutes. Il faut ensuite attendre 10 minutes avant de la relancer. Les 10 minutes continuent quand la fenêtre est fermée, et le serveur MCP les partage. Vos projets sont enregistrés, et les programmes que vous créez n'ont aucune limite de temps. Avec une clé de licence, saisie au démarrage, il n'y a aucune limite de temps. Si vous avez l'ancien programme « MCPSoftMaker Demo », désinstallez-le : vos projets restent.

### 2.3 L'installer avec une icône

Une fois MCPSoftMaker installé, démarrez-le avec son icône :

| Système | Icône | Dossier du programme |
| --- | --- | --- |
| Windows | Sur le bureau | `%LOCALAPPDATA%\Programs\MCPSoftMaker` |
| Linux et autres Unix | Dans le menu des applications. Dans un terminal : `~/.local/opt/mcpsoftmaker/MCPSoftMaker` | `~/.local/opt/mcpsoftmaker` |
| macOS | Dans le dossier Applications de votre dossier personnel | `~/Applications/MCPSoftMaker.app` |

### 2.4 Choisir votre langue

Ouvrez la liste en haut à droite de la fenêtre : anglais, français, allemand, italien, espagnol, portugais, chinois, japonais, arabe, russe ou hindi. Toute l'interface change aussitôt, et votre choix est gardé pour la prochaine fois.

Ce que vous écrivez, les exemples et les designs restent tels quels. Les documents donnent les mots de l'interface en anglais, comme dans leurs images ; l'annexe E de chaque [guide de référence](Guide.md) traduit les donne dans sa langue.

Le bouton avec un petit dessin (soleil, lune, nuage ou étoile), à côté de la liste des langues, ouvre les quatre thèmes de la fenêtre : **Light mode** (clair), **Dark mode** (sombre), **Light blue** (bleu clair) et **Dark blue** (bleu nuit). Ce choix est gardé aussi.

![DESIGN](../images/design-sky.png)

*Le thème Light blue.*

![DESIGN](../images/design-night.png)

*Le thème Dark blue.*

### 2.5 Le relier à Claude Code

C'est facultatif : cela permet de créer et de modifier des designs depuis une conversation (chapitre 10).

L'installateur le fait quand **Claude Code** est coché. Pour le faire vous-même :

```

# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/bin/mcpsoftmaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

Redémarrez Claude Code, puis demandez : « ouvre MCPSoftMaker ».

### 2.6 Mettre à jour

Fermez MCPSoftMaker et les sessions de Claude Code qui l'utilisent, puis installez la nouvelle version.

Vos projets sont conservés. La base de données d'une version antérieure est mise à jour toute seule au premier démarrage.

### 2.7 Désinstaller

1. Démarrez l'installateur et cliquez sur **Désinstaller** : il retire le programme, son icône et le serveur MCP.
2. Pour supprimer aussi la liste de vos projets, leurs designs et les programmes finalisés, supprimez le dossier des données : `%LOCALAPPDATA%\MCPSoftMaker` sous Windows, `~/.local/share/MCPSoftMaker` sous Linux, `~/Library/Application Support/MCPSoftMaker` sous macOS. Les dossiers de vos projets sont ailleurs et restent.

## 3. Premiers pas : lancer un exemple en cinq minutes

![La page EXAMPLES](../images/examples.png)

*Les exemples, avec ce qu'il faut faire de chacun et ce qu'il contient.*

1. Cliquez sur **EXAMPLES** à gauche.
2. Choisissez **Working programs** dans la première liste, puis **ContactsApi**. La partie droite explique l'exemple.
3. Gardez le nom ou entrez le vôtre, choisissez le dossier local (**local folder**) et cliquez sur **IMPORT THIS EXAMPLE**. Le projet reçoit son propre dossier à l'intérieur.
4. L'espace de travail du projet s'ouvre. Cliquez sur **RUN** dans la barre noire, puis sur le bouton **RUN**.
5. La première compilation est un peu plus longue. Quand le serveur est prêt, **OPEN IN BROWSER** apparaît : cliquez dessus.
6. Cliquez sur **STOP** quand vous avez fini.

Il y a 77 exemples :

- **WORKING PROGRAM** (30) : le code et ses tests sont inclus. Aucun compte Claude n'est nécessaire.
- **DESIGN** (47) : les écrans, liens, fonctions et données sont dessinés, et le projet commence par un premier écran vide. Modifiez le design comme vous voulez, puis laissez Claude Code écrire le programme (chapitre 6).

Un exemple **DESIGN** est une structure, pas un programme fini. Après l'importation, ouvrez **CODE AGENT**, cliquez sur **WHOLE DESIGN**, puis sur **GENERATE**, pour obtenir le programme fini. MCPSoftMaker vous le rappelle.

![Deux exemples dans le navigateur](../images/example-sites.png)

*Deux exemples complets : PollSite (C#, Blazor) et QuizSite (Python, FastAPI).*

De bons exemples pour commencer :

| Exemple | Vous apprenez |
| --- | --- |
| Calculator, TaskList, TextEditor | Comment est organisé un petit programme de bureau |
| NotesSite, Guestbook | Un site web qui garde des données |
| ContactsApi, WeatherStationApi | Une API web et ses tests |
| InventoryAdmin | Un site avec une page d'administration. Créez d'abord votre compte : voyez son guide |
| PointOfSale | Un design complet, avec une condition à deux chemins |
| DocumentAssistant, ResearchTeam | Un agent IA dans un programme |

La [liste des exemples](../../Examples/README.md) les décrit tous (en anglais).

## 4. Créer votre propre projet

![La page NEW PROJECT](../images/new-project.png)

*NEW PROJECT : le nom, l'emplacement, la technologie et les options.*

1. Cliquez sur **NEW PROJECT**.
2. Entrez un nom (**name**) : 2 à 50 lettres, chiffres, "-" ou "_", en commençant par une lettre.
3. Écrivez une **description** en une ou deux phrases. Claude Code la lit : dites qui utilise le programme et pour quoi faire.
4. Choisissez le dossier local (**local folder**). MCPSoftMaker refuse un dossier de projet qui contient déjà quelque chose, donc rien de ce qui est à vous n'est écrasé.
5. Un dépôt GitHub (**GitHub repository**) est facultatif. Il doit déjà exister, de préférence vide.
6. Choisissez le langage (**language**), le type de projet (**type of project**) et le **framework**.
7. Cochez les options dont vous avez besoin et cliquez sur **CREATE PROJECT**.

Le projet est un petit programme qui démarre déjà. Vous pouvez le vérifier tout de suite : cliquez sur **RUN**.

### EASY, SIMPLE ou EXPERT

![La vue SIMPLE](../images/new-project-simple.png)

*NEW PROJECT dans la vue SIMPLE.*

Trois boutons en haut à droite de la fenêtre choisissent la vue :

- **EASY** (FACILE) : Pour une personne qui n'a jamais créé de programme. NEW PROJECT ne demande que le nom, ce que le programme gère et son type. Chaque page dit ensuite à quoi elle sert, avec des mots simples, et propose le bouton **EASY ASSISTANCE**.
- **SIMPLE** : La vue du premier démarrage. Elle ne demande que le nom, la description, le dossier, le langage, le type et le stockage, et a cinq pages : DESIGN, LINKS, DATA, CODE AGENT et RUN. MCPSoftMaker choisit le reste.
- **EXPERT** : Toutes les options et toutes les pages. Ce guide décrit cette vue.

Vous pouvez changer à tout moment : rien n'est perdu, et le choix est gardé pour la prochaine fois. Laissez le pointeur deux secondes sur un framework ou un composant pour lire à quoi il sert. Les options pour GitHub ne sont pas cochées au départ : cochez-les quand le projet est sur GitHub.

### EASY ASSISTANCE

Le bouton **EASY ASSISTANCE** (ASSISTANCE FACILE) ouvre un assistant qui crée avec vous dans la page ouverte, une question à la fois. Il est dans les neuf pages : DESIGN, LINKS, FUNCTIONS, DATA, MODELS, AGENTS, CLAUDE TOOLS, CODE AGENT et RUN. Le bouton est visible seulement dans la vue EASY.

![EASY](../images/easy.png)

*La vue EASY : la page s'explique elle-même.*

1. Cliquez sur **EASY ASSISTANCE** et choisissez ce que vous voulez faire. Un choix encore impossible dit ce qui manque.
2. Répondez à la question, ou cliquez sur un exemple et changez-le, puis cliquez sur **NEXT** (SUIVANT). **BACK** (RETOUR) revient à la question précédente.
3. Lisez le résumé, puis cliquez sur le bouton en bas à droite. Rien ne change dans le projet avant ce clic.
4. Cliquez sur **GO TO THE NEXT PAGE** (ALLER À LA PAGE SUIVANTE) pour continuer, ou sur **MAKE SOMETHING ELSE HERE** (CRÉER AUTRE CHOSE ICI) pour rester.

![EASY ASSISTANCE](../images/easy-assistance.png)

*EASY ASSISTANCE : une question, ses exemples et l'aide d'une IA.*

À droite, **Ask an AI for help** (Demander de l'aide à une IA) répond à vos questions sur la page. L'assistant utilise l'IA trouvée sur cet ordinateur : votre agent de code, ou un modèle d'Ollama. Elle reçoit la description de la page et de votre programme, les noms de vos écrans et de vos tables et vos réponses, et elle ne change rien. **PUT IT IN THE FIELD** (METTRE DANS LE CHAMP) copie sa proposition dans votre réponse. Sans IA sur cet ordinateur, la question est copiée pour l'IA de votre navigateur. L'assistant fonctionne aussi sans aucune IA.

### Création rapide

Dans **What does the program manage?**, écrivez une chose par ligne, puis ses champs, ou choisissez un exemple dans la liste. Les écrans apparaissent aussitôt à droite :

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker devine les types et les liens d'après les noms : *Date* est une date, et *Customer* dans *Orders* pointe vers *Customers*. Un type peut suivre un nom, comme `Grade real`. Il crée les tables, un menu, une liste et un formulaire pour chaque table, et les fonctions qui cherchent, enregistrent et suppriment ; pour une API web, les routes. Dans un projet qui existe déjà, utilisez **QUICK CREATION** dans **DESIGN**.

### Quel type et quel framework ?

| Vous voulez | Choisissez |
| --- | --- |
| Un programme pour Windows, Linux et Mac | GUI application, C#, Avalonia |
| Un programme Windows | GUI application, C#, WPF or Windows Forms |
| Un programme rapide dans un seul petit fichier | Application graphique, serveur web ou API web, en Rust |
| Un programme simple en Python | GUI application, Python, Tkinter |
| Un site web avec peu de JavaScript | Web server, C# Razor Pages, or Python Django |
| Des pages qui changent sans se recharger | Web server, Blazor or React |
| Un service pour d'autres programmes | Web API, ASP.NET Core Minimal API or FastAPI |
| Une application pour tout téléphone, sans magasin d'applications | Mobile application, C#, Blazor WebAssembly |
| Une application pour Android et iPhone | Mobile application, Avalonia, .NET MAUI or Expo |

### Options

| Option | Cochez-la quand |
| --- | --- |
| Automated tests<br>Tests automatiques | Toujours, si possible : RUN et FINALIZE s'en servent pour vérifier le programme |
| Build on GitHub at each push<br>Compilation sur GitHub à chaque push | Le projet est sur GitHub |
| Dockerfile | Vous publierez un serveur web dans un conteneur |
| REST API server in C#<br>Serveur d'API REST en C# | Un autre programme ou un téléphone doit utiliser vos modèles ou agents |
| Ready-made screens<br>Écrans prêts à l'emploi | Un domaine vous convient : science, administration, finance, vidéo et audio, jeux |
| AI agents, Claude Code tools<br>Agents IA, outils Claude Code | Vous savez déjà lesquels vous voulez. Les deux peuvent être ajoutés plus tard |
| Security library<br>Bibliothèque de sécurité | Votre programme doit chiffrer des données, communiquer en TCP, ou utiliser la cryptographie post-quantique |
| Obfuscate, Anti-tamper (C#)<br>Obscurcir, Anti-altération (C#) | Le programme C# fini doit masquer ses chaînes et refuser de s'exécuter sous un débogueur |

## 5. Dessiner le programme

Tout est enregistré pendant que vous travaillez : il n'y a pas de bouton pour enregistrer.

### 5.1 Écrans et plugs : DESIGN

1. Choisissez un écran dans l'arbre **PROJECT**.
2. Faites glisser un plug, comme un bouton ou un tableau, de la **PALETTE** vers l'écran. Un double-clic l'ajoute aussi. La liste au-dessus de la palette choisit un domaine.
3. Déplacez-le à la souris ou avec les flèches. Tirez le carré en bas à droite pour changer sa taille. **Delete** le retire.
4. À droite, donnez-lui un nom (**name**) clair (`SaveButton`, pas `Button7`) et écrivez ce qu'il fait (**what it does**) en une phrase. C'est cette phrase que Claude Code suit.
5. **ADD READY-MADE SCREENS** dessine les écrans de tout un domaine, que vous modifiez ensuite. Chacun des douze domaines a au moins dix ensembles.

### 5.2 D'un écran à l'autre : LINKS

![La page LINKS](../images/links.png)

*LINKS : le premier écran en ouvre trois autres.*

1. Faites glisser un type d'écran depuis la palette pour ajouter un écran.
2. Tirez le point orange d'un écran vers un autre : un lien est créé.
3. Cliquez sur le lien pour le nommer et choisir le bouton qui l'ouvre.

### 5.3 Ce qui se passe : FUNCTIONS

![La page FUNCTIONS](../images/functions.png)

*FUNCTIONS : un événement, puis les étapes. La condition a deux chemins, « yes » et « no ».*

1. Cliquez sur **NEW FUNCTION** et nommez-la, par exemple `SaveCustomer`.
2. Faites glisser les étapes depuis la palette et reliez-les, du point orange à l'étape suivante.
3. Pour chaque étape, choisissez à droite l'objet qu'elle utilise, et écrivez le détail.
4. Après une **Condition**, nommez les liens `yes` et `no`.
5. Quand aucune étape ne convient, utilisez **Instruction** et décrivez-la avec vos mots.

La liste au-dessus du dessin donne toutes les fonctions du projet, et **DELETE FUNCTION** supprime celle qui est choisie. DESIGN et LINKS ont la même liste pour les écrans et les liens.

### 5.4 Les données : DATA

![La page DATA](../images/data.png)

*DATA : une base de données SQLite et ses tables.*

Faites glisser un type de stockage dans la zone, puis décrivez une table par ligne :

```
Customers: Id integer, Name text, Email text, Active boolean
Orders: Id integer, CustomerId integer, Total real, Day date
```

Les types sont integer (entier), real (décimal), text (texte), boolean (vrai ou faux) et date. **CREATE THE FILE** écrit la base SQLite, ou le fichier JSON, CSV ou XML. Il ne remplace jamais un fichier existant.

L'éditeur des tables se trouve au milieu de la page :

| Bouton | Ce qu'il fait |
| --- | --- |
| STRUCTURE | Les tables et leurs champs. |
| CONTENT | Les lignes du fichier : lire, ajouter, modifier, supprimer. |
| SQL | Les commandes qui créent les tables, et vos propres commandes. |
| READ THE FILE | Reprend les tables du fichier dans le dessin. |
| UPDATE THE FILE | Aligne la base de données sur le dessin. Ses lignes sont gardées, et une copie est faite avant. |
| WIDE VIEW | Cache ou montre les panneaux à côté de l'éditeur. |

![L'éditeur des lignes](../images/data-content.png)

*CONTENT : les lignes d'une table, modifiées sur place.*

Dans le texte d'une table, ces mots peuvent suivre le type d'un champ : `key` (clé), `required` (obligatoire), `unique`, `default` avec une valeur, et `references` avec une autre table et son champ :

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

N'écrivez jamais de mot de passe ici, ni dans une demande : ces textes ne sont pas chiffrés, et le design part sur GitHub avec le projet.

Un projet peut avoir plusieurs bases de données : cliquez sur **NEW DATABASE**. Un champ peut pointer vers une table d'une autre base, et une ligne qui commence par `index` accélère la recherche par ces champs :

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

La base de données garantit elle-même un lien à l'intérieur d'un fichier. Pour un lien entre deux bases, c'est le programme qui vérifie. **VIEWER** dessine toutes les bases, leurs tables, leurs index et leurs liens. **CREATE ITS SCREENS** crée la liste, le formulaire et les fonctions des tables qui n'en ont pas encore.

![VIEWER](../images/viewer.png)

*VIEWER : les tables des bases de données, et les liens entre elles.*

### 5.5 Un modèle ou un agent

- **MODELS** : un assistant (Scenario, Data, Train, Evaluate, Use) qui entraîne un petit modèle sur votre ordinateur : génération de texte, classement de textes, questions et réponses, prédiction d'un nombre ou groupes de textes. Il utilise aussi les modèles d'Ollama et 24 micro-modèles de Microsoft et d'autres entreprises, réentraîne un modèle et combine plusieurs modèles en un seul.
- **Micro models** : une liste donne 24 petits modèles de Microsoft, Google, Meta, IBM et d'autres, qu'un ordinateur ordinaire exécute avec Ollama. **OPEN ITS PAGE** et **OPEN IT IN OLLAMA** ouvrent leurs liens. Un rôle et quelques exemples en font un spécialiste.
- **TRAIN AGAIN OR CHANGE** : un modèle apprend de nouvelles données et garde ce qu'il sait. Le résultat compare les deux versions sur les mêmes données.
- **CARD** : chaque modèle a ses étiquettes, ses versions, sa qualité mesurée et son mode d'emploi.
- **PLUG IT IN A SCREEN** et **TOOL OF THE AGENTS** : le modèle devient un plug avec son propre écran, ou un outil que les agents du programme appellent.
- **Combined model** : placez les modèles dans une zone de dessin et reliez leurs boîtes. La réponse de l'un va au suivant, un mot sur un lien choisit le chemin, et **VOTE** garde la réponse la plus fréquente. Le résultat est un seul modèle.
- **AGENTS** ajoute un agent IA. Choisissez **Assistant** ou **Researcher** dans **Start from**, changez ses instructions et ses limites, puis ajoutez-le.

![MODELS](../images/combine.png)

*MODELS : plusieurs modèles combinés en un seul.*

Un agent Claude est facturé à chaque utilisation, avec une clé dans la variable `ANTHROPIC_API_KEY`. Un agent Ollama fonctionne sur votre ordinateur sans aucun coût.

### 5.6 Propriétés et actions

Les propriétés préparent le travail avant que Claude Code écrive le code, et il les respecte. Le bouton **ACTIONS**, au-dessus des propriétés, fait tout de suite les travaux courants, sans Claude Code. Quelques exemples :

| Objet | PROPERTIES | ACTIONS |
| --- | --- | --- |
| Écran | **Title** (Titre), **Color theme** (Thème de couleurs), **First screen** (Premier écran), **Sign-in required** (Connexion obligatoire) | **DUPLICATE** (DUPLIQUER), **ADD A SCREEN OPENED BY THIS ONE** (AJOUTER UN ÉCRAN OUVERT PAR CELUI-CI), **WRITE THIS SCREEN WITH AI** (ÉCRIRE CET ÉCRAN AVEC L'IA) |
| Plug | **Data shown** (Donnée affichée), **Required** (Obligatoire), **Format to check** (Format à vérifier), **Text color** (Couleur du texte), **Keyboard shortcut** (Raccourci clavier) | **DUPLICATE** (DUPLIQUER), **CENTER** (CENTRER), **FULL WIDTH** (PLEINE LARGEUR), **ADD ITS FUNCTION** (AJOUTER SA FONCTION) |
| Lien | **How it opens** (Façon de l'ouvrir), **Transition**, **Only when** (Seulement si) | **REVERSE** (INVERSER), **ADD THE LINK BACK** (AJOUTER LE LIEN DE RETOUR), **ADD THE BUTTON THAT OPENS IT** (AJOUTER LE BOUTON QUI L'OUVRE) |
| Fonction et étape | **When it runs** (Quand elle s'exécute), **Keep the result as** (Garder le résultat sous), **If it fails** (En cas d'échec), **Number of tries** (Nombre d'essais) | **DUPLICATE** (DUPLIQUER), **ADD THE NEXT STEP** (AJOUTER L'ÉTAPE SUIVANTE), **INSERT A STEP** (INSÉRER UNE ÉTAPE), **ARRANGE THE STEPS** (RANGER LES ÉTAPES) |
| Données | **First rows to add** (Premières lignes à ajouter), **Back up** (Sauvegarder), **Encrypted connection** (Connexion chiffrée) | **DUPLICATE** (DUPLIQUER) |

### 5.7 Essayer et définir

- **VIEW SCREEN**, **VIEW PAGE** ou **VIEW PROCESS**, en bas à droite, ouvre l'aperçu en direct : les boutons, les listes et les fonctions marchent avec des lignes d'exemple en mémoire. Rien n'est écrit sur le disque, et l'aperçu suit vos modifications.
- **Start with**, en bas, choisit le premier écran du programme. **RUN** l'ouvre d'abord.
- **VIEW**, au-dessus de l'arbre, montre la hiérarchie du programme depuis son premier écran : ce qui ouvre quoi, et les fonctions de chaque partie.
- **DEFINITION**, en bas à droite, ou un double clic ou un clic droit sur un objet, ouvre la fenêtre avec toutes ses propriétés, ses liens et ses actions.
- Dans **LINKS**, le panneau donne la liste des actions du programme : l'écran, ce qui lance l'action, l'action et l'écran qui s'ouvre. Une petite étiquette sur chaque lien dit la même chose.
- Laissez le pointeur deux secondes sur une action pour lire ce qu'elle fait, et sur un ensemble d'écrans prêts pour voir son image.
- La ligne du bas propose l'étape suivante, avec un bouton qui la fait.

![DEFINITION](../images/definition.png)

![VIEW SCREEN](../images/preview.png)

*L'aperçu en direct : le programme marche avant que son code soit écrit.*

### 5.8 Couleurs

Le bouton **COLORS** (COULEURS) de DESIGN change les couleurs des écrans et des pages web, en SIMPLE et en EXPERT :

- Choisissez un thème : clair, nuit, océan, forêt, coucher de soleil, rose, violet, sable, ardoise ou fort contraste.
- Ou choisissez vous-même la couleur du fond, des textes et des boutons. **On every screen** (sur tous les écrans) change tout le programme d'un coup.
- Un plug a sa propre couleur du texte (**Text color**) et du fond (**Background color**) dans ses propriétés. **USE THESE COLORS EVERYWHERE** les donne aux autres du même genre.

![DESIGN](../images/colors.png)

*DESIGN avec les couleurs Océan.*

Un texte sans couleur propre reste lisible : MCPSoftMaker en choisit une foncée ou claire selon le fond. L'aperçu et le programme écrit par MCPSoftMaker utilisent les mêmes couleurs.

### 5.9 Un appareil ou une carte

Pour lire une carte électronique comme un Arduino par USB :

1. Dans DESIGN, placez **SerialConnection**, **SensorGauge** et **SerialMonitor**. Ou cliquez sur **ADD READY-MADE SCREENS** et prenez **Sensor station** (Station de capteurs) dans Science.
2. Dans FUNCTIONS, l'étape **Read sensor value** prend le nombre après un nom : `temp` dans la ligne `temp=21.5`.
3. Cliquez sur **VIEW SCREEN** : l'aperçu utilise un appareil simulé. Dans le programme terminé, choisissez le port de votre carte, ou **Simulator**.

![VIEW SCREEN](../images/devices-preview.png)

*L'exemple SensorStation dans l'aperçu, avec un appareil simulé. Carte : © OpenStreetMap contributors.*

Pour montrer des lieux sur une carte, donnez à **MapView** une table avec une latitude, une longitude et un nom. L'ensemble prêt **Places on a map** (Lieux sur une carte), dans Administration, le fait pour vous.

![VIEW SCREEN](../images/map-preview.png)

*L'exemple PlacesMap. Carte : © OpenStreetMap contributors.*

## 6. Faire écrire le programme par Claude Code

![La page CODE AGENT](../images/claude-code.png)

*CODE AGENT : votre demande, puis la réponse.*

1. Ouvrez **CODE AGENT**.
2. Cliquez sur **WHOLE DESIGN** pour demander tout le programme, ou écrivez une demande plus petite, comme : « Écris la fonction Checkout et ses tests ».
3. Cliquez sur **GENERATE**. Claude Code lit le design, écrit les fichiers, compile et teste.
4. Lisez sa réponse : elle dit ce qui fonctionne et ce qui reste à faire.
5. Ouvrez **RUN** et essayez le programme (chapitre 7).

Conseils :

- Demandez une fonction à la fois. Le résultat est plus facile à vérifier, et cela coûte moins.
- Dites ce que vous attendez : « Un nom vide doit être refusé avec un message ».
- **STOP** arrête le travail. Les fichiers déjà écrits sont conservés.
- Lisez le code avant de le publier.

Claude Code peut modifier les fichiers du projet et lancer ses commandes de compilation, de test et de paquets. Toute autre commande est refusée. Il utilise votre compte Claude et ses limites.

### Choisir l'agent

La liste **Agent that writes the code** (Agent qui écrit le code), à gauche de chaque page, choisit l'agent. Vous pouvez en changer à tout moment : le design et le code restent, et l'agent suivant continue à partir d'eux.

Certains agents ne peuvent travailler que s'ils ont le droit de lancer n'importe quelle commande sans demander. MCPSoftMaker ne les démarre pas tant que vous n'avez pas coché la case qui l'autorise. Ne le faites que dans un projet que vous pouvez récupérer avec Git.

ChatGPT, Le Chat, Claude, Gemini, Copilot, DeepSeek, Grok, Perplexity, Qwen et Kimi s'utilisent aussi comme pages web. Elles ne peuvent pas lire votre dossier : MCPSoftMaker copie la demande et le design, vous les collez dans la page, puis vous mettez les fichiers de la réponse dans le dossier du code source.

Les autres agents sont lancés comme l'indiquait la documentation de leurs éditeurs en décembre 2026, et peuvent changer.

Le tableau des agents, avec leur installation, est au chapitre 11 du [guide de référence](Guide.md).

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

## 7. Lancer, tester et finaliser

![La page RUN](../images/run.png)

*RUN : les tests d'une API web ont réussi.*

Vous pouvez ouvrir **RUN** à tout moment, dès la première minute du projet.

| Bouton | Ce qu'il fait |
| --- | --- |
| RUN | Compile et démarre le programme. La première fois, il installe aussi les paquets d'un projet Python ou Node.js, dans son dossier |
| TEST | Lance les tests automatiques |
| STOP | Arrête le programme. Fermer sa fenêtre fait la même chose |
| PACKAGE | Crée les installateurs du programme pour Windows, Linux et macOS |
| OPEN IN BROWSER | Apparaît quand un programme web est prêt |
| ASK AI TO FIX | Apparaît après un échec. Il prépare une demande avec la fin de la sortie : lisez-la, puis cliquez sur GENERATE |

Si le projet a un serveur d'API REST, la liste à gauche de **RUN** choisit ce qu'il faut démarrer.

Pendant qu'un programme fonctionne, son espace de travail reste ouvert : arrêtez-le avant d'ouvrir une autre page.

### Finaliser

Quand le programme est prêt :

1. Entrez une **version**, comme `1.0`, et ce qu'elle apporte de nouveau.
2. Cliquez sur **FINALIZE**. Les tests passent d'abord : si l'un échoue, rien n'est finalisé.
3. Le programme apparaît dans **APPLICATIONS** (chapitre 9).

Si vous avez demandé l'obscurcissement ou l'anti-altération, un programme C# est durci ici : ses chaînes sont masquées sur une copie, donc votre propre source n'est jamais modifiée, et le programme fini refuse de s'exécuter sous un débogueur et est scellé avec sa propre empreinte.

Une application pour téléphone ne peut pas être finalisée, car elle fonctionne sur un téléphone. La PWA et la version ordinateur d'une application mobile Avalonia peuvent l'être.

### Le même programme dans un autre langage

La première liste de **RUN** contient tous les frameworks qui font le même type de programme, celui du projet en premier. Pour une fenêtre C#, choisissez par exemple **Python - Tkinter**, puis cliquez sur **RUN** : le programme est écrit, compilé et démarré dans `versions/<framework>`. Le dessin et les données sont les mêmes, et le premier programme n'est pas modifié.

![RUN](../images/run-language.png)

*RUN : le même dessin, prêt à démarrer en Python.*

MCPSoftMaker écrit tout le programme en C# et en Python, avec les frameworks cités au chapitre 6. Pour les autres, il écrit les premiers fichiers, et **WRITE WITH AI** prépare la demande. **FINALIZE** agit seulement sur le langage du projet.

### Donner le programme à d'autres personnes : PACKAGE

**PACKAGE**, à droite de **STOP**, crée des installateurs. Ils ont les mêmes pages que l'installateur de MCPSoftMaker, en onze langues : installer, réparer et désinstaller.

![PACKAGE](../images/package.png)

*PACKAGE : les systèmes, les textes de l'installateur et la signature.*

1. Choisissez **WINDOWS**, **LINUX**, **MACOS** ou les trois à la fois.
2. Vérifiez le nom, la version, l'éditeur, l'avis à accepter et l'icône.
3. Choisissez une signature si vous avez un certificat, puis cliquez sur **CREATE**. Les tests ne sont pas lancés, sauf si vous cochez **Run the tests of the program first**. Aucune fenêtre de console n'apparaît pendant l'installation ni au démarrage du programme. Pour un programme C#, cochez **Encrypt the strings in the source code** pour chiffrer les textes du programme (AES-256-GCM). Le travail se fait sur une copie : votre code source ne change pas. Les constantes, les attributs et les textes composés (`$"…"`) restent lisibles.

| Programme | Systèmes | Ce qu'il faut à son utilisateur |
| --- | --- | --- |
| C# | Windows, Linux, macOS (WPF et Windows Forms : Windows seulement) | Rien |
| Python | Windows, Linux, macOS | Python 3.10 ou plus récent, et Internet au premier démarrage pour ses paquets |
| Rust | Le système de votre ordinateur | Rien |
| Autres langages, téléphones | Aucun | Choisissez C# ou Python dans RUN : le dessin est le même |

Les installateurs et leur `SHA256SUMS` sont dans `dist/installers` du projet, ou dans le dossier que vous choisissez. Vos données, vos fichiers `.env` et les tests n'y sont pas mis. Un programme installé garde ses données dans le dossier de son utilisateur, et la désinstallation ne les supprime pas. Il faut le SDK .NET pour créer un installateur, même pour un programme Python.

**Signature.** Sous Windows, un certificat de l'ordinateur (aussi celui d'une carte ou d'un service en ligne comme SimplySign) ou un fichier PFX signe le programme et son installateur, avec un horodatage. Le mot de passe n'est jamais enregistré. Pour Linux, GnuPG écrit une signature à côté de l'installateur. Pour macOS, la signature se fait seulement sur un Mac.

## 8. Gérer vos projets

![La page PROJECTS](../images/projects.png)

*PROJECTS : tous les projets de la base de données, avec leur état.*

Cliquez sur **PROJECTS**, puis choisissez un projet. Le champ de recherche trouve un nom, un groupe, un framework ou un état.

| Bouton | Ce qu'il fait | Ce qu'il ne fait pas |
| --- | --- | --- |
| OPEN | Ouvre l'espace de travail. Un double-clic le fait aussi |  |
| DUPLICATE | Copie le design et les fichiers dans un nouveau dossier, à côté de l'original | La copie n'a pas de dépôt GitHub |
| RENAME | Change le nom dans MCPSoftMaker | Le dossier et les noms dans le code restent les mêmes |
| EXPORT | Écrit un seul fichier `.softmaker` avec le design et le code source | Les secrets et les fichiers ignorés par Git sont laissés de côté |
| EXPORT DESIGN ONLY | Écrit un petit fichier sans le code source |  |
| REMOVE | Retire le projet de la base de données, avec son programme finalisé | Les fichiers du projet et GitHub ne sont pas touchés |
| DELETE | Supprime définitivement le dessin, le dossier du projet et son dépôt sur GitHub, après une confirmation | Rien ne peut les faire revenir. Pour supprimer le dépôt, votre connexion à GitHub doit avoir le droit `delete_repo` ; sinon, la page du dépôt s'ouvre |

| État | Signification |
| --- | --- |
| IN PROGRESS | Vous travaillez dessus |
| LOCKED | Son design ne peut pas être modifié. UNLOCK se trouve dans son espace de travail |
| FINALIZED 1.0 | Cette version est dans APPLICATIONS |
| FOLDER MISSING | Son dossier a été déplacé ou supprimé. Vous pouvez encore exporter son design, ou le retirer |

### Donner un projet à quelqu'un

1. Choisissez le projet et cliquez sur **EXPORT**. La barre du bas donne la liste des fichiers laissés de côté parce qu'ils peuvent contenir des secrets.
2. Envoyez le fichier `.softmaker`.
3. L'autre personne clique sur **PROJECTS**, **IMPORT A PROJECT**, choisit le fichier, puis un nom.

Un projet contient du code qui s'exécute sur votre ordinateur. N'importez et ne lancez que les projets de personnes de confiance, et lisez **CLAUDE TOOLS** quand la barre du bas vous dit que le projet contient des hooks ou des serveurs MCP.

### Importer un programme fait en dehors de MCPSoftMaker

1. Dans **PROJECTS**, cliquez sur **IMPORT A PROGRAM** et choisissez son dossier.
2. MCPSoftMaker reconnaît le langage et le framework, et dit si le programme est compatible. Vérifiez le framework, puis confirmez.
3. Le programme est copié dans un nouveau projet. Son code est lu, jamais exécuté, et le design est rempli : les écrans dans **DESIGN**, les liens dans **LINKS**, les fonctions dans **FUNCTIONS**, les tables dans **DATA** et les modèles dans **MODELS**.
4. Vérifiez le design et modifiez-le. **WHOLE DESIGN**, dans **CODE AGENT**, l'envoie ensuite à l'agent.

Une partie qui n'est pas reconnue reste dans le code : dessinez-la dans **DESIGN**, ou demandez à l'agent.

### Faire une sauvegarde

Utilisez **EXPORT** avant un grand changement ou avant de retirer un projet. Pour tout sauvegarder, copiez aussi le dossier des données (chapitre 2.7) quand MCPSoftMaker est fermé.

## 9. Utiliser vos applications

![La page APPLICATIONS](../images/applications.png)

*APPLICATIONS : une API web est en cours d'exécution.*

Cliquez sur **APPLICATIONS**. La liste montre chaque programme finalisé, sa version, ses notes et son dernier démarrage.

| Bouton | Ce qu'il fait |
| --- | --- |
| LAUNCH | Démarre le programme. Un programme avec une fenêtre s'ouvre à part et reste ouvert quand MCPSoftMaker se ferme |
| STOP | Le ferme |
| OPEN IN BROWSER | Ouvre la page d'un programme web |
| OPEN WORKSPACE | Va à son design |
| NEW VERSION | Ouvre RUN, où FINALIZE remplace cette version |
| REMOVE | Le retire de la liste. Le projet est conservé |

- Un programme web s'arrête quand vous fermez MCPSoftMaker.
- Deux programmes web C# ou Rust peuvent fonctionner ensemble : le second reçoit tout seul un autre port.
- Les fichiers qu'un programme C# ou Rust a écrits dans son propre dossier sont conservés quand vous finalisez une nouvelle version. **REMOVE** les supprime.
- Un programme Python, Node.js ou Java démarre depuis le dossier de son projet : ne déplacez pas ce dossier.

## 10. Travailler depuis une conversation avec Claude

Quand MCPSoftMaker est relié à Claude Code (chapitre 2.5), demandez avec vos propres mots. La fenêtre ouverte montre chaque changement en moins de deux secondes.

| Vous dites | Ce qui se passe |
| --- | --- |
| « Ouvre MCPSoftMaker » | La fenêtre s'ouvre |
| « Quels exemples de MCPSoftMaker parlent de finance ? » | Claude lit la liste |
| « Importe l'exemple BankApi dans C:\Projects sous le nom MyBank » | Le projet est créé |
| « Crée un projet WPF nommé Shop avec un espace de travail pour les ventes » | Le projet et ses écrans sont créés |
| « Ajoute une base de données SQLite avec des clients et des commandes » | Les données apparaissent dans DATA |
| « Duplique Shop sous le nom ShopTest », « Exporte Shop vers D:\Backup\shop.softmaker » | Le projet est copié ou exporté |
| « /softmaker work », dans le dépôt GBNEWS | Claude traite les demandes que vous avez laissées avec LEAVE FOR THE AGENT |

## 11. Envoyer votre projet sur GitHub

1. Créez un dépôt vide sur GitHub.
2. Entrez son adresse dans **NEW PROJECT**.
3. Cliquez sur **SYNCHRONIZE** : vos changements sont enregistrés, ceux de GitHub sont reçus, puis les vôtres sont envoyés. Sans dépôt, seule une version locale est enregistrée.

Si les mêmes lignes ont changé des deux côtés, l'échange est annulé et rien n'est perdu. Résolvez le conflit dans votre éditeur, puis synchronisez à nouveau.

## 12. Résoudre un problème

| Message ou situation | Solution |
| --- | --- |
| Close MCPSoftMaker... before installing<br>Fermez MCPSoftMaker... avant l'installation | Fermez la fenêtre et les sessions Claude Code qui l'utilisent |
| Claude Code was not found<br>Claude Code n'a pas été trouvé | Installez Claude Code ou son extension Visual Studio Code, puis connectez-vous |
| Python, npm, Maven or Rust was not found<br>Python, npm, Maven ou Rust n'a pas été trouvé | Installez l'outil du langage (chapitre 2.1), puis redémarrez MCPSoftMaker |
| No example was found<br>Aucun exemple n'a été trouvé | Installez à nouveau : les exemples sont copiés à côté du programme |
| The project folder is not empty<br>Le dossier du projet n'est pas vide | Choisissez un autre nom ou un autre dossier |
| A project is already named...<br>Un projet porte déjà le nom... | Choisissez un autre nom, ou renommez le premier dans PROJECTS |
| The workspace is locked<br>L'espace de travail est verrouillé | Cliquez sur UNLOCK dans son en-tête |
| RUN: a port or an address is already in use<br>RUN : un port ou une adresse est déjà utilisé | Un autre programme l'utilise. Arrêtez-le, dans APPLICATIONS ou dans sa propre fenêtre |
| RUN: the build fails<br>RUN : la compilation échoue | Cliquez sur ASK AI TO FIX, ou ouvrez l'éditeur |
| A test fails, the application was not finalized<br>Un test échoue, l'application n'a pas été finalisée | Corrigez le programme, puis finalisez à nouveau |
| The previous version is still running<br>La version précédente est encore en cours d'exécution | Fermez le programme, puis finalisez à nouveau |
| The package is damaged, or was not exported by MCPSoftMaker<br>Le paquet est endommagé, ou n'a pas été exporté par MCPSoftMaker | Exportez à nouveau le projet : le fichier a pu être coupé pendant son transfert |
| This package was made by a newer version<br>Ce paquet a été fait par une version plus récente | Mettez MCPSoftMaker à jour (chapitre 2.6) |
| Git asks for a name and an e-mail<br>Git demande un nom et une adresse e-mail | Voyez le chapitre 2.1 |
| An Ollama model does not answer<br>Un modèle Ollama ne répond pas | Démarrez Ollama et téléchargez le modèle, par exemple `ollama pull llama3.2` |
| A Claude agent does not start<br>Un agent Claude ne démarre pas | Définissez `ANTHROPIC_API_KEY`, puis redémarrez le programme |
| The build runs out of memory<br>La compilation manque de mémoire | Fermez d'autres programmes |

## 13. Bonnes habitudes

- Essayez le programme dans **RUN** après chaque demande à Claude Code.
- Utilisez **DUPLICATE** sur un projet avant d'essayer un grand changement.
- Gardez les secrets dans des variables d'environnement, jamais dans un design, une demande ou le code.
- Ajoutez une connexion par compte et HTTPS avant de publier un programme web pour d'autres personnes.
- Une IA peut se tromper : vérifiez les résultats importants.
