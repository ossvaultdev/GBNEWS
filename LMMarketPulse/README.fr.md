# LM Market Pulse

*Langues : [English](README.md) · **Français***

**LM Market Pulse est une application de bureau pour explorer et prévoir des séries de marché.** Elle
réunit dans une seule fenêtre ce que l'on répartit d'habitude entre plusieurs outils : le
téléchargement d'historiques de prix, des prévisions statistiques et des indicateurs techniques, la
lecture d'actualités financières notées par sentiment, et le suivi de données macro‑économiques
américaines et d'actions sur titres — le tout tracé sous forme de graphiques interactifs. Elle est
multiplateforme, écrite en C# avec .NET 11 et Avalonia, et conserve toutes les données récupérées
dans une base SQLite locale : elle fonctionne donc aussi hors ligne. L'interface existe en
français et en anglais.

![Prévision de séries : prix importés, modèles sélectionnés et graphique prix/prévision en ligne](Documents/images/forecasting.fr.png)

> C'est un **outil d'exploration**. Les prévisions sont des estimations, pas des conseils en
> investissement ni une garantie de performance future ; les résultats de sentiment sont
> exploratoires et peuvent être inexacts.

## Documents

| Document | Français | English |
| --- | --- | --- |
| Description, 3 à 4 pages | [Page](Documents/fr/Description.md) · [PDF](Documents/fr/Description.pdf) | [Page](Documents/Description.md) · [PDF](Documents/Description.pdf) |
| Guide d'utilisation, 4 pages | [Page](Documents/fr/UserGuide.md) · [PDF](Documents/fr/UserGuide.pdf) | [Page](Documents/UserGuide.md) · [PDF](Documents/UserGuide.pdf) |
| Installation | [Page](Installation/README.fr.md) | [Page](Installation/README.md) |
| Présentation | [PowerPoint](LMMarketPulse_Description_FR.pptx) · [PDF](LMMarketPulse_Description_FR.pdf) | [PowerPoint](LMMarketPulse_Description_EN.pptx) · [PDF](LMMarketPulse_Description_EN.pdf) |

## Installer

Un seul fichier installe LM Market Pulse, sans .NET ni droits d'administrateur :
[Windows](Installation/WINDOWS/LMMarketPulseSetup.exe) ·
[Linux x64](Installation/LINUX/LMMarketPulseSetup) ·
[macOS puce Apple](Installation/MACOS/LMMarketPulseSetup-AppleSilicon) ·
[macOS Intel](Installation/MACOS/LMMarketPulseSetup-Intel).
La [page d'installation](Installation/README.fr.md) explique chaque étape, les mises à jour et la suppression.

## En un coup d'œil

LM Market Pulse s'organise en trois espaces, accessibles par les boutons en haut à droite :

| Espace | Bouton | À quoi il sert |
| --- | --- | --- |
| **Prévision de séries** | PRIX | Importer un historique de prix, lancer des modèles de prévision et des indicateurs techniques, lire le résultat en graphiques ligne, OHLC ou chandeliers. |
| **Actualités** | ACTUALITÉS | Lire les actualités financières mondiales et par instrument, notées par sentiment, posées en points sur le graphique des prix de l'instrument. |
| **Entreprise** | ENTREPRISES | Suivre les séries macro‑économiques américaines et les actions sur titres (dividendes, splits), également superposées au graphique des prix. |

Les boutons **FR** et **EN** changent la langue à tout moment, et le choix est mémorisé. La fenêtre
s'ouvre avec une hauteur réduite (428 pixels) pour les petits écrans ; chaque section reste accessible
en défilant ou en agrandissant la fenêtre. Un en‑tête bleu marine, des cartes blanches et des textes
foncés gardent chaque libellé lisible.

Tout s'exécute localement dans SQLite ; il n'y a **aucun runtime Python** ni compte à créer. Aucune
des sources de données ne demande de clé d'API.

## Prévision de séries

C'est l'espace principal. On choisit un marché et un instrument, une longueur d'historique, et
l'application télécharge ou recharge la série, puis l'affiche avec les modèles de prévision choisis.

**Importer une série.** On choisit un **marché** (indices, actions, matières premières, métaux,
cryptomonnaies), on filtre les instruments par nom ou symbole, on en sélectionne un, puis un
**historique** : 1, 3 ou 6 mois, 1 an, ou toutes les données disponibles. *Charger les cours* ne
télécharge que les jours manquants ou récents et les enregistre dans SQLite, de sorte que la série
reste utilisable même quand le fournisseur est injoignable. On peut aussi saisir une série à la main
(valeurs séparées par des points‑virgules, virgules, espaces, tabulations ou sauts de ligne) pour
tester un modèle sur ses propres données. Le panneau **Données de la série** montre les valeurs sous forme de
tableau — clôture/valeur avec variation en pourcentage, OHLC, ou volumes — sur des onglets séparés.

**Modèles de prévision.** On sélectionne un ou plusieurs modèles à la fois et un horizon de **1 à 24
périodes** :

- tendance et lissage : **régression linéaire**, **moyenne mobile**, **EMA**, **lissage exponentiel
  double de Holt**, **ARIMA (1,1,0)** ;
- indicateurs techniques utilisés comme signaux : **Stochastique**, **MACD**, **RSI**, **Ichimoku**,
  **DMI**, **ADX** ;
- un modèle d'apprentissage automatique : **Chronos‑Bolt‑Tiny**, un export ONNX communautaire
  quantifié, téléchargé et vérifié par SHA‑256 à la première utilisation.

Chaque modèle a ses propres paramètres (périodes, coefficients) affichés à côté de lui. Les
prévisions se calculent directement à partir des valeurs absolues, ou à partir des variations
successives en pourcentage entre clôtures, converties ensuite en prix. *Calculer les prévisions* remplit
les graphiques ; **RÉSULTAT** ouvre une vue détaillée avec la projection de chaque modèle, la moyenne
des modèles sélectionnés, le momentum projeté et le détail des calculs. Certains modèles techniques
exigent des données OHLC complètes plutôt qu'une série de clôtures saisie à la main.

**Graphiques.** Le panneau des cours trace l'historique, les modèles sélectionnés et leur moyenne. On
bascule entre **Ligne**, **OHLC** et **Chandeliers**, et on lit les volumes échangés, leur variation en
pourcentage ou un indicateur sur le panneau du dessous.

- **Graphiques alignés.** Sur les pages PRIX, ACTUALITÉS et ENTREPRISES, le graphique des cours et celui du
  dessous partagent le même axe de temps et les mêmes marges : un volume est toujours exactement sous le
  cours de son jour.
- **Zone PRÉVISION.** Une ligne verticale marque le dernier cours connu. Après elle, un fond légèrement plus
  foncé et l'étiquette **PRÉVISION** montrent que les valeurs sont estimées, sans couvrir la courbe.

![Vue chandeliers avec la moyenne mobile superposée et le panneau des volumes échangés en dessous](Documents/images/candlestick.fr.png)

## Actualités

L'espace **ACTUALITÉS** associe un fil d'actualités à un graphique de prix pour replacer les titres dans le
contexte des mouvements de l'instrument.

- **Actualités financières mondiales** (à gauche) liste les actualités financières mondiales issues du flux RSS
  Google News, chacune avec sa date, sa source, le sous‑jacent détecté, son titre et un **score de
  sentiment de −10 à +10**.
- L'**Espace de l'instrument** (à droite) charge l'historique de prix et les actualités propres à
  l'instrument, et pose chaque actualité en point sur le graphique des prix, rouge pour l'instrument et gris pour le monde — un amas de titres
  négatifs autour d'une baisse, ou positifs autour d'une hausse, se repère d'un coup d'œil.
- Une **prévision** prolonge le cours : la moyenne de la régression linéaire, de la moyenne mobile, de Holt
  et d'ARIMA, sur l'horizon de la page PRIX (3 périodes par défaut), dans sa propre zone **PRÉVISION**.
- Des filtres gardent indépendamment les actualités **mondiales**, celles de l'**instrument** et les
  actualités **neutres**, et restreignent le sentiment à une plage choisie entre deux bornes.
- Les titres sont notés par une analyse lexicale déterministe (marquée `(fallback)` — ce n'est pas un
  modèle de langage), ou par un modèle de sentiment ONNX compatible optionnel placé dans
  `Models/news-sentiment.onnx`.

![L'espace Actualités : une liste d'actualités mondiales à gauche, et le graphique de prix de l'instrument avec les points de sentiment à droite](Documents/images/news.fr.png)

## Entreprise

L'espace **ENTREPRISES** ajoute le contexte macro‑économique et les actions sur titres autour d'un
instrument.

- **Données macroéconomiques** (à gauche) est un catalogue de **séries macro‑économiques américaines** —
  inflation, emploi, politique monétaire, taux d'intérêt, production et secteur extérieur — obtenues
  **sans clé d'API** auprès d'agences officielles (BEA, BLS, Census Bureau, Réserve fédérale, Fed de
  New York) ou de Yahoo Finance. *TOUT TÉLÉCHARGER* les récupère et les stocke localement ; chaque
  observation porte une valeur et une lecture de sentiment de marché.
- L'**Espace de l'instrument** (à droite) superpose ce contexte au graphique des prix : les
  observations macro disponibles apparaissent en **points gris**, et les **actions sur titres** —
  dividendes et splits de Yahoo Finance, stockés dans SQLite — apparaissent en **points rouges**,
  avec un tableau **Opérations sur titres** listant chaque dividende et split avec son montant et sa date.
- Des filtres sur les données macroéconomiques, les opérations sur titres et les valeurs neutres, et la
  même plage de sentiment, s'appliquent ici.

![L'espace Entreprise : les séries macro‑économiques à gauche, le graphique de prix avec les points macro et d'actions sur titres à droite, et le tableau des dividendes](Documents/images/corporate.fr.png)

## Sources de données

| Donnée | Source principale | Secours |
| --- | --- | --- |
| Indices, actions, matières premières, devises | Yahoo Finance | Historique local |
| Cryptomonnaies | Yahoo Finance | Historique local, puis Binance pour 14 des 20 pièces |
| PIB, inflation PCE, commerce extérieur réel, exportations nettes | BEA | FRED |
| Inflation CPI, emploi, chômage | BLS (années anciennes via DBnomics) | FRED |
| Taux, inflation anticipée, bilan de la Fed, production industrielle, indice du dollar | Réserve fédérale | FRED |
| Taux cible de la Fed (depuis déc. 2008) | Fed de New York | FRED |
| Mises en chantier, balance commerciale | Census Bureau | FRED |
| Demandes hebdomadaires d'allocations chômage | FRED | — |
| Dividendes et splits | Yahoo Finance | Historique local |
| Actualités | RSS Google News | — |

Aucune de ces sources ne demande de clé ni d'inscription. Les listes et classements intégrés ne sont
pas mis à jour automatiquement.

## Technologies

- C# et .NET 11 ; Avalonia 12 ;
- LiveChartsCore avec SkiaSharp pour les graphiques ; Microsoft.ML.OnnxRuntime pour Chronos et le
  modèle de sentiment optionnel ; Microsoft.Data.Sqlite pour le stockage local ;
- données de Yahoo Finance, Binance, BEA, BLS, DBnomics, Census Bureau, Réserve fédérale, FRED et le
  flux RSS Google News.

## Compiler et lancer depuis le code source

Depuis la racine du dépôt :

```powershell
dotnet restore LMMarketPulse\LMMarketPulse.csproj
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

Compiler sans lancer l'application :

```powershell
dotnet build LMMarketPulse\LMMarketPulse.csproj
```

Lancer les tests de la fenêtre, des graphiques et des langues :

```powershell
dotnet test LMMarketPulse\tests\LMMarketPulse.Tests
```

Le dossier [`Installation`](Installation/README.fr.md) contient les installateurs, qui ne demandent pas de SDK.

**Prérequis :** le SDK .NET 11 ; un accès internet pour les sources de données et le premier
téléchargement de Chronos‑Bolt‑Tiny ; les dépendances d'exécution d'Avalonia pour votre plateforme.

## Fichiers locaux

LM Market Pulse utilise `LocalApplicationData` (sous Windows, `%LOCALAPPDATA%\LMMarketPulse\`) :

- données de marché : `market-data.sqlite3` ;
- modèle Chronos : `Models\Chronos-Bolt-Tiny\model_quantized.onnx` ;
- modèle de sentiment optionnel : `Models/news-sentiment.onnx`, à côté de l'application ;
- langue choisie : `language.txt` ;
- journal de plantage : `LMMarketPulse-crash.log`.

## Limites connues

- Les prix déjà stockés ne sont pas réajustés après un split d'action.
- La page ENTREPRISES ne montre pas de prévision.
- Au‑delà de 800 barres, les graphiques sont condensés (en gardant les valeurs les plus hautes et les
  plus basses) ; les calculs utilisent toujours toutes les données.
- L'historique disponible dépend de chaque instrument (par exemple Bitcoin depuis 2014, Ethereum
  depuis 2017).

## Fiabilité et données

Les informations de marché peuvent être différées, incomplètes ou dépendre de la disponibilité des
fournisseurs. Utilisez Yahoo Finance, Binance, les agences officielles, DBnomics, FRED, Google News
et les sources de modèles conformément à leurs conditions. Les résultats de prévision ne sont pas des
signaux de trading et ne remplacent pas une analyse financière professionnelle.
