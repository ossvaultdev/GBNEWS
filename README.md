# GBNEWS

Ce dépôt contient trois applications .NET 10 : DPRMS, une application web de
gestion de données, ainsi que LM et OmniAI Studio, deux applications de bureau.

## DPRMS

Application ASP.NET Core Razor Pages pour acquérir des données depuis des API,
les transformer et exporter les résultats. Les données sont stockées dans une
base SQLite locale.

Pour la lancer depuis la racine du dépôt :

```powershell
dotnet run --project DPRMS\GBNews_PRJ1.csproj
```

Voir [DPRMS/README.md](./DPRMS/README.md) pour les prérequis, les fonctions et
les commandes de compilation.

## LM Market Pulse

LM Market Pulse est une application Avalonia de prévision de séries temporelles
avec plusieurs modèles de prévision. Elle permet de saisir une série d’au moins
deux valeurs ou de récupérer des données historiques quotidiennes auprès de
Yahoo Finance ou CoinGecko, sur une période de 1 mois à 1 an.

Après récupération des cours, trois onglets affichent la série des clôtures,
les valeurs OHLC (Open, High, Low, Close) et les volumes. Chaque ligne comporte
un identifiant et la date/heure locale. Yahoo Finance fournit le volume échangé
par séance, dans l’unité de l’instrument (par exemple actions ou contrats).
Pour les cryptomonnaies, CoinGecko fournit le volume glissant sur 24 heures en
USD; la dernière mesure disponible de chaque jour UTC est affichée, sans
additionner les mesures horaires. Les données manquantes sont indiquées par
« — ». Une série saisie manuellement ne contient que les valeurs fournies : elle
ne permet pas d’afficher des horodatages, des champs OHLC ou des volumes.

Les principales zones de l’interface sont encadrées. La section « Prévision »
regroupe quatre sous-sections : périodes, modèles, calcul et résultat. Les
tableaux et le champ de série sont défilants pour faciliter la consultation des
historiques longs.

Les marchés proposés sont le Dow Jones 30, le Nasdaq-100 (101 titres, incluant
les deux classes d’actions Alphabet), le SMI (20), le CAC 40, le DAX 40, le FTSE
100, le FTSE MIB (40), les métaux précieux (or, argent, platine et palladium)
et les matières premières (pétrole brut WTI, Brent, gaz naturel, charbon et
uranium). Une sélection distincte fournit aussi les cotations des principaux
indices boursiers, dont le Dow Jones, le Nasdaq-100, le Nasdaq Composite, le
S&P 500 et les indices européens et asiatiques. Les indices disponibles pour
les autres classes comprennent le S&P GSCI et un indice des métaux précieux;
les références crypto sont des ETF utilisés comme proxies, pas des valeurs
d’indice directes. Le charbon est représenté par un ETF et l’uranium par un
fonds d’uranium physique, faute de séries historiques exploitables pour leurs
contrats à terme dans Yahoo Finance. Le marché des cryptomonnaies propose les 20
actifs les mieux classés par capitalisation dans un instantané du classement
CoinGecko; leurs cours historiques proviennent de CoinGecko, tandis que les
autres marchés utilisent Yahoo Finance. La liste des instruments peut être
filtrée par nom ou symbole. Les listes et classements sont embarqués et ne sont
pas actualisés automatiquement.
Les paramètres des modèles sélectionnés sont modifiables dans la section
« Modèles de prévision »; leurs valeurs par défaut y sont affichées. Les réglages
par défaut sont : fenêtre complète pour la régression linéaire; moyenne mobile
sur 5 cours au maximum; lissage exponentiel de Holt (α=0,5; β=0,3); ARIMA
(1,1,0), estimé sur toute la série; contexte Chronos-Bolt-Tiny de 2 048 cours
au maximum. Les fenêtres égales à 0 signifient que tout l’historique est utilisé.
Les indicateurs techniques sélectionnables sont EMA (12/26), Stochastic
(14,3,3), MACD (12/26/9), RSI (14), Ichimoku (9/26/52), DMI (14) et ADX (14).
Leurs périodes sont configurables; une fenêtre commune, de 14 mouvements par
défaut, règle l’amplitude moyenne utilisée pour projeter les signaux.
Ils produisent chacun une projection directionnelle : le signal de l’indicateur
est appliqué à l’amplitude moyenne absolue des mouvements récents.
Ces projections participent à la moyenne et à l’impulsion comme les autres
modèles. EMA, MACD et RSI utilisent les clôtures; Stochastic, Ichimoku, DMI et
ADX nécessitent les données OHLC récupérées depuis le marché. Avec les valeurs
par défaut, il faut au minimum 26 clôtures pour EMA, 34 pour MACD, 15 pour RSI,
18 bougies OHLC pour Stochastic, 52 pour Ichimoku, 15 pour DMI et 28 pour ADX;
ces minima évoluent selon les périodes choisies.
Plusieurs modèles peuvent être exécutés ensemble; l’application affiche leurs
séries, leur moyenne simple et une impulsion par période (variation relative
moyenne et degré d’accord entre modèles). Chronos-Bolt-Tiny est disponible
comme modèle probabiliste via un [export ONNX communautaire quantifié](https://huggingface.co/bakshinghampalace/chronos-bolt-tiny-onnx)
de son modèle de base Amazon. L’application télécharge le fichier au premier
usage (environ 10 Mo), vérifie son empreinte et le garde en cache local; la
prévision affichée utilise la médiane (q50). Il n’exige ni Ollama ni une
installation Python. Le modèle TTM n’est pas inclus car l’export communautaire
repéré ne présente pas de licence vérifiable; aucun export ONNX Chronos-T5 n’a
été validé. Moirai est exclu car sa licence est non commerciale.
L’horizon est de 1 à 24 périodes; les résultats sont des estimations et ne
tiennent pas compte de la saisonnalité.
Une option permet de prévoir les variations successives des clôtures en
pourcentage puis de les recomposer en cours à partir de la dernière clôture.
Cette option est désactivée par défaut et nécessite des clôtures strictement
positives; elle utilise les variations de clôture, pas celles du volume.
Après chaque calcul, la section « Graphiques » affiche les clôtures, les
prévisions de chaque modèle, leur moyenne et l’impulsion projetée avec l’accord
entre modèles. Les cours peuvent être présentés en ligne, en bougies OHLC ou en
barres OHLC lorsque les données téléchargées contiennent tous les champs requis.
Les volumes et leur variation en pourcentage ont chacun leur panneau en barres;
les indicateurs techniques sélectionnés sont tracés dans des panneaux distincts.
Les graphiques utilisent LiveCharts2, bibliothèque open source sous licence MIT.

Pour la lancer depuis la racine du dépôt :

```powershell
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

## OmniAI Studio

Application de bureau Avalonia pour gérer des projets et des modèles locaux.
Elle inclut des intégrations avec Ollama, ComfyUI et Whisper.net.

Pour la lancer depuis la racine du dépôt :

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

Voir [OmniAIStudio/README.md](./OmniAIStudio/README.md) pour les prérequis, les
fonctions et les commandes de test.
