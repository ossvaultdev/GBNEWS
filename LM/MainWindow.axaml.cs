using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Controls;
using LM.Forecasting;
using LM.MarketData;

namespace LM;

public partial class MainWindow : Window
{
    private static readonly CultureInfo FrenchCulture = CultureInfo.GetCultureInfo("fr-FR");
    private readonly YahooFinanceClient _marketDataClient = new();

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void OnLoadMarketDataClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (SymbolSelector.SelectedItem is not ComboBoxItem { Tag: string symbol }
            || RangeSelector.SelectedItem is not ComboBoxItem { Tag: string range })
        {
            MarketDataStatus.Text = "Sélectionnez une action et une période d’historique.";
            return;
        }

        FetchMarketDataButton.IsEnabled = false;
        MarketDataStatus.Text = $"Récupération des cours de {symbol}…";

        try
        {
            var prices = await _marketDataClient.GetDailyClosingPricesAsync(symbol, range);
            SeriesInput.Text = string.Join(
                "; ",
                prices.Select(price => price.ToString("R", CultureInfo.InvariantCulture)));
            MarketDataStatus.Text = $"{prices.Count} cours quotidiens chargés pour {symbol}. Vous pouvez maintenant calculer la prévision.";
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
            FetchMarketDataButton.IsEnabled = true;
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