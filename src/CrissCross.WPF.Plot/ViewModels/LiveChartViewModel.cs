// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
#if REACTIVE_SHIM
using CP.Reactive.Collections;
#else
using CP.Primitives.Collections;
#endif
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using CrissCross.Plot;
using CrissCross.Plot.Palettes;
using CrissCross.Plot.Plottables;
using ReactiveUI.SourceGenerators;

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>
/// Represents the view model for a live chart, providing properties and commands to manage chart data, axes, labels,
/// and user interactions in a WPF application.
/// </summary>
/// <remarks>This class is intended for use with Windows 10 version 19041 or later. It exposes collections for
/// chart elements, axis management, and commands for interactive features such as crosshairs, labels, and menu
/// expansion. The view model supports dynamic updates to chart visuals and user-driven configuration. Thread safety is
/// not guaranteed; interactions should occur on the UI thread.</remarks>
[System.Diagnostics.DebuggerDisplay("LiveChartViewModel: {Axes}")]
[SupportedOSPlatform("windows")]
public partial class LiveChartViewModel : RxObject
{
    /// <summary>The upper boundary used for manual Y-axis scaling.</summary>
    private const double ManualYAxisMaximum = 100;

    /// <summary>The default number of right-side axes.</summary>
    private const int DefaultRightAxisCount = 3;

    /// <summary>The axis index used for temperature data.</summary>
    private const int TemperatureAxisIndex = 2;

    /// <summary>The primary axis label color.</summary>
    private const string PrimaryAxisColor = "#377eb8";

    /// <summary>Logs failures while publishing chart mouse coordinates.</summary>
    private static readonly Action<ILogger, Exception?> MouseLocationErrorLog = LoggerMessage.Define(
        LogLevel.Error,
        new(1, nameof(MouseLocationErrorLog)),
        "Mouse location error.");

    /// <summary>The plot control that backs <see cref="WpfPlot1vm"/>.</summary>
    private WpfPlot? _wpfPlot1;

    /// <summary>The settings of the chart item selected for editing, or null when no item is selected.</summary>
    [Reactive]
    private ChartObjects? _selectedSetting;

    /// <summary>The visibility of the right properties panel. The default is collapsed.</summary>
    [Reactive]
    private Visibility _rightPropertyVisibility = Visibility.Collapsed;

    /// <summary>Whether pointer crosshairs are turned on. The default is false.</summary>
    [Reactive]
    private bool _crossHairEnabled;

    /// <summary>The chart title. The default is a single space, which means there is no title.</summary>
    [Reactive]
    private string _title = " ";

    /// <summary>Where the chart legend is shown. A legend is the list that names each series.</summary>
    [Reactive]
    private LegendPosition _legendPosition;

    /// <summary>Initializes a new instance of the <see cref="LiveChartViewModel"/> class.</summary>
    /// <param name="grid">The grid that hosts the plot control. Pass null to create the plot without placing it in a grid.</param>
    /// <remarks>This constructor creates the plot, applies the dark theme, sets up the axes and creates the collections and commands.
    /// It also starts mouse position tracking. If the grid is not null, its child elements are removed before the plot is added.</remarks>
    public LiveChartViewModel(Grid grid)
    {
        InitializeChart(grid);
        AxesSetup(); // axes colors setup
        ApplyTheme(CurrentTheme);
        Initializations2();
        LinePropCommand = ReactiveCommand.Create(CollapseRightPropertyPanel);
        _ = LinePropCommand.DisposeWith(Disposables);
        ObservePlotSettings();
    }

    /// <summary>Gets or sets a collection of Y-axis objects.</summary>
    /// <remarks>The view model creates this collection empty. Its methods that set up the plot use <see cref="YAxisList"/> instead.
    /// Changing this collection does not add axes to the plot through those methods.</remarks>
#if NET6_0_OR_GREATER
    public QuaternaryList<IYAxis> Axes { get; set; } = [];
#else
    public ReactiveList<IAxis> Axes { get; set; } = [];
#endif

    /// <summary>Gets the collection of data series objects on the chart.</summary>
    /// <remarks>Each item controls one plot line and its settings. <see cref="ClearContent"/> disposes and removes all items.</remarks>
#if NET8_0_OR_GREATER
    public QuaternaryList<IPlottableUI> PlotLinesCollectionUI { get; private set; } = [];
#else
    public ReactiveList<IPlottableUI> PlotLinesCollectionUI { get; private set; } = [];
#endif

    /// <summary>Gets the collection of chart item settings shown in the control menu.</summary>
    /// <remarks>The collection is reactive, so listeners are told when its items change.
    /// Thread safety is not guaranteed, so synchronize access from more than one thread.</remarks>
#if NET6_0_OR_GREATER
    public QuaternaryList<ChartObjects> ControlMenu { get; private set; } = [];
#else
    public ReactiveList<ChartObjects> ControlMenu { get; private set; } = [];
#endif

    /// <summary>Gets the collection of axis lines for the chart. <see cref="InitializeAxisLines"/> adds them to the plot.</summary>
#if NET6_0_OR_GREATER
    public QuaternaryList<AxisLinesUI> AxisLinesUI { get; private set; } = [];
#else
    public ReactiveList<AxisLinesUI> AxisLinesUI { get; private set; } = [];
#endif

    /// <summary>Gets the collection of crosshairs that the chart manages.</summary>
    /// <remarks>The collection is reactive, so listeners are told when crosshairs are added or removed.</remarks>
#if NET6_0_OR_GREATER
    public QuaternaryList<Crosshair_UI> CrosshairCollection { get; private set; } = [];
#else
    public ReactiveList<Crosshair_UI> CrosshairCollection { get; private set; } = [];
#endif

    /// <summary>Gets the collection of marker and text pairs that label points on the plot.</summary>
    /// <remarks>The collection is reactive, so listeners are told when its items change. The property cannot be set from outside the class,
    /// but you can add and remove items with the methods of the collection.</remarks>
#if NET6_0_OR_GREATER
    public QuaternaryList<(Marker Marker, Text Text)> LabelCollection { get; private set; } = [];
#else
    public ReactiveList<(Marker Marker, Text Text)> LabelCollection { get; private set; } = [];
#endif

    /// <summary>Gets or sets the WPF plot control that draws the chart.</summary>
    /// <remarks>Setting a different control raises a property change notification.</remarks>
    public WpfPlot? WpfPlot1vm
    {
        get => _wpfPlot1;
        set => this.RaiseAndSetIfChanged(ref _wpfPlot1, value);
    }

    /// <summary>Gets the complete theme currently applied to the plot surface.</summary>
    public ReactivePlotTheme CurrentTheme { get; private set; } = ReactivePlotTheme.Dark;

    /// <summary>Gets editable settings for the attached reactive data series.</summary>
#if NET6_0_OR_GREATER
    public QuaternaryList<ReactivePlotSeriesSettings> SeriesSettings { get; } = [];
#else
    public ReactiveList<ReactivePlotSeriesSettings> SeriesSettings { get; } = [];
#endif

    /// <summary>Gets or sets the stream of mouse positions on the plot.</summary>
    /// <remarks>Subscribers receive a <see cref="Coordinates"/> value, in plot coordinates, each time the mouse moves over the plot.</remarks>
    public Signal<Coordinates> MouseCoordinatesObservable { get; set; } = new();

    /// <summary>Gets or sets the visibility of the left panel. It starts visible, and setting it raises no change notification.</summary>
    public Visibility LeftPanelVisibility { get; set; }

    /// <summary>Gets the command that closes the right line properties panel.</summary>
    /// <remarks>The command sets <c>RightPropertyVisibility</c> to collapsed. It takes no input and returns no value.
    /// You can bind it to a user interface element.</remarks>
    public ReactiveCommand<Unit, Unit> LinePropCommand { get; }

    /// <summary>Gets or sets the right-side Y axes of the chart.</summary>
    /// <remarks>A series selects its Y axis by its zero-based position in this list. The constructor creates three axes,
    /// and <see cref="YAxesSetup"/> replaces them.</remarks>
    public List<IYAxis> YAxisList { get; set; } = [];

    /// <summary>Gets or sets the bottom X axis of the chart.</summary>
    public IXAxis XAxis1 { get; set; } = null!;

    /// <summary>Gets or sets the logger used for chart diagnostics.</summary>
    public ILogger Logger { get; set; } = NullLogger.Instance;

    /// <summary>
    /// Creates an action that fits a given X axis of a plot to its data.
    /// </summary>
    /// <param name="xaxis">The X axis to rescale. It must not be null.</param>
    /// <returns>An action that rescales that X axis on the plot in the supplied <see cref="RenderPack"/>.</returns>
    public static Action<RenderPack> AutoScaleX(IXAxis xaxis) => rp => rp.Plot.Axes.AutoScaleX(xaxis);

    /// <summary>Creates an action that automatically scales the plot Y-axis.</summary>
    /// <returns>An action that rescales the Y axis of the plot in the supplied <see cref="RenderPack"/> to include all visible data.</returns>
    /// <remarks>This method is useful for ensuring that all data points are visible along the Y-axis after
    /// data changes or updates. The X-axis range is not affected by this action.</remarks>
    public static Action<RenderPack> AutoScaleY() => static rp => rp.Plot.Axes.AutoScaleY();

    /// <summary>Creates an action that automatically adjusts all axes in a plot to fit the current data.</summary>
    /// <returns>An action that rescales all axes of the plot in the supplied <see cref="RenderPack"/> to show all data points.</returns>
    /// <remarks>Use this action to ensure that all plot axes are scaled to include the full range of data.
    /// This is useful after adding, removing, or modifying data in the plot to guarantee that all content is
    /// visible.</remarks>
    public static Action<RenderPack> AutoScaleAll() => static rp => rp.Plot.Axes.AutoScale();

    /// <summary>Hides all Y-axis elements by setting their visibility to false.</summary>
    /// <remarks>Call this method to remove all Y-axis visuals from the chart or plot. This affects only the
    /// visibility of the Y-axis elements; it does not remove or alter the underlying axis data.</remarks>
    public void HideAllYAxis()
    {
        foreach (var axis in YAxisList)
        {
            axis.IsVisible = false;
        }
    }

    /// <summary>
    /// Gives the plot a bottom axis that shows dates and times, with a range that covers all possible date values.
    /// </summary>
    /// <remarks>This method removes the current bottom axis, adds a date and time axis, and stores it in <see cref="XAxis1"/>.
    /// The range runs from the smallest to the largest date that .NET supports, as OLE Automation dates.
    /// The axis colors come from the current theme. The plot control must exist.</remarks>
    public void CreateAxisWithTimeStamp()
    {
        WpfPlot1vm?.Plot.Axes.Remove(WpfPlot1vm.Plot.Axes.Bottom);
        XAxis1 = WpfPlot1vm!.Plot.Axes.AddBottomAxis();
        XAxis1 = WpfPlot1vm!.Plot.Axes.DateTimeTicksBottom();
        XAxis1.Max = DateTime.MaxValue.ToOADate();
        XAxis1.Min = DateTime.MinValue.ToOADate();
        SetXAxisColour();
    }

    /// <summary>Configures frameless plot axes without labels or tick marks.</summary>
    /// <remarks>Call this method to get a plain plot. It hides the X-axis tick labels and the major and minor tick marks.
    /// It also removes the major grid lines of the Y axis and the plot frame.</remarks>
    public void AxisStyle()
    {
        WpfPlot1vm!.Plot!.Axes.Bottom.TickLabelStyle.IsVisible = false;
        WpfPlot1vm!.Plot!.Axes.Bottom.MajorTickStyle.Length = 0;
        WpfPlot1vm!.Plot!.Axes.Bottom.MinorTickStyle.Length = 0;

        XAxis1.TickLabelStyle.IsVisible = false;
        XAxis1.MajorTickStyle.Length = 0;
        XAxis1.MinorTickStyle.Length = 0;

        WpfPlot1vm!.Plot!.Grid.YAxisStyle.MajorLineStyle.Width = 0;
        WpfPlot1vm!.Plot!.Layout.Frameless();
    }

    /// <summary>Replaces the bottom axis with a new numeric axis, and stores it in <see cref="XAxis1"/>.</summary>
    /// <remarks>Call this method to reset the bottom axis of the plot. The axis colors come from the current theme.
    /// The plot control must exist.</remarks>
    public void CreateAxisWithPoints()
    {
        WpfPlot1vm?.Plot.Axes.Remove(WpfPlot1vm.Plot.Axes.Bottom);
        XAxis1 = WpfPlot1vm!.Plot.Axes.AddBottomAxis();
        SetXAxisColour();
    }

    /// <summary>Sets the X-axis label, tick, and frame colors.</summary>
    /// <remarks>The label text gets a fixed blue color. Tick labels, tick marks and the frame line get the axis color of the current theme.
    /// This method does not affect other axes or chart elements. It does not refresh the plot.</remarks>
    public void SetXAxisColour()
    {
        var baseColor = Color.FromHex(CurrentTheme.Axis);

        // colors
        XAxis1.Label.ForeColor = Color.FromHex(PrimaryAxisColor);
        XAxis1.FrameLineStyle.Color = baseColor;
        XAxis1.TickLabelStyle.ForeColor = baseColor;
        XAxis1.MajorTickStyle.Color = baseColor;
        XAxis1.MinorTickStyle.Color = baseColor;
    }

    /// <summary>Removes all label markers and associated text from the plot and clears the label collection.</summary>
    /// <remarks>This method updates the plot by removing all labels currently stored in the label collection
    /// and then refreshes the display. If there are no labels to clear, the method has no effect.</remarks>
    public void ClearLabels()
    {
        if (LabelCollection is null)
        {
            return;
        }

        if (LabelCollection.Count == 0)
        {
            return;
        }

        foreach (var (marker, text) in LabelCollection)
        {
            _ = WpfPlot1vm!.Plot.PlottableList.Remove(marker!);
            _ = WpfPlot1vm!.Plot.PlottableList.Remove(text!);
        }

        LabelCollection.Clear();

        WpfPlot1vm!.Refresh();
    }

    /// <summary>Removes all crosshair lines and markers from the plot.</summary>
    /// <remarks>This method disposes of each crosshair item and removes its associated visual elements from
    /// the plot. After clearing, the plot is refreshed to reflect the changes. Calling this method when no crosshair
    /// items are present has no effect.</remarks>
    public void ClearAxisCrosshairs()
    {
        if (CrosshairCollection is null)
        {
            return;
        }

        if (CrosshairCollection.Count == 0)
        {
            return;
        }

        foreach (var item in CrosshairCollection)
        {
            _ = WpfPlot1vm!.Plot.PlottableList.Remove(item.PlotLine!);
            _ = WpfPlot1vm!.Plot.PlottableList.Remove(item.ChartSettings.Crosshair!);
            _ = WpfPlot1vm!.Plot.PlottableList.Remove(item.ChartSettings.Marker!);
            _ = WpfPlot1vm!.Plot.PlottableList.Remove(item.ChartSettings.MarkerText!);
            item.Dispose();
        }

        CrosshairCollection.Clear();

        WpfPlot1vm!.Refresh();
    }

    /// <summary>Removes all axis lines from the plot and disposes of their associated resources.</summary>
    /// <remarks>This method clears the collection of axis line UI elements and removes their corresponding
    /// plottables from the plot. If there are no axis lines present, the method performs no action.</remarks>
    public void ClearAxisLines()
    {
        if (AxisLinesUI is null)
        {
            return;
        }

        if (AxisLinesUI.Count == 0)
        {
            return;
        }

        foreach (var item in AxisLinesUI)
        {
            _ = WpfPlot1vm!.Plot.PlottableList.Remove(item.AxisLine!);
            item.Dispose();
        }

        AxisLinesUI.Clear();
    }

    /// <summary>Removes plot data, controls, and labels and releases their resources.</summary>
    /// <remarks>Call this method to empty the plot. It disposes the plot lines and control menu items and clears those two collections.
    /// It also clears the labels. It does not clear <see cref="CrosshairCollection"/> or <see cref="AxisLinesUI"/>.</remarks>
    public void ClearContent()
    {
        WpfPlot1vm?.Plot.Clear();

        // SIGNAL
        if (PlotLinesCollectionUI.Count > 0)
        {
            foreach (var element in PlotLinesCollectionUI)
            {
                element.Dispose();
            }

            PlotLinesCollectionUI.Clear();
        }

        if (ControlMenu?.Count > 0)
        {
            foreach (var element in ControlMenu)
            {
                element.IsCheckedCmd?.Dispose();
                element.Dispose();
            }

            ControlMenu.Clear();
        }

        // LABELS
        ClearLabels();
    }

    /// <summary>Replaces the right-side Y axes using the supplied names and colors, and hides the left axis labels and ticks.</summary>
    /// <param name="data">The axis names and hexadecimal label colors, matched by position. The shorter list sets the number of axes.</param>
    public void YAxesSetup((IList<string> YNames, IList<string> HexColors) data)
    {
        var baseColor = Color.FromHex(CurrentTheme.Axis);

        // hide left axis always, i just want right ones
        HideLeftAxis(baseColor);

        // remove axes from graph and from the list
        foreach (var axis in YAxisList)
        {
            WpfPlot1vm?.Plot.Axes.Remove(axis);
        }

        YAxisList.Clear();

        var axisCount = Math.Min(data.YNames.Count, data.HexColors.Count);
        for (var index = 0; index < axisCount; index++)
        {
            var name = data.YNames[index];
            var color = data.HexColors[index];
            var rightAxis = WpfPlot1vm!.Plot.Axes.AddRightAxis();
            rightAxis.FrameLineStyle.Color = baseColor;
            rightAxis.TickLabelStyle.ForeColor = baseColor;
            rightAxis.MajorTickStyle.Color = baseColor;
            rightAxis.MinorTickStyle.Color = baseColor;
            rightAxis.LabelText = name;
            rightAxis.LabelFontColor = Color.FromHex(color);
            YAxisList.Add(rightAxis);
        }
    }

    /// <summary>Sets the limits of every axis in <see cref="YAxisList"/> to the range 0 to 100.</summary>
    /// <remarks>This method refreshes the plot to show the change. Use it to reset the Y-axis scale when you do not want automatic scaling.</remarks>
    public void ManualScaleY()
    {
        foreach (var axis in YAxisList)
        {
            WpfPlot1vm?.Plot.Axes.SetLimitsY(0, ManualYAxisMaximum, axis);
        }

        WpfPlot1vm?.Refresh();
    }

    /// <summary>Applies a complete plot theme and refreshes the rendered surface.</summary>
    /// <param name="theme">The colors for the background, axes, grid and legend. It becomes <see cref="CurrentTheme"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="theme"/> is null.</exception>
    public void ApplyTheme(ReactivePlotTheme theme)
    {
        ThrowHelper.ThrowIfNull(theme, nameof(theme));

        CurrentTheme = theme;
        var figureBackground = Color.FromHex(theme.FigureBackground);
        var dataBackground = Color.FromHex(theme.DataBackground);
        var axisColor = Color.FromHex(theme.Axis);
        WpfPlot1vm!.Plot.Add.Palette = new Penumbra();
        WpfPlot1vm.Plot.Axes.Color(axisColor);
        WpfPlot1vm.Plot.Grid.MajorLineColor = Color.FromHex(theme.Grid);
        WpfPlot1vm.Plot.FigureBackground.Color = figureBackground;
        WpfPlot1vm.Plot.DataBackground.Color = dataBackground;
        WpfPlot1vm.Plot.Legend.BackgroundColor = Color.FromHex(theme.LegendBackground);
        WpfPlot1vm.Plot.Legend.FontColor = Color.FromHex(theme.LegendForeground);
        WpfPlot1vm.Plot.Legend.OutlineColor = Color.FromHex(theme.LegendForeground);
        WpfPlot1vm.Refresh();
    }

    /// <summary>Adds a blue crosshair that uses the first Y axis and the bottom X axis. Mouse movement updates its label text.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="YAxisList"/> is empty.</exception>
    public void AddCrosshair()
    {
        CrosshairCollection.Add(
            new(
                WpfPlot1vm!,
                ("crosshair 1", 0),
                color: "Blue",
                isXAxisDateTime: IsXAxisDateTime,
                coordinatesObs: MouseCoordinatesObservable));
        var crosshair = CrosshairCollection[CrosshairCollection.Count - 1].PlotLine!;
        crosshair.Axes.YAxis = YAxisList[0];
        crosshair.Axes.XAxis = XAxis1;
        crosshair.VerticalLine.Axes.YAxis = YAxisList[0];
        crosshair.VerticalLine.Axes.XAxis = XAxis1;
        crosshair.HorizontalLine.Axes.YAxis = YAxisList[0];
        crosshair.HorizontalLine.Axes.XAxis = XAxis1;
    }

    /// <summary>Selects a predefined color from the legend item count.</summary>
    /// <typeparam name="T">The type of elements contained in the legend collection.</typeparam>
    /// <param name="legend">The collection whose item count determines the selected color. Cannot be null.</param>
    /// <returns>A string representing the selected color name from the predefined set.</returns>
    /// <remarks>The returned color is chosen by computing the remainder of the legend's item count divided by
    /// the number of available colors. If the legend is empty, the first color in the set is returned.</remarks>
    private static string SetColorLegend<T>(IEnumerable<T> legend)
    {
        List<string> colors =
        [
            "Green",
            "Blue",
            "Yellow",
            "Magenta",
            "Cyan",
            "Orange",
            "Purple",
            "White",
            "Gold",
            "Crimson",
            "DeepPink",
            "DodgerBlue",
            "GreenYellow",
            "BlueViolet",
            "Gray",
            "Red",
        ];

        var legendItemCount = 0;
        foreach (var _ in legend)
        {
            legendItemCount++;
        }

        return colors[legendItemCount % colors.Count];
    }

    /// <summary>Creates the plot and initializes its UI collections.</summary>
    /// <param name="grid">The optional plot host.</param>
    private void InitializeChart(Grid grid)
    {
        if (WpfPlot1vm is null)
        {
            WpfPlot1vm = new() { Name = $"{grid?.Name}WpfPlot" };
            ApplyTheme(ReactivePlotTheme.Dark);
            grid?.Children.Clear();
            grid?.Children.Add(WpfPlot1vm);
        }

        PlotLinesCollectionUI = [];
        ControlMenu = [];
        AxisLinesUI = [];
        CrosshairCollection = [];
        LabelCollection = [];
        Axes = [];
        LeftPanelVisibility = Visibility.Visible;
        MouseCoordinatesObservable = new();
        YAxisList = [];
        XAxis1 = WpfPlot1vm!.Plot.Axes.AddBottomAxis();
        CreateAxisWithTimeStamp();
    }

    /// <summary>Propagates point-window settings to active plot lines.</summary>
    private void ObservePlotSettings()
    {
        _ = this.WhenAnyValue(static x => x.NumberPointsPlotted)
            .Subscribe(numberOfPoints =>
            {
                foreach (var plotLine in PlotLinesCollectionUI)
                {
                    plotLine.NumberPointsPlotted = numberOfPoints;
                }
            })
            .DisposeWith(Disposables);
        _ = this.WhenAnyValue(static x => x.UseFixedNumberOfPoints)
            .Subscribe(useFixedPointCount =>
            {
                foreach (var plotLine in PlotLinesCollectionUI)
                {
                    plotLine.UseFixedNumberOfPoints = useFixedPointCount;
                }
            })
            .DisposeWith(Disposables);
    }

    /// <summary>Configures plot-axis colors, labels, and units.</summary>
    /// <remarks>This method sets up the left axis, customizes the X axis color scheme, and adds three right Y
    /// axes with distinct labels and colors for phase, displacement, and temperature. It should be called during plot
    /// initialization to ensure axes are correctly styled and labeled before displaying data.</remarks>
    private void AxesSetup()
    {
        var baseColor = Color.FromHex(CurrentTheme.Axis);

        HideLeftAxis(baseColor);

        // colors
        XAxis1.Label.ForeColor = Color.FromHex(PrimaryAxisColor);
        XAxis1.FrameLineStyle.Color = baseColor;
        XAxis1.TickLabelStyle.ForeColor = baseColor;
        XAxis1.MajorTickStyle.Color = baseColor;
        XAxis1.MinorTickStyle.Color = baseColor;

        // Setup Y Axis
        for (var i = 0; i < DefaultRightAxisCount; i++)
        {
            var rightAxis = WpfPlot1vm!.Plot.Axes.AddRightAxis();
            rightAxis.FrameLineStyle.Color = baseColor;
            rightAxis.TickLabelStyle.ForeColor = baseColor;
            rightAxis.MajorTickStyle.Color = baseColor;
            rightAxis.MinorTickStyle.Color = baseColor;
            YAxisList.Add(rightAxis);
        }

        // Configure Axis Unit and Color
        YAxisList[0].Label.Text = "Phase [ ° ]";
        YAxisList[0].Label.ForeColor = Color.FromHex(PrimaryAxisColor);

        YAxisList[1].Label.Text = "[um]";
        YAxisList[1].Label.ForeColor = Color.FromHex("#4daf4a");

        YAxisList[TemperatureAxisIndex].Label.Text = "[°C]";
        YAxisList[TemperatureAxisIndex].Label.ForeColor = Color.FromHex("#984ea3");

        AxisStyle();
    }

    /// <summary>Collapses the right property panel.</summary>
    private void CollapseRightPropertyPanel() => RightPropertyVisibility = Visibility.Collapsed;

    /// <summary>Logs a failure while publishing the current mouse location.</summary>
    /// <param name="exception">The publishing failure.</param>
    private void LogMouseLocationError(Exception exception) => MouseLocationErrorLog(Logger, exception);

    /// <summary>
    /// Hides the left axis label and ticks by giving them the plot background color, and sets the axis frame color.
    /// </summary>
    /// <param name="color">The color to apply to the left axis frame line.</param>
    /// <remarks>This method visually conceals the left axis labels and ticks by matching their colors to the
    /// plot background, while allowing the frame line to remain visible in the specified color.</remarks>
    private void HideLeftAxis(in Color color)
    {
        var l = WpfPlot1vm?.Plot.Axes.Left;
        var backColour = Color.FromHex(CurrentTheme.DataBackground);
        l!.Label.ForeColor = backColour;
        l.FrameLineStyle.Color = color;
        l.TickLabelStyle.ForeColor = backColour;
        l.MajorTickStyle.Color = backColour;
        l.MinorTickStyle.Color = backColour;
    }
}
