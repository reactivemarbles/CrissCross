// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>
/// Provides a user interface component for displaying and interacting with a crosshair overlay on a plot, supporting
/// features such as autoscaling, manual scaling, and dynamic coordinate tracking.
/// </summary>
/// <remarks>This class is intended for use with cross-platform desktops and integrates with AvaPlot to visualize
/// crosshair markers and coordinate information. It supports both numeric and date/time axes, and can subscribe to
/// coordinate updates for interactive crosshair movement. Thread safety is not guaranteed; ensure that interactions
/// with UI elements occur on the appropriate thread.</remarks>
[System.Diagnostics.DebuggerDisplay("Crosshair_UI: {Plot}")]
public partial class Crosshair_UI : RxObject, IPlottableUI
{
    /// <summary>The crosshair stroke width.</summary>
    private const float CrosshairLineWidth = 3;

    /// <summary>The vertical offset for the horizontal-axis label.</summary>
    private const float HorizontalLabelOffsetY = -10;

    /// <summary>The horizontal offset for the horizontal-axis label.</summary>
    private const float HorizontalLabelOffsetX = 80;

    /// <summary>Provides the local clock used to initialize date/time crosshairs.</summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>The appearance and state of the crosshair, such as its name, color and paused state.</summary>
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

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class.
    /// It uses a numeric X axis, enables automatic scaling and does not follow the pointer.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The crosshair name and Y axis index. Only the name is used.</param>
    /// <param name="color">The name of a system color for the crosshair.</param>
    public Crosshair_UI(AvaPlot plot, (string? Name, int Axis) data, string color)
        : this(plot, data, color, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class.
    /// It enables automatic scaling and does not follow the pointer.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The crosshair name and Y axis index. Only the name is used.</param>
    /// <param name="color">The name of a system color for the crosshair.</param>
    /// <param name="isXAxisDateTime">Whether the X axis shows date and time values.</param>
    public Crosshair_UI(AvaPlot plot, (string? Name, int Axis) data, string color, bool isXAxisDateTime)
        : this(plot, data, color, isXAxisDateTime, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class.
    /// It enables automatic scaling and shows the pointer coordinates in the marker text.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The crosshair name and Y axis index. Only the name is used.</param>
    /// <param name="color">The name of a system color for the crosshair.</param>
    /// <param name="isXAxisDateTime">Whether the X axis shows date and time values.</param>
    /// <param name="coordinatesObs">The stream of pointer coordinates, or <see langword="null"/> to not follow the pointer.</param>
    public Crosshair_UI(
        AvaPlot plot,
        (string? Name, int Axis) data,
        string color,
        bool isXAxisDateTime,
        IObservable<Coordinates>? coordinatesObs)
        : this(plot, data, color, isXAxisDateTime, true, false, coordinatesObs)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class.
    /// Manual scaling is off and the crosshair does not follow the pointer.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The crosshair name and Y axis index. Only the name is used.</param>
    /// <param name="color">The name of a system color for the crosshair.</param>
    /// <param name="isXAxisDateTime">Whether the X axis shows date and time values.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    public Crosshair_UI(
        AvaPlot plot,
        (string? Name, int Axis) data,
        string color,
        bool isXAxisDateTime,
        bool autoscale)
        : this(plot, data, color, isXAxisDateTime, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class.
    /// The crosshair does not follow the pointer.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The crosshair name and Y axis index. Only the name is used.</param>
    /// <param name="color">The name of a system color for the crosshair.</param>
    /// <param name="isXAxisDateTime">Whether the X axis shows date and time values.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    public Crosshair_UI(
        AvaPlot plot,
        (string? Name, int Axis) data,
        string color,
        bool isXAxisDateTime,
        bool autoscale,
        bool manualscale)
        : this(plot, data, color, isXAxisDateTime, autoscale, manualscale, null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class.
    /// It uses the system clock to place the crosshair on a date and time axis.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The crosshair name and Y axis index. Only the name is used.</param>
    /// <param name="color">The name of a system color for the crosshair.</param>
    /// <param name="isXAxisDateTime">Whether the X axis shows date and time values.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    /// <param name="coordinatesObs">The stream of pointer coordinates, or <see langword="null"/> to not follow the pointer.</param>
    public Crosshair_UI(
        AvaPlot plot,
        (string? Name, int Axis) data,
        string color,
        bool isXAxisDateTime,
        bool autoscale,
        bool manualscale,
        IObservable<Coordinates>? coordinatesObs)
        : this(plot, data, color, CreateOptions(isXAxisDateTime, autoscale, manualscale, coordinatesObs))
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class.
    /// A new crosshair on a date and time axis starts at the current local time. Otherwise it starts at X position 0.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The crosshair name and Y axis index. Only the name is used.</param>
    /// <param name="color">The name of a system color for the crosshair.</param>
    /// <param name="options">The crosshair configuration.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/>.</exception>
    public Crosshair_UI(
        AvaPlot plot,
        (string? Name, int Axis) data,
        string color,
        CrosshairUIOptions options)
    {
        ThrowHelper.ThrowIfNull(options, nameof(options));

        _timeProvider = options.TimeProvider ?? TimeProvider.System;
        ChartSettings = new(itemName: data.Name!, color: color);
        ManualScale = options.ManualScale;
        AutoScale = options.AutoScale;
        Plot = plot;
        var coordinatesObs = options.CoordinatesObservable;

        ChartSettings?.AppearanceSubsriptions(Plot);
        ChartSettings?.CreateCursorValues(Plot, color);
        ChartSettings!.Marker.IsVisible = false;

        if (coordinatesObs is not null && !options.IsXAxisDateTime)
        {
            MouseCoordinatesObs = coordinatesObs
                .Subscribe(x =>
                {
                    ChartSettings.MarkerText.LabelText = $"{x.Y:0.##}\n{x.X:0.##}";
                    Plot?.Refresh();
                })
                .DisposeWith(Disposables);
            CreateCrosshair(color: color);
        }
        else if (coordinatesObs is not null && options.IsXAxisDateTime)
        {
            MouseCoordinatesObs = coordinatesObs
                .Subscribe(x =>
                {
                    var xtext = DateTime.FromOADate(x.X).ToLongTimeString();
                    ChartSettings.MarkerText.LabelText = $"{x.Y:0.##}\n{xtext}";
                    Plot?.Refresh();
                })
                .DisposeWith(Disposables);
            CreateCrosshair(color: color, _timeProvider.GetLocalNow().DateTime.ToOADate());
        }
        else
        {
            CreateCrosshair(color: color);
        }
    }

    /// <summary>Gets or sets the AvaPlot control used for rendering interactive plots within the application.</summary>
    public AvaPlot Plot { get; set; }

    /// <summary>Gets or sets the subscription used to observe mouse coordinate changes.</summary>
    /// <remarks>Dispose the returned object to stop receiving mouse coordinate updates and release resources
    /// associated with the observation.</remarks>
    public IDisposable? MouseCoordinatesObs { get; set; }

    /// <summary>Gets or sets the crosshair line to display on the plot, if any.</summary>
    public Crosshair? PlotLine { get; set; }

    /// <summary>Adds a draggable crosshair to the plot at the specified position and color.</summary>
    /// <param name="color">The name of the color to use for the crosshair lines and labels. Must be a valid system
    /// color name.</param>
    /// <remarks>The crosshair consists of horizontal and vertical lines that can be dragged by the user. Both
    /// lines display a label with a customizable background color. If an invalid color name is provided, the crosshair
    /// may not display as intended.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CreateCrosshair(string color) => CreateCrosshair(color, 0.0);

    /// <summary>Adds a draggable crosshair to the plot at the specified position and color.</summary>
    /// <param name="color">The name of the color to use for the crosshair lines and labels.</param>
    /// <param name="position">The horizontal position, in plot coordinates.</param>
    public void CreateCrosshair(string color, double position)
    {
        PlotLine = Plot.Plot.Add.Crosshair(position, 0);
        PlotLine.IsVisible = true;
        PlotLine.LineWidth = CrosshairLineWidth;
        PlotLine.HorizontalLine.IsDraggable = true;
        PlotLine.VerticalLine.IsDraggable = true;
        PlotLine!.HorizontalLine.LabelStyle.BackgroundColor = CrissCross.Plot.Colors.White;
        PlotLine!.VerticalLine.LabelStyle.BackgroundColor = CrissCross.Plot.Colors.White;
        PlotLine.HorizontalLine.Text = "Click and drag me";
        PlotLine.VerticalLine.Text = "Click and drag me";
        PlotLine.HorizontalLine.LabelStyle.IsVisible = true;
        PlotLine.VerticalLine.LabelStyle.IsVisible = true;
        PlotLine.HorizontalLine.LabelStyle.OffsetY = HorizontalLabelOffsetY;
        PlotLine.HorizontalLine.LabelStyle.OffsetX = HorizontalLabelOffsetX;
        PlotLine.HorizontalLine.LabelStyle.Rotation = 0;
        PlotLine.HorizontalLine.LabelFontColor = CrissCross.Plot.Color.FromColor(System.Drawing.Color.FromName(color));
        PlotLine.LineColor = CrissCross.Plot.Color.FromColor(System.Drawing.Color.FromName(color));
    }

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><see langword="true"/> to also dispose the chart settings and pointer subscription; otherwise, <see langword="false"/>.</param>
    protected override void Dispose(bool disposing)
    {
        if (!disposing)
        {
            base.Dispose(disposing);
            return;
        }

        ChartSettings.IsCheckedCmd?.Dispose();
        ChartSettings.Dispose();
        MouseCoordinatesObs?.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>Creates configuration from the legacy scalar constructor arguments.</summary>
    /// <param name="isXAxisDateTime">A value indicating whether the X-axis represents date/time values.</param>
    /// <param name="autoScale">A value indicating whether automatic scaling is enabled.</param>
    /// <param name="manualScale">A value indicating whether manual scaling is enabled.</param>
    /// <param name="coordinatesObservable">The optional source of pointer coordinates.</param>
    /// <returns>The crosshair configuration.</returns>
    private static CrosshairUIOptions CreateOptions(
        bool isXAxisDateTime,
        bool autoScale,
        bool manualScale,
        IObservable<Coordinates>? coordinatesObservable) =>
        new(isXAxisDateTime, autoScale, manualScale, coordinatesObservable, TimeProvider.System);
}
