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
/// Provides a user interface component for displaying and interacting with scatter plots in a MAUI application. Supports
/// real-time data streaming and customizable scaling options. Nice for plotting XY random values.
/// </summary>
/// <remarks>ScatterUI is designed for use on cross-platform desktops and integrates with reactive data sources to
/// update scatter plots dynamically. It supports both automatic and manual axis scaling, and exposes properties for
/// plot configuration and appearance. Thread safety is ensured for UI updates by observing data on the main thread.
/// Dispose of instances when no longer needed to release resources associated with plot elements and
/// subscriptions.</remarks>
[System.Diagnostics.DebuggerDisplay("ScatterUI: {Plot}")]
public partial class ScatterUI : RxObject, IPlottableUI
{
    /// <summary>Reusable buffer for the X values.</summary>
    private double[]? _horizontalBuffer;

    /// <summary>Reusable buffer for the Y values.</summary>
    private double[]? _verticalBuffer;

    /// <summary>The appearance settings of the series, such as name, color, line width and paused state.</summary>
    [Reactive]
    private ChartObjects _chartSettings;

    /// <summary>Whether automatic scaling is enabled. If this or <c>ManualScale</c> is true, new data resets the axis limits.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>Whether manual scaling is enabled. If this or <c>AutoScale</c> is true, new data resets the axis limits.</summary>
    [Reactive]
    private bool _manualScale;

    /// <summary>A mode number for the caller to use. This class does not read it.</summary>
    [Reactive]
    private int _mode;

    /// <summary>The number of points to plot. This class does not read it.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Whether to show a fixed number of points. This class does not read it.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class with automatic scaling enabled.
    /// It redraws the scatter plot when the observable sends data.</summary>
    /// <param name="plot">The plot that receives the scatter plot.</param>
    /// <param name="observable">The data source. The name of its first item names the series if that name is not empty.</param>
    /// <param name="color">The initial color as a hexadecimal code, such as "#FF0000".</param>
    public ScatterUI(
        MauiPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color)
        : this(plot, observable, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class.
    /// It redraws the scatter plot when the observable sends data.</summary>
    /// <param name="plot">The plot that receives the scatter plot.</param>
    /// <param name="observable">The data source. The name of its first item names the series if that name is not empty.</param>
    /// <param name="color">The initial color as a hexadecimal code, such as "#FF0000".</param>
    /// <param name="autoscale">The initial value of <c>AutoScale</c>.</param>
    public ScatterUI(
        MauiPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color,
        bool autoscale)
        : this(plot, observable, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class.
    /// It redraws the scatter plot when the observable sends data.</summary>
    /// <param name="plot">The plot that receives the scatter plot.</param>
    /// <param name="observable">The data source. The name of its first item names the series if that name is not empty.</param>
    /// <param name="color">The initial color as a hexadecimal code, such as "#FF0000".</param>
    /// <param name="autoscale">The initial value of <c>AutoScale</c>.</param>
    /// <param name="manualscale">The initial value of <c>ManualScale</c>.</param>
    public ScatterUI(
        MauiPlot plot,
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

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class with automatic scaling enabled. It plots one fixed set of data.</summary>
    /// <param name="plot">The plot that receives the scatter plot.</param>
    /// <param name="data">The series name, X values, Y values and axis number. This class does not use the axis number.</param>
    /// <param name="color">The initial color as a hexadecimal code, such as "#FF0000".</param>
    /// <exception cref="ArgumentNullException">The X values or Y values are null.</exception>
    public ScatterUI(
        MauiPlot plot,
        (string? Name, IList<double> X, IList<double> Y, int Axis) data,
        string color)
        : this(plot, data, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class. It plots one fixed set of data.</summary>
    /// <param name="plot">The plot that receives the scatter plot.</param>
    /// <param name="data">The series name, X values, Y values and axis number. This class does not use the axis number.</param>
    /// <param name="color">The initial color as a hexadecimal code, such as "#FF0000".</param>
    /// <param name="autoscale">The initial value of <c>AutoScale</c>.</param>
    /// <exception cref="ArgumentNullException">The X values or Y values are null.</exception>
    public ScatterUI(
        MauiPlot plot,
        (string? Name, IList<double> X, IList<double> Y, int Axis) data,
        string color,
        bool autoscale)
        : this(plot, data, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class. It plots one fixed set of data.</summary>
    /// <param name="plot">The plot that receives the scatter plot.</param>
    /// <param name="data">The series name, X values, Y values and axis number. This class does not use the axis number.</param>
    /// <param name="color">The initial color as a hexadecimal code, such as "#FF0000".</param>
    /// <param name="autoscale">The initial value of <c>AutoScale</c>.</param>
    /// <param name="manualscale">The initial value of <c>ManualScale</c>.</param>
    /// <exception cref="ArgumentNullException">The X values or Y values are null.</exception>
    public ScatterUI(
        MauiPlot plot,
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

    /// <summary>Gets or sets the MauiPlot control used for rendering interactive plots within the application.</summary>
    /// <remarks>Assigning a new MauiPlot instance replaces the current plot displayed in the user interface.
    /// This property is typically used to embed or update graphical data visualizations in MAUI applications.</remarks>
    public MauiPlot Plot { get; set; }

    /// <summary>Gets or sets the plot line to be displayed on the scatter chart.</summary>
    public Scatter? PlotLine { get; set; }

    /// <summary>Gets or sets the collection of axes used for chart rendering and data visualization.</summary>
    /// <remarks>Use this property to configure the axes for the chart, such as setting axis types, ranges, or
    /// labels. Modifying the axes affects how data is displayed and interpreted within the chart.</remarks>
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
    /// <param name="x">The X values.</param>
    /// <param name="y">The Y values. It needs at least as many items as <paramref name="x"/>; extra items are ignored.</param>
    /// <remarks>The new plot shows markers without a connecting line and keeps the axes of the plot it replaces.
    /// The method does not refresh the plot control.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="x"/> or <paramref name="y"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="y"/> is a list with fewer items than <paramref name="x"/>.</exception>
    /// <exception cref="IndexOutOfRangeException"><paramref name="y"/> is an array with fewer items than <paramref name="x"/>.</exception>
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

    /// <summary>Subscribes to data and replaces the scatter plot with each new set of points on the main thread.
    /// With either scaling flag on, the axis limits become the data range plus a margin of 1. A paused plot is not refreshed.</summary>
    /// <param name="observable">The data source. Items need a name and non-empty X and Y lists of equal length; others are ignored.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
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

    /// <summary>Releases the chart settings, the data buffers and the subscriptions.</summary>
    /// <param name="disposing"><c>true</c> to release managed resources; otherwise, <c>false</c>.</param>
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
