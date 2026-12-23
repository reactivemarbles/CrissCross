// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>
/// Provides a user interface component for plotting and interacting with XY signal data on an Avalonia desktop platform. Supports
/// visualization, autoscaling, manual scaling, and real-time mouse coordinate tracking within a Avalonia plot.
/// </summary>
/// <remarks>This class is intended for use in Avalonia applications and supports cross-platform desktops. It enables dynamic plotting
/// of XY data, including features such as autoscale, manual scale, and interactive crosshair updates based on mouse
/// movement. The plotted data and appearance can be customized via constructor parameters and exposed properties.
/// Thread safety is not guaranteed; all interactions should occur on the UI thread.</remarks>
[System.Diagnostics.DebuggerDisplay("SignalXY_UI: {Plot}")]
public partial class SignalXY_UI : RxObject, IPlottableUI
{
    /// <summary>The appearance and state of the series, such as its name and color.</summary>
    [Reactive]
    private ChartObjects? _chartSettings;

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

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class.
    /// It displays a fixed XY signal with automatic scaling enabled and does not follow the pointer.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series, such as <c>#FF0000</c>.</param>
    /// <exception cref="ArgumentNullException">The Y values or X values in <paramref name="data"/> are <see langword="null"/>.</exception>
    public SignalXY_UI(
        AvaPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color)
        : this(plot, data, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class. Manual scaling is off and the series does not follow the pointer.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <exception cref="ArgumentNullException">The Y values or X values in <paramref name="data"/> are <see langword="null"/>.</exception>
    public SignalXY_UI(
        AvaPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color,
        bool autoscale)
        : this(plot, data, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class.
    /// It enables automatic scaling and moves the crosshair to the data point nearest the pointer.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="coordinatesObs">The stream of pointer coordinates, or <see langword="null"/> to not follow the pointer.</param>
    /// <exception cref="ArgumentNullException">The Y values or X values in <paramref name="data"/> are <see langword="null"/>.</exception>
    public SignalXY_UI(
        AvaPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color,
        IObservable<Coordinates>? coordinatesObs)
        : this(plot, data, color, true, false, coordinatesObs)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class. The series does not follow the pointer.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    /// <exception cref="ArgumentNullException">The Y values or X values in <paramref name="data"/> are <see langword="null"/>.</exception>
    public SignalXY_UI(
        AvaPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, data, color, autoscale, manualscale, null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class.
    /// It plots the given values once and can show the data point nearest the pointer.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    /// <param name="coordinatesObs">The stream of pointer coordinates, or <see langword="null"/> to not follow the pointer.</param>
    /// <exception cref="ArgumentNullException">The Y values or X values in <paramref name="data"/> are <see langword="null"/>.</exception>
    public SignalXY_UI(
        AvaPlot plot,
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

    /// <summary>Gets or sets the AvaPlot control used for rendering interactive plots within the application.</summary>
    /// <remarks>Assigning a new AvaPlot instance replaces the current plot displayed in the control. This
    /// property is typically used to configure or update the plot shown to users.</remarks>
    public AvaPlot Plot { get; set; }

    /// <summary>Gets or sets the plot line to be displayed on the chart as an XY signal.</summary>
    public SignalXY? PlotLine { get; set; }

    /// <summary>Gets or sets the subscription used to observe mouse coordinate changes.</summary>
    /// <remarks>Dispose the returned object to stop receiving mouse coordinate updates and release associated
    /// resources. Assigning a new value may replace an existing subscription; ensure previous subscriptions are
    /// disposed if no longer needed.</remarks>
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

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><see langword="true"/> to also dispose the pointer subscription; otherwise, <see langword="false"/>.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            MouseCoordinatesObs?.Dispose();
        }

        base.Dispose(disposing);
    }
}
