// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using CrissCross.Plot.Plottables;
using ReactiveUI.SourceGenerators;
using Color = CrissCross.Plot.Color;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Shows a growing data series on a plot and updates it as new data arrives. It suits continuous live data.</summary>
/// <remarks>This class runs only on Windows. It reads data from an observable stream and draws it with a WpfPlot and a DataLogger.
/// A DataLogger is a plot item that collects points as they arrive. The class stores automatic and manual scaling settings.
/// Each data item states how many points to keep. Updates are applied on the main user interface thread.
/// Dispose of the object when you no longer need it.</remarks>
[System.Diagnostics.DebuggerDisplay("DataLoggerUI: {Plot}")]
[SupportedOSPlatform("windows")]
public partial class DataLoggerUI : RxObject, IPlottableUI
{
    /// <summary>The maximum number of points retained by the data logger.</summary>
    private const int MaximumLoggedPointCount = 100_000_000;

    /// <summary>A reusable array for incoming values, which avoids creating a new array for each batch.</summary>
    private double[]? _valueBuffer;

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

    /// <summary>The number of points to show. This class does not read it; each data item states its own point limit.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Whether to limit the plot to a fixed number of points. This class does not read it.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class. Automatic scaling is on and manual scaling is off.
    /// This overload reads the series name from the stream, but does not plot the stream values.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream that supplies the series name. Only its first item is read, and an empty name is ignored.</param>
    /// <param name="color">The line color as a hexadecimal string, such as "#FF0000".</param>
    public DataLoggerUI(
        WpfPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color)
        : this(plot, observable, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class. Manual scaling is off.
    /// This overload reads the series name from the stream, but does not plot the stream values.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream that supplies the series name. Only its first item is read, and an empty name is ignored.</param>
    /// <param name="color">The line color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    public DataLoggerUI(
        WpfPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color,
        bool autoscale)
        : this(plot, observable, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// This overload reads the series name from the stream, but does not plot the stream values.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream that supplies the series name. Only its first item is read, and an empty name is ignored.</param>
    /// <param name="color">The line color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <param name="manualscale"><c>true</c> to enable manual scaling; otherwise, <c>false</c>.</param>
    public DataLoggerUI(
        WpfPlot plot,
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> observable,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, observable, color, autoscale, manualscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// This overload reads the series name from the stream, but does not plot the stream values.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream that supplies the series name. Only its first item is read, and an empty name is ignored.</param>
    /// <param name="color">The line color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <param name="manualscale"><c>true</c> to enable manual scaling; otherwise, <c>false</c>.</param>
    /// <param name="points">This value is not used.</param>
    public DataLoggerUI(
        WpfPlot plot,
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

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It plots the values from the stream. Automatic scaling is on and manual scaling is off.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The data stream. X holds the values to add, and NPoints is the most points to keep.</param>
    /// <param name="color">The line color as a hexadecimal string, such as "#FF0000".</param>
    public DataLoggerUI(
        WpfPlot plot,
        IObservable<(string? Name, IList<double>? X, int Axis, int NPoints)> observable,
        string color)
        : this(plot, observable, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class. It plots the values from the stream. Manual scaling is off.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The data stream. X holds the values to add, and NPoints is the most points to keep.</param>
    /// <param name="color">The line color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    public DataLoggerUI(
        WpfPlot plot,
        IObservable<(string? Name, IList<double>? X, int Axis, int NPoints)> observable,
        string color,
        bool autoscale)
        : this(plot, observable, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class. It plots the values from the stream.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The data stream. X holds the values to add, and NPoints is the most points to keep.</param>
    /// <param name="color">The line color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <param name="manualscale"><c>true</c> to enable manual scaling; otherwise, <c>false</c>.</param>
    public DataLoggerUI(
        WpfPlot plot,
        IObservable<(string? Name, IList<double>? X, int Axis, int NPoints)> observable,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, observable, color, autoscale, manualscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class. It plots the values from the stream.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The data stream. X holds the values to add, and NPoints is the most points to keep.</param>
    /// <param name="color">The line color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <param name="manualscale"><c>true</c> to enable manual scaling; otherwise, <c>false</c>.</param>
    /// <param name="points">This value is not used.</param>
    public DataLoggerUI(
        WpfPlot plot,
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

    /// <summary>Gets or sets the WPF plot control that shows the series.</summary>
    public WpfPlot Plot { get; set; }

    /// <summary>Gets or sets the data logger that holds and draws the points, or null if none has been created.</summary>
    public DataLogger? PlotLine { get; set; }

    /// <summary>Adds a new data logger to the plot and stores it in <see cref="PlotLine"/>.
    /// The line is 1 wide, the view slides with new data, and the logger does not manage the axis limits.</summary>
    /// <param name="color">The line color as a hexadecimal string, such as "#FF0000".</param>
    public void CreateDataLogger(string color)
    {
        PlotLine = Plot.Plot.Add.DataLogger();
        PlotLine.ViewSlide();
        PlotLine.ManageAxisLimits = false;
        PlotLine.LineStyle.Width = 1;
        PlotLine.Color = Color.FromHex(color);
    }

    /// <summary>Subscribes to a data stream and adds its values to the data logger.</summary>
    /// <param name="observable">The data stream. Items with an empty name, no values or an NPoints of 0 or less are ignored.</param>
    /// <remarks>Old points are removed so that no more than NPoints remain, with an upper limit of 100,000,000.
    /// The plot is not refreshed while the chart settings are paused, but data is still added.
    /// The stream is subscribed to again after an error. Disposing this object ends the subscription.</remarks>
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

    /// <summary>Releases unmanaged resources and, optionally, the chart settings and the value buffer.</summary>
    /// <param name="disposing"><c>true</c> to release managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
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
