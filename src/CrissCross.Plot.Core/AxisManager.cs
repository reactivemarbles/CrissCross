// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.Grids;

namespace CrissCross.Plot;

/// <summary>
/// Manages the axes, grids, panels, limits, scaling and axis links of a plot. A panel is an item that takes up space on one side of the data area.
/// </summary>
[System.Diagnostics.DebuggerDisplay("AxisManager: {AutoScaler}")]
[System.Diagnostics.CodeAnalysis.SuppressMessage(
    "RoslynCommonAnalyzers",
    "SST1201",
    Justification = "Existing member layout is part of the established source shape; reordering would add churn without changing behavior.")]
public class AxisManager
{
    /// <summary>The default horizontal margin fraction.</summary>
    private const double DefaultHorizontalMargin = 0.1;

    /// <summary>The default vertical margin fraction.</summary>
    private const double DefaultVerticalMargin = 0.15;

    /// <summary>The default left margin fraction.</summary>
    private const double DefaultLeftMargin = 0.05;

    /// <summary>The default right margin fraction.</summary>
    private const double DefaultRightMargin = 0.05;

    /// <summary>The default bottom margin fraction.</summary>
    private const double DefaultBottomMargin = 0.07;

    /// <summary>The default top margin fraction.</summary>
    private const double DefaultTopMargin = 0.07;

    /// <summary>The default zoom fraction.</summary>
    private const double DefaultZoom = 1.0;

    /// <summary>The zoom fraction at the invalid boundary.</summary>
    private const double InvalidZoom = 0;

    /// <summary>The minimum pixel size for the bottom axis.</summary>
    private const float BottomAxisMinimumSize = 50;

    /// <summary>The margin fraction used for tight margins.</summary>
    private const double NoMargin = 0;

    /// <summary>The validation message used for invalid zoom fractions.</summary>
    private const string ZoomFractionErrorMessage = "zoom fraction must be >= 0";

    /// <summary>The plot managed by this instance.</summary>
    private readonly Plot _plot;

    /// <summary>Rules for updating axes of other plots when this plot's axis limits change.</summary>
    private readonly List<LinkedAxisRule> _linkedAxisRules = [];

    /// <summary>Initializes a new instance of the <see cref="AxisManager"/> class. It adds bottom, left, top and right axes, and a grid that uses the bottom and left axes.</summary>
    /// <param name="plot">The plot whose axes will be managed.</param>
    public AxisManager(Plot plot)
    {
        _plot = plot;

        // setup the default primary X and Y axes
        IXAxis primaryHorizontalAxis = new BottomAxis();
        IYAxis primaryVerticalAxis = new LeftAxis();
        XAxes.Add(primaryHorizontalAxis);
        YAxes.Add(primaryVerticalAxis);

        // add a secondary axes with no label to get right side ticks and padding
        IXAxis secondaryHorizontalAxis = new TopAxis();
        IYAxis secondaryVerticalAxis = new RightAxis();
        XAxes.Add(secondaryHorizontalAxis);
        YAxes.Add(secondaryVerticalAxis);

        // setup the default grid with the primary axes
        DefaultGrid = new(primaryHorizontalAxis, primaryVerticalAxis);
    }

    /// <summary>The default action for continuous autoscaling. It autoscales the axes of the plot being rendered.</summary>
    /// <param name="renderPack">The data for the current render, which holds the plot.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DefaultContinuousAutoscaleAction(RenderPack renderPack) => renderPack.Plot.Axes.AutoScale();

    /// <summary>Determines whether the supplied sequence contains no plottables.</summary>
    /// <param name="plottables">The plottables to inspect.</param>
    /// <returns><see langword="true"/> if the sequence contains no plottables; otherwise, <see langword="false"/>.</returns>
    private static bool HasNoPlottables(IEnumerable<IPlottable> plottables)
    {
        var enumerator = plottables.GetEnumerator();
        try
        {
            return !enumerator.MoveNext();
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    /// <summary>Returns the supplied plottables that belong to this plot.</summary>
    /// <param name="plottables">The plottables to filter.</param>
    /// <returns>An array containing plottables owned by this plot.</returns>
    private IPlottable[] GetPlottablesInPlot(IEnumerable<IPlottable> plottables)
    {
        List<IPlottable> result = [];
        foreach (var plottable in plottables)
        {
            if (_plot.PlottableList.Contains(plottable))
            {
                result.Add(plottable);
            }
        }

        return [.. result];
    }

    /// <summary>
    /// Gets or sets the object that decides the axis limits, including the space around the data, when <see cref="AutoScale(bool?, bool?)"/> is called.
    /// The default is a <see cref="AutoScalers.FractionalAutoScaler"/>.
    /// </summary>
    public IAutoScaler AutoScaler { get; set; } = new AutoScalers.FractionalAutoScaler();

    /// <summary>Gets the primary horizontal axis above the plot, which is the first axis on the top edge.</summary>
    /// <exception cref="InvalidOperationException">The plot has no top axis.</exception>
    public IXAxis Top
    {
        get
        {
            foreach (var axis in XAxes)
            {
                if (axis.Edge == Edge.Top)
                {
                    return axis;
                }
            }

            throw new InvalidOperationException("No top axis has been added to the plot.");
        }
    }

    /// <summary>Gets the panel that shows the plot title.</summary>
    public Panels.TitlePanel Title { get; } = new();

    /// <summary>Gets horizontal axes.</summary>
    internal List<IXAxis> XAxes { get; } = [];

    /// <summary>Gets vertical axes.</summary>
    internal List<IYAxis> YAxes { get; } = [];

    /// <summary>Gets the added panels. Each takes up space on one side of the data area, like a color bar.</summary>
    internal List<IPanel> Panels { get; } = [];

    /// <summary>Gets all axes of the plot.</summary>
    /// <returns>A new collection with the horizontal axes followed by the vertical axes.</returns>
    public IEnumerable<IAxis> GetAxes() => [.. XAxes, .. YAxes];

    /// <summary>Gets all axes on one edge of the plot.</summary>
    /// <param name="edge">The side of the plot to search.</param>
    /// <returns>A new collection of the axes on that edge. It is empty when there are none.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "Performance",
        "PSH1100",
        Justification = "The explicit iteration constructs a compatibility-preserving result array without an intermediate LINQ sequence.")]
    public IEnumerable<IAxis> GetAxes(Edge edge)
    {
        List<IAxis> axes = [];
        foreach (var axis in GetAxes())
        {
            if (axis.Edge == edge)
            {
                axes.Add(axis);
            }
        }

        return axes;
    }

    /// <summary>Gets all horizontal (X) axes.</summary>
    /// <returns>The manager's own list of horizontal axes, so it reflects later changes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1024", Justification = "GetXAxes is an established public method API and changing it to a property would be a breaking API change.")]
    public IEnumerable<IXAxis> GetXAxes() => XAxes;

    /// <summary>Gets all vertical (Y) axes.</summary>
    /// <returns>The manager's own list of vertical axes, so it reflects later changes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1024", Justification = "GetYAxes is an established public method API and changing it to a property would be a breaking API change.")]
    public IEnumerable<IYAxis> GetYAxes() => YAxes;

    /// <summary>Gets everything that takes up space around the data area.</summary>
    /// <returns>A new array with all axes, then the added panels, then the title panel.</returns>
    public IPanel[] GetPanels() => [.. GetAxes(), .. Panels, Title];

    /// <summary>Gets the primary horizontal axis below the plot, which is the first axis on the bottom edge.</summary>
    /// <exception cref="InvalidOperationException">The plot has no bottom axis.</exception>
    public IXAxis Bottom
    {
        get
        {
            foreach (var axis in XAxes)
            {
                if (axis.Edge == Edge.Bottom)
                {
                    return axis;
                }
            }

            throw new InvalidOperationException("No bottom axis has been added to the plot.");
        }
    }

    /// <summary>Gets the primary vertical axis to the left of the plot, which is the first axis on the left edge.</summary>
    /// <exception cref="InvalidOperationException">The plot has no left axis.</exception>
    public IYAxis Left
    {
        get
        {
            foreach (var axis in YAxes)
            {
                if (axis.Edge == Edge.Left)
                {
                    return axis;
                }
            }

            throw new InvalidOperationException("No left axis has been added to the plot.");
        }
    }

    /// <summary>Gets the primary vertical axis to the right of the plot, which is the first axis on the right edge.</summary>
    /// <exception cref="InvalidOperationException">The plot has no right axis.</exception>
    public IYAxis Right
    {
        get
        {
            foreach (var axis in YAxes)
            {
                if (axis.Edge == Edge.Right)
                {
                    return axis;
                }
            }

            throw new InvalidOperationException("No right axis has been added to the plot.");
        }
    }

    /// <summary>Gets a value indicating whether the limits of the bottom and left axes have been set, by hand or by autoscaling.</summary>
    /// <exception cref="InvalidOperationException">The plot has no bottom axis or no left axis.</exception>
    public bool LimitsHaveBeenSet => Bottom.Range.HasBeenSet && Left.Range.HasBeenSet;

    /// <summary>
    /// Gets or sets the standard grid that is added when a Plot is created.
    /// Users can achieve custom grid functionality by disabling the visibility
    /// of this grid and adding their own classes to the List of <see cref="CustomGrids"/>.
    /// </summary>
    public DefaultGrid DefaultGrid { get; set; }

    /// <summary>Gets the list of custom grids. If you use it, you will usually want to hide the default grid.</summary>
    public List<IGrid> CustomGrids { get; } = [];

    /// <summary>Gets a new list holding the <see cref="DefaultGrid"/> followed by all <see cref="CustomGrids"/>.</summary>
    public List<IGrid> AllGrids => [DefaultGrid, .. CustomGrids];

    /// <summary>Gets rules that are applied before each render.</summary>
    public List<IAxisRule> Rules { get; } = [];

    /// <summary>
    /// Gets or sets a value indicating whether <see cref="ContinuousAutoscaleAction"/> runs at the start of each render. By default that action autoscales the plot.
    /// This can slow down plots with a very large number of data points. The default is <see langword="false"/>.
    /// </summary>
    public bool ContinuouslyAutoscale { get; set; }

    /// <summary>
    /// Gets or sets the action that runs before each frame is rendered when <see cref="ContinuouslyAutoscale"/> is <see langword="true"/>.
    /// Assign your own function to change how continuous autoscaling works.
    /// </summary>
    public Action<RenderPack> ContinuousAutoscaleAction { get; set; } = DefaultContinuousAutoscaleAction;

    /// <summary>Applies one color to the label, tick labels, tick marks and frame of all axes, and to the title text.</summary>
    /// <param name="color">The color to apply.</param>
    public void Color(Color color)
    {
        foreach (var iaxis in _plot.Axes.GetAxes())
        {
            if (iaxis is AxisBase axis)
            {
                axis.Color(color);
            }
        }

        _plot.Axes.Title.Label.ForeColor = color;
    }

    /// <summary>Applies one color to the label, tick labels, tick marks and frame of one axis. It also applies the color to the title text.</summary>
    /// <param name="axis">The axis to color.</param>
    /// <param name="color">The color to apply.</param>
    public void Color(IAxis axis, Color color)
    {
        if (axis is AxisBase ab)
        {
            ab.Color(color);
        }

        _plot.Axes.Title.Label.ForeColor = color;
    }

    /// <summary>Shows or hides the frame line on every axis.</summary>
    /// <param name="enable"><see langword="true"/> to show the frame lines; <see langword="false"/> to hide them.</param>
    public void Frame(bool enable)
    {
        foreach (var iaxis in _plot.Axes.GetAxes())
        {
            if (iaxis is AxisBase axis)
            {
                axis.FrameLineStyle.IsVisible = enable;
            }
        }
    }

    /// <summary>Sets the thickness of the frame line on every axis.</summary>
    /// <param name="width">The line width in pixels.</param>
    public void FrameWidth(float width)
    {
        foreach (var iaxis in _plot.Axes.GetAxes())
        {
            if (iaxis is AxisBase axis)
            {
                axis.FrameLineStyle.Width = width;
            }
        }
    }

    /// <summary>Sets the color of the frame line on every axis.</summary>
    /// <param name="color">The frame line color.</param>
    public void FrameColor(Color color)
    {
        foreach (var iaxis in _plot.Axes.GetAxes())
        {
            if (iaxis is AxisBase axis)
            {
                axis.FrameLineStyle.Color = color;
            }
        }
    }

    /// <summary>Removes all axes on one edge of the plot.</summary>
    /// <param name="edge">The side of the plot to clear.</param>
    public void Remove(Edge edge)
    {
        foreach (var axis in GetAxes(edge))
        {
            if (axis is IXAxis xAxis)
            {
                _ = _plot.Axes.XAxes.Remove(xAxis);
            }

            if (axis is IYAxis yAxis)
            {
                _ = _plot.Axes.YAxes.Remove(yAxis);
            }
        }
    }

    /// <summary>Removes an axis from the plot. Does nothing if the plot does not have the axis.</summary>
    /// <param name="axis">The axis to remove.</param>
    public void Remove(IAxis axis)
    {
        for (int index = XAxes.Count - 1; index >= 0; index--)
        {
            if (XAxes[index] == axis)
            {
                XAxes.RemoveAt(index);
            }
        }

        for (int index = YAxes.Count - 1; index >= 0; index--)
        {
            if (YAxes[index] == axis)
            {
                YAxes.RemoveAt(index);
            }
        }
    }

    /// <summary>Removes an added panel. Does nothing if the panel was not added.</summary>
    /// <param name="panel">The panel to remove.</param>
    public void Remove(IPanel panel) => _ = Panels.Remove(panel);

    /// <summary>Adds a panel to the plot.</summary>
    /// <param name="panel">The panel to add.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddPanel(IPanel panel) => Panels.Add(panel);

    /// <summary>
    /// Replaces all bottom axes with one new date and time axis. The default grid and every plottable with a horizontal axis move to the new axis.
    /// The plot is then autoscaled.
    /// </summary>
    /// <returns>The new date and time axis.</returns>
    public DateTimeXAxis DateTimeTicksBottom()
    {
        // remove all bottom axes
        _plot.Axes.Remove(Edge.Bottom);

        // create a new bottom axis and add it
        DateTimeXAxis dateAxis = new();
        _plot.Axes.XAxes.Add(dateAxis);

        // setup the grid to use the new bottom axis
        _plot.Axes.DefaultGrid.XAxis = dateAxis;

        // update plottables to use the new axis
        foreach (var plottable in _plot.GetPlottables())
        {
            if (plottable.Axes.XAxis is not null)
            {
                plottable.Axes.XAxis = dateAxis;
            }
        }

        // autoscale the new axis to fit data already on the plot
        AutoScale();

        return dateAxis;
    }

    /// <summary>
    /// Replaces all bottom axes with one new number axis. The default grid and every plottable with a horizontal axis move to the new axis.
    /// The plot is then autoscaled.
    /// </summary>
    /// <returns>The new number axis.</returns>
    public BottomAxis NumericTicksBottom()
    {
        // remove all bottom axes
        _plot.Axes.Remove(Edge.Bottom);

        // create a new bottom axis and add it
        BottomAxis numericAxis = new();
        _plot.Axes.XAxes.Add(numericAxis);

        // setup the grid to use the new bottom axis
        _plot.Axes.DefaultGrid.XAxis = numericAxis;

        // update plottables to use the new axis
        foreach (var plottable in _plot.GetPlottables())
        {
            if (plottable.Axes.XAxis is not null)
            {
                plottable.Axes.XAxis = numericAxis;
            }
        }

        // autoscale the new axis to fit data already on the plot
        AutoScale();

        return numericAxis;
    }

    /// <summary>
    /// Turns on multiplier notation for an axis. Multiplier notation shows shorter tick labels plus one label with the shared multiplier.
    /// It replaces the axis tick generator and updates the labels before each render.
    /// </summary>
    /// <param name="axis">The axis that will use multiplier notation.</param>
    /// <returns>The label that shows the multiplier. A second call for the same axis returns the existing label.</returns>
    public Plottables.TickModifierLabel SetupMultiplierNotation(IAxis axis)
    {
        // ignore multiple requests to setup multiplier notation on the same axis
        foreach (var existing in _plot.GetPlottables<Plottables.TickModifierLabel>())
        {
            if (existing.Axes.XAxis == axis || existing.Axes.YAxis == axis)
            {
                return existing;
            }
        }

        // use a custom tick formatter to create properly sized placeholder tick labels
        TickGenerators.NumericAutomatic tickGen = new();
        axis.TickGenerator = tickGen;
        tickGen.LabelFormatter = static (x) => "-00.00";

        // create tick modifier labels and add them to the plot
        Plottables.TickModifierLabel tickModifier = new(axis);
        _ = _plot.Add.Plottable(tickModifier);

        // add extra space on the bottom to make room for the label
        if (axis is BottomAxis)
        {
            axis.MinimumSize = BottomAxisMinimumSize;
        }

        // add a pre-render hook to modify tick labels just before each render
        _plot.RenderManager.RenderStarting += (s, e) => tickModifier.UpdateTickLabels();

        return tickModifier;
    }

    /// <summary>Adds a vertical axis to the plot.</summary>
    /// <param name="axis">The vertical axis to add.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddYAxis(IYAxis axis) => YAxes.Add(axis);

    /// <summary>Adds a horizontal axis to the plot.</summary>
    /// <param name="axis">The horizontal axis to add.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddXAxis(IXAxis axis) => XAxes.Add(axis);

    /// <summary>Creates a new left axis and adds it to the plot.</summary>
    /// <returns>The new left axis.</returns>
    public LeftAxis AddLeftAxis()
    {
        LeftAxis axis = new();
        YAxes.Add(axis);
        return axis;
    }

    /// <summary>Adds the given axis to the left side of the plot.</summary>
    /// <param name="axis">The left axis to add.</param>
    /// <exception cref="InvalidOperationException">The edge of the axis is not the left edge.</exception>
    public void AddLeftAxis(IYAxis axis)
    {
        if (axis.Edge != Edge.Left)
        {
            throw new InvalidOperationException("The given axis is not a Left axis");
        }

        YAxes.Add(axis);
    }

    /// <summary>Creates a new right axis and adds it to the plot.</summary>
    /// <returns>The new right axis.</returns>
    public RightAxis AddRightAxis()
    {
        RightAxis axis = new();
        YAxes.Add(axis);
        return axis;
    }

    /// <summary>Adds the given axis to the right side of the plot.</summary>
    /// <param name="axis">The right axis to add.</param>
    /// <exception cref="InvalidOperationException">The edge of the axis is not the right edge.</exception>
    public void AddRightAxis(IYAxis axis)
    {
        if (axis.Edge != Edge.Right)
        {
            throw new InvalidOperationException("The given axis is not a Right axis");
        }

        YAxes.Add(axis);
    }

    /// <summary>Creates a new bottom axis and adds it to the plot.</summary>
    /// <returns>The new bottom axis.</returns>
    public BottomAxis AddBottomAxis()
    {
        BottomAxis axis = new();
        XAxes.Add(axis);
        return axis;
    }

    /// <summary>Adds the given axis to the bottom side of the plot.</summary>
    /// <param name="axis">The bottom axis to add.</param>
    /// <exception cref="InvalidOperationException">The edge of the axis is not the bottom edge.</exception>
    public void AddBottomAxis(IXAxis axis)
    {
        if (axis.Edge != Edge.Bottom)
        {
            throw new InvalidOperationException("The given axis is not a Bottom axis");
        }

        XAxes.Add(axis);
    }

    /// <summary>Creates a new top axis and adds it to the plot.</summary>
    /// <returns>The new top axis.</returns>
    public TopAxis AddTopAxis()
    {
        TopAxis axis = new();
        XAxes.Add(axis);
        return axis;
    }

    /// <summary>Adds the given axis to the top side of the plot.</summary>
    /// <param name="axis">The top axis to add.</param>
    /// <exception cref="InvalidOperationException">The edge of the axis is not the top edge.</exception>
    public void AddTopAxis(IXAxis axis)
    {
        if (axis.Edge != Edge.Top)
        {
            throw new InvalidOperationException("The given axis is not a Top axis");
        }

        XAxes.Add(axis);
    }

    /// <summary>Sets horizontal limits for an axis. A left value above the right value reverses the axis and sets the autoscaler to keep it reversed.</summary>
    /// <param name="left">The minimum horizontal limit.</param>
    /// <param name="right">The maximum horizontal limit.</param>
    /// <param name="xAxis">The horizontal axis whose limits will be changed.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis is an established public parameter name and is retained for named-argument compatibility.")]
    public void SetLimitsX(double left, double right, IXAxis xAxis)
    {
        xAxis.Min = left;
        xAxis.Max = right;
        if (!xAxis.Range.HasBeenSet)
        {
            return;
        }

        AutoScaler.InvertedX = left > right;
    }

    /// <summary>Sets horizontal limits for the default bottom axis.</summary>
    /// <param name="left">The minimum horizontal limit.</param>
    /// <param name="right">The maximum horizontal limit.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsX(double left, double right) => SetLimitsX(left, right, Bottom);

    /// <summary>Sets horizontal limits from a rectangular coordinate range.</summary>
    /// <param name="limits">The coordinate limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsX(CoordinateRect limits) => SetLimitsX(limits.Left, limits.Right, Bottom);

    /// <summary>Sets horizontal limits from an axis-limit value.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsX(AxisLimits limits) => SetLimitsX(limits.Left, limits.Right);

    /// <summary>Sets horizontal limits for the specified axis from an axis-limit value.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    /// <param name="xAxis">The horizontal axis whose limits will be changed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis is an established public parameter name and is retained for named-argument compatibility.")]
    public void SetLimitsX(AxisLimits limits, IXAxis xAxis) => SetLimitsX(limits.Left, limits.Right, xAxis);

    /// <summary>Sets vertical limits for an axis. A bottom value above the top value reverses the axis and sets the autoscaler to keep it reversed.</summary>
    /// <param name="bottom">The minimum vertical limit.</param>
    /// <param name="top">The maximum vertical limit.</param>
    /// <param name="yAxis">The vertical axis whose limits will be changed.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "yAxis is an established public parameter name and is retained for named-argument compatibility.")]
    public void SetLimitsY(double bottom, double top, IYAxis yAxis)
    {
        yAxis.Min = bottom;
        yAxis.Max = top;

        if (!yAxis.Range.HasBeenSet)
        {
            return;
        }

        AutoScaler.InvertedY = bottom > top;
    }

    /// <summary>Sets vertical limits for the default left axis.</summary>
    /// <param name="bottom">The minimum vertical limit.</param>
    /// <param name="top">The maximum vertical limit.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsY(double bottom, double top) => SetLimitsY(bottom, top, Left);

    /// <summary>Sets vertical limits from a rectangular coordinate range.</summary>
    /// <param name="limits">The coordinate limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsY(CoordinateRect limits) => SetLimitsY(limits.Bottom, limits.Top, Left);

    /// <summary>Sets vertical limits from an axis-limit value.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsY(AxisLimits limits) => SetLimitsY(limits.Bottom, limits.Top);

    /// <summary>Sets vertical limits for the specified axis from an axis-limit value.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    /// <param name="yAxis">The vertical axis whose limits will be changed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "yAxis is an established public parameter name and is retained for named-argument compatibility.")]
    public void SetLimitsY(AxisLimits limits, IYAxis yAxis) => SetLimitsY(limits.Bottom, limits.Top, yAxis);

    /// <summary>Sets all default axis limits.</summary>
    /// <param name="left">The minimum horizontal limit.</param>
    /// <param name="right">The maximum horizontal limit.</param>
    /// <param name="bottom">The minimum vertical limit.</param>
    /// <param name="top">The maximum vertical limit.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "Left, right, bottom, and top are established public parameter names retained for compatibility.")]
    public void SetLimits(double left, double right, double bottom, double top)
    {
        SetLimitsX(left, right, Bottom);
        SetLimitsY(bottom, top, Left);
    }

    /// <summary>Sets limits for the specified horizontal and vertical axes.</summary>
    /// <param name="left">The minimum horizontal limit.</param>
    /// <param name="right">The maximum horizontal limit.</param>
    /// <param name="bottom">The minimum vertical limit.</param>
    /// <param name="top">The maximum vertical limit.</param>
    /// <param name="xAxis">The horizontal axis whose limits will be changed.</param>
    /// <param name="yAxis">The vertical axis whose limits will be changed.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis and yAxis are established public parameter names retained for named-argument compatibility.")]
    public void SetLimits(double left, double right, double bottom, double top, IXAxis xAxis, IYAxis yAxis)
    {
        SetLimitsX(left, right, xAxis);
        SetLimitsY(bottom, top, yAxis);
    }

    /// <summary>Sets limits on the bottom and left axes. Each limit that you leave out keeps its current value.</summary>
    /// <param name="left">The minimum horizontal limit, or <see langword="null"/> to keep the current value.</param>
    /// <param name="right">The maximum horizontal limit, or <see langword="null"/> to keep the current value.</param>
    /// <param name="bottom">The minimum vertical limit, or <see langword="null"/> to keep the current value.</param>
    /// <param name="top">The maximum vertical limit, or <see langword="null"/> to keep the current value.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional nullable limits are part of the established public API; removing them would break source compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "Left, right, bottom, and top are established public named-argument identifiers.")]
    public void SetLimits(double? left = null, double? right = null, double? bottom = null, double? top = null)
    {
        SetLimitsX(left ?? Bottom.Min, right ?? Bottom.Max);
        SetLimitsY(bottom ?? Left.Min, top ?? Left.Max);
    }

    /// <summary>Sets all default axis limits from a rectangular coordinate range.</summary>
    /// <param name="rect">The rectangular coordinate range.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimits(CoordinateRect rect) => SetLimits(rect.Left, rect.Right, rect.Bottom, rect.Top);

    /// <summary>Sets the default axis limits.</summary>
    /// <param name="limits">The limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimits(AxisLimits limits) => SetLimits(limits, Bottom, Left);

    /// <summary>Sets limits for the specified horizontal and vertical axes.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    /// <param name="xAxis">The horizontal axis whose limits will be changed.</param>
    /// <param name="yAxis">The vertical axis whose limits will be changed.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis and yAxis are established public parameter names retained for named-argument compatibility.")]
    public void SetLimits(AxisLimits limits, IXAxis xAxis, IYAxis yAxis)
    {
        SetLimitsX(limits.Left, limits.Right, xAxis);
        SetLimitsY(limits.Bottom, limits.Top, yAxis);
    }

    /// <summary>Sets default axis limits from horizontal and vertical coordinate ranges.</summary>
    /// <param name="xRange">The horizontal coordinate range.</param>
    /// <param name="yRange">The vertical coordinate range.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xRange and yRange are established public parameter names retained for named-argument compatibility.")]
    public void SetLimits(CoordinateRange xRange, CoordinateRange yRange)
    {
        AxisLimits limits = new(xRange.Min, xRange.Max, yRange.Min, yRange.Max);
        SetLimits(limits);
    }

    /// <summary>Sets the bottom axis so that values go down from left to right. It autoscales first if the limits have not been set.</summary>
    public void InvertX()
    {
        if (!LimitsHaveBeenSet)
        {
            AutoScale();
        }

        var limits = GetLimits();
        var horizontalMin = Math.Min(limits.Left, limits.Right);
        var horizontalMax = Math.Max(limits.Left, limits.Right);
        SetLimitsX(horizontalMax, horizontalMin);
    }

    /// <summary>Sets the bottom axis so that values go up from left to right. It autoscales first if the limits have not been set.</summary>
    public void RectifyX()
    {
        if (!LimitsHaveBeenSet)
        {
            AutoScale();
        }

        var limits = GetLimits();
        var horizontalMin = Math.Min(limits.Left, limits.Right);
        var horizontalMax = Math.Max(limits.Left, limits.Right);
        SetLimitsX(horizontalMin, horizontalMax);
    }

    /// <summary>Sets the left axis so that values go down from bottom to top. It autoscales first if the limits have not been set.</summary>
    public void InvertY()
    {
        if (!LimitsHaveBeenSet)
        {
            AutoScale();
        }

        var limits = GetLimits();
        var verticalMin = Math.Min(limits.Bottom, limits.Top);
        var verticalMax = Math.Max(limits.Bottom, limits.Top);
        SetLimitsY(verticalMax, verticalMin);
    }

    /// <summary>Sets the left axis so that values go up from bottom to top. It autoscales first if the limits have not been set.</summary>
    public void RectifyY()
    {
        if (!LimitsHaveBeenSet)
        {
            AutoScale();
        }

        var limits = GetLimits();
        var verticalMin = Math.Min(limits.Bottom, limits.Top);
        var verticalMax = Math.Max(limits.Bottom, limits.Top);
        SetLimitsY(verticalMin, verticalMax);
    }

    /// <summary>Gets the current limits of the bottom and left axes.</summary>
    /// <returns>The current limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetLimits() => GetLimits(Bottom, Left);

    /// <summary>Returns the 2D axis limits for the given horizontal and vertical axes.</summary>
    /// <param name="xAxis">The horizontal axis.</param>
    /// <param name="yAxis">The vertical axis.</param>
    /// <returns>The axis limits for the given axes.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis and yAxis are established public named-argument identifiers.")]
    public AxisLimits GetLimits(IXAxis xAxis, IYAxis yAxis) => new(xAxis.Min, xAxis.Max, yAxis.Min, yAxis.Max);

    /// <summary>Gets the current limits of a pair of horizontal and vertical axes.</summary>
    /// <param name="axes">The object that holds the two axes.</param>
    /// <returns>The current limits of the two axes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetLimits(IAxes axes) => GetLimits(axes.XAxis, axes.YAxis);

    /// <summary>Gets the limits of the data of all plottables that use both the bottom and left axes. No margins are added.</summary>
    /// <returns>The combined data limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetDataLimits() => GetDataLimits(_plot.Axes.Bottom, _plot.Axes.Left);

    /// <summary>Returns data limits for plottables using the given horizontal and vertical axes.</summary>
    /// <param name="xAxis">The horizontal axis.</param>
    /// <param name="yAxis">The vertical axis.</param>
    /// <returns>The combined data limits for matching plottables.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis and yAxis are established public named-argument identifiers.")]
    public AxisLimits GetDataLimits(IXAxis xAxis, IYAxis yAxis)
    {
        ExpandingAxisLimits expandingLimits = new();

        foreach (var plottable in _plot.PlottableList)
        {
            if (plottable.Axes.XAxis != xAxis || plottable.Axes.YAxis != yAxis)
            {
                continue;
            }

            expandingLimits.Expand(plottable.GetAxisLimits());
        }

        return expandingLimits.AxisLimits;
    }

    /// <summary>Gives the bottom axis to every plottable with no horizontal axis, and the left axis to every plottable with no vertical axis.</summary>
    public void ReplaceNullAxesWithDefaults()
    {
        foreach (var plottable in _plot.PlottableList)
        {
            plottable.Axes.XAxis ??= Bottom;

            plottable.Axes.YAxis ??= Left;
        }
    }

    /// <summary>Automatically scales all axes to fit the data in all plottables.</summary>
    /// <param name="invertX">Whether horizontal autoscaling should be inverted, or null to retain the current setting.</param>
    /// <param name="invertY">Whether vertical autoscaling should be inverted, or null to retain the current setting.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional inversion arguments are part of the established public API; removing them would break source compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "InvertX and invertY are established public named-argument identifiers.")]
    public void AutoScale(bool? invertX = null, bool? invertY = null)
    {
        ReplaceNullAxesWithDefaults();
        AutoScaler.InvertedX = invertX ?? AutoScaler.InvertedX;
        AutoScaler.InvertedY = invertY ?? AutoScaler.InvertedY;
        AutoScaler.AutoScaleAll(_plot.PlottableList);
    }

    /// <summary>Autoscales the specified axes to accommodate their plottable data.</summary>
    /// <param name="xAxis">The horizontal axis to scale.</param>
    /// <param name="yAxis">The vertical axis to scale.</param>
    /// <param name="horizontal">Whether to scale the horizontal axis.</param>
    /// <param name="vertical">Whether to scale the vertical axis.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional horizontal and vertical switches are part of the established public API; removing them would break source compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "Horizontal and vertical are established public named-argument identifiers.")]
    public void AutoScale(IXAxis xAxis, IYAxis yAxis, bool horizontal = true, bool vertical = true)
    {
        ReplaceNullAxesWithDefaults();

        var limits = AutoScaler.GetAxisLimits(_plot, xAxis, yAxis);

        if (horizontal)
        {
            SetLimitsX(limits.Left, limits.Right, xAxis);
        }

        if (!vertical)
        {
            return;
        }

        SetLimitsY(limits.Bottom, limits.Top, yAxis);
    }

    /// <summary>Sets the bottom and left axis limits to fit tightly around the data of some plottables. No margins are added.</summary>
    /// <param name="plottables">The plottables to fit. Those not on this plot are ignored. If the sequence is empty, nothing changes.</param>
    public void AutoScale(IEnumerable<IPlottable> plottables)
    {
        if (HasNoPlottables(plottables))
        {
            return;
        }

        ReplaceNullAxesWithDefaults();

        AxisLimits limits = new(GetPlottablesInPlot(plottables));
        SetLimits(limits);
    }

    /// <summary>Widens the bottom and left axis limits where needed to fit the data. The limits never shrink.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleExpand() => AutoScaleExpand(Bottom, Left);

    /// <summary>
    /// Calculates limits that fit the data on a pair of axes, and combines them with the current bottom and left axis limits.
    /// The combined limits are applied to the bottom and left axes.
    /// </summary>
    /// <param name="xAxis">The horizontal axis whose data is measured.</param>
    /// <param name="yAxis">The vertical axis whose data is measured.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis and yAxis are established public named-argument identifiers.")]
    public void AutoScaleExpand(IXAxis xAxis, IYAxis yAxis)
    {
        ReplaceNullAxesWithDefaults();
        var suggestedLimits = AutoScaler.GetAxisLimits(_plot, xAxis, yAxis);
        var currentLimits = GetLimits();

        ExpandingAxisLimits limits = new(currentLimits);
        limits.Expand(suggestedLimits);
        SetLimits(limits.AxisLimits);
    }

    /// <summary>
    /// Calculates limits that fit the data on a horizontal axis and the left axis, and combines them with the current bottom and left axis limits.
    /// Only the horizontal result is applied, to the bottom axis.
    /// </summary>
    /// <param name="xAxis">The horizontal axis whose data is measured.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis is an established public named-argument identifier.")]
    public void AutoScaleExpandX(IXAxis xAxis)
    {
        ReplaceNullAxesWithDefaults();
        var suggestedLimits = AutoScaler.GetAxisLimits(_plot, xAxis, Left);
        var currentLimits = GetLimits();

        ExpandingAxisLimits limits = new(currentLimits);
        limits.Expand(suggestedLimits);
        SetLimitsX(limits.AxisLimits);
    }

    /// <summary>Widens the bottom axis limits where needed to fit the data.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleExpandX() => AutoScaleExpandX(Bottom);

    /// <summary>
    /// Calculates limits that fit the data on the bottom axis and a vertical axis, and combines them with the current bottom and left axis limits.
    /// Only the vertical result is applied, to the left axis.
    /// </summary>
    /// <param name="yAxis">The vertical axis whose data is measured.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "yAxis is an established public named-argument identifier.")]
    public void AutoScaleExpandY(IYAxis yAxis)
    {
        ReplaceNullAxesWithDefaults();
        var suggestedLimits = AutoScaler.GetAxisLimits(_plot, Bottom, yAxis);
        var currentLimits = GetLimits();

        ExpandingAxisLimits limits = new(currentLimits);
        limits.Expand(suggestedLimits);
        SetLimitsY(limits.AxisLimits);
    }

    /// <summary>Widens the left axis limits where needed to fit the data.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleExpandY() => AutoScaleExpandY(Left);

    /// <summary>Autoscales the bottom axis to fit the data of the plottables that use the bottom and left axes.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleX() => AutoScaleX(Bottom);

    /// <summary>Autoscales a horizontal axis to fit the data of the plottables that use it together with the left axis.</summary>
    /// <param name="xAxis">The horizontal axis to scale.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "xAxis is an established public named-argument identifier.")]
    public void AutoScaleX(IXAxis xAxis)
    {
        ReplaceNullAxesWithDefaults();
        var limits = AutoScaler.GetAxisLimits(_plot, xAxis, Left);
        SetLimitsX(limits.Left, limits.Right, xAxis);
    }

    /// <summary>Sets the bottom axis limits to fit tightly around the data of some plottables. No margins are added.</summary>
    /// <param name="plottables">The plottables to fit. Those not on this plot are ignored. If the sequence is empty, nothing changes.</param>
    public void AutoScaleX(IEnumerable<IPlottable> plottables)
    {
        if (HasNoPlottables(plottables))
        {
            return;
        }

        ReplaceNullAxesWithDefaults();

        AxisLimits limits = new(GetPlottablesInPlot(plottables));
        SetLimitsX(limits);
    }

    /// <summary>Autoscales the left axis to fit the data of the plottables that use the bottom and left axes.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleY() => AutoScaleY(Left);

    /// <summary>Autoscales a vertical axis to fit the data of the plottables that use it together with the bottom axis.</summary>
    /// <param name="yAxis">The vertical axis to scale.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "yAxis is an established public named-argument identifier.")]
    public void AutoScaleY(IYAxis yAxis)
    {
        ReplaceNullAxesWithDefaults();
        var limits = AutoScaler.GetAxisLimits(_plot, Bottom, yAxis);
        SetLimitsY(limits.Bottom, limits.Top, yAxis);
    }

    /// <summary>Sets the left axis limits to fit tightly around the data of some plottables. No margins are added.</summary>
    /// <param name="plottables">The plottables to fit. Those not on this plot are ignored. If the sequence is empty, nothing changes.</param>
    public void AutoScaleY(IEnumerable<IPlottable> plottables)
    {
        if (HasNoPlottables(plottables))
        {
            return;
        }

        ReplaceNullAxesWithDefaults();

        AxisLimits limits = new(GetPlottablesInPlot(plottables));
        SetLimitsY(limits);
    }

    /// <summary>Pans (moves) all axis limits to follow a mouse drag between two pixel positions. Does nothing before the first render.</summary>
    /// <param name="mouseDown">The starting pixel position.</param>
    /// <param name="mouseUp">The ending pixel position.</param>
    public void Pan(Pixel mouseDown, Pixel mouseUp)
    {
        // at least one render is required before pixel panning is possible
        if (_plot.RenderManager.LastRender.Count == 0)
        {
            return;
        }

        // note that the plot axis limits move in the direction OPPOSITE to the mouse.
        // this line also flips the vertical orientation.
        PixelOffset offset = new(-(mouseUp.X - mouseDown.X), mouseUp.Y - mouseDown.Y);

        Pan(offset);
    }

    /// <summary>Pans (moves) all axis limits by a distance in pixels. Does nothing before the first render.</summary>
    /// <param name="offset">The horizontal and vertical distances in pixels.</param>
    public void Pan(PixelOffset offset)
    {
        // at least one render is required before pixel panning is possible
        if (_plot.RenderManager.LastRender.Count == 0)
        {
            return;
        }

        XAxes.ForEach(ax => ax.Range.Pan(ax.GetCoordinateDistance(offset.X, _plot.RenderManager.LastRender.DataRect)));
        YAxes.ForEach(ax => ax.Range.Pan(ax.GetCoordinateDistance(offset.Y, _plot.RenderManager.LastRender.DataRect)));
    }

    /// <summary>Pans (moves) all axis limits by a distance in axis units.</summary>
    /// <param name="distance">The amounts added to the limits of the horizontal and vertical axes.</param>
    public void Pan(CoordinateOffset distance)
    {
        XAxes.ForEach(x => x.Range.Pan(distance.X));
        YAxes.ForEach(x => x.Range.Pan(distance.Y));
    }

    /// <summary>Zooms all axes as if the user dragged with the right mouse button. Dragging right or up zooms in. Does nothing before the first render.</summary>
    /// <param name="px1">The starting pixel position.</param>
    /// <param name="px2">The ending pixel position.</param>
    public void Zoom(Pixel px1, Pixel px2)
    {
        // at least one render is required before pixel panning is possible
        if (_plot.RenderManager.LastRender.Count == 0)
        {
            return;
        }

        var pixelDeltaX = px2.X - px1.X;
        var pixelDeltaY = -(px2.Y - px1.Y);

        XAxes.ForEach(horizontalAxis => horizontalAxis.Range.ZoomMouseDelta(pixelDeltaX, _plot.LastRender.DataRect.Width));
        YAxes.ForEach(verticalAxis => verticalAxis.Range.ZoomMouseDelta(pixelDeltaY, _plot.LastRender.DataRect.Height));
    }

    /// <summary>Zooms all axes around a pixel position. Does nothing before the first render.</summary>
    /// <param name="px">The pixel position used as the zoom center.</param>
    /// <param name="fracX">The horizontal zoom fraction. Values above 1 zoom in and values between 0 and 1 zoom out.</param>
    /// <param name="fracY">The vertical zoom fraction. Values above 1 zoom in and values between 0 and 1 zoom out.</param>
    public void Zoom(Pixel px, double fracX, double fracY)
    {
        // at least one render is required before pixel panning is possible
        if (_plot.RenderManager.LastRender.Count == 0)
        {
            return;
        }

        XAxes.ForEach(horizontalAxis => horizontalAxis.Range.ZoomFrac(fracX, horizontalAxis.GetCoordinate(px.X, _plot.LastRender.DataRect)));
        YAxes.ForEach(verticalAxis => verticalAxis.Range.ZoomFrac(fracY, verticalAxis.GetCoordinate(px.Y, _plot.LastRender.DataRect)));
    }

    /// <summary>Zooms all axes around their centers. Fractions greater than one zoom in, and fractions less than one zoom out.</summary>
    /// <param name="fracX">The horizontal zoom fraction. The default is 1, which makes no change.</param>
    /// <param name="fracY">The vertical zoom fraction. The default is 1, which makes no change.</param>
    /// <exception cref="ArgumentException">A fraction is zero or less.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional zoom defaults are part of the established public API; removing them would break source compatibility.")]
    public void Zoom(double fracX = DefaultZoom, double fracY = DefaultZoom)
    {
        if (fracX <= InvalidZoom || fracY <= InvalidZoom)
        {
            throw new ArgumentException(ZoomFractionErrorMessage);
        }

        XAxes.ForEach(horizontalAxis => horizontalAxis.Range.ZoomFrac(fracX));
        YAxes.ForEach(verticalAxis => verticalAxis.Range.ZoomFrac(fracY));
    }

    /// <summary>Zooms all axes in around their centers. It works like <see cref="Zoom(double, double)"/>, so a fraction less than one zooms out.</summary>
    /// <param name="fracX">The horizontal zoom fraction. The default is 1, which makes no change.</param>
    /// <param name="fracY">The vertical zoom fraction. The default is 1, which makes no change.</param>
    /// <exception cref="ArgumentException">A fraction is zero or less.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional zoom defaults are part of the established public API; removing them would break source compatibility.")]
    public void ZoomIn(double fracX = DefaultZoom, double fracY = DefaultZoom)
    {
        if (fracX <= InvalidZoom || fracY <= InvalidZoom)
        {
            throw new ArgumentException(ZoomFractionErrorMessage);
        }

        Zoom(fracX, fracY);
    }

    /// <summary>Zooms all axes out around their centers by multiplying each axis span. A span is the distance between the two limits.</summary>
    /// <param name="x">The horizontal span multiplier. Values above 1 zoom out. The default is 1.</param>
    /// <param name="y">The vertical span multiplier. Values above 1 zoom out. The default is 1.</param>
    /// <exception cref="ArgumentException">A multiplier is zero or less.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional zoom-out defaults are part of the established public API; removing them would break source compatibility.")]
    public void ZoomOut(double x = DefaultZoom, double y = DefaultZoom)
    {
        if (x <= InvalidZoom || y <= InvalidZoom)
        {
            throw new ArgumentException(ZoomFractionErrorMessage);
        }

        XAxes.ForEach(horizontalAxis => horizontalAxis.Range.ZoomOut(x));
        YAxes.ForEach(verticalAxis => verticalAxis.Range.ZoomOut(y));
    }

    /// <summary>Zooms the horizontal axes out around their centers by multiplying each span. Vertical axes keep their span.</summary>
    /// <param name="x">The horizontal span multiplier. Values above 1 zoom out. The default is 1.</param>
    /// <exception cref="ArgumentException">The multiplier is zero or less.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional zoom-out defaults are part of the established public API; removing them would break source compatibility.")]
    public void ZoomOutX(double x = DefaultZoom)
    {
        if (x <= InvalidZoom)
        {
            throw new ArgumentException(ZoomFractionErrorMessage);
        }

        ZoomOut(x);
    }

    /// <summary>Zooms the vertical axes out around their centers by multiplying each span. Horizontal axes keep their span.</summary>
    /// <param name="y">The vertical span multiplier. Values above 1 zoom out. The default is 1.</param>
    /// <exception cref="ArgumentException">The multiplier is zero or less.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional zoom-out defaults are part of the established public API; removing them would break source compatibility.")]
    public void ZoomOutY(double y = DefaultZoom)
    {
        if (y <= InvalidZoom)
        {
            throw new ArgumentException(ZoomFractionErrorMessage);
        }

        ZoomOut(DefaultZoom, y);
    }

    /// <summary>Replaces <see cref="AutoScaler"/> with a default one, which restores the default margins, and then autoscales.</summary>
    public void Margins()
    {
        AutoScaler = new AutoScalers.FractionalAutoScaler();
        AutoScale();
    }

    /// <summary>
    /// Sets the empty space around the data used by <see cref="AutoScale(bool?, bool?)"/>, and then autoscales.
    /// Values are fractions of the data span, from 0 (tight fit) to 1 (a lot of space). Each value is split equally between two sides.
    /// </summary>
    /// <param name="horizontal">The total left and right margin fraction. The default is 0.1.</param>
    /// <param name="vertical">The total bottom and top margin fraction. The default is 0.15.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional margin defaults are part of the established public API; removing them would break source compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2319",
        Justification = "Callers may omit horizontal while specifying vertical by name; removing this default would break source compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "The horizontal and vertical parameter names are established public named-argument identifiers.")]
    public void Margins(double horizontal = DefaultHorizontalMargin, double vertical = DefaultVerticalMargin)
    {
        AutoScaler = new AutoScalers.FractionalAutoScaler(horizontal, vertical);
        AutoScale();
    }

    /// <summary>
    /// Sets the empty space on each side of the data used by <see cref="AutoScale(bool?, bool?)"/>, and then autoscales.
    /// Values are fractions of the data span, from 0 (tight fit) to 1 (a lot of space).
    /// </summary>
    /// <param name="left">The left margin fraction. The default is 0.05.</param>
    /// <param name="right">The right margin fraction. The default is 0.05.</param>
    /// <param name="bottom">The bottom margin fraction. The default is 0.07.</param>
    /// <param name="top">The top margin fraction. The default is 0.07.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional margin defaults are part of the established public API; removing them would break source compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2319",
        Justification = "Callers may omit left while specifying another margin by name; removing this default would break source compatibility.")]
    public void Margins(double left = DefaultLeftMargin, double right = DefaultRightMargin, double bottom = DefaultBottomMargin, double top = DefaultTopMargin)
    {
        AutoScaler = new AutoScalers.FractionalAutoScaler(left, right, bottom, top);
        AutoScale();
    }

    /// <summary>
    /// Sets the left and right empty space used by <see cref="AutoScale(bool?, bool?)"/>, and then autoscales.
    /// Values are fractions of the data span, from 0 (tight fit) to 1 (a lot of space).
    /// If <see cref="AutoScaler"/> is not a <see cref="AutoScalers.FractionalAutoScaler"/>, it is replaced and the vertical margin returns to its default.
    /// </summary>
    /// <param name="horizontal">The total left and right margin fraction. The default is 0.1.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional margin defaults are part of the established public API; removing them would break source compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "The horizontal parameter name is an established public named-argument identifier.")]
    public void MarginsX(double horizontal = DefaultHorizontalMargin)
    {
        if (AutoScaler is AutoScalers.FractionalAutoScaler scaler)
        {
            scaler.SetMarginsX(horizontal);
            AutoScale();
        }
        else
        {
            Margins(horizontal: horizontal);
        }
    }

    /// <summary>
    /// Sets the bottom and top empty space used by <see cref="AutoScale(bool?, bool?)"/>, and then autoscales.
    /// Values are fractions of the data span, from 0 (tight fit) to 1 (a lot of space).
    /// If <see cref="AutoScaler"/> is not a <see cref="AutoScalers.FractionalAutoScaler"/>, it is replaced and the horizontal margin returns to its default.
    /// </summary>
    /// <param name="vertical">The total bottom and top margin fraction. The default is 0.15.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional margin defaults are part of the established public API; removing them would break source compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "The vertical parameter name is an established public named-argument identifier.")]
    public void MarginsY(double vertical = DefaultVerticalMargin)
    {
        if (AutoScaler is AutoScalers.FractionalAutoScaler scaler)
        {
            scaler.SetMarginsY(vertical);
            AutoScale();
        }
        else
        {
            Margins(horizontal: DefaultHorizontalMargin, vertical: vertical);
        }
    }

    /// <summary>Sets all margins to zero and autoscales, so there is no space between the outer data points and the edge of the data area.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void TightMargins() => Margins(NoMargin, NoMargin);

    /// <summary>
    /// Adds a rule that gives one unit the same pixel length on the bottom and left axes. Circles then look like circles, not stretched ellipses.
    /// Without a plot control the rule zooms out to fit. With a plot control the rule keeps the horizontal limits.
    /// </summary>
    public void SquareUnits()
    {
        IAxisRule rule = _plot.PlotControl is null
            ? new AxisRules.SquareZoomOut(Bottom, Left) // best for console apps
            : new AxisRules.SquarePreserveX(Bottom, Left); // best for interactive apps

        Rules.Add(rule);
    }

    /// <summary>
    /// Turns square units on or off. Square units give one unit the same pixel length on both axes, so circles look like circles.
    /// Turning them off removes all square unit rules and autoscales.
    /// </summary>
    /// <param name="enable"><see langword="true"/> to turn square units on; <see langword="false"/> to turn them off.</param>
    public void SquareUnits(bool enable)
    {
        if (enable)
        {
            SquareUnits();
            return;
        }

        List<IAxisRule> rulesToRemove = [];
        foreach (var rule in Rules)
        {
            if (rule is AxisRules.SquareZoomOut or AxisRules.SquarePreserveX or AxisRules.SquarePreserveY)
            {
                rulesToRemove.Add(rule);
            }
        }

        foreach (var rule in rulesToRemove)
        {
            _ = Rules.Remove(rule);
        }

        AutoScale();
    }

    /// <summary>
    /// Sets visibility for all axes and title panels. Hiding all panels lets the data area extend
    /// to the figure's edges and hides the title; call <c>Plot.Title()</c> to restore it.
    /// </summary>
    /// <param name="hideAllPanels">Whether to hide every axis and the title panel.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "The optional hide-all-panels default is part of the established public API; removing it would break source compatibility.")]
    public void Frameless(bool hideAllPanels = true)
    {
        XAxes.ForEach(x => x.IsVisible = !hideAllPanels);
        YAxes.ForEach(x => x.IsVisible = !hideAllPanels);
        Title.IsVisible = !hideAllPanels;
    }

    /// <summary>Turns anti-aliasing (edge smoothing) on or off for axis frames, tick marks and default grid lines.</summary>
    /// <param name="enable"><see langword="true"/> to smooth the lines; otherwise, <see langword="false"/>.</param>
    public void AntiAlias(bool enable)
    {
        foreach (var candidate in GetAxes())
        {
            if (candidate is not AxisBase axis)
            {
                continue;
            }

            axis.FrameLineStyle.AntiAlias = enable;
            axis.MajorTickStyle.AntiAlias = enable;
            axis.MinorTickStyle.AntiAlias = enable;
        }

        // grid lines
        _plot.Grid.XAxisStyle.MajorLineStyle.AntiAlias = enable;
        _plot.Grid.XAxisStyle.MinorLineStyle.AntiAlias = enable;
        _plot.Grid.YAxisStyle.MajorLineStyle.AntiAlias = enable;
        _plot.Grid.YAxisStyle.MinorLineStyle.AntiAlias = enable;
    }

    /// <summary>
    /// Hairline mode causes lines to always render exactly 1 pixel wide regardless of <see cref="Plot.ScaleFactor"/>.
    /// This method controls hairline mode for all axis frames, tick marks and default grid lines.
    /// </summary>
    /// <param name="enable"><see langword="true"/> to turn hairline mode on; otherwise, <see langword="false"/>.</param>
    public void Hairline(bool enable)
    {
        foreach (var candidate in GetAxes())
        {
            if (candidate is not AxisBase axis)
            {
                continue;
            }

            axis.FrameLineStyle.Hairline = enable;
            axis.MajorTickStyle.Hairline = enable;
            axis.MinorTickStyle.Hairline = enable;
        }

        // grid lines
        _plot.Grid.XAxisStyle.MajorLineStyle.Hairline = enable;
        _plot.Grid.XAxisStyle.MinorLineStyle.Hairline = enable;
        _plot.Grid.YAxisStyle.MajorLineStyle.Hairline = enable;
        _plot.Grid.YAxisStyle.MinorLineStyle.Hairline = enable;
    }

    /// <summary>Adds a link to another plot's axis so its limits update when this plot's axis limits change.</summary>
    /// <param name="thisPlotAxis">The axis on this plot to link.</param>
    /// <param name="otherPlotAxis">The corresponding axis on the other plot.</param>
    /// <param name="otherPlot">The other plot.</param>
    /// <exception cref="InvalidOperationException"><paramref name="thisPlotAxis"/> is not an axis of this plot.</exception>
    public void Link(IAxis thisPlotAxis, IAxis otherPlotAxis, Plot otherPlot)
    {
        var axisBelongsToPlot = false;
        foreach (var axis in GetAxes())
        {
            if (axis != thisPlotAxis)
            {
                continue;
            }

            axisBelongsToPlot = true;
            break;
        }

        if (!axisBelongsToPlot)
        {
            throw new InvalidOperationException($"{nameof(thisPlotAxis)} must be an axis from this plot");
        }

        LinkedAxisRule rule = new(thisPlotAxis, otherPlotAxis, otherPlot);
        _linkedAxisRules.Add(rule);
    }

    /// <summary>Links the bottom and left axes to a plot control, so its axis limits update when this plot's axis limits change.</summary>
    /// <param name="target">The target plot control.</param>
    /// <param name="x">Whether to link the bottom axes. The default is <see langword="true"/>.</param>
    /// <param name="y">Whether to link the left axes. The default is <see langword="true"/>.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional x/y link switches are part of the established public API; removing them would break source compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "X and y are established public named-argument identifiers.")]
    public void Link(IPlotControl target, bool x = true, bool y = true) => Link(target.Plot, x, y);

    /// <summary>Links the bottom and left axes to another plot, so its axis limits update when this plot's axis limits change.</summary>
    /// <param name="target">The target plot.</param>
    /// <param name="x">Whether to link the bottom axes. The default is <see langword="true"/>.</param>
    /// <param name="y">Whether to link the left axes. The default is <see langword="true"/>.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST2309",
        Justification = "Optional x/y link switches are part of the established public API; removing them would break source compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "SST1305", Justification = "X and y are established public named-argument identifiers.")]
    public void Link(Plot target, bool x = true, bool y = true)
    {
        if (x)
        {
            Link(_plot.Axes.Bottom, target.Axes.Bottom, target);
        }

        if (!y)
        {
            return;
        }

        Link(_plot.Axes.Left, target.Axes.Left, target);
    }

    /// <summary>Removes all axis links from this plot.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void UnlinkAll() => _linkedAxisRules.Clear();

    /// <summary>Removes all axis links that point to the plot of a plot control.</summary>
    /// <param name="target">The linked plot control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Unlink(IPlotControl target) => Unlink(target.Plot);

    /// <summary>Removes all axis links that point to another plot.</summary>
    /// <param name="target">The linked plot.</param>
    public void Unlink(Plot target) => _ = _linkedAxisRules.RemoveAll(rule => rule.TargetPlot == target);

    /// <summary>Removes all axis links that use an axis, either as the source or as the target.</summary>
    /// <param name="axis">The axis whose links are removed.</param>
    public void Unlink(IAxis axis) => _ = _linkedAxisRules.RemoveAll(rule => rule.SourceAxis == axis || rule.TargetAxis == axis);

    /// <summary>
    /// Copies this plot's axis limits to the linked axes and redraws the plots that changed.
    /// The render system calls this method after it raises <see cref="Rendering.RenderManager.AxisLimitsChanged"/>.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "RoslynCommonAnalyzers",
        "SST1473",
        Justification = "Axis synchronization must skip only when both limits exactly match; a tolerance could suppress legitimate small changes.")]
    public void ApplyLinkedAxisRules()
    {
        HashSet<Plot> plotsNeedingUpdates = [];

        foreach (var rule in _linkedAxisRules)
        {
            if ((rule.TargetAxis.Min == rule.SourceAxis.Min) && (rule.TargetAxis.Max == rule.SourceAxis.Max))
            {
                continue;
            }

            rule.TargetAxis.Min = rule.SourceAxis.Min;
            rule.TargetAxis.Max = rule.SourceAxis.Max;
            rule.TargetPlot.RenderManager.DisableAxisLimitsChangedEventOnNextRender = true;
            _ = plotsNeedingUpdates.Add(rule.TargetPlot);
        }

        foreach (var plot in plotsNeedingUpdates)
        {
            if (plot.PlotControl is null)
            {
                plot.RenderInMemory();
            }
            else
            {
                plot.PlotControl.Refresh();
            }
        }
    }
}
