# LMMarketPulse

LMMarketPulse est une application de bureau multiplateforme d’analyse de
séries de marché, construite avec C#, .NET 11 et Avalonia. Elle permet de
saisir ou d’importer des données historiques, d’effectuer des prévisions,
d’analyser des indicateurs techniques, de consulter des actualités financières
et d’afficher les résultats sous forme de graphiques. Il s’agit d’un outil
d’exploration : les prévisions sont des estimations, pas des conseils en
investissement ni une garantie de performance future.

## Fonctionnalités actuelles

### Données de marché

- Téléchargement des historiques quotidiens depuis Yahoo Finance.
- Téléchargement de l’historique quotidien complet des cryptomonnaies depuis
  Yahoo Finance, avec les données publiques de Binance en secours pour la
  plupart d’entre elles.
- Recherche dans un catalogue intégré d’instruments : indices, actions,
  matières premières, métaux et cryptomonnaies.
- Choix d’une période : 1 mois, 3 mois, 6 mois, 1 an ou toutes les données
  disponibles.
- Affichage des données Close/valeur, OHLC et volume.
- Saisie manuelle d’une série séparée par des points-virgules, virgules,
  espaces, tabulations ou sauts de ligne.
- Calcul et affichage des variations en pourcentage des cours et volumes.
- Enregistrement local des données dans SQLite : seuls les jours manquants ou
  récents sont téléchargés, et l’historique local reste utilisable si le
  fournisseur est indisponible. La date la plus récente est alors affichée.

Le volume Yahoo d’une action représente un nombre de titres échangés ; celui
d’une cryptomonnaie est exprimé en USD. Les cours Binance sont ceux d’une seule
plateforme, en USDT, et sont enregistrés séparément. Les listes et
classements intégrés ne sont pas actualisés automatiquement.

### Prévisions

LMMarketPulse peut calculer un horizon de 1 à 24 périodes avec un ou plusieurs
des modèles suivants :

- Régression linéaire ;
- moyenne mobile ;
- EMA ;
- Stochastic ;
- MACD ;
- RSI ;
- Ichimoku ;
- DMI ;
- ADX ;
- lissage exponentiel double de Holt ;
- ARIMA (1,1,0) ;
- Chronos-Bolt-Tiny avec inférence ONNX.

Les prévisions peuvent être calculées à partir des observations absolues ou
des variations successives en pourcentage. En mode pourcentage, les variations
projetées sont ramenées au dernier cours et les cours doivent être strictement
positifs.

Les modèles techniques tels que Stochastic, Ichimoku, DMI et ADX peuvent
nécessiter des données OHLC complètes provenant d’un fournisseur plutôt qu’une
série saisie manuellement composée uniquement de cours de clôture. L’interface
vérifie les nombres d’observations et les paramètres avant le calcul.

La vue de résultats peut présenter les projections de chaque modèle, la moyenne
des modèles sélectionnés, la dynamique projetée, les informations sur les
modèles et les détails de calcul.

### Chronos-Bolt-Tiny ONNX

L’option Chronos-Bolt-Tiny utilise un export communautaire ONNX quantifié et
retourne le quantile médian (`q50`). L’application télécharge le modèle lors de
sa première utilisation, vérifie sa taille et son empreinte SHA-256 configurées,
puis le conserve dans le cache local. La disponibilité et les conditions de
licence de l’export doivent être vérifiées indépendamment avant toute
utilisation.

### Actualités et analyse de sentiment

- Actualisation des actualités financières mondiales depuis le flux RSS de
  Google News.
- Affichage de la date/heure de publication, de la source, du sous-jacent
  détecté, du titre et du sentiment.
- Chargement des actualités propres à un instrument dans l’espace News.
- Filtrage des points d’actualités mondiales, propres à l’instrument ou neutres
  sur le graphique de l’instrument.
- Filtre de sentiment dans les espaces NEWS et CORPORATE : seuls les points dont
  le score est compris entre les deux bornes choisies, par exemple de
  `-2.0 Negative` à `+1.2 Positive`, restent sur le graphique. Les points neutres
  exigent aussi de cocher **Neutral News** ou **Neutral Macro**.
- Analyse des titres avec une analyse lexicale déterministe ou un modèle ONNX
  de sentiment compatible.

Le score de sentiment est compris entre -10 (négatif) et +10 (positif). Le
résultat lexical de secours est identifié avec `(fallback)` et n’est pas un
grand modèle de langage.

Un modèle Microsoft.ML.OnnxRuntime optionnel peut être placé dans
`Models/news-sentiment.onnx` relativement au répertoire de sortie/déploiement
de l’application. L’intégration prend en charge une entrée tensorielle de
texte et une sortie flottante à 1, 2 ou 3 valeurs. Les sorties à trois valeurs
sont interprétées comme négatif/neutre/positif. L’architecture, le
prétraitement, le tokenizer, l’ordre des classes, la licence et les conditions
de redistribution du modèle doivent correspondre à l’export utilisé.

LMMarketPulse n’utilise aucun runtime Python pour l’analyse de sentiment.

### Graphiques et espace instrument

L’application peut afficher :

- les cours historiques et les lignes de prévision ;
- les cours en mode Close, barres OHLC ou chandeliers ;
- les volumes échangés ou agrégés et leurs variations en pourcentage ;
- les graphiques des indicateurs techniques ;
- une moyenne mobile configurable pour l’instrument ;
- les projections individuelles et la moyenne des modèles ;
- les actualités propres à un instrument superposées au graphique ;
- les news mondiales et propres à l’instrument dans l’espace News.

### Workspace CORPORATE

- bouton **CORPORATE** à droite de **NEWS** ;
- volet macroéconomique remplaçant les actualités mondiales : téléchargement
  depuis les organismes officiels américains (BEA, BLS, Census Bureau, Réserve
  fédérale, Fed de New York) sans clé d’API ou depuis Yahoo Finance, sélection
  d’une série, affichage local et sauvegarde des observations dans la base
  SQLite de l’application ;
- téléchargement global automatique à la première ouverture du workspace
  CORPORATE, relançable à tout moment avec le bouton toujours actif DOWNLOAD ALL,
  avec colonnes DATE & TIME, TYPE MACRO, VALUE et SENTIMENT MARKET ;
- le catalogue inclut plusieurs séries par catégorie pour Inflation, Labor,
  Monetary Policy, Interest Rate, Production et External Sector ; DOWNLOAD ALL
  télécharge et sauvegarde ces séries dans la base locale. La sélection d’une
  série absente du cache tente aussi son téléchargement individuel ;
- espace instrument avec graphique de cours, mais avec les actions
  corporatives à la place des news d’instrument ;
- téléchargement des dividendes et splits Yahoo Finance pour les instruments
  Yahoo, avec sauvegarde des actions dans SQLite ;
- les données de marché et actions en cache utilisent le mécanisme local commun
  à l’application ;
- l’espace instrument CORPORATE reprend les modes de graphique Line/OHLC/
  Candlestick, la moyenne mobile et le graphique de volume du workspace NEWS ;
  les actions corporatives de l’instrument sont affichées en points rouges ;
  les observations macroéconomiques disponibles sont affichées en points gris,
  à la date la plus proche dans le graphique. Les événements situés hors de la
  période affichée ne sont pas montrés.

### Sources des données

| Données | Source principale | Secours |
| --- | --- | --- |
| Indices, actions, matières premières, devises | Yahoo Finance | Historique local |
| Cryptomonnaies | Yahoo Finance | Historique local, puis Binance pour 14 des 20 cryptomonnaies |
| PIB, inflation PCE, commerce extérieur réel, exportations nettes | BEA | FRED |
| Inflation CPI, emploi, chômage | BLS, complété par DBnomics pour les années anciennes | FRED |
| Taux, inflation anticipée, bilan de la Fed, production industrielle, indice du dollar pondéré | Réserve fédérale | FRED |
| Taux cible de la Fed (depuis décembre 2008) | Fed de New York | FRED |
| Mises en chantier, balance commerciale | Census Bureau | FRED |
| Inscriptions hebdomadaires au chômage | FRED | Aucun |
| Dividendes et splits | Yahoo Finance | Historique local |
| Actualités | Google News RSS | Aucun |

Aucune de ces sources ne demande de clé ni d’inscription. Le BLS limite l’accès
sans clé à 25 demandes par jour ; l’application regroupe ses séries dans une
seule demande par actualisation.

### Limites connues

- Les cours déjà enregistrés ne sont pas réajustés après une division d’actions.
- Au-delà de 800 barres, les graphiques sont condensés en conservant les plus
  hauts et les plus bas. Les calculs utilisent toujours toutes les données.
- L’historique disponible dépend de chaque instrument : par exemple, depuis 2014
  pour Bitcoin et depuis 2017 pour Ethereum.

## Fichiers locaux et emplacements

LMMarketPulse utilise `Environment.SpecialFolder.LocalApplicationData`.

Sous Windows, le répertoire normal est :

```text
%LOCALAPPDATA%\LMMarketPulse\
```

Emplacements actuels :

- Base SQLite des données de marché :
  `%LOCALAPPDATA%\LMMarketPulse\market-data.sqlite3`
- Modèle Chronos-Bolt-Tiny :
  `%LOCALAPPDATA%\LMMarketPulse\Models\Chronos-Bolt-Tiny\model_quantized.onnx`
- Modèle optionnel d’analyse de sentiment :
  `Models/news-sentiment.onnx`, relativement à
  `AppContext.BaseDirectory`
- Journal d’un éventuel plantage :
  `%LOCALAPPDATA%\LMMarketPulse\LMMarketPulse-crash.log`

L’application crée le répertoire utilisateur et la base SQLite si nécessaire.
Le modèle Chronos est téléchargé dans le cache local lors de sa première
utilisation. Le modèle de sentiment est recherché séparément dans le répertoire
de sortie/déploiement et n’est pas placé dans le cache LocalApplicationData.

Sous macOS et Linux, `LocalApplicationData` est résolu vers l’emplacement
applicatif approprié à la plateforme.

## Structure du projet

- `MainWindow.axaml` et `MainWindow.axaml.cs` : interface Avalonia et flux
  applicatifs.
- `MarketData/` : clients Yahoo Finance, Binance et organismes officiels,
  catalogue d’instruments, chargement de l’historique, dépôt SQLite et structures
  des barres de marché.
- `Forecasting/` : modèles de prévision, intégration Chronos ONNX, présentation
  des graphiques et calculs d’indicateurs techniques.
- `NewsSentimentAnalyzer.cs` : analyse lexicale de secours et intégration ONNX
  optionnelle.
- `Documents/` : textes annexes du projet.
- `App.axaml` et `App.axaml.cs` : ressources Avalonia et démarrage.
- `LMMarketPulse.csproj` : configuration du projet et dépendances NuGet.

## Technologies

- C# et .NET 11 ;
- Avalonia 12 ;
- LiveChartsCore avec SkiaSharp pour Avalonia ;
- Microsoft.ML.OnnxRuntime ;
- Microsoft.Data.Sqlite ;
- Yahoo Finance, Binance, BEA, BLS, DBnomics, Census Bureau, Réserve fédérale,
  FRED et Google News RSS.

## Prérequis

- SDK .NET 11 ;
- accès Internet pour les sources de données ci-dessus et le
  téléchargement initial de Chronos-Bolt-Tiny ;
- prise en charge Avalonia et des dépendances natives/runtime de la plateforme.

## Compilation et exécution

Depuis la racine du dépôt :

```powershell
dotnet restore LMMarketPulse\LMMarketPulse.csproj
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

Pour compiler sans lancer l’application :

```powershell
dotnet build LMMarketPulse\LMMarketPulse.csproj
```

## Fiabilité et données

Les informations de marché peuvent être retardées, incomplètes ou affectées par
la disponibilité des fournisseurs et le comportement de leurs API. Yahoo
Finance, Binance, les organismes officiels, DBnomics, FRED, Google News et les
sources de modèles doivent être utilisés conformément à leurs conditions. Les
données mises en cache et les prévisions peuvent être anciennes ou incomplètes.

Les sorties des prévisions ne constituent pas des signaux de trading et ne
remplacent pas une analyse financière professionnelle. Les résultats de
sentiment sont exploratoires et peuvent être inexacts ; l’analyse lexicale de
secours n’est pas un modèle de langage.
