# DPRM : description

*[English](../Description.md) · [Guide d'utilisation](UserGuide.md)*

DPRM (Data Product Refined Management) récupère les données des API web et de vos fichiers, en fait des tables propres, les complète avec des modèles d'IA et les exporte pour vos applications. C'est une application web qui tourne sur votre ordinateur ou votre serveur. Chaque utilisateur se connecte et travaille dans des espaces privés.

![La page d'accueil de DPRM](../images/home.fr.png)

## À quoi sert DPRM

De nombreux services publient leurs données par une API web, mais la réponse est souvent un texte JSON à plusieurs niveaux qu'aucun tableur ne sait ouvrir. DPRM lit cette réponse, la découpe en tables liées, vous laisse les corriger sans écrire de programme, puis vous donne un fichier prêt à l'emploi.

| Étape | Ce que vous faites | Ce que vous obtenez |
| --- | --- | --- |
| **Acquisition** | Enregistrer des requêtes web et les exécuter | Une table par niveau de la réponse |
| **Transformation** | Renommer, calculer, filtrer, regrouper, croiser, supprimer, et appliquer des modèles d'IA | Des tables propres et enrichies, sans modifier les données acquises |
| **Exploitation** | Choisir un format | Une base SQLite, du XML, du JSON ou du CSV |

## Un écran, quatre zones

La page garde le même cadre à chaque étape. L'en-tête contient le compte, la langue et les trois étapes. La colonne de gauche choisit l'espace de travail. Le centre montre l'étape en cours, et le pied de page rappelle l'espace actif. Chaque zone défile séparément : les étapes et les espaces restent toujours visibles.

## Acquisition : toutes les tables de la réponse

Une requête a un nom, une adresse, une méthode (GET, POST, PUT ou DELETE), des en-têtes et des paramètres. On peut exécuter une seule requête, ou toutes ensemble. Chaque exécution remplace le résultat précédent : l'écran ne montre que les données actuelles.

Quand une réponse contient des données imbriquées, DPRM crée une table par niveau et les affiche sous forme d'onglets. Dans l'exemple ci-dessous, les utilisateurs donnent quatre tables : les utilisateurs, leurs adresses, les coordonnées des adresses et leurs entreprises. Le champ `KEY_LINK_ID` relie une table imbriquée à sa table parente.

![Les tables d'une réponse, une par onglet](../images/tables.fr.png)

## Transformation : préparer les données

La Transformation montre les mêmes onglets, sur une copie des données acquises. **RENOMMER**, **FONCTION** et **IA** sont à portée de clic sur chaque table et chaque champ. Cochez des lignes, des champs ou une table entière pour les supprimer.

![Les tables dans la Transformation](../images/transformation.fr.png)

| Fonctions sur un champ | Fonctions sur une table |
| --- | --- |
| Ajouter, soustraire, multiplier, diviser, arrondir | Filtrer les lignes, selon six conditions |
| Somme cumulée, moyenne mobile, différence avec la ligne précédente | Trier, supprimer les doublons, dupliquer la table |
| Majuscules, minuscules, retirer les espaces, remplacer un texte, convertir en nombre | Regrouper et résumer : nombre, somme, moyenne, minimum, maximum |
| Résultat dans le même champ ou dans un nouveau | Croiser avec une autre table, avec les lignes communes ou avec toutes les lignes |

**VALIDATION** envoie ensuite les tables à l'Exploitation.

## Modèles d'IA : un nouveau champ en trois étapes

Un calcul ne sait pas dire si un commentaire est satisfait, ni deviner un prix manquant. Un modèle d'IA, oui. Un assistant pose trois questions : quels modèles, quels champs ils lisent, et où va la réponse. Cochez plusieurs modèles pour les comparer côte à côte. Un essai sur cinq lignes montre les réponses avant tout changement.

![Un essai avec deux modèles : un avis et un prix](../images/ai-trial.fr.png)

| D'où vient le modèle | Ce qu'il sait faire | Ce qu'il demande |
| --- | --- | --- |
| **Créé à partir de votre table** | Prédire un nombre, trier des textes, trouver des groupes, répondre à des questions | Rien d'autre |
| **Un fichier**, .onnx ou .model | Ce pour quoi son auteur l'a formé | Rien d'autre |
| **Un modèle de langage (LLM)** du catalogue | Résumer, traduire, classer, extraire plusieurs valeurs d'un texte | Ollama, gratuit, ou un autre serveur |
| **Un spécialiste** | La même chose, avec votre rôle et vos exemples | Ollama ou un autre serveur |

Quand DPRM crée un modèle, il garde une ligne sur cinq de côté, puis vous dit en mots simples combien de fois le modèle a raison sur ces lignes.

![La page MODÈLES D'IA](../images/ai-models.fr.png)

## Jeux de données : vos propres fichiers

**JEUX DE DONNÉES** ajoute des fichiers CSV, TSV, JSON, JSONL, XML, TXT et MD à côté des données acquises. La page montre ce que chaque champ contient vraiment, et prépare les tables qui forment un modèle : répartition entre apprentissage, validation et test, longs textes découpés en morceaux, cellules vides remplies.

![La page JEUX DE DONNÉES](../images/datasets.fr.png)

## Exploitation : utiliser le résultat

On peut exporter toutes les tables dans un seul fichier, ou une seule table.

- **BASE DE DONNÉES** donne un vrai fichier SQLite, avec une table par onglet.
- **XML** et **JSON** donnent un fichier structuré.
- **CSV** donne un fichier, ou un ZIP avec un CSV par table.

![Les formats d'export, pour toutes les tables ou pour une seule](../images/exploitation.fr.png)

## Langues, technologie et limites

L'interface existe en français et en anglais. Les boutons **FR** et **EN** de l'en-tête la changent à tout moment, et le choix est mémorisé.

Un [installateur](../../Installation/README.fr.md) pour chaque système, Windows, Linux et macOS, met DPRM sur votre ordinateur sans .NET ni droits d'administrateur.

DPRM est écrit en C# avec .NET 11, ASP.NET Core Razor Pages, ASP.NET Core Identity, Entity Framework Core, SQLite et ONNX Runtime.

- Une table contient jusqu'à 50 000 lignes. L'écran montre les 100 premières ; les exports les contiennent toutes.
- Une réponse contient jusqu'à 2 millions de caractères, et une requête s'arrête après 30 secondes.
- Les requêtes POST et PUT sont envoyées sans contenu.
- Un modèle d'IA peut se tromper : lisez ses réponses avant de les utiliser. Avec un serveur en ligne, les valeurs des champs choisis quittent votre ordinateur.
- Les en-têtes des requêtes, clés d'API comprises, sont enregistrés sans chiffrement dans la base locale. Ne partagez pas le dossier `App_Data`.
