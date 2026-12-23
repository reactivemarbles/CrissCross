// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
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

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Applies normalized reactive plot updates to Avalonia plot UI elements.</summary>
internal sealed partial class AvaloniaReactivePlotAdapter : IReactivePlotAdapter
{
    /// <summary>Stores the owning live chart view model.</summary>
    private readonly LiveChartViewModel _chart;

    /// <summary>Coordinates complete series mutations with rendering.</summary>
    private readonly object _plotSync;

    /// <summary>Stores the configured series color.</summary>
    private readonly string _color;

    /// <summary>Stores editable settings retained across source updates.</summary>
    private readonly ReactivePlotSeriesSettings _settings;

    /// <summary>Sends data to a signal series. It is <see langword="null"/> for other plot types.</summary>
    private readonly Signal<(string? Name, IList<double>? Value, IList<double> X, int Axis)>? _signalSubject;

    /// <summary>Sends data to a scatter series. It is <see langword="null"/> for other plot types.</summary>
    private readonly Signal<(string? Name, IList<double>? X, IList<double> Y, int Axis)>? _scatterSubject;

    /// <summary>Sends data to a data logger series. It is <see langword="null"/> for other plot types.</summary>
    private readonly Signal<(string? Name, IList<double>? Value, int Axis, int NPoints)>? _dataLoggerSubject;

    /// <summary>Sends data to a streamer series. It is <see langword="null"/> for other plot types.</summary>
    private readonly Signal<(string? Name, IList<double>? Y, IList<double> X, int Axis)>? _streamerSubject;

    /// <summary>Stores retained X values for append operations.</summary>
    private readonly List<double> _retainedX = [];

    /// <summary>Stores retained Y values for append operations.</summary>
    private readonly List<double> _retainedY = [];

    /// <summary>Stores the current plottable UI element.</summary>
    private IPlottableUI? _ui;

    /// <summary>Stores the current snapshot-oriented CrissCross.Plot plottable.</summary>
    private IPlottable? _snapshotPlottable;

    /// <summary>Stores the signal X-axis kind currently used by the UI.</summary>
    private PlotXAxisKind? _signalXAxisKind;

    /// <summary>Stores whether the adapter has been disposed.</summary>
    private int _disposed;

    /// <summary>Stores whether source defaults have been applied.</summary>
    private bool _settingsInitialized;

    /// <summary>Stores whether the binder supplied a retained snapshot.</summary>
    private bool _incomingSnapshot;

    /// <summary>Stores whether initial axis visibility has been established.</summary>
    private bool _axisAssigned;

    /// <summary>Prevents recursive synchronization of the series selectors.</summary>
    private bool _applyingSettings;

    /// <summary>Stores the latest X-coordinate interpretation for static redraws.</summary>
    private PlotXAxisKind _lastXAxisKind;

    /// <summary>Initializes a new instance of the <see cref="AvaloniaReactivePlotAdapter"/> class. It adds the series settings and any series UI element to the chart.</summary>
    /// <param name="chart">The live chart view model that displays the series. Its plot control must already exist.</param>
    /// <param name="key">The key that identifies the series, including its name and Y axis index.</param>
    /// <param name="plotType">The kind of plot used to draw the series.</param>
    /// <param name="color">The series color, as a color name or a hexadecimal color code that starts with <c>#</c>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="chart"/> or <paramref name="color"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="plotType"/> is not a supported plot type.</exception>
    internal AvaloniaReactivePlotAdapter(LiveChartViewModel chart, PlotSeriesKey key, PlotType plotType, string color)
    {
        ArgumentExceptionHelper.ThrowIfNull(chart);
        ArgumentExceptionHelper.ThrowIfNull(color);

        _chart = chart;
        _color = color;
        Key = key;
        PlotType = plotType;
        _settings = new(key, plotType, color);
        _plotSync = chart.AvaPlot1vm!.Plot.Sync;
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

    /// <summary>Gets the key that identifies the series handled by this adapter.</summary>
    public PlotSeriesKey Key { get; }

    /// <summary>Gets the kind of plot used to draw the series.</summary>
    public PlotType PlotType { get; }

    /// <summary>Applies a data update to the series and refreshes the chart. Data updates are ignored while the series is paused, but a clear update is always applied.</summary>
    /// <param name="update">The update that holds the data, the update kind and the optional style.</param>
    /// <exception cref="ObjectDisposedException">The adapter has been disposed.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The plot type or a streamer view mode is not supported.</exception>
    /// <exception cref="InvalidOperationException">The chart has no plot to draw on.</exception>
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

    /// <summary>Applies a complete update while rendering is excluded.</summary>
    /// <param name="update">The update to apply.</param>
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
        _chart.AvaPlot1vm?.Refresh();
    }

    /// <summary>Removes the series while rendering is excluded.</summary>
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
            _ui.RemoveFromPlot(_chart.AvaPlot1vm!.Plot);
        }

        DisposeSubject(_signalSubject);
        DisposeSubject(_scatterSubject);
        DisposeSubject(_dataLoggerSubject);
        DisposeSubject(_streamerSubject);
        _ui?.Dispose();
        RemoveSnapshotPlottable();
    }

    /// <summary>Creates plot-type specific adapter state.</summary>
    /// <param name="plotType">The plot type.</param>
    /// <returns>The initialized adapter state.</returns>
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

    /// <summary>Creates scatter adapter state.</summary>
    /// <returns>The initialized adapter state.</returns>
    private PlotAdapterInitialization CreateScatterInitialization()
    {
        Signal<(string? Name, IList<double>? X, IList<double> Y, int Axis)> scatterSubject = new();
        return new(null, scatterSubject, null, null, new ScatterUI(_chart.AvaPlot1vm!, scatterSubject, _color));
    }

    /// <summary>Creates data logger adapter state.</summary>
    /// <returns>The initialized adapter state.</returns>
    private PlotAdapterInitialization CreateDataLoggerInitialization()
    {
        Signal<(string? Name, IList<double>? Value, int Axis, int NPoints)> dataLoggerSubject = new();
        return new(null, null, dataLoggerSubject, null, new DataLoggerUI(_chart.AvaPlot1vm!, dataLoggerSubject, _color));
    }

    /// <summary>Creates streamer adapter state.</summary>
    /// <returns>The initialized adapter state.</returns>
    private PlotAdapterInitialization CreateStreamerInitialization()
    {
        Signal<(string? Name, IList<double>? Y, IList<double> X, int Axis)> streamerSubject = new();
        return new(
            null,
            null,
            null,
            streamerSubject,
            new StreamerUI(
                _chart.AvaPlot1vm!,
                streamerSubject,
                fs: 1,
                sampleCount: 1,
                plottedPointCount: Math.Max(1, _chart.NumberPointsPlotted),
                _color));
    }

    /// <summary>Ensures the shared chart X axis matches the incoming series.</summary>
    /// <param name="axisKind">The incoming X-axis interpretation.</param>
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
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void EnsureNotDisposed() =>
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

    /// <summary>Applies clear semantics for clear and replace updates.</summary>
    /// <param name="update">The update to inspect. A replace update also clears the series.</param>
    /// <returns><see langword="true"/> when the update was a terminal clear.</returns>
    private bool TryApplyClear(ReactivePlotUpdate update) =>
        update.Kind switch
        {
            ReactivePlotUpdateKind.Clear => ApplyClear(update, true),
            ReactivePlotUpdateKind.Replace => ApplyClear(update, false),
            _ => false,
        };

    /// <summary>Applies a non-clear plot update.</summary>
    /// <param name="update">The update that holds the new data.</param>
    private void ApplyPlotUpdate(ReactivePlotUpdate update)
    {
        var apply = ResolvePlotUpdateApplier();
        apply(update);
    }

    /// <summary>Resolves the update applier for the current plot type.</summary>
    /// <returns>The update applier.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The plot type is not supported by the Avalonia adapter.</exception>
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
                "The plot type is not supported by the Avalonia adapter."),
        };

    /// <summary>Applies a signal XY update after preparing snapshot values.</summary>
    /// <param name="update">The update that holds the new X and Y values.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ApplySignalXySnapshot(ReactivePlotUpdate update) =>
        ApplySignalXy(PrepareSnapshotUpdate(update));

    /// <summary>Renders a retained snapshot using one of the extended CrissCross.Plot chart types.</summary>
    /// <param name="update">The source update.</param>
    /// <exception cref="InvalidOperationException">The chart has no plot, or the plot type is not a snapshot chart type.</exception>
    private void ApplySnapshot(ReactivePlotUpdate update)
    {
        var snapshot = PrepareSnapshotUpdate(update);
        var x = ConvertXValues(snapshot.X, snapshot.XAxisKind);
        var y = CopyToArray(snapshot.Y);
        var plot =
            _chart.AvaPlot1vm?.Plot ?? throw new InvalidOperationException("The Avalonia plot has not been initialized.");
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

    /// <summary>Applies immutable styling to the active series.</summary>
    /// <param name="style">The optional series style.</param>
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

    /// <summary>Updates settings on a UI-backed series.</summary>
    /// <param name="style">The effective style.</param>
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

    /// <summary>Preserves edits made through the existing external series selector.</summary>
    /// <param name="sender">The chart settings.</param>
    /// <param name="args">The changed property.</param>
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

    /// <summary>Refreshes presentation immediately when settings change.</summary>
    /// <param name="sender">The settings instance.</param>
    /// <param name="args">The changed property.</param>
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

            _chart.AvaPlot1vm?.Refresh();
        }
    }

    /// <summary>Updates static feeds when the global display window changes.</summary>
    /// <param name="sender">The chart view model.</param>
    /// <param name="args">The changed property.</param>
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
            _chart.AvaPlot1vm?.Refresh();
        }
    }

    /// <summary>Redraws retained snapshot data without awaiting another source emission.</summary>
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

    /// <summary>Enforces the editable retained point limit on logger-backed series.</summary>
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

    /// <summary>Resolves the tightest configured presentation point limit.</summary>
    /// <returns>The active point limit.</returns>
    private int GetPointLimit() => _chart.UseFixedNumberOfPoints
        ? Math.Min(_settings.MaxPoints ?? int.MaxValue, Math.Max(1, _chart.NumberPointsPlotted))
        : _settings.MaxPoints ?? int.MaxValue;

    /// <summary>Gets the number of samples that a streamer series shows.</summary>
    /// <returns>The limit of the series, or the chart's number of points when it has none. It is at least one.</returns>
    private int GetStreamerCapacity() => _settings.MaxPoints ?? Math.Max(1, _chart.NumberPointsPlotted);

    /// <summary>Applies line, marker, and legend settings to existing UI series.</summary>
    /// <param name="style">The effective series style.</param>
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

    /// <summary>Applies the fixed-buffer stream view and sample interval.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The streamer view mode is not supported.</exception>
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

    /// <summary>Applies a signal update.</summary>
    /// <param name="update">The update that holds the signal values.</param>
    private void ApplySignal(ReactivePlotUpdate update)
    {
        EnsureSignalUi(update.XAxisKind);
        _signalSubject?.OnNext((update.Key.Name, CopyToList(update.Y), CopyToList(update.X), update.Key.Axis));
    }

    /// <summary>Applies a scatter update.</summary>
    /// <param name="update">The update that holds the scatter points.</param>
    private void ApplyScatter(ReactivePlotUpdate update)
    {
        var scatterUpdate = PrepareSnapshotUpdate(update);
        _scatterSubject?.OnNext(
            (scatterUpdate.Key.Name, ConvertXValues(scatterUpdate.X, scatterUpdate.XAxisKind), CopyToList(scatterUpdate.Y), scatterUpdate.Key.Axis));
    }

    /// <summary>Applies a data logger update.</summary>
    /// <param name="update">The update that holds the values to log.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ApplyDataLogger(ReactivePlotUpdate update) =>
        _dataLoggerSubject?.OnNext(
            (update.Key.Name, CopyToList(update.Y), update.Key.Axis, Math.Min(update.MaxPoints ?? int.MaxValue, GetPointLimit())));

    /// <summary>Applies a streamer update.</summary>
    /// <param name="update">The update that holds the new samples.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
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

    /// <summary>Makes sure a signal UI element exists for the X-axis kind. It replaces the current element when the kind differs.</summary>
    /// <param name="axisKind">The way to read the X values of the incoming data.</param>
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
            _ui.RemoveFromPlot(_chart.AvaPlot1vm!.Plot);
            _ui.Dispose();
            _ui = null;
            _chart.UpdateChartObjectsCollection();
        }

        _signalXAxisKind = axisKind;
        _ui = new SignalUI(
            _chart.AvaPlot1vm!,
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

    /// <summary>Updates the retained history for an append or replace update and builds the data to draw. The history is trimmed to the series point limit.</summary>
    /// <param name="update">The incoming update.</param>
    /// <returns>For append and replace updates, a copy that holds the newest retained points within the display limit; otherwise, the update unchanged.</returns>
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

    /// <summary>Draws signal XY data. It creates the UI element on first use and otherwise replaces its data.</summary>
    /// <param name="update">The update that holds the X and Y values.</param>
    private void ApplySignalXy(ReactivePlotUpdate update)
    {
        if (_ui is not SignalXY_UI signalXy)
        {
            _ui = new SignalXY_UI(
                _chart.AvaPlot1vm!,
                (update.Key.Name, CopyToList(update.Y), ConvertXValues(update.X, update.XAxisKind), update.Key.Axis),
                _color,
                coordinatesObs: _chart.MouseCoordinatesObservable);
            AddUi();
            return;
        }

        signalXy.PlotLine!.Data = new SignalXYSourceDoubleArray(ConvertXValues(update.X, update.XAxisKind), CopyToArray(update.Y));
    }

    /// <summary>Removes the retained history and the drawn data, then refreshes the chart.</summary>
    /// <param name="update">The clear or replace update. Its key gives the Y axis index.</param>
    private void ApplyClear(ReactivePlotUpdate update)
    {
        _retainedX.Clear();
        _retainedY.Clear();

        ClearUi();
        RemoveSnapshotPlottable();

        AssignAxis(update.Key.Axis);
        _chart.AvaPlot1vm?.Refresh();
    }

    /// <summary>Applies a clear operation and returns the requested result.</summary>
    /// <param name="update">The clear or replace update.</param>
    /// <param name="result">The result to return.</param>
    /// <returns>The supplied result.</returns>
    private bool ApplyClear(ReactivePlotUpdate update, bool result)
    {
        ApplyClear(update);
        return result;
    }

    /// <summary>Clears the current UI element.</summary>
    private void ClearUi()
    {
        var clear = ResolveClearUiAction();
        clear?.Invoke();
    }

    /// <summary>Resolves the clear action for the current UI element.</summary>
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

    /// <summary>Clears a streamer UI element.</summary>
    /// <param name="streamer">The streamer UI element.</param>
    private void ClearStreamer(StreamerUI streamer)
    {
        if (streamer.PlotLine?.Data is null)
        {
            return;
        }

        streamer.PlotLine.Data = new(new double[GetStreamerCapacity()]);
    }

    /// <summary>Attaches the series to a Y axis and the chart X axis. An index outside the Y axis list is ignored.</summary>
    /// <param name="axis">The zero-based Y axis index.</param>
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

    /// <summary>Removes the current snapshot plottable from the underlying plot.</summary>
    private void RemoveSnapshotPlottable()
    {
        if (_snapshotPlottable is null)
        {
            return;
        }

        _chart.AvaPlot1vm?.Plot.Remove(_snapshotPlottable);
        _snapshotPlottable = null;
    }

    /// <summary>Adds the UI element when the current plot type owns one.</summary>
    private void AddUiIfPresent()
    {
        if (_ui is null)
        {
            return;
        }

        AddUi();
    }

    /// <summary>Stores the constructor output for plot-type specific adapter state.</summary>
    /// <param name="SignalSubject">The signal subject.</param>
    /// <param name="ScatterSubject">The scatter subject.</param>
    /// <param name="DataLoggerSubject">The data logger subject.</param>
    /// <param name="StreamerSubject">The streamer subject.</param>
    /// <param name="Ui">The UI plottable.</param>
    private sealed record PlotAdapterInitialization(
        Signal<(string? Name, IList<double>? Value, IList<double> X, int Axis)>? SignalSubject,
        Signal<(string? Name, IList<double>? X, IList<double> Y, int Axis)>? ScatterSubject,
        Signal<(string? Name, IList<double>? Value, int Axis, int NPoints)>? DataLoggerSubject,
        Signal<(string? Name, IList<double>? Y, IList<double> X, int Axis)>? StreamerSubject,
        IPlottableUI? Ui);
}
