# OmniAI Studio

*Langues : [English](README.md) · **Français***

**OmniAI Studio est un atelier de bureau pour les projets d'IA locaux.** Organisez votre travail en
projets, discutez avec des modèles locaux (texte et vision), choisissez des modèles dans un catalogue,
préparez des jeux de données, transcrivez de l'audio, générez des images et créez vos propres modèles — sur votre machine, avec
**Ollama**, **ComfyUI** et **Whisper.net** en local. Multiplateforme, en C# avec Avalonia et .NET 11, en
français et en anglais.

![L'écran Projets](Documents/images/projects.fr.png)

## Documents

| Document | Français | English |
| --- | --- | --- |
| Description, 3 à 4 pages | [Page](Documents/fr/Description.md) · [PDF](Documents/fr/Description.pdf) | [Page](Documents/Description.md) · [PDF](Documents/Description.pdf) |
| Guide d'utilisation, 4 pages | [Page](Documents/fr/UserGuide.md) · [PDF](Documents/fr/UserGuide.pdf) | [Page](Documents/UserGuide.md) · [PDF](Documents/UserGuide.pdf) |
| Installation | [Page](Installation/README.fr.md) | [Page](Installation/README.md) |
| Présentation | [PowerPoint](OmniAIStudio_Description_FR.pptx) · [PDF](OmniAIStudio_Description_FR.pdf) | [PowerPoint](OmniAIStudio_Description_EN.pptx) · [PDF](OmniAIStudio_Description_EN.pdf) |

## Installer

Un seul fichier installe OmniAI Studio, sans .NET ni droits d'administrateur :
[Windows](Installation/WINDOWS/OmniAIStudioSetup.exe) ·
[Linux x64](Installation/LINUX/OmniAIStudioSetup) ·
[macOS puce Apple](Installation/MACOS/OmniAIStudioSetup-AppleSilicon) ·
[macOS Intel](Installation/MACOS/OmniAIStudioSetup-Intel).
La [page d'installation](Installation/README.fr.md) explique chaque étape, les mises à jour et la suppression.

## La fenêtre

La fenêtre est une barre d'onglets — **Projets**, **Chat et vision**, **Modèles**, **Jeux de données**,
**Audio**, **Génération d'images**, **CRÉATION** — sous un en‑tête bleu nuit qui contient le projet actif et les boutons **FR** /
**EN**. La langue change aussitôt et reste mémorisée. Les projets, téléchargements et jeux de données
fonctionnent **sans** Ollama ni ComfyUI.

## Projets

Un projet est un espace de travail autonome : un dossier local avec sa propre base `project.sqlite3`
et un *datalake* de sous‑dossiers pour les modèles, les jeux de données, les points de contrôle et
les sorties. Depuis l'onglet **Projets**, vous pouvez :

- ouvrir un **projet récent** depuis la liste déroulante, ou pointer OmniAI vers n'importe quel
  dossier contenant un `project.sqlite3` ;
- créer un **nouveau projet** par son nom — OmniAI construit le dossier, la base et l'arborescence du
  datalake.

Tout ce que vous téléchargez ou importez ensuite est rangé dans le projet actif : vos différents
chantiers restent séparés.

## Chat et vision — discuter avec un modèle local

- **DÉMARRER OLLAMA** lance le serveur local et liste ses modèles ; **ARRÊTER** arrête le serveur que le
  programme a lancé. Aucune commande à taper.
- Choisissez un modèle, tapez une question et cliquez sur **ENVOYER**. La conversation garde son contexte
  jusqu'à **EFFACER LA CONVERSATION** ou la fermeture du programme.
- Pour un modèle qui lit les images, ajoutez‑en une (20 Mo au plus) avec **CHOISIR UNE IMAGE…**.

![Chat et vision : Ollama démarré avec un bouton, et une réponse](Documents/images/chat.fr.png)

**CONFIGURATION…** ouvre une fenêtre avec :

- le serveur : Ollama, ou un serveur compatible (LM Studio, Jan, GPT4All, llama.cpp, les services OpenAI et
  Mistral), son adresse, le chemin du programme Ollama et un démarrage automatique ;
- les réponses : rôle de l'assistant, température, variété des mots (top‑p), longueur du contexte et de la
  réponse ;
- douze autres modèles qu'Ollama installe avec un bouton, des micro‑modèles Phi de Microsoft aux modèles
  vision.

![Configuration : le serveur et les réponses](Documents/images/configuration.fr.png)

![Configuration : d'autres modèles pour Ollama](Documents/images/configuration-models.fr.png)

## Modèles — un catalogue avec installation guidée

**OUVRIR LE CATALOGUE…** propose **18 fichiers** : cinq micro‑modèles Phi de Microsoft, et des modèles
d'Alibaba, Meta, Google, Hugging Face, OpenAI (Whisper) et Nomic AI. Chacun indique sa taille, la mémoire
nécessaire, sa licence et son usage. **AJOUTER AU PROJET** télécharge le fichier, vérifie son SHA‑256 et, si
vous le voulez, l'ajoute à Ollama pour le chat.

![Le catalogue : Microsoft Phi, Qwen, Llama, Gemma, Whisper…](Documents/images/catalog.fr.png)

Un autre fichier (`.gguf`, `.onnx`…) se télécharge depuis son adresse, avec un SHA‑256 optionnel. Un
téléchargement interrompu reprend où il s'était arrêté.

![Les modèles du projet actif](Documents/images/models.fr.png)

## Jeux de données

Copie un fichier ou un dossier entier dans le projet. Chaque réglage est expliqué sous son champ :

- types de fichiers, sous‑dossiers, et doublons ignorés même sous un autre nom ;
- une collection et une description, gardées dans `dataset.json` ;
- textes découpés en morceaux, avec leur taille et leur recouvrement, écrits dans `chunks.jsonl` ;
- part de fichiers mis de côté pour la validation et le test.

![Jeux de données : quoi importer et où le ranger](Documents/images/datasets.fr.png)

![Jeux de données : les fichiers importés et un aperçu](Documents/images/datasets-files.fr.png)

## Audio — transcription

Transcrit un enregistrement en local avec **Whisper.net**, sur le processeur, sans appel réseau.

- Un modèle Whisper du projet, ou un nouveau pris dans le catalogue avec **OBTENIR UN MODÈLE…**.
- Tout fichier WAV, mono ou stéréo : il est converti automatiquement.
- Langue parlée, format du résultat (texte, texte avec les temps, sous‑titres SRT ou WebVTT), fils du
  processeur, température, mots utiles et traduction en anglais.
- Le résultat est enregistré dans le projet, ou ailleurs avec **ENREGISTRER SOUS…**.

![Audio : le modèle et l'enregistrement](Documents/images/audio.fr.png)

![Audio : les réglages et une transcription terminée](Documents/images/audio-result.fr.png)

## Génération d'images — avec ComfyUI

Décrivez une image et cliquez sur **GÉNÉRER** : le programme envoie le workflow, suit le dessin et enregistre
les images dans le projet. ComfyUI doit tourner sur votre ordinateur ou sur le réseau.

- **VÉRIFIER LA CONNEXION** teste l'adresse et liste les modèles d'image.
- Le workflow texte vers image du programme, ou le vôtre, exporté avec *Export (API)*.
- Description, ce qu'il faut éviter, taille, nombre d'images, étapes, fidélité (CFG), changement de l'image
  (denoise), méthode (sampler), rythme (scheduler) et graine.

![Génération d'images : le serveur, le workflow et l'image](Documents/images/comfyui.fr.png)

![Génération d'images : les réglages du dessin](Documents/images/comfyui-settings.fr.png)

## CRÉATION — vos propres modèles

Cinq étapes — **scénario, données, entraînement, évaluation, utilisation** — mènent de vos fichiers à un
modèle terminé. L'entraînement se fait sur votre ordinateur, sans aucun réseau, et une partie des données est
mise de côté pour mesurer le résultat.

![CRÉATION : les huit types de modèles](Documents/images/creation.fr.png)

| Type | Apprend de | Donne |
| --- | --- | --- |
| **Rédacteur de textes (petit LM)** | Des textes, au moins 100 000 caractères | Un petit transformer qui continue un texte, lettre par lettre |
| **Trieur de textes** | CSV : texte, catégorie | La catégorie d'un texte, avec un degré de confiance |
| **Questions et réponses** | CSV : question, réponse | La réponse de la question la plus proche, ou « Je ne sais pas » |
| **Prévision d'un nombre** | CSV : colonnes au choix | Un nombre, avec de petits arbres de décision |
| **Groupes de textes** | CSV : texte | Le sujet d'un texte, sans catégories préparées |
| **Spécialiste d'un grand modèle (LLM)** | Un rôle et des exemples | Un modèle d'Ollama avec un seul métier ; il lit les images si le modèle le sait |
| **Modèle ONNX existant** | — | Les valeurs de tout fichier `.onnx` qui reçoit des nombres ou du texte |
| **Modèle combiné** | Un dessin | Plusieurs modèles qui n'en font qu'un |

![CRÉATION : la qualité mesurée et un essai](Documents/images/creation-evaluation.fr.png)

Un **modèle combiné** se dessine avec des boîtes et des liens : la réponse d'un modèle va au suivant, un mot sur
un lien choisit le chemin, et un **VOTE** garde la réponse la plus fréquente.

![CRÉATION : un trieur choisit entre un technicien et une liste de réponses](Documents/images/creation-combined.fr.png)

Chaque modèle est enregistré dans le projet avec sa fiche (usage, étiquettes, versions, qualité). Vous pouvez
l'essayer, le réentraîner sans perdre ce qu'il sait, ou le supprimer. Les autres programmes l'utilisent de trois
façons :

- un fichier **`.onnx`** standard, pour le rédacteur, le trieur, les nombres et les groupes ;
- un **serveur REST local**, ouvert à cet ordinateur seulement : `GET /models`, `POST /models/{nom}` ;
- **LE CRÉER DANS OLLAMA**, pour un spécialiste.

![CRÉATION : les modèles du projet](Documents/images/creation-use.fr.png)

## Technologies

- C# et .NET 11 ; Avalonia ; CommunityToolkit.Mvvm ;
- Entity Framework Core avec SQLite ;
- clients pour Ollama, ComfyUI et Whisper.net ;
- ONNX Runtime, pour les fichiers `.onnx`. L'entraînement lui-même n'utilise aucune autre bibliothèque.

La solution compte quatre projets d'application et un projet de tests.

## Compiler et lancer depuis le code source

Dans VS Code, lancez la tâche **OmniAI Studio: Run**, ou depuis la racine du dépôt :

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

Compilez la solution (qui contient aussi DPRM et LM Market Pulse) et lancez les tests :

```powershell
dotnet build OmniAIStudio.slnx
dotnet test OmniAIStudio.slnx
```

### Prérequis

- Le SDK .NET 11.
- [Ollama](https://ollama.com/download), pour le chat et la vision.
- ComfyUI sur le port 8188, pour la génération d'images.
- Un modèle GGML Whisper et, sous Windows, le Microsoft Visual C++ Redistributable x64, pour la transcription.

## Projets (code)

- `src/OmniAI.Core` — modèles du domaine, DTO, contrats, et l'entraînement des modèles créés (`Creation`).
- `src/OmniAI.Data` — persistance EF Core / SQLite et création de l'espace de travail du projet.
- `src/OmniAI.Engines` — téléchargements HTTP reprenables avec vérification SHA‑256, les clients
  Ollama et ComfyUI, la transcription avec Whisper.net, ONNX Runtime et le serveur des modèles créés.
- `src/OmniAI.Desktop` — l'interface Avalonia et les ViewModels CommunityToolkit.Mvvm.
- `Installation` — les installateurs pour Windows, Linux et macOS.
- `tests/OmniAI.Data.Tests` — tests des projets, téléchargements, du catalogue, des jeux de données, de
  l'audio, des clients HTTP, des modèles créés, de leurs fichiers ONNX et de leur serveur, et des langues.

## Données des projets

Les nouveaux projets sont créés par défaut dans `%LOCALAPPDATA%\OmniAI Studio\Projects`. Chaque
projet contient une base `project.sqlite3` et un datalake :

```text
<projet>/
├── project.sqlite3
└── datalake/
    ├── raw_models/{llm,vision,audio,image-video,embeddings,other}/
    ├── datasets/
    ├── checkpoints/
    ├── created_models/<nom>/{card.json,README.md,<nom>.model,<nom>.onnx}
    └── outputs/
```

## Intégrations

- Par défaut, **Ollama** est contacté sur `http://127.0.0.1:11434/` et **ComfyUI** sur
  `http://127.0.0.1:8188/`. Les deux adresses se changent.
  Quand l'un refuse une requête, son explication s'affiche dans la fenêtre.
- **Le chat** conserve le contexte de la conversation jusqu'à son effacement ou la fermeture de
  l'application ; une image est envoyée une fois et reste dans la conversation.
- **Les téléchargements de modèles** acceptent toute adresse HTTP(S) (par exemple un `.gguf` ou
  `.onnx`) ; un SHA‑256 optionnel est vérifié avant l'ajout du fichier. Un téléchargement interrompu
  reprend avec la même URL et le même nom de fichier (fichiers inachevés en `.partial`).
- **La transcription** tourne sur le processeur, qui doit gérer AVX/AVX2.
- Les téléchargements, réponses et transcriptions s'annulent avec le bouton **ANNULER**.

## Limites actuelles

- L'échange avec ComfyUI est couvert par des tests avec un serveur simulé ; il n'a pas encore été essayé avec un
  vrai ComfyUI.
- Les conversations ne sont pas sauvegardées.
- Le contrat d'inférence LLamaSharp est défini dans Core, mais son adaptateur n'est pas encore implémenté.
- Un rédacteur de textes entraîné quelques minutes imite l'allure de ses textes ; il ne connaît aucun fait et
  écrit souvent des mots qui n'existent pas. Pour de vraies réponses, prenez un spécialiste d'un grand modèle.
