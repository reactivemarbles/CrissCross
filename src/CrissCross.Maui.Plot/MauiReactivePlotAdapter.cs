// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using CrissCross.Plot;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

using Color = CrissCross.Plot.Color;
using Colors = CrissCross.Plot.Colors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>Draws one data series on a MAUI chart and keeps it up to date as reactive plot updates arrive.</summary>
internal sealed partial class MauiReactivePlotAdapter : IReactivePlotAdapter
{
    /// <summary>The live chart view model that shows the series.</summary>
    private readonly LiveChartViewModel _chart;

    /// <summary>The plot lock that stops the chart from drawing while the series changes.</summary>
    private readonly object _plotSync;

    /// <summary>The series color to use when an update does not name one.</summary>
    private readonly string _color;

    /// <summary>The user-editable series settings, which are kept between source updates.</summary>
    private readonly ReactivePlotSeriesSettings _settings;

    /// <summary>The data feed for a signal series, or <see langword="null"/> for other plot types.</summary>
    private readonly Signal<(string? Name, IList<double>? Value, IList<double> X, int Axis)>? _signalSubject;

    /// <summary>The data feed for a scatter series, or <see langword="null"/> for other plot types.</summary>
    private readonly Signal<(string? Name, IList<double>? X, IList<double> Y, int Axis)>? _scatterSubject;

    /// <summary>The data feed for a data logger series, or <see langword="null"/> for other plot types.</summary>
    private readonly Signal<(string? Name, IList<double>? Value, int Axis, int NPoints)>? _dataLoggerSubject;

    /// <summary>The data feed for a streamer series, or <see langword="null"/> for other plot types.</summary>
    private readonly Signal<(string? Name, IList<double>? Y, IList<double> X, int Axis)>? _streamerSubject;

    /// <summary>The kept X values, used to redraw the series after appends and setting changes.</summary>
    private readonly List<double> _retainedX = [];

    /// <summary>The kept Y values, used to redraw the series after appends and setting changes.</summary>
    private readonly List<double> _retainedY = [];

    /// <summary>The current plot UI element, or <see langword="null"/> when the series does not use one.</summary>
    private IPlottableUI? _ui;

    /// <summary>The drawn item for a snapshot chart type, such as a line or bar series. A snapshot chart is redrawn in full on each update.</summary>
    private IPlottable? _snapshotPlottable;

    /// <summary>The X-axis kind that the current signal UI element was created for.</summary>
    private PlotXAxisKind? _signalXAxisKind;

    /// <summary>A flag that is nonzero after the adapter has been disposed.</summary>
    private int _disposed;

    /// <summary>Whether the series settings have taken their starting values from a source update.</summary>
    private bool _settingsInitialized;

    /// <summary>Whether the latest update carries a full set of kept points that replaces the earlier ones.</summary>
    private bool _incomingSnapshot;

    /// <summary>Whether the series has made its first Y axis visible.</summary>
    private bool _axisAssigned;

    /// <summary>Whether settings are being copied to the UI element, so that its change events must be ignored.</summary>
    private bool _applyingSettings;

    /// <summary>The X-axis kind of the latest update, used to redraw kept data.</summary>
    private PlotXAxisKind _lastXAxisKind;

    /// <summary>Initializes a new instance of the <see cref="MauiReactivePlotAdapter"/> class.</summary>
    /// <param name="chart">The live chart view model that will show the series. Its plot must exist.</param>
    /// <param name="key">The key that identifies the series.</param>
    /// <param name="plotType">The way the series is drawn.</param>
    /// <param name="color">The default series color, as a color name or a hexadecimal value that starts with <c>#</c>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="chart"/> or <paramref name="color"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="plotType"/> is not a supported plot type.</exception>
    internal MauiReactivePlotAdapter(LiveChartViewModel chart, PlotSeriesKey key, PlotType plotType, string color)
    {
        ArgumentExceptionHelper.ThrowIfNull(chart);
        ArgumentExceptionHelper.ThrowIfNull(color);

        _chart = chart;
        _color = color;
        Key = key;
        PlotType = plotType;
        _settings = new(key, plotType, color);
        _plotSync = chart.MauiPlot1vm!.Plot.Sync;
        lock (_plotSync)
        {
            var initialization = CreateInitialization(plotType);
            _chart.SeriesSettings.Add(_settings);
            _settings.PropertyChanged += SettingsChanged;
            _chart.PropertyChanged += ChartSettingsChanged;

            _signalSubject = initialization.SignalSubject;
            _scatterSubject = initialization.ScatterSubject;
            _dataLoggerSubject = initialization.DataLoggerSubject;
            _streamerSubject = initialization.StreamerSubject;
            _ui = initialization.Ui;
            AddUiIfPresent();
        }
    }

    /// <summary>Gets the key that identifies the series.</summary>
    public PlotSeriesKey Key { get; }

    /// <summary>Gets the way the series is drawn.</summary>
    public PlotType PlotType { get; }

    /// <summary>Applies an update to the series and redraws the chart. A paused series ignores every update except a clear.</summary>
    /// <param name="update">The data, X-axis kind and options to apply.</param>
    /// <exception cref="ObjectDisposedException">The adapter has been disposed.</exception>
    public void Apply(ReactivePlotUpdate update)
    {
        lock (_plotSync)
        {
            ApplyCore(update);
        }
    }

    /// <summary>Removes the series and its settings from the chart and releases its resources. Later calls do nothing.</summary>
    public void Dispose()
    {
        lock (_plotSync)
        {
            DisposeCore();
        }
    }

    /// <summary>Applies a complete update. The caller must hold the plot lock.</summary>
    /// <param name="update">The data, X-axis kind and options to apply.</param>
    /// <exception cref="ObjectDisposedException">The adapter has been disposed.</exception>
    private void ApplyCore(ReactivePlotUpdate update)
    {
        EnsureNotDisposed();
        if (!_settingsInitialized && update.Kind != ReactivePlotUpdateKind.Clear)
        {
            _settings.Initialize(update);
            _settingsInitialized = true;
        }

        if (_settings.IsPaused && update.Kind != ReactivePlotUpdateKind.Clear)
        {
            return;
        }

        _incomingSnapshot = update.MaxPoints is not null && PlotType != PlotType.DataLogger;
        update = update with { Style = _settings.CreateStyle(), MaxPoints = _settings.MaxPoints ?? update.MaxPoints };
        ConfigureXAxis(update.XAxisKind);
        _lastXAxisKind = update.XAxisKind;
        if (TryApplyClear(update))
        {
            return;
        }

        ApplyStreamerSettings();

        ApplyPlotUpdate(update);
        TrimUiPoints();
        ApplyStyle(update.Style);
        AssignAxis(update.Key.Axis);
        _chart.MauiPlot1vm?.Refresh();
    }

    /// <summary>Removes the series and releases its resources once. The caller must hold the plot lock.</summary>
    private void DisposeCore()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        _settings.PropertyChanged -= SettingsChanged;
        _chart.PropertyChanged -= ChartSettingsChanged;
        _ = _chart.SeriesSettings.Remove(_settings);
        _settings.Dispose();
        if (_ui is not null)
        {
            _ui.ChartSettings.PropertyChanged -= UiSettingsChanged;
            _ = _chart.PlotLinesCollectionUI.Remove(_ui);
            _ui.RemoveFromPlot(_chart.MauiPlot1vm!.Plot);
        }

        DisposeSubject(_signalSubject);
        DisposeSubject(_scatterSubject);
        DisposeSubject(_dataLoggerSubject);
        DisposeSubject(_streamerSubject);
        _ui?.Dispose();
        RemoveSnapshotPlottable();
    }

    /// <summary>Creates the data feed and UI element that a plot type needs at the start.</summary>
    /// <param name="plotType">The way the series is drawn.</param>
    /// <returns>The data feeds and UI element. Parts that the plot type does not need yet are <see langword="null"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="plotType"/> is not a supported plot type.</exception>
    private PlotAdapterInitialization CreateInitialization(PlotType plotType) =>
        plotType switch
        {
            PlotType.Signal => new(new(), null, null, null, null),
            PlotType.Scatter => CreateScatterInitialization(),
            PlotType.DataLogger => CreateDataLoggerInitialization(),
            PlotType.Streamer => CreateStreamerInitialization(),
            PlotType.SignalXY or PlotType.Line or PlotType.StepLine or PlotType.Area or PlotType.Bar or PlotType.Stem or PlotType.Points => new(null, null, null, null, null),
            _ => throw new ArgumentOutOfRangeException(nameof(plotType), plotType, "Unsupported reactive plot type."),
        };

    /// <summary>Creates the data feed and UI element for a scatter series.</summary>
    /// <returns>The scatter data feed and its UI element.</returns>
    private PlotAdapterInitialization CreateScatterInitialization()
    {
        Signal<(string? Name, IList<double>? X, IList<double> Y, int Axis)> scatterSubject = new();
        return new(null, scatterSubject, null, null, new ScatterUI(_chart.MauiPlot1vm!, scatterSubject, _color));
    }

    /// <summary>Creates the data feed and UI element for a data logger series.</summary>
    /// <returns>The data logger feed and its UI element.</returns>
    private PlotAdapterInitialization CreateDataLoggerInitialization()
    {
        Signal<(string? Name, IList<double>? Value, int Axis, int NPoints)> dataLoggerSubject = new();
        return new(null, null, dataLoggerSubject, null, new DataLoggerUI(_chart.MauiPlot1vm!, dataLoggerSubject, _color));
    }

    /// <summary>Creates the data feed and UI element for a streamer series, which shows a fixed number of the latest samples.</summary>
    /// <returns>The streamer data feed and its UI element.</returns>
    private PlotAdapterInitialization CreateStreamerInitialization()
    {
        Signal<(string? Name, IList<double>? Y, IList<double> X, int Axis)> streamerSubject = new();
        return new(
            null,
            null,
            null,
            streamerSubject,
            new StreamerUI(
                _chart.MauiPlot1vm!,
                streamerSubject,
                fs: 1,
                sampleCount: 1,
                plottedPointCount: Math.Max(1, _chart.NumberPointsPlotted),
                _color));
    }

    /// <summary>Switches the shared chart X axis between date and numeric forms when the incoming series needs it.</summary>
    /// <param name="axisKind">The way the incoming X values are read.</param>
    private void ConfigureXAxis(PlotXAxisKind axisKind)
    {
        var isDateTime = axisKind is PlotXAxisKind.OADate or PlotXAxisKind.Ticks;
        if (_chart.IsXAxisDateTime == isDateTime)
        {
            return;
        }

        if (isDateTime)
        {
            _chart.CreateAxisWithTimeStamp();
        }
        else
        {
            _chart.CreateAxisWithPoints();
        }

        _chart.IsXAxisDateTime = isDateTime;
    }

    /// <summary>Throws when the adapter has been disposed.</summary>
    /// <exception cref="ObjectDisposedException">The adapter has been disposed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void EnsureNotDisposed() =>
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

    /// <summary>Clears the series when the update is a clear or a replace.</summary>
    /// <param name="update">The incoming update.</param>
    /// <returns><see langword="true"/> for a clear, which needs no further work; otherwise, <see langword="false"/>.</returns>
    private bool TryApplyClear(ReactivePlotUpdate update) =>
        update.Kind switch
        {
            ReactivePlotUpdateKind.Clear => ApplyClear(update, true),
            ReactivePlotUpdateKind.Replace => ApplyClear(update, false),
            _ => false,
        };

    /// <summary>Sends the update data to the series in the way its plot type needs.</summary>
    /// <param name="update">An update that is not a clear.</param>
    private void ApplyPlotUpdate(ReactivePlotUpdate update)
    {
        var apply = ResolvePlotUpdateApplier();
        apply(update);
    }

    /// <summary>Selects the method that applies updates for the current plot type.</summary>
    /// <returns>The method that applies an update.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="PlotType"/> is not supported by the MAUI adapter.</exception>
    private Action<ReactivePlotUpdate> ResolvePlotUpdateApplier() =>
        PlotType switch
        {
            PlotType.Signal => ApplySignal,
            PlotType.Scatter => ApplyScatter,
            PlotType.DataLogger => ApplyDataLogger,
            PlotType.Streamer => ApplyStreamer,
            PlotType.SignalXY => ApplySignalXySnapshot,
            PlotType.Line or PlotType.StepLine or PlotType.Area or PlotType.Bar or PlotType.Stem or PlotType.Points => ApplySnapshot,
            _ => throw new ArgumentOutOfRangeException(
                nameof(PlotType),
                PlotType,
                "The plot type is not supported by the MAUI adapter."),
        };

    /// <summary>Combines the update with the kept points and draws them as a signal XY series.</summary>
    /// <param name="update">The incoming update.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ApplySignalXySnapshot(ReactivePlotUpdate update) =>
        ApplySignalXy(PrepareSnapshotUpdate(update));

    /// <summary>Redraws the kept points as a line, step line, area, bar, stem or points series, replacing the earlier drawing.</summary>
    /// <param name="update">The incoming update.</param>
    /// <exception cref="InvalidOperationException">The chart has no MAUI plot, or the plot type is not one of the listed chart types.</exception>
    private void ApplySnapshot(ReactivePlotUpdate update)
    {
        var snapshot = PrepareSnapshotUpdate(update);
        var x = ConvertXValues(snapshot.X, snapshot.XAxisKind);
        var y = CopyToArray(snapshot.Y);
        var plot =
            _chart.MauiPlot1vm?.Plot ?? throw new InvalidOperationException("The MAUI plot has not been initialized.");
        RemoveSnapshotPlottable();
        _snapshotPlottable = PlotType switch
        {
            PlotType.Line => plot.Add.ScatterLine(x, y),
            PlotType.StepLine => CreateStepLine(plot, x, y),
            PlotType.Area => CreateArea(plot, x, y, snapshot.Style),
            PlotType.Bar => plot.Add.Bars(x, y),
            PlotType.Stem => plot.Add.Lollipop(y, x),
            PlotType.Points => plot.Add.ScatterPoints(x, y),
            _ => throw new InvalidOperationException($"Plot type '{PlotType}' is not a snapshot chart type."),
        };

        SetLegendText(_snapshotPlottable, _settings.SeriesLabel, snapshot.Style?.ShowInLegend ?? true);
    }

    /// <summary>Applies a style to the active series.</summary>
    /// <param name="style">The series style, or <see langword="null"/> to leave the series unchanged.</param>
    private void ApplyStyle(ReactivePlotSeriesStyle? style)
    {
        if (style is null)
        {
            return;
        }

        ApplyUiSettings(style);

        if (_snapshotPlottable is null)
        {
            return;
        }

        var color = ColorNames.Resolve(style.Color ?? _color);
        SetLegendText(_snapshotPlottable, _settings.SeriesLabel, style.ShowInLegend);
        _snapshotPlottable.IsVisible = style.LineMode != PlotLineMode.Hidden;
        if (PlotType == PlotType.Area && _snapshotPlottable is Scatter area)
        {
            area.FillY = style.BaselineMode != PlotBaselineMode.None;
            area.FillYValue = style.BaselineMode == PlotBaselineMode.Custom ? style.Baseline : 0;
        }

        var apply = _snapshotPlottable switch
        {
            Scatter scatter => new Action(() => ApplyScatterStyle(scatter, color, style)),
            BarPlot bars => () => bars.Color = color,
            LollipopPlot stem => () => ApplyStemStyle(stem, color, style),
            _ => null,
        };
        apply?.Invoke();

        static void ApplyScatterStyle(Scatter scatter, Color color, ReactivePlotSeriesStyle style)
        {
            scatter.LineColor = color;
            scatter.MarkerColor = color;
            scatter.LineWidth = style.LineMode == PlotLineMode.MarkersOnly ? 0 : style.LineWidth;
            scatter.MarkerSize = style.LineMode == PlotLineMode.LineOnly ? 0 : style.MarkerSize;
        }

        static void ApplyStemStyle(LollipopPlot stem, Color color, ReactivePlotSeriesStyle style)
        {
            stem.LineColor = color;
            stem.MarkerColor = color;
            stem.LineWidth = style.LineMode == PlotLineMode.MarkersOnly ? 0 : style.LineWidth;
            stem.MarkerSize = style.LineMode == PlotLineMode.LineOnly ? 0 : style.MarkerSize;
        }
    }

    /// <summary>Copies the settings and style to the series UI element, if the series has one.</summary>
    /// <param name="style">The style to apply.</param>
    private void ApplyUiSettings(ReactivePlotSeriesStyle style)
    {
        if (_ui is null)
        {
            return;
        }

        _applyingSettings = true;
        try
        {
            _ui.ChartSettings.LineWidth = style.LineWidth;
            _ui.ChartSettings.ItemName = _settings.SeriesLabel;
            _ui.NumberPointsPlotted = GetPointLimit();
            _ui.UseFixedNumberOfPoints = GetPointLimit() != int.MaxValue;
            _ui.ChartSettings.IsCrossHairVisible = _settings.IsCrossHairVisible;
            _ui.ChartSettings.IsChecked = style.LineMode != PlotLineMode.Hidden;
            _ui.ChartSettings.Visibility = style.LineMode == PlotLineMode.Hidden ? "Invisible" : "Visible";
            if (!string.IsNullOrWhiteSpace(style.Color))
            {
                _ui.ChartSettings.Color = style.Color;
            }

            ApplyUiStyle(style);
        }
        finally
        {
            _applyingSettings = false;
        }
    }

    /// <summary>Saves visibility and crosshair changes made on the series UI element to the series settings.</summary>
    /// <param name="sender">The chart settings that changed.</param>
    /// <param name="args">The details that name the changed property.</param>
    private void UiSettingsChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (_applyingSettings || !_settingsInitialized || _ui is null)
        {
            return;
        }

        if (args.PropertyName == nameof(ChartObjects.IsChecked))
        {
            _settings.IsVisible = _ui.ChartSettings.IsChecked;
        }

        if (args.PropertyName != nameof(ChartObjects.IsCrossHairVisible))
        {
            return;
        }

        _settings.IsCrossHairVisible = _ui.ChartSettings.IsCrossHairVisible;
    }

    /// <summary>Restyles and redraws the series as soon as its settings change.</summary>
    /// <param name="sender">The series settings that changed.</param>
    /// <param name="args">The details that name the changed property.</param>
    private void SettingsChanged(object? sender, PropertyChangedEventArgs args)
    {
        lock (_plotSync)
        {
            if (!_settingsInitialized || Volatile.Read(ref _disposed) != 0)
            {
                return;
            }

            ApplyStyle(_settings.CreateStyle());
            TrimUiPoints();
            if (args.PropertyName == nameof(ReactivePlotSeriesSettings.MaxPoints))
            {
                ReapplyRetainedData();
            }

            _chart.MauiPlot1vm?.Refresh();
        }
    }

    /// <summary>Redraws the series when the chart-wide point limit changes, without waiting for new data.</summary>
    /// <param name="sender">The chart view model that changed.</param>
    /// <param name="args">The details that name the changed property.</param>
    private void ChartSettingsChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName is not (nameof(LiveChartViewModel.NumberPointsPlotted) or nameof(LiveChartViewModel.UseFixedNumberOfPoints)))
        {
            return;
        }

        lock (_plotSync)
        {
            ReapplyRetainedData();
            ApplyStyle(_settings.CreateStyle());
            TrimUiPoints();
            _chart.MauiPlot1vm?.Refresh();
        }
    }

    /// <summary>Redraws the kept data without waiting for the source to send more. It does nothing when no data is kept.</summary>
    private void ReapplyRetainedData()
    {
        if (_retainedX.Count == 0 || Volatile.Read(ref _disposed) != 0)
        {
            return;
        }

        var replay = new ReactivePlotUpdate(
            Key,
            PlotType,
            ReactivePlotUpdateKind.Replace,
            _retainedX.ToArray(),
            _retainedY.ToArray(),
            _lastXAxisKind,
            0,
            _settings.MaxPoints,
            _settings.CreateStyle());
        ApplyPlotUpdate(replay);
        ApplyStyle(replay.Style);
        AssignAxis(Key.Axis);
    }

    /// <summary>Removes the oldest points above the point limit from signal and data logger series.</summary>
    private void TrimUiPoints()
    {
        var maximum = GetPointLimit();
        if (maximum == int.MaxValue)
        {
            return;
        }

        var logger = _ui switch
        {
            SignalUI signal => signal.PlotLine,
            DataLoggerUI dataLogger => dataLogger.PlotLine,
            _ => null,
        };

        if (logger is null || logger.Data.Coordinates.Count <= maximum)
        {
            return;
        }

        logger.Data.Coordinates.RemoveRange(0, logger.Data.Coordinates.Count - maximum);
    }

    /// <summary>Finds the smallest point limit set by the series and, when it uses a fixed number of points, by the chart.</summary>
    /// <returns>The largest number of points to show, or <see cref="int.MaxValue"/> when there is no limit.</returns>
    private int GetPointLimit() => _chart.UseFixedNumberOfPoints
        ? Math.Min(_settings.MaxPoints ?? int.MaxValue, Math.Max(1, _chart.NumberPointsPlotted))
        : _settings.MaxPoints ?? int.MaxValue;

    /// <summary>Gets the number of samples that a streamer series shows.</summary>
    /// <returns>The limit of the series, or the chart's number of points when it has none. It is at least one.</returns>
    private int GetStreamerCapacity() => _settings.MaxPoints ?? Math.Max(1, _chart.NumberPointsPlotted);

    /// <summary>Applies visibility, color, line, marker, legend and streamer settings to the item drawn by the series UI element.</summary>
    /// <param name="style">The style to apply.</param>
    /// <exception cref="ArgumentOutOfRangeException">The streamer view mode is not a known value.</exception>
    private void ApplyUiStyle(ReactivePlotSeriesStyle style)
    {
        var plottable = _ui?.GetPlottable();

        if (plottable is null)
        {
            return;
        }

        plottable.IsVisible = style.LineMode != PlotLineMode.Hidden;
        var color = ColorNames.Resolve(style.Color ?? _color);
        var line = (IHasLine)plottable;
        line.LineStyle.Width = style.LineMode == PlotLineMode.MarkersOnly ? 0 : style.LineWidth;
        line.LineStyle.Color = color;

        var marker = (IHasMarker)plottable;
        marker.MarkerStyle.Size = style.LineMode == PlotLineMode.LineOnly ? 0 : style.MarkerSize;
        marker.MarkerStyle.FillColor = color;
        marker.MarkerStyle.LineColor = color;

        ApplyStreamerSettings();

        SetUiLegendText(plottable, _settings.SeriesLabel, style.ShowInLegend);
    }

    /// <summary>Applies the sample period, buffer size and view mode to a streamer series. Changing the buffer size empties the buffer.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The streamer view mode is not a known value.</exception>
    private void ApplyStreamerSettings()
    {
        if (_ui is not StreamerUI { PlotLine: { } streamer })
        {
            return;
        }

        var capacity = GetStreamerCapacity();
        if (streamer.Data.Length != capacity)
        {
            streamer.Data = new(new double[capacity]);
        }

        streamer.Period = _settings.SamplePeriod;

        var apply = _settings.StreamerViewMode switch
        {
            StreamerViewMode.ScrollLeft => new Action(streamer.ViewScrollLeft),
            StreamerViewMode.ScrollRight => streamer.ViewScrollRight,
            StreamerViewMode.WipeLeft => streamer.ViewWipeLeft,
            StreamerViewMode.WipeRight => () => streamer.ViewWipeRight(),
            _ => throw new ArgumentOutOfRangeException(nameof(_settings.StreamerViewMode)),
        };
        apply();
    }

    /// <summary>Sends an update to the signal series, creating its UI element when needed.</summary>
    /// <param name="update">The incoming update.</param>
    private void ApplySignal(ReactivePlotUpdate update)
    {
        EnsureSignalUi(update.XAxisKind);
        _signalSubject?.OnNext((update.Key.Name, CopyToList(update.Y), CopyToList(update.X), update.Key.Axis));
    }

    /// <summary>Combines the update with the kept points and shows them in the scatter series.</summary>
    /// <param name="update">The incoming update.</param>
    private void ApplyScatter(ReactivePlotUpdate update)
    {
        var scatterUpdate = PrepareSnapshotUpdate(update);
        if (_ui is not ScatterUI scatter)
        {
            return;
        }

        scatter.ChartSettings.ItemName = scatterUpdate.Key.Name;
        scatter.InsertData(ConvertXValues(scatterUpdate.X, scatterUpdate.XAxisKind), CopyToList(scatterUpdate.Y));
    }

    /// <summary>Sends the Y values and the point limit to the data logger series.</summary>
    /// <param name="update">The incoming update.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ApplyDataLogger(ReactivePlotUpdate update) =>
        _dataLoggerSubject?.OnNext(
            (update.Key.Name, CopyToList(update.Y), update.Key.Axis, Math.Min(update.MaxPoints ?? int.MaxValue, GetPointLimit())));

    /// <summary>Sends the update values to the streamer series.</summary>
    /// <param name="update">The incoming update.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ApplyStreamer(ReactivePlotUpdate update) =>
        _streamerSubject?.OnNext((update.Key.Name, CopyToList(update.Y), CopyToList(update.X), update.Key.Axis));

    /// <summary>Adds the current UI element to the chart, watches its settings and assigns its Y axis.</summary>
    private void AddUi()
    {
        if (_ui is null)
        {
            return;
        }

        _chart.PlotLinesCollectionUI.Add(_ui);
        _ui.ChartSettings.PropertyChanged += UiSettingsChanged;
        _chart.UpdateChartObjectsCollection();
        AssignAxis(Key.Axis);
    }

    /// <summary>Creates the signal UI element, or replaces it when the X-axis kind changes.</summary>
    /// <param name="axisKind">The way the X values are read.</param>
    private void EnsureSignalUi(PlotXAxisKind axisKind)
    {
        if (_ui is SignalUI && _signalXAxisKind == axisKind)
        {
            return;
        }

        if (_ui is not null)
        {
            _ui.ChartSettings.PropertyChanged -= UiSettingsChanged;
            _ = _chart.PlotLinesCollectionUI.Remove(_ui);
            _ui.RemoveFromPlot(_chart.MauiPlot1vm!.Plot);
            _ui.Dispose();
            _ui = null;
            _chart.UpdateChartObjectsCollection();
        }

        _signalXAxisKind = axisKind;
        _ui = new SignalUI(
            _chart.MauiPlot1vm!,
            _signalSubject!,
            _chart.MouseCoordinatesObservable,
            _color,
            new SignalUIOptions
            {
                FixedPoints = _chart.WhenAnyValue(static x => x.UseFixedNumberOfPoints),
                NumberPointsPlotted = _chart.WhenAnyValue(static x => x.NumberPointsPlotted),
                Ticks = axisKind == PlotXAxisKind.Ticks,
            });
        AddUi();
    }

    /// <summary>Adds the points of an append or replace update to the kept points and drops the oldest ones above the series limit.</summary>
    /// <param name="update">The incoming update.</param>
    /// <returns>The update with the latest kept points up to the point limit. Other kinds of update come back unchanged.</returns>
    private ReactivePlotUpdate PrepareSnapshotUpdate(ReactivePlotUpdate update)
    {
        if (update.Kind == ReactivePlotUpdateKind.Replace || _incomingSnapshot)
        {
            _retainedX.Clear();
            _retainedY.Clear();
        }

        if (update.Kind != ReactivePlotUpdateKind.Append && update.Kind != ReactivePlotUpdateKind.Replace)
        {
            return update;
        }

        _retainedX.AddRange(update.X);
        _retainedY.AddRange(update.Y);
        var maxPoints = _settings.MaxPoints ?? int.MaxValue;
        if (_retainedX.Count > maxPoints)
        {
            var excess = _retainedX.Count - maxPoints;
            _retainedX.RemoveRange(0, excess);
            _retainedY.RemoveRange(0, excess);
        }

        return update with
        {
            X = CopyTail(_retainedX, GetPointLimit()),
            Y = CopyTail(_retainedY, GetPointLimit()),
        };
    }

    /// <summary>Creates the signal XY UI element on first use, or replaces its data on later updates.</summary>
    /// <param name="update">The update that holds the points to show.</param>
    private void ApplySignalXy(ReactivePlotUpdate update)
    {
        if (_ui is not SignalXY_UI signalXy)
        {
            _ui = new SignalXY_UI(
                _chart.MauiPlot1vm!,
                (update.Key.Name, CopyToList(update.Y), ConvertXValues(update.X, update.XAxisKind), update.Key.Axis),
                _color,
                coordinatesObs: _chart.MouseCoordinatesObservable);
            AddUi();
            return;
        }

        signalXy.PlotLine!.Data = new SignalXYSourceDoubleArray(ConvertXValues(update.X, update.XAxisKind), CopyToArray(update.Y));
    }

    /// <summary>Removes the kept and drawn data of the series and redraws the chart.</summary>
    /// <param name="update">The update that asked for the clear. Its key names the Y axis.</param>
    private void ApplyClear(ReactivePlotUpdate update)
    {
        _retainedX.Clear();
        _retainedY.Clear();

        ClearUi();
        RemoveSnapshotPlottable();

        AssignAxis(update.Key.Axis);
        _chart.MauiPlot1vm?.Refresh();
    }

    /// <summary>Clears the series and returns a value chosen by the caller.</summary>
    /// <param name="update">The update that asked for the clear.</param>
    /// <param name="result">The value to return.</param>
    /// <returns>The value of <paramref name="result"/>.</returns>
    private bool ApplyClear(ReactivePlotUpdate update, bool result)
    {
        ApplyClear(update);
        return result;
    }

    /// <summary>Removes the data from the current UI element, if there is one.</summary>
    private void ClearUi()
    {
        var clear = ResolveClearUiAction();
        clear?.Invoke();
    }

    /// <summary>Selects the action that clears the current UI element.</summary>
    /// <returns>The clear action, or <see langword="null"/> when no UI element is active.</returns>
    private Action? ResolveClearUiAction() =>
        _ui switch
        {
            SignalXY_UI signalXy => () => ClearSignalXy(signalXy),
            ScatterUI scatter => () => scatter.InsertData([], []),
            SignalUI signal => signal.ClearData,
            DataLoggerUI dataLogger => () => dataLogger.PlotLine!.Data.Coordinates.Clear(),
            StreamerUI streamer => () => ClearStreamer(streamer),
            _ => null,
        };

    /// <summary>Replaces the streamer buffer with zeros. The new size is the chart point count, with a minimum of one.</summary>
    /// <param name="streamer">The streamer UI element to clear.</param>
    private void ClearStreamer(StreamerUI streamer)
    {
        if (streamer.PlotLine?.Data is null)
        {
            return;
        }

        streamer.PlotLine.Data = new(new double[GetStreamerCapacity()]);
    }

    /// <summary>Attaches the series to a Y axis and to the chart X axis. The first assignment also makes the Y axis visible.</summary>
    /// <param name="axis">The zero-based Y axis index. An index outside the Y axis list is ignored.</param>
    private void AssignAxis(int axis)
    {
        if (axis < 0 || axis >= _chart.YAxisList.Count)
        {
            return;
        }

        var verticalAxis = _chart.YAxisList[axis];
        if (!_axisAssigned)
        {
            verticalAxis.IsVisible = true;
            _axisAssigned = true;
        }

        if (_ui is not null)
        {
            _ui.ChartSettings.Marker!.Axes.YAxis = verticalAxis;
            _ui.ChartSettings.MarkerText!.Axes.YAxis = verticalAxis;
            _ui.ChartSettings.Crosshair!.Axes.YAxis = verticalAxis;
        }

        var plottable = _ui?.GetPlottable() ?? _snapshotPlottable;

        if (plottable is null)
        {
            return;
        }

        plottable.Axes.YAxis = verticalAxis;
        plottable.Axes.XAxis = _chart.XAxis1;
    }

    /// <summary>Removes the current snapshot drawing from the plot, if there is one.</summary>
    private void RemoveSnapshotPlottable()
    {
        if (_snapshotPlottable is null)
        {
            return;
        }

        _chart.MauiPlot1vm?.Plot.Remove(_snapshotPlottable);
        _snapshotPlottable = null;
    }

    /// <summary>Adds the UI element to the chart when the plot type created one.</summary>
    private void AddUiIfPresent()
    {
        if (_ui is null)
        {
            return;
        }

        AddUi();
    }

    /// <summary>Holds the data feeds and UI element created for a plot type when the adapter is built.</summary>
    /// <param name="SignalSubject">The signal data feed, or <see langword="null"/> when not used.</param>
    /// <param name="ScatterSubject">The scatter data feed, or <see langword="null"/> when not used.</param>
    /// <param name="DataLoggerSubject">The data logger feed, or <see langword="null"/> when not used.</param>
    /// <param name="StreamerSubject">The streamer data feed, or <see langword="null"/> when not used.</param>
    /// <param name="Ui">The plot UI element, or <see langword="null"/> when it is not created at the start.</param>
    private sealed record PlotAdapterInitialization(
        Signal<(string? Name, IList<double>? Value, IList<double> X, int Axis)>? SignalSubject,
        Signal<(string? Name, IList<double>? X, IList<double> Y, int Axis)>? ScatterSubject,
        Signal<(string? Name, IList<double>? Value, int Axis, int NPoints)>? DataLoggerSubject,
        Signal<(string? Name, IList<double>? Y, IList<double> X, int Axis)>? StreamerSubject,
        IPlottableUI? Ui);
}
