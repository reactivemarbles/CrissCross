// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CrissCross.Plot.Plottables;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

using Color = CrissCross.Plot.Color;
using Colors = CrissCross.Plot.Colors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>
/// Provides a user interface component for streaming and visualizing real-time data on a plot, with configurable
/// display options.
/// </summary>
/// <remarks>This class is intended for use on cross-platform desktops and integrates with reactive data sources to
/// update plots in real time. It shows a fixed number of points, stores scaling flags, and offers
/// customizable appearance through chart settings. Incoming data is applied to the plot on the main thread. Dispose of
/// instances when no longer needed to release resources associated with chart settings and subscriptions.</remarks>
[System.Diagnostics.DebuggerDisplay("StreamerUI: {Plot}")]
public partial class StreamerUI : RxObject, IPlottableUI
{
    /// <summary>The sample count given to the constructor. It divides the sampling frequency to set the streamer period.</summary>
    private readonly uint _sampleCount = 1;

    /// <summary>The sampling frequency given to the constructor.</summary>
    private readonly int _fs = 1;

    /// <summary>The number of points that the data streamer holds.</summary>
    private readonly int _numberPointsPlottedSaved;

    /// <summary>Stores the reusable buffer for incoming samples.</summary>
    private double[] _valueBuffer;

    /// <summary>The appearance settings of the stream, such as name, color, line width and paused state.</summary>
    [Reactive]
    private ChartObjects _chartSettings = new();

    /// <summary>Whether automatic scaling is enabled. This class stores the flag but does not scale the plot itself.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>Whether manual scaling is enabled. This class stores the flag but does not scale the plot itself.</summary>
    [Reactive]
    private bool _manualScale;

    /// <summary>A mode number for the caller to use. This class does not read it.</summary>
    [Reactive]
    private int _mode;

    /// <summary>The number of points to plot. This class does not read it, because the constructor fixes the streamer size.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Whether to show a fixed number of points. The constructor sets it from the options, but this class does not read it.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>Initializes a new instance of the <see cref="StreamerUI"/> class with the default options.</summary>
    /// <param name="plot">The plot that receives the data streamer.</param>
    /// <param name="observable">The data source. <c>Value</c> holds the values to plot. <c>DateTime</c> must be the same length but is not plotted.</param>
    /// <param name="fs">The sampling frequency, in Hz, used for interpreting the data stream.</param>
    /// <param name="sampleCount">The number that divides <paramref name="fs"/> to give the horizontal spacing of the points. Must be greater than
    /// 0.</param>
    /// <param name="plottedPointCount">The number of data points that the plot holds and displays.</param>
    /// <param name="color">The line color as a hexadecimal code, such as "#FF0000".</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0.</exception>
    public StreamerUI(
        MauiPlot plot,
        IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)> observable,
        int fs,
        uint sampleCount,
        int plottedPointCount,
        string color)
        : this(plot, observable, fs, sampleCount, plottedPointCount, color, new StreamerUIOptions())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="StreamerUI"/> class with a chosen automatic scaling flag.</summary>
    /// <param name="plot">The plot that receives the data streamer.</param>
    /// <param name="observable">The data source. <c>Value</c> holds the values to plot. <c>DateTime</c> must be the same length but is not plotted.</param>
    /// <param name="fs">The sampling frequency, in Hz.</param>
    /// <param name="sampleCount">The number that divides <paramref name="fs"/> to give the point spacing. Must be greater than 0.</param>
    /// <param name="plottedPointCount">The number of data points that the plot holds and displays.</param>
    /// <param name="color">The line color as a hexadecimal code, such as "#FF0000".</param>
    /// <param name="autoscale">A value indicating whether automatic scaling is enabled.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0.</exception>
    public StreamerUI(
        MauiPlot plot,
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
    /// It adds a data streamer, subscribes to the data and adds hidden cursor elements.</summary>
    /// <param name="plot">The plot that receives the data streamer.</param>
    /// <param name="observable">The data source. <c>Value</c> holds the values to plot. <c>DateTime</c> must be the same length but is not plotted.</param>
    /// <param name="fs">The sampling frequency, in Hz.</param>
    /// <param name="sampleCount">The number that divides <paramref name="fs"/> to give the point spacing. Must be greater than 0.</param>
    /// <param name="plottedPointCount">The number of data points that the plot holds and displays.</param>
    /// <param name="color">The line color as a hexadecimal code, such as "#FF0000".</param>
    /// <param name="options">The scaling flags and the fixed point flag.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0.</exception>
    public StreamerUI(
        MauiPlot plot,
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

    /// <summary>Gets or sets the MAUI plot control used to display graphical data within the application.</summary>
    /// <remarks>Assign this property to embed or update the plot visualization in a MAUI user interface. The
    /// property should be set before interacting with plot-specific features or rendering data.</remarks>
    public MauiPlot Plot { get; set; }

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

    /// <summary>Subscribes to data and adds the newest values of each batch to the data streamer, up to its size.
    /// Batches that arrive while the chart settings are paused are dropped.</summary>
    /// <param name="observable">
    /// The data source. <c>Y</c> holds the values to plot. Items need a name and non-empty <c>Y</c> and <c>X</c> lists of equal length.
    /// </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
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

    /// <summary>Releases the chart settings and the subscriptions.</summary>
    /// <param name="disposing"><c>true</c> to release managed resources; otherwise, <c>false</c>.</param>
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
