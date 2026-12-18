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
        var previousSymbol = (InstrumentSelector.SelectedItem as ComboBoxItem)?.Tag as string;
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
                Tag = instrument.Symbol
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
                Tag: string symbol,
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
            var prices = await _marketDataClient.GetDailyClosingPricesAsync(symbol, range);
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

    private void OnForecastClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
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

        try
        {
            var forecasts = LinearTrendForecaster.Forecast(observations, horizon);
            var lines = forecasts.Select((value, index) =>
                $"Période +{index + 1} : {value.ToString("N2", FrenchCulture)}");
            ForecastOutput.Text = string.Join(Environment.NewLine, lines);
        }
        catch (InvalidOperationException exception)
        {
            ForecastOutput.Text = exception.Message;
        }
    }

}