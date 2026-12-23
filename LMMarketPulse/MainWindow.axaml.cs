using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.Avalonia;
using LMMarketPulse.Forecasting;
using LMMarketPulse.MarketData;
using SkiaSharp;

namespace LMMarketPulse;

public partial class MainWindow : Window
{
    private static readonly CultureInfo EnglishCulture = CultureInfo.GetCultureInfo("en-US");
    private readonly YahooFinanceClient _marketDataClient = new();
    private readonly CoinGeckoClient _coinGeckoClient = new();
    private readonly ChronosBoltForecastClient _chronosBoltForecaster = new();
    private readonly MacroEconomicClient _macroEconomicClient = new();
    private readonly MarketDataRepository _corporateRepository = new();
    private readonly HttpClient _newsHttpClient = new();
    private readonly NewsSentimentAnalyzer _newsSentimentAnalyzer = new(
        Path.Combine(AppContext.BaseDirectory, "Models", "news-sentiment.onnx"));
    private readonly ObservableCollection<FinancialNewsItem> _newsItems = new();
    private readonly ObservableCollection<FinancialNewsItem> _newsInstrumentItems = new();
    private readonly ObservableCollection<MacroEconomicTableRow> _macroEconomicRows = new();
    private readonly ObservableCollection<CorporateActionTableRow> _corporateActionRows = new();
    private IReadOnlyList<MarketBar> _newsInstrumentBars = Array.Empty<MarketBar>();
    private IReadOnlyList<MarketBar> _corporateInstrumentBars = Array.Empty<MarketBar>();
    private IReadOnlyList<(DateTimeOffset Date, string Type, double? Amount, string Details)> _corporateActions =
        Array.Empty<(DateTimeOffset Date, string Type, double? Amount, string Details)>();
    private IReadOnlyList<(MacroEconomicSeries Series, MacroEconomicObservation Observation)> _macroEconomicMarkers =
        Array.Empty<(MacroEconomicSeries Series, MacroEconomicObservation Observation)>();
    private MarketIndex? _selectedCorporateMarket;
    private MarketIndex? _selectedNewsMarket;
    private MarketIndex? _selectedMarket;
    private bool _isLoadingMarketData;
    private bool _isUpdatingSeriesInput;
    private string? _marketDataSeriesText;
    private IReadOnlyList<MarketBar>? _loadedMarketBars;
    private ForecastChartData? _forecastChartData;
    private bool _newsWorkspaceInitialized;
    private bool _corporateWorkspaceInitialized;
    private bool _priceWorkspaceInitialized;
    private bool _isDownloadingMacroEconomicData;

    public MainWindow()
    {
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "MainWindow constructor start" + Environment.NewLine);
        InitializeComponent();
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "MainWindow InitializeComponent complete" + Environment.NewLine);
        LiveCharts.DefaultSettings.MaxTooltipsAndLegendsLabelsWidth = 420;
        Loaded += OnLoaded;
        SeriesInput.TextChanged += OnSeriesInputChanged;
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "MainWindow event setup complete" + Environment.NewLine);

        foreach (var market in MarketInstrumentCatalog.All)
        {
            MarketSelector.Items.Add(new ComboBoxItem
            {
                Content = market.Name,
                Tag = market
            });
        }

        MarketSelector.SelectedIndex = 0;
        foreach (var market in MarketInstrumentCatalog.All)
        {
            NewsMarketSelector.Items.Add(new ComboBoxItem
            {
                Content = market.Name,
                Tag = market
            });
        }
        NewsMarketSelector.SelectedIndex = 0;
        foreach (var market in MarketInstrumentCatalog.All)
        {
            CorporateMarketSelector.Items.Add(new ComboBoxItem
            {
                Content = market.Name,
                Tag = market
            });
        }
        CorporateMarketSelector.SelectedIndex = 0;
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "MainWindow selectors setup complete" + Environment.NewLine);
        MacroEconomicSeriesSelector.Items.Add(new ComboBoxItem
        {
            Content = "All Macro-Economic Data",
            Tag = null
        });
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "MainWindow macro all-item added" + Environment.NewLine);
        var macroSeriesCount = 0;
        foreach (var series in MacroEconomicClient.Catalog)
        {
            MacroEconomicSeriesSelector.Items.Add(new ComboBoxItem
            {
                Content = $"{series.Category} — {series.Name}",
                Tag = series
            });
            macroSeriesCount++;
        }
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), $"MainWindow macro catalog loop complete ({macroSeriesCount})" + Environment.NewLine);
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "MainWindow macro selection start" + Environment.NewLine);
        MacroEconomicSeriesSelector.SelectedIndex = 0;
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "MainWindow macro selector setup complete" + Environment.NewLine);
        UpdateManualSeriesTable();
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "MainWindow manual table complete" + Environment.NewLine);
        NewsList.ItemsSource = _newsItems;
        NewsInstrumentNewsList.ItemsSource = _newsInstrumentItems;
        MacroEconomicDataList.ItemsSource = _macroEconomicRows;
        CorporateActionsList.ItemsSource = _corporateActionRows;
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "MainWindow item sources complete" + Environment.NewLine);
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "MainWindow constructor complete" + Environment.NewLine);
    }

    private async void OnLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        ForecastChartsSection.IsVisible = true;
        if (PriceWorkspace.IsVisible && !_priceWorkspaceInitialized)
        {
            _priceWorkspaceInitialized = true;
            OnLoadMarketDataClick(null, null!);
        }
        await CalculateSelectedForecastsAsync();
    }

    private void OnPriceHeaderButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        PriceWorkspace.IsVisible = true;
        NewsWorkspace.IsVisible = false;
        CorporateWorkspace.IsVisible = false;
        if (!_priceWorkspaceInitialized)
        {
            _priceWorkspaceInitialized = true;
            OnLoadMarketDataClick(null, null!);
        }
    }

    private void OnNewsHeaderButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        PriceWorkspace.IsVisible = false;
        NewsWorkspace.IsVisible = true;
        CorporateWorkspace.IsVisible = false;

        if (_newsWorkspaceInitialized)
        {
            return;
        }

        _newsWorkspaceInitialized = true;
        OnRefreshNewsClick(null, null!);
        _ = LoadNewsInstrumentAsync();
    }

    private void OnCorporateHeaderButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        PriceWorkspace.IsVisible = false;
        NewsWorkspace.IsVisible = false;
        CorporateWorkspace.IsVisible = true;

        if (_corporateWorkspaceInitialized)
        {
            return;
        }

        _corporateWorkspaceInitialized = true;
        LoadCachedMacroEconomicData();
        MacroEconomicSeriesSelector.SelectedIndex = 0;
        _ = DownloadAllMacroEconomicDataAsync();
        _ = LoadCorporateInstrumentAsync();
    }

    private void OnNewsMarketSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (NewsMarketSelector.SelectedItem is not ComboBoxItem { Tag: MarketIndex market })
        {
            return;
        }

        _selectedNewsMarket = market;
        NewsInstrumentSelector.Items.Clear();
        foreach (var instrument in market.Instruments)
        {
            NewsInstrumentSelector.Items.Add(new ComboBoxItem
            {
                Content = $"{instrument.Name} ({instrument.Symbol})",
                Tag = instrument
            });
        }

        if (NewsInstrumentSelector.Items.Count > 0)
        {
            NewsInstrumentSelector.SelectedIndex = 0;
        }
    }

    private async void OnMacroEconomicSeriesSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        LoadCachedMacroEconomicData();
        if (MacroEconomicSeriesSelector.SelectedItem is not ComboBoxItem
            {
                Tag: MacroEconomicSeries series
            })
        {
            return;
        }

        if (_isDownloadingMacroEconomicData
            || _corporateRepository.GetMacroEconomicObservations(series.Provider, series.Code).Count > 0)
        {
            return;
        }

        await DownloadSelectedMacroEconomicDataAsync(series);
    }

    private async Task DownloadSelectedMacroEconomicDataAsync(MacroEconomicSeries series)
    {
        MacroEconomicStatus.Text = $"Downloading {series.Name}...";
        try
        {
            var observations = await _macroEconomicClient.DownloadAsync(series);
            _corporateRepository.SaveMacroEconomicObservations(
                series.Provider,
                series.Code,
                observations.Select(observation =>
                    (observation.Timestamp, observation.Value)));
            LoadCachedMacroEconomicData();
            MacroEconomicStatus.Text =
                $"{observations.Count} observations downloaded and saved for {series.Name}.";
        }
        catch (Exception exception)
        {
            MacroEconomicStatus.Text =
                $"Unable to download {series.Name}: {exception.Message}";
            LoadCachedMacroEconomicData();
        }
    }

    private async void OnDownloadMacroEconomicDataClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MacroEconomicSeriesSelector.SelectedIndex = 0;
        await DownloadAllMacroEconomicDataAsync();
    }

    private async Task DownloadAllMacroEconomicDataAsync()
    {
        if (_isDownloadingMacroEconomicData)
        {
            return;
        }

        _isDownloadingMacroEconomicData = true;
        var successes = 0;
        var failures = new List<string>();
        try
        {
            MacroEconomicStatus.Text =
                $"Downloading all {MacroEconomicClient.Catalog.Count} macro-economic series...";
            foreach (var series in MacroEconomicClient.Catalog)
            {
                try
                {
                    var observations = await _macroEconomicClient.DownloadAsync(series);
                    _corporateRepository.SaveMacroEconomicObservations(
                        series.Provider,
                        series.Code,
                        observations.Select(observation =>
                            (observation.Timestamp, observation.Value)));
                    successes++;
                }
                catch (Exception exception)
                {
                    failures.Add($"{series.Name}: {exception.Message}");
                }
            }
        }
        finally
        {
            Dispatcher.UIThread.Post(() =>
            {
                LoadCachedMacroEconomicData();
                MacroEconomicStatus.Text = failures.Count == 0
                    ? $"{successes} macro-economic series downloaded and saved to the local database."
                    : $"{successes} series downloaded. Failures: {string.Join("; ", failures)}";
                _isDownloadingMacroEconomicData = false;
                MacroEconomicDataList.ItemsSource = null;
                MacroEconomicDataList.ItemsSource = _macroEconomicRows;
            }, DispatcherPriority.Background);
        }
    }

    private void LoadCachedMacroEconomicData()
    {
        var selectedSeries = MacroEconomicSeriesSelector.SelectedItem is ComboBoxItem { Tag: MacroEconomicSeries series }
            ? series
            : null;
        var selectedSeriesList = selectedSeries is null
            ? MacroEconomicClient.Catalog
            : (IReadOnlyList<MacroEconomicSeries>)[selectedSeries];

        // Query each series once and compute the previous value in a single sorted pass.
        // (The former per-row filter/sort/search was O(N² log N) and froze the UI thread
        // at startup once the local database held a full macro-economic history.)
        var rows = new List<(MacroEconomicSeries Series, DateTimeOffset Timestamp, double Value, double? Previous)>();
        var markers = new List<(MacroEconomicSeries Series, MacroEconomicObservation Observation)>();
        foreach (var macroSeries in selectedSeriesList)
        {
            var observations = _corporateRepository
                .GetMacroEconomicObservations(macroSeries.Provider, macroSeries.Code)
                .OrderBy(observation => observation.Timestamp)
                .ToList();
            double? previousValue = null;
            foreach (var observation in observations)
            {
                rows.Add((macroSeries, observation.Timestamp, observation.Value, previousValue));
                markers.Add((macroSeries, new MacroEconomicObservation(observation.Timestamp, observation.Value)));
                previousValue = observation.Value;
            }
        }

        _macroEconomicMarkers = markers;

        _macroEconomicRows.Clear();
        foreach (var row in rows
                     .OrderByDescending(item => item.Timestamp))
        {
            var (sentimentScore, sentimentLabel) =
                CalculateMacroEconomicSentiment(row.Series, row.Value, row.Previous);

            _macroEconomicRows.Add(new MacroEconomicTableRow(
                row.Timestamp.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                $"{row.Series.Category} — {row.Series.Name}",
                $"{row.Value.ToString("0.######", EnglishCulture)} {row.Series.Unit}",
                $"{sentimentScore.ToString("+0.0;-0.0;0.0", EnglishCulture)}  {sentimentLabel}"));
        }
        MacroEconomicStatus.Text = rows.Count == 0
            ? "No macro-economic data is available yet."
            : $"{rows.Count} observations available in the local database.";
        RenderCorporateInstrumentCharts();
    }

    private static (double Score, string Label) CalculateMacroEconomicSentiment(
        MacroEconomicSeries series,
        double value,
        double? previousValue)
    {
        if (!previousValue.HasValue || previousValue.Value == 0)
        {
            return (0, "Neutral");
        }

        var percentChange = (value - previousValue.Value) / Math.Abs(previousValue.Value) * 100;
        var adverseCategories = series.Category is "Inflation" or "Labor"
            or "Monetary Policy" or "Interest Rate";
        var marketDirection = adverseCategories ? -percentChange : percentChange;
        var score = Math.Clamp(marketDirection * 2, -10, 10);
        var label = score >= 2
            ? "Positive"
            : score <= -2
                ? "Negative"
                : "Neutral";
        return (score, label);
    }

    private void OnCorporateMarketSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (CorporateMarketSelector.SelectedItem is not ComboBoxItem { Tag: MarketIndex market })
        {
            return;
        }

        _selectedCorporateMarket = market;
        CorporateInstrumentSelector.Items.Clear();
        foreach (var instrument in market.Instruments)
        {
            CorporateInstrumentSelector.Items.Add(new ComboBoxItem
            {
                Content = $"{instrument.Name} ({instrument.Symbol})",
                Tag = instrument
            });
        }

        if (CorporateInstrumentSelector.Items.Count > 0)
        {
            CorporateInstrumentSelector.SelectedIndex = 0;
        }
    }

    private void OnCorporateInstrumentSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (CorporateInstrumentSelector == null || CorporateInstrumentRangeSelector == null)
        {
            return;
        }
        if (ReferenceEquals(sender, CorporateInstrumentRangeSelector)
            || CorporateInstrumentSelector.SelectedItem is ComboBoxItem)
        {
            _ = LoadCorporateInstrumentAsync();
        }
    }

    private void OnCorporatePriceChartModeChanged(object? sender, SelectionChangedEventArgs e)
    {
        RenderCorporateInstrumentCharts();
    }

    private void OnCorporateMovingAverageChanged(object? sender, SelectionChangedEventArgs e)
    {
        RenderCorporateInstrumentCharts();
    }

    private void OnCorporateMacroEconomicPointsChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        RenderCorporateInstrumentCharts();
    }

    private void OnCorporateActionsPointsChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        RenderCorporateInstrumentCharts();
    }

    private void OnNeutralMacroEconomicPointsChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        RenderCorporateInstrumentCharts();
    }

    private async void OnLoadCorporateInstrumentClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await LoadCorporateInstrumentAsync();
    }

    private async Task LoadCorporateInstrumentAsync()
    {
        if (CorporateInstrumentSelector.SelectedItem is not ComboBoxItem
            {
                Tag: MarketInstrument instrument
            }
            || CorporateInstrumentRangeSelector.SelectedItem is not ComboBoxItem { Tag: string range })
        {
            return;
        }

        CorporateInstrumentStatus.Text = $"Loading {instrument.Name}...";
        try
        {
            IReadOnlyList<MarketBar> bars;
            if (instrument.Provider == MarketDataProvider.CoinGecko)
            {
                bars = await _coinGeckoClient.GetDailyMarketDataAsync(
                    instrument.ProviderId ?? instrument.Symbol,
                    range);
            }
            else
            {
                bars = await _marketDataClient.GetDailyMarketDataAsync(instrument.Symbol, range);
            }

            _corporateInstrumentBars = bars;
            RenderCorporateInstrumentCharts();
            CorporateInstrumentStatus.Text =
                $"{bars.Count} observations loaded for {instrument.Name}.";

            if (instrument.Provider == MarketDataProvider.YahooFinance)
            {
                CorporateActionsStatus.Text = "Downloading corporate actions...";
                var actions = await _marketDataClient.GetCorporateActionsAsync(instrument.Symbol);
                _corporateActionRows.Clear();
                foreach (var action in actions)
                {
                    _corporateActionRows.Add(new CorporateActionTableRow(
                        action.Date.ToLocalTime().ToString("yyyy-MM-dd"),
                        action.Type,
                        action.Amount?.ToString("0.######", EnglishCulture) ?? "—",
                        action.Details));
                }
                CorporateActionsStatus.Text = actions.Count == 0
                    ? "No corporate actions found for the available period or in the cache."
                    : $"{actions.Count} corporate actions available.";
                _corporateActions = actions;
                RenderCorporateInstrumentCharts();
            }
            else
            {
                _corporateActionRows.Clear();
                _corporateActions =
                    Array.Empty<(DateTimeOffset Date, string Type, double? Amount, string Details)>();
                _corporateActionRows.Add(new CorporateActionTableRow(
                    "—",
                    "N/A",
                    "—",
                    "Cryptocurrency instruments do not have stock corporate actions."));
                CorporateActionsStatus.Text =
                    "N/A — corporate actions are a stock-market concept.";
                RenderCorporateInstrumentCharts();
            }
        }
        catch (Exception exception)
        {
            CorporateInstrumentStatus.Text = $"Error: {exception.Message}";
        }
    }

    private void RenderCorporateInstrumentCharts()
    {
        if (_corporateInstrumentBars.Count == 0)
        {
            return;
        }

        var closes = _corporateInstrumentBars
            .Where(bar => bar.Close.HasValue)
            .Select(bar => bar.Close!.Value)
            .ToArray();
        var volumes = _corporateInstrumentBars
            .Select(bar => bar.Volume)
            .ToArray();
        var volumeChanges = new double?[volumes.Length];
        for (var index = 0; index < volumes.Length; index++)
        {
            if (index == 0)
            {
                volumeChanges[index] = volumes[index].HasValue ? 0 : null;
            }
            else if (volumes[index].HasValue
                     && volumes[index - 1].HasValue
                     && volumes[index - 1] != 0)
            {
                volumeChanges[index] = CalculatePercentChange(
                    volumes[index]!.Value,
                    volumes[index - 1]!.Value);
            }
        }

        var mode = (CorporatePriceChartModeSelector.SelectedItem as ListBoxItem)?.Tag?.ToString() switch
        {
            "Bars" => PriceChartMode.Bars,
            "Candles" => PriceChartMode.Candles,
            _ => PriceChartMode.Close
        };
        var data = new ForecastChartData(
            closes,
            _corporateInstrumentBars,
            Array.Empty<ForecastChartProjection>(),
            Array.Empty<double>(),
            Array.Empty<double>(),
            Array.Empty<double?>(),
            volumes,
            volumeChanges,
            Array.Empty<ForecastChartPanel>());
        ForecastChartPresenter.Render(
            data,
            mode,
            CorporateInstrumentPriceChart,
            CorporateInstrumentVolumeChart,
            CorporateInstrumentVolumeChangeChart,
            CorporateInstrumentIndicatorCharts,
            CorporateInstrumentChartStatus);

        var series = CorporateInstrumentPriceChart.Series?.ToList() ?? new List<ISeries>();
        var period = (CorporateMovingAverageSelector.SelectedItem as ComboBoxItem)?.Tag?.ToString();
        if (int.TryParse(period, out var movingAveragePeriod)
            && movingAveragePeriod > 0)
        {
            series.Add(CreateNewsMovingAverageSeries(closes, movingAveragePeriod));
        }

        foreach (var chartSeries in series.OfType<LineSeries<double?>>())
        {
            chartSeries.GeometrySize = 0;
        }
        if (CorporateActionsPointsOption.IsChecked == true)
        {
            AddCorporateActionMarkers(
                series,
                _corporateInstrumentBars,
                _corporateActions);
        }
        if (CorporateMacroEconomicPointsOption.IsChecked == true)
        {
            var macroEconomicMarkers = NeutralMacroEconomicPointsOption.IsChecked == true
                ? _macroEconomicMarkers
                : FilterNonNeutralMacroEconomicMarkers(_macroEconomicMarkers);
            AddMacroEconomicMarkers(
                series,
                _corporateInstrumentBars,
                macroEconomicMarkers);
        }
        CorporateInstrumentPriceChart.Series = series;
    }

    private static void AddCorporateActionMarkers(
        ICollection<ISeries> series,
        IReadOnlyList<MarketBar> bars,
        IReadOnlyList<(DateTimeOffset Date, string Type, double? Amount, string Details)> actions)
    {
        var markers = actions.Select(action =>
        {
            var label = action.Amount.HasValue
                ? $"{action.Date.ToLocalTime():yyyy-MM-dd} — {action.Type}: {action.Amount.Value.ToString("0.######", EnglishCulture)} — {action.Details}"
                : $"{action.Date.ToLocalTime():yyyy-MM-dd} — {action.Type}: {action.Details}";
            return (action.Date, Label: label);
        }).ToArray();
        AddDatedChartMarkers(series, bars, markers, "Corporate Actions",
            new SKColor(220, 38, 38), new SKColor(255, 255, 255), 9);
    }

    private static void AddMacroEconomicMarkers(
        ICollection<ISeries> series,
        IReadOnlyList<MarketBar> bars,
        IReadOnlyList<(MacroEconomicSeries Series, MacroEconomicObservation Observation)> observations)
    {
        var markers = observations.Select(item =>
            (
                item.Observation.Timestamp,
                Label: $"{item.Observation.Timestamp.ToLocalTime():yyyy-MM-dd} — {item.Series.Name}: " +
                       $"{item.Observation.Value.ToString("0.######", EnglishCulture)} {item.Series.Unit}"
            )).ToArray();
        AddDatedChartMarkers(series, bars, markers, "Macro-Economic Data",
            new SKColor(145, 145, 145), new SKColor(55, 55, 55), 7);
    }

    private static void AddDatedChartMarkers(
        ICollection<ISeries> series,
        IReadOnlyList<MarketBar> bars,
        IReadOnlyList<(DateTimeOffset Date, string Label)> markers,
        string name,
        SKColor fill,
        SKColor stroke,
        double geometrySize)
    {
        if (markers.Count == 0)
        {
            return;
        }

        var barsSorted = IsSortedByTimestamp(bars);
        var grouped = markers
            .Select(marker => (Marker: marker, Index: FindNearestBarIndex(bars, marker.Date, barsSorted)))
            .Where(item => item.Index >= 0)
            .GroupBy(item => item.Index)
            .ToDictionary(
                group => group.Key,
                group => group.Select(item => item.Marker.Label).ToArray());

        var points = grouped
            .Where(item => bars[item.Key].Close.HasValue)
            .Select(item => new ObservablePoint(item.Key, bars[item.Key].Close!.Value))
            .ToArray();
        if (points.Length == 0)
        {
            return;
        }

        series.Add(new ScatterSeries<ObservablePoint>
        {
            Name = name,
            Values = points,
            GeometrySize = geometrySize,
            Fill = new SolidColorPaint(fill),
            Stroke = new SolidColorPaint(stroke, 1),
            XToolTipLabelFormatter = point =>
            {
                var barIndex = (int)Math.Round(point.Coordinate.SecondaryValue);
                return barIndex >= 0 && barIndex < bars.Count
                    ? bars[barIndex].Timestamp.ToLocalTime().ToString("yyyy-MM-dd")
                    : string.Empty;
            },
            YToolTipLabelFormatter = point =>
            {
                var barIndex = (int)Math.Round(point.Coordinate.SecondaryValue);
                return grouped.TryGetValue(barIndex, out var labels)
                    ? string.Join(Environment.NewLine + Environment.NewLine, labels)
                    : string.Empty;
            }
        });
    }

    private static IReadOnlyList<(MacroEconomicSeries Series, MacroEconomicObservation Observation)>
        FilterNonNeutralMacroEconomicMarkers(
            IReadOnlyList<(MacroEconomicSeries Series, MacroEconomicObservation Observation)> markers)
    {
        // Single sorted pass per series instead of re-filtering/sorting the whole list per marker.
        var result = new List<(MacroEconomicSeries Series, MacroEconomicObservation Observation)>();
        foreach (var group in markers.GroupBy(marker => marker.Series.Code))
        {
            double? previous = null;
            foreach (var marker in group.OrderBy(item => item.Observation.Timestamp))
            {
                var (_, label) = CalculateMacroEconomicSentiment(
                    marker.Series,
                    marker.Observation.Value,
                    previous);
                if (!string.Equals(label, "Neutral", StringComparison.Ordinal))
                {
                    result.Add(marker);
                }
                previous = marker.Observation.Value;
            }
        }
        return result;
    }

    private static bool IsSortedByTimestamp(IReadOnlyList<MarketBar> bars)
    {
        for (var index = 1; index < bars.Count; index++)
        {
            if (bars[index].Timestamp < bars[index - 1].Timestamp)
            {
                return false;
            }
        }
        return true;
    }

    private static int FindNearestBarIndex(IReadOnlyList<MarketBar> bars, DateTimeOffset date, bool barsSorted)
    {
        if (bars.Count == 0)
        {
            return -1;
        }

        if (barsSorted)
        {
            // Binary search for the first bar at or after the date, then compare with its neighbour.
            int low = 0, high = bars.Count - 1;
            while (low < high)
            {
                var mid = (low + high) / 2;
                if (bars[mid].Timestamp < date)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid;
                }
            }
            if (low > 0
                && (date - bars[low - 1].Timestamp).Duration() <= (bars[low].Timestamp - date).Duration())
            {
                return low - 1;
            }
            return low;
        }

        var closestIndex = -1;
        var closestDistance = TimeSpan.MaxValue;
        for (var index = 0; index < bars.Count; index++)
        {
            var distance = bars[index].Timestamp >= date
                ? bars[index].Timestamp - date
                : date - bars[index].Timestamp;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = index;
            }
        }
        return closestIndex;
    }

    private void OnNewsInstrumentSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (NewsInstrumentSelector == null || NewsInstrumentRangeSelector == null)
        {
            return;
        }

        if (ReferenceEquals(sender, NewsInstrumentRangeSelector))
        {
            _ = LoadNewsInstrumentAsync();
            return;
        }

        if (NewsInstrumentSelector.SelectedItem is ComboBoxItem)
        {
            _ = LoadNewsInstrumentAsync();
        }
    }

    private async void OnLoadNewsInstrumentClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await LoadNewsInstrumentAsync();
    }

    private async Task LoadNewsInstrumentAsync()
    {
        if (NewsInstrumentSelector.SelectedItem is not ComboBoxItem
            {
                Tag: MarketInstrument instrument,
                Content: string instrumentLabel
            }
            || NewsInstrumentRangeSelector.SelectedItem is not ComboBoxItem { Tag: string range })
        {
            return;
        }

        NewsInstrumentStatus.Text = $"Loading {instrumentLabel}...";
        try
        {
            var bars = instrument.Provider switch
            {
                MarketDataProvider.YahooFinance =>
                    await _marketDataClient.GetDailyMarketDataAsync(instrument.Symbol, range),
                MarketDataProvider.CoinGecko =>
                    await _coinGeckoClient.GetDailyMarketDataAsync(
                        instrument.ProviderId ?? instrument.Symbol,
                        range),
                _ => throw new InvalidOperationException("The selected data source is not supported.")
            };
            _newsInstrumentBars = bars;
            RenderNewsInstrumentCharts();
            await RefreshInstrumentNewsAsync(instrument);
            NewsInstrumentStatus.Text = $"{bars.Count} observations loaded for {instrumentLabel}.";
        }
        catch (Exception exception)
        {
            NewsInstrumentStatus.Text = $"Unable to load {instrumentLabel}: {exception.Message}";
        }
    }

    private void OnNewsPriceChartModeChanged(object? sender, SelectionChangedEventArgs e)
    {
        RenderNewsInstrumentCharts();
    }

    private void OnNewsMovingAverageChanged(object? sender, SelectionChangedEventArgs e)
    {
        RenderNewsInstrumentCharts();
    }

    private void OnGlobalNewsPointsChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        RenderNewsInstrumentCharts();
    }

    private void OnInstrumentNewsPointsChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        RenderNewsInstrumentCharts();
    }

    private void OnNeutralNewsPointsChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        RenderNewsInstrumentCharts();
    }

    private void RenderNewsInstrumentCharts()
    {
        if (_newsInstrumentBars.Count == 0)
        {
            return;
        }

        var bars = _newsInstrumentBars.Where(bar => bar.Close.HasValue).ToArray();
        var closes = bars.Select(bar => bar.Close!.Value).ToArray();
        var volumes = bars.Select(bar => bar.Volume).ToArray();
        var volumeChanges = new double?[bars.Length];
        for (var index = 0; index < bars.Length; index++)
        {
            if (index == 0)
            {
                volumeChanges[index] = bars[index].Volume.HasValue ? 0 : null;
            }
            else if (bars[index].Volume.HasValue
                     && bars[index - 1].Volume.HasValue
                     && bars[index - 1].Volume != 0)
            {
                volumeChanges[index] = CalculatePercentChange(
                    bars[index].Volume!.Value,
                    bars[index - 1].Volume!.Value);
            }
        }

        var mode = (NewsPriceChartModeSelector.SelectedItem as ListBoxItem)?.Tag?.ToString() switch
        {
            "Bars" => PriceChartMode.Bars,
            "Candles" => PriceChartMode.Candles,
            _ => PriceChartMode.Close
        };
        var data = new ForecastChartData(
            closes,
            bars,
            Array.Empty<ForecastChartProjection>(),
            Array.Empty<double>(),
            Array.Empty<double>(),
            Array.Empty<double?>(),
            volumes,
            volumeChanges,
            Array.Empty<ForecastChartPanel>());
        ForecastChartPresenter.Render(
            data,
            mode,
            NewsInstrumentPriceChart,
            NewsInstrumentVolumeChart,
            NewsInstrumentVolumeChangeChart,
            NewsInstrumentIndicatorCharts,
            NewsInstrumentChartStatus);
        NewsInstrumentPriceChart.TooltipBackgroundPaint =
            new SolidColorPaint(new SKColor(255, 255, 255, 128));
        NewsInstrumentPriceChart.TooltipTextPaint =
            new SolidColorPaint(new SKColor(55, 65, 81));
        NewsInstrumentPriceChart.TooltipTextSize = 11;

        var series = NewsInstrumentPriceChart.Series?.ToList() ?? new List<ISeries>();
        var period = (NewsMovingAverageSelector.SelectedItem as ComboBoxItem)?.Tag?.ToString();
        if (int.TryParse(period, out var movingAveragePeriod)
            && movingAveragePeriod > 0)
        {
            series.Add(CreateNewsMovingAverageSeries(closes, movingAveragePeriod));
        }

        var (instrumentNewsByIndex, globalNewsByIndex) = CreateNewsMarkersByBarIndex(bars);
        instrumentNewsByIndex = FilterNeutralNewsMarkers(
            instrumentNewsByIndex,
            NeutralNewsPointsOption.IsChecked == true);
        globalNewsByIndex = FilterNeutralNewsMarkers(
            globalNewsByIndex,
            NeutralNewsPointsOption.IsChecked == true);
        if (GlobalNewsPointsOption.IsChecked == true)
        {
            AddNewsMarkerSeries(
                series,
                bars,
                globalNewsByIndex,
                "Global News",
                new SKColor(145, 145, 145),
                new SKColor(55, 55, 55),
                7,
                false);
        }
        if (InstrumentNewsPointsOption.IsChecked == true)
        {
            AddNewsMarkerSeries(
                series,
                bars,
                instrumentNewsByIndex,
                "Instrument news",
                new SKColor(220, 38, 38),
                new SKColor(255, 255, 255),
                10,
                true);
        }

        NewsInstrumentPriceChart.Series = series;
    }

    private static Dictionary<int, IReadOnlyList<string>> FilterNeutralNewsMarkers(
        IReadOnlyDictionary<int, IReadOnlyList<string>> newsByIndex,
        bool includeNeutralNews)
    {
        if (includeNeutralNews)
        {
            return newsByIndex.ToDictionary(pair => pair.Key, pair => pair.Value);
        }

        return newsByIndex
            .Select(pair => new
            {
                pair.Key,
                News = pair.Value
                    .Where(news =>
                    {
                        var sentimentLine = news
                            .Split('\n')
                            .LastOrDefault(line => line.StartsWith("Market sentiment:", StringComparison.Ordinal));
                        return sentimentLine is null
                            || !Regex.IsMatch(
                                sentimentLine,
                                @"(?<![\d.-])(?:0\.0|[-+]0\.0)(?![\d])");
                    })
                    .ToList()
            })
            .Where(pair => pair.News.Count > 0)
            .ToDictionary(pair => pair.Key, pair => (IReadOnlyList<string>)pair.News);
    }

    private static void AddNewsMarkerSeries(
        ICollection<ISeries> series,
        IReadOnlyList<MarketBar> bars,
        IReadOnlyDictionary<int, IReadOnlyList<string>> newsByIndex,
        string name,
        SKColor fill,
        SKColor stroke,
        double geometrySize,
        bool spreadPoints)
    {
        if (newsByIndex.Count == 0)
        {
            return;
        }

        var newsPoints = newsByIndex
            .SelectMany(marker =>
            {
                if (!spreadPoints || marker.Value.Count == 1)
                {
                    return
                    [
                        new ObservablePoint(marker.Key, bars[marker.Key].Close!.Value)
                    ];
                }

                var count = marker.Value.Count;
                return Enumerable.Range(0, count)
                    .Select(index =>
                    {
                        var offset = (index / (double)(count - 1) - 0.5) * 0.8;
                        return new ObservablePoint(marker.Key + offset, bars[marker.Key].Close!.Value);
                    });
            })
            .ToArray();
        series.Add(new ScatterSeries<ObservablePoint>
        {
            Name = name,
            Values = newsPoints,
            GeometrySize = geometrySize,
            Fill = new SolidColorPaint(fill),
            Stroke = new SolidColorPaint(stroke, 1),
            XToolTipLabelFormatter = point =>
            {
                var barIndex = (int)Math.Round(point.Coordinate.SecondaryValue);
                return barIndex >= 0 && barIndex < bars.Count
                    ? bars[barIndex].Timestamp.ToLocalTime().ToString("yyyy-MM-dd")
                    : string.Empty;
            },
            YToolTipLabelFormatter = point =>
                newsByIndex.TryGetValue(
                    (int)Math.Round(point.Coordinate.SecondaryValue),
                    out var news)
                    ? string.Join(Environment.NewLine + Environment.NewLine, news)
                    : string.Empty
        });
    }

    private static LineSeries<double?> CreateNewsMovingAverageSeries(
        IReadOnlyList<double> values,
        int period)
    {
        var movingAverage = new double?[values.Count];
        for (var index = 0; index < values.Count; index++)
        {
            if (index + 1 < period)
            {
                continue;
            }

            movingAverage[index] = values
                .Skip(index + 1 - period)
                .Take(period)
                .Average();
        }

        return new LineSeries<double?>
        {
            Name = $"Moving average ({period})",
            Values = movingAverage,
            Stroke = new SolidColorPaint(new SKColor(123, 92, 176), 2),
            GeometrySize = 0,
            Fill = null
        };
    }

    private (
        Dictionary<int, IReadOnlyList<string>> InstrumentNews,
        Dictionary<int, IReadOnlyList<string>> GlobalNews)
        CreateNewsMarkersByBarIndex(IReadOnlyList<MarketBar> bars)
    {
        var instrumentResult = new Dictionary<int, IReadOnlyList<string>>();
        var globalResult = new Dictionary<int, IReadOnlyList<string>>();
        var globalNews = _newsItems
            .GroupBy(item => item.Published.ToLocalTime().Date)
            .ToDictionary(group => group.Key, group => group.ToArray());

        foreach (var item in _newsInstrumentItems)
        {
            var newsDate = item.Published.ToLocalTime().Date;
            var barIndex = -1;
            for (var index = 0; index < bars.Count; index++)
            {
                var barDate = bars[index].Timestamp.ToLocalTime().Date;
                if (barDate <= newsDate)
                {
                    barIndex = index;
                    continue;
                }

                if (barIndex < 0)
                {
                    barIndex = index;
                }
                break;
            }

            if (barIndex < 0)
            {
                continue;
            }

            if (!instrumentResult.TryGetValue(barIndex, out var existing))
            {
                instrumentResult[barIndex] = [FormatNewsMarkerTooltip(item)];
            }
            else
            {
                instrumentResult[barIndex] =
                    existing.Append(FormatNewsMarkerTooltip(item)).ToArray();
            }
        }

        for (var index = 0; index < bars.Count; index++)
        {
            var date = bars[index].Timestamp.ToLocalTime().Date;

            if (globalNews.TryGetValue(date, out var globalItems))
            {
                globalResult[index] = globalItems.Select(FormatNewsMarkerTooltip).ToArray();
            }
        }

        return (instrumentResult, globalResult);
    }

    private static string FormatNewsMarkerTooltip(FinancialNewsItem item) =>
        $"Date/time: {item.PublishedText}\n" +
        $"Source: {item.Source}\n" +
        $"Underlying: {item.Underlying}\n" +
        $"News: {item.Headline}\n" +
        $"Market sentiment: {item.SentimentText}";

    private async Task RefreshInstrumentNewsAsync(MarketInstrument instrument)
    {
        var query = Uri.EscapeDataString($"{instrument.Name} {instrument.Symbol} markets");
        var url = $"https://news.google.com/rss/search?q={query}&hl=en-US&gl=US&ceid=US:en";
        NewsInstrumentNewsStatus.Text = "Downloading instrument news...";
        try
        {
            using var response = await _newsHttpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            await using var stream = await response.Content.ReadAsStreamAsync();
            var document = await XDocument.LoadAsync(stream, LoadOptions.None, default);
            var items = document
                .Descendants("item")
                .Select(ParseNewsItem)
                .ToList();

            _newsInstrumentItems.Clear();
            foreach (var item in items)
            {
                var sentiment = _newsSentimentAnalyzer.Analyze(item.Headline);
                item.SentimentScore = sentiment.Score;
                item.SentimentLabel = sentiment.Label;
                item.Underlying = $"{instrument.Name} ({instrument.Symbol})";
                _newsInstrumentItems.Add(item);
            }
            NewsInstrumentNewsStatus.Text =
                $"Source: Google News RSS — {_newsInstrumentItems.Count} news";
        }
        catch (Exception exception)
        {
            _newsInstrumentItems.Clear();
            NewsInstrumentNewsStatus.Text =
                $"Unable to load instrument news: {exception.Message}";
        }
        finally
        {
            RenderNewsInstrumentCharts();
        }
    }

    private async void OnRefreshNewsClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Button refreshButton)
        {
            refreshButton.IsEnabled = false;
        }

        try
        {
            var periodItem = NewsPeriodSelector.SelectedItem as ComboBoxItem;
            var period = periodItem?.Tag?.ToString() ?? "1m";
            var end = DateTimeOffset.UtcNow;
            var start = period switch
            {
                "3m" => end.AddMonths(-3),
                "6m" => end.AddMonths(-6),
                "1y" => end.AddYears(-1),
                _ => end.AddMonths(-1)
            };
            var query = Uri.EscapeDataString(
                $"global financial markets economy stocks after:{start:yyyy-MM-dd} before:{end:yyyy-MM-dd}");
            var url = $"https://news.google.com/rss/search?q={query}&hl=en-US&gl=US&ceid=US:en";

            if (!_newsHttpClient.DefaultRequestHeaders.UserAgent.Any())
            {
                _newsHttpClient.DefaultRequestHeaders.UserAgent.ParseAdd("LMMarketPulse/1.0");
            }

            NewsStatus.Text = "Downloading from Google News RSS...";
            using var response = await _newsHttpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            await using var stream = await response.Content.ReadAsStreamAsync();
            var document = await XDocument.LoadAsync(stream, LoadOptions.None, default);

            var items = document
                .Descendants("item")
                .Select(ParseNewsItem)
                .Where(item => item.Published >= start)
                .OrderByDescending(item => item.Published)
                .Take(100)
                .ToList();

            _newsItems.Clear();
            foreach (var item in items)
            {
                var sentiment = _newsSentimentAnalyzer.Analyze(item.Headline);
                item.SentimentScore = sentiment.Score;
                item.SentimentLabel = sentiment.Label;
                _newsItems.Add(item);
            }
            NewsStatus.Text = $"Source: Google News RSS — {_newsItems.Count} news";
        }
        catch (Exception exception)
        {
            _newsItems.Clear();
            _newsItems.Add(new FinancialNewsItem(
                DateTimeOffset.Now,
                "—",
                "—",
                $"Unable to refresh global financial news: {exception.Message}"));
            NewsStatus.Text = "Source unavailable";
        }
        finally
        {
            RenderNewsInstrumentCharts();
            if (sender is Button refreshButtonToRestore)
            {
                refreshButtonToRestore.IsEnabled = true;
            }
        }
    }

    private static FinancialNewsItem ParseNewsItem(XElement item)
    {
        var publishedText = item.Element("pubDate")?.Value?.Trim();
        var published = DateTimeOffset.TryParse(
            publishedText,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeUniversal,
            out var parsedPublished)
            ? parsedPublished.ToUniversalTime()
            : DateTimeOffset.UtcNow;

        var rawHeadline = item.Element("title")?.Value?.Trim() ?? "Untitled news";
        var headline = Regex.Replace(rawHeadline, @"\s-\s[^-]+$", string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(headline))
        {
            headline = rawHeadline;
        }

        var description = item.Element("description")?.Value ?? string.Empty;
        var underlying = ExtractUnderlyings($"{headline} {description}");
        var source = item.Element("source")?.Value?.Trim();
        if (string.IsNullOrWhiteSpace(source))
        {
            source = "—";
        }

        return new FinancialNewsItem(published, source, underlying, headline);
    }

    private static string ExtractUnderlyings(string text)
    {
        var underlyings = new List<string>();
        var knownUnderlyings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["S&P 500"] = "S&P 500",
            ["NASDAQ"] = "NASDAQ",
            ["Dow Jones"] = "Dow Jones",
            ["EUR/USD"] = "EUR/USD",
            ["USD/EUR"] = "USD/EUR",
            ["Bitcoin"] = "Bitcoin",
            ["BTC"] = "BTC",
            ["Gold"] = "Gold",
            ["Crude Oil"] = "Crude Oil",
            ["Apple"] = "AAPL",
            ["Microsoft"] = "MSFT",
            ["Tesla"] = "TSLA",
            ["Nvidia"] = "NVDA",
            ["Amazon"] = "AMZN",
            ["Meta"] = "META",
            ["Alphabet"] = "GOOGL",
            ["JPMorgan"] = "JPM"
        };

        foreach (var known in knownUnderlyings)
        {
            if (text.Contains(known.Key, StringComparison.OrdinalIgnoreCase) &&
                !underlyings.Contains(known.Value, StringComparer.OrdinalIgnoreCase))
            {
                underlyings.Add(known.Value);
            }
        }

        foreach (Match match in Regex.Matches(text, @"(?:\$)([A-Z]{1,5})\b"))
        {
            var ticker = match.Groups[1].Value;
            if (!underlyings.Contains(ticker, StringComparer.OrdinalIgnoreCase))
            {
                underlyings.Add(ticker);
            }
        }

        return underlyings.Count == 0 ? "—" : string.Join(", ", underlyings);
    }

    private void OnExitHeaderButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }

    private void OnPriceChartModeChanged(object? sender, SelectionChangedEventArgs e)
    {
        RenderForecastCharts();
    }

    private void OnPriceForecastChartPointerEntered(object? sender, PointerEventArgs e)
    {
        if (_forecastChartData is null)
        {
            return;
        }

        var position = e.GetPosition(PriceForecastChart);
        var selectedPrice = ForecastChartPresenter.UpdateCrosshair(
            PriceForecastChart,
            _forecastChartData,
            position.X,
            position.Y,
            out var index);
        UpdateSecondaryCrosshairs(index);
        UpdatePriceCrosshairLabel(position.X, position.Y, selectedPrice);
    }

    private void OnPriceForecastChartPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_forecastChartData is null)
        {
            return;
        }

        var position = e.GetPosition(PriceForecastChart);
        var selectedPrice = ForecastChartPresenter.UpdateCrosshair(
            PriceForecastChart,
            _forecastChartData,
            position.X,
            position.Y,
            out var index);
        UpdateSecondaryCrosshairs(index);
        UpdatePriceCrosshairLabel(position.X, position.Y, selectedPrice);
    }

    private void OnPriceForecastChartPointerExited(object? sender, PointerEventArgs e)
    {
        PriceCrosshairLabel.IsVisible = false;
    }

    private void ClearAllChartCrosshairs()
    {
        ForecastChartPresenter.ClearCrosshair(PriceForecastChart);
        ForecastChartPresenter.ClearCrosshair(VolumeChart);
        ForecastChartPresenter.ClearCrosshair(VolumeChangeChart);

        foreach (var tab in IndicatorChartsPanel.Items.OfType<TabItem>())
        {
            if (tab.Content is Border { Child: CartesianChart chart })
            {
                ForecastChartPresenter.ClearCrosshair(chart);
            }
        }
    }

    private void UpdateSecondaryCrosshairs(int index)
    {
        if (_forecastChartData is null || index < 0)
        {
            return;
        }

        ForecastChartPresenter.UpdateVerticalCrosshair(VolumeChart, _forecastChartData.Volume, index);
        ForecastChartPresenter.UpdateVerticalCrosshair(VolumeChangeChart, _forecastChartData.VolumeChange, index);

        foreach (var tab in IndicatorChartsPanel.Items.OfType<TabItem>())
        {
            if (tab.Content is Border { Child: CartesianChart chart } &&
                chart.Tag is IndicatorChartMetadata metadata)
            {
                ForecastChartPresenter.UpdateVerticalCrosshair(chart, metadata, index);
            }
        }
    }

    private void OnVolumeChartPointerEntered(object? sender, PointerEventArgs e)
    {
        UpdateVolumeCrosshairs(VolumeChart, _forecastChartData?.Volume, VolumeChangeChart, _forecastChartData?.VolumeChange, e);
    }

    private void OnVolumeChartPointerMoved(object? sender, PointerEventArgs e)
    {
        UpdateVolumeCrosshairs(VolumeChart, _forecastChartData?.Volume, VolumeChangeChart, _forecastChartData?.VolumeChange, e);
    }

    private void OnVolumeChangeChartPointerEntered(object? sender, PointerEventArgs e)
    {
        UpdateVolumeCrosshairs(VolumeChangeChart, _forecastChartData?.VolumeChange, VolumeChart, _forecastChartData?.Volume, e);
    }

    private void OnVolumeChangeChartPointerMoved(object? sender, PointerEventArgs e)
    {
        UpdateVolumeCrosshairs(VolumeChangeChart, _forecastChartData?.VolumeChange, VolumeChart, _forecastChartData?.Volume, e);
    }

    private void UpdateVolumeCrosshairs(
        CartesianChart sourceChart,
        IReadOnlyList<double?>? sourceValues,
        CartesianChart otherChart,
        IReadOnlyList<double?>? otherValues,
        PointerEventArgs e)
    {
        if (sourceValues is null || otherValues is null)
        {
            return;
        }

        var position = e.GetPosition(sourceChart);
        var index = ForecastChartPresenter.UpdateVerticalCrosshair(
            sourceChart,
            sourceValues,
            position.X,
            position.Y);
        if (index >= 0)
        {
            ForecastChartPresenter.UpdateVerticalCrosshair(otherChart, otherValues, index);
            if (_forecastChartData is not null)
            {
                ForecastChartPresenter.UpdateCrosshair(PriceForecastChart, _forecastChartData, index);
            }
        }
    }

    private void UpdatePriceCrosshairLabel(double pointerX, double pointerY, double selectedPrice)
    {
        if (!double.IsFinite(selectedPrice))
        {
            PriceCrosshairLabel.IsVisible = false;
            return;
        }

        PriceCrosshairLabelText.Text = $"Price: {selectedPrice.ToString("N2", EnglishCulture)}";
        PriceCrosshairLabel.IsVisible = true;

        var labelWidth = PriceCrosshairLabel.Bounds.Width;
        var labelHeight = PriceCrosshairLabel.Bounds.Height;
        var left = pointerX + 8;
        if (left + labelWidth > PriceForecastChart.Bounds.Width)
        {
            left = pointerX - labelWidth - 8;
        }

        var top = pointerY - labelHeight - 8;
        if (top < 0)
        {
            top = pointerY + 8;
        }

        left = Math.Max(0, left);
        top = Math.Max(0, top);
        PriceCrosshairLabel.Margin = new Thickness(left, top, 0, 0);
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

        var mode = (PriceChartModeSelector.SelectedItem as ListBoxItem)?.Tag?.ToString() switch
        {
            "Candles" => PriceChartMode.Candles,
            "Bars" => PriceChartMode.Bars,
            _ => PriceChartMode.Close
        };
        ForecastChartPresenter.Render(
            _forecastChartData,
            mode,
            PriceForecastChart,
            VolumeChart,
            VolumeChangeChart,
            IndicatorChartsPanel,
            ForecastChartStatus);
        UpdateMainChartLegend();
        ForecastChartsSection.IsVisible = true;
    }

    private void UpdateMainChartLegend()
    {
        MainChartLegend.Children.Clear();
        IchimokuChartLegend.Children.Clear();

        if (MovingAverageModelOption.IsChecked == true)
        {
            var period = ParseIntegerParameters(
                MovingAveragePeriodInput.Text,
                "Moyenne mobile",
                (1, 100000))[0];
            AddMainChartLegendItem($"Moving average ({period})", "#7B5CB0");
        }

        if (EmaModelOption.IsChecked == true)
        {
            var parameters = ParseIntegerParameters(
                EmaPeriodsInput.Text,
                "EMA",
                (2, 10000),
                (2, 10000));
            AddMainChartLegendItem($"EMA rapide ({parameters[0]})", "#174A7E");
            AddMainChartLegendItem($"EMA lente ({parameters[1]})", "#DD6E1F");
        }

        if (IchimokuModelOption.IsChecked == true)
        {
            var parameters = ParseIntegerParameters(
                IchimokuPeriodsInput.Text,
                "Ichimoku",
                (1, 10000),
                (1, 10000),
                (1, 10000));
            AddMainChartLegendItem(IchimokuChartLegend, "Ichimoku conversion", "#174A7E");
            AddMainChartLegendItem(IchimokuChartLegend, "Ichimoku base", "#DD6E1F");
            AddMainChartLegendItem(IchimokuChartLegend, "Ichimoku span A", "#228B66");
            AddMainChartLegendItem(IchimokuChartLegend, $"Ichimoku span B ({parameters[2]})", "#B04C4C");
        }
    }

    private void AddMainChartLegendItem(string name, string colorHex)
    {
        AddMainChartLegendItem(MainChartLegend, name, colorHex);
    }

    private static void AddMainChartLegendItem(StackPanel legend, string name, string colorHex)
    {
        legend.Children.Add(new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            Spacing = 4,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            Children =
            {
                new Border
                {
                    Width = 14,
                    Height = 3,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
                    Background = SolidColorBrush.Parse(colorHex)
                },
                new TextBlock
                {
                    Text = name,
                    FontSize = 10,
                    Foreground = new SolidColorBrush(Color.Parse("#172B4D"))
                }
            }
        });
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
                bar.Timestamp.ToLocalTime().ToString("MM/dd/yyyy HH:mm", EnglishCulture),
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
        value?.ToString("N2", EnglishCulture) ?? "—";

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
            ? $"{percentChange.ToString("+#,##0.00;-#,##0.00;0.00", EnglishCulture)} %"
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
            ? double.TryParse(token, NumberStyles.Float, EnglishCulture, out value)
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
            ? "No instrument matches this filter."
            : string.Empty;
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
            MarketDataStatus.Text = "Select a market, instrument, and history period.";
            return;
        }

        _isLoadingMarketData = true;
        FetchMarketDataButton.IsEnabled = false;
        MarketSelector.IsEnabled = false;
        InstrumentSearchInput.IsEnabled = false;
        InstrumentSelector.IsEnabled = false;
        RangeSelector.IsEnabled = false;
        MarketDataStatus.Text = $"Fetching prices for {instrumentLabel}…";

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
                _ => throw new InvalidOperationException("The selected data source is not supported.")
            };
            var closingPrices = marketBars
                .Where(bar => bar.Close.HasValue)
                .Select(bar => bar.Close!.Value)
                .ToArray();
            if (closingPrices.Length < 2)
            {
                throw new InvalidOperationException(
                    "At least two closing prices are required for forecasting.");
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
            SeriesTabs.SelectedIndex = 1;
            MarketDataStatus.Text =
                $"{closingPrices.Length} closing prices loaded for {instrumentLabel}, with OHLC and volume fields available.";
            await CalculateSelectedForecastsAsync();
        }
        catch (HttpRequestException exception)
        {
            MarketDataStatus.Text = $"Unable to fetch prices: {exception.Message}";
        }
        catch (TaskCanceledException)
        {
            MarketDataStatus.Text = "The price request timed out. Check your connection and try again.";
        }
        catch (JsonException exception)
        {
            MarketDataStatus.Text = $"The response could not be read: {exception.Message}";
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
        await CalculateSelectedForecastsAsync();
    }

    private void OnForecastInfoClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var closeButton = new Button
        {
            Content = "Close",
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
            Padding = new Thickness(16, 8)
        };

        var informationWindow = new Window
        {
            Title = "Forecast model information",
            Width = 620,
            Height = 320,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new Border
            {
                Padding = new Thickness(20),
                Child = new StackPanel
                {
                    Spacing = 12,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = "For models with a window of 0, all history is used for the calculation. EMA, MACD, RSI, DMI and ADX require at least as many prices as their longest period. Stochastic, Ichimoku, DMI and ADX also require complete OHLC data.",
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap
                        },
                        new TextBlock
                        {
                            Text = "EMA, Stochastic, MACD, RSI, Ichimoku, DMI and ADX produce directional projections based on the signal and average amplitude of the last 14 moves. Stochastic, Ichimoku, DMI and ADX require OHLC data retrieved from the market.",
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap
                        },
                        new TextBlock
                        {
                            Text = "Chronos-Bolt-Tiny uses a quantized community ONNX export (~10 MB), downloaded on first use and cached locally. Only the median (q50) is used. The identified TTM export does not indicate a verifiable license; no Chronos-T5 export was validated. Moirai is excluded because its license is non-commercial.",
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap
                        },
                        closeButton
                    }
                }
            }
        };

        closeButton.Click += (_, _) => informationWindow.Close();
        informationWindow.Show(this);
    }

    private void OnForecastResultClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var closeButton = new Button
        {
            Content = "Close",
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
            Padding = new Thickness(16, 8)
        };

        var resultWindow = new Window
        {
            Title = "Forecast result",
            Width = 620,
            Height = 420,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new Border
            {
                Padding = new Thickness(20),
                Child = new ScrollViewer
                {
                    Content = new StackPanel
                    {
                        Spacing = 12,
                        Children =
                        {
                            new ScrollViewer
                            {
                                Content = new TextBlock
                                {
                                    Text = ForecastOutput.Text,
                                    TextWrapping = Avalonia.Media.TextWrapping.Wrap
                                }
                            },
                            closeButton
                        }
                    }
                }
            }
        };

        closeButton.Click += (_, _) => resultWindow.Close();
        resultWindow.Show(this);
    }

    private async Task CalculateSelectedForecastsAsync()
    {
        if (!int.TryParse(HorizonInput.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var horizon)
            || horizon is < 1 or > 24)
        {
            ForecastOutput.Text = "Enter a number of periods between 1 and 24.";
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
                ForecastOutput.Text = $"Invalid value: \"{token}\". Use finite numbers only.";
                return;
            }

            observations.Add(value);
        }

        if (observations.Count < 2)
        {
            ForecastOutput.Text = "Enter at least two values to calculate a trend.";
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
            ForecastOutput.Text = "Select at least one forecast model.";
            return;
        }

        if ((useStochastic || useIchimoku || useDmi || useAdx)
            && _loadedMarketBars is null)
        {
            ForecastOutput.Text =
                "Stochastic, Ichimoku, DMI and ADX require OHLC data. Fetch market prices first.";
            return;
        }

        var indicatorMarketBars = _loadedMarketBars ?? Array.Empty<MarketBar>();
        if (!usePercentChanges && observations[^1] == 0)
        {
            ForecastOutput.Text = "Percentage momentum cannot be calculated if the last observation is zero.";
            return;
        }

        ForecastButton.IsEnabled = false;
        ForecastOutput.Text = "Calculating forecasts…";

        try
        {
            IReadOnlyList<double> forecastObservations = usePercentChanges
                ? CalculatePercentChanges(observations)
                : observations;

            if (useLinear)
            {
                var window = ParseIntegerParameters(
                    LinearWindowInput.Text,
                    "Linear regression",
                    (0, 100000))[0];
                ValidateOptionalWindow(window, forecastObservations.Count, 2, "Linear regression");
                forecasts.Add(new ForecastResult(
                    $"Linear regression (window {FormatWindow(window)})",
                    LinearTrendForecaster.Forecast(forecastObservations, horizon, window)));
            }

            if (useMovingAverage)
            {
                var period = ParseIntegerParameters(
                    MovingAveragePeriodInput.Text,
                    "Moyenne mobile",
                    (1, 100000))[0];
                forecasts.Add(new ForecastResult(
                    $"Moving average (max period {period})",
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
                    $"Holt (α={parameters[0].ToString("0.##", EnglishCulture)}; β={parameters[1].ToString("0.##", EnglishCulture)})",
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
                    $"ARIMA (1,1,0; window {FormatWindow(estimationWindow)})",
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
            lines.Add("Momentum strength: average relative change and agreement between models");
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
                        "Momentum exceeds the supported numeric range.");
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
                    ? "agreement not applicable (single model)"
                    : $"agreement {agreement.Value.ToString("N0", EnglishCulture)} %";
                lines.Add(
                    $"Period +{period + 1}: {averageChange.ToString("+#,##0.00;-#,##0.00;0.00", EnglishCulture)} %; {agreementText} ({direction}).");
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
            ForecastOutput.Text = $"Unable to download Chronos-Bolt-Tiny: {exception.Message}";
        }
        catch (TaskCanceledException)
        {
            ForecastOutput.Text = "Chronos-Bolt-Tiny download timed out. Check your connection and try again.";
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
        var strength = Math.Abs(projection.Signal).ToString("P0", EnglishCulture);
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
            "Technical indicator movement window",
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
                $"Invalid parameters for {modelName}: enter {ranges.Length} integer value(s) separated by semicolons.");
        }

        var parameters = new int[ranges.Length];
        for (var index = 0; index < ranges.Length; index++)
        {
            if (!int.TryParse(values[index], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
                || value < ranges[index].Minimum
                || value > ranges[index].Maximum)
            {
                throw new InvalidOperationException(
                    $"Invalid parameter for {modelName}: value {index + 1} must be between {ranges[index].Minimum} and {ranges[index].Maximum}.");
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
                $"Invalid parameters for {modelName}: enter {ranges.Length} numeric value(s) separated by semicolons.");
        }

        var parameters = new double[ranges.Length];
        for (var index = 0; index < ranges.Length; index++)
        {
            var parsed = double.TryParse(
                    values[index],
                    NumberStyles.Float,
                    EnglishCulture,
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
                    $"Invalid parameter for {modelName}: value {index + 1} must be between {ranges[index].Minimum.ToString(CultureInfo.InvariantCulture)} and {ranges[index].Maximum.ToString(CultureInfo.InvariantCulture)}.");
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
                $"{modelName}: the window must be 0 (all history) or between {minimumWindow} and {observationCount} observations.");
        }
    }

    private static string FormatWindow(int window) =>
        window == 0 ? "tout l’historique" : window.ToString(CultureInfo.InvariantCulture);

    private static IReadOnlyList<double> CalculatePercentChanges(IReadOnlyList<double> closes)
    {
        if (closes.Count < 3)
        {
            throw new InvalidOperationException(
                "Percentage forecast mode requires at least three closes to calculate two changes.");
        }

        if (closes.Any(value => value <= 0))
        {
            throw new InvalidOperationException(
                "Percentage forecast mode requires strictly positive closing prices.");
        }

        var changes = new double[closes.Count - 1];
        for (var index = 1; index < closes.Count; index++)
        {
            var change = CalculatePercentChange(closes[index], closes[index - 1]);
            if (!double.IsFinite(change))
            {
                throw new InvalidOperationException(
                    "Percentage change calculation exceeds the supported numeric range.");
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
                    "A forecast change below -100% cannot be converted to a price.");
            }

            var ratio = 1 + percentage / 100;
            var price = previousPrice * ratio;
            if (!double.IsFinite(price))
            {
                throw new InvalidOperationException(
                    "Conversion of forecast changes to prices exceeds the supported numeric range.");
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
                $"+{index + 1} {value.ToString("N2", EnglishCulture)}"));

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
            throw new InvalidOperationException("The average exceeds the supported numeric range.");
        }

        return mean;
    }

    private sealed record ForecastResult(string Name, IReadOnlyList<double> Values);

}

public sealed class FinancialNewsItem
{
    public FinancialNewsItem(DateTimeOffset published, string source, string underlying, string headline)
    {
        Published = published;
        Source = source;
        Underlying = underlying;
        Headline = headline;
    }

    public DateTimeOffset Published { get; }
    public string PublishedText => Published.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
    public string PublishedDateText => Published.ToLocalTime().ToString("yyyy-MM-dd");
    public string PublishedTimeText => Published.ToLocalTime().ToString("HH:mm");
    public string Source { get; }
    public string Underlying { get; set; }
    public string Headline { get; }
    public double SentimentScore { get; set; }
    public string SentimentLabel { get; set; } = "Neutral (fallback)";
    public string SentimentText =>
        $"{Underlying}: {SentimentScore:+0.0;-0.0;0.0}  {SentimentLabel}";
}

public sealed record MacroEconomicTableRow(
    string Date,
    string Series,
    string Value,
    string Sentiment);

public sealed record CorporateActionTableRow(
    string Date,
    string Action,
    string Amount,
    string Details);