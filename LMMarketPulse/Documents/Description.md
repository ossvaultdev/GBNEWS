# LM Market Pulse: description

*[Français](fr/Description.md) · [User guide](UserGuide.md)*

LM Market Pulse is a desktop application that explores and forecasts market series. One window brings together the price history, twelve forecasting models, the financial news with a sentiment score, and the US economic data. Everything that it downloads is kept in a local database, so your series stay available offline.

> The forecasts are estimates for exploration. They are not investment advice, nor a guarantee of future performance.

![The PRICE page: models, prices and forecast](images/forecasting.png)

## Three pages, one instrument

| Page | What it answers |
| --- | --- |
| **PRICE** | How has the price moved, and where do the models see it going? |
| **NEWS** | What was written about the instrument when the price moved? |
| **CORPORATE** | Which economic data, dividends and splits surround the price? |

The window opens at a reduced height that suits small screens, and every section stays reachable. The interface is in English and in French: the **FR** and **EN** buttons change it at any time.

## PRICE: twelve models to compare

Choose an index, a stock, a commodity, a metal or a cryptocurrency, and a history from one month to all the data available. Then select one or several models and a horizon of 1 to 24 periods.

| Family | Models |
| --- | --- |
| Trend and smoothing | Linear regression, moving average, EMA, Holt exponential smoothing, ARIMA (1,1,0) |
| Technical indicators | Stochastic, MACD, RSI, Ichimoku, DMI, ADX |
| Machine learning | Chronos-Bolt-Tiny, which runs on your computer |

The chart shows the prices as a line, as OHLC bars or as candlesticks. **RESULT** gives the value of each model, their average and how far they agree.

![The same prices as candlesticks](images/candlestick.png)

## Charts that read vertically

On the three pages, the price chart and the chart below it share the same time axis. The volume of a day is always exactly under the price of that day.

A vertical line separates the known prices from the forecast. After it, a slightly darker background and the label **FORECAST** mark the values that are only estimated, without covering the curve.

## NEWS: headlines on the price

The left side lists the world financial news. The right side places the news on the price of the instrument, as dots: red for the news of the instrument, gray for the world news. Each title has a score from −10 to +10. A short forecast, the average of four models, extends the price.

![The NEWS page: world news on the left, the instrument on the right](images/news.png)

## CORPORATE: the economic context

The left side lists US economic data: inflation, employment, interest rates, production and foreign trade. It comes from official agencies, without a key. The right side shows it on the price of the instrument, together with its dividends and splits.

![The CORPORATE page: economic data, price and dividends](images/corporate.png)

## Data, technology and limits

Prices come from Yahoo Finance, with Binance as a backup for most cryptocurrencies. Economic data comes from the BEA, the BLS, the Census Bureau, the Federal Reserve and the New York Fed, with FRED as a backup. News comes from Google News. No account and no key are needed.

One [installer](../Installation/README.md) for each system, Windows, Linux and macOS, puts LM Market Pulse on your computer without .NET or administrator rights.

LM Market Pulse is written in C# with .NET 11, Avalonia, LiveCharts and SQLite.

- The scores of the titles come from a list of words, not from a language model, unless you add a compatible ONNX model. They can be wrong.
- Data can be late or incomplete, depending on the providers.
- Prices already stored are not adjusted after a stock split.
