// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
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
public partial class AxisManager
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
    private const string ZoomFractionErrorMessage = "A zoom fraction must be more than 0.";

    /// <summary>The plot managed by this instance.</summary>
    private readonly Plot _plot;

    /// <summary>The lock of the plot, held while axes and panels are added or removed so that drawing never sees a half-made change.</summary>
    private readonly object _plotSync;

    /// <summary>Rules for updating axes of other plots when this plot's axis limits change.</summary>
    private readonly List<LinkedAxisRule> _linkedAxisRules = [];

    /// <summary>Initializes a new instance of the <see cref="AxisManager"/> class. It adds bottom, left, top and right axes, and a grid that uses the bottom and left axes.</summary>
    /// <param name="plot">The plot whose axes will be managed.</param>
    public AxisManager(Plot plot)
    {
        _plot = plot;
        _plotSync = plot.Sync;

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
        lock (_plotSync)
        {
            foreach (var axis in GetAxes(edge))
            {
                Remove(axis);
            }
        }
    }

    /// <summary>Removes an axis from the plot. Does nothing if the plot does not have the axis.</summary>
    /// <param name="axis">The axis to remove.</param>
    public void Remove(IAxis axis)
    {
        lock (_plotSync)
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
    }

    /// <summary>Removes an added panel. Does nothing if the panel was not added.</summary>
    /// <param name="panel">The panel to remove.</param>
    public void Remove(IPanel panel)
    {
        lock (_plotSync)
        {
            _ = Panels.Remove(panel);
        }
    }

    /// <summary>Adds a panel to the plot.</summary>
    /// <param name="panel">The panel to add.</param>
    public void AddPanel(IPanel panel)
    {
        lock (_plotSync)
        {
            Panels.Add(panel);
        }
    }

    /// <summary>
    /// Replaces all bottom axes with one new date and time axis. The default grid and every plottable with a horizontal axis move to the new axis.
    /// The plot is then autoscaled.
    /// </summary>
    /// <returns>The new date and time axis.</returns>
    public DateTimeXAxis DateTimeTicksBottom()
    {
        DateTimeXAxis axis = new();
        ReplaceBottomAxes(axis);
        return axis;
    }

    /// <summary>
    /// Replaces all bottom axes with one new number axis. The default grid and every plottable with a horizontal axis move to the new axis.
    /// The plot is then autoscaled.
    /// </summary>
    /// <returns>The new number axis.</returns>
    public BottomAxis NumericTicksBottom()
    {
        BottomAxis axis = new();
        ReplaceBottomAxes(axis);
        return axis;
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
            if (existing.Axis == axis)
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
    public void AddYAxis(IYAxis axis)
    {
        lock (_plotSync)
        {
            YAxes.Add(axis);
        }
    }

    /// <summary>Adds a horizontal axis to the plot.</summary>
    /// <param name="axis">The horizontal axis to add.</param>
    public void AddXAxis(IXAxis axis)
    {
        lock (_plotSync)
        {
            XAxes.Add(axis);
        }
    }

    /// <summary>Creates a new left axis and adds it to the plot.</summary>
    /// <returns>The new left axis.</returns>
    public LeftAxis AddLeftAxis()
    {
        LeftAxis axis = new();
        AddYAxis(axis);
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

        AddYAxis(axis);
    }

    /// <summary>Creates a new right axis and adds it to the plot.</summary>
    /// <returns>The new right axis.</returns>
    public RightAxis AddRightAxis()
    {
        RightAxis axis = new();
        AddYAxis(axis);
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

        AddYAxis(axis);
    }

    /// <summary>Creates a new bottom axis and adds it to the plot.</summary>
    /// <returns>The new bottom axis.</returns>
    public BottomAxis AddBottomAxis()
    {
        BottomAxis axis = new();
        AddXAxis(axis);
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

        AddXAxis(axis);
    }

    /// <summary>Creates a new top axis and adds it to the plot.</summary>
    /// <returns>The new top axis.</returns>
    public TopAxis AddTopAxis()
    {
        TopAxis axis = new();
        AddXAxis(axis);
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

        AddXAxis(axis);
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

    /// <summary>Replaces <see cref="AutoScaler"/> with a default one, which restores the default margins, and then autoscales.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Margins() => ReplaceAutoScaler(new());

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
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Margins(double horizontal = DefaultHorizontalMargin, double vertical = DefaultVerticalMargin) => ReplaceAutoScaler(new(horizontal, vertical));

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
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Margins(double left = DefaultLeftMargin, double right = DefaultRightMargin, double bottom = DefaultBottomMargin, double top = DefaultTopMargin) =>
        ReplaceAutoScaler(new(left, right, bottom, top));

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
        lock (_plotSync)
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
        lock (_plotSync)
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
        lock (_plotSync)
        {
            IAxisRule rule = _plot.PlotControl is null
                ? new AxisRules.SquareZoomOut(Bottom, Left) // best for console apps
                : new AxisRules.SquarePreserveX(Bottom, Left); // best for interactive apps

            Rules.Add(rule);
        }
    }

    /// <summary>
    /// Turns square units on or off. Square units give one unit the same pixel length on both axes, so circles look like circles.
    /// Turning them off removes all square unit rules and autoscales.
    /// </summary>
    /// <param name="enable"><see langword="true"/> to turn square units on; <see langword="false"/> to turn them off.</param>
    public void SquareUnits(bool enable)
    {
        lock (_plotSync)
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
        lock (_plotSync)
        {
            _linkedAxisRules.Add(rule);
        }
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
    public void UnlinkAll()
    {
        lock (_plotSync)
        {
            _linkedAxisRules.Clear();
        }
    }

    /// <summary>Removes all axis links that point to the plot of a plot control.</summary>
    /// <param name="target">The linked plot control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Unlink(IPlotControl target) => Unlink(target.Plot);

    /// <summary>Removes all axis links that point to another plot.</summary>
    /// <param name="target">The linked plot.</param>
    public void Unlink(Plot target)
    {
        lock (_plotSync)
        {
            _ = _linkedAxisRules.RemoveAll(rule => rule.TargetPlot == target);
        }
    }

    /// <summary>Removes all axis links that use an axis, either as the source or as the target.</summary>
    /// <param name="axis">The axis whose links are removed.</param>
    public void Unlink(IAxis axis)
    {
        lock (_plotSync)
        {
            _ = _linkedAxisRules.RemoveAll(rule => rule.SourceAxis == axis || rule.TargetAxis == axis);
        }
    }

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

    /// <summary>Changes the margins without turning reversed axes around, and autoscales.</summary>
    /// <param name="autoScaler">The autoscaler with the new margins.</param>
    private void ReplaceAutoScaler(AutoScalers.FractionalAutoScaler autoScaler)
    {
        lock (_plotSync)
        {
            autoScaler.InvertedX = AutoScaler?.InvertedX ?? false;
            autoScaler.InvertedY = AutoScaler?.InvertedY ?? false;
            AutoScaler = autoScaler;
            AutoScale();
        }
    }

    /// <summary>Replaces every bottom axis, moves the default grid and the plottables to the new one, and autoscales.</summary>
    /// <param name="axis">The new axis.</param>
    private void ReplaceBottomAxes(IXAxis axis)
    {
        // One lock for the whole swap, so nothing is drawn while the plot has no bottom axis.
        lock (_plotSync)
        {
            Remove(Edge.Bottom);
            XAxes.Add(axis);
            DefaultGrid.XAxis = axis;
            foreach (var plottable in _plot.PlottableList)
            {
                if (plottable.Axes.XAxis is not null)
                {
                    plottable.Axes.XAxis = axis;
                }
            }

            AutoScale();
        }
    }
}
