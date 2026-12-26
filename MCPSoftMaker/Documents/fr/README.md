# MCPSoftMaker

[English](../../README.md) | **Français** | [Deutsch](../de/README.md) | [Italiano](../it/README.md) | [Español](../es/README.md) | [Português](../pt/README.md) | [中文](../zh/README.md) | [日本語](../ja/README.md) | [العربية](../ar/README.md) | [Русский](../ru/README.md) | [हिन्दी](../hi/README.md)

> L'interface et les documents anglais font référence : les traductions ont été écrites par Claude et n'ont pas été vérifiées par des personnes de langue maternelle.

MCPSoftMaker est un programme graphique et un serveur MCP pour Claude Code. Vous dessinez un programme avec un écran de visualisation, et Claude Code écrit son code source dans un vrai projet sur votre disque. Il fonctionne sous Windows, Linux et macOS.

![Une boutique dessinée dans MCPSoftMaker : le design, la palette et les propriétés](design.png)

| Document | Contenu |
| --- | --- |
| [Guide d'utilisation](UserGuide.md) ([PDF](UserGuide.pdf)) | Comment installer et utiliser le programme, pas à pas |
| [Guide de référence](Guide.md) ([PDF](Guide.pdf)) | Chaque page, option, format et limite |
| [Exemples](../../Examples/README.md) | 53 projets à importer (en anglais) |
| [Toutes les langues](../README.md) | Les documents en onze langues |

## Visite en images

**1. Partez d'un exemple ou d'un nouveau projet.** 18 exemples sont des programmes complets avec leurs tests, et 35 sont des maquettes à modifier et à faire écrire.

![La page EXAMPLES](../images/examples.png)

**2. Dessinez les écrans et dites ce qui se passe.** Une fonction est une suite d'étapes ; une condition a deux chemins.

![La page FUNCTIONS](../images/functions.png)

**3. Demandez à Claude Code d'écrire le programme.** Il lit le design, écrit le code, le compile et le teste.

![La page CLAUDE CODE](../images/claude-code.png)

**4. Lancez-le, testez-le et finalisez-le.** À tout moment, dès la première minute du projet.

![La page RUN](../images/run.png)

**5. Utilisez les programmes terminés.** Un clic les démarre, et les programmes web montrent leur sortie.

![La page APPLICATIONS](../images/applications.png)

**6. Gérez tous les projets.** Dupliquez, renommez, exportez dans un seul fichier, importez et retirez.

![La page PROJECTS](../images/projects.png)

## Fonctionnalités

- **Nouveau projet** : application de bureau, serveur web, API web ou application mobile en C#, Python, TypeScript, JavaScript, Java, Rust ou C++. Chaque framework affiche sa licence, et les composants payants sont signalés. Tests, GitHub Actions, Dockerfile, licence et README sont facultatifs ou inclus.
- **Importer un programme** : intégrez un programme écrit en dehors de MCPSoftMaker. Il reconnaît le langage et le framework, vérifie que MCPSoftMaker peut le compiler, affiche une fenêtre de validation et, après votre confirmation, le copie dans un nouveau projet, démarre un dépôt Git et peut le pousser vers GitHub. Les sorties de compilation, les caches et les fichiers pouvant contenir des secrets sont exclus.
- **Avec ou sans Claude Code** : la conception, la génération, l'édition dans votre propre éditeur, l'exécution, l'exportation et l'importation fonctionnent toutes sans Claude Code. Il n'est nécessaire que pour faire écrire un programme par MCPSoftMaker depuis la page CLAUDE CODE.
- **Local d'abord** : le projet se trouve dans un dossier local avec un dépôt Git. Un dépôt GitHub existant peut être relié et synchronisé.
- **Démo et version complète** : MCPSoftMaker démarre comme une démo gratuite ; une clé de licence achetée sur la boutique débloque la version complète sur place, nécessaire pour finaliser et exporter un programme. Un avis légal, affiché par l'installateur et au premier lancement, doit être accepté avant utilisation.
- **Éditeur** : trouve Visual Studio Code, Cursor, Visual Studio et Rider, et installe les extensions du langage dans Visual Studio Code et Cursor.
- **Espaces de travail** : un par projet, rangés par groupes. Un arbre montre tout le projet. Un espace de travail peut être verrouillé.
- **DESIGN** : faites glisser des plugs (contrôles ou points d'accès) sur un écran, déplacez-les et changez leur taille, puis tirez d'un point orange vers un autre plug pour les relier.
- **LINKS** : carte des fenêtres, enfants MDI, espaces de travail, dialogues, pages ou ressources, et des liens entre eux.
- **FUNCTIONS** : des étapes reliées entre elles et aux objets du projet.
- **DATA** : SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV ou XML, avec des tables. SQLite et le stockage en fichiers peuvent être créés dans le dossier du projet.
- **MODELS** : un assistant (Scenario, Data, Train, Evaluate, Use) qui entraîne un petit générateur ou classificateur de texte sur votre ordinateur, ou ajoute un modèle Ollama existant (LLM ou multimodal).
- **AGENTS** : des agents IA simples ou récursifs pour votre programme, avec Claude ou Ollama.
- **CLAUDE TOOLS** : skills, sous-agents, hooks et serveurs MCP pour Claude Code.
- **CLAUDE CODE** : une demande qui envoie le design et votre texte à Claude Code.
- **RUN** : démarre et teste le programme à tout moment, installe les paquets des projets Python et Node.js, et ouvre un programme web dans le navigateur. Après un échec, un clic prépare la demande de correction pour Claude Code.
- **APPLICATIONS** : les programmes finalisés, avec leur version et leurs notes, à lancer, arrêter, mettre à jour ou retirer.
- **PROJECTS** : dupliquez, renommez, exportez, importez ou retirez les projets de la base de données. Un projet exporté est un seul fichier `.softmaker`, avec ou sans son code source. Les secrets et les fichiers ignorés par Git n'y sont pas.
- **Onze langues** : l'interface démarre en anglais. La liste en haut à droite la change en français, allemand, italien, espagnol, portugais, chinois, japonais, arabe, russe ou hindi, et chaque page garde la même disposition.
- **EXAMPLES** : 53 projets pour tous les frameworks, dans le dossier [Examples](../../Examples/README.md).

### Applications de bureau

| Langage | Frameworks |
| --- | --- |
| C# | Avalonia, .NET MAUI (Windows and Mac), WPF, Windows Forms |
| Python | Tkinter, PySide6, wxPython |
| TypeScript | Electron |
| Java | Swing, JavaFX |
| Rust | egui, Iced |
| C++ | Qt Widgets (CMake), wxWidgets (CMake) |

Les programmes WPF et Windows Forms ne démarrent que sous Windows. Linux et macOS peuvent quand même les compiler. Un projet .NET MAUI demande une installation de plus, avec les droits d'administrateur : `dotnet workload install maui-windows`.

### Sites web et API web

| Langage | Site web | API web |
| --- | --- | --- |
| C# | Blazor Server, Razor Pages, MVC | Minimal API, Controllers, FastEndpoints |
| Python | Django, Flask avec Jinja2, FastAPI avec Jinja2, Bottle | FastAPI, Litestar |
| TypeScript or JavaScript | React (TSX ou JSX), Vue (Vite), Express avec EJS | Express, Fastify |
| Java | Spring Boot avec Thymeleaf | Spring Boot REST, Javalin |
| Rust | Axum avec Askama | Axum |
| C++ | Drogon avec pages CSP (CMake) | Crow (CMake) |

- **Django** est fourni avec son site d'administration et SQLite. Sur un vrai serveur, définissez `DJANGO_SECRET_KEY`, `DJANGO_ALLOWED_HOSTS` et, derrière HTTPS, `DJANGO_TRUSTED_ORIGINS`.
- **React** utilise Vite. Les pages s'exécutent dans le navigateur : leurs données viennent d'une API web. Le Dockerfile les sert avec nginx.

### Applications mobiles

| Framework | Langage | Fonctionne sur |
| --- | --- | --- |
| Avalonia | C# | Android, iPhone et ordinateur |
| .NET MAUI | C# | Android et iPhone |
| Blazor PWA | C# | Le navigateur de tout téléphone, sans magasin d'applications |
| Kivy | Python | Android et iPhone |
| Expo | TypeScript | Android et iPhone |
| Android | Java | Android |
| Dioxus | Rust | Android, iPhone et ordinateur |

Le README de chaque projet donne les commandes pour un téléphone. Android demande le SDK Android et Java ; un iPhone demande un Mac avec Xcode.

### Plugs par domaine et écrans prêts à l'emploi

Les palettes de DESIGN et FUNCTIONS ont des plugs et des étapes pour la science, l'administration, la finance, la vidéo et l'audio, les jeux, l'e-mail et le mobile. **ADD READY-MADE SCREENS** dessine les écrans, liens et fonctions de tout un domaine. C'est un design : Claude Code écrit ensuite le code.

### Code C# ajouté au projet

Ce code n'a besoin ni de MCPSoftMaker ni de Windows. Un programme dans un autre langage l'appelle par le serveur REST.

| Projet | Contenu |
| --- | --- |
| `<Name>.Models` | Les modèles entraînés et les clients Ollama, sans aucun paquet |
| `<Name>.Finance` | Les fonctions de LM Market Pulse : prix, indicateurs, prévisions, actualités, séries économiques, dividendes et fractionnements d'actions |
| `<Name>.Agents` | Les agents IA, avec leurs limites (tours, niveaux, agents, tokens, minutes) et leurs approbations |
| `<Name>.Api` | Serveur REST pour les modèles, les fonctions financières et les agents |
| `<Name>.Security` | La bibliothèque de sécurité maison : chiffrements, TCP et le ML-KEM post-quantique, sans aucun paquet |

Un agent Claude utilise l'API Claude, facturée séparément de Claude Code :

```
ant auth login   # or set ANTHROPIC_API_KEY, ant CLI: https://platform.claude.com/docs/en/cli-sdks-libraries/cli/quickstart
```

Son modèle par défaut, Claude Opus 5.6, demande une conservation des données de 30 jours. Si Claude refuse une demande, un modèle de secours peut répondre.

### Sécurité, chiffrement et communication

Un projet peut recevoir une bibliothèque de sécurité maison, **sans paquet externe**, écrite pour C# et pour Rust. Elle est copiée dans le projet sous le nom `<Name>.Security` (un module Rust `security`), et les palettes DESIGN et FUNCTIONS reçoivent des étapes de sécurité (chiffrer, déchiffrer, hacher, signer, vérifier une signature, échanger une clé, dériver une clé d'un mot de passe, ainsi que le serveur TCP, connecter, envoyer et recevoir).

| Partie | Contenu |
| --- | --- |
| Chiffrements | AES-256-GCM et ChaCha20-Poly1305 (authentifiés), mots de passe PBKDF2, SHA-2, HMAC ; en C# aussi RSA-OAEP, ECDH et ECDSA |
| Post-quantique | ML-KEM-768 (FIPS 203), écrit de zéro sur un Keccak maison, avec une enveloppe qui le combine à un chiffrement rapide. Les versions C# et Rust concordent octet pour octet |
| Communication | Un client et un serveur TCP sur IPv4 et IPv6 à la fois, avec un mode sécurisé en option : TLS en C#, un canal chiffré par ML-KEM en Rust |

Les chiffrements courants en C# utilisent la cryptographie intégrée à la plateforme, qui est éprouvée ; le ML-KEM post-quantique et les empreintes sont maison, pour qu'un programme ne dépende de rien d'extérieur. La cryptographie maison est fournie pour ce produit ; auditez-la avant un usage à fort enjeu.

Un projet C# peut aussi être **obscurci et protégé** au moment de la finalisation :

- **Obscurcir** masque les chaînes de texte en clair du programme. Le travail est fait sur une copie, donc votre propre source n'est jamais modifiée, et les endroits où une chaîne ne peut pas devenir un appel (constantes, attributs, étiquettes `case`, chaînes interpolées, verbatim et brutes) sont laissés tels quels.
- **Anti-altération** construit une version Release durcie (sans symboles, sans prise en charge du débogueur), fait que le programme fini refuse de s'exécuter sous un débogueur, et le scelle avec sa propre empreinte afin qu'une modification ultérieure du fichier soit remarquée. Un programme managé ne peut pas garder un vrai secret : cela arrête donc l'altération occasionnelle et le débogage ordinaire, pas un rétro-ingénieur patient.

Choisissez les options à la création d'un projet, ou ajoutez-les plus tard avec l'outil `add_security`.

### E-mail

La palette FUNCTIONS possède un groupe **Email** pour qu'un programme traite le courrier électronique comme client, comme serveur, ou les deux : ouvrir une boîte aux lettres et envoyer en SMTP, récupérer et lire en IMAP ou POP3, composer un message avec ses pièces jointes, faire tourner un serveur qui reçoit en SMTP sur IPv4 et IPv6, et traiter le courrier entrant en l'analysant et en le filtrant par des règles. Claude Code les écrit avec la bibliothèque de courrier du projet, comme MailKit pour C# ; le design n'enregistre que l'intention et les noms, jamais un compte ni un mot de passe.

## Démarrer

Vous avez besoin du SDK .NET 11 et de Git. Claude Code (ou son extension pour Visual Studio Code), connecté à votre compte, n'est nécessaire que pour faire écrire un programme par MCPSoftMaker ; tout le reste fonctionne sans lui. Chaque framework a aussi besoin de ses propres outils, comme Python, Node.js, Java, Rust, ou CMake et un compilateur C++ pour un projet C++.

Ces commandes sont les mêmes sous Windows, Linux et macOS :

```
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
dotnet run --project MCPSoftMaker/src/MCPSoftMaker
```

Sous Windows, pour installer le programme avec une icône sur le bureau :

```
powershell -ExecutionPolicy Bypass -File MCPSoftMaker/install.ps1
```

Sous Linux, macOS et les autres systèmes Unix, pour l'installer avec une icône parmi les applications :

```
./MCPSoftMaker/install.sh
```

### Installateurs graphiques

Pour ceux qui ne compilent pas depuis les sources, le dossier [Install](../../Install/README.md) contient un installateur de type assistant, écrit en C# et Avalonia, qui fonctionne sous Windows, Linux et macOS. Il installe, répare ou désinstalle MCPSoftMaker pour l'utilisateur courant, avec un sélecteur de langue pour les onze langues en haut à droite, et peut enregistrer les outils MCPSoftMaker dans Claude Code, Claude Desktop, Visual Studio Code et Visual Studio. Chaque version regroupe le programme MCPSoftMaker compilé pour son propre système d'exploitation, si bien que l'utilisateur n'a besoin de rien d'autre.

## Utiliser depuis Claude Code

Dans ce dépôt, `.mcp.json` déclare le serveur `softmaker`. Compilez-le une fois, redémarrez Claude Code, approuvez le serveur, puis tapez `/softmaker` :

```
dotnet build MCPSoftMaker/src/MCPSoftMaker -c Release
```

Pour l'utiliser depuis n'importe quel dossier, installez-le avec `install.ps1 -ClaudeCode` sous Windows, ou `install.sh --claude-code` sous Linux et macOS.

Claude peut ouvrir l'interface, importer un exemple, créer, dupliquer et exporter des projets, ajouter des écrans, contrôles, liens, sources de données, fonctions, écrans prêts à l'emploi, modèles, agents, un serveur REST et des outils Claude Code, lire un design, et traiter les demandes enregistrées avec **LEAVE FOR CLAUDE CODE**. L'interface ouverte montre ses changements en moins de deux secondes.

## Ce que Claude Code peut faire

**GENERATE** lance Claude Code dans le dossier du projet, avec votre compte et ses limites d'utilisation. Il peut modifier des fichiers et lancer les commandes de compilation, de test et de paquets du langage. Les autres commandes sont refusées. Relisez le code avant de le publier.

## Limites

- MCPSoftMaker est compilé, installé et testé sous Windows, Linux (Ubuntu) et macOS par GitHub Actions. Sous macOS, tous les tests tournent sauf celui qui vérifie que la disposition est la même dans toutes les langues, qui dépend de la mesure du texte du système. Sous Linux et macOS, personne n'a encore utilisé sa fenêtre à la main. Un autre système Unix, comme FreeBSD, demande une version de .NET 11 pour lui, et n'a pas été essayé.
- Sous Linux et macOS, **STOP** arrête aussitôt un programme finalisé qui a une fenêtre, sans proposer d'enregistrer.
- RUN et FINALIZE ont été testés avec des projets C#, Python et Rust. Les commandes pour Node.js et Java n'ont pas été essayées depuis RUN. Une application pour téléphone ne peut pas être finalisée.
- Les programmes que Claude Code écrit à partir des 35 exemples de maquette n'ont pas été testés.
- Un projet importé contient du code que quelqu'un d'autre a pu écrire : ne le lancez que si vous faites confiance à son auteur.
- Le dépôt GitHub doit déjà exister : MCPSoftMaker ne le crée pas.
- Un conflit de synchronisation n'est jamais forcé : l'échange est annulé et le conflit doit être résolu dans un éditeur.
- Le design n'est pas relu à partir du code source. Les changements faits dans le code n'apparaissent pas dans l'interface.
- Les projets C#, Django, Flask, FastAPI, React, Express, Swing et Spring Boot, Tkinter, PySide6, Electron, la version de bureau d'Avalonia mobile, la PWA, Expo et les projets Rust ont été compilés ou testés. La fenêtre Kivy et le projet Android Java n'ont pas encore été lancés.
- Les Dockerfiles et les workflows GitHub Actions n'ont pas encore été lancés.
- Aucune application n'a encore été installée sur un téléphone. Le code Android, iPhone et MAUI mobile se compile, mais les paquets à installer n'ont pas été créés.
- .NET MAUI pour ordinateur a été compilé et démarré sous Windows, pas sur un Mac.
- Les agents ont été testés avec des serveurs Claude et Ollama simulés, pas avec les vrais services.
- Un petit modèle entraîné imite le style de vos textes : il ne connaît aucun fait. Les modèles multimodaux sont utilisés par Ollama, pas créés.
- Une prévision n'est pas un conseil financier.
- Le serveur REST ne répond qu'à l'ordinateur local et n'a pas de connexion par compte. Ajoutez-en une, avec HTTPS, avant de le publier.
- Les bases de données sur serveur sont décrites dans le design ; Claude Code écrit la connexion.

## Stockage et sécurité

Les espaces de travail sont enregistrés dans `softmaker.db` (SQLite), dans le dossier des données :

| Système | Dossier des données |
| --- | --- |
| Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Linux et autres Unix | `~/.local/share/MCPSoftMaker` |
| macOS | `~/Library/Application Support/MCPSoftMaker` |

Définissez `MCPSOFTMAKER_DB` pour utiliser un autre fichier. Les programmes C# et Rust finalisés sont dans le dossier `apps` à côté. N'écrivez jamais de mot de passe dans une demande ou une source de données : rien n'y est chiffré. Le design est aussi écrit dans `.softmaker/DESIGN.md`, dans le projet, donc il est envoyé vers son dépôt GitHub.

## Structure

- `src/MCPSoftMaker.Core` : métadonnées, fichiers des projets, paquets, exécution, applications, modèles, agents, finance, Git, éditeurs et Claude Code. `Portable` et `Templates` contiennent le code copié dans les projets.
- `src/MCPSoftMaker` : interface Avalonia, et serveur MCP avec `--mcp`.
- `Examples` : un dossier par exemple, copié à côté du programme.
- `Install` : l'installateur graphique de type assistant pour Windows, Linux et macOS.
- `WebServer` : un site web en C# Razor pour vendre MCPSoftMaker, pour un serveur Windows ou Linux.
- `Documents` : les documents en onze langues, un dossier par traduction. `python build.py` écrit leurs fichiers PDF.
- `tests/MCPSoftMaker.Tests` : noyau, paquets, interface (souris simulée), serveur MCP, code généré et exemples. `Screenshots.cs` redessine les images des guides.

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

Les `GeneratedCodeTests` et les `ExampleRunTests` compilent et lancent de vrais projets, et prennent plusieurs minutes. Les seconds demandent Python 3, et Rust pour ses exemples. GitHub Actions lance tous les tests sous Windows, Linux et macOS. Pour les tests rapides seulement, ajoutez `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`.
