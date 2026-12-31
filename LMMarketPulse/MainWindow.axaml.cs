using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.LogicalTree;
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
    private const int MaximumTooltipItems = 12;
    private static readonly CultureInfo EnglishCulture = CultureInfo.GetCultureInfo("en-US");
    private static readonly TimeSpan ChartMarkerTolerance = TimeSpan.FromDays(4);
    private readonly YahooFinanceClient _marketDataClient = new();
    private readonly CryptoMarketDataClient _cryptoClient = new();
    private readonly ChronosBoltForecastClient _chronosBoltForecaster = new();
    private readonly MacroEconomicClient _macroEconomicClient = new();
    private readonly MarketDataRepository _corporateRepository = new();
    private readonly HttpClient _newsHttpClient = new();
    private readonly NewsSentimentAnalyzer _newsSentimentAnalyzer = new(
        Path.Combine(AppContext.BaseDirectory, "Models", "news-sentiment.onnx"));
    private readonly ObservableCollection<FinancialNewsItem> _newsItems = new();
    private readonly ObservableCollection<FinancialNewsItem> _newsInstrumentItems = new();
    private IReadOnlyList<MacroEconomicTableRow> _macroEconomicRows = Array.Empty<MacroEconomicTableRow>();
    private readonly ObservableCollection<CorporateActionTableRow> _corporateActionRows = new();
    private IReadOnlyList<MarketBar> _newsInstrumentBars = Array.Empty<MarketBar>();
    private IReadOnlyList<MarketBar> _corporateInstrumentBars = Array.Empty<MarketBar>();
    private IReadOnlyList<(DateTimeOffset Date, string Type, double? Amount, string Details)> _corporateActions =
        Array.Empty<(DateTimeOffset Date, string Type, double? Amount, string Details)>();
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
    // Incremented by each request, so that a slow answer never replaces a more recent selection.
    private int _newsInstrumentRequest;
    private int _corporateInstrumentRequest;
    private int _macroEconomicRequest;
    private readonly Dictionary<TextBlock, Func<string>> _statuses = new();
    private bool _isChangingLanguage;

    public MainWindow()
    {
        InitializeComponent();
        LiveCharts.DefaultSettings.MaxTooltipsAndLegendsLabelsWidth = 420;
        Loaded += OnLoaded;
        SeriesInput.TextChanged += OnSeriesInputChanged;

        foreach (var market in MarketInstrumentCatalog.All)
        {
            MarketSelector.Items.Add(new ComboBoxItem
            {
                Content = ItemText(market),
                Tag = market
            });
        }

        MarketSelector.SelectedIndex = 0;
        foreach (var market in MarketInstrumentCatalog.All)
        {
            NewsMarketSelector.Items.Add(new ComboBoxItem
            {
                Content = ItemText(market),
                Tag = market
            });
        }
        NewsMarketSelector.SelectedIndex = 0;
        foreach (var market in MarketInstrumentCatalog.All)
        {
            CorporateMarketSelector.Items.Add(new ComboBoxItem
            {
                Content = ItemText(market),
                Tag = market
            });
        }
        CorporateMarketSelector.SelectedIndex = 0;
        MacroEconomicSeriesSelector.Items.Add(new ComboBoxItem
        {
            Content = UiText.T("All Macro-Economic Data"),
            Tag = null
        });
        foreach (var series in MacroEconomicClient.Catalog)
        {
            MacroEconomicSeriesSelector.Items.Add(new ComboBoxItem
            {
                Content = ItemText(series),
                Tag = series
            });
        }
        MacroEconomicSeriesSelector.SelectedIndex = 0;
        UpdateManualSeriesTable();
        NewsList.ItemsSource = _newsItems;
        NewsInstrumentNewsList.ItemsSource = _newsInstrumentItems;
        CorporateActionsList.ItemsSource = _corporateActionRows;
        UpdateLanguageButtons();
        UiText.LanguageChanged += OnLanguageChanged;
        Closed += (_, _) => UiText.LanguageChanged -= OnLanguageChanged;
    }

    /// <summary>The text of an entry of a list: a market, an instrument, an economic series, or all of them.</summary>
    private static string ItemText(object? item) => item switch
    {
        MarketIndex market => UiText.T(market.Name),
        MarketInstrument instrument => $"{UiText.T(instrument.Name)} ({instrument.Symbol})",
        MacroEconomicSeries series => $"{UiText.T(series.Category)} — {UiText.T(series.Name)}",
        _ => UiText.T("All Macro-Economic Data")
    };

    /// <summary>Shows a status which is written again when the language changes.</summary>
    private void Show(TextBlock status, Func<string> text)
    {
        _statuses[status] = text;
        status.Text = text();
    }

    private void OnLanguageButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        UiText.SetLanguage((sender as Button)?.Tag as string);
        UiText.SaveChoice();
    }

    private void UpdateLanguageButtons()
    {
        FrenchButton.Classes.Set("chosen", UiText.IsFrench);
        EnglishButton.Classes.Set("chosen", !UiText.IsFrench);
    }

    private void OnLanguageChanged()
    {
        UpdateLanguageButtons();
        _isChangingLanguage = true;
        try
        {
            foreach (var selector in this.GetLogicalDescendants().OfType<ComboBox>().ToArray())
            {
                foreach (var item in selector.Items.OfType<ComboBoxItem>()
                             .Where(item => item.Tag is MarketIndex or MarketInstrument or MacroEconomicSeries
                                 || (item.Tag is null && selector == MacroEconomicSeriesSelector)))
                {
                    item.Content = ItemText(item.Tag);
                }

                // The closed list copies the text of its entry only when the selection changes.
                var selected = selector.SelectedIndex;
                selector.SelectedIndex = -1;
                selector.SelectedIndex = selected;
            }

            foreach (var bound in this.GetLogicalDescendants().OfType<NumericUpDown>().ToArray())
            {
                bound.Text = SentimentBoundTextConverter.Format(bound.Value ?? 0);
            }
        }
        finally
        {
            _isChangingLanguage = false;
        }

        foreach (var (status, text) in _statuses)
        {
            status.Text = text();
        }

        NewsList.ItemsSource = null;
        NewsList.ItemsSource = _newsItems;
        NewsInstrumentNewsList.ItemsSource = null;
        NewsInstrumentNewsList.ItemsSource = _newsInstrumentItems;
        MacroEconomicDataList.ItemsSource = null;
        MacroEconomicDataList.ItemsSource = _macroEconomicRows;
        if (_corporateActions.Count > 0)
        {
            ShowCorporateActions();
        }

        if (_loadedMarketBars is not null)
        {
            UpdateMarketDataTables(_loadedMarketBars);
        }

        RenderNewsInstrumentCharts();
        RenderCorporateInstrumentCharts();
        if (_forecastChartData is not null && ForecastButton.IsEnabled)
        {
            _ = CalculateSelectedForecastsAsync();
        }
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

    private void ShowSection(Button chosen)
    {
        foreach (var button in new[] { PriceHeaderButton, NewsHeaderButton, CorporateHeaderButton })
        {
            button.Classes.Set("chosen", button == chosen);
        }
    }

    private void OnPriceHeaderButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ShowSection(PriceHeaderButton);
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
        ShowSection(NewsHeaderButton);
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
        ShowSection(CorporateHeaderButton);
        PriceWorkspace.IsVisible = false;
        NewsWorkspace.IsVisible = false;
        CorporateWorkspace.IsVisible = true;

        if (_corporateWorkspaceInitialized)
        {
            return;
        }

        _corporateWorkspaceInitialized = true;
        _ = DownloadAllMacroEconomicDataAsync();
        _ = LoadCorporateInstrumentAsync();
    }

    private void OnNewsMarketSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_isChangingLanguage)
        {
            return;
        }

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
                Content = ItemText(instrument),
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
        if (_isChangingLanguage)
        {
            return;
        }

        if (!_corporateWorkspaceInitialized)
        {
            return;
        }

        var isCurrent = await LoadCachedMacroEconomicDataAsync();
        if (isCurrent
            && !_isDownloadingMacroEconomicData
            && _macroEconomicRows.Count == 0
            && MacroEconomicSeriesSelector.SelectedItem is ComboBoxItem { Tag: MacroEconomicSeries series })
        {
            await DownloadSelectedMacroEconomicDataAsync(series);
        }
    }

    private async Task DownloadSelectedMacroEconomicDataAsync(MacroEconomicSeries series)
    {
        Show(MacroEconomicStatus, () => UiText.F("Downloading {0}...", UiText.T(series.Name)));
        Func<string> status;
        try
        {
            var count = await DownloadAndSaveMacroEconomicSeriesAsync(series);
            status = () => UiText.F("{0} observations downloaded and saved for {1}.", count, UiText.T(series.Name));
        }
        catch (Exception exception)
        {
            status = () => UiText.F("Unable to download {0}: {1}", UiText.T(series.Name), exception.Message);
        }

        await LoadCachedMacroEconomicDataAsync(status);
    }

    private Task<int> DownloadAndSaveMacroEconomicSeriesAsync(MacroEconomicSeries series) =>
        // Saving thousands of rows would block the UI thread.
        Task.Run(async () =>
        {
            var observations = await _macroEconomicClient.DownloadAsync(series);
            _corporateRepository.SaveMacroEconomicObservations(
                series.StorageProvider,
                series.Code,
                observations.Select(observation => (observation.Timestamp, observation.Value)));
            return observations.Count;
        });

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
        try
        {
            // Show the saved data at once; the download refreshes it.
            await LoadCachedMacroEconomicDataAsync(
                () => UiText.F("Downloading all {0} macro-economic series...", MacroEconomicClient.Catalog.Count));

            var failures = new ConcurrentQueue<string>();
            await Parallel.ForEachAsync(
                MacroEconomicClient.Catalog,
                new ParallelOptions { MaxDegreeOfParallelism = 4 },
                async (series, _) =>
                {
                    try
                    {
                        await DownloadAndSaveMacroEconomicSeriesAsync(series);
                    }
                    catch (Exception exception)
                    {
                        failures.Enqueue($"{UiText.T(series.Name)}: {exception.Message}");
                    }
                });

            var successes = MacroEconomicClient.Catalog.Count - failures.Count;
            await LoadCachedMacroEconomicDataAsync(() => failures.IsEmpty
                ? UiText.F("{0} macro-economic series downloaded and saved to the local database.", successes)
                : UiText.F("{0} series downloaded. Failures: {1}", successes, string.Join("; ", failures)));
        }
        finally
        {
            _isDownloadingMacroEconomicData = false;
        }
    }

    /// <summary>Shows the saved observations. Returns false if a newer request replaced this one.</summary>
    private async Task<bool> LoadCachedMacroEconomicDataAsync(Func<string>? status = null)
    {
        var request = ++_macroEconomicRequest;
        IReadOnlyList<MacroEconomicSeries> selectedSeries =
            MacroEconomicSeriesSelector.SelectedItem is ComboBoxItem { Tag: MacroEconomicSeries series }
                ? [series]
                : MacroEconomicClient.Catalog;

        IReadOnlyList<MacroEconomicTableRow> rows;
        try
        {
            rows = await Task.Run(() => ReadMacroEconomicRows(selectedSeries));
        }
        catch (Exception exception)
        {
            Show(MacroEconomicStatus, () => UiText.F("Unable to read the local database: {0}", exception.Message));
            return false;
        }

        if (request != _macroEconomicRequest)
        {
            return false;
        }

        _macroEconomicRows = rows;
        MacroEconomicDataList.ItemsSource = rows;
        Show(MacroEconomicStatus, status ?? (() => rows.Count == 0
            ? UiText.T("No macro-economic data is available yet.")
            : UiText.F("{0} observations available in the local database.", rows.Count)));
        RenderCorporateInstrumentCharts();
        return true;
    }

    private IReadOnlyList<MacroEconomicTableRow> ReadMacroEconomicRows(IReadOnlyList<MacroEconomicSeries> selectedSeries)
    {
        var rows = new List<MacroEconomicTableRow>();
        foreach (var series in selectedSeries)
        {
            double? previousValue = null;
            // The repository returns the observations in chronological order.
            foreach (var (timestamp, value) in _corporateRepository.GetMacroEconomicObservations(
                         series.StorageProvider, series.Code))
            {
                var (score, label) = CalculateMacroEconomicSentiment(series, value, previousValue);
                rows.Add(new MacroEconomicTableRow(series, timestamp, value, score, label));
                previousValue = value;
            }
        }

        return rows.OrderByDescending(row => row.Timestamp).ToArray();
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
        if (_isChangingLanguage)
        {
            return;
        }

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
                Content = ItemText(instrument),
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
        if (_isChangingLanguage)
        {
            return;
        }

        if (CorporateInstrumentSelector == null || CorporateInstrumentRangeSelector == null)
        {
            return;
        }
        // Nothing is downloaded before the workspace is opened.
        if (_corporateWorkspaceInitialized && CorporateInstrumentSelector.SelectedItem is ComboBoxItem)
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
        if (_isChangingLanguage)
        {
            return;
        }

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

    private void OnCorporateSentimentRangeChanged(object? sender, NumericUpDownValueChangedEventArgs e)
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

        var request = ++_corporateInstrumentRequest;
        Show(CorporateInstrumentStatus, () => UiText.F("Loading {0}...", UiText.T(instrument.Name)));
        // The actions of the previous instrument must not stay on the chart of the new one.
        _corporateActionRows.Clear();
        _corporateActions = Array.Empty<(DateTimeOffset Date, string Type, double? Amount, string Details)>();
        try
        {
            var bars = await DownloadMarketBarsAsync(instrument, range);
            if (request != _corporateInstrumentRequest)
            {
                return;
            }

            _corporateInstrumentBars = bars;
            RenderCorporateInstrumentCharts();
            Show(CorporateInstrumentStatus, () => DescribeLoadedBars(bars, UiText.T(instrument.Name)));
        }
        catch (Exception exception)
        {
            if (request == _corporateInstrumentRequest)
            {
                _corporateInstrumentBars = Array.Empty<MarketBar>();
                CorporateInstrumentPriceChart.Series = Array.Empty<ISeries>();
                CorporateInstrumentVolumeChart.Series = Array.Empty<ISeries>();
                CorporateInstrumentVolumeChangeChart.Series = Array.Empty<ISeries>();
                Show(CorporateInstrumentStatus, () => UiText.F("Error: {0}", exception.Message));
                CorporateActionsStatus.Text = string.Empty;
            }

            return;
        }

        if (instrument.Provider != MarketDataProvider.YahooFinance)
        {
            _corporateActionRows.Add(new CorporateActionTableRow(
                "—",
                UiText.T("N/A"),
                "—",
                UiText.T("Cryptocurrency instruments do not have stock corporate actions.")));
            Show(CorporateActionsStatus, () => UiText.T("N/A — corporate actions are a stock-market concept."));
            return;
        }

        Show(CorporateActionsStatus, () => UiText.T("Downloading corporate actions..."));
        try
        {
            var actions = await Task.Run(() => _marketDataClient.GetCorporateActionsAsync(instrument.Symbol));
            if (request != _corporateInstrumentRequest)
            {
                return;
            }

            Show(CorporateActionsStatus, () => actions.Count == 0
                ? UiText.T("No corporate actions found for the available period or in the cache.")
                : UiText.F("{0} corporate actions available.", actions.Count));
            _corporateActions = actions;
            ShowCorporateActions();
            RenderCorporateInstrumentCharts();
        }
        catch (Exception exception)
        {
            if (request == _corporateInstrumentRequest)
            {
                Show(CorporateActionsStatus, () => UiText.F("Unable to load corporate actions: {0}", exception.Message));
            }
        }
    }

    private void ShowCorporateActions()
    {
        _corporateActionRows.Clear();
        foreach (var action in _corporateActions)
        {
            _corporateActionRows.Add(new CorporateActionTableRow(
                action.Date.ToLocalTime().ToString("yyyy-MM-dd"),
                UiText.T(action.Type),
                action.Amount?.ToString("0.######", EnglishCulture) ?? "—",
                UiText.Words(action.Details)));
        }
    }

    private Task<IReadOnlyList<MarketBar>> DownloadMarketBarsAsync(MarketInstrument instrument, string range) =>
        instrument.Provider switch
        {
            MarketDataProvider.YahooFinance =>
                _marketDataClient.GetDailyMarketDataAsync(instrument.Symbol, range),
            MarketDataProvider.Crypto =>
                _cryptoClient.GetDailyMarketDataAsync(
                    instrument.Symbol, instrument.ProviderId ?? instrument.Symbol, range),
            _ => throw new InvalidOperationException(UiText.T("The selected data source is not supported."))
        };

    // The latest date makes visible that saved data is shown when a provider is unavailable.
    private static string DescribeLoadedBars(IReadOnlyList<MarketBar> bars, string instrumentName) =>
        UiText.F("{0} observations loaded for {1} (latest: {2:yyyy-MM-dd}).", bars.Count, instrumentName, bars[^1].Timestamp.ToLocalTime());

    private static double?[] CalculateVolumeChanges(IReadOnlyList<MarketBar> bars)
    {
        var changes = new double?[bars.Count];
        for (var index = 0; index < bars.Count; index++)
        {
            if (index == 0)
            {
                changes[index] = bars[index].Volume.HasValue ? 0 : null;
            }
            else if (bars[index].Volume is { } current && bars[index - 1].Volume is { } previous && previous != 0)
            {
                var change = CalculatePercentChange(current, previous);
                changes[index] = double.IsFinite(change) ? change : null;
            }
        }

        return changes;
    }

    private void RenderCorporateInstrumentCharts()
    {
        if (_corporateInstrumentBars.Count == 0)
        {
            return;
        }

        // Prices, volumes and markers must share the same indexes.
        var bars = _corporateInstrumentBars.Where(bar => bar.Close.HasValue).ToArray();
        if (bars.Length == 0)
        {
            return;
        }

        var closes = bars.Select(bar => bar.Close!.Value).ToArray();
        var volumes = bars.Select(bar => bar.Volume).ToArray();
        var volumeChanges = CalculateVolumeChanges(bars);

        var mode = (CorporatePriceChartModeSelector.SelectedItem as ListBoxItem)?.Tag?.ToString() switch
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

        if (CorporateActionsPointsOption.IsChecked == true)
        {
            AddCorporateActionMarkers(
                series,
                bars,
                _corporateActions);
        }
        var macroEconomicRows = FilterBySentiment(
            _macroEconomicRows,
            row => row.SentimentScore,
            row => row.SentimentLabel == "Neutral",
            NeutralMacroEconomicPointsOption.IsChecked == true,
            CorporateSentimentMinimumInput,
            CorporateSentimentMaximumInput,
            CorporateSentimentFilterStatus,
            "observations");
        if (CorporateMacroEconomicPointsOption.IsChecked == true)
        {
            AddMacroEconomicMarkers(series, bars, macroEconomicRows);
        }
        CorporateInstrumentPriceChart.Series = series;
    }

    private static void AddCorporateActionMarkers(
        ICollection<ISeries> series,
        IReadOnlyList<MarketBar> bars,
        IReadOnlyList<(DateTimeOffset Date, string Type, double? Amount, string Details)> actions)
    {
        AddDatedChartMarkers(series, bars, actions, action => action.Date, action => action.Amount.HasValue
                ? $"{action.Date.ToLocalTime():yyyy-MM-dd} — {UiText.T(action.Type)}: {action.Amount.Value.ToString("0.######", EnglishCulture)} — {UiText.Words(action.Details)}"
                : $"{action.Date.ToLocalTime():yyyy-MM-dd} — {UiText.T(action.Type)}: {UiText.Words(action.Details)}",
            UiText.T("Corporate Actions"), new SKColor(220, 38, 38), new SKColor(255, 255, 255), 9);
    }

    private static void AddMacroEconomicMarkers(
        ICollection<ISeries> series,
        IReadOnlyList<MarketBar> bars,
        IEnumerable<MacroEconomicTableRow> observations)
    {
        AddDatedChartMarkers(series, bars, observations, row => row.Timestamp,
            row => $"{row.Timestamp.ToLocalTime():yyyy-MM-dd} — {UiText.T(row.Source.Name)}: {row.Value}",
            UiText.T("Macro-Economic Data"), new SKColor(145, 145, 145), new SKColor(55, 55, 55), 7);
    }

    private static void AddDatedChartMarkers<T>(
        ICollection<ISeries> series,
        IReadOnlyList<MarketBar> bars,
        IEnumerable<T> markers,
        Func<T, DateTimeOffset> getDate,
        Func<T, string> getLabel,
        string name,
        SKColor fill,
        SKColor stroke,
        double geometrySize)
    {
        // Older or newer events would otherwise pile up on the first or last bar.
        var earliest = bars[0].Timestamp - ChartMarkerTolerance;
        var latest = bars[^1].Timestamp + ChartMarkerTolerance;
        var step = ChartSampling.Step(bars.Count);
        var grouped = markers
            .Where(marker => getDate(marker) >= earliest && getDate(marker) <= latest)
            // On long histories, one marker represents the events of one chart bucket.
            .GroupBy(marker => FindNearestBarIndex(bars, getDate(marker)) / step * step)
            .ToDictionary(group => group.Key, group => group.ToArray());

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
                return grouped.TryGetValue(barIndex, out var items)
                    ? FormatMarkerLabels(items.Select(getLabel), items.Length)
                    : string.Empty;
            }
        });
    }

    // A tooltip cannot show more lines than the screen.
    private static string FormatMarkerLabels(IEnumerable<string> labels, int count)
    {
        var separator = Environment.NewLine + Environment.NewLine;
        var text = string.Join(separator, labels.Take(MaximumTooltipItems));
        return count > MaximumTooltipItems
            ? text + separator + UiText.F("… and {0} more", count - MaximumTooltipItems)
            : text;
    }

    // The repository always returns the bars in chronological order.
    private static int FindNearestBarIndex(IReadOnlyList<MarketBar> bars, DateTimeOffset date)
    {
        int low = 0, high = bars.Count - 1;
        while (low < high)
        {
            var middle = (low + high) / 2;
            if (bars[middle].Timestamp < date)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low > 0 && (date - bars[low - 1].Timestamp).Duration() <= (bars[low].Timestamp - date).Duration()
            ? low - 1
            : low;
    }

    private void OnNewsInstrumentSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_isChangingLanguage)
        {
            return;
        }

        if (NewsInstrumentSelector == null || NewsInstrumentRangeSelector == null)
        {
            return;
        }

        // Nothing is downloaded before the workspace is opened.
        if (_newsWorkspaceInitialized && NewsInstrumentSelector.SelectedItem is ComboBoxItem)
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

        var request = ++_newsInstrumentRequest;
        Show(NewsInstrumentStatus, () => UiText.F("Loading {0}...", instrumentLabel));
        // The news of the previous instrument must not stay on the chart of the new one.
        _newsInstrumentItems.Clear();
        try
        {
            var bars = await DownloadMarketBarsAsync(instrument, range);
            if (request != _newsInstrumentRequest)
            {
                return;
            }

            _newsInstrumentBars = bars;
            RenderNewsInstrumentCharts();
            Show(NewsInstrumentStatus, () => DescribeLoadedBars(bars, instrumentLabel));
            await RefreshInstrumentNewsAsync(instrument, request);
        }
        catch (Exception exception)
        {
            if (request == _newsInstrumentRequest)
            {
                _newsInstrumentBars = Array.Empty<MarketBar>();
                NewsInstrumentPriceChart.Series = Array.Empty<ISeries>();
                NewsInstrumentVolumeChart.Series = Array.Empty<ISeries>();
                NewsInstrumentVolumeChangeChart.Series = Array.Empty<ISeries>();
                Show(NewsInstrumentStatus, () => UiText.F("Unable to load {0}: {1}", instrumentLabel, exception.Message));
            }
        }
    }

    private void OnNewsPriceChartModeChanged(object? sender, SelectionChangedEventArgs e)
    {
        RenderNewsInstrumentCharts();
    }

    private void OnNewsMovingAverageChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_isChangingLanguage)
        {
            return;
        }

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

    private void OnNewsSentimentRangeChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        RenderNewsInstrumentCharts();
    }

    /// <summary>
    /// Keeps the items whose sentiment, as displayed with one decimal, lies between both bounds.
    /// The status tells how many are left, and how many of them the neutral option still hides.
    /// </summary>
    private static T[] FilterBySentiment<T>(
        IReadOnlyCollection<T> items,
        Func<T, double> getScore,
        Func<T, bool> isNeutral,
        bool includeNeutral,
        NumericUpDown minimumInput,
        NumericUpDown maximumInput,
        TextBlock status,
        string itemName)
    {
        var first = minimumInput.Value ?? minimumInput.Minimum;
        var second = maximumInput.Value ?? maximumInput.Maximum;
        var (minimum, maximum) = first <= second ? (first, second) : (second, first);

        var inRange = items
            .Where(item =>
            {
                var score = Math.Round((decimal)getScore(item), 1, MidpointRounding.AwayFromZero);
                return score >= minimum && score <= maximum;
            })
            .ToArray();
        var visible = includeNeutral ? inRange : inRange.Where(item => !isNeutral(item)).ToArray();

        var hiddenNeutral = inRange.Length - visible.Length;
        status.Text =
            UiText.F(
                "{0} of {1} {2} from {3} to {4}",
                inRange.Length,
                items.Count,
                UiText.T(itemName),
                SentimentBoundTextConverter.Format(minimum),
                SentimentBoundTextConverter.Format(maximum)) +
            (hiddenNeutral > 0 ? UiText.F(", including {0} neutral hidden.", hiddenNeutral) : ".");
        return visible;
    }

    /// <summary>
    /// The forecast of the news chart: the average of the models that need only closing prices,
    /// for the number of periods entered in the price page. Empty when the history is too short.
    /// </summary>
    private double[] CalculateNewsForecast(IReadOnlyList<double> closes)
    {
        if (!int.TryParse(HorizonInput.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var horizon)
            || horizon is < 1 or > 24)
        {
            horizon = 3;
        }

        try
        {
            var changes = CalculatePercentChanges(closes);
            var latest = closes[^1];
            var forecasts = new[]
            {
                LinearTrendForecaster.Forecast(changes, horizon),
                AdditionalForecastModels.MovingAverage(changes, horizon),
                AdditionalForecastModels.Holt(changes, horizon),
                AdditionalForecastModels.Arima110(changes, horizon)
            }.Select(values => ConvertPercentForecastToPrices(latest, values)).ToArray();
            var totals = Enumerable.Range(0, horizon)
                .Select(period => (forecasts.Average(values => values[period]) - latest) / latest * 100)
                .ToArray();
            return totals.Select((total, period) => period == 0 ? total : total - totals[period - 1]).ToArray();
        }
        catch (Exception exception) when (exception is InvalidOperationException or ArgumentException)
        {
            return [];
        }
    }

    private void RenderNewsInstrumentCharts()
    {
        if (_newsInstrumentBars.Count == 0)
        {
            return;
        }

        var bars = _newsInstrumentBars.Where(bar => bar.Close.HasValue).ToArray();
        if (bars.Length == 0)
        {
            return;
        }

        var closes = bars.Select(bar => bar.Close!.Value).ToArray();
        var volumes = bars.Select(bar => bar.Volume).ToArray();
        var volumeChanges = CalculateVolumeChanges(bars);

        var mode = (NewsPriceChartModeSelector.SelectedItem as ListBoxItem)?.Tag?.ToString() switch
        {
            "Bars" => PriceChartMode.Bars,
            "Candles" => PriceChartMode.Candles,
            _ => PriceChartMode.Close
        };
        var forecast = CalculateNewsForecast(closes);
        NewsForecastLabel.IsVisible = forecast.Length > 0;
        var data = new ForecastChartData(
            closes,
            bars,
            Array.Empty<ForecastChartProjection>(),
            Array.Empty<double>(),
            forecast,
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
            new SolidColorPaint(new SKColor(255, 255, 255, 215));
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

        var visibleNews = FilterBySentiment(
            _newsInstrumentItems.Concat(_newsItems).ToArray(),
            item => item.SentimentScore,
            item => item.IsNeutral,
            NeutralNewsPointsOption.IsChecked == true,
            NewsSentimentMinimumInput,
            NewsSentimentMaximumInput,
            NewsSentimentFilterStatus,
            "news").ToHashSet();
        var (instrumentNewsByIndex, globalNewsByIndex) = CreateNewsMarkersByBarIndex(bars, visibleNews);
        if (GlobalNewsPointsOption.IsChecked == true)
        {
            AddNewsMarkerSeries(
                series,
                bars,
                globalNewsByIndex,
                UiText.T("Global News"),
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
                UiText.T("Instrument news"),
                new SKColor(220, 38, 38),
                new SKColor(255, 255, 255),
                10,
                true);
        }

        NewsInstrumentPriceChart.Series = series;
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
                    ? FormatMarkerLabels(news, news.Count)
                    : string.Empty
        });
    }

    private static ISeries CreateNewsMovingAverageSeries(
        IReadOnlyList<double> values,
        int period) =>
        ForecastChartPresenter.CreateHistoricalLineSeries(
            UiText.F("Moving average ({0})", period),
            RollingWindow.Average(values, period)
                .Select((value, index) => index + 1 >= period ? (double?)value : null)
                .ToArray(),
            new SKColor(91, 58, 150),
            2);

    private (
        Dictionary<int, IReadOnlyList<string>> InstrumentNews,
        Dictionary<int, IReadOnlyList<string>> GlobalNews)
        CreateNewsMarkersByBarIndex(IReadOnlyList<MarketBar> bars, IReadOnlySet<FinancialNewsItem> visibleNews)
    {
        var barDates = bars.Select(bar => bar.Timestamp.ToLocalTime().Date).ToArray();
        return (
            Group(_newsInstrumentItems, matchPreviousBar: true),
            Group(_newsItems, matchPreviousBar: false));

        Dictionary<int, IReadOnlyList<string>> Group(IEnumerable<FinancialNewsItem> items, bool matchPreviousBar) =>
            items
                .Where(visibleNews.Contains)
                .Select(item => (Item: item, Index: FindBar(item.Published.ToLocalTime().Date, matchPreviousBar)))
                .Where(marker => marker.Index >= 0)
                .GroupBy(marker => marker.Index)
                .ToDictionary(
                    group => group.Key,
                    group => (IReadOnlyList<string>)group.Select(marker => FormatNewsMarkerTooltip(marker.Item)).ToArray());

        // Instrument news published on a closed day belongs to the previous session.
        // News older than the chart is not shown on its first bar.
        int FindBar(DateTime date, bool matchPreviousBar)
        {
            var index = Array.BinarySearch(barDates, date);
            return index >= 0 ? index : matchPreviousBar ? ~index - 1 : -1;
        }
    }

    private static string FormatNewsMarkerTooltip(FinancialNewsItem item) =>
        UiText.F(
            "Date/time: {0}\nSource: {1}\nUnderlying: {2}\nNews: {3}\nMarket sentiment: {4}",
            item.PublishedText,
            item.Source,
            item.Underlying,
            item.Headline,
            item.SentimentText);

    private async Task RefreshInstrumentNewsAsync(MarketInstrument instrument, int request)
    {
        var query = Uri.EscapeDataString($"{instrument.Name} {instrument.Symbol} markets");
        var url = $"https://news.google.com/rss/search?q={query}&hl=en-US&gl=US&ceid=US:en";
        Show(NewsInstrumentNewsStatus, () => UiText.T("Downloading instrument news..."));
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
            if (request != _newsInstrumentRequest)
            {
                return;
            }

            _newsInstrumentItems.Clear();
            foreach (var item in items)
            {
                var sentiment = _newsSentimentAnalyzer.Analyze(item.Headline);
                item.SentimentScore = sentiment.Score;
                item.SentimentLabel = sentiment.Label;
                item.Underlying = ItemText(instrument);
                _newsInstrumentItems.Add(item);
            }
            Show(NewsInstrumentNewsStatus,
                () => UiText.F("Source: Google News RSS — {0} news", _newsInstrumentItems.Count));
        }
        catch (Exception exception)
        {
            if (request != _newsInstrumentRequest)
            {
                return;
            }

            _newsInstrumentItems.Clear();
            Show(NewsInstrumentNewsStatus,
                () => UiText.F("Unable to load instrument news: {0}", exception.Message));
        }

        RenderNewsInstrumentCharts();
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

            Show(NewsStatus, () => UiText.T("Downloading from Google News RSS..."));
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
            Show(NewsStatus, () => UiText.F("Source: Google News RSS — {0} news", _newsItems.Count));
        }
        catch (Exception exception)
        {
            _newsItems.Clear();
            _newsItems.Add(new FinancialNewsItem(
                DateTimeOffset.Now,
                "—",
                "—",
                UiText.F("Unable to refresh global financial news: {0}", exception.Message)));
            Show(NewsStatus, () => UiText.T("Source unavailable"));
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

        var rawHeadline = item.Element("title")?.Value?.Trim() ?? UiText.T("Untitled news");
        var headline = Regex.Replace(rawHeadline, @"\s-\s[^-]+$", string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(headline))
        {
            headline = rawHeadline;
        }

        // The description is HTML: its links must not be searched for instrument names.
        var description = WebUtility.HtmlDecode(
            Regex.Replace(item.Element("description")?.Value ?? string.Empty, "<[^>]+>", " "));
        var underlying = ExtractUnderlyings($"{headline} {description}");
        var source = item.Element("source")?.Value?.Trim();
        if (string.IsNullOrWhiteSpace(source))
        {
            source = "—";
        }

        return new FinancialNewsItem(published, source, underlying, headline);
    }

    // Whole words only: "Gold" must not match "Goldman", nor "Meta" match "metals".
    private static readonly (Regex Pattern, string Symbol)[] KnownUnderlyings =
        new (string Name, string Symbol)[]
        {
            ("S&P 500", "S&P 500"),
            ("NASDAQ", "NASDAQ"),
            ("Dow Jones", "Dow Jones"),
            ("EUR/USD", "EUR/USD"),
            ("USD/EUR", "USD/EUR"),
            ("Bitcoin", "Bitcoin"),
            ("BTC", "BTC"),
            ("Gold", "Gold"),
            ("Crude Oil", "Crude Oil"),
            ("Apple", "AAPL"),
            ("Microsoft", "MSFT"),
            ("Tesla", "TSLA"),
            ("Nvidia", "NVDA"),
            ("Amazon", "AMZN"),
            ("Meta", "META"),
            ("Alphabet", "GOOGL"),
            ("JPMorgan", "JPM")
        }
        .Select(item => (
            new Regex($@"(?<!\w){Regex.Escape(item.Name)}(?!\w)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant),
            item.Symbol))
        .ToArray();

    private static string ExtractUnderlyings(string text)
    {
        var underlyings = new List<string>();
        foreach (var (pattern, symbol) in KnownUnderlyings)
        {
            if (pattern.IsMatch(text) && !underlyings.Contains(symbol, StringComparer.OrdinalIgnoreCase))
            {
                underlyings.Add(symbol);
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

        PriceCrosshairLabelText.Text = UiText.F("Price: {0}", selectedPrice.ToString("N2", EnglishCulture));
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
        PriceForecastLabel.IsVisible = _forecastChartData.Impulse.Count > 0;
        UpdateMainChartLegend();
        ForecastChartsSection.IsVisible = true;
    }

    private void UpdateMainChartLegend()
    {
        MainChartLegend.Children.Clear();
        IchimokuChartLegend.Children.Clear();

        // Describe the calculated forecasts: the inputs may have been edited, or be invalid, since then.
        foreach (var name in _forecastChartData!.Projections.Select(projection => projection.Name))
        {
            var periods = Regex.Matches(name.Split('—')[0], @"\d+").Select(match => match.Value).ToArray();
            if (name.StartsWith("Moving average", StringComparison.Ordinal))
            {
                AddMainChartLegendItem(UiText.F("Moving average ({0})", periods[0]), "#5B3A96");
            }
            else if (name.StartsWith("EMA", StringComparison.Ordinal))
            {
                AddMainChartLegendItem(UiText.F("Fast EMA ({0})", periods[0]), "#174A7E");
                AddMainChartLegendItem(UiText.F("Slow EMA ({0})", periods[1]), "#DD6E1F");
            }
            else if (name.StartsWith("Ichimoku", StringComparison.Ordinal))
            {
                AddMainChartLegendItem(IchimokuChartLegend, UiText.T("Ichimoku conversion"), "#174A7E");
                AddMainChartLegendItem(IchimokuChartLegend, UiText.T("Ichimoku base"), "#DD6E1F");
                AddMainChartLegendItem(IchimokuChartLegend, UiText.T("Ichimoku span A"), "#228B66");
                AddMainChartLegendItem(IchimokuChartLegend, UiText.F("Ichimoku span B ({0})", periods[2]), "#B04C4C");
            }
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
        if (_isChangingLanguage)
        {
            return;
        }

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
        if (_isChangingLanguage)
        {
            return;
        }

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
                bar.Timestamp.ToLocalTime().ToString(UiText.IsFrench ? "dd/MM/yyyy HH:mm" : "MM/dd/yyyy HH:mm", CultureInfo.InvariantCulture),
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
            return "0.00 %";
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
                UiText.T(instrument.Name).Contains(search, StringComparison.OrdinalIgnoreCase)
                || instrument.Symbol.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToArray() ?? Array.Empty<MarketInstrument>();

        InstrumentSelector.Items.Clear();
        foreach (var instrument in instruments)
        {
            InstrumentSelector.Items.Add(new ComboBoxItem
            {
                Content = ItemText(instrument),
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
            ? UiText.T("No instrument matches this filter.")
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
            Show(MarketDataStatus, () => UiText.T("Select a market, instrument, and history period."));
            return;
        }

        _isLoadingMarketData = true;
        FetchMarketDataButton.IsEnabled = false;
        MarketSelector.IsEnabled = false;
        InstrumentSearchInput.IsEnabled = false;
        InstrumentSelector.IsEnabled = false;
        RangeSelector.IsEnabled = false;
        Show(MarketDataStatus, () => UiText.F("Fetching prices for {0}…", instrumentLabel));

        try
        {
            var marketBars = await DownloadMarketBarsAsync(instrument, range);
            var closingPrices = marketBars
                .Where(bar => bar.Close.HasValue)
                .Select(bar => bar.Close!.Value)
                .ToArray();
            if (closingPrices.Length < 2)
            {
                throw new InvalidOperationException(
                    UiText.T("At least two closing prices are required for forecasting."));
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
            Show(MarketDataStatus,
                () => UiText.F("{0} closing prices loaded for {1} (latest: {2:yyyy-MM-dd}), with OHLC and volume fields available.", closingPrices.Length, instrumentLabel, marketBars[^1].Timestamp.ToLocalTime()));
            await CalculateSelectedForecastsAsync();
        }
        catch (HttpRequestException exception)
        {
            Show(MarketDataStatus, () => UiText.F("Unable to fetch prices: {0}", exception.Message));
        }
        catch (TaskCanceledException)
        {
            Show(MarketDataStatus, () => UiText.T("The price request timed out. Check your connection and try again."));
        }
        catch (JsonException exception)
        {
            Show(MarketDataStatus, () => UiText.F("The response could not be read: {0}", exception.Message));
        }
        catch (InvalidOperationException exception)
        {
            MarketDataStatus.Text = exception.Message;
        }
        catch (Exception exception)
        {
            // An unhandled exception in an event handler would close the application.
            Show(MarketDataStatus, () => UiText.F("Unable to load prices: {0}", exception.Message));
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
            Content = UiText.T("CLOSE"),
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
            Padding = new Thickness(16, 8)
        };

        var informationWindow = new Window
        {
            Title = UiText.T("Forecast model information"),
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
                            Text = UiText.T("For models with a window of 0, all history is used for the calculation. EMA, MACD, RSI, DMI and ADX require at least as many prices as their longest period. Stochastic, Ichimoku, DMI and ADX also require complete OHLC data."),
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap
                        },
                        new TextBlock
                        {
                            Text = UiText.T("EMA, Stochastic, MACD, RSI, Ichimoku, DMI and ADX produce directional projections based on the signal and average amplitude of the last 14 moves. Stochastic, Ichimoku, DMI and ADX require OHLC data retrieved from the market."),
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap
                        },
                        new TextBlock
                        {
                            Text = UiText.T("Chronos-Bolt-Tiny uses a quantized community ONNX export (~10 MB), downloaded on first use and cached locally. Only the median (q50) is used. The identified TTM export does not indicate a verifiable license; no Chronos-T5 export was validated. Moirai is excluded because its license is non-commercial."),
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
            Content = UiText.T("CLOSE"),
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
            Padding = new Thickness(16, 8)
        };

        var resultWindow = new Window
        {
            Title = UiText.T("Forecast result"),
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
            ForecastOutput.Text = UiText.T("Enter a number of periods between 1 and 24.");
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
                ForecastOutput.Text = UiText.F("Invalid value: \"{0}\". Use finite numbers only.", token);
                return;
            }

            observations.Add(value);
        }

        if (observations.Count < 2)
        {
            ForecastOutput.Text = UiText.T("Enter at least two values to calculate a trend.");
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
            ForecastOutput.Text = UiText.T("Select at least one forecast model.");
            return;
        }

        if ((useStochastic || useIchimoku || useDmi || useAdx)
            && _loadedMarketBars is null)
        {
            ForecastOutput.Text =
                UiText.T("Stochastic, Ichimoku, DMI and ADX require OHLC data. Fetch market prices first.");
            return;
        }

        var indicatorMarketBars = _loadedMarketBars ?? Array.Empty<MarketBar>();
        if (!usePercentChanges && observations[^1] == 0)
        {
            ForecastOutput.Text = UiText.T("Percentage momentum cannot be calculated if the last observation is zero.");
            return;
        }

        ForecastButton.IsEnabled = false;
        ForecastOutput.Text = UiText.T("Calculating forecasts…");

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
                    "Moving average",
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
                    UiText.F("Stochastic ({0},{1},{2})", parameters[0], parameters[1], parameters[2]),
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
                    $"Chronos-Bolt-Tiny (context {contextLength})",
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
                $"{UiText.Words(result.Name)}: {FormatForecastSeries(result.Values)}").ToList();
            if (usePercentChanges)
            {
                lines.Insert(0, UiText.T("Mode: closing changes (%) converted back to prices."));
            }

            lines.Add(UiText.F("Simple average: {0}", FormatForecastSeries(averageForecasts)));
            lines.Add(UiText.T("Momentum strength: average relative change and agreement between models"));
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
                        UiText.T("Momentum exceeds the supported numeric range."));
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
                    ? UiText.T("up")
                    : averageChange < 0
                        ? UiText.T("down")
                        : UiText.T("neutral");
                var agreementText = agreement is null
                    ? UiText.T("agreement not applicable (single model)")
                    : UiText.F("agreement {0} %", agreement.Value.ToString("N0", EnglishCulture));
                lines.Add(
                    UiText.F("Period +{0}: {1} %; {2} ({3}).", period + 1, averageChange.ToString("+#,##0.00;-#,##0.00;0.00", EnglishCulture), agreementText, direction));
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
            ForecastOutput.Text = UiText.F("Unable to download Chronos-Bolt-Tiny: {0}", exception.Message);
        }
        catch (TaskCanceledException)
        {
            ForecastOutput.Text = UiText.T("Chronos-Bolt-Tiny download timed out. Check your connection and try again.");
        }
        catch (InvalidOperationException exception)
        {
            ForecastOutput.Text = exception.Message;
        }
        catch (Exception exception)
        {
            // An unhandled exception in an event handler would close the application.
            ForecastOutput.Text = UiText.F("Unable to calculate the forecasts: {0}", exception.Message);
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
            ? UiText.T("bullish")
            : projection.Signal < 0
                ? UiText.T("bearish")
                : UiText.T("neutral");
        var strength = Math.Abs(projection.Signal).ToString("P0", EnglishCulture);
        return new ForecastResult(
            UiText.F("{0} — signal {1}, strength {2}", name, direction, strength),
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
        var volumeChanges = CalculateVolumeChanges(marketBars);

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
            UiText.T("Technical indicator movement window"),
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
                UiText.F("Invalid parameters for {0}: enter {1} integer value(s) separated by semicolons.", UiText.T(modelName), ranges.Length));
        }

        var parameters = new int[ranges.Length];
        for (var index = 0; index < ranges.Length; index++)
        {
            if (!int.TryParse(values[index], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
                || value < ranges[index].Minimum
                || value > ranges[index].Maximum)
            {
                throw new InvalidOperationException(
                    UiText.F("Invalid parameter for {0}: value {1} must be between {2} and {3}.", UiText.T(modelName), index + 1, ranges[index].Minimum, ranges[index].Maximum));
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
                UiText.F("Invalid parameters for {0}: enter {1} numeric value(s) separated by semicolons.", UiText.T(modelName), ranges.Length));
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
                    UiText.F("Invalid parameter for {0}: value {1} must be between {2} and {3}.", UiText.T(modelName), index + 1, ranges[index].Minimum.ToString(CultureInfo.InvariantCulture), ranges[index].Maximum.ToString(CultureInfo.InvariantCulture)));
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
                UiText.F("{0}: the window must be 0 (all history) or between {1} and {2} observations.", UiText.T(modelName), minimumWindow, observationCount));
        }
    }

    private static string FormatWindow(int window) =>
        window == 0 ? "all history" : window.ToString(CultureInfo.InvariantCulture);

    private static IReadOnlyList<double> CalculatePercentChanges(IReadOnlyList<double> closes)
    {
        if (closes.Count < 3)
        {
            throw new InvalidOperationException(
                UiText.T("Percentage forecast mode requires at least three closes to calculate two changes."));
        }

        if (closes.Any(value => value <= 0))
        {
            throw new InvalidOperationException(
                UiText.T("Percentage forecast mode requires strictly positive closing prices."));
        }

        var changes = new double[closes.Count - 1];
        for (var index = 1; index < closes.Count; index++)
        {
            var change = CalculatePercentChange(closes[index], closes[index - 1]);
            if (!double.IsFinite(change))
            {
                throw new InvalidOperationException(
                    UiText.T("Percentage change calculation exceeds the supported numeric range."));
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
                    UiText.T("A forecast change below -100% cannot be converted to a price."));
            }

            var ratio = 1 + percentage / 100;
            var price = previousPrice * ratio;
            if (!double.IsFinite(price))
            {
                throw new InvalidOperationException(
                    UiText.T("Conversion of forecast changes to prices exceeds the supported numeric range."));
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
            throw new InvalidOperationException(UiText.T("The average exceeds the supported numeric range."));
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
        string.Create(CultureInfo.InvariantCulture, $"{Underlying}: {SentimentScore:+0.0;-0.0;0.0}  {UiText.T(SentimentLabel)}");
    public bool IsNeutral => Math.Abs(SentimentScore) < 0.05;
}

// The texts are created on demand: only the visible rows of a very long list need them.
public sealed record MacroEconomicTableRow(
    MacroEconomicSeries Source,
    DateTimeOffset Timestamp,
    double RawValue,
    double SentimentScore,
    string SentimentLabel)
{
    public string Date => Timestamp.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
    public string Series => $"{UiText.T(Source.Category)} — {UiText.T(Source.Name)}";
    public string Value => string.Create(CultureInfo.InvariantCulture, $"{RawValue:0.######} {UiText.T(Source.Unit)}");
    public string Sentiment =>
        string.Create(CultureInfo.InvariantCulture, $"{SentimentScore:+0.0;-0.0;0.0}  {UiText.T(SentimentLabel)}");
}

public sealed record CorporateActionTableRow(
    string Date,
    string Action,
    string Amount,
    string Details);