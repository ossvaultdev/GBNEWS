using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Controls;
using LMMarketPulse.Forecasting;
using LMMarketPulse.MarketData;

namespace LMMarketPulse;

public partial class MainWindow : Window
{
    private static readonly CultureInfo FrenchCulture = CultureInfo.GetCultureInfo("fr-FR");
    private readonly YahooFinanceClient _marketDataClient = new();
    private readonly CoinGeckoClient _coinGeckoClient = new();
    private readonly ChronosBoltForecastClient _chronosBoltForecaster = new();
    private MarketIndex? _selectedMarket;
    private bool _isLoadingMarketData;
    private bool _isUpdatingSeriesInput;
    private string? _marketDataSeriesText;
    private IReadOnlyList<MarketBar>? _loadedMarketBars;
    private ForecastChartData? _forecastChartData;

    public MainWindow()
    {
        InitializeComponent();
        SeriesInput.TextChanged += OnSeriesInputChanged;

        foreach (var market in MarketInstrumentCatalog.All)
        {
            MarketSelector.Items.Add(new ComboBoxItem
            {
                Content = market.Name,
                Tag = market
            });
        }

        MarketSelector.SelectedIndex = 0;
        UpdateManualSeriesTable();
    }

    private void OnPriceChartModeChanged(object? sender, SelectionChangedEventArgs e)
    {
        RenderForecastCharts();
    }

    private void ClearForecastCharts()
    {
        _forecastChartData = null;
        ForecastChartsSection.IsVisible = false;
    }

    private void RenderForecastCharts()
    {
        if (_forecastChartData is null)
        {
            return;
        }

        var mode = (PriceChartModeSelector.SelectedItem as ComboBoxItem)?.Tag?.ToString() switch
        {
            "Candles" => PriceChartMode.Candles,
            "Bars" => PriceChartMode.Bars,
            _ => PriceChartMode.Close
        };
        ForecastChartPresenter.Render(
            _forecastChartData,
            mode,
            PriceForecastChart,
            ImpulseChart,
            VolumeChart,
            VolumeChangeChart,
            IndicatorChartsPanel,
            ForecastChartStatus);
        ForecastChartsSection.IsVisible = true;
    }

    private void OnMarketSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (MarketSelector.SelectedItem is not ComboBoxItem { Tag: MarketIndex market })
        {
            return;
        }

        _selectedMarket = market;
        InstrumentSearchInput.Text = string.Empty;
        UpdateInstrumentOptions(selectFirst: true);
    }

    private void OnInstrumentSearchChanged(object? sender, TextChangedEventArgs e)
    {
        UpdateInstrumentOptions();
    }

    private void OnInstrumentSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        FetchMarketDataButton.IsEnabled = !_isLoadingMarketData
            && InstrumentSelector.SelectedItem is ComboBoxItem;
    }

    private void OnSeriesInputChanged(object? sender, TextChangedEventArgs e)
    {
        var input = SeriesInput.Text ?? string.Empty;
        if (_isUpdatingSeriesInput
            || string.Equals(input, _marketDataSeriesText, StringComparison.Ordinal))
        {
            return;
        }

        _marketDataSeriesText = null;
        _loadedMarketBars = null;
        ClearForecastCharts();
        UpdateManualSeriesTable();
        OhlcDataList.ItemsSource = Array.Empty<MarketDataRow>();
        VolumeDataList.ItemsSource = Array.Empty<MarketDataRow>();
    }

    private void UpdateManualSeriesTable()
    {
        var input = SeriesInput.Text ?? string.Empty;
        var usesSemicolonDelimiter = input.Contains(';');
        var separators = usesSemicolonDelimiter
            ? new[] { ';', '\r', '\n', '\t', ' ' }
            : new[] { ',', '\r', '\n', '\t', ' ' };
        var tokens = input.Split(
            separators,
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var values = tokens
            .Select(token => TryParseSeriesValue(token, usesSemicolonDelimiter, out var value)
                ? (double?)value
                : null)
            .ToArray();
        SeriesDataList.ItemsSource = tokens
            .Select((value, index) => new MarketDataRow(
                index + 1,
                "—",
                "—",
                "—",
                "—",
                value,
                "—",
                FormatPercentChange(values[index], index > 0 ? values[index - 1] : null, index == 0),
                "—"))
            .ToArray();
    }

    private void UpdateMarketDataTables(IReadOnlyList<MarketBar> marketBars)
    {
        var rows = marketBars.Select((bar, index) =>
        {
            var previousBar = index > 0 ? marketBars[index - 1] : null;
            return new MarketDataRow(
                index + 1,
                bar.Timestamp.ToLocalTime().ToString("dd/MM/yyyy HH:mm", FrenchCulture),
                FormatMarketValue(bar.Open),
                FormatMarketValue(bar.High),
                FormatMarketValue(bar.Low),
                FormatMarketValue(bar.Close),
                FormatMarketValue(bar.Volume),
                FormatPercentChange(bar.Close, previousBar?.Close, index == 0),
                FormatPercentChange(bar.Volume, previousBar?.Volume, index == 0));
        }).ToArray();

        SeriesDataList.ItemsSource = rows;
        OhlcDataList.ItemsSource = rows;
        VolumeDataList.ItemsSource = rows;
    }

    private static string FormatMarketValue(double? value) =>
        value?.ToString("N2", FrenchCulture) ?? "—";

    private static string FormatPercentChange(double? current, double? previous, bool isFirst)
    {
        if (isFirst)
        {
            return "0,00 %";
        }

        if (!current.HasValue || !previous.HasValue || previous.Value == 0)
        {
            return "—";
        }

        var percentChange = CalculatePercentChange(current.Value, previous.Value);
        return double.IsFinite(percentChange)
            ? $"{percentChange.ToString("+#,##0.00;-#,##0.00;0.00", FrenchCulture)} %"
            : "—";
    }

    private static double CalculatePercentChange(double current, double previous) =>
        (current - previous) / previous * 100;

    private static bool TryParseSeriesValue(
        string token,
        bool usesSemicolonDelimiter,
        out double value)
    {
        var parsed = usesSemicolonDelimiter
            ? double.TryParse(token, NumberStyles.Float, FrenchCulture, out value)
                || double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            : double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        return parsed && double.IsFinite(value);
    }

    private void UpdateInstrumentOptions(bool selectFirst = false)
    {
        var search = InstrumentSearchInput.Text?.Trim() ?? string.Empty;
        var previousSymbol = (InstrumentSelector.SelectedItem as ComboBoxItem)?.Tag is MarketInstrument previousInstrument
            ? previousInstrument.Symbol
            : null;
        var instruments = _selectedMarket?.Instruments
            .Where(instrument =>
                instrument.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                || instrument.Symbol.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToArray() ?? Array.Empty<MarketInstrument>();

        InstrumentSelector.Items.Clear();
        foreach (var instrument in instruments)
        {
            InstrumentSelector.Items.Add(new ComboBoxItem
            {
                Content = $"{instrument.Name} ({instrument.Symbol})",
                Tag = instrument
            });
        }

        var previousIndex = previousSymbol is null
            ? -1
            : Array.FindIndex(instruments, instrument =>
                instrument.Symbol.Equals(previousSymbol, StringComparison.OrdinalIgnoreCase));
        InstrumentSelector.SelectedIndex = previousIndex >= 0
            ? previousIndex
            : selectFirst && instruments.Length > 0
                ? 0
                : -1;
        FetchMarketDataButton.IsEnabled = !_isLoadingMarketData
            && InstrumentSelector.SelectedItem is ComboBoxItem;
        MarketDataStatus.Text = instruments.Length == 0
            ? "Aucun instrument ne correspond à ce filtre."
            : $"{instruments.Length} instrument(s) disponible(s) dans {_selectedMarket?.Name}.";
    }

    private async void OnLoadMarketDataClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (InstrumentSelector.SelectedItem is not ComboBoxItem
            {
                Tag: MarketInstrument instrument,
                Content: string instrumentLabel
            }
            || RangeSelector.SelectedItem is not ComboBoxItem { Tag: string range })
        {
            MarketDataStatus.Text = "Sélectionnez un marché, un instrument et une période d’historique.";
            return;
        }

        _isLoadingMarketData = true;
        ClearForecastCharts();
        FetchMarketDataButton.IsEnabled = false;
        MarketSelector.IsEnabled = false;
        InstrumentSearchInput.IsEnabled = false;
        InstrumentSelector.IsEnabled = false;
        RangeSelector.IsEnabled = false;
        MarketDataStatus.Text = $"Récupération des cours de {instrumentLabel}…";

        try
        {
            var marketBars = instrument.Provider switch
            {
                MarketDataProvider.YahooFinance =>
                    await _marketDataClient.GetDailyMarketDataAsync(instrument.Symbol, range),
                MarketDataProvider.CoinGecko =>
                    await _coinGeckoClient.GetDailyMarketDataAsync(
                        instrument.ProviderId ?? instrument.Symbol,
                        range),
                _ => throw new InvalidOperationException("La source de données sélectionnée n’est pas prise en charge.")
            };
            var closingPrices = marketBars
                .Where(bar => bar.Close.HasValue)
                .Select(bar => bar.Close!.Value)
                .ToArray();
            if (closingPrices.Length < 2)
            {
                throw new InvalidOperationException(
                    "Il faut au moins deux cours de clôture pour effectuer une prévision.");
            }

            var marketDataSeriesText = string.Join(
                "; ",
                closingPrices.Select(price => price.ToString("R", CultureInfo.InvariantCulture)));
            _marketDataSeriesText = marketDataSeriesText;
            _isUpdatingSeriesInput = true;
            try
            {
                SeriesInput.Text = marketDataSeriesText;
            }
            finally
            {
                _isUpdatingSeriesInput = false;
            }

            _loadedMarketBars = marketBars;
            UpdateMarketDataTables(marketBars);
            MarketDataStatus.Text =
                $"{closingPrices.Length} cours de clôture chargés pour {instrumentLabel}, avec les champs OHLC et volumes disponibles.";
        }
        catch (HttpRequestException exception)
        {
            MarketDataStatus.Text = $"Impossible de récupérer les cours : {exception.Message}";
        }
        catch (TaskCanceledException)
        {
            MarketDataStatus.Text = "La récupération des cours a expiré. Vérifiez votre connexion puis réessayez.";
        }
        catch (JsonException exception)
        {
            MarketDataStatus.Text = $"La réponse reçue n’a pas pu être lue : {exception.Message}";
        }
        catch (InvalidOperationException exception)
        {
            MarketDataStatus.Text = exception.Message;
        }
        finally
        {
            _isLoadingMarketData = false;
            MarketSelector.IsEnabled = true;
            InstrumentSearchInput.IsEnabled = true;
            InstrumentSelector.IsEnabled = true;
            RangeSelector.IsEnabled = true;
            FetchMarketDataButton.IsEnabled = InstrumentSelector.SelectedItem is ComboBoxItem;
        }
    }

    private async void OnForecastClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!int.TryParse(HorizonInput.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var horizon)
            || horizon is < 1 or > 24)
        {
            ForecastOutput.Text = "Saisissez un nombre de périodes compris entre 1 et 24.";
            return;
        }

        var input = SeriesInput.Text ?? string.Empty;
        var usesSemicolonDelimiter = input.Contains(';');
        var separators = usesSemicolonDelimiter
            ? new[] { ';', '\r', '\n', '\t', ' ' }
            : new[] { ',', '\r', '\n', '\t', ' ' };
        var tokens = input.Split(separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var observations = new List<double>(tokens.Length);

        foreach (var token in tokens)
        {
            if (!TryParseSeriesValue(token, usesSemicolonDelimiter, out var value))
            {
                ForecastOutput.Text = $"Valeur invalide : « {token} ». Utilisez uniquement des nombres finis.";
                return;
            }

            observations.Add(value);
        }

        if (observations.Count < 2)
        {
            ForecastOutput.Text = "Saisissez au moins deux valeurs pour calculer une tendance.";
            return;
        }

        var forecasts = new List<ForecastResult>();
        var useLinear = LinearModelOption.IsChecked == true;
        var useMovingAverage = MovingAverageModelOption.IsChecked == true;
        var useEma = EmaModelOption.IsChecked == true;
        var useStochastic = StochasticModelOption.IsChecked == true;
        var useMacd = MacdModelOption.IsChecked == true;
        var useRsi = RsiModelOption.IsChecked == true;
        var useIchimoku = IchimokuModelOption.IsChecked == true;
        var useDmi = DmiModelOption.IsChecked == true;
        var useAdx = AdxModelOption.IsChecked == true;
        var useHolt = HoltModelOption.IsChecked == true;
        var useArima = ArimaModelOption.IsChecked == true;
        var useChronosBolt = ChronosBoltModelOption.IsChecked == true;
        var usePercentChanges = ForecastPercentChangesOption.IsChecked == true;
        if (!useLinear
            && !useMovingAverage
            && !useEma
            && !useStochastic
            && !useMacd
            && !useRsi
            && !useIchimoku
            && !useDmi
            && !useAdx
            && !useHolt
            && !useArima
            && !useChronosBolt)
        {
            ForecastOutput.Text = "Sélectionnez au moins un modèle de prévision.";
            return;
        }

        if ((useStochastic || useIchimoku || useDmi || useAdx)
            && _loadedMarketBars is null)
        {
            ForecastOutput.Text =
                "Stochastic, Ichimoku, DMI et ADX nécessitent les données OHLC. Récupérez d’abord les cours du marché.";
            return;
        }

        var indicatorMarketBars = _loadedMarketBars ?? Array.Empty<MarketBar>();
        if (!usePercentChanges && observations[^1] == 0)
        {
            ForecastOutput.Text = "L’impulsion en pourcentage ne peut pas être calculée si la dernière observation est nulle.";
            return;
        }

        ForecastButton.IsEnabled = false;
        ForecastChartsSection.IsVisible = false;
        ForecastOutput.Text = "Calcul des prévisions…";

        try
        {
            IReadOnlyList<double> forecastObservations = usePercentChanges
                ? CalculatePercentChanges(observations)
                : observations;

            if (useLinear)
            {
                var window = ParseIntegerParameters(
                    LinearWindowInput.Text,
                    "Régression linéaire",
                    (0, 100000))[0];
                ValidateOptionalWindow(window, forecastObservations.Count, 2, "Régression linéaire");
                forecasts.Add(new ForecastResult(
                    $"Régression linéaire (fenêtre {FormatWindow(window)})",
                    LinearTrendForecaster.Forecast(forecastObservations, horizon, window)));
            }

            if (useMovingAverage)
            {
                var period = ParseIntegerParameters(
                    MovingAveragePeriodInput.Text,
                    "Moyenne mobile",
                    (1, 100000))[0];
                forecasts.Add(new ForecastResult(
                    $"Moyenne mobile (période max. {period})",
                    AdditionalForecastModels.MovingAverage(forecastObservations, horizon, period)));
            }

            if (useEma)
            {
                var parameters = ParseIntegerParameters(
                    EmaPeriodsInput.Text,
                    "EMA",
                    (2, 10000),
                    (2, 10000));
                forecasts.Add(CreateTechnicalForecast(
                    $"EMA ({parameters[0]}/{parameters[1]})",
                    TechnicalIndicatorForecaster.Ema(
                        forecastObservations,
                        horizon,
                        parameters[0],
                        parameters[1],
                        ReadIndicatorMovementWindow())));
            }

            if (useStochastic)
            {
                var parameters = ParseIntegerParameters(
                    StochasticPeriodsInput.Text,
                    "Stochastic",
                    (2, 10000),
                    (1, 10000),
                    (1, 10000));
                forecasts.Add(CreateTechnicalForecast(
                    $"Stochastic ({parameters[0]},{parameters[1]},{parameters[2]})",
                    TechnicalIndicatorForecaster.Stochastic(
                        indicatorMarketBars,
                        forecastObservations,
                        horizon,
                        parameters[0],
                        parameters[1],
                        parameters[2],
                        ReadIndicatorMovementWindow())));
            }

            if (useMacd)
            {
                var parameters = ParseIntegerParameters(
                    MacdPeriodsInput.Text,
                    "MACD",
                    (2, 10000),
                    (2, 10000),
                    (1, 10000));
                forecasts.Add(CreateTechnicalForecast(
                    $"MACD ({parameters[0]}/{parameters[1]}/{parameters[2]})",
                    TechnicalIndicatorForecaster.Macd(
                        forecastObservations,
                        horizon,
                        parameters[0],
                        parameters[1],
                        parameters[2],
                        ReadIndicatorMovementWindow())));
            }

            if (useRsi)
            {
                var period = ParseIntegerParameters(
                    RsiPeriodInput.Text,
                    "RSI",
                    (2, 10000))[0];
                forecasts.Add(CreateTechnicalForecast(
                    $"RSI ({period})",
                    TechnicalIndicatorForecaster.Rsi(
                        forecastObservations,
                        horizon,
                        period,
                        ReadIndicatorMovementWindow())));
            }

            if (useIchimoku)
            {
                var parameters = ParseIntegerParameters(
                    IchimokuPeriodsInput.Text,
                    "Ichimoku",
                    (1, 10000),
                    (1, 10000),
                    (1, 10000));
                forecasts.Add(CreateTechnicalForecast(
                    $"Ichimoku ({parameters[0]}/{parameters[1]}/{parameters[2]})",
                    TechnicalIndicatorForecaster.Ichimoku(
                        indicatorMarketBars,
                        forecastObservations,
                        horizon,
                        parameters[0],
                        parameters[1],
                        parameters[2],
                        ReadIndicatorMovementWindow())));
            }

            if (useDmi)
            {
                var period = ParseIntegerParameters(
                    DmiPeriodInput.Text,
                    "DMI",
                    (1, 10000))[0];
                forecasts.Add(CreateTechnicalForecast(
                    $"DMI ({period})",
                    TechnicalIndicatorForecaster.Dmi(
                        indicatorMarketBars,
                        forecastObservations,
                        horizon,
                        period,
                        ReadIndicatorMovementWindow())));
            }

            if (useAdx)
            {
                var period = ParseIntegerParameters(
                    AdxPeriodInput.Text,
                    "ADX",
                    (1, 10000))[0];
                forecasts.Add(CreateTechnicalForecast(
                    $"ADX ({period})",
                    TechnicalIndicatorForecaster.Adx(
                        indicatorMarketBars,
                        forecastObservations,
                        horizon,
                        period,
                        ReadIndicatorMovementWindow())));
            }

            if (useHolt)
            {
                var parameters = ParseDoubleParameters(
                    HoltSmoothingInput.Text,
                    "Holt",
                    (0, 1),
                    (0, 1));
                forecasts.Add(new ForecastResult(
                    $"Holt (α={parameters[0].ToString("0.##", FrenchCulture)}; β={parameters[1].ToString("0.##", FrenchCulture)})",
                    AdditionalForecastModels.Holt(
                        forecastObservations,
                        horizon,
                        parameters[0],
                        parameters[1])));
            }

            if (useArima)
            {
                var estimationWindow = ParseIntegerParameters(
                    ArimaWindowInput.Text,
                    "ARIMA",
                    (0, 100000))[0];
                ValidateOptionalWindow(estimationWindow, forecastObservations.Count, 3, "ARIMA");
                forecasts.Add(new ForecastResult(
                    $"ARIMA (1,1,0; fenêtre {FormatWindow(estimationWindow)})",
                    AdditionalForecastModels.Arima110(forecastObservations, horizon, estimationWindow)));
            }

            if (useChronosBolt)
            {
                var contextLength = ParseIntegerParameters(
                    ChronosContextLengthInput.Text,
                    "Chronos-Bolt-Tiny",
                    (1, 2048))[0];
                forecasts.Add(new ForecastResult(
                    $"Chronos-Bolt-Tiny (contexte {contextLength})",
                    await _chronosBoltForecaster.ForecastAsync(
                        forecastObservations,
                        horizon,
                        message => ForecastOutput.Text = message,
                        contextLength: contextLength)));
            }

            if (usePercentChanges)
            {
                for (var index = 0; index < forecasts.Count; index++)
                {
                    forecasts[index] = forecasts[index] with
                    {
                        Values = ConvertPercentForecastToPrices(
                            observations[^1],
                            forecasts[index].Values)
                    };
                }
            }

            var averageForecasts = Enumerable.Range(0, horizon)
                .Select(period => CalculateMean(forecasts.Select(result => result.Values[period]).ToArray()))
                .ToArray();
            var lines = forecasts.Select(result =>
                $"{result.Name} : {FormatForecastSeries(result.Values)}").ToList();
            if (usePercentChanges)
            {
                lines.Insert(0, "Mode : variations de clôture (%) reconverties en cours.");
            }

            lines.Add($"Moyenne simple : {FormatForecastSeries(averageForecasts)}");
            lines.Add("Force d’impulsion : variation relative moyenne et accord entre modèles");
            var impulseValues = new double[horizon];
            var agreementValues = new double?[horizon];
            double[]? previousModelChanges = null;

            for (var period = 0; period < horizon; period++)
            {
                var changes = forecasts
                    .Select(result =>
                        (result.Values[period] - observations[^1]) / Math.Abs(observations[^1]) * 100)
                    .ToArray();
                if (changes.Any(change => !double.IsFinite(change)))
                {
                    throw new InvalidOperationException(
                        "L’impulsion dépasse la plage numérique prise en charge.");
                }

                var periodChanges = period == 0
                    ? changes
                    : changes.Select((change, index) => change - previousModelChanges![index]).ToArray();
                previousModelChanges = changes;

                var averageChange = CalculateMean(periodChanges);
                var averageAbsoluteChange = CalculateMean(periodChanges.Select(Math.Abs).ToArray());
                var agreement = forecasts.Count < 2
                    ? (double?)null
                    : averageAbsoluteChange == 0
                        ? 100
                        : Math.Abs(averageChange) / averageAbsoluteChange * 100;
                impulseValues[period] = averageChange;
                agreementValues[period] = agreement;
                var direction = averageChange > 0
                    ? "hausse"
                    : averageChange < 0
                        ? "baisse"
                        : "neutre";
                var agreementText = agreement is null
                    ? "accord non applicable (un seul modèle)"
                    : $"accord {agreement.Value.ToString("N0", FrenchCulture)} %";
                lines.Add(
                    $"Période +{period + 1} : {averageChange.ToString("+#,##0.00;-#,##0.00;0.00", FrenchCulture)} %; {agreementText} ({direction}).");
            }

            ForecastOutput.Text = string.Join(Environment.NewLine, lines);
            UpdateForecastChartData(
                observations,
                forecasts,
                averageForecasts,
                impulseValues,
                agreementValues,
                useEma,
                useStochastic,
                useMacd,
                useRsi,
                useIchimoku,
                useDmi,
                useAdx);
            RenderForecastCharts();
        }
        catch (HttpRequestException exception)
        {
            ForecastOutput.Text = $"Impossible de télécharger Chronos-Bolt-Tiny : {exception.Message}";
        }
        catch (TaskCanceledException)
        {
            ForecastOutput.Text = "Le téléchargement de Chronos-Bolt-Tiny a expiré. Vérifiez votre connexion puis réessayez.";
        }
        catch (InvalidOperationException exception)
        {
            ForecastOutput.Text = exception.Message;
        }
        finally
        {
            ForecastButton.IsEnabled = true;
        }
    }

    private static ForecastResult CreateTechnicalForecast(
        string name,
        TechnicalIndicatorProjection projection)
    {
        var direction = projection.Signal > 0
            ? "haussier"
            : projection.Signal < 0
                ? "baissier"
                : "neutre";
        var strength = Math.Abs(projection.Signal).ToString("P0", FrenchCulture);
        return new ForecastResult(
            $"{name} — signal {direction}, force {strength}",
            projection.Values);
    }

    private void UpdateForecastChartData(
        IReadOnlyList<double> closes,
        IReadOnlyList<ForecastResult> forecasts,
        IReadOnlyList<double> averageForecast,
        IReadOnlyList<double> impulse,
        IReadOnlyList<double?> agreement,
        bool showEma,
        bool showStochastic,
        bool showMacd,
        bool showRsi,
        bool showIchimoku,
        bool showDmi,
        bool showAdx)
    {
        var emaParameters = showEma
            ? ParseIntegerParameters(EmaPeriodsInput.Text, "EMA", (2, 10000), (2, 10000))
            : new[] { 12, 26 };
        var stochasticParameters = showStochastic
            ? ParseIntegerParameters(
                StochasticPeriodsInput.Text,
                "Stochastic",
                (2, 10000),
                (1, 10000),
                (1, 10000))
            : new[] { 14, 3, 3 };
        var macdParameters = showMacd
            ? ParseIntegerParameters(MacdPeriodsInput.Text, "MACD", (2, 10000), (2, 10000), (1, 10000))
            : new[] { 12, 26, 9 };
        var rsiPeriod = showRsi
            ? ParseIntegerParameters(RsiPeriodInput.Text, "RSI", (2, 10000))[0]
            : 14;
        var ichimokuParameters = showIchimoku
            ? ParseIntegerParameters(
                IchimokuPeriodsInput.Text,
                "Ichimoku",
                (1, 10000),
                (1, 10000),
                (1, 10000))
            : new[] { 9, 26, 52 };
        var dmiPeriod = showDmi
            ? ParseIntegerParameters(DmiPeriodInput.Text, "DMI", (1, 10000))[0]
            : 14;
        var adxPeriod = showAdx
            ? ParseIntegerParameters(AdxPeriodInput.Text, "ADX", (1, 10000))[0]
            : 14;

        var marketBars = _loadedMarketBars?
            .Where(bar => bar.Close.HasValue)
            .ToArray() ?? Array.Empty<MarketBar>();
        var volumes = marketBars.Select(bar => bar.Volume).ToArray();
        var volumeChanges = new double?[marketBars.Length];
        for (var index = 0; index < marketBars.Length; index++)
        {
            if (index == 0)
            {
                volumeChanges[index] = marketBars[index].Volume.HasValue ? 0 : null;
                continue;
            }

            var currentVolume = marketBars[index].Volume;
            var previousVolume = marketBars[index - 1].Volume;
            if (currentVolume.HasValue && previousVolume.HasValue && previousVolume.Value != 0)
            {
                var change = CalculatePercentChange(currentVolume.Value, previousVolume.Value);
                volumeChanges[index] = double.IsFinite(change) ? change : null;
            }
        }

        var indicatorPanels = TechnicalIndicatorChartFactory.Create(
            closes,
            marketBars,
            showEma,
            emaParameters[0],
            emaParameters[1],
            showStochastic,
            stochasticParameters[0],
            stochasticParameters[1],
            stochasticParameters[2],
            showMacd,
            macdParameters[0],
            macdParameters[1],
            macdParameters[2],
            showRsi,
            rsiPeriod,
            showIchimoku,
            ichimokuParameters[0],
            ichimokuParameters[1],
            ichimokuParameters[2],
            showDmi,
            dmiPeriod,
            showAdx,
            adxPeriod);

        _forecastChartData = new ForecastChartData(
            closes.ToArray(),
            marketBars,
            forecasts.Select(result => new ForecastChartProjection(result.Name, result.Values)).ToArray(),
            averageForecast.ToArray(),
            impulse.ToArray(),
            agreement.ToArray(),
            volumes,
            volumeChanges,
            indicatorPanels);
    }

    private int ReadIndicatorMovementWindow() =>
        ParseIntegerParameters(
            IndicatorMovementWindowInput.Text,
            "Fenêtre d’amplitude des indicateurs techniques",
            (1, 10000))[0];

    private static int[] ParseIntegerParameters(
        string? text,
        string modelName,
        params (int Minimum, int Maximum)[] ranges)
    {
        var values = (text ?? string.Empty).Split(
            ';',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (values.Length != ranges.Length)
        {
            throw new InvalidOperationException(
                $"Paramètres invalides pour {modelName} : saisissez {ranges.Length} valeur(s) entière(s), séparées par des points-virgules.");
        }

        var parameters = new int[ranges.Length];
        for (var index = 0; index < ranges.Length; index++)
        {
            if (!int.TryParse(values[index], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
                || value < ranges[index].Minimum
                || value > ranges[index].Maximum)
            {
                throw new InvalidOperationException(
                    $"Paramètre invalide pour {modelName} : la valeur {index + 1} doit être comprise entre {ranges[index].Minimum} et {ranges[index].Maximum}.");
            }

            parameters[index] = value;
        }

        return parameters;
    }

    private static double[] ParseDoubleParameters(
        string? text,
        string modelName,
        params (double Minimum, double Maximum)[] ranges)
    {
        var values = (text ?? string.Empty).Split(
            ';',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (values.Length != ranges.Length)
        {
            throw new InvalidOperationException(
                $"Paramètres invalides pour {modelName} : saisissez {ranges.Length} valeur(s) numérique(s), séparées par des points-virgules.");
        }

        var parameters = new double[ranges.Length];
        for (var index = 0; index < ranges.Length; index++)
        {
            var parsed = double.TryParse(
                    values[index],
                    NumberStyles.Float,
                    FrenchCulture,
                    out var value)
                || double.TryParse(
                    values[index],
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out value);
            if (!parsed
                || !double.IsFinite(value)
                || value < ranges[index].Minimum
                || value > ranges[index].Maximum)
            {
                throw new InvalidOperationException(
                    $"Paramètre invalide pour {modelName} : la valeur {index + 1} doit être comprise entre {ranges[index].Minimum.ToString(CultureInfo.InvariantCulture)} et {ranges[index].Maximum.ToString(CultureInfo.InvariantCulture)}.");
            }

            parameters[index] = value;
        }

        return parameters;
    }

    private static void ValidateOptionalWindow(
        int window,
        int observationCount,
        int minimumWindow,
        string modelName)
    {
        if (window != 0 && (window < minimumWindow || window > observationCount))
        {
            throw new InvalidOperationException(
                $"{modelName} : la fenêtre doit être égale à 0 (tout l’historique) ou comprise entre {minimumWindow} et {observationCount} observations.");
        }
    }

    private static string FormatWindow(int window) =>
        window == 0 ? "tout l’historique" : window.ToString(CultureInfo.InvariantCulture);

    private static IReadOnlyList<double> CalculatePercentChanges(IReadOnlyList<double> closes)
    {
        if (closes.Count < 3)
        {
            throw new InvalidOperationException(
                "Le mode de prévision en pourcentage nécessite au moins trois clôtures pour calculer deux variations.");
        }

        if (closes.Any(value => value <= 0))
        {
            throw new InvalidOperationException(
                "Le mode de prévision en pourcentage nécessite des clôtures strictement positives.");
        }

        var changes = new double[closes.Count - 1];
        for (var index = 1; index < closes.Count; index++)
        {
            var change = CalculatePercentChange(closes[index], closes[index - 1]);
            if (!double.IsFinite(change))
            {
                throw new InvalidOperationException(
                    "Le calcul des variations en pourcentage dépasse la plage numérique prise en charge.");
            }

            changes[index - 1] = change;
        }

        return changes;
    }

    private static IReadOnlyList<double> ConvertPercentForecastToPrices(
        double latestClose,
        IReadOnlyList<double> percentageForecasts)
    {
        var prices = new double[percentageForecasts.Count];
        var previousPrice = latestClose;
        for (var index = 0; index < percentageForecasts.Count; index++)
        {
            var percentage = percentageForecasts[index];
            if (!double.IsFinite(percentage) || percentage < -100)
            {
                throw new InvalidOperationException(
                    "Une variation prévue inférieure à -100 % ne peut pas être convertie en cours.");
            }

            var ratio = 1 + percentage / 100;
            var price = previousPrice * ratio;
            if (!double.IsFinite(price))
            {
                throw new InvalidOperationException(
                    "La conversion des variations prévues en cours dépasse la plage numérique prise en charge.");
            }

            prices[index] = price;
            previousPrice = price;
        }

        return prices;
    }

    private static string FormatForecastSeries(IReadOnlyList<double> values) =>
        string.Join(
            " | ",
            values.Select((value, index) =>
                $"+{index + 1} {value.ToString("N2", FrenchCulture)}"));

    private static double CalculateMean(IReadOnlyList<double> values)
    {
        var scale = values.Max(value => Math.Abs(value));
        if (scale == 0)
        {
            return 0;
        }

        var mean = values.Average(value => value / scale) * scale;
        if (!double.IsFinite(mean))
        {
            throw new InvalidOperationException("La moyenne dépasse la plage numérique prise en charge.");
        }

        return mean;
    }

    private sealed record ForecastResult(string Name, IReadOnlyList<double> Values);

}