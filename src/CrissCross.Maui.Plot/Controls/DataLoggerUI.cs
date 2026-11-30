// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>
/// Provides a user interface component for visualizing and interacting with data streams using a plot, supporting
/// real-time updates and scaling options. Nice for continuous live data.
/// </summary>
/// <remarks>This class is intended for use on cross-platform desktops and integrates with reactive observables to
/// display streaming data. It stores automatic and manual scaling flags, and can keep a limited number of data points
/// that each data item sets. The UI is designed to work with CrissCross.Plot's MauiPlot and DataLogger for efficient data
/// visualization. Incoming data is applied to the plot on the main thread. Dispose of instances
/// to release resources when no longer needed.</remarks>
[System.Diagnostics.DebuggerDisplay("DataLoggerUI: {Plot}")]
public partial class DataLoggerUI : RxObject, IPlottableUI
{
    /// <summary>The maximum number of points retained by the data logger.</summary>
    private const int MaximumLoggedPointCount = 100_000_000;

    /// <summary>Reusable buffer that holds incoming values before they are added to the data logger.</summary>
    private double[]? _valueBuffer;

    /// <summary>The appearance settings of the series, such as name, color, line width and paused state.</summary>
    [Reactive]
    private ChartObjects _chartSettings;

    /// <summary>Whether automatic scaling is enabled. This class stores the flag but does not scale the plot itself.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>Whether manual scaling is enabled. This class stores the flag but does not scale the plot itself.</summary>
    [Reactive]
    private bool _manualScale;

    /// <summary>A mode number for the caller to use. This class does not read it.</summary>
    [Reactive]
    private int _mode;

    /// <summary>The number of points to plot. This class does not read it, because each data item sets its own limit.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Whether to show a fixed number of points. This class does not read it.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class with automatic scaling enabled.
    /// It reads only the series name from the observable and does not plot the values.</summary>
    /// <param name="plot">The plot that receives the data logger.</param>
    /// <param name="observable">The data source. The name of its first item names the series if that name is not empty.</param>
    /// <param name="color">The line color as a hexadecimal code, such as "#FF0000".</param>
    public DataLoggerUI(
        MauiPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color)
        : this(plot, observable, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It reads only the series name from the observable and does not plot the values.</summary>
    /// <param name="plot">The plot that receives the data logger.</param>
    /// <param name="observable">The data source. The name of its first item names the series if that name is not empty.</param>
    /// <param name="color">The line color as a hexadecimal code, such as "#FF0000".</param>
    /// <param name="autoscale">The initial value of <c>AutoScale</c>.</param>
    public DataLoggerUI(
        MauiPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color,
        bool autoscale)
        : this(plot, observable, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It reads only the series name from the observable and does not plot the values.</summary>
    /// <param name="plot">The plot that receives the data logger.</param>
    /// <param name="observable">The data source. The name of its first item names the series if that name is not empty.</param>
    /// <param name="color">The line color as a hexadecimal code, such as "#FF0000".</param>
    /// <param name="autoscale">The initial value of <c>AutoScale</c>.</param>
    /// <param name="manualscale">The initial value of <c>ManualScale</c>.</param>
    public DataLoggerUI(
        MauiPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, observable, color, autoscale, manualscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It reads only the series name from the observable and does not plot the values.</summary>
    /// <param name="plot">The plot that receives the data logger.</param>
    /// <param name="observable">The data source. The name of its first item names the series if that name is not empty.</param>
    /// <param name="color">The line color as a hexadecimal code, such as "#FF0000".</param>
    /// <param name="autoscale">The initial value of <c>AutoScale</c>.</param>
    /// <param name="manualscale">The initial value of <c>ManualScale</c>.</param>
    /// <param name="points">A points flag. This class does not use it.</param>
    public DataLoggerUI(
        MauiPlot plot,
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

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class with automatic scaling enabled.
    /// It plots the values from the observable as they arrive.</summary>
    /// <param name="plot">The plot that receives the data logger.</param>
    /// <param name="observable">The data source. <c>X</c> holds the values to append and <c>NPoints</c> the number of points to keep.</param>
    /// <param name="color">The line color as a hexadecimal code, such as "#FF0000".</param>
    public DataLoggerUI(
        MauiPlot plot,
        IObservable<(string? Name, IList<double>? X, int Axis, int NPoints)> observable,
        string color)
        : this(plot, observable, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It plots the values from the observable as they arrive.</summary>
    /// <param name="plot">The plot that receives the data logger.</param>
    /// <param name="observable">The data source. <c>X</c> holds the values to append and <c>NPoints</c> the number of points to keep.</param>
    /// <param name="color">The line color as a hexadecimal code, such as "#FF0000".</param>
    /// <param name="autoscale">The initial value of <c>AutoScale</c>.</param>
    public DataLoggerUI(
        MauiPlot plot,
        IObservable<(string? Name, IList<double>? X, int Axis, int NPoints)> observable,
        string color,
        bool autoscale)
        : this(plot, observable, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It plots the values from the observable as they arrive.</summary>
    /// <param name="plot">The plot that receives the data logger.</param>
    /// <param name="observable">The data source. <c>X</c> holds the values to append and <c>NPoints</c> the number of points to keep.</param>
    /// <param name="color">The line color as a hexadecimal code, such as "#FF0000".</param>
    /// <param name="autoscale">The initial value of <c>AutoScale</c>.</param>
    /// <param name="manualscale">The initial value of <c>ManualScale</c>.</param>
    public DataLoggerUI(
        MauiPlot plot,
        IObservable<(string? Name, IList<double>? X, int Axis, int NPoints)> observable,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, observable, color, autoscale, manualscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It plots the values from the observable as they arrive.</summary>
    /// <param name="plot">The plot that receives the data logger.</param>
    /// <param name="observable">The data source. <c>X</c> holds the values to append and <c>NPoints</c> the number of points to keep.</param>
    /// <param name="color">The line color as a hexadecimal code, such as "#FF0000".</param>
    /// <param name="autoscale">The initial value of <c>AutoScale</c>.</param>
    /// <param name="manualscale">The initial value of <c>ManualScale</c>.</param>
    /// <param name="points">A points flag. This class does not use it.</param>
    public DataLoggerUI(
        MauiPlot plot,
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

    /// <summary>Gets or sets the MAUI plot control used to display graphical data within the application.</summary>
    public MauiPlot Plot { get; set; }

    /// <summary>Gets or sets the data logger used for recording plot line information.</summary>
    public DataLogger? PlotLine { get; set; }

    /// <summary>Adds a new data logger to the plot, with a sliding view and a line width of 1, and stores it in <c>PlotLine</c>.</summary>
    /// <param name="color">The line color as a hexadecimal code, such as "#FF0000".</param>
    public void CreateDataLogger(string color)
    {
        PlotLine = Plot.Plot.Add.DataLogger();
        PlotLine.ViewSlide();
        PlotLine.ManageAxisLimits = false;
        PlotLine.LineStyle.Width = 1;
        PlotLine.Color = CrissCross.Plot.Color.FromHex(color);
    }

    /// <summary>Subscribes to data and appends each batch of values to the data logger, removing the oldest points above the limit.
    /// Values are still added while the chart settings are paused, but the plot is not refreshed.</summary>
    /// <param name="observable">
    /// The data source. Items need a name, at least one value and an <c>NPoints</c> above 0. The limit is capped at 100,000,000 points.
    /// </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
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

    /// <summary>Releases the chart settings, the value buffer and the subscriptions.</summary>
    /// <param name="disposing"><c>true</c> to release managed resources; otherwise, <c>false</c>.</param>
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
