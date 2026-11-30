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
/// Displays and manages a horizontal or vertical axis line on a <see cref="MauiPlot"/>. The line can stay at a fixed position
/// or follow position updates from an observable.
/// </summary>
/// <remarks>You can set the line pattern, color, label text and axis number. The class is intended for use on cross-platform
/// desktops. Position updates from an observable are applied on the main thread. Dispose of the instance to release its
/// resources.</remarks>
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

    /// <summary>The appearance settings of the axis line, such as color, line width, name and paused state.</summary>
    [Reactive]
    private ChartObjects _chartSettings = new();

    /// <summary>The orientation of the line, either "Horizontal" or "Vertical".</summary>
    [Reactive]
    private string _lineOrientation;

    /// <summary>The axis number given to the constructor. This class stores it but does not use it to draw the line.</summary>
    [Reactive]
    private int _axis;

    /// <summary>The text of the label on the axis line.</summary>
    [Reactive]
    private string _labelText;

    /// <summary>The pattern of the line, such as solid or dashed. Only horizontal lines apply it.</summary>
    [Reactive]
    private LinePattern _linePattern1;

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class.
    /// It adds a horizontal blue line with the label "---" at position 0, and moves the line when the observable sends data.</summary>
    /// <param name="plot">The plot that receives the line.</param>
    /// <param name="observable">The source of names and positions. Items with an empty name or a null position are ignored.</param>
    /// <param name="linePattern">The pattern of the line.</param>
    public AxisLinesUI(
        MauiPlot plot,
        IObservable<(string? Name, double? Position)> observable,
        LinePattern linePattern)
        : this(plot, observable, linePattern, DefaultOrientation)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class.
    /// It adds a blue line with the label "---" and moves it when the observable sends data.</summary>
    /// <param name="plot">The plot that receives the line.</param>
    /// <param name="observable">The source of names and positions. Items with an empty name or a null position are ignored.</param>
    /// <param name="linePattern">The pattern of the line. Only horizontal lines apply it.</param>
    /// <param name="orientation">"Horizontal" or "Vertical", with that exact case. Any other value creates no line.</param>
    public AxisLinesUI(
        MauiPlot plot,
        IObservable<(string? Name, double? Position)> observable,
        LinePattern linePattern,
        string orientation)
        : this(plot, observable, linePattern, orientation, 0)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class.
    /// It adds a blue line with the label "---" and moves it when the observable sends data.</summary>
    /// <param name="plot">The plot that receives the line.</param>
    /// <param name="observable">The source of names and positions. Items with an empty name or a null position are ignored.</param>
    /// <param name="linePattern">The pattern of the line. Only horizontal lines apply it.</param>
    /// <param name="orientation">"Horizontal" or "Vertical", with that exact case. Any other value creates no line.</param>
    /// <param name="axis">The axis number to store in <c>Axis</c>.</param>
    public AxisLinesUI(
        MauiPlot plot,
        IObservable<(string? Name, double? Position)> observable,
        LinePattern linePattern,
        string orientation,
        int axis)
        : this(plot, observable, linePattern, orientation, axis, DefaultColor)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class.
    /// It adds a line with the label "---" and moves it when the observable sends data.</summary>
    /// <param name="plot">The plot that receives the line.</param>
    /// <param name="observable">The source of names and positions. Items with an empty name or a null position are ignored.</param>
    /// <param name="linePattern">The pattern of the line. Only horizontal lines apply it.</param>
    /// <param name="orientation">"Horizontal" or "Vertical", with that exact case. Any other value creates no line.</param>
    /// <param name="axis">The axis number to store in <c>Axis</c>.</param>
    /// <param name="color">The name of a system color for the line, such as "Red".</param>
    public AxisLinesUI(
        MauiPlot plot,
        IObservable<(string? Name, double? Position)> observable,
        LinePattern linePattern,
        string orientation,
        int axis,
        string color)
        : this(plot, observable, linePattern, orientation, axis, color, DefaultText)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class.
    /// It adds a line at position 0 and moves it when the observable sends data.</summary>
    /// <param name="plot">The plot that receives the line.</param>
    /// <param name="observable">The source of names and positions. Items with an empty name or a null position are ignored.</param>
    /// <param name="linePattern">The pattern of the line. Only horizontal lines apply it.</param>
    /// <param name="orientation">"Horizontal" or "Vertical", with that exact case. Any other value creates no line.</param>
    /// <param name="axis">The axis number to store in <c>Axis</c>.</param>
    /// <param name="color">The name of a system color for the line, such as "Red".</param>
    /// <param name="text">The label text of the line.</param>
    public AxisLinesUI(
        MauiPlot plot,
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
    /// It adds a horizontal blue line with the label "---" at a fixed position.</summary>
    /// <param name="plot">The plot that receives the line.</param>
    /// <param name="position">The Y coordinate of the line, in plot units.</param>
    /// <param name="linePattern">The pattern of the line.</param>
    public AxisLinesUI(MauiPlot plot, double position, in LinePattern linePattern)
        : this(plot, position, in linePattern, DefaultOrientation)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class.
    /// It adds a blue line with the label "---" at a fixed position.</summary>
    /// <param name="plot">The plot that receives the line.</param>
    /// <param name="position">The coordinate of the line: Y for a horizontal line, X for a vertical line.</param>
    /// <param name="linePattern">The pattern of the line. Only horizontal lines apply it.</param>
    /// <param name="type">The orientation, "Horizontal" or "Vertical", with that exact case. Any other value creates no line.</param>
    public AxisLinesUI(MauiPlot plot, double position, in LinePattern linePattern, string type)
        : this(plot, position, in linePattern, type, 0)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class.
    /// It adds a blue line with the label "---" at a fixed position.</summary>
    /// <param name="plot">The plot that receives the line.</param>
    /// <param name="position">The coordinate of the line: Y for a horizontal line, X for a vertical line.</param>
    /// <param name="linePattern">The pattern of the line. Only horizontal lines apply it.</param>
    /// <param name="type">The orientation, "Horizontal" or "Vertical", with that exact case. Any other value creates no line.</param>
    /// <param name="axis">The axis number to store in <c>Axis</c>.</param>
    public AxisLinesUI(MauiPlot plot, double position, in LinePattern linePattern, string type, int axis)
        : this(plot, position, in linePattern, type, axis, DefaultColor)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class.
    /// It adds a line with the label "---" at a fixed position.</summary>
    /// <param name="plot">The plot that receives the line.</param>
    /// <param name="position">The coordinate of the line: Y for a horizontal line, X for a vertical line.</param>
    /// <param name="linePattern">The pattern of the line. Only horizontal lines apply it.</param>
    /// <param name="type">The orientation, "Horizontal" or "Vertical", with that exact case. Any other value creates no line.</param>
    /// <param name="axis">The axis number to store in <c>Axis</c>.</param>
    /// <param name="color">The name of a system color for the line, such as "Red".</param>
    public AxisLinesUI(MauiPlot plot, double position, in LinePattern linePattern, string type, int axis, string color)
        : this(plot, position, in linePattern, type, axis, color, DefaultText)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class.
    /// It adds a line at a fixed position.</summary>
    /// <param name="plot">The plot that receives the line.</param>
    /// <param name="position">The coordinate of the line: Y for a horizontal line, X for a vertical line.</param>
    /// <param name="linePattern">The pattern of the line. Only horizontal lines apply it.</param>
    /// <param name="type">The orientation, "Horizontal" or "Vertical", with that exact case. Any other value creates no line.</param>
    /// <param name="axis">The axis number to store in <c>Axis</c>.</param>
    /// <param name="color">The name of a system color for the line, such as "Red".</param>
    /// <param name="text">The label text of the line.</param>
    public AxisLinesUI(
        MauiPlot plot,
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

    /// <summary>Gets or sets the MAUI plot control used to display graphical data within the application.</summary>
    /// <remarks>Assigning a new value to this property replaces the current plot control instance. This
    /// property is typically used to embed interactive plots in MAUI user interfaces.</remarks>
    public MauiPlot Plot { get; set; }

    /// <summary>Gets or sets the visual properties of the axis line, such as color, thickness, and style.</summary>
    /// <remarks>Set properties on this object to customize the appearance of the axis line in the chart. The value is
    /// <see langword="null"/> when no line has been created. Setting the property to null does not remove a line from the plot.</remarks>
    public AxisLine? AxisLine { get; set; }

    /// <summary>Adds a vertical line to the plot at x-coordinate 0.</summary>
    /// <remarks>The line's appearance, including color and width, is determined by the current chart
    /// settings. The line will display the label text specified by the LabelText property.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CreateVerticalLine() => CreateVerticalLine(0.0);

    /// <summary>Adds a vertical line to the plot at the specified position.</summary>
    /// <param name="position">The x-coordinate at which to place the vertical line.</param>
    public void CreateVerticalLine(double position)
    {
        var color = CrissCross.Plot.Color.FromColor(System.Drawing.Color.FromName(ChartSettings.Color!));
        AxisLine = Plot.Plot.Add.VerticalLine(x: position, width: (float)ChartSettings.LineWidth, color: color);
        AxisLine.LabelText = LabelText;
    }

    /// <summary>Adds a horizontal line to the plot at y-coordinate 0.</summary>
    /// <remarks>The chart settings set the color and width. <c>LabelText</c> sets the label, which is centred, and
    /// <c>LinePattern1</c> sets the pattern. Use this method to highlight a specific value or threshold on the plot.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CreateHorizontalLine() => CreateHorizontalLine(0.0);

    /// <summary>Adds a horizontal line to the plot at the specified vertical position.</summary>
    /// <param name="position">The vertical position, in plot coordinates, where the horizontal line will be
    /// drawn.</param>
    public void CreateHorizontalLine(double position)
    {
        var color = CrissCross.Plot.Color.FromColor(System.Drawing.Color.FromName(ChartSettings.Color!));
        AxisLine = Plot.Plot.Add.HorizontalLine(y: position, width: (float)ChartSettings.LineWidth, color: color);
        AxisLine.LabelText = LabelText;
        AxisLine.LabelAlignment = Alignment.MiddleCenter;
        AxisLine.LinePattern = LinePattern1;
    }

    /// <summary>Subscribes to position updates and applies each one to the axis line on the main thread.
    /// The plot is refreshed unless the chart settings are paused. A line must exist before data arrives.</summary>
    /// <param name="observable">The source of names and positions. Items with an empty name or a null position are ignored.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void UpdateAxisLineSubscription(IObservable<(string? Name, double? Position)> observable) =>
        observable
            .SubscribeOn(RxSchedulers.TaskpoolScheduler) // Procesa en un hilo de fondo
            .ObserveOn(RxSchedulers.MainThreadScheduler) // Actualiza la UI en el hilo principal
            .Subscribe(data =>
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

    /// <summary>Releases the resources of the axis line, including its chart settings.</summary>
    /// <param name="disposing"><c>true</c> to release managed resources; otherwise, <c>false</c>.</param>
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
