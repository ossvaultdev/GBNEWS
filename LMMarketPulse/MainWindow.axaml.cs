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
        SeriesDataList.ItemsSource = tokens
            .Select((value, index) => new MarketDataRow(index + 1, "—", "—", "—", "—", value, "—"))
            .ToArray();
    }

    private void UpdateMarketDataTables(IReadOnlyList<MarketBar> marketBars)
    {
        var rows = marketBars.Select((bar, index) => new MarketDataRow(
            index + 1,
            bar.Timestamp.ToLocalTime().ToString("dd/MM/yyyy HH:mm", FrenchCulture),
            FormatMarketValue(bar.Open),
            FormatMarketValue(bar.High),
            FormatMarketValue(bar.Low),
            FormatMarketValue(bar.Close),
            FormatMarketValue(bar.Volume))).ToArray();

        SeriesDataList.ItemsSource = rows;
        OhlcDataList.ItemsSource = rows;
        VolumeDataList.ItemsSource = rows;
    }

    private static string FormatMarketValue(double? value) =>
        value?.ToString("N2", FrenchCulture) ?? "—";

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
            double value;
            var parsed = usesSemicolonDelimiter
                ? double.TryParse(token, NumberStyles.Float, FrenchCulture, out value)
                    || double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                : double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

            if (!parsed || !double.IsFinite(value))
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
        if (observations[^1] == 0)
        {
            ForecastOutput.Text = "L’impulsion en pourcentage ne peut pas être calculée si la dernière observation est nulle.";
            return;
        }

        ForecastButton.IsEnabled = false;
        ForecastOutput.Text = "Calcul des prévisions…";

        try
        {
            if (useLinear)
            {
                forecasts.Add(new ForecastResult(
                    "Régression linéaire",
                    LinearTrendForecaster.Forecast(observations, horizon)));
            }

            if (useMovingAverage)
            {
                forecasts.Add(new ForecastResult(
                    "Moyenne mobile",
                    AdditionalForecastModels.MovingAverage(observations, horizon)));
            }

            if (useEma)
            {
                forecasts.Add(CreateTechnicalForecast(
                    "EMA (12/26)",
                    TechnicalIndicatorForecaster.Ema(observations, horizon)));
            }

            if (useStochastic)
            {
                forecasts.Add(CreateTechnicalForecast(
                    "Stochastic (14, 3, 3)",
                    TechnicalIndicatorForecaster.Stochastic(indicatorMarketBars, observations, horizon)));
            }

            if (useMacd)
            {
                forecasts.Add(CreateTechnicalForecast(
                    "MACD (12/26/9)",
                    TechnicalIndicatorForecaster.Macd(observations, horizon)));
            }

            if (useRsi)
            {
                forecasts.Add(CreateTechnicalForecast(
                    "RSI (14)",
                    TechnicalIndicatorForecaster.Rsi(observations, horizon)));
            }

            if (useIchimoku)
            {
                forecasts.Add(CreateTechnicalForecast(
                    "Ichimoku (9/26/52)",
                    TechnicalIndicatorForecaster.Ichimoku(indicatorMarketBars, observations, horizon)));
            }

            if (useDmi)
            {
                forecasts.Add(CreateTechnicalForecast(
                    "DMI (14)",
                    TechnicalIndicatorForecaster.Dmi(indicatorMarketBars, observations, horizon)));
            }

            if (useAdx)
            {
                forecasts.Add(CreateTechnicalForecast(
                    "ADX (14)",
                    TechnicalIndicatorForecaster.Adx(indicatorMarketBars, observations, horizon)));
            }

            if (useHolt)
            {
                forecasts.Add(new ForecastResult(
                    "Lissage exponentiel (Holt)",
                    AdditionalForecastModels.Holt(observations, horizon)));
            }

            if (useArima)
            {
                forecasts.Add(new ForecastResult(
                    "ARIMA (1,1,0)",
                    AdditionalForecastModels.Arima110(observations, horizon)));
            }

            if (useChronosBolt)
            {
                forecasts.Add(new ForecastResult(
                    "Chronos-Bolt-Tiny",
                    await _chronosBoltForecaster.ForecastAsync(
                        observations,
                        horizon,
                        message => ForecastOutput.Text = message)));
            }

            var averageForecasts = Enumerable.Range(0, horizon)
                .Select(period => CalculateMean(forecasts.Select(result => result.Values[period]).ToArray()))
                .ToArray();
            var lines = forecasts.Select(result =>
                $"{result.Name} : {FormatForecastSeries(result.Values)}").ToList();
            lines.Add($"Moyenne simple : {FormatForecastSeries(averageForecasts)}");
            lines.Add("Force d’impulsion : variation relative moyenne et accord entre modèles");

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

                var averageChange = CalculateMean(changes);
                var averageAbsoluteChange = CalculateMean(changes.Select(Math.Abs).ToArray());
                var agreement = forecasts.Count < 2
                    ? (double?)null
                    : averageAbsoluteChange == 0
                        ? 100
                        : Math.Abs(averageChange) / averageAbsoluteChange * 100;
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