# LM Market Pulse

*Langues : [English](README.md) · **Français***

**LM Market Pulse est une application de bureau pour explorer et prévoir des séries de marché.**
Importez ou téléchargez des historiques de prix, lancez une douzaine de modèles de prévision et
d'indicateurs techniques, suivez l'actualité financière avec un score de sentiment, ajoutez des
données macroéconomiques américaines, et lisez le tout sous forme de graphiques interactifs.
Multiplateforme, en C# avec .NET 11 et Avalonia.

![Prévision de séries : modèles, prix importés et graphiques](Documents/images/forecasting.png)

> C'est un **outil d'exploration**. Les prévisions sont des estimations, pas un conseil en
> investissement ni une garantie de performance future ; les résultats de sentiment sont exploratoires
> et peuvent être inexacts.

## En bref

- Une douzaine de modèles de prévision, de la régression linéaire à un modèle de séries temporelles Chronos (ONNX).
- Des historiques quotidiens pour indices, actions, matières premières, métaux et cryptomonnaies, mis en cache localement.
- L'actualité financière avec un score de sentiment, tracée sur le graphique de l'instrument.
- Un espace **CORPORATE** avec des séries macroéconomiques américaines et des actions d'entreprise.
- Graphiques en ligne, OHLC et chandeliers, volumes, moyennes mobiles et indicateurs techniques.
- Tout fonctionne localement en SQLite ; **aucun runtime Python** n'est utilisé.

## Données de marché

- Historiques quotidiens depuis **Yahoo Finance** ; historiques complets de cryptos depuis Yahoo,
  avec **Binance** en secours pour la plupart des monnaies.
- Un catalogue intégré d'instruments (indices, actions, matières premières, métaux, cryptomonnaies)
  et un choix de période : 1, 3 ou 6 mois, 1 an, ou toutes les données disponibles.
- Vues Close/valeur, OHLC et volume, avec les variations en pourcentage des prix et des volumes.
- Saisie manuelle d'une série (valeurs séparées par points‑virgules, virgules, espaces, tabulations
  ou sauts de ligne).
- Stockage **SQLite** local : seuls les jours manquants ou récents sont téléchargés, et l'historique
  reste utilisable quand un fournisseur est indisponible.

## Prévisions

Un horizon de 1 à 24 périodes, à partir d'un ou plusieurs modèles :

- régression linéaire, moyenne mobile, EMA ;
- Stochastique, MACD, RSI, Ichimoku, DMI, ADX ;
- lissage exponentiel double de Holt, ARIMA (1,1,0) ;
- **Chronos‑Bolt‑Tiny** (export ONNX communautaire quantifié, téléchargé et vérifié par SHA‑256 à la première utilisation).

Les prévisions se calculent à partir de valeurs absolues ou de variations successives en pourcentage.
La vue des résultats montre la projection de chaque modèle, la moyenne des modèles sélectionnés, le
momentum projeté et le détail du calcul. Certains modèles techniques demandent des données OHLC
complètes plutôt qu'une série de clôtures saisie à la main.

## Actualité et sentiment

- Actualité financière mondiale depuis le flux RSS de Google Actualités, avec date, source,
  sous‑jacent détecté, titre et sentiment.
- Un score de sentiment de −10 (négatif) à +10 (positif), avec un filtre entre deux bornes choisies
  dans les espaces **NEWS** et **CORPORATE**.
- Titres analysés par une analyse lexicale déterministe (marquée `(fallback)`, ce n'est pas un modèle
  de langage) ou un modèle de sentiment ONNX compatible optionnel placé dans `Models/news-sentiment.onnx`.

## Espace CORPORATE

- Séries macroéconomiques américaines sans clé d'API, depuis les agences officielles (BEA, BLS,
  Census Bureau, Réserve fédérale, Fed de New York) ou Yahoo Finance, pour l'Inflation, l'Emploi, la
  Politique monétaire, les Taux, la Production et le Secteur extérieur. **DOWNLOAD ALL** les récupère
  et les stocke localement.
- Actions d'entreprise — dividendes et splits de Yahoo Finance — stockées en SQLite et affichées en
  points rouges sur le graphique de l'instrument ; les observations macro disponibles apparaissent en
  points gris.

## Sources de données

| Donnée | Source principale | Secours |
| --- | --- | --- |
| Indices, actions, matières premières, devises | Yahoo Finance | Historique local |
| Cryptomonnaies | Yahoo Finance | Historique local, puis Binance pour 14 des 20 monnaies |
| PIB, inflation PCE, commerce extérieur réel, exportations nettes | BEA | FRED |
| Inflation CPI, emploi, chômage | BLS (années anciennes via DBnomics) | FRED |
| Taux, inflation anticipée, bilan de la Fed, production industrielle, indice du dollar | Réserve fédérale | FRED |
| Taux cible de la Fed (depuis déc. 2008) | Fed de New York | FRED |
| Mises en chantier, balance commerciale | Census Bureau | FRED |
| Demandes d'allocations chômage hebdomadaires | FRED | — |
| Dividendes et splits | Yahoo Finance | Historique local |
| Actualité | Google Actualités RSS | — |

Aucune de ces sources ne demande de clé ni d'inscription. Les listes et classements intégrés ne sont
pas mis à jour automatiquement.

## Technologies

- C# et .NET 11 ; Avalonia 12 ;
- LiveChartsCore avec SkiaSharp ; Microsoft.ML.OnnxRuntime ; Microsoft.Data.Sqlite ;
- Yahoo Finance, Binance, BEA, BLS, DBnomics, Census Bureau, Réserve fédérale, FRED et Google Actualités RSS.

## Compiler et lancer

Depuis la racine du dépôt :

```powershell
dotnet restore LMMarketPulse\LMMarketPulse.csproj
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

Compiler sans lancer l'application :

```powershell
dotnet build LMMarketPulse\LMMarketPulse.csproj
```

**Prérequis :** le SDK .NET 11 ; un accès Internet pour les sources de données et le premier
téléchargement de Chronos‑Bolt‑Tiny ; les dépendances d'exécution d'Avalonia pour votre plateforme.

## Fichiers locaux

LM Market Pulse utilise `LocalApplicationData` (sous Windows, `%LOCALAPPDATA%\LMMarketPulse\`) :

- données de marché : `market-data.sqlite3` ;
- modèle Chronos : `Models\Chronos-Bolt-Tiny\model_quantized.onnx` ;
- modèle de sentiment optionnel : `Models/news-sentiment.onnx`, à côté de l'application ;
- journal de plantage : `LMMarketPulse-crash.log`.

## Limites connues

- Les prix déjà stockés ne sont pas réajustés après un split d'action.
- Au‑delà de 800 barres, les graphiques sont condensés (en gardant les valeurs les plus hautes et les
  plus basses) ; les calculs utilisent toujours toutes les données.
- L'historique disponible dépend de chaque instrument (par exemple Bitcoin depuis 2014, Ethereum depuis 2017).

## Fiabilité et données

Les informations de marché peuvent être différées, incomplètes ou affectées par la disponibilité des
fournisseurs. Utilisez Yahoo Finance, Binance, les agences officielles, DBnomics, FRED, Google
Actualités et les sources de modèles conformément à leurs conditions. Les prévisions ne sont pas des
signaux de trading et ne remplacent pas une analyse financière professionnelle.
