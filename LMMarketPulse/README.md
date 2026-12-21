# LMMarketPulse

LMMarketPulse is a cross-platform desktop market-analysis application built with C#, .NET 11, and Avalonia. It combines manually entered or downloaded historical market data with several forecasting methods, technical indicators, and chart visualizations. The application is intended as an exploratory analysis tool; forecasts are estimates and not investment advice or a guarantee of future performance.

## Main capabilities

### Market data

- Downloads daily historical prices from Yahoo Finance and cryptocurrencies from CoinGecko.
- Provides an embedded, searchable catalog of market instruments and indexes.
- Imports data into close/value, OHLC, and volume views.
- Accepts manual series input separated by semicolons, commas, spaces, tabs, or line breaks.
- Displays percentage changes for prices and traded or aggregated volume.

Yahoo volume represents traded volume, while CoinGecko volume is reported as 24-hour aggregated volume in USD. Market lists are embedded and are not refreshed automatically.

### Forecasting

LMMarketPulse can calculate forecasts for 1 to 24 periods using one or more selected models:

- Linear regression
- Moving average
- EMA
- Stochastic oscillator
- MACD
- RSI
- Ichimoku
- DMI
- ADX
- Holt double exponential smoothing
- ARIMA-style estimation
- Chronos-Bolt-Tiny ONNX inference

Forecasts can be computed from absolute observations or from successive percentage changes. In percentage-change mode, the application converts projected changes back to prices from the latest close and requires positive prices.

Some technical models require complete OHLC data retrieved from the market rather than a manually entered close-only series. The UI validates minimum observations and model-specific periods before running calculations.

### ONNX forecasting

The Chronos-Bolt-Tiny option uses a quantized community ONNX export of approximately 10 MB. The model is downloaded on first use and cached locally. The application uses the median (`q50`) forecast output. Model availability and licensing should be checked independently before relying on the export.

### News sentiment column

The News workspace has a fifth sentiment column displaying a score from -10 (negative) to +10 (positive). It associates the result with the underlyings detected for each headline.

An optional Microsoft.ML.OnnxRuntime model can be placed at `Models/news-sentiment.onnx`. The integration currently supports a text-string model input and 1, 2, or 3 floating-point outputs. Three-class outputs are interpreted as negative/neutral/positive. Model architecture, preprocessing, tokenizer, label order, license, and redistribution terms must match the selected export. Until a compatible model is provided, the application clearly labels its deterministic lexical fallback as `(fallback)`; this fallback is not a LLM.

No Python runtime is used by LMMarketPulse for this feature. Microsoft/Microsoft.ML packages are used for ONNX execution.

### Charts and analysis

The application can display:

- Historical prices and forecast lines
- Close, OHLC bar, or candlestick chart modes
- Projected momentum
- Volume and volume changes
- Technical indicator charts
- An average of the selected model forecasts

## Project structure

- `MainWindow.axaml` and `MainWindow.axaml.cs`: Avalonia UI and application workflow.
- `MarketData/`: Yahoo Finance and CoinGecko clients, market instrument catalog, and market bar data structures.
- `Forecasting/`: forecast implementations, chart presentation, and technical indicator calculations.
- `Documents/`: supporting project text.
- `App.axaml` and `App.axaml.cs`: Avalonia application resources and startup.
- `LMMarketPulse.csproj`: project configuration and NuGet dependencies.

## Technologies

- C# and .NET 11
- Avalonia 12
- LiveChartsCore with SkiaSharp for Avalonia
- Microsoft.ML.OnnxRuntime
- Yahoo Finance and CoinGecko HTTP data sources

## Prerequisites

- A .NET 11 SDK
- Internet access for Yahoo Finance, CoinGecko, and first-use Chronos-Bolt-Tiny model download
- Platform support required by Avalonia and the application's native/runtime dependencies

## Build and run

From the repository root:

```powershell
dotnet restore LMMarketPulse\LMMarketPulse.csproj
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

To build without starting the application:

```powershell
dotnet build LMMarketPulse\LMMarketPulse.csproj
```

## Data and reliability considerations

Market information may be delayed, incomplete, or affected by provider availability and API behavior. Yahoo Finance and CoinGecko integrations should be used according to their respective terms and usage policies. Forecast output should not be considered a trading signal or a substitute for professional financial analysis.
