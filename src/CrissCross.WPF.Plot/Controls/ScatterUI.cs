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

/// <summary>
/// Shows a scatter plot in a WPF application. A scatter plot draws a point for each pair of X and Y values.
/// It can show fixed data or follow a live data stream, and suits X and Y values in any order.
/// </summary>
/// <remarks>This class runs only on Windows. Data from a stream is applied on the main user interface thread.
/// If automatic or manual scaling is on, each stream update fits the bottom and left axes to the data, with a margin of 1.
/// Dispose of the object when you no longer need it, to end its subscriptions.</remarks>
[System.Diagnostics.DebuggerDisplay("ScatterUI: {Plot}")]
[SupportedOSPlatform("windows")]
public partial class ScatterUI : RxObject, IPlottableUI
{
    /// <summary>A reusable array for incoming X values.</summary>
    private double[]? _horizontalBuffer;

    /// <summary>A reusable array for incoming Y values.</summary>
    private double[]? _verticalBuffer;

    /// <summary>The appearance and state settings of the series.</summary>
    [Reactive]
    private ChartObjects _chartSettings;

    /// <summary>Whether automatic scaling is enabled. If it is, each stream update fits the bottom and left axes to the data.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>Whether manual scaling is enabled. In this class it has the same effect as automatic scaling.</summary>
    [Reactive]
    private bool _manualScale;

    /// <summary>The mode number of the series. This class does not read it.</summary>
    [Reactive]
    private int _mode;

    /// <summary>The number of points to show. This class does not read it.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Whether to limit the plot to a fixed number of points. This class does not read it.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class.
    /// The series follows a data stream. Automatic scaling is on and manual scaling is off.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The data stream. Each item replaces the points. The first item also sets the series name.</param>
    /// <param name="color">The series color as a hexadecimal string, such as "#FF0000".</param>
    public ScatterUI(
        WpfPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color)
        : this(plot, observable, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class. The series follows a data stream. Manual scaling is off.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The data stream. Each item replaces the points. The first item also sets the series name.</param>
    /// <param name="color">The series color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    public ScatterUI(
        WpfPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color,
        bool autoscale)
        : this(plot, observable, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class. The series follows a data stream.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The data stream. Each item replaces the points. The first item also sets the series name.</param>
    /// <param name="color">The series color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <param name="manualscale"><c>true</c> to enable manual scaling; otherwise, <c>false</c>.</param>
    public ScatterUI(
        WpfPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color,
        bool autoscale,
        bool manualscale)
    {
        ChartSettings = new("---", color);
        ManualScale = manualscale;
        AutoScale = autoscale;

        Plot = plot;

        CreateScatter(color);

        // Set name from first emission of the observable
        _ = observable
            .Take(1)
            .Where(static d => !string.IsNullOrEmpty(d.Name))
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(data => ChartSettings.ItemName = data.Name!)
            .DisposeWith(Disposables);

        UpdateScatter(observable);
        ChartSettings.AppearanceSubsriptions(Plot, PlotLine!);
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class.
    /// The series shows fixed data. Automatic scaling is on and manual scaling is off.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, X values, Y values and Y-axis index. An empty name leaves the name as "---".</param>
    /// <param name="color">The series color as a hexadecimal string, such as "#FF0000".</param>
    /// <exception cref="ArgumentNullException">The X values or the Y values are null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">There are fewer Y values than X values.</exception>
    public ScatterUI(
        WpfPlot plot,
        (string? Name, IList<double> X, IList<double> Y, int Axis) data,
        string color)
        : this(plot, data, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class. The series shows fixed data. Manual scaling is off.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, X values, Y values and Y-axis index. An empty name leaves the name as "---".</param>
    /// <param name="color">The series color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <exception cref="ArgumentNullException">The X values or the Y values are null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">There are fewer Y values than X values.</exception>
    public ScatterUI(
        WpfPlot plot,
        (string? Name, IList<double> X, IList<double> Y, int Axis) data,
        string color,
        bool autoscale)
        : this(plot, data, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class. The series shows fixed data.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, X values, Y values and Y-axis index. An empty name leaves the name as "---".</param>
    /// <param name="color">The series color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <param name="manualscale"><c>true</c> to enable manual scaling; otherwise, <c>false</c>.</param>
    /// <exception cref="ArgumentNullException">The X values or the Y values are null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">There are fewer Y values than X values.</exception>
    public ScatterUI(
        WpfPlot plot,
        (string? Name, IList<double> X, IList<double> Y, int Axis) data,
        string color,
        bool autoscale,
        bool manualscale)
    {
        ChartSettings = new("---", color);
        ManualScale = manualscale;
        AutoScale = autoscale;

        Plot = plot;
        ChartSettings.DisplayedValue = 0;

        // Set name from data parameter (not observable)
        if (!string.IsNullOrEmpty(data.Name))
        {
            ChartSettings.ItemName = data.Name;
        }

        CreateScatter(color);
        InsertData(data.X, data.Y);
        ChartSettings.AppearanceSubsriptions(Plot, PlotLine!);
    }

    /// <summary>Gets or sets the WPF plot control that shows the series.</summary>
    /// <remarks>Setting a new value replaces the stored plot control. It does not move an existing series to the new control.</remarks>
    public WpfPlot Plot { get; set; }

    /// <summary>Gets or sets the scatter plot item that draws the points, or null if none has been created.</summary>
    public Scatter? PlotLine { get; set; }

    /// <summary>Gets or sets the pair of axes, X and Y, that the scatter series uses.</summary>
    /// <remarks><see cref="InsertData"/> overwrites this value with the axes of the current scatter item and gives them to the replacement item.
    /// To change the axes of the series, set them on <see cref="PlotLine"/>.</remarks>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Creates a scatter plot with the specified color.</summary>
    /// <param name="color">A string representing the color of the scatter plot, specified in hexadecimal format (e.g.,
    /// "#FF0000" for red).</param>
    /// <remarks>The scatter plot is initialized with a single data point at (0, 0). The line and marker sizes
    /// are set to minimal values for a simple visual representation. The color must be a valid hexadecimal color code;
    /// otherwise, an error may occur when parsing the color.</remarks>
    public void CreateScatter(string color)
    {
        double[] y = [0];
        double[] x = [0];
        PlotLine = Plot.Plot.Add.Scatter(x, y);
        PlotLine.LineStyle.Width = 1F;
        PlotLine.MarkerSize = 1F;
        PlotLine.Color = Color.FromHex(color);
    }

    /// <summary>Replaces the current scatter plot data with the specified X and Y coordinate values.</summary>
    /// <param name="x">The X values. Their count sets the number of points.</param>
    /// <param name="y">The Y values, matched to the X values by position. It must have at least as many items as <paramref name="x"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="x"/> or <paramref name="y"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="y"/> has fewer items than <paramref name="x"/>.</exception>
    /// <remarks>The method removes the old scatter item and adds a new one that shows markers without a connecting line.
    /// The new item keeps the axes of the old one, but not its color or other style settings. A scatter item must already exist.</remarks>
    public void InsertData(IList<double> x, IList<double> y)
    {
        ThrowHelper.ThrowIfNull(x, nameof(x));
        ThrowHelper.ThrowIfNull(y, nameof(y));

        var count = x.Count;
        Axes = PlotLine!.Axes;
        Plot.Plot.Remove(PlotLine!);

        // Reuse or grow buffers to avoid allocations
        if (_horizontalBuffer is null || _horizontalBuffer.Length < count)
        {
            _horizontalBuffer = new double[count];
            _verticalBuffer = new double[count];
        }

        // Copy data to buffers
        for (var i = 0; i < count; i++)
        {
            _horizontalBuffer[i] = x[i];
            _verticalBuffer![i] = y[i];
        }

        // Create correctly sized arrays for scatter plot
        double[] xs;
        double[] ys;
        if (count == _horizontalBuffer.Length)
        {
            xs = _horizontalBuffer;
            ys = _verticalBuffer!;
        }
        else
        {
            xs = new double[count];
            ys = new double[count];
            Array.Copy(_horizontalBuffer, xs, count);
            Array.Copy(_verticalBuffer!, ys, count);
        }

        PlotLine = Plot.Plot.Add.Scatter(xs, ys);
        PlotLine.LineStyle.Width = 1F;
        PlotLine.LineStyle.IsVisible = false;
        PlotLine.MarkerSize = 1F;
        PlotLine!.Axes = Axes;
    }

    /// <summary>Subscribes to a data stream and replaces the scatter points with each valid item.</summary>
    /// <param name="observable">The data stream. Items are ignored if the name or a list is null, a list is empty or the list sizes differ.</param>
    /// <remarks>If automatic or manual scaling is on, the bottom and left axes are fitted to the data, with a margin of 1.
    /// The plot is not refreshed while the chart settings are paused. Disposing this object ends the subscription.</remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void UpdateScatter(IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable) =>
        observable
            .Where(static data =>
                data.Name is not null
                && data.X is not null
                && data.Y is not null
                && data.X.Count > 0
                && data.Y.Count > 0
                && data.X.Count == data.Y.Count)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .SubscribeSynchronized(Plot.Plot, data =>
            {
                InsertData(data.X!, data.Y);

                // UPDATE X AXIS
                if (ManualScale || AutoScale)
                {
                    var horizontalValues = data.X!;
                    var verticalValues = data.Y;

                    // Calculate min/max without LINQ allocations
                    var (xMin, xMax) = GetMinMax(horizontalValues);
                    var (yMin, yMax) = GetMinMax(verticalValues);

                    Plot.Plot.Axes.SetLimitsX(xMin - 1, xMax + 1, Plot!.Plot.Axes.Bottom);
                    Plot.Plot.Axes.SetLimitsY(yMin - 1, yMax + 1, Plot!.Plot.Axes.Left);
                }

                // UPDATE IF IS NOT PAUSED
                if (ChartSettings.IsPaused)
                {
                    return;
                }

                Plot.Refresh();
            })
            .DisposeWith(Disposables);

    /// <summary>Releases unmanaged resources and, optionally, the chart settings and the value buffers.</summary>
    /// <param name="disposing"><c>true</c> to release managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (!disposing)
        {
            base.Dispose(disposing);
            return;
        }

        ChartSettings.IsCheckedCmd?.Dispose();
        ChartSettings.Dispose();
        _horizontalBuffer = null;
        _verticalBuffer = null;
        base.Dispose(disposing);
    }

    /// <summary>Returns the minimum and maximum values from the specified collection of doubles.</summary>
    /// <param name="values">A non-empty list of double values from which to determine the minimum and maximum. Cannot
    /// be null or empty.</param>
    /// <returns>A tuple containing the smallest value as Min and the largest value as Max from the input
    /// list.</returns>
    private static (double Min, double Max) GetMinMax(IList<double> values)
    {
        var min = values[0];
        var max = values[0];

        for (var i = 1; i < values.Count; i++)
        {
            var value = values[i];
            if (value < min)
            {
                min = value;
            }

            if (value > max)
            {
                max = value;
            }
        }

        return (min, max);
    }
}
