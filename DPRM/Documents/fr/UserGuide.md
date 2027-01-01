# DPRM : guide d'utilisation

*[English](../UserGuide.md) · [Description](Description.md)*

Ce guide va du premier démarrage au fichier exporté. L'exemple utilise le service de test gratuit `jsonplaceholder.typicode.com`, qui ne demande pas de clé.

## 1. Installer et démarrer DPRM

Prenez l'installateur de votre système dans [DPRM/Installation](../../Installation/README.fr.md) : un seul fichier pour Windows, Linux ou macOS, sans .NET ni droits d'administrateur. Choisissez votre langue, cliquez sur **Installer**, puis démarrez DPRM depuis votre bureau.

Votre navigateur ouvre DPRM tout seul. Depuis le code source, avec le SDK .NET 11 et à la racine du dépôt :

```
dotnet run --project DPRM\GBNews_PRJ1.csproj
```

L'adresse est `http://localhost:5167`. La base de données est créée au premier démarrage.

## 2. Créer un compte et un espace de travail

1. Cliquez sur **Créer un compte**. Le mot de passe demande au moins 8 caractères, avec une majuscule, une minuscule et un chiffre.
2. Choisissez la langue avec **FR** ou **EN**, en haut de la page.
3. Dans la colonne de gauche, tapez le nom d'un espace puis cliquez sur **AJOUTER**. Un nom compte de 4 à 15 lettres, chiffres, `-` ou `_`.
4. Cliquez sur un espace pour l'activer. **SUPPRIMER L'ESPACE** efface l'espace actif et ses données.

Sur une version de développement, **Connexion de test automatique** ouvre un espace `TEST` sans mot de passe. Ne mettez jamais une telle version en ligne.

## 3. Acquérir des données

Cliquez sur **NOUVELLE REQUÊTE** et remplissez la requête.

![Le formulaire d'une requête](../images/request.fr.png)

| Champ | Ce qu'il faut écrire | Exemple |
| --- | --- | --- |
| **Nom** | Un nom court ; il commence le nom de chaque table | `USERS` |
| **URL HTTP(S)** | L'adresse de l'API | `https://jsonplaceholder.typicode.com/users` |
| **Méthode** | GET pour lire des données | `GET` |
| **En-têtes** | Un `nom:valeur` par ligne, par exemple pour une clé | `Accept:application/json` |
| **Paramètres** | Les paramètres ajoutés à l'adresse | `limit=50` |
| **Clés de validation, de début et de fin** | Des notes gardées avec la requête ; elles ne changent pas l'exécution | |

Cliquez sur **ENREGISTRER**, puis sur **EXÉCUTER** sur la ligne de la requête. **TOUT EXÉCUTER** lance toutes les requêtes : jusqu'à quatre en même temps quand elles sont toutes en GET.

Le résultat apparaît sous les requêtes, avec un onglet par table et le statut HTTP de chaque requête. Une nouvelle exécution le remplace.

![Les requêtes et les tables de la dernière exécution](../images/tables.fr.png)

## 4. Transformer les tables

Cliquez sur **TRANSFORMATION**. Vous travaillez sur une copie : les données acquises ne changent pas.

- **Renommer** : cliquez sur **RENOMMER** près des onglets pour la table, ou sous le nom d'un champ.
- **Calculer** : cliquez sur **FONCTION** sous un champ, choisissez le calcul et, pour garder l'original, écrivez le nom d'un nouveau champ.
- **Agir sur la table** : cliquez sur **FONCTION** près des onglets pour la filtrer, la trier, la regrouper ou la croiser.
- **Supprimer** : cochez des lignes, des champs ou **Supprimer la table**, puis cliquez sur **TRANSFORMER**.

![Une fonction sur une table](../images/function.fr.png)

### Exemple : la ville de chaque utilisateur

1. Ouvrez l'onglet `USERS / MAIN` et cliquez sur **FONCTION** près des onglets.
2. Choisissez le croisement avec une table qui garde seulement les lignes communes.
3. Comme champ, prenez `address`. Comme seconde table, prenez `USERS / address`, et comme champ de celle-ci, `KEY_LINK_ID`.
4. Cliquez sur **APPLIQUER**. Un nouvel onglet contient chaque utilisateur avec sa rue et sa ville.

Si vous exécutez de nouveau les requêtes, DPRM garde vos tables modifiées et signale que des données plus récentes existent. **RECHARGER L'ACQUISITION** repart des nouvelles données, et vos modifications sont perdues.

Quand les tables sont prêtes, cliquez sur **VALIDATION**.

## 5. Utiliser vos propres fichiers

Dans **TRANSFORMATION**, ouvrez **JEUX DE DONNÉES** et cliquez sur **IMPORTER…**.

1. Choisissez un ou plusieurs fichiers CSV, TSV, JSON, JSONL, XML, TXT ou MD. La première ligne d'un fichier CSV ou TSV doit nommer les colonnes.
2. Pour un fichier de texte, choisissez une ligne pour tout le fichier, pour chaque ligne ou pour chaque morceau. Cliquez sur **IMPORTER**.

Chaque table montre ses champs avec leur type, les cellules remplies et le contenu. **PRÉPARER…** propose ensuite trois travaux : répartir les lignes entre apprentissage, validation et test, découper un long texte en morceaux, ou remplir les cellules vides.

![La page JEUX DE DONNÉES](../images/datasets.fr.png)

## 6. Créer ou ajouter un modèle d'IA

Ouvrez **MODÈLES D'IA**. Les modèles que vous créez vous-même ne demandent aucune installation.

1. Sous **Créer un modèle**, cliquez sur **CRÉER…** et choisissez le but : un nombre à prédire, une catégorie, des groupes ou des réponses.
2. Choisissez la table et les champs. Pour un trieur de textes, donnez le champ du texte et celui de la bonne catégorie. Il faut au moins 20 exemples différents ; plusieurs centaines donnent un meilleur résultat.
3. Donnez un nom et cliquez sur **CRÉER**. La page suit le travail, puis montre la qualité sur les lignes mises de côté.

![L'assistant qui crée un modèle](../images/ai-create.fr.png)

Pour un modèle de langage (LLM), installez [Ollama](https://ollama.com/download), puis cliquez sur **OUVRIR LE CATALOGUE…** et cochez un ou plusieurs modèles. **Ajouter un fichier de modèle** prend un fichier .onnx, .gguf ou .model, depuis votre ordinateur ou une adresse. **Un autre serveur** relie LM Studio, Jan, llama.cpp ou un service en ligne.

## 7. Appliquer un modèle à une table

1. Dans **TABLES**, cliquez sur **MODÈLE D'IA…** près des onglets, ou sur **IA** sous un champ.
2. Cochez un ou plusieurs modèles, puis cliquez sur **SUIVANT**.
3. Cochez les champs qu'ils lisent. Pour un modèle de langage, écrivez la consigne, par exemple *Ce commentaire est-il satisfait ou mécontent ? Réponds par un mot.*
4. Nommez le nouveau champ, ou laissez vide pour prendre le nom du modèle. Avec un modèle de langage, plusieurs noms séparés par des virgules donnent plusieurs réponses en un seul passage.
5. Cliquez sur **ESSAYER SUR 5 LIGNES**. Quand les réponses sont bonnes, rouvrez l'assistant et cliquez sur **APPLIQUER**.

![L'assistant d'IA](../images/ai-apply.fr.png)

Le travail continue pendant que vous utilisez les autres pages, et **ARRÊTER** l'interrompt. Si vous changez la table entre-temps, le résultat va dans une nouvelle table et rien n'est perdu.

## 8. Exporter le résultat

L'Exploitation montre les tables validées.

1. Dans le cadre de toutes les tables, cliquez sur **BASE DE DONNÉES**, **XML**, **JSON** ou **CSV** pour les obtenir dans un seul fichier.
2. Ou ouvrez l'onglet d'une table et utilisez ses propres boutons.

![La page Exploitation](../images/exploitation.fr.png)

Un fichier SQLite s'ouvre dans la plupart des outils de base de données. Un fichier CSV s'ouvre dans un tableur.

## 9. En cas de problème

| Ce que vous voyez | Que faire |
| --- | --- |
| La réponse ne contient aucune table | Ce ne sont pas des données JSON ou XML. Vérifiez l'adresse dans un navigateur. |
| HTTP 401 ou 403 | Le service demande une clé. Ajoutez-la dans les **En-têtes**. |
| La requête s'arrête après 30 secondes | Demandez moins de données avec les paramètres. |
| L'Exploitation n'a aucune table validée | Cliquez sur **VALIDATION** dans la Transformation. |
| Ollama n'est pas installé | Installez-le depuis ollama.com/download, puis rouvrez MODÈLES D'IA. Vos propres modèles fonctionnent sans lui. |
| Les réponses d'un modèle sont fausses | Donnez-lui plus d'exemples, ou une consigne plus précise avec la liste des réponses permises. |
| Sous Windows, SQLite ne se charge pas | Installez le [Visual C++ Redistributable](https://aka.ms/vs/17/release/vc_redist.x64.exe), puis redémarrez. |
