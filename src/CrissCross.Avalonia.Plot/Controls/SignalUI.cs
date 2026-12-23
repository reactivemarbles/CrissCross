// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>
/// Provides an Avalonia UI component for plotting and streaming time-series signal data, supporting real-time updates,
/// autoscaling, and interactive features. Nice for historical data (performance).
/// </summary>
/// <remarks>SignalUI integrates with CrissCross.Plot and ReactiveUI.Primitives to visualize data streams in Avalonia applications.
/// It
/// manages plot appearance, data buffering, and user interaction such as crosshair and marker updates based on mouse
/// coordinates. The class supports both automatic and manual scaling, and can limit the number of displayed points for
/// performance. Thread safety is maintained for UI updates via scheduler usage. SignalUI is intended for use on Avalonia desktops
/// platforms.</remarks>
[System.Diagnostics.DebuggerDisplay("SignalUI: {Plot}")]
public partial class SignalUI : RxObject, IPlottableUI
{
    /// <summary>The initial number of signal points shown in the viewport.</summary>
    private const int InitialViewPointCount = 100;

    /// <summary>The X values already added to the plot, used to skip repeats.</summary>
    private readonly HashSet<double> _timeSet = [];

    /// <summary>A working buffer for the Y values of the new points in a batch.</summary>
    private readonly List<double> _uniqueDataBuffer = [];

    /// <summary>A working buffer for the X values of the new points in a batch.</summary>
    private readonly List<double> _uniqueTimeBuffer = [];

    /// <summary>The render lock of the plot.</summary>
    private readonly object _plotSync;

    /// <summary>The appearance and state of the series, such as its name, color and paused state.</summary>
    [Reactive]
    private ChartObjects _chartSettings;

    /// <summary>Whether automatic scaling is enabled.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>Whether manual scaling is enabled.</summary>
    [Reactive]
    private bool _manualScale;

    /// <summary>The numeric display mode of the element.</summary>
    [Reactive]
    private int _mode;

    /// <summary>The number of points to show when the point count is fixed.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Whether only a fixed number of points is shown.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>Whether incoming X values are date and time ticks. A tick is 100 nanoseconds.</summary>
    [Reactive]
    private bool _ticks;

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class. It uses the default signal options.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, Y values (in <c>X</c>), X values (in <c>Y</c>) and Y axis index.</param>
    /// <param name="coordinatesObs">The pointer coordinates used to move the crosshair and marker to the nearest point.</param>
    /// <param name="color">The hexadecimal color code of the series, such as <c>#FF0000</c>.</param>
    public SignalUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        IObservable<Coordinates> coordinatesObs,
        string color)
        : this(plot, observable, coordinatesObs, color, new SignalUIOptions())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class.
    /// It sets automatic scaling and keeps the other signal options at their defaults.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, Y values (in <c>X</c>), X values (in <c>Y</c>) and Y axis index.</param>
    /// <param name="coordinatesObs">The pointer coordinates used to move the crosshair and marker to the nearest point.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">A value indicating whether automatic scaling is enabled.</param>
    public SignalUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        IObservable<Coordinates> coordinatesObs,
        string color,
        bool autoscale)
        : this(plot, observable, coordinatesObs, color, new SignalUIOptions { AutoScale = autoscale })
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class.
    /// It sets both scaling flags and keeps the other signal options at their defaults.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, Y values (in <c>X</c>), X values (in <c>Y</c>) and Y axis index.</param>
    /// <param name="coordinatesObs">The pointer coordinates used to move the crosshair and marker to the nearest point.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">A value indicating whether automatic scaling is enabled.</param>
    /// <param name="manualscale">A value indicating whether manual scaling is enabled.</param>
    public SignalUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        IObservable<Coordinates> coordinatesObs,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, observable, coordinatesObs, color, CreateOptions(autoscale, manualscale))
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class.
    /// It sets the scaling flags and can follow a stream that switches fixed-point display on and off.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, Y values (in <c>X</c>), X values (in <c>Y</c>) and Y axis index.</param>
    /// <param name="coordinatesObs">The pointer coordinates used to move the crosshair and marker to the nearest point.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">A value indicating whether automatic scaling is enabled.</param>
    /// <param name="manualscale">A value indicating whether manual scaling is enabled.</param>
    /// <param name="fixedPoints">The optional stream controlling fixed-point display mode.</param>
    public SignalUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        IObservable<Coordinates> coordinatesObs,
        string color,
        bool autoscale,
        bool manualscale,
        IObservable<bool>? fixedPoints)
        : this(plot, observable, coordinatesObs, color, CreateOptions(autoscale, manualscale, fixedPoints))
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class.
    /// It adds a data logger line to the plot, appends each stream batch and takes the series name from the first value.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, Y values (in <c>X</c>), X values (in <c>Y</c>) and Y axis index.</param>
    /// <param name="coordinatesObs">The pointer coordinates used to move the crosshair and marker to the nearest point.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="options">The signal configuration.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/>.</exception>
    public SignalUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        IObservable<Coordinates> coordinatesObs,
        string color,
        SignalUIOptions options)
    {
        ArgumentExceptionHelper.ThrowIfNull(options);

        ChartSettings = new("---", color);
        ManualScale = options.ManualScale;
        AutoScale = options.AutoScale;
        options.FixedPoints?.ObserveOn(RxSchedulers.MainThreadScheduler).Subscribe(x => UseFixedNumberOfPoints = x).DisposeWith(Disposables);
        options.NumberPointsPlotted?.ObserveOn(RxSchedulers.MainThreadScheduler).Subscribe(x => NumberPointsPlotted = x).DisposeWith(Disposables);

        _ticks = options.Ticks;
        Plot = plot;
        _plotSync = plot.Plot.Sync;
        CreateDataLogger(color);

        // Set name from first emission of the observable
        _ = observable
            .Take(1)
            .Where(static d => !string.IsNullOrEmpty(d.Name))
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(data => ChartSettings.ItemName = data.Name!)
            .DisposeWith(Disposables);

        UpdateSignal(observable);
        ChartSettings.CreateCursorValues(Plot, color);
        ChartSettings.AppearanceSubsriptions(Plot, PlotLine!);

        MouseCoordinatesObs = coordinatesObs
            .Retry(int.MaxValue)
            .SubscribeSynchronized(Plot.Plot, x =>
            {
                var coordinates = PlotLine?.Data?.Coordinates;
                if (coordinates is null || coordinates.Count == 0)
                {
                    return;
                }

                // Find closest coordinate using binary search-like approach for better performance
                var closestCoordinate = FindClosestCoordinate(coordinates, x.X);

                ChartSettings.Crosshair!.Position = closestCoordinate;
                ChartSettings.Marker!.Position = closestCoordinate;
                ChartSettings.MarkerText!.Location = closestCoordinate;
                ChartSettings.MarkerText!.LabelText = _ticks
                    ? $"{closestCoordinate.Y:0.##}\n{AxisDates.ToText(closestCoordinate.X, "G")}"
                    : $"{closestCoordinate.Y:0.##}\n{closestCoordinate.X:0.##}";

                Plot?.Refresh();
            })
            .DisposeWith(Disposables);
    }

    /// <summary>Gets or sets the AvaPlot control used for rendering interactive plots within the application.</summary>
    /// <remarks>Assigning a new AvaPlot instance replaces the current plot displayed. This property is
    /// typically used to embed or update plot visuals in Avalonia-based user interfaces.</remarks>
    public AvaPlot Plot { get; set; }

    /// <summary>Gets or sets the data logger used for plotting line data.</summary>
    public DataLogger? PlotLine { get; set; }

    /// <summary>Gets or sets an observable subscription for mouse coordinate updates.</summary>
    /// <remarks>Dispose the returned object to unsubscribe from mouse coordinate notifications and release
    /// resources. The property may be null if no subscription is active.</remarks>
    public IDisposable? MouseCoordinatesObs { get; set; }

    /// <summary>Removes all plotted points and forgets the X values seen so far. The chart is not refreshed.</summary>
    public void ClearData()
    {
        lock (_plotSync)
        {
            PlotLine!.Data.Coordinates.Clear();
            _timeSet.Clear();
            _uniqueDataBuffer.Clear();
            _uniqueTimeBuffer.Clear();
        }
    }

    /// <summary>Adds a new data logger line to the plot and stores it in <see cref="PlotLine"/>. The view slides and starts 100 units wide.</summary>
    /// <param name="color">The hexadecimal color code of the line.</param>
    public void CreateDataLogger(string color)
    {
        PlotLine = Plot.Plot.Add.DataLogger();
        PlotLine.ViewSlide();
        PlotLine.ManageAxisLimits = false;
        PlotLine.LineStyle.Width = 1;
        PlotLine.Color = Color.FromHex(color);
        PlotLine.ViewSlide(InitialViewPointCount);
    }

    /// <summary>
    /// Subscribes to a stream and appends its points in X order. Points with an X value seen before are skipped.
    /// Batches are ignored while the series is paused. When the point count is fixed, the oldest points are removed.
    /// </summary>
    /// <param name="observable">
    /// The stream of series name, Y values, X values and Y axis index. Batches need a name and equal, non-empty lists.
    /// When ticks are enabled, the X values are date and time ticks.
    /// </param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void UpdateSignal(
        IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)> observable) =>
        observable
            .ObserveOn(RxSchedulers.TaskpoolScheduler)
            .Where(static d =>
                !string.IsNullOrEmpty(d.Name)
                && d.Value is not null
                && d.DateTime is not null
                && d.Value.Count > 0
                && d.DateTime.Count > 0
                && d.Value.Count == d.DateTime.Count)
            .Select(data => (Value: data.Value!, Time: CreateTimeValues(data.DateTime)))
            .Retry(int.MaxValue)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .SubscribeSynchronized(Plot.Plot, data => AppendSignalData(data.Value, data.Time))
            .DisposeWith(Disposables);

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><see langword="true"/> to also dispose the chart settings and pointer subscription; otherwise, <see langword="false"/>.</param>
    protected override void Dispose(bool disposing)
    {
        if (!disposing)
        {
            base.Dispose(disposing);
            return;
        }

        ChartSettings.Dispose();
        MouseCoordinatesObs?.Dispose();
        _timeSet.Clear();
        _uniqueDataBuffer.Clear();
        _uniqueTimeBuffer.Clear();
        base.Dispose(disposing);
    }

    /// <summary>Creates configuration from the legacy scalar constructor arguments.</summary>
    /// <param name="autoScale">A value indicating whether automatic scaling is enabled.</param>
    /// <param name="manualScale">A value indicating whether manual scaling is enabled.</param>
    /// <returns>The signal configuration.</returns>
    private static SignalUIOptions CreateOptions(
        bool autoScale,
        bool manualScale) => new() { AutoScale = autoScale, ManualScale = manualScale };

    /// <summary>Creates configuration from the legacy scalar constructor arguments.</summary>
    /// <param name="autoScale">A value indicating whether automatic scaling is enabled.</param>
    /// <param name="manualScale">A value indicating whether manual scaling is enabled.</param>
    /// <param name="fixedPoints">The optional stream controlling fixed-point display mode.</param>
    /// <returns>The signal configuration.</returns>
    private static SignalUIOptions CreateOptions(
        bool autoScale,
        bool manualScale,
        IObservable<bool>? fixedPoints) =>
        new() { AutoScale = autoScale, ManualScale = manualScale, FixedPoints = fixedPoints };

    /// <summary>Finds the coordinate whose X value is closest to a target.</summary>
    /// <param name="coordinates">The collection of coordinates to search. Must contain at least one element.</param>
    /// <param name="targetX">The target X value to compare against each coordinate's X value.</param>
    /// <returns>The coordinate whose X value is nearest to the specified target X value.</returns>
    /// <remarks>If multiple coordinates are equally close to the target X value, the first such coordinate in
    /// the collection is returned. The method does not perform any validation on the input collection; callers should
    /// ensure it is not empty.</remarks>
    private static Coordinates FindClosestCoordinate(List<Coordinates> coordinates, double targetX)
    {
        var closest = coordinates[0];
        var minDistance = Math.Abs(closest.X - targetX);

        for (var i = 1; i < coordinates.Count; i++)
        {
            var distance = Math.Abs(coordinates[i].X - targetX);
            if (!(distance < minDistance))
            {
                continue;
            }

            minDistance = distance;
            closest = coordinates[i];
        }

        return closest;
    }

    /// <summary>Converts source X values to the representation used by the plot.</summary>
    /// <param name="source">The source X values.</param>
    /// <returns>The converted X values.</returns>
    private double[] CreateTimeValues(IList<double> source)
    {
        var result = new double[source.Count];
        for (var i = 0; i < source.Count; i++)
        {
            result[i] = _ticks
                ? ClockTicks.ToAxisPosition(source[i])
                : source[i];
        }

        return result;
    }

    /// <summary>Adds a validated signal batch to the plot.</summary>
    /// <param name="values">The Y values.</param>
    /// <param name="timeValues">The converted X values.</param>
    private void AppendSignalData(IList<double> values, double[] timeValues)
    {
        if (ChartSettings.IsPaused)
        {
            return;
        }

        _uniqueDataBuffer.Clear();
        _uniqueTimeBuffer.Clear();

        for (var i = 0; i < timeValues.Length; i++)
        {
            var timeValue = timeValues[i];
            if (double.IsNaN(timeValue) || !_timeSet.Add(timeValue))
            {
                continue;
            }

            _uniqueTimeBuffer.Add(timeValue);
            _uniqueDataBuffer.Add(values[i]);
        }

        if (_uniqueTimeBuffer.Count == 0)
        {
            return;
        }

        SortBuffersByTime();

        PlotLine!.Add([.. _uniqueTimeBuffer], [.. _uniqueDataBuffer]);
        TrimDisplayedPoints();
        PlotLine.ManageAxisLimits = false;

        Plot.Refresh();
    }

    /// <summary>Trims plotted coordinates when fixed-point display mode is active.</summary>
    private void TrimDisplayedPoints()
    {
        if (!UseFixedNumberOfPoints || PlotLine!.Data.Coordinates.Count <= NumberPointsPlotted)
        {
            return;
        }

        PlotLine.Data.Coordinates.RemoveRange(0, PlotLine.Data.Coordinates.Count - NumberPointsPlotted);
    }

    /// <summary>Sorts the internal time and data buffers in ascending order of time values.</summary>
    /// <remarks>This method ensures that the time and corresponding data buffers remain synchronized and
    /// ordered by time. It is intended for use with small datasets and assumes that the buffers are typically already
    /// sorted. Calling this method is necessary before performing operations that require the buffers to be in
    /// chronological order.</remarks>
    private void SortBuffersByTime()
    {
        // Simple insertion sort for small datasets, usually data comes pre-sorted
        for (var i = 1; i < _uniqueTimeBuffer.Count; i++)
        {
            var keyTime = _uniqueTimeBuffer[i];
            var keyData = _uniqueDataBuffer[i];
            var j = i - 1;

            while (j >= 0 && _uniqueTimeBuffer[j] > keyTime)
            {
                _uniqueTimeBuffer[j + 1] = _uniqueTimeBuffer[j];
                _uniqueDataBuffer[j + 1] = _uniqueDataBuffer[j];
                j--;
            }

            _uniqueTimeBuffer[j + 1] = keyTime;
            _uniqueDataBuffer[j + 1] = keyData;
        }
    }
}
