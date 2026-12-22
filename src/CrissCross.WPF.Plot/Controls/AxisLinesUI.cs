// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>
/// Shows and manages an axis line on a WPF plot. An axis line is a horizontal or vertical straight line that crosses the plot.
/// You can set its appearance, and a data stream can move it while the program runs.
/// </summary>
/// <remarks>You can set the line pattern, color, label text and Y-axis index.
/// This class runs only on Windows. Dispose of the object to stop its data stream subscription.
/// Updates from a data stream are applied on the main user interface thread.</remarks>
[System.Diagnostics.DebuggerDisplay("AxisLinesUI: {Plot}")]
[SupportedOSPlatform("windows")]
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

    /// <summary>The appearance and state settings of the line, such as color, width, name and paused state.</summary>
    [Reactive]
    private ChartObjects _chartSettings = new();

    /// <summary>The line direction, either "Horizontal" or "Vertical".</summary>
    [Reactive]
    private string _lineOrientation;

    /// <summary>The zero-based index of the Y axis that the line uses.</summary>
    [Reactive]
    private int _axis;

    /// <summary>The text of the line label. It is applied when the line is created.</summary>
    [Reactive]
    private string _labelText;

    /// <summary>The dash pattern of the line. It is applied when a horizontal line is created.</summary>
    [Reactive]
    private LinePattern _linePattern1;

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class.
    /// It adds a horizontal line at position 0 on Y axis 0, in blue, with the label "---". The data stream then moves the line.</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="observable">The stream of line updates. Items with an empty name or a null position are ignored.</param>
    /// <param name="linePattern">The dash pattern of the line.</param>
    public AxisLinesUI(
        WpfPlot plot,
        IObservable<(string? Name, double? Position)> observable,
        LinePattern linePattern)
        : this(plot, observable, linePattern, DefaultOrientation)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a moving line on Y axis 0, in blue, with the label "---".</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="observable">The stream of line updates. Items with an empty name or a null position are ignored.</param>
    /// <param name="linePattern">The dash pattern of the line. Only a horizontal line uses it.</param>
    /// <param name="orientation">The line direction, "Horizontal" or "Vertical", with matching letter case. Any other value creates no line.</param>
    public AxisLinesUI(
        WpfPlot plot,
        IObservable<(string? Name, double? Position)> observable,
        LinePattern linePattern,
        string orientation)
        : this(plot, observable, linePattern, orientation, 0)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a moving line in blue, with the label "---".</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="observable">The stream of line updates. Items with an empty name or a null position are ignored.</param>
    /// <param name="linePattern">The dash pattern of the line. Only a horizontal line uses it.</param>
    /// <param name="orientation">The line direction, "Horizontal" or "Vertical", with matching letter case. Any other value creates no line.</param>
    /// <param name="axis">The zero-based index of the Y axis that the line uses.</param>
    public AxisLinesUI(
        WpfPlot plot,
        IObservable<(string? Name, double? Position)> observable,
        LinePattern linePattern,
        string orientation,
        int axis)
        : this(plot, observable, linePattern, orientation, axis, DefaultColor)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a moving line with the label "---".</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="observable">The stream of line updates. Items with an empty name or a null position are ignored.</param>
    /// <param name="linePattern">The dash pattern of the line. Only a horizontal line uses it.</param>
    /// <param name="orientation">The line direction, "Horizontal" or "Vertical", with matching letter case. Any other value creates no line.</param>
    /// <param name="axis">The zero-based index of the Y axis that the line uses.</param>
    /// <param name="color">The name of the line color, such as "Blue". An unknown name gives a transparent color.</param>
    public AxisLinesUI(
        WpfPlot plot,
        IObservable<(string? Name, double? Position)> observable,
        LinePattern linePattern,
        string orientation,
        int axis,
        string color)
        : this(plot, observable, linePattern, orientation, axis, color, DefaultText)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a line at position 0 and lets the data stream move it.</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="observable">The stream of line updates. Items with an empty name or a null position are ignored.</param>
    /// <param name="linePattern">The dash pattern of the line. Only a horizontal line uses it.</param>
    /// <param name="orientation">The line direction, "Horizontal" or "Vertical", with matching letter case. Any other value creates no line.</param>
    /// <param name="axis">The zero-based index of the Y axis that the line uses.</param>
    /// <param name="color">The name of the line color, such as "Blue". An unknown name gives a transparent color.</param>
    /// <param name="text">The text of the line label.</param>
    public AxisLinesUI(
        WpfPlot plot,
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

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a fixed horizontal line on Y axis 0, in blue, with the label "---".</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="position">The Y value, in plot coordinates, where the line is drawn.</param>
    /// <param name="linePattern">The dash pattern of the line.</param>
    public AxisLinesUI(WpfPlot plot, double position, in LinePattern linePattern)
        : this(plot, position, in linePattern, DefaultOrientation)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a fixed line on Y axis 0, in blue, with the label "---".</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="position">The position in plot coordinates: a Y value for a horizontal line, or an X value for a vertical line.</param>
    /// <param name="linePattern">The dash pattern of the line. Only a horizontal line uses it.</param>
    /// <param name="type">The line direction, "Horizontal" or "Vertical", with matching letter case. Any other value creates no line.</param>
    public AxisLinesUI(WpfPlot plot, double position, in LinePattern linePattern, string type)
        : this(plot, position, in linePattern, type, 0)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a fixed line in blue, with the label "---".</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="position">The position in plot coordinates: a Y value for a horizontal line, or an X value for a vertical line.</param>
    /// <param name="linePattern">The dash pattern of the line. Only a horizontal line uses it.</param>
    /// <param name="type">The line direction, "Horizontal" or "Vertical", with matching letter case. Any other value creates no line.</param>
    /// <param name="axis">The zero-based index of the Y axis that the line uses.</param>
    public AxisLinesUI(WpfPlot plot, double position, in LinePattern linePattern, string type, int axis)
        : this(plot, position, in linePattern, type, axis, DefaultColor)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a fixed line with the label "---".</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="position">The position in plot coordinates: a Y value for a horizontal line, or an X value for a vertical line.</param>
    /// <param name="linePattern">The dash pattern of the line. Only a horizontal line uses it.</param>
    /// <param name="type">The line direction, "Horizontal" or "Vertical", with matching letter case. Any other value creates no line.</param>
    /// <param name="axis">The zero-based index of the Y axis that the line uses.</param>
    /// <param name="color">The name of the line color, such as "Blue". An unknown name gives a transparent color.</param>
    public AxisLinesUI(WpfPlot plot, double position, in LinePattern linePattern, string type, int axis, string color)
        : this(plot, position, in linePattern, type, axis, color, DefaultText)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="AxisLinesUI"/> class. It adds a fixed line at the given position.</summary>
    /// <param name="plot">The plot control that shows the line.</param>
    /// <param name="position">The position in plot coordinates: a Y value for a horizontal line, or an X value for a vertical line.</param>
    /// <param name="linePattern">The dash pattern of the line. Only a horizontal line uses it.</param>
    /// <param name="type">The line direction, "Horizontal" or "Vertical", with matching letter case. Any other value creates no line.</param>
    /// <param name="axis">The zero-based index of the Y axis that the line uses.</param>
    /// <param name="color">The name of the line color, such as "Blue". An unknown name gives a transparent color.</param>
    /// <param name="text">The text of the line label.</param>
    public AxisLinesUI(
        WpfPlot plot,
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

    /// <summary>Gets or sets the WPF plot control that shows the line.</summary>
    /// <remarks>Setting a new value replaces the stored plot control. It does not move an existing line to the new control.</remarks>
    public WpfPlot Plot { get; set; }

    /// <summary>Gets or sets the line object on the plot, which holds its position, color, width and style.</summary>
    /// <remarks>Change this object to change the appearance of the line. The value is <see langword="null"/> if no line has been created,
    /// for example when the orientation is not recognised.</remarks>
    public AxisLine? AxisLine { get; set; }

    /// <summary>Adds a vertical line to the plot at X position 0, and stores it in <see cref="AxisLine"/>.</summary>
    /// <remarks>The current chart settings give the color and width. The line shows the text in the LabelText property.</remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void CreateVerticalLine() => CreateVerticalLine(0.0);

    /// <summary>Adds a vertical line to the plot at the given position, and stores it in <see cref="AxisLine"/>.</summary>
    /// <param name="position">The X value, in plot coordinates, where the line is drawn.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void CreateVerticalLine(double position)
    {
        var color = CrissCross.Plot.Color.FromColor(System.Drawing.Color.FromName(ChartSettings.Color!));
        AxisLine = Plot.Plot.Add.VerticalLine(x: position, width: (float)ChartSettings.LineWidth, color: color);
        AxisLine.LabelText = LabelText;
        AxisLine.LinePattern = LinePattern1;
    }

    /// <summary>Adds a horizontal line to the plot at Y position 0, and stores it in <see cref="AxisLine"/>.</summary>
    /// <remarks>The current chart settings give the color and width. The label uses the LabelText property and is centred.
    /// The LinePattern1 property gives the dash pattern. Use this method to mark a value or limit on the plot.</remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void CreateHorizontalLine() => CreateHorizontalLine(0.0);

    /// <summary>Adds a horizontal line to the plot at the given position, and stores it in <see cref="AxisLine"/>.</summary>
    /// <param name="position">The Y value, in plot coordinates, where the line is drawn.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void CreateHorizontalLine(double position)
    {
        var color = CrissCross.Plot.Color.FromColor(System.Drawing.Color.FromName(ChartSettings.Color!));
        AxisLine = Plot.Plot.Add.HorizontalLine(y: position, width: (float)ChartSettings.LineWidth, color: color);
        AxisLine.LabelText = LabelText;
        AxisLine.LabelAlignment = Alignment.MiddleCenter;
        AxisLine.LinePattern = LinePattern1;
    }

    /// <summary>Subscribes to a data stream that moves the line and renames it.</summary>
    /// <param name="observable">The stream of names and positions. Items with an empty name or a null position are ignored.</param>
    /// <remarks>The plot is refreshed after each move unless the chart settings are paused. Each call adds another subscription.
    /// Disposing this object ends the subscriptions. A line must exist before the stream sends a valid item.</remarks>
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

    /// <summary>Releases unmanaged resources and, optionally, managed resources such as the chart settings.</summary>
    /// <param name="disposing"><c>true</c> to release managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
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
