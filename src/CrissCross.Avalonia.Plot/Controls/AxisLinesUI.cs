// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>
/// Provides UI functionality for displaying and managing axis lines on an Avalonia plot, supporting both horizontal and
/// vertical orientations with customizable appearance and reactive updates.
/// </summary>
/// <remarks>AxisLinesUI enables dynamic creation and updating of axis lines on a AvaPlot, allowing integration
/// with observable data sources for real-time position changes. The class supports customization of line style, color,
/// label text, and axis selection. It is intended for use on cross-platform desktops and manages resources appropriately
/// through disposal. Thread safety is considered when updating UI elements via observables.</remarks>
[System.Diagnostics.DebuggerDisplay("AxisLinesUI: {Plot}")]
public partial class AxisLinesUI : RxObject
{
    /// <summary>The default axis-line orientation.</summary>
    private const string DefaultOrientation = HorizontalOrientation;

    /// <summary>The horizontal axis-line orientation.</summary>
    private const string HorizontalOrientation = "Horizontal";

    /// <summary>The vertical axis-line orientation.</summary>
    private const string VerticalOrientation = "Vertical";

    /// <summary>The default axis-line color.</summary>
    private const string DefaultColor = "Blue";

    /// <summary>The default axis-line label.</summary>
    private const string DefaultText = "---";

    /// <summary>The appearance and state of the line, such as its color, width, name and paused state.</summary>
    [Reactive]
    private ChartObjects _chartSettings = new();

    /// <summary>The line orientation. The supported values are <c>Horizontal</c> and <c>Vertical</c>.</summary>
    [Reactive]
    private string _lineOrientation;

    /// <summary>The zero-based index of the Y axis that the line belongs to.</summary>
    [Reactive]
    private int _axis;

    /// <summary>The text shown on the line label.</summary>
    [Reactive]
    private string _labelText;

    /// <summary>The dash pattern of the line. Only horizontal lines use it.</summary>
    [Reactive]
    private LinePattern _linePattern1;

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class.
    /// It adds a horizontal line at 0 and moves it when <paramref name="observable"/> sends a new value. The line uses axis 0, the color Blue and the label <c>---</c>.</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="observable">The stream of line names and positions. Values with an empty name or a <see langword="null"/> position are ignored.</param>
    /// <param name="linePattern">The dash pattern of the line.</param>
    public AxisLinesUI(
        AvaPlot plot,
        IObservable<(string? Name, double? Position)> observable,
        LinePattern linePattern)
        : this(plot, observable, linePattern, DefaultOrientation)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a live line on axis 0 with the color Blue and the label <c>---</c>.</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="observable">The stream of line names and positions. Values with an empty name or a <see langword="null"/> position are ignored.</param>
    /// <param name="linePattern">The dash pattern of a horizontal line.</param>
    /// <param name="orientation"><c>Horizontal</c> or <c>Vertical</c>. Any other value creates no line.</param>
    public AxisLinesUI(
        AvaPlot plot,
        IObservable<(string? Name, double? Position)> observable,
        LinePattern linePattern,
        string orientation)
        : this(plot, observable, linePattern, orientation, 0)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a live line with the color Blue and the label <c>---</c>.</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="observable">The stream of line names and positions. Values with an empty name or a <see langword="null"/> position are ignored.</param>
    /// <param name="linePattern">The dash pattern of a horizontal line.</param>
    /// <param name="orientation"><c>Horizontal</c> or <c>Vertical</c>. Any other value creates no line.</param>
    /// <param name="axis">The zero-based index of the Y axis for the line.</param>
    public AxisLinesUI(
        AvaPlot plot,
        IObservable<(string? Name, double? Position)> observable,
        LinePattern linePattern,
        string orientation,
        int axis)
        : this(plot, observable, linePattern, orientation, axis, DefaultColor)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a live line with the label <c>---</c>.</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="observable">The stream of line names and positions. Values with an empty name or a <see langword="null"/> position are ignored.</param>
    /// <param name="linePattern">The dash pattern of a horizontal line.</param>
    /// <param name="orientation"><c>Horizontal</c> or <c>Vertical</c>. Any other value creates no line.</param>
    /// <param name="axis">The zero-based index of the Y axis for the line.</param>
    /// <param name="color">The name of a system color for the line, such as <c>Red</c>.</param>
    public AxisLinesUI(
        AvaPlot plot,
        IObservable<(string? Name, double? Position)> observable,
        LinePattern linePattern,
        string orientation,
        int axis,
        string color)
        : this(plot, observable, linePattern, orientation, axis, color, DefaultText)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class.
    /// It adds a line at 0, then moves and renames it when <paramref name="observable"/> sends a value. The chart refreshes unless the line is paused.</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="observable">The stream of line names and positions. Values with an empty name or a <see langword="null"/> position are ignored.</param>
    /// <param name="linePattern">The dash pattern of a horizontal line.</param>
    /// <param name="orientation"><c>Horizontal</c> or <c>Vertical</c>. Any other value creates no line.</param>
    /// <param name="axis">The zero-based index of the Y axis for the line.</param>
    /// <param name="color">The name of a system color for the line, such as <c>Red</c>.</param>
    /// <param name="text">The text shown on the line label.</param>
    public AxisLinesUI(
        AvaPlot plot,
        IObservable<(string? Name, double? Position)> observable,
        LinePattern linePattern,
        string orientation,
        int axis,
        string color,
        string text)
    {
        LineOrientation = orientation;
        LinePattern1 = linePattern;
        Plot = plot;
        Axis = axis;
        ChartSettings.Color = color;
        LabelText = text;

        if (orientation == HorizontalOrientation)
        {
            CreateHorizontalLine();
            UpdateAxisLineSubscription(observable);
        }
        else if (orientation == VerticalOrientation)
        {
            CreateVerticalLine();
            UpdateAxisLineSubscription(observable);
        }
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class.
    /// It adds a fixed horizontal line on axis 0 with the color Blue and the label <c>---</c>.</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="position">The Y coordinate of the line, in plot units.</param>
    /// <param name="linePattern">The dash pattern of the line.</param>
    public AxisLinesUI(AvaPlot plot, double position, in LinePattern linePattern)
        : this(plot, position, in linePattern, DefaultOrientation)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a fixed line on axis 0 with the color Blue and the label <c>---</c>.</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="position">The Y coordinate of a horizontal line or the X coordinate of a vertical line, in plot units.</param>
    /// <param name="linePattern">The dash pattern of a horizontal line.</param>
    /// <param name="type">The orientation, <c>Horizontal</c> or <c>Vertical</c>. Any other value creates no line.</param>
    public AxisLinesUI(AvaPlot plot, double position, in LinePattern linePattern, string type)
        : this(plot, position, in linePattern, type, 0)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a fixed line with the color Blue and the label <c>---</c>.</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="position">The Y coordinate of a horizontal line or the X coordinate of a vertical line, in plot units.</param>
    /// <param name="linePattern">The dash pattern of a horizontal line.</param>
    /// <param name="type">The orientation, <c>Horizontal</c> or <c>Vertical</c>. Any other value creates no line.</param>
    /// <param name="axis">The zero-based index of the Y axis for the line.</param>
    public AxisLinesUI(AvaPlot plot, double position, in LinePattern linePattern, string type, int axis)
        : this(plot, position, in linePattern, type, axis, DefaultColor)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a fixed line with the label <c>---</c>.</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="position">The Y coordinate of a horizontal line or the X coordinate of a vertical line, in plot units.</param>
    /// <param name="linePattern">The dash pattern of a horizontal line.</param>
    /// <param name="type">The orientation, <c>Horizontal</c> or <c>Vertical</c>. Any other value creates no line.</param>
    /// <param name="axis">The zero-based index of the Y axis for the line.</param>
    /// <param name="color">The name of a system color for the line, such as <c>Red</c>.</param>
    public AxisLinesUI(AvaPlot plot, double position, in LinePattern linePattern, string type, int axis, string color)
        : this(plot, position, in linePattern, type, axis, color, DefaultText)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a line at a fixed position.</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="position">The Y coordinate of a horizontal line or the X coordinate of a vertical line, in plot units.</param>
    /// <param name="linePattern">The dash pattern of a horizontal line.</param>
    /// <param name="type">The orientation, <c>Horizontal</c> or <c>Vertical</c>. Any other value creates no line.</param>
    /// <param name="axis">The zero-based index of the Y axis for the line.</param>
    /// <param name="color">The name of a system color for the line, such as <c>Red</c>.</param>
    /// <param name="text">The text shown on the line label.</param>
    public AxisLinesUI(
        AvaPlot plot,
        double position,
        in LinePattern linePattern,
        string type,
        int axis,
        string color,
        string text)
    {
        LineOrientation = type;
        LinePattern1 = linePattern;
        Plot = plot;
        Axis = axis;
        ChartSettings.Color = color;
        LabelText = text;

        if (type == HorizontalOrientation)
        {
            CreateHorizontalLine(position);
        }
        else if (type == VerticalOrientation)
        {
            CreateVerticalLine(position);
        }
    }

    /// <summary>Gets or sets the Avalonia plot control used to display graphical data within the application.</summary>
    /// <remarks>Assigning a new value to this property replaces the current plot control instance. This
    /// property is typically used to embed interactive plots in Avalonia user interfaces.</remarks>
    public AvaPlot Plot { get; set; }

    /// <summary>Gets or sets the visual properties of the axis line, such as color, thickness, and style.</summary>
    /// <remarks>Set this property to customize the appearance of the axis line in the chart. If the value is
    /// <see langword="null"/>, the axis line will not be displayed.</remarks>
    public AxisLine? AxisLine { get; set; }

    /// <summary>Adds a vertical line to the plot at the x-coordinate 0.</summary>
    /// <remarks>The line's appearance, including color and width, is determined by the current chart
    /// settings. The line will display the label text specified by the LabelText property.</remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void CreateVerticalLine() => CreateVerticalLine(0.0);

    /// <summary>Adds a vertical line to the plot at the specified position.</summary>
    /// <param name="position">The x-coordinate at which to place the vertical line.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void CreateVerticalLine(double position)
    {
        var color = CrissCross.Plot.Color.FromColor(System.Drawing.Color.FromName(ChartSettings.Color!));
        AxisLine = Plot.Plot.Add.VerticalLine(x: position, width: (float)ChartSettings.LineWidth, color: color);
        AxisLine.LabelText = LabelText;
        AxisLine.LinePattern = LinePattern1;
    }

    /// <summary>Adds a horizontal line to the plot at the vertical position 0.</summary>
    /// <remarks>The line's appearance, including color, width, label text, and alignment, is determined by
    /// the current chart settings. Use this method to highlight a specific value or threshold on the plot.</remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void CreateHorizontalLine() => CreateHorizontalLine(0.0);

    /// <summary>Adds a horizontal line to the plot at the specified vertical position.</summary>
    /// <param name="position">The vertical position, in plot coordinates, where the horizontal line will be
    /// drawn.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void CreateHorizontalLine(double position)
    {
        var color = CrissCross.Plot.Color.FromColor(System.Drawing.Color.FromName(ChartSettings.Color!));
        AxisLine = Plot.Plot.Add.HorizontalLine(y: position, width: (float)ChartSettings.LineWidth, color: color);
        AxisLine.LabelText = LabelText;
        AxisLine.LabelAlignment = Alignment.MiddleCenter;
        AxisLine.LinePattern = LinePattern1;
    }

    /// <summary>
    /// Subscribes to a stream that moves and renames the current axis line. Updates are applied on the main thread, and the chart refreshes unless the line is paused.
    /// A line must exist before a value arrives. Earlier subscriptions stay active until this object is disposed.
    /// </summary>
    /// <param name="observable">The stream of line names and positions. Values with an empty name or a <see langword="null"/> position are ignored.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void UpdateAxisLineSubscription(IObservable<(string? Name, double? Position)> observable) =>
        observable
            .SubscribeOn(RxSchedulers.TaskpoolScheduler) // Procesa en un hilo de fondo
            .ObserveOn(RxSchedulers.MainThreadScheduler) // Actualiza la UI en el hilo principal
            .SubscribeSynchronized(Plot.Plot, data =>
            {
                // CHECKS
                if (string.IsNullOrEmpty(data.Name) || data.Position is null)
                {
                    return;
                }

                AxisLine!.Position = (double)data.Position;

                // UPDATE IF IS NOT PAUSED
                if (!ChartSettings.IsPaused)
                {
                    Plot.Refresh();
                }

                // UPDATE NAME
                ChartSettings.ItemName = data.Name;
            })
            .DisposeWith(Disposables);

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><see langword="true"/> to also dispose the chart settings; otherwise, <see langword="false"/>.</param>
    protected override void Dispose(bool disposing)
    {
        if (!disposing)
        {
            base.Dispose(disposing);
            return;
        }

        _chartSettings.Dispose();
        base.Dispose(disposing);
    }
}
