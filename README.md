# GBNEWS

This repository contains three .NET 10 applications: DPRMS, a web application
for data management, and LM Market Pulse and OmniAI Studio, two desktop
applications.

This repository is developed within the framework of a four-month internship
at [GB News](https://www.gbnews.ch/) toward becoming a software engineer
specializing in AI.

## DPRMS

DPRMS is an ASP.NET Core Razor Pages application for acquiring data from APIs,
transforming it, and exporting the results. Data is stored in a local SQLite
database.

Run it from the repository root:

```powershell
dotnet run --project DPRMS\GBNews_PRJ1.csproj
```

See [DPRMS/README.md](./DPRMS/README.md) for prerequisites, features, and build
commands.

## LM Market Pulse

LM Market Pulse is an Avalonia time-series forecasting application. Enter at
least two values or download daily history from Yahoo Finance or CoinGecko for
a period of one month to one year.

The app provides closing-price, OHLC, and volume views, and supports a range of
stock indices, commodities, metals, and cryptocurrencies. Yahoo Finance data
and CoinGecko cryptocurrency history are supplied by their respective services;
lists and rankings are embedded and are not refreshed automatically.

Forecast models include linear regression, moving averages, Holt exponential
smoothing, ARIMA, Chronos-Bolt-Tiny, and optional technical indicators. Models
can run together, and the app displays individual projections, a simple
average, and a projected impulse. Forecast horizons range from 1 to 24 periods,
and results are estimates that do not account for seasonality.

Run it from the repository root:

```powershell
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

## OmniAI Studio

OmniAI Studio is an Avalonia desktop application for managing projects and
local models. It includes integrations with Ollama, ComfyUI, and Whisper.net.

Run it from the repository root:

```powershell
dotnet run --project OmniAIStudio\src\OmniAI.Desktop\OmniAI.Desktop.csproj
```

See [OmniAIStudio/README.md](./OmniAIStudio/README.md) for prerequisites,
features, and test commands.
