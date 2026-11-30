// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>
/// Shows a draggable crosshair on a WPF plot. A crosshair is a pair of lines, one horizontal and one vertical, that cross at one point.
/// The class also stores automatic and manual scaling settings, and can show pointer coordinates in the marker label.
/// </summary>
/// <remarks>This class runs only on Windows. It supports number and date and time X axes.
/// It can subscribe to a stream of pointer coordinates, which updates the label text.
/// Thread safety is not guaranteed, so use the correct thread for user interface elements.</remarks>
[System.Diagnostics.DebuggerDisplay("Crosshair_UI: {Plot}")]
[SupportedOSPlatform("windows")]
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

    /// <summary>The appearance and state settings of the crosshair, including its marker and label.</summary>
    [Reactive]
    private ChartObjects _chartSettings;

    /// <summary>Whether automatic scaling is enabled. This class stores the value but does not scale the plot.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>Whether manual scaling is enabled. This class stores the value but does not scale the plot.</summary>
    [Reactive]
    private bool _manualScale;

    /// <summary>The mode number of the plot item. This class does not read it.</summary>
    [Reactive]
    private int _mode;

    /// <summary>The number of points to show. This class does not read it, because a crosshair has no data series.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Whether to limit the plot to a fixed number of points. This class does not read it.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class.
    /// The X axis holds numbers, automatic scaling is on, manual scaling is off, and no pointer stream is used.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The item name and Y-axis index. The constructor uses only the name.</param>
    /// <param name="color">The name of the crosshair color, such as "Blue".</param>
    public Crosshair_UI(WpfPlot plot, (string? Name, int Axis) data, string color)
        : this(plot, data, color, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class.
    /// Automatic scaling is on, manual scaling is off, and no pointer stream is used.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The item name and Y-axis index. The constructor uses only the name.</param>
    /// <param name="color">The name of the crosshair color, such as "Blue".</param>
    /// <param name="isXAxisDateTime"><c>true</c> if the X axis holds dates and times; otherwise, <c>false</c>.</param>
    public Crosshair_UI(WpfPlot plot, (string? Name, int Axis) data, string color, bool isXAxisDateTime)
        : this(plot, data, color, isXAxisDateTime, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class.
    /// Automatic scaling is on and manual scaling is off.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The item name and Y-axis index. The constructor uses only the name.</param>
    /// <param name="color">The name of the crosshair color, such as "Blue".</param>
    /// <param name="isXAxisDateTime"><c>true</c> if the X axis holds dates and times; otherwise, <c>false</c>.</param>
    /// <param name="coordinatesObs">The stream of pointer positions that updates the label text, or null for none.</param>
    public Crosshair_UI(
        WpfPlot plot,
        (string? Name, int Axis) data,
        string color,
        bool isXAxisDateTime,
        IObservable<Coordinates>? coordinatesObs)
        : this(plot, data, color, isXAxisDateTime, true, false, coordinatesObs)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class.
    /// Manual scaling is off and no pointer stream is used.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The item name and Y-axis index. The constructor uses only the name.</param>
    /// <param name="color">The name of the crosshair color, such as "Blue".</param>
    /// <param name="isXAxisDateTime"><c>true</c> if the X axis holds dates and times; otherwise, <c>false</c>.</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    public Crosshair_UI(
        WpfPlot plot,
        (string? Name, int Axis) data,
        string color,
        bool isXAxisDateTime,
        bool autoscale)
        : this(plot, data, color, isXAxisDateTime, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class. No pointer stream is used.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The item name and Y-axis index. The constructor uses only the name.</param>
    /// <param name="color">The name of the crosshair color, such as "Blue".</param>
    /// <param name="isXAxisDateTime"><c>true</c> if the X axis holds dates and times; otherwise, <c>false</c>.</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <param name="manualscale"><c>true</c> to enable manual scaling; otherwise, <c>false</c>.</param>
    public Crosshair_UI(
        WpfPlot plot,
        (string? Name, int Axis) data,
        string color,
        bool isXAxisDateTime,
        bool autoscale,
        bool manualscale)
        : this(plot, data, color, isXAxisDateTime, autoscale, manualscale, null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class. You choose the scaling settings and the pointer stream.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The item name and Y-axis index. The constructor uses only the name.</param>
    /// <param name="color">The name of the crosshair color, such as "Blue".</param>
    /// <param name="isXAxisDateTime"><c>true</c> if the X axis holds dates and times; otherwise, <c>false</c>.</param>
    /// <param name="autoscale"><c>true</c> to enable automatic scaling; otherwise, <c>false</c>.</param>
    /// <param name="manualscale"><c>true</c> to enable manual scaling; otherwise, <c>false</c>.</param>
    /// <param name="coordinatesObs">The stream of pointer positions that updates the label text, or null for none.</param>
    public Crosshair_UI(
        WpfPlot plot,
        (string? Name, int Axis) data,
        string color,
        bool isXAxisDateTime,
        bool autoscale,
        bool manualscale,
        IObservable<Coordinates>? coordinatesObs)
        : this(plot, data, color, CreateOptions(isXAxisDateTime, autoscale, manualscale, coordinatesObs))
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Crosshair_UI"/> class. It reads the settings from a set of options and adds the crosshair to the plot.
    /// If the X axis holds dates and a pointer stream is given, the crosshair starts at the current local time. Otherwise it starts at X position 0.</summary>
    /// <param name="plot">The plot control that shows the crosshair.</param>
    /// <param name="data">The item name and Y-axis index. The constructor uses only the name.</param>
    /// <param name="color">The name of the crosshair color, such as "Blue".</param>
    /// <param name="options">The scaling, X-axis, pointer stream and clock settings. A null clock means the system clock.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    public Crosshair_UI(
        WpfPlot plot,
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

    /// <summary>Gets or sets the WPF plot control that shows the crosshair.</summary>
    public WpfPlot Plot { get; set; }

    /// <summary>Gets or sets the subscription to the pointer coordinate stream, or null if there is none.</summary>
    /// <remarks>Dispose the subscription to stop coordinate updates and release its resources.</remarks>
    public IDisposable? MouseCoordinatesObs { get; set; }

    /// <summary>Gets or sets the crosshair shown on the plot, or null if none has been created.</summary>
    public Crosshair? PlotLine { get; set; }

    /// <summary>Adds a draggable crosshair in the given color at position (0, 0), and stores it in <see cref="PlotLine"/>.</summary>
    /// <param name="color">The name of the color for the crosshair lines and the horizontal line label. It must be a valid system color name.</param>
    /// <remarks>The crosshair consists of horizontal and vertical lines that can be dragged by the user. Both
    /// lines display a label with a customizable background color. If an invalid color name is provided, the crosshair
    /// may not display as intended.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CreateCrosshair(string color) => CreateCrosshair(color, 0.0);

    /// <summary>Adds a draggable crosshair in the given color at an X position and Y position 0, and stores it in <see cref="PlotLine"/>.
    /// Both line labels show "Click and drag me" on a white background.</summary>
    /// <param name="color">The name of the color for the crosshair lines and the horizontal line label.</param>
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

    /// <summary>Releases unmanaged resources and, optionally, the chart settings and the pointer subscription.</summary>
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
        MouseCoordinatesObs?.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>Creates crosshair options from separate constructor arguments. The options use the system clock.</summary>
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
