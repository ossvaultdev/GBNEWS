# LM Market Pulse

*Languages: **English** · [Français](README.fr.md)*

**LM Market Pulse is a desktop app for exploring and forecasting market series.** Import or download
price histories, run a dozen forecasting and technical models, follow financial news with sentiment
scoring, add US macroeconomic data, and read it all as interactive charts. It is cross‑platform,
built in C# with .NET 11 and Avalonia.

![Series forecasting: models, imported prices and charts](Documents/images/forecasting.png)

> It is an **exploration tool**. Forecasts are estimates, not investment advice or a guarantee of
> future performance; sentiment results are exploratory and can be inaccurate.

## Highlights

- A dozen forecasting models, from linear regression to a Chronos ONNX time‑series model.
- Daily histories for indices, stocks, commodities, metals and cryptocurrencies, cached locally.
- Financial news with a sentiment score, plotted over the instrument's chart.
- A **CORPORATE** workspace with US macroeconomic series and corporate actions.
- Line, OHLC and candlestick charts, volumes, moving averages and technical indicators.
- Everything runs locally in SQLite; **no Python runtime** is used.

## Market data

- Daily histories from **Yahoo Finance**; full crypto histories from Yahoo, with **Binance** as a
  backup for most coins.
- A built‑in catalog of instruments (indices, stocks, commodities, metals, cryptocurrencies) and a
  choice of period: 1, 3 or 6 months, 1 year, or all available data.
- Close/value, OHLC and volume views, with the percentage changes of prices and volumes.
- Manual entry of a series (values separated by semicolons, commas, spaces, tabs or line breaks).
- Local **SQLite** storage: only missing or recent days are downloaded, and the history stays usable
  when a provider is unavailable.

## Forecasts

A horizon of 1 to 24 periods, from one or several models:

- linear regression, moving average, EMA;
- Stochastic, MACD, RSI, Ichimoku, DMI, ADX;
- Holt's double exponential smoothing, ARIMA (1,1,0);
- **Chronos‑Bolt‑Tiny** (quantized community ONNX export, downloaded and SHA‑256‑checked on first use).

Forecasts can be computed from absolute values or from successive percentage changes. The results
view shows each model's projection, the average of the selected models, the projected momentum and
the calculation details. Some technical models need complete OHLC data rather than a hand‑entered
series of closing prices.

## News and sentiment

- World financial news from the Google News RSS feed, with date, source, detected underlying, title
  and sentiment.
- A sentiment score from −10 (negative) to +10 (positive), with a filter between two chosen bounds
  in the **NEWS** and **CORPORATE** workspaces.
- Titles analysed with a deterministic lexical analysis (marked `(fallback)`, not a language model)
  or an optional compatible ONNX sentiment model placed in `Models/news-sentiment.onnx`.

## CORPORATE workspace

- US macroeconomic series without an API key, from official agencies (BEA, BLS, Census Bureau,
  Federal Reserve, New York Fed) or Yahoo Finance, across Inflation, Labor, Monetary Policy, Interest
  Rate, Production and External Sector. **DOWNLOAD ALL** fetches and stores them locally.
- Corporate actions — Yahoo Finance dividends and splits — stored in SQLite and shown as red points
  on the instrument's chart; available macro observations appear as gray points.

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
- LiveChartsCore with SkiaSharp; Microsoft.ML.OnnxRuntime; Microsoft.Data.Sqlite;
- Yahoo Finance, Binance, BEA, BLS, DBnomics, Census Bureau, Federal Reserve, FRED and Google News RSS.

## Build and run

From the root of the repository:

```powershell
dotnet restore LMMarketPulse\LMMarketPulse.csproj
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

Build without starting the application:

```powershell
dotnet build LMMarketPulse\LMMarketPulse.csproj
```

**Prerequisites:** the .NET 11 SDK; internet access for the data sources and the first download of
Chronos‑Bolt‑Tiny; Avalonia's runtime dependencies for your platform.

## Local files

LM Market Pulse uses `LocalApplicationData` (on Windows, `%LOCALAPPDATA%\LMMarketPulse\`):

- market data: `market-data.sqlite3`;
- Chronos model: `Models\Chronos-Bolt-Tiny\model_quantized.onnx`;
- optional sentiment model: `Models/news-sentiment.onnx`, next to the application;
- crash log: `LMMarketPulse-crash.log`.

## Known limits

- Prices already stored are not readjusted after a stock split.
- Beyond 800 bars, the charts are condensed (keeping the highest and lowest values); calculations
  always use all the data.
- The available history depends on each instrument (e.g. Bitcoin since 2014, Ethereum since 2017).

## Reliability and data

Market information can be delayed, incomplete or affected by provider availability. Use Yahoo Finance,
Binance, the official agencies, DBnomics, FRED, Google News and the model sources in line with their
terms. Forecast outputs are not trading signals and do not replace professional financial analysis.
