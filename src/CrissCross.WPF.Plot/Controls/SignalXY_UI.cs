// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using CrissCross.Plot;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>
/// Plots a fixed set of XY signal data on a WPF plot in Windows, and can mark the data point near the mouse.
/// An XY signal is a line drawn from paired X and Y values.
/// </summary>
/// <remarks>This class is for WPF applications and requires Windows. It stores automatic and manual scaling settings.
/// If you supply a mouse position stream, the crosshair, marker and label follow the data point with the nearest X value.
/// You can change the data and appearance through the constructor values and properties.
/// Thread safety is not guaranteed, so use the user interface thread for all calls.</remarks>
[System.Diagnostics.DebuggerDisplay("SignalXY_UI: {Plot}")]
[SupportedOSPlatform("windows")]
public partial class SignalXY_UI : RxObject, IPlottableUI
{
    /// <summary>The appearance and state settings of the series.</summary>
    [Reactive]
    private ChartObjects? _chartSettings;

    /// <summary>Whether automatic scaling is enabled. This class stores the value but does not scale the plot.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>Whether manual scaling is enabled. This class stores the value but does not scale the plot.</summary>
    [Reactive]
    private bool _manualScale;

    /// <summary>The mode number of the series. This class does not read it.</summary>
    [Reactive]
    private int _mode;

    /// <summary>The number of points to show. This class does not read it, and shows all the supplied points.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Whether to limit the plot to a fixed number of points. This class does not read it.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class.
    /// Automatic scaling is on, manual scaling is off, and there is no mouse tracking.</summary>
    /// <param name="plot">The plot control that shows the signal.</param>
    /// <param name="data">The series name, Y values (Value), X values (DateTime) and Y-axis index.</param>
    /// <param name="color">The signal color as a hexadecimal string, such as "#FF0000".</param>
    /// <exception cref="ArgumentNullException">The Y values or the X values are null.</exception>
    public SignalXY_UI(
        WpfPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color)
        : this(plot, data, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class. Manual scaling is off and there is no mouse tracking.</summary>
    /// <param name="plot">The plot control that shows the signal.</param>
    /// <param name="data">The series name, Y values (Value), X values (DateTime) and Y-axis index.</param>
    /// <param name="color">The signal color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <exception cref="ArgumentNullException">The Y values or the X values are null.</exception>
    public SignalXY_UI(
        WpfPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color,
        bool autoscale)
        : this(plot, data, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class.
    /// Automatic scaling is on and manual scaling is off. A mouse position stream can turn on mouse tracking.</summary>
    /// <param name="plot">The plot control that shows the signal.</param>
    /// <param name="data">The series name, Y values (Value), X values (DateTime) and Y-axis index.</param>
    /// <param name="color">The signal color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="coordinatesObs">The stream of mouse positions in plot coordinates, or null for no mouse tracking.</param>
    /// <exception cref="ArgumentNullException">The Y values or the X values are null.</exception>
    public SignalXY_UI(
        WpfPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color,
        IObservable<Coordinates>? coordinatesObs)
        : this(plot, data, color, true, false, coordinatesObs)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class. You choose the scaling settings. There is no mouse tracking.</summary>
    /// <param name="plot">The plot control that shows the signal.</param>
    /// <param name="data">The series name, Y values (Value), X values (DateTime) and Y-axis index.</param>
    /// <param name="color">The signal color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <param name="manualscale"><c>true</c> to enable manual scaling; otherwise, <c>false</c>.</param>
    /// <exception cref="ArgumentNullException">The Y values or the X values are null.</exception>
    public SignalXY_UI(
        WpfPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, data, color, autoscale, manualscale, null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class. You choose the scaling settings and whether to track the mouse.</summary>
    /// <param name="plot">The plot control that shows the signal.</param>
    /// <param name="data">The series name, Y values (Value), X values (DateTime) and Y-axis index.</param>
    /// <param name="color">The signal color as a hexadecimal string, such as "#FF0000".</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <param name="manualscale"><c>true</c> to enable manual scaling; otherwise, <c>false</c>.</param>
    /// <param name="coordinatesObs">The stream of mouse positions in plot coordinates, or null for no mouse tracking.</param>
    /// <exception cref="ArgumentNullException">The Y values or the X values are null.</exception>
    public SignalXY_UI(
        WpfPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color,
        bool autoscale,
        bool manualscale,
        IObservable<Coordinates>? coordinatesObs)
    {
        ArgumentExceptionHelper.ThrowIfNull(data.Value, nameof(data));
        ArgumentExceptionHelper.ThrowIfNull(data.DateTime, nameof(data));

        ChartSettings = new(itemName: data.Name!, color: color);
        _ = ChartSettings.DisposeWith(Disposables);
        ManualScale = manualscale;
        AutoScale = autoscale;

        Plot = plot;
        CreateSignal(color);
        PlotLine!.Data = new SignalXYSourceDoubleArray([.. data.DateTime], [.. data.Value]);
        ChartSettings.AppearanceSubsriptions(Plot, PlotLine);
        ChartSettings.CreateCursorValues(Plot, color);

        if (coordinatesObs is null)
        {
            return;
        }

        MouseCoordinatesObs = coordinatesObs
            .SubscribeSynchronized(Plot.Plot, x =>
            {
                if (PlotLine!.Data.Count <= 0)
                {
                    return;
                }

                var closestCoordinate = PlotLine.GetNearestX(x, Plot.Plot.LastRender, float.MaxValue);

                ChartSettings.Crosshair!.Position = closestCoordinate.Coordinates;
                ChartSettings.Marker!.Position = closestCoordinate.Coordinates;
                ChartSettings.MarkerText!.Location = closestCoordinate.Coordinates;
                ChartSettings.MarkerText!.LabelText = $"{closestCoordinate.Y:0.##}\n{closestCoordinate.X:0.##}";

                Plot?.Refresh();
            })
            .DisposeWith(Disposables);
    }

    /// <summary>Gets or sets the WPF plot control that shows the signal.</summary>
    /// <remarks>Setting a new value replaces the stored plot control. It does not move an existing signal to the new control.</remarks>
    public WpfPlot Plot { get; set; }

    /// <summary>Gets or sets the XY signal plot item that draws the data, or null if none has been created.</summary>
    public SignalXY? PlotLine { get; set; }

    /// <summary>Gets or sets the subscription to mouse position updates, or null if there is no mouse tracking.</summary>
    /// <remarks>Dispose the subscription to stop mouse updates and release its resources.
    /// Setting a new value does not dispose the old subscription, so dispose it yourself if you no longer need it.</remarks>
    public IDisposable? MouseCoordinatesObs { get; set; }

    /// <summary>Creates a new signal plot line with the specified color.</summary>
    /// <param name="color">A hexadecimal color string that determines the color of the signal line. Must be a valid hex
    /// color code.</param>
    /// <remarks>The signal is initialized with a single data point at the origin. The line width is set to 1
    /// pixel. If the color string is not a valid hex code, an exception may be thrown by the underlying color
    /// conversion method.</remarks>
    public void CreateSignal(string color)
    {
        double[] y = [0];
        double[] x = [0];
        PlotLine = Plot.Plot.Add.SignalXY(x, y);
        PlotLine.LineStyle.Width = 1F;
        PlotLine.Color = Color.FromHex(color);
    }

    /// <summary>Releases unmanaged resources and, optionally, managed resources such as the mouse subscription.</summary>
    /// <param name="disposing"><c>true</c> to release managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            MouseCoordinatesObs?.Dispose();
        }

        base.Dispose(disposing);
    }
}
