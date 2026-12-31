# OmniAI Studio : guide d'utilisation

*[English](../UserGuide.md) · [Description](Description.md)*

Ce guide va du premier projet à une discussion, un jeu de données, une transcription, une image et votre propre modèle.

## 1. Installer, démarrer et créer un projet

Prenez l'installateur de votre système dans [OmniAIStudio/Installation](../../Installation/README.fr.md) : un seul fichier pour Windows, Linux ou macOS, sans .NET ni droits d'administrateur. Choisissez votre langue, cliquez sur **Installer**, puis démarrez OmniAI Studio depuis votre bureau.

Depuis le code source, avec le SDK .NET 11 et à la racine du dépôt :

```
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

1. Acceptez l'avis, puis choisissez **FR** ou **EN** en haut à droite.
2. Dans **Projets**, tapez un nom et cliquez sur **CRÉER ET OUVRIR LE PROJET**.
3. Le nom du projet ouvert reste affiché en haut à droite. **OUVRIR LE DOSSIER** montre ses fichiers.

## 2. Obtenir un modèle

Ouvrez **Modèles** et cliquez sur **OUVRIR LE CATALOGUE…**.

![Le catalogue](../images/catalog.fr.png)

1. Cherchez par nom ou par usage, ou filtrez par famille.
2. Lisez la mémoire nécessaire. Pour un premier essai, *Qwen2.5 0.5B* ne pèse que 491 Mo ; pour de meilleures réponses, *Phi-4 mini* demande environ 4 Go de mémoire libre.
3. Laissez cochée la case sur Ollama, pour utiliser aussitôt le modèle dans le chat.
4. Cliquez sur **AJOUTER AU PROJET**. Si le téléchargement s'arrête, cliquez de nouveau : il reprend.

Pour un fichier absent du catalogue, le même onglet permet de télécharger un fichier depuis son adresse.

## 3. Discuter

Installez [Ollama](https://ollama.com/download) une seule fois. Ensuite, dans **Chat et vision** :

1. Cliquez sur **DÉMARRER OLLAMA** et choisissez un modèle dans la liste.
2. Tapez votre question et cliquez sur **ENVOYER**.
3. Pour une question sur une image, prenez un modèle qui lit les images, comme `gemma3:4b`, puis **CHOISIR UNE IMAGE…** (20 Mo au plus).
4. **EFFACER LA CONVERSATION** repart sans les messages précédents.

**CONFIGURATION…** change le serveur et les réponses.

![La fenêtre de configuration](../images/configuration.fr.png)

| Réglage | Conseil |
| --- | --- |
| **Rôle de l'assistant** | Une consigne pour toute la conversation, comme « réponds en trois phrases » |
| **Température** | 0,2 pour des faits, 0,8 ou plus pour des idées |
| **Contexte** | Plus long pour de longues conversations ; il prend plus de mémoire |
| **Démarrage automatique d'Ollama** | Épargne un clic chaque jour |

## 4. Préparer un jeu de données

![L'onglet Jeux de données](../images/datasets.fr.png)

1. Choisissez un **FICHIER…** ou un **DOSSIER…**, et les types de fichiers à garder.
2. Donnez le nom d'une collection, et décrivez d'où viennent les données.
3. Choisissez si les textes sont découpés en morceaux, et la part de fichiers pour la validation et le test.
4. Cliquez sur **IMPORTER**. Vos fichiers d'origine ne changent jamais. Les morceaux sont écrits dans `chunks.jsonl`.

## 5. Transcrire un enregistrement

1. Dans **Audio**, choisissez un modèle Whisper. **OBTENIR UN MODÈLE…** ouvre le catalogue : *small* est recommandé pour le français.
2. Choisissez un fichier WAV. Sa durée apparaît sous le champ.
3. Choisissez la langue parlée et le format du résultat, puis cliquez sur **TRANSCRIRE**.
4. **ENREGISTRER SOUS…** écrit le texte ou les sous-titres où vous voulez.

## 6. Dessiner une image

Démarrez ComfyUI avec au moins un modèle d'image. Dans l'onglet **Génération d'images**, cliquez sur **VÉRIFIER LA CONNEXION**, décrivez l'image, puis cliquez sur **GÉNÉRER**.

![Les réglages du dessin](../images/comfyui-settings.fr.png)

Gardez les valeurs par défaut pour une première image. Prenez 512 × 512 pour un modèle SD 1.5 et 1024 × 1024 pour SDXL. Pour retrouver la même image, décochez la graine aléatoire et gardez le même nombre.

## 7. Créer votre propre modèle

Ouvrez **CRÉATION** et suivez les cinq étapes avec **SUIVANT**. Exemple : un modèle qui trouve le sujet d'un message.

1. **Scénario** : choisissez *Trieur de textes*.
2. **Données** : choisissez un fichier CSV, puis **VÉRIFIER**. Une colonne contient les messages, une autre leur sujet. Plusieurs centaines de lignes donnent un modèle utile.
3. **Entraînement** : cliquez sur **DÉMARRER L'ENTRAÎNEMENT**. **ARRÊTER** l'annule ; pour le rédacteur de textes, il garde le meilleur modèle trouvé jusque-là.
4. **Évaluation** : lisez la part de réponses justes sur les exemples mis de côté, puis **ESSAYER** votre propre texte.
5. **Utilisation** : donnez un nom comme `TriMessages`, puis **AJOUTER AU PROJET**.

![L'évaluation d'un trieur de textes](../images/creation-evaluation.fr.png)

- **Un spécialiste** : choisissez un modèle d'Ollama, écrivez son rôle et quelques exemples. **LE CRÉER DANS OLLAMA** le rend aussi disponible dans le chat.
- **Un modèle combiné** : cliquez sur vos modèles pour ajouter leurs boîtes, puis tirez d'un point orange vers la boîte suivante. Sur un lien, écrivez le mot que la réponse doit contenir, ou `autre` pour les cas restants.
- **Plus tard** : **RÉENTRAÎNER OU MODIFIER** fait une nouvelle version qui garde les exemples précédents. **FICHE** montre les versions et comment interroger le modèle depuis un autre programme, après **DÉMARRER LE SERVEUR**.

## 8. En cas de problème

| Ce que vous voyez | Que faire |
| --- | --- |
| Ollama est introuvable | Donnez le chemin de `ollama.exe` dans **CONFIGURATION…** |
| La réponse est très lente | Choisissez un modèle plus petit, ou raccourcissez le contexte |
| La transcription se répète | Montez un peu la température, ou prenez un modèle plus grand |
| Un modèle créé se trompe souvent | Ajoutez des exemples, surtout là où il échoue, puis réentraînez-le |
| ComfyUI ne répond pas | Vérifiez qu'il tourne à l'adresse `http://127.0.0.1:8188` |
