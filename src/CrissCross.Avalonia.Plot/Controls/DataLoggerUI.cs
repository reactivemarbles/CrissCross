// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;
using Color = CrissCross.Plot.Color;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>
/// Provides a user interface component for visualizing and interacting with data streams using a plot, supporting
/// real-time updates and scaling options. Nice for continuous live data.
/// </summary>
/// <remarks>This class is intended for use on cross-platform desktops and integrates with reactive observables to
/// display streaming data. It supports automatic and manual scaling of the plot, and can be configured to display a
/// fixed number of data points. The UI is designed to work with CrissCross.Plot's AvaPlot and DataLogger for efficient data
/// visualization. Thread safety is managed internally for observable subscriptions and UI updates. Dispose of instances
/// to release resources when no longer needed.</remarks>
[System.Diagnostics.DebuggerDisplay("DataLoggerUI: {Plot}")]
public partial class DataLoggerUI : RxObject, IPlottableUI
{
    /// <summary>The maximum number of points retained by the data logger.</summary>
    private const int MaximumLoggedPointCount = 100_000_000;

    /// <summary>A reusable buffer that holds incoming values before they are added to the logger.</summary>
    private double[]? _valueBuffer;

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

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It takes the series name from the first stream value. This overload does not add the stream values to the plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream that supplies the series name, X values, Y values and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series, such as <c>#FF0000</c>.</param>
    public DataLoggerUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color)
        : this(plot, observable, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It takes the series name from the first stream value. This overload does not add the stream values to the plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream that supplies the series name, X values, Y values and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    public DataLoggerUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color,
        bool autoscale)
        : this(plot, observable, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It takes the series name from the first stream value. This overload does not add the stream values to the plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream that supplies the series name, X values, Y values and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    public DataLoggerUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, observable, color, autoscale, manualscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It takes the series name from the first stream value. This overload does not add the stream values to the plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream that supplies the series name, X values, Y values and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    /// <param name="points">A flag for showing points. This constructor does not use it.</param>
    public DataLoggerUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color,
        bool autoscale,
        bool manualscale,
        bool points)
    {
        ChartSettings = new("---", color);
        ManualScale = manualscale;
        AutoScale = autoscale;

        Plot = plot;
        CreateDataLogger(color);

        // Set name from first emission of the observable
        _ = observable
            .Take(1)
            .Where(static d => !string.IsNullOrEmpty(d.Name))
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(data => ChartSettings.ItemName = data.Name!)
            .DisposeWith(Disposables);

        ChartSettings.AppearanceSubsriptions(Plot, PlotLine!);
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class. It adds each batch of stream values to a data logger plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, values (in <c>X</c>), Y axis index and the maximum number of points to keep.</param>
    /// <param name="color">The hexadecimal color code of the series, such as <c>#FF0000</c>.</param>
    public DataLoggerUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? X, int Axis, int NPoints)> observable,
        string color)
        : this(plot, observable, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class. It adds each batch of stream values to a data logger plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, values (in <c>X</c>), Y axis index and the maximum number of points to keep.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    public DataLoggerUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? X, int Axis, int NPoints)> observable,
        string color,
        bool autoscale)
        : this(plot, observable, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class. It adds each batch of stream values to a data logger plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, values (in <c>X</c>), Y axis index and the maximum number of points to keep.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    public DataLoggerUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? X, int Axis, int NPoints)> observable,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, observable, color, autoscale, manualscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It adds each batch of stream values to a data logger plot and takes the series name from the first value.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, values (in <c>X</c>), Y axis index and the maximum number of points to keep.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    /// <param name="points">A flag for showing points. This constructor does not use it.</param>
    public DataLoggerUI(
        AvaPlot plot,
        IObservable<(string? Name, IList<double>? X, int Axis, int NPoints)> observable,
        string color,
        bool autoscale,
        bool manualscale,
        bool points)
    {
        ChartSettings = new("---", color);
        ManualScale = manualscale;
        AutoScale = autoscale;

        Plot = plot;
        CreateDataLogger(color);

        // Set name from first emission of the observable
        _ = observable
            .Take(1)
            .Where(static d => !string.IsNullOrEmpty(d.Name))
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(data => ChartSettings.ItemName = data.Name!)
            .DisposeWith(Disposables);

        UpdateDataLogger(observable);
        ChartSettings.AppearanceSubsriptions(Plot, PlotLine!);
    }

    /// <summary>Gets or sets the Avalonia plot control used to display graphical data within the application.</summary>
    public AvaPlot Plot { get; set; }

    /// <summary>Gets or sets the data logger used for recording plot line information.</summary>
    public DataLogger? PlotLine { get; set; }

    /// <summary>Adds a new sliding-view data logger to the plot and stores it in <see cref="PlotLine"/>. Any earlier logger stays on the plot.</summary>
    /// <param name="color">The hexadecimal color code of the line.</param>
    public void CreateDataLogger(string color)
    {
        PlotLine = Plot.Plot.Add.DataLogger();
        PlotLine.ViewSlide();
        PlotLine.ManageAxisLimits = false;
        PlotLine.LineStyle.Width = 1;
        PlotLine.Color = Color.FromHex(color);
    }

    /// <summary>
    /// Subscribes to a stream and appends each batch of values to the data logger. The oldest points are removed above the batch limit.
    /// The chart refreshes unless the series is paused. A logger must exist before values arrive.
    /// </summary>
    /// <param name="observable">
    /// The stream of series name, values, Y axis index and the maximum number of points to keep, capped at 100,000,000.
    /// Batches with an empty name, no values or a limit of 0 or less are ignored.
    /// </param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void UpdateDataLogger(IObservable<(string? Name, IList<double>? Value, int Axis, int NPoints)> observable) =>
        observable
            .ObserveOn(RxSchedulers.TaskpoolScheduler)
            .Where(static d => !string.IsNullOrEmpty(d.Name) && d.Value?.Count > 0 && d.NPoints > 0)
            .Select(static data => (data.Value!, Math.Min(data.NPoints, MaximumLoggedPointCount)))
            .Retry(int.MaxValue)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .SubscribeSynchronized(Plot.Plot, d =>
            {
                var (valueList, nPoints) = d;
                var count = valueList.Count;

                // Reuse or grow buffer to avoid allocations
                if (_valueBuffer is null || _valueBuffer.Length < count)
                {
                    _valueBuffer = new double[count];
                }

                // Copy values to buffer
                for (var i = 0; i < count; i++)
                {
                    _valueBuffer[i] = valueList[i];
                }

                // Use ArraySegment since CrissCross.Plot DataLogger doesn't support Span
                if (count == _valueBuffer.Length)
                {
                    PlotLine!.Add(_valueBuffer);
                }
                else
                {
                    var values = new double[count];
                    Array.Copy(_valueBuffer, values, count);
                    PlotLine!.Add(values);
                }

                if (PlotLine!.Data.Coordinates.Count > nPoints)
                {
                    PlotLine.Data.Coordinates.RemoveRange(0, PlotLine.Data.Coordinates.Count - nPoints);
                }

                PlotLine.ManageAxisLimits = false;

                if (ChartSettings.IsPaused)
                {
                    return;
                }

                Plot.Refresh();
            })
            .DisposeWith(Disposables);

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><see langword="true"/> to also dispose the chart settings and release the buffer; otherwise, <see langword="false"/>.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ChartSettings.IsCheckedCmd?.Dispose();
            ChartSettings.Dispose();
            _valueBuffer = null;
        }

        base.Dispose(disposing);
    }
}
