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
    private readonly OllamaForecastClient _ollamaForecastClient = new();
    private MarketIndex? _selectedMarket;
    private bool _isLoadingMarketData;

    public MainWindow()
    {
        InitializeComponent();

        foreach (var market in MarketInstrumentCatalog.All)
        {
            MarketSelector.Items.Add(new ComboBoxItem
            {
                Content = market.Name,
                Tag = market
            });
        }

        MarketSelector.SelectedIndex = 0;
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
            var prices = instrument.Provider switch
            {
                MarketDataProvider.YahooFinance =>
                    await _marketDataClient.GetDailyClosingPricesAsync(instrument.Symbol, range),
                MarketDataProvider.CoinGecko =>
                    await _coinGeckoClient.GetDailyClosingPricesAsync(
                        instrument.ProviderId ?? instrument.Symbol,
                        range),
                _ => throw new InvalidOperationException("La source de données sélectionnée n’est pas prise en charge.")
            };
            SeriesInput.Text = string.Join(
                "; ",
                prices.Select(price => price.ToString("R", CultureInfo.InvariantCulture)));
            MarketDataStatus.Text = $"{prices.Count} cours quotidiens chargés pour {instrumentLabel}. Vous pouvez maintenant calculer la prévision.";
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

    private async void OnLoadOllamaModelsClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        LoadOllamaModelsButton.IsEnabled = false;
        OllamaModelStatus.Text = "Recherche des modèles Ollama sur localhost:11434…";
        OllamaModelSelector.Items.Clear();

        try
        {
            var models = await _ollamaForecastClient.GetModelsAsync();
            foreach (var model in models)
            {
                OllamaModelSelector.Items.Add(model);
            }

            OllamaModelSelector.SelectedIndex = models.Count > 0 ? 0 : -1;
            OllamaModelStatus.Text = models.Count == 0
                ? "Aucun modèle installé dans Ollama."
                : $"{models.Count} modèle(s) Ollama disponible(s).";
        }
        catch (HttpRequestException exception)
        {
            OllamaModelStatus.Text = $"Ollama ne répond pas sur localhost:11434 : {exception.Message}";
        }
        catch (TaskCanceledException)
        {
            OllamaModelStatus.Text = "La recherche des modèles Ollama a expiré.";
        }
        catch (JsonException exception)
        {
            OllamaModelStatus.Text = $"La réponse d’Ollama n’a pas pu être lue : {exception.Message}";
        }
        catch (InvalidOperationException exception)
        {
            OllamaModelStatus.Text = exception.Message;
        }
        finally
        {
            LoadOllamaModelsButton.IsEnabled = true;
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
        var useHolt = HoltModelOption.IsChecked == true;
        var useArima = ArimaModelOption.IsChecked == true;
        var useOllama = OllamaModelOption.IsChecked == true;
        if (!useLinear && !useMovingAverage && !useHolt && !useArima && !useOllama)
        {
            ForecastOutput.Text = "Sélectionnez au moins un modèle de prévision.";
            return;
        }

        var ollamaModel = OllamaModelSelector.SelectedItem as string;
        if (useOllama && string.IsNullOrWhiteSpace(ollamaModel))
        {
            ForecastOutput.Text = "Chargez les modèles Ollama puis sélectionnez-en un, ou décochez le modèle LLM.";
            return;
        }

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

            if (useOllama && ollamaModel is not null)
            {
                forecasts.Add(new ForecastResult(
                    $"LLM Ollama ({ollamaModel})",
                    await _ollamaForecastClient.ForecastAsync(ollamaModel, observations, horizon)));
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
            ForecastOutput.Text = $"Impossible de joindre Ollama : {exception.Message}";
        }
        catch (TaskCanceledException)
        {
            ForecastOutput.Text = "La prévision Ollama a expiré. Vérifiez le modèle puis réessayez.";
        }
        catch (JsonException exception)
        {
            ForecastOutput.Text = $"La réponse du modèle n’a pas pu être lue : {exception.Message}";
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