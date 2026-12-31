# OmniAI Studio : description

*[English](../Description.md) · [Guide d'utilisation](UserGuide.md)*

OmniAI Studio est un atelier de bureau pour vos projets d'intelligence artificielle, sur votre propre ordinateur. Il discute avec des modèles locaux, les installe pour vous, prépare des jeux de données, transcrit des enregistrements, demande des images et crée vos propres modèles, et il range le tout dans des projets. Rien n'a besoin de quitter votre ordinateur.

![L'onglet Chat et vision](../images/chat.fr.png)

## Un projet, un dossier

Un projet est un dossier ordinaire. Il contient une base SQLite et une place pour chaque sorte de fichier : modèles, jeux de données, points de contrôle et résultats. Vous pouvez le copier, le sauvegarder ou le déplacer comme n'importe quel dossier.

| Onglet | Ce qu'il fait | Ce qu'il lui faut |
| --- | --- | --- |
| **Projets** | Crée et ouvre les projets | Rien |
| **Chat et vision** | Discute avec un modèle, aussi à propos d'une image | Ollama ou un serveur compatible |
| **Modèles** | Propose, télécharge et vérifie des modèles | Internet |
| **Jeux de données** | Copie, trie et découpe vos documents | Rien |
| **Audio** | Écrit ce qui est dit dans un enregistrement | Un modèle Whisper, dans le catalogue |
| **Génération d'images** | Dessine des images à partir d'un texte | ComfyUI |
| **CRÉATION** | Crée des modèles à partir de vos fichiers, et les combine | Rien ; Ollama pour les spécialistes |

## Chat : démarrer en un clic

**DÉMARRER OLLAMA** lance le serveur local et liste ses modèles ; il n'y a aucune commande à taper. La fenêtre **CONFIGURATION** choisit le serveur et règle les réponses : rôle de l'assistant, température, variété des mots, longueur du contexte et de la réponse. Elle propose aussi douze modèles qu'Ollama installe d'un seul bouton.

D'autres serveurs peuvent répondre à la place d'Ollama : LM Studio, Jan, GPT4All ou llama.cpp sur votre ordinateur, ou les services en ligne d'OpenAI et de Mistral. La fenêtre vous prévient quand un service reçoit vos messages.

![La configuration : d'autres modèles pour Ollama](../images/configuration-models.fr.png)

## Modèles : un catalogue qui vous guide

Le catalogue propose 18 fichiers : cinq micro-modèles de Microsoft (Phi), puis des modèles d'Alibaba, Meta, Google, Hugging Face, OpenAI (Whisper) et Nomic AI. Pour chacun, il indique la taille, la mémoire nécessaire, la licence et l'usage, avec des mots simples.

Un seul bouton télécharge le modèle dans le projet, vérifie son empreinte SHA-256 et l'ajoute à Ollama. Un téléchargement interrompu reprend où il s'était arrêté.

![Le catalogue de modèles](../images/catalog.fr.png)

## Données, audio et images : des réglages expliqués

Dans ces trois onglets, chaque réglage a une ligne qui dit ce qu'il fait et quelle valeur est habituelle.

- **Jeux de données** copie un fichier ou un dossier entier dans une collection. Il ignore les doublons, découpe les textes en morceaux pour une recherche ou un entraînement, et met des fichiers de côté pour la validation et le test.
- **Audio** lit tout fichier WAV, détecte ou utilise la langue parlée, traduit en anglais si vous le demandez, et écrit un texte, un texte avec les temps, ou des sous-titres SRT et WebVTT.
- **Génération d'images** envoie votre description avec sa taille, ses étapes, sa fidélité, sa méthode et sa graine, suit le dessin et enregistre les images dans le projet. C'est ComfyUI qui dessine. Un workflow prêt à l'emploi est fourni ; vous pouvez utiliser le vôtre.

![Les réglages d'une transcription et son résultat](../images/audio-result.fr.png)

## CRÉATION : vos propres modèles

Cinq étapes mènent de vos fichiers à un modèle terminé : scénario, données, entraînement, évaluation, utilisation. L'entraînement se fait sur votre ordinateur, et une partie des données est mise de côté pour mesurer honnêtement le modèle.

| Modèle | Ce qu'il fait | Les autres programmes l'utilisent par |
| --- | --- | --- |
| **Rédacteur de textes (petit LM)** | Continue un texte dans le style des vôtres | ONNX, serveur |
| **Trieur de textes** | Range un texte dans une catégorie | ONNX, serveur |
| **Questions et réponses** | Répond avec votre propre liste, ou dit qu'il ne sait pas | Serveur |
| **Prévision d'un nombre** | Trouve un prix ou une durée à partir des autres colonnes | ONNX, serveur |
| **Groupes de textes** | Trouve tout seul les sujets de vos textes | ONNX, serveur |
| **Spécialiste d'un grand modèle (LLM)** | Donne un rôle et des exemples à un modèle d'Ollama | Modèle d'Ollama, serveur |
| **Modèle ONNX existant** | Fait fonctionner un fichier .onnx fait ailleurs | Serveur |
| **Modèle combiné** | Réunit plusieurs modèles dans un dessin | Serveur |

Dans un modèle combiné, la réponse d'un modèle va au suivant, choisit lequel répond, ou compte comme un vote.

![Un modèle combiné : un trieur choisit entre un technicien et une liste de réponses](../images/creation-combined.fr.png)

## Langues, technologie et limites

L'interface existe en français et en anglais, avec les boutons **FR** et **EN** de l'en-tête. Des textes foncés sur des cartes claires, sous un en-tête bleu nuit, gardent chaque libellé lisible.

Un [installateur](../../Installation/README.fr.md) pour chaque système, Windows, Linux et macOS, met OmniAI Studio sur votre ordinateur sans .NET ni droits d'administrateur.

OmniAI Studio est écrit en C# avec .NET 11, Avalonia, Entity Framework Core, SQLite, Whisper.net et ONNX Runtime.

- Ollama et ComfyUI sont des programmes séparés, que vous installez vous-même.
- Les conversations ne sont pas enregistrées.
- Les réponses d'un petit modèle peuvent être fausses : vérifiez ce qui compte. Un rédacteur entraîné quelques minutes imite un style, mais ne connaît aucun fait.
- L'échange avec ComfyUI est couvert par des tests automatiques avec un serveur simulé ; il n'a pas encore été essayé avec un vrai ComfyUI.
