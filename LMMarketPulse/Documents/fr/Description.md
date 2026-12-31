# LM Market Pulse : description

*[English](../Description.md) · [Guide d'utilisation](UserGuide.md)*

LM Market Pulse est une application de bureau qui explore et prévoit des séries de marché. Une seule fenêtre réunit l'historique des cours, douze modèles de prévision, les actualités financières avec une note de sentiment, et les données économiques américaines. Tout ce qu'elle télécharge est gardé dans une base locale : vos séries restent disponibles hors ligne.

> Les prévisions sont des estimations destinées à l'exploration. Ce ne sont ni des conseils en investissement, ni une garantie de performance future.

![La page PRIX : modèles, cours et prévision](../images/forecasting.fr.png)

## Trois pages, un instrument

| Page | À quelle question elle répond |
| --- | --- |
| **PRIX** | Comment le cours a-t-il évolué, et où les modèles le voient-ils aller ? |
| **ACTUALITÉS** | Qu'a-t-on écrit sur l'instrument quand son cours a bougé ? |
| **ENTREPRISES** | Quelles données économiques, quels dividendes et quels splits entourent le cours ? |

La fenêtre s'ouvre avec une hauteur réduite, adaptée aux petits écrans, et toutes les sections restent accessibles. L'interface existe en français et en anglais : les boutons **FR** et **EN** la changent à tout moment.

## PRIX : douze modèles à comparer

Choisissez un indice, une action, une matière première, un métal ou une cryptomonnaie, et un historique d'un mois à toutes les données disponibles. Sélectionnez ensuite un ou plusieurs modèles et un horizon de 1 à 24 périodes.

| Famille | Modèles |
| --- | --- |
| Tendance et lissage | Régression linéaire, moyenne mobile, EMA, lissage exponentiel de Holt, ARIMA (1,1,0) |
| Indicateurs techniques | Stochastique, MACD, RSI, Ichimoku, DMI, ADX |
| Apprentissage automatique | Chronos-Bolt-Tiny, qui tourne sur votre ordinateur |

Le graphique montre les cours en ligne, en barres OHLC ou en chandeliers. **RÉSULTAT** donne la valeur de chaque modèle, leur moyenne et leur degré d'accord.

![Les mêmes cours en chandeliers](../images/candlestick.fr.png)

## Des graphiques qui se lisent à la verticale

Sur les trois pages, le graphique des cours et celui du dessous partagent le même axe de temps. Le volume d'un jour se trouve toujours exactement sous le cours de ce jour.

Une ligne verticale sépare les cours connus de la prévision. Après elle, un fond légèrement plus foncé et l'étiquette **PRÉVISION** marquent les valeurs qui ne sont qu'estimées, sans couvrir la courbe.

## ACTUALITÉS : les titres sur le cours

La partie gauche liste les actualités financières mondiales. La partie droite place les actualités sur le cours de l'instrument, en points : rouges pour les actualités de l'instrument, gris pour celles du monde. Chaque titre a une note de −10 à +10. Une courte prévision, moyenne de quatre modèles, prolonge le cours.

![La page ACTUALITÉS : le monde à gauche, l'instrument à droite](../images/news.fr.png)

## ENTREPRISES : le contexte économique

La partie gauche liste des données économiques américaines : inflation, emploi, taux d'intérêt, production et commerce extérieur. Elles viennent d'agences officielles, sans clé. La partie droite les montre sur le cours de l'instrument, avec ses dividendes et ses splits.

![La page ENTREPRISES : données économiques, cours et dividendes](../images/corporate.fr.png)

## Données, technologie et limites

Les cours viennent de Yahoo Finance, avec Binance en secours pour la plupart des cryptomonnaies. Les données économiques viennent du BEA, du BLS, du Census Bureau, de la Réserve fédérale et de la Fed de New York, avec FRED en secours. Les actualités viennent de Google News. Aucun compte et aucune clé ne sont nécessaires.

Un [installateur](../../Installation/README.fr.md) pour chaque système, Windows, Linux et macOS, met LM Market Pulse sur votre ordinateur sans .NET ni droits d'administrateur.

LM Market Pulse est écrit en C# avec .NET 11, Avalonia, LiveCharts et SQLite.

- Les notes des titres viennent d'une liste de mots, pas d'un modèle de langage, sauf si vous ajoutez un modèle ONNX compatible. Elles peuvent être fausses.
- Les données peuvent être en retard ou incomplètes, selon les fournisseurs.
- Les cours déjà enregistrés ne sont pas ajustés après un split.
