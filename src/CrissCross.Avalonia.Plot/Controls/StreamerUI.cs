// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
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
/// Provides a user interface component for streaming and visualizing real-time data on a plot, supporting dynamic
/// scaling and configurable display options.
/// </summary>
/// <remarks>This class is intended for use on cross-platform desktops and integrates with reactive data sources to
/// update plots in real time. It supports automatic and manual scaling, fixed or variable point display, and
/// customizable appearance through chart settings. Thread safety is managed internally for UI updates. Dispose of
/// instances when no longer needed to release resources associated with chart settings and subscriptions.</remarks>
[System.Diagnostics.DebuggerDisplay("StreamerUI: {Plot}")]
public partial class StreamerUI : RxObject, IPlottableUI
{
    /// <summary>The sample count that divides <c>_fs</c> to give the streamer period.</summary>
    private readonly uint _sampleCount = 1;

    /// <summary>The sampling frequency value, divided by the sample count to give the streamer period.</summary>
    private readonly int _fs = 1;

    /// <summary>The initial point capacity of the streamer line.</summary>
    private readonly int _numberPointsPlottedSaved;

    /// <summary>Stores the reusable buffer for incoming samples.</summary>
    private double[] _valueBuffer;

    /// <summary>The appearance and state of the series, such as its name, color and paused state.</summary>
    [Reactive]
    private ChartObjects _chartSettings = new();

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

    /// <summary>Initializes a new instance of the <see cref="StreamerUI"/> class. It uses the default streamer options.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, Y values, X values and Y axis index.</param>
    /// <param name="fs">The sampling frequency, in Hz, used for interpreting the data stream.</param>
    /// <param name="sampleCount">The number of samples to buffer for the streaming plot. Must be greater than
    /// 0.</param>
    /// <param name="plottedPointCount">The initial number of data points to display on the plot.</param>
    /// <param name="color">The color used for the plot line and chart appearance, as a hexadecimal color code.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0.</exception>
    /// <exception cref="OverflowException"><paramref name="plottedPointCount"/> is negative.</exception>
    public StreamerUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)> observable,
        int fs,
        uint sampleCount,
        int plottedPointCount,
        string color)
        : this(plot, observable, fs, sampleCount, plottedPointCount, color, new StreamerUIOptions())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="StreamerUI"/> class.
    /// It sets automatic scaling and keeps the other streamer options at their defaults.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, Y values, X values and Y axis index.</param>
    /// <param name="fs">The sampling frequency. The streamer period is this value divided by <paramref name="sampleCount"/>.</param>
    /// <param name="sampleCount">The sample count. It must be greater than 0.</param>
    /// <param name="plottedPointCount">The number of points the streamer line holds.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">A value indicating whether automatic scaling is enabled.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0.</exception>
    /// <exception cref="OverflowException"><paramref name="plottedPointCount"/> is negative.</exception>
    public StreamerUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)> observable,
        int fs,
        uint sampleCount,
        int plottedPointCount,
        string color,
        bool autoscale)
        : this(
            plot,
            observable,
            fs,
            sampleCount,
            plottedPointCount,
            color,
            new StreamerUIOptions { AutoScale = autoscale })
    {
    }

    /// <summary>Initializes a new instance of the <see cref="StreamerUI"/> class.
    /// It adds a data streamer line to the plot, feeds it from the stream and takes the series name from the first value.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, Y values, X values and Y axis index.</param>
    /// <param name="fs">The sampling frequency. The streamer period is this value divided by <paramref name="sampleCount"/>.</param>
    /// <param name="sampleCount">The sample count. It must be greater than 0.</param>
    /// <param name="plottedPointCount">The number of points the streamer line holds.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="options">The streamer configuration.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0.</exception>
    /// <exception cref="OverflowException"><paramref name="plottedPointCount"/> is negative.</exception>
    public StreamerUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)> observable,
        int fs,
        uint sampleCount,
        int plottedPointCount,
        string color,
        StreamerUIOptions options)
    {
        ThrowHelper.ThrowIfNull(options, nameof(options));

        ChartSettings = new("---", color);
        ManualScale = options.ManualScale;
        AutoScale = options.AutoScale;
        UseFixedNumberOfPoints = options.FixedPoints;

        ThrowHelper.ThrowIfZero(sampleCount, nameof(sampleCount), "sampleCount must be greater than 0");

        _sampleCount = sampleCount;
        _fs = fs;
        _numberPointsPlottedSaved = plottedPointCount;
        _valueBuffer = new double[plottedPointCount];

        Plot = plot;

        CreateStreamer(color);

        // Set name from first emission of the observable
        _ = observable
            .Take(1)
            .Where(static d => !string.IsNullOrEmpty(d.Name))
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(data => ChartSettings.ItemName = data.Name!)
            .DisposeWith(Disposables);

        UpdateStreamerFixedPoints(observable);
        ChartSettings.CreateCursorValues(Plot, color);
        ChartSettings.AppearanceSubsriptions(Plot, PlotLine!);
    }

    /// <summary>Gets or sets the Avalonia plot control used to display graphical data within the application.</summary>
    /// <remarks>Assign this property to embed or update the plot visualization in a Avalonia user interface. The
    /// property should be set before interacting with plot-specific features or rendering data.</remarks>
    public AvaPlot Plot { get; set; }

    /// <summary>Gets or sets the data streamer used to plot line data in the visualization.</summary>
    public DataStreamer? PlotLine { get; set; }

    /// <summary>Initializes a new data streamer line on the plot using the specified color.</summary>
    /// <param name="color">A string representing the color of the streamer line, specified in hexadecimal format (e.g.,
    /// "#FF0000" for red).</param>
    /// <remarks>The method configures the streamer line with default width and period settings, and scrolls
    /// the view to the left to display the most recent data points. The color parameter must be a valid hexadecimal
    /// color code; otherwise, an exception may be thrown by the color parsing logic.</remarks>
    public void CreateStreamer(string color)
    {
        PlotLine = Plot.Plot.Add.DataStreamer(_numberPointsPlottedSaved);
        var darray = new double[_numberPointsPlottedSaved];
        PlotLine.Data = new(darray);
        PlotLine.ViewScrollLeft();
        PlotLine.Period = (double)_fs / _sampleCount;
        PlotLine.LineStyle.Width = 1F;
        PlotLine.Color = Color.FromHex(color);
    }

    /// <summary>
    /// Subscribes to a stream and adds the newest Y values of each batch to the streamer, up to its capacity. The chart then refreshes.
    /// Batches are ignored while the series is paused. A streamer line must exist before values arrive.
    /// </summary>
    /// <param name="observable">The stream of series name, Y values, X values and Y axis index. Batches need a name and equal, non-empty lists.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void UpdateStreamerFixedPoints(
        IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)> observable) =>
        observable
            .ObserveOn(RxSchedulers.TaskpoolScheduler)
            .Where(static d =>
                !string.IsNullOrEmpty(d.Name)
                && d.Y is not null
                && d.X is not null
                && d.Y.Count > 0
                && d.X.Count > 0
                && d.Y.Count == d.X.Count)
            .Retry(int.MaxValue)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .SubscribeSynchronized(Plot.Plot, d =>
            {
                if (ChartSettings.IsPaused)
                {
                    return;
                }

                var sourceList = d.Y!;
                var count = Math.Min(sourceList.Count, PlotLine!.Data.Length);
                if (_valueBuffer.Length < count)
                {
                    _valueBuffer = new double[count];
                }

                // Copy to pre-allocated buffer to avoid allocations
                for (var i = 0; i < count; i++)
                {
                    _valueBuffer[i] = sourceList[sourceList.Count - count + i];
                }

                // For DataStreamer, we need to provide an IEnumerable<double>
                // Use ArraySegment which implements IEnumerable without allocation
                var segment = new ArraySegment<double>(_valueBuffer, 0, count);
                PlotLine!.AddRange(segment);
                PlotLine!.ManageAxisLimits = false;

                Plot.Refresh();
            })
            .DisposeWith(Disposables);

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><see langword="true"/> to also dispose the chart settings; otherwise, <see langword="false"/>.</param>
    protected override void Dispose(bool disposing)
    {
        if (!disposing)
        {
            base.Dispose(disposing);
            return;
        }

        ChartSettings.IsCheckedCmd?.Dispose();
        _chartSettings.Dispose();
        base.Dispose(disposing);
    }
}
