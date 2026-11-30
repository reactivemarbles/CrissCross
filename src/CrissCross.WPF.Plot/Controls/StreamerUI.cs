// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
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

/// <summary>Streams live data to a plot that holds a fixed number of points. New values push the oldest values out of view.</summary>
/// <remarks>This class runs only on Windows. It reads from an observable data stream and updates the plot on the main user interface thread.
/// It stores automatic scaling, manual scaling and fixed point settings. You can change the appearance through the chart settings.
/// Dispose of the object when you no longer need it, to release the chart settings and subscriptions.</remarks>
[System.Diagnostics.DebuggerDisplay("StreamerUI: {Plot}")]
[SupportedOSPlatform("windows")]
public partial class StreamerUI : RxObject, IPlottableUI
{
    /// <summary>The sample count, which divides the sampling frequency to give the point period.</summary>
    private readonly uint _sampleCount = 1;

    /// <summary>The sampling frequency used to calculate the point period.</summary>
    private readonly int _fs = 1;

    /// <summary>The number of points the streamer holds, as given to the constructor.</summary>
    private readonly int _numberPointsPlottedSaved;

    /// <summary>Stores the reusable buffer for incoming samples.</summary>
    private double[] _valueBuffer;

    /// <summary>The appearance and state settings of the series.</summary>
    [Reactive]
    private ChartObjects _chartSettings = new();

    /// <summary>Whether automatic scaling is enabled. This class stores the value but does not scale the plot.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>Whether manual scaling is enabled. This class stores the value but does not scale the plot.</summary>
    [Reactive]
    private bool _manualScale;

    /// <summary>The mode number of the series. This class does not read it.</summary>
    [Reactive]
    private int _mode;

    /// <summary>The number of points to show. This class does not read it; the constructor value sets the streamer size.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Whether a fixed number of points is requested. This class stores the value but does not read it.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>Initializes a new instance of the <see cref="StreamerUI"/> class. It uses the default options.</summary>
    /// <param name="plot">The plot control that shows the stream.</param>
    /// <param name="observable">The data stream. The Value list supplies the values to plot, and the first item sets the series name.</param>
    /// <param name="fs">The sampling frequency, in Hz, used for interpreting the data stream.</param>
    /// <param name="sampleCount">The sample count. The point period is <paramref name="fs"/> divided by this value. It must be greater than 0.</param>
    /// <param name="plottedPointCount">The number of data points that the plot holds and shows.</param>
    /// <param name="color">The color of the line and chart items, as a hexadecimal string such as "#FF0000".</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0.</exception>
    public StreamerUI(
        WpfPlot plot,
        IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)> observable,
        int fs,
        uint sampleCount,
        int plottedPointCount,
        string color)
        : this(plot, observable, fs, sampleCount, plottedPointCount, color, new StreamerUIOptions())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="StreamerUI"/> class. You choose the automatic scaling setting.</summary>
    /// <param name="plot">The plot control that shows the stream.</param>
    /// <param name="observable">The data stream. The Value list supplies the values to plot, and the first item sets the series name.</param>
    /// <param name="fs">The sampling frequency, in Hz.</param>
    /// <param name="sampleCount">The sample count. The point period is <paramref name="fs"/> divided by this value. It must be greater than 0.</param>
    /// <param name="plottedPointCount">The number of data points that the plot holds and shows.</param>
    /// <param name="color">The plot color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale">A value indicating whether automatic scaling is enabled.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0.</exception>
    public StreamerUI(
        WpfPlot plot,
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
    /// It reads the settings from a set of options. It adds the streamer to the plot and subscribes to the data.</summary>
    /// <param name="plot">The plot control that shows the stream.</param>
    /// <param name="observable">The data stream. The Value list supplies the values to plot, and the first item sets the series name.</param>
    /// <param name="fs">The sampling frequency, in Hz.</param>
    /// <param name="sampleCount">The sample count. The point period is <paramref name="fs"/> divided by this value. It must be greater than 0.</param>
    /// <param name="plottedPointCount">The number of data points that the plot holds and shows.</param>
    /// <param name="color">The plot color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="options">The scaling and fixed point settings.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0.</exception>
    public StreamerUI(
        WpfPlot plot,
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

    /// <summary>Gets or sets the WPF plot control that shows the stream.</summary>
    /// <remarks>Set this property before you use plot features or draw data.
    /// Setting a new value does not move an existing line to the new control.</remarks>
    public WpfPlot Plot { get; set; }

    /// <summary>Gets or sets the data streamer that holds and draws the points, or null if none has been created.</summary>
    public DataStreamer? PlotLine { get; set; }

    /// <summary>Adds a new data streamer line to the plot in the given color, and stores it in <see cref="PlotLine"/>.</summary>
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

    /// <summary>Subscribes to a data stream and adds its Y values to the streamer.</summary>
    /// <param name="observable">The data stream. Items with an empty name, a null or empty list or different list sizes are ignored.</param>
    /// <remarks>If a batch is larger than the streamer, only its newest values are added. The X values are checked but not plotted.
    /// Batches that arrive while the chart settings are paused are discarded. The stream is subscribed to again after an error.</remarks>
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

    /// <summary>Releases unmanaged resources and, optionally, the chart settings and subscriptions.</summary>
    /// <param name="disposing"><c>true</c> to release managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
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
