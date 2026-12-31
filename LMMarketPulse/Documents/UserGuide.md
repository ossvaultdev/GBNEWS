# LM Market Pulse: user guide

*[Français](fr/UserGuide.md) · [Description](Description.md)*

This guide shows how to load a price, calculate a forecast, and read the news and the economic data around it.

## 1. Install and start the application

Take the installer of your system in [LMMarketPulse/Installation](../Installation/README.md): one file for Windows, Linux or macOS, which needs neither .NET nor administrator rights. Choose your language, click **Install**, then start LM Market Pulse from your desktop. You need an internet connection.

From the source code, with the .NET 11 SDK and from the root of the repository:

```
dotnet run --project LMMarketPulse\LMMarketPulse.csproj
```

Accept the notice at the first start. **PRICE**, **NEWS** and **CORPORATE**, at the top right, change the page; the current one is white. **FR** and **EN** choose the language, which is remembered. If a page is taller than the window, scroll it or enlarge the window.

## 2. Load a price

On the **PRICE** page, under *Import prices from the internet*:

1. Choose the **Market**, for example *Dow Jones 30*.
2. Choose the **Instrument**. Type a name or a symbol in **Filter instruments** to shorten the list.
3. Choose the **History**, then press **Fetch prices**.

The **Series Data** panel lists the values: closes with their change, OHLC and volumes. The next time, only the missing days are downloaded. You can also type your own values in the **Series Entry** tab, separated by spaces or semicolons.

## 3. Calculate a forecast

![The PRICE page after a calculation](images/forecasting.png)

1. Type the number of periods to forecast, from 1 to 24.
2. Keep the option on closing variations to work on the changes in percent, or clear it to work on the prices themselves.
3. Tick the models. The field under each model holds its settings, for example `12;26;9` for MACD.
4. Press **Calculate forecasts**.

Chronos-Bolt-Tiny is downloaded and checked at its first use. Some technical models need complete OHLC data, not a typed series.

### Read the charts

- **Line**, **OHLC** and **Candlestick** change the drawing of the prices.
- The vertical line marks the last known price. Everything in the darker zone, under the label **FORECAST**, is estimated.
- The tabs under the prices show the volumes, their change, or an indicator. Each value is exactly under the price of the same day.

### Read the numbers

Press **RESULT**. Each line gives a model with its settings, then its value for each period (+1, +2, +3…). *Simple average* combines the selected models. *Agreement* tells how far their changes go in the same direction: 100% when all rise or all fall, a low value when the models contradict each other and the average says little.

![The RESULT window](images/result.png)

## 4. Follow the news

Open **NEWS**. **REFRESH** updates the world news on the left. On the right, choose the market, the instrument and the history, then press **LOAD**.

![The NEWS page](images/news.png)

| Setting | Effect |
| --- | --- |
| **Global News**, **Instrument news** | Shows or hides the gray dots (world) and the red dots (instrument) |
| **Neutral News** | Also shows the titles without a clear direction |
| **Sentiment from … to** | Keeps only the scores in this range |
| **Moving average** | Changes the length of the smooth curve |

The forecast of this page uses the horizon of the PRICE page, 3 periods by default.

## 5. Follow the economic data

Open **CORPORATE** and press **DOWNLOAD ALL** to get the economic series; the first time takes longer. Choose a type of data in the list to filter the table. On the right, load an instrument: gray dots are economic data, red dots are dividends and splits, which are also listed under the chart.

![The CORPORATE page](images/corporate.png)

## 6. If something goes wrong

| What you see | What to do |
| --- | --- |
| Prices are not downloaded | Check the connection and try again later. Stored prices stay available. |
| Google News refuses to answer | It limits repeated requests. Wait some minutes before **REFRESH**. |
| A model gives no value | Its settings need more history. Choose a longer **History**. |
| The dots are missing | Widen the sentiment range, and tick the neutral news. |

Your data is in `%LOCALAPPDATA%\LMMarketPulse` on Windows. Delete `market-data.sqlite3`, with the application closed, to start again from nothing.
