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

## 5. Exporter le résultat

L'Exploitation montre les tables validées.

1. Dans le cadre de toutes les tables, cliquez sur **BASE DE DONNÉES**, **XML**, **JSON** ou **CSV** pour les obtenir dans un seul fichier.
2. Ou ouvrez l'onglet d'une table et utilisez ses propres boutons.

![La page Exploitation](../images/exploitation.fr.png)

Un fichier SQLite s'ouvre dans la plupart des outils de base de données. Un fichier CSV s'ouvre dans un tableur.

## 6. En cas de problème

| Ce que vous voyez | Que faire |
| --- | --- |
| La réponse ne contient aucune table | Ce ne sont pas des données JSON ou XML. Vérifiez l'adresse dans un navigateur. |
| HTTP 401 ou 403 | Le service demande une clé. Ajoutez-la dans les **En-têtes**. |
| La requête s'arrête après 30 secondes | Demandez moins de données avec les paramètres. |
| L'Exploitation n'a aucune table validée | Cliquez sur **VALIDATION** dans la Transformation. |
| Sous Windows, SQLite ne se charge pas | Installez le [Visual C++ Redistributable](https://aka.ms/vs/17/release/vc_redist.x64.exe), puis redémarrez. |
