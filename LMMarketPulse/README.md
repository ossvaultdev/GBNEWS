# LM Market Pulse

*Languages: **English** · [Français](README.fr.md)*

**LM Market Pulse is a desktop application for exploring and forecasting market series.** It brings
together, in a single window, the things you normally juggle across several tools: downloading price
histories, running statistical forecasts and technical indicators, reading financial news with a
sentiment score, and following US macroeconomic data and corporate actions — all drawn as
interactive charts. It is cross‑platform, written in C# with .NET 11 and Avalonia, and keeps every
piece of data it fetches in a local SQLite database so it also works offline. The interface is in
English and in French.

![Series forecasting: imported prices, selected models and the price/forecast line chart](Documents/images/forecasting.png)

> It is an **exploration tool**. Forecasts are estimates, not investment advice or a guarantee of
> future performance; sentiment results are exploratory and can be inaccurate.

## Documents

| Document | English | Français |
| --- | --- | --- |
| Description, 3–4 pages | [Page](Documents/Description.md) · [PDF](Documents/Description.pdf) | [Page](Documents/fr/Description.md) · [PDF](Documents/fr/Description.pdf) |
| User guide, 4 pages | [Page](Documents/UserGuide.md) · [PDF](Documents/UserGuide.pdf) | [Page](Documents/fr/UserGuide.md) · [PDF](Documents/fr/UserGuide.pdf) |
| Installation | [Page](Installation/README.md) | [Page](Installation/README.fr.md) |
| Presentation | [PowerPoint](LMMarketPulse_Description_EN.pptx) · [PDF](LMMarketPulse_Description_EN.pdf) | [PowerPoint](LMMarketPulse_Description_FR.pptx) · [PDF](LMMarketPulse_Description_FR.pdf) |

## Install

One file installs LM Market Pulse, without .NET or administrator rights:
[Windows](Installation/WINDOWS/LMMarketPulseSetup.exe) ·
[Linux x64](Installation/LINUX/LMMarketPulseSetup) ·
[macOS Apple silicon](Installation/MACOS/LMMarketPulseSetup-AppleSilicon) ·
[macOS Intel](Installation/MACOS/LMMarketPulseSetup-Intel).
The [installation page](Installation/README.md) explains each step, the updates and the removal.

## At a glance

LM Market Pulse is organised into three workspaces, reached from the buttons at the top right:

| Workspace | Button | What it is for |
| --- | --- | --- |
| **Series Forecasting** | PRICE | Import a price history, run forecasting models and technical indicators, read the result as line, OHLC or candlestick charts. |
| **News** | NEWS | Read world and per‑instrument financial news with a sentiment score, plotted as dots over the instrument's price chart. |
| **Corporate** | CORPORATE | Follow US macroeconomic series and corporate actions (dividends, splits), also laid over the price chart. |

The **FR** and **EN** buttons change the language at any time, and the choice is remembered. The window
opens at a reduced height (428 pixels) for small screens; every section stays reachable by scrolling or
by enlarging the window. A navy header, white cards and dark texts keep every label readable.

Everything runs locally in SQLite; there is **no Python runtime** and no account to create. None of
the data sources needs an API key.

## Series Forecasting

This is the main workspace. You pick a market and an instrument, choose a history length, and the
application downloads or reloads the series, then shows it with the forecasting models you selected.

**Importing a series.** Choose a **market** (indices, stocks, commodities, metals,
cryptocurrencies), filter the instruments by name or symbol, pick one, and choose a **history**: 1, 3
or 6 months, 1 year, or all the data available. *Fetch prices* downloads only the missing or recent
days and stores them in SQLite, so the series stays usable even when the provider is unreachable. You
can also type a series by hand (values separated by semicolons, commas, spaces, tabs or line breaks)
to test a model on your own data. The **Series Data** panel shows the values as a table — close/value
with percentage change, OHLC, or volumes — on separate tabs.

**Forecasting models.** You select one or several models at once and a horizon of **1 to 24
periods**:

- trend and smoothing: **linear regression**, **moving average**, **EMA**, **Holt's double
  exponential smoothing**, **ARIMA (1,1,0)**;
- technical indicators used as signals: **Stochastic**, **MACD**, **RSI**, **Ichimoku**, **DMI**,
  **ADX**;
- a machine‑learning model: **Chronos‑Bolt‑Tiny**, a quantized community ONNX export, downloaded and
  verified by SHA‑256 the first time it is used.

Each model has its own parameters (periods, coefficients) shown next to it. Forecasts can be computed
directly from absolute values, or from the successive percentage changes between closes and then
converted back to prices. *Calculate forecasts* fills the charts; **RESULT** opens a detailed view
with each model's projection, the average of the selected models, the projected momentum and the
calculation details. Some technical models need complete OHLC data rather than a hand‑entered series
of closing prices.

**Charts.** The price panel draws the history, the selected models and their average. Switch between
**Line**, **OHLC** and **Candlestick**, and read the traded volumes, their percentage change or an
indicator on the panel below.

- **Aligned charts.** On the PRICE, NEWS and CORPORATE pages, the price chart and the chart below it share
  the same time axis and margins: a volume is always exactly under the price of its day.
- **FORECAST zone.** A vertical line marks the last known price. After it, a slightly darker background and
  the label **FORECAST** show that the values are estimated, without covering the curve.

![Candlestick view with the moving average overlaid and the traded‑volume panel below](Documents/images/candlestick.png)

## News

The **NEWS** workspace pairs a news feed with a price chart so you can see headlines in the context of
the instrument's moves.

- **Global Financial News** (left) lists world financial news from the Google News RSS feed, each
  with its date, source, detected underlying, title and a **sentiment score from −10 to +10**.
- The **Instrument Workspace** (right) loads the instrument's own price history and news, and plots
  each news item as a dot on the price chart, red for the instrument and gray for the world — so a cluster of negative headlines around a
  drop, or positive ones around a rally, is visible at a glance.
- A **forecast** extends the price: the average of the linear regression, the moving average, Holt and
  ARIMA, over the horizon of the PRICE page (3 periods by default), in its own **FORECAST** zone.
- Filters let you keep **global** news, **instrument** news and **neutral** news independently, and
  restrict the sentiment to a chosen range between two bounds.
- Titles are scored by a deterministic lexical analysis (marked `(fallback)` — it is not a language
  model), or by an optional compatible ONNX sentiment model placed in `Models/news-sentiment.onnx`.

![The News workspace: a global news list on the left, and the instrument's price chart with sentiment dots on the right](Documents/images/news.png)

## Corporate

The **CORPORATE** workspace adds the macroeconomic and corporate context around an instrument.

- **Macro‑Economic Data** (left) is a catalogue of **US macroeconomic series** — inflation, labor,
  monetary policy, interest rates, production and the external sector — obtained **without an API
  key** from official agencies (BEA, BLS, Census Bureau, Federal Reserve, New York Fed) or Yahoo
  Finance. *DOWNLOAD ALL* fetches and stores them locally; each observation carries a value and a
  market‑sentiment reading.
- The **Instrument Workspace** (right) overlays this context on the price chart: available macro
  observations appear as **gray points**, and **corporate actions** — Yahoo Finance dividends and
  splits, stored in SQLite — appear as **red points**, with a **Corporate Actions** table listing
  each dividend and split with its amount and date.
- The same **Macro‑Economic** / **Corporate** / **Neutral** filters and sentiment range apply here.

![The Corporate workspace: macroeconomic series on the left, the price chart with macro and corporate‑action points on the right, and the dividends table](Documents/images/corporate.png)

## Data sources

| Data | Main source | Backup |
| --- | --- | --- |
| Indices, stocks, commodities, currencies | Yahoo Finance | Local history |
| Cryptocurrencies | Yahoo Finance | Local history, then Binance for 14 of 20 coins |
| GDP, PCE inflation, real foreign trade, net exports | BEA | FRED |
| CPI inflation, employment, unemployment | BLS (older years via DBnomics) | FRED |
| Rates, expected inflation, Fed balance sheet, industrial production, dollar index | Federal Reserve | FRED |
| Fed target rate (since Dec 2008) | New York Fed | FRED |
| Housing starts, trade balance | Census Bureau | FRED |
| Weekly unemployment claims | FRED | — |
| Dividends and splits | Yahoo Finance | Local history |
| News | Google News RSS | — |

None of these sources needs a key or a registration. The built‑in lists and rankings are not updated
automatically.

## Technologies

- C# and .NET 11; Avalonia 12;
- LiveChartsCore with SkiaSharp for the charts; Microsoft.ML.OnnxRuntime for Chronos and the optional
  sentiment model; Microsoft.Data.Sqlite for local storage;
- data from Yahoo Finance, Binance, BEA, BLS, DBnomics, Census Bureau, Federal Reserve, FRED and
  Google News RSS.

## Build and run from the source code

From the root of the repository:

```powershell
dotnet restore LMMarketPulse\LMMarketPulse.csproj
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

Build without starting the application:

```powershell
dotnet build LMMarketPulse\LMMarketPulse.csproj
```

Run the tests of the window, the charts and the languages:

```powershell
dotnet test LMMarketPulse\tests\LMMarketPulse.Tests
```

The [`Installation`](Installation/README.md) folder holds the installers, which need no SDK.

**Prerequisites:** the .NET 11 SDK; internet access for the data sources and the first download of
Chronos‑Bolt‑Tiny; Avalonia's runtime dependencies for your platform.

## Local files

LM Market Pulse uses `LocalApplicationData` (on Windows, `%LOCALAPPDATA%\LMMarketPulse\`):

- market data: `market-data.sqlite3`;
- Chronos model: `Models\Chronos-Bolt-Tiny\model_quantized.onnx`;
- optional sentiment model: `Models/news-sentiment.onnx`, next to the application;
- chosen language: `language.txt`;
- crash log: `LMMarketPulse-crash.log`.

## Known limits

- Prices already stored are not readjusted after a stock split.
- The CORPORATE page shows no forecast.
- Beyond 800 bars, the charts are condensed (keeping the highest and lowest values); calculations
  always use all the data.
- The available history depends on each instrument (e.g. Bitcoin since 2014, Ethereum since 2017).

## Reliability and data

Market information can be delayed, incomplete or affected by provider availability. Use Yahoo Finance,
Binance, the official agencies, DBnomics, FRED, Google News and the model sources in line with their
terms. Forecast outputs are not trading signals and do not replace professional financial analysis.
