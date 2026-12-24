# LMMarketPulse

LMMarketPulse is a cross-platform desktop application for analyzing market series, built
with C#, .NET 11 and Avalonia. It lets you enter or import historical data, run
forecasts, analyze technical indicators, read financial news and display the results as
charts. It is an exploration tool: forecasts are estimates, not investment advice or a
guarantee of future performance.

## Current features

### Market data

- Download of daily histories from Yahoo Finance.
- Download of the full daily history of cryptocurrencies from Yahoo Finance, with the
  public data of Binance as a backup for most of them.
- Search in a built-in catalog of instruments: indices, stocks, commodities, metals and
  cryptocurrencies.
- Choice of a period: 1 month, 3 months, 6 months, 1 year or all available data.
- Display of Close/value, OHLC and volume data.
- Manual entry of a series separated by semicolons, commas, spaces, tabs or line breaks.
- Calculation and display of the percentage changes of prices and volumes.
- Local storage of the data in SQLite: only missing or recent days are downloaded, and
  the local history remains usable if the provider is unavailable. The most recent date
  is then displayed.

The Yahoo volume of a stock is a number of shares traded; that of a cryptocurrency is
expressed in USD. Binance prices come from a single platform, in USDT, and are stored
separately. The built-in lists and rankings are not updated automatically.

### Forecasts

LMMarketPulse can calculate a horizon of 1 to 24 periods with one or more of the
following models:

- linear regression;
- moving average;
- EMA;
- Stochastic;
- MACD;
- RSI;
- Ichimoku;
- DMI;
- ADX;
- Holt's double exponential smoothing;
- ARIMA (1,1,0);
- Chronos-Bolt-Tiny with ONNX inference.

Forecasts can be calculated from absolute observations or from successive percentage
changes. In percentage mode, the projected changes are applied to the last price, and the
prices must be strictly positive.

Technical models such as Stochastic, Ichimoku, DMI and ADX may need complete OHLC data
from a provider rather than a manually entered series made only of closing prices. The
interface checks the number of observations and the parameters before the calculation.

The results view can show the projections of each model, the average of the selected
models, the projected momentum, information about the models and the details of the
calculation.

### Chronos-Bolt-Tiny ONNX

The Chronos-Bolt-Tiny option uses a quantized community ONNX export and returns the median
quantile (`q50`). The application downloads the model the first time it is used, checks
its size and its configured SHA-256 hash, then keeps it in the local cache. The
availability and the license terms of the export must be checked independently before any
use.

### News and sentiment analysis

- Refresh of world financial news from the Google News RSS feed.
- Display of the publication date and time, the source, the detected underlying, the
  title and the sentiment.
- Loading of the news of an instrument in the News workspace.
- Filtering of the world, instrument or neutral news points on the chart of the
  instrument.
- Sentiment filter in the NEWS and CORPORATE workspaces: only the points whose score is
  between the two chosen bounds, for example from `-2.0 Negative` to `+1.2 Positive`,
  remain on the chart. Neutral points also require **Neutral News** or **Neutral Macro**
  to be checked.
- Analysis of the titles with a deterministic lexical analysis or a compatible ONNX
  sentiment model.

The sentiment score is between -10 (negative) and +10 (positive). The lexical fallback
result is marked `(fallback)` and is not a large language model.

An optional Microsoft.ML.OnnxRuntime model can be placed in `Models/news-sentiment.onnx`,
relative to the output/deployment directory of the application. The integration supports a
text tensor input and a float output of 1, 2 or 3 values. Outputs of three values are read
as negative/neutral/positive. The architecture, preprocessing, tokenizer, class order,
license and redistribution terms of the model must match the export used.

LMMarketPulse uses no Python runtime for sentiment analysis.

### Charts and instrument workspace

The application can display:

- historical prices and forecast lines;
- prices in Close mode, as OHLC bars or as candlesticks;
- traded or aggregated volumes and their percentage changes;
- the charts of the technical indicators;
- a configurable moving average for the instrument;
- the individual projections and the average of the models;
- the news of an instrument over its chart;
- world and instrument news in the News workspace.

### CORPORATE workspace

- **CORPORATE** button to the right of **NEWS**;
- macroeconomic panel in place of the world news: download from the official US agencies
  (BEA, BLS, Census Bureau, Federal Reserve, New York Fed) without an API key or from
  Yahoo Finance, selection of a series, local display, and storage of the observations in
  the SQLite database of the application;
- automatic global download when the CORPORATE workspace is first opened, which can be
  restarted at any time with the always active DOWNLOAD ALL button, with the columns DATE
  & TIME, TYPE MACRO, VALUE and SENTIMENT MARKET;
- the catalog includes several series per category for Inflation, Labor, Monetary Policy,
  Interest Rate, Production and External Sector; DOWNLOAD ALL downloads these series and
  stores them in the local database. Selecting a series that is not in the cache also
  tries to download it individually;
- instrument workspace with a price chart, but with corporate actions in place of the
  instrument news;
- download of Yahoo Finance dividends and splits for Yahoo instruments, with storage of
  the actions in SQLite;
- cached market data and actions use the local mechanism shared by the whole application;
- the CORPORATE instrument workspace has the Line/OHLC/Candlestick chart modes, the moving
  average and the volume chart of the NEWS workspace; the corporate actions of the
  instrument are shown as red points; the available macroeconomic observations are shown
  as gray points, at the nearest date in the chart. Events outside the displayed period
  are not shown.

### Data sources

| Data | Main source | Backup |
| --- | --- | --- |
| Indices, stocks, commodities, currencies | Yahoo Finance | Local history |
| Cryptocurrencies | Yahoo Finance | Local history, then Binance for 14 of the 20 cryptocurrencies |
| GDP, PCE inflation, real foreign trade, net exports | BEA | FRED |
| CPI inflation, employment, unemployment | BLS, completed by DBnomics for older years | FRED |
| Rates, expected inflation, Fed balance sheet, industrial production, weighted dollar index | Federal Reserve | FRED |
| Fed target rate (since December 2008) | New York Fed | FRED |
| Housing starts, trade balance | Census Bureau | FRED |
| Weekly unemployment claims | FRED | None |
| Dividends and splits | Yahoo Finance | Local history |
| News | Google News RSS | None |

None of these sources requires a key or a registration. The BLS limits access without a
key to 25 requests per day; the application groups its series in a single request per
refresh.

### Known limits

- Prices already stored are not readjusted after a stock split.
- Beyond 800 bars, the charts are condensed while keeping the highest and lowest values.
  Calculations always use all the data.
- The available history depends on each instrument: for example, since 2014 for Bitcoin
  and since 2017 for Ethereum.

## Local files and locations

LMMarketPulse uses `Environment.SpecialFolder.LocalApplicationData`.

On Windows, the normal directory is:

```text
%LOCALAPPDATA%\LMMarketPulse\
```

Current locations:

- SQLite database of the market data:
  `%LOCALAPPDATA%\LMMarketPulse\market-data.sqlite3`
- Chronos-Bolt-Tiny model:
  `%LOCALAPPDATA%\LMMarketPulse\Models\Chronos-Bolt-Tiny\model_quantized.onnx`
- Optional sentiment analysis model:
  `Models/news-sentiment.onnx`, relative to `AppContext.BaseDirectory`
- Log of a possible crash:
  `%LOCALAPPDATA%\LMMarketPulse\LMMarketPulse-crash.log`

The application creates the user directory and the SQLite database if necessary. The
Chronos model is downloaded to the local cache the first time it is used. The sentiment
model is looked for separately in the output/deployment directory and is not placed in the
LocalApplicationData cache.

On macOS and Linux, `LocalApplicationData` resolves to the appropriate application
location of the platform.

## Project structure

- `MainWindow.axaml` and `MainWindow.axaml.cs`: Avalonia interface and application flows.
- `MarketData/`: Yahoo Finance, Binance and official agency clients, instrument catalog,
  history loading, SQLite repository and market bar structures.
- `Forecasting/`: forecasting models, Chronos ONNX integration, chart presentation and
  technical indicator calculations.
- `NewsSentimentAnalyzer.cs`: lexical fallback analysis and optional ONNX integration.
- `Documents/`: additional texts of the project.
- `App.axaml` and `App.axaml.cs`: Avalonia resources and startup.
- `LMMarketPulse.csproj`: project configuration and NuGet dependencies.

## Technologies

- C# and .NET 11;
- Avalonia 12;
- LiveChartsCore with SkiaSharp for Avalonia;
- Microsoft.ML.OnnxRuntime;
- Microsoft.Data.Sqlite;
- Yahoo Finance, Binance, BEA, BLS, DBnomics, Census Bureau, Federal Reserve, FRED and
  Google News RSS.

## Prerequisites

- .NET 11 SDK;
- Internet access for the data sources above and the first download of Chronos-Bolt-Tiny;
- support for Avalonia and its native/runtime dependencies on the platform.

## Build and run

From the root of the repository:

```powershell
dotnet restore LMMarketPulse\LMMarketPulse.csproj
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

To build without starting the application:

```powershell
dotnet build LMMarketPulse\LMMarketPulse.csproj
```

## Reliability and data

Market information can be delayed, incomplete or affected by the availability of the
providers and the behavior of their APIs. Yahoo Finance, Binance, the official agencies,
DBnomics, FRED, Google News and the model sources must be used in accordance with their
terms. Cached data and forecasts can be old or incomplete.

Forecast outputs are not trading signals and do not replace professional financial
analysis. Sentiment results are exploratory and can be inaccurate; the lexical fallback
analysis is not a language model.
