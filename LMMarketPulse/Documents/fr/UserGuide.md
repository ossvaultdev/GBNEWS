# LM Market Pulse : guide d'utilisation

*[English](../UserGuide.md) · [Description](Description.md)*

Ce guide montre comment charger un cours, calculer une prévision, puis lire les actualités et les données économiques qui l'entourent.

## 1. Installer et démarrer l'application

Prenez l'installateur de votre système dans [LMMarketPulse/Installation](../../Installation/README.fr.md) : un seul fichier pour Windows, Linux ou macOS, sans .NET ni droits d'administrateur. Choisissez votre langue, cliquez sur **Installer**, puis démarrez LM Market Pulse depuis votre bureau. Il faut une connexion internet.

Depuis le code source, avec le SDK .NET 11 et à la racine du dépôt :

```
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

Acceptez l'avis au premier démarrage. **PRIX**, **ACTUALITÉS** et **ENTREPRISES**, en haut à droite, changent de page ; la page en cours est en blanc. **FR** et **EN** choisissent la langue, qui est mémorisée. Si une page est plus haute que la fenêtre, faites-la défiler ou agrandissez la fenêtre.

## 2. Charger un cours

Sur la page **PRIX**, dans la partie d'importation des cours :

1. Choisissez le **Marché**, par exemple *Dow Jones 30*.
2. Choisissez l'**Instrument**. Tapez un nom ou un symbole dans **Filtrer les instruments** pour raccourcir la liste.
3. Choisissez l'**Historique**, puis cliquez sur **Charger les cours**.

Le panneau **Données de la série** liste les valeurs : clôtures avec leur variation, OHLC et volumes. La fois suivante, seuls les jours manquants sont téléchargés. Vous pouvez aussi taper vos propres valeurs dans l'onglet **Saisie**, séparées par des espaces ou des points-virgules.

## 3. Calculer une prévision

![La page PRIX après un calcul](../images/forecasting.fr.png)

1. Tapez le nombre de périodes à prévoir, de 1 à 24.
2. Gardez l'option sur les variations de clôture pour travailler sur les changements en pourcentage, ou décochez-la pour travailler sur les cours eux-mêmes.
3. Cochez les modèles. Le champ sous chaque modèle contient ses réglages, par exemple `12;26;9` pour le MACD.
4. Cliquez sur **Calculer les prévisions**.

Chronos-Bolt-Tiny est téléchargé et vérifié à sa première utilisation. Certains modèles techniques demandent des données OHLC complètes, pas une série tapée à la main.

### Lire les graphiques

- **Ligne**, **OHLC** et **Chandeliers** changent le dessin des cours.
- La ligne verticale marque le dernier cours connu. Tout ce qui est dans la zone plus foncée, sous l'étiquette **PRÉVISION**, est estimé.
- Les onglets sous les cours montrent les volumes, leur variation ou un indicateur. Chaque valeur est exactement sous le cours du même jour.

### Lire les nombres

Cliquez sur **RÉSULTAT**. Chaque ligne donne un modèle avec ses réglages, puis sa valeur pour chaque période (+1, +2, +3…). La moyenne simple combine les modèles choisis. L'accord indique à quel point leurs variations vont dans le même sens : 100 % quand tous montent ou tous baissent, une valeur basse quand les modèles se contredisent et que la moyenne dit peu de chose.

![La fenêtre RÉSULTAT](../images/result.fr.png)

## 4. Suivre les actualités

Ouvrez **ACTUALITÉS**. **ACTUALISER** met à jour les actualités mondiales à gauche. À droite, choisissez le marché, l'instrument et l'historique, puis cliquez sur **CHARGER**.

![La page ACTUALITÉS](../images/news.fr.png)

| Réglage | Effet |
| --- | --- |
| **Actualités mondiales**, **Actualités de l'instrument** | Montre ou cache les points gris (monde) et les points rouges (instrument) |
| **Actualités neutres** | Montre aussi les titres sans direction nette |
| Plage de sentiment | Ne garde que les notes comprises entre les deux bornes |
| **Moyenne mobile** | Change la longueur de la courbe lissée |

La prévision de cette page utilise l'horizon de la page PRIX, soit 3 périodes par défaut.

## 5. Suivre les données économiques

Ouvrez **ENTREPRISES** et cliquez sur **TOUT TÉLÉCHARGER** pour obtenir les séries économiques ; la première fois est plus longue. Choisissez un type de données dans la liste pour filtrer le tableau. À droite, chargez un instrument : les points gris sont les données économiques, les points rouges sont les dividendes et les splits, listés aussi sous le graphique.

![La page ENTREPRISES](../images/corporate.fr.png)

## 6. En cas de problème

| Ce que vous voyez | Que faire |
| --- | --- |
| Les cours ne se téléchargent pas | Vérifiez la connexion et réessayez plus tard. Les cours enregistrés restent disponibles. |
| Google News refuse de répondre | Il limite les demandes répétées. Attendez quelques minutes avant d'**ACTUALISER**. |
| Un modèle ne donne pas de valeur | Ses réglages demandent plus de données. Choisissez un **Historique** plus long. |
| Les points manquent | Élargissez la plage de sentiment et cochez les actualités neutres. |

Vos données sont dans `%LOCALAPPDATA%\LMMarketPulse` sous Windows. Supprimez `market-data.sqlite3`, application fermée, pour repartir de zéro.
