// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>
/// Plots a stream of signal data, such as values over time, in a Windows user interface.
/// It marks the data point nearest to the mouse. It performs well with long histories.
/// </summary>
/// <remarks>SignalUI uses CrissCross.Plot and ReactiveUI.Primitives to show data streams in WPF applications.
/// It manages the plot appearance, buffers the data, and moves the crosshair and marker with the mouse.
/// It stores automatic and manual scaling settings, and can limit the number of points shown to improve performance.
/// Data is added on the main user interface thread. SignalUI runs only on Windows.</remarks>
[System.Diagnostics.DebuggerDisplay("SignalUI: {Plot}")]
[SupportedOSPlatform("windows")]
public partial class SignalUI : RxObject, IPlottableUI
{
    /// <summary>The initial number of signal points shown in the viewport.</summary>
    private const int InitialViewPointCount = 100;

    /// <summary>The X values added since the last clear, used to skip repeated X values.</summary>
    private readonly HashSet<double> _timeSet = [];

    /// <summary>The Y values of the new points in the current batch.</summary>
    private readonly List<double> _uniqueDataBuffer = [];

    /// <summary>The X values of the new points in the current batch.</summary>
    private readonly List<double> _uniqueTimeBuffer = [];

    /// <summary>The render lock of the plot.</summary>
    private readonly object _plotSync;

    /// <summary>The appearance and state settings of the series.</summary>
    [Reactive]
    private ChartObjects _chartSettings;

    /// <summary>Whether automatic scaling is enabled. This class stores the value but does not scale the plot.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>Whether manual scaling is enabled. This class stores the value but does not scale the plot.</summary>
    [Reactive]
    private bool _manualScale;

    /// <summary>The mode number of the series. This class does not read it.</summary>
    [Reactive]
    private int _mode;

    /// <summary>The most points to keep when <c>UseFixedNumberOfPoints</c> is true.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Whether to keep only the newest points, up to the number in <c>NumberPointsPlotted</c>.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>Whether incoming X values are date and time ticks. If so, they are converted to OLE Automation dates before plotting.</summary>
    [Reactive]
    private bool _ticks;

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class. It uses the default options.</summary>
    /// <param name="plot">The plot control that shows the signal.</param>
    /// <param name="observable">The data stream. Each item adds points. The first item also sets the series name.</param>
    /// <param name="coordinatesObs">The stream of mouse positions in plot coordinates.</param>
    /// <param name="color">The signal color as a hexadecimal string, such as "#FF0000".</param>
    public SignalUI(
        WpfPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        IObservable<Coordinates> coordinatesObs,
        string color)
        : this(plot, observable, coordinatesObs, color, new SignalUIOptions())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class. You choose the automatic scaling setting.</summary>
    /// <param name="plot">The plot control that shows the signal.</param>
    /// <param name="observable">The data stream. Each item adds points. The first item also sets the series name.</param>
    /// <param name="coordinatesObs">The stream of mouse positions in plot coordinates.</param>
    /// <param name="color">The signal color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    public SignalUI(
        WpfPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        IObservable<Coordinates> coordinatesObs,
        string color,
        bool autoscale)
        : this(plot, observable, coordinatesObs, color, new SignalUIOptions { AutoScale = autoscale })
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class. You choose both scaling settings.</summary>
    /// <param name="plot">The plot control that shows the signal.</param>
    /// <param name="observable">The data stream. Each item adds points. The first item also sets the series name.</param>
    /// <param name="coordinatesObs">The stream of mouse positions in plot coordinates.</param>
    /// <param name="color">The signal color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <param name="manualscale"><c>true</c> to enable manual scaling; otherwise, <c>false</c>.</param>
    public SignalUI(
        WpfPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        IObservable<Coordinates> coordinatesObs,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, observable, coordinatesObs, color, CreateOptions(autoscale, manualscale))
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class. You choose the scaling settings and can supply a fixed point count switch.</summary>
    /// <param name="plot">The plot control that shows the signal.</param>
    /// <param name="observable">The data stream. Each item adds points. The first item also sets the series name.</param>
    /// <param name="coordinatesObs">The stream of mouse positions in plot coordinates.</param>
    /// <param name="color">The signal color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <param name="manualscale"><c>true</c> to enable manual scaling; otherwise, <c>false</c>.</param>
    /// <param name="fixedPoints">A stream that turns the fixed point count on or off, or null for none.</param>
    public SignalUI(
        WpfPlot plot,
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
    /// It reads the settings from a set of options. It adds the signal to the plot, subscribes to the data and starts mouse tracking.</summary>
    /// <param name="plot">The plot control that shows the signal.</param>
    /// <param name="observable">The data stream. Each item adds points. The first item also sets the series name.</param>
    /// <param name="coordinatesObs">The stream of mouse positions in plot coordinates.</param>
    /// <param name="color">The signal color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="options">The scaling, tick format and point count settings.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    public SignalUI(
        WpfPlot plot,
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

    /// <summary>Gets or sets the WPF plot control that shows the signal.</summary>
    /// <remarks>Setting a new value replaces the stored plot control. It does not move an existing signal to the new control.</remarks>
    public WpfPlot Plot { get; set; }

    /// <summary>Gets or sets the data logger that holds and draws the signal points, or null if none has been created.</summary>
    public DataLogger? PlotLine { get; set; }

    /// <summary>Gets or sets the subscription to mouse position updates.</summary>
    /// <remarks>Dispose the subscription to stop mouse tracking and release its resources. The value may be null if there is no subscription.</remarks>
    public IDisposable? MouseCoordinatesObs { get; set; }

    /// <summary>Removes all points and forgets the recorded X values, so the same X values can be added again. It does not refresh the plot.</summary>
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

    /// <summary>Adds a new data logger to the plot and stores it in <see cref="PlotLine"/>. The line is 1 wide, and the view slides to show a width of 100.</summary>
    /// <param name="color">The line color as a hexadecimal string, such as "#FF0000".</param>
    public void CreateDataLogger(string color)
    {
        PlotLine = Plot.Plot.Add.DataLogger();
        PlotLine.ViewSlide();
        PlotLine.ManageAxisLimits = false;
        PlotLine.LineStyle.Width = 1;
        PlotLine.Color = Color.FromHex(color);
        PlotLine.ViewSlide(InitialViewPointCount);
    }

    /// <summary>Subscribes to a data stream and adds its points to the signal.</summary>
    /// <param name="observable">The data stream. Value holds the Y values and DateTime holds the X values.
    /// Items with an empty name, a null or empty list or different list sizes are ignored.</param>
    /// <remarks>Points with an X value that was added before are skipped. The new points in each batch are sorted by X value.
    /// Batches that arrive while the chart settings are paused are discarded. The stream is subscribed to again after an error.</remarks>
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

    /// <summary>Releases unmanaged resources and, optionally, the chart settings, mouse subscription and buffers.</summary>
    /// <param name="disposing"><c>true</c> to release managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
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

    /// <summary>Creates signal options from the two scaling settings.</summary>
    /// <param name="autoScale">A value indicating whether automatic scaling is enabled.</param>
    /// <param name="manualScale">A value indicating whether manual scaling is enabled.</param>
    /// <returns>The signal configuration.</returns>
    private static SignalUIOptions CreateOptions(
        bool autoScale,
        bool manualScale) => new() { AutoScale = autoScale, ManualScale = manualScale };

    /// <summary>Creates signal options from the scaling settings and the fixed point count stream.</summary>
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
