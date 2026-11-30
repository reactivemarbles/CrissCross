// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;
using ReactiveUI.SourceGenerators;
using Color = CrissCross.Plot.Color;
using Colors = CrissCross.Plot.Colors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>
/// Provides a user interface component for plotting and interacting with XY signal data on an MAUI desktop platform. Supports
/// visualization, autoscaling, manual scaling, and real-time mouse coordinate tracking within a MAUI plot.
/// </summary>
/// <remarks>This class is intended for use in MAUI applications and supports cross-platform desktops. It enables dynamic plotting
/// of XY data, including features such as autoscale, manual scale, and interactive crosshair updates based on mouse
/// movement. The plotted data and appearance can be customized via constructor parameters and exposed properties.
/// Thread safety is not guaranteed; all interactions should occur on the UI thread.</remarks>
[System.Diagnostics.DebuggerDisplay("SignalXY_UI: {Plot}")]
public partial class SignalXY_UI : RxObject, IPlottableUI
{
    /// <summary>Stores the chart settings value.</summary>
    [Reactive]
    private ChartObjects? _chartSettings;

    /// <summary>Stores the auto scale value.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>Stores the manual scale value.</summary>
    [Reactive]
    private bool _manualScale;

    /// <summary>Stores the mode value.</summary>
    [Reactive]
    private int _mode;

    /// <summary>Stores the number points plotted value.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Stores the use fixed number of points value.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class to display an XY signal on the
    /// specified MauiPlot using the. provided data and appearance settings.</summary>
    /// <param name="plot">The plot value.</param>
    /// <param name="data">The data value.</param>
    /// <param name="color">The color value.</param>
    public SignalXY_UI(
        MauiPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color)
        : this(plot, data, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class.</summary>
    /// <param name="plot">The plot value.</param>
    /// <param name="data">The data value.</param>
    /// <param name="color">The color value.</param>
    /// <param name="autoscale">The autoscale value.</param>
    public SignalXY_UI(
        MauiPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color,
        bool autoscale)
        : this(plot, data, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class.</summary>
    /// <param name="plot">The plot value.</param>
    /// <param name="data">The data value.</param>
    /// <param name="color">The color value.</param>
    /// <param name="coordinatesObs">The coordinatesObs value.</param>
    public SignalXY_UI(
        MauiPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color,
        IObservable<Coordinates>? coordinatesObs)
        : this(plot, data, color, true, false, coordinatesObs)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class.</summary>
    /// <param name="plot">The plot value.</param>
    /// <param name="data">The data value.</param>
    /// <param name="color">The color value.</param>
    /// <param name="autoscale">The autoscale value.</param>
    /// <param name="manualscale">The manualscale value.</param>
    public SignalXY_UI(
        MauiPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, data, color, autoscale, manualscale, null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class.</summary>
    /// <param name="plot">The plot value.</param>
    /// <param name="data">The data value.</param>
    /// <param name="color">The color value.</param>
    /// <param name="autoscale">The autoscale value.</param>
    /// <param name="manualscale">The manualscale value.</param>
    /// <param name="coordinatesObs">The coordinatesObs value.</param>
    public SignalXY_UI(
        MauiPlot plot,
        (string? Name, IList<double>? Value, IList<double> DateTime, int Axis) data,
        string color,
        bool autoscale,
        bool manualscale,
        IObservable<Coordinates>? coordinatesObs)
    {
        ThrowHelper.ThrowIfNull(data.Value, nameof(data));
        ThrowHelper.ThrowIfNull(data.DateTime, nameof(data));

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
            .Subscribe(x =>
            {
                if (PlotLine!.Data.Count <= 0)
                {
                    return;
                }

                var closestCoordinate = PlotLine.GetNearestX(x, Plot.Plot.LastRender);

                ChartSettings.Crosshair!.Position = closestCoordinate.Coordinates;
                ChartSettings.Marker!.Position = closestCoordinate.Coordinates;
                ChartSettings.MarkerText!.Location = closestCoordinate.Coordinates;
                ChartSettings.MarkerText!.LabelText = $"{closestCoordinate.Y:0.##}\n{closestCoordinate.X:0.##}";

                Plot?.Refresh();
            })
            .DisposeWith(Disposables);
    }

    /// <summary>Gets or sets the MauiPlot control used for rendering interactive plots within the application.</summary>
    /// <remarks>Assigning a new MauiPlot instance replaces the current plot displayed in the control. This
    /// property is typically used to configure or update the plot shown to users.</remarks>
    public MauiPlot Plot { get; set; }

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
    /// <param name="disposing">The disposing value.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            MouseCoordinatesObs?.Dispose();
        }

        base.Dispose(disposing);
    }
}
