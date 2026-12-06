// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif
using CrissCross.Plot;
using CrissCross.Plot.Palettes;
using CrissCross.Plot.Plottables;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Maui.Controls;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

using Color = CrissCross.Plot.Color;
using Colors = CrissCross.Plot.Colors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>The view model for a live chart in a MAUI application. It manages chart data, axes, labels, commands and user interactions.</summary>
/// <remarks>Use this class on MAUI desktop platforms. It exposes collections of chart elements, manages axes and provides
/// commands for interactive features such as crosshairs, labels and menu expansion. The chart can change while it runs,
/// and users can configure it. The class is not guaranteed to be thread safe, so use it on the UI thread.</remarks>
[System.Diagnostics.DebuggerDisplay("LiveChartViewModel: {Axes}")]
public partial class LiveChartViewModel : RxObject
{
    /// <summary>The upper Y-axis limit used for manual scaling.</summary>
    private const double ManualYAxisMaximum = 100;

    /// <summary>The default number of right-side axes.</summary>
    private const int DefaultRightAxisCount = 3;

    /// <summary>The axis index used for temperature data.</summary>
    private const int TemperatureAxisIndex = 2;

    /// <summary>The primary axis label color.</summary>
    private const string PrimaryAxisColor = "#377eb8";

    /// <summary>Writes an error log entry when sending the chart mouse coordinates fails.</summary>
    private static readonly Action<ILogger, Exception?> MouseLocationErrorLog = LoggerMessage.Define(
        LogLevel.Error,
        new(1, nameof(MouseLocationErrorLog)),
        "Mouse location error.");

    /// <summary>The plot view that draws the chart.</summary>
    private MauiPlot? _mauiPlot1;

    /// <summary>Gets or sets the chart object settings that the user has selected, or <see langword="null"/> when none are selected.</summary>
    [Reactive]
    private ChartObjects? _selectedSetting;

    /// <summary>Gets or sets a value indicating whether the right property panel is visible.</summary>
    [Reactive]
    private bool _rightPropertyVisibility;

    /// <summary>Gets or sets a value indicating whether the crosshair is turned on.</summary>
    [Reactive]
    private bool _crossHairEnabled;

    /// <summary>Gets or sets the chart title. The default is a single space.</summary>
    [Reactive]
    private string _title = " ";

    /// <summary>Gets or sets where the legend appears on the chart.</summary>
    [Reactive]
    private LegendPosition _legendPosition;

    /// <summary>Initializes a new instance of the <see cref="LiveChartViewModel"/> class.</summary>
    /// <param name="grid">The grid that hosts the chart view, or <see langword="null"/> to create the chart without adding it to a grid.</param>
    /// <remarks>The constructor sets up the chart axes, the dark theme, the UI collections and the commands needed for an
    /// interactive chart. If <paramref name="grid"/> is not <see langword="null"/>, its child elements are removed and the
    /// chart view is added to it.</remarks>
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

    /// <summary>Gets the collection of Y-axis objects for the chart.</summary>
    /// <remarks>Use the collection for charts with several scales or overlaid data series. The chart clears it when the
    /// view model is created. The axes that the chart methods draw on and assign to data series are in
    /// <see cref="YAxisList"/>.</remarks>
#if NET6_0_OR_GREATER
    public QuaternaryList<IYAxis> Axes { get; } = [];
#else
    public ReactiveList<IAxis> Axes { get; } = [];
#endif

    /// <summary>Gets the collection of plot line UI elements shown on the chart. Each one draws a data series.</summary>
    /// <remarks>The collection reports changes as items are added or removed. <see cref="ClearContent"/> disposes and
    /// removes every item. The class does not guarantee thread safety, so synchronize access from more than one
    /// thread.</remarks>
#if NET8_0_OR_GREATER
    public QuaternaryList<IPlottableUI> PlotLinesCollectionUI { get; private set; } = [];
#else
    public ReactiveList<IPlottableUI> PlotLinesCollectionUI { get; private set; } = [];
#endif

    /// <summary>Gets the chart object settings shown in the control menu.</summary>
    /// <remarks>The collection reports changes as items are added or removed. The class does not guarantee thread
    /// safety, so synchronize access from more than one thread.</remarks>
#if NET6_0_OR_GREATER
    public QuaternaryList<ChartObjects> ControlMenu { get; private set; } = [];
#else
    public ReactiveList<ChartObjects> ControlMenu { get; private set; } = [];
#endif

    /// <summary>Gets the axis line UI elements of the chart.</summary>
    /// <remarks>The collection reports changes as items are added or removed. Call <see cref="InitializeAxisLines"/>
    /// to draw the lines on the plot.</remarks>
#if NET6_0_OR_GREATER
    public QuaternaryList<AxisLinesUI> AxisLinesUI { get; private set; } = [];
#else
    public ReactiveList<AxisLinesUI> AxisLinesUI { get; private set; } = [];
#endif

    /// <summary>Gets the crosshair UI elements that the chart manages.</summary>
    /// <remarks>The collection reports changes as crosshairs are added or removed. Use <see cref="AddCrosshair"/> to add
    /// one and <see cref="ClearAxisCrosshairs"/> to remove them all.</remarks>
#if NET6_0_OR_GREATER
    public QuaternaryList<Crosshair_UI> CrosshairCollection { get; private set; } = [];
#else
    public ReactiveList<Crosshair_UI> CrosshairCollection { get; private set; } = [];
#endif

    /// <summary>Gets the pairs of markers and text labels shown on the plot.</summary>
    /// <remarks>The collection reports changes as items are added or removed. Each pair holds a marker and its text label,
    /// which together annotate a point on the plot. To change the labels, use the methods of the collection or call
    /// <see cref="ClearLabels"/>.</remarks>
#if NET6_0_OR_GREATER
    public QuaternaryList<(Marker Marker, Text Text)> LabelCollection { get; private set; } = [];
#else
    public ReactiveList<(Marker marker, Text text)> LabelCollection { get; private set; } = [];
#endif

    /// <summary>Gets or sets the plot view that draws the chart. Setting a different view raises a property change notification.</summary>
    public MauiPlot? MauiPlot1vm
    {
        get => _mauiPlot1;
        set => this.RaiseAndSetIfChanged(ref _mauiPlot1, value);
    }

    /// <summary>Gets the theme applied to the plot surface. The default is the dark theme.</summary>
    public ReactivePlotTheme CurrentTheme { get; private set; } = ReactivePlotTheme.Dark;

    /// <summary>Gets the user-editable settings of the attached reactive data series.</summary>
#if NET6_0_OR_GREATER
    public QuaternaryList<ReactivePlotSeriesSettings> SeriesSettings { get; } = [];
#else
    public ReactiveList<ReactivePlotSeriesSettings> SeriesSettings { get; } = [];
#endif

    /// <summary>Gets or sets the stream of mouse coordinate updates.</summary>
    /// <remarks>Subscribers receive a <see cref="Coordinates"/> value each time the mouse or touch position on the plot changes.
    /// The value is in plot coordinates.</remarks>
    public Signal<Coordinates> MouseCoordinatesObservable { get; set; } = new();

    /// <summary>Gets or sets a value indicating whether the left panel is visible. The constructor sets it to <see langword="true"/>.</summary>
    public bool LeftPanelVisibility { get; set; }

    /// <summary>Gets the command that hides the right property panel.</summary>
    /// <remarks>Bind the command to a user action. It takes no input and returns no result. It sets
    /// <see cref="RightPropertyVisibility"/> to <see langword="false"/>.</remarks>
    public ReactiveCommand<Unit, Unit> LinePropCommand { get; }

    /// <summary>Gets the list of Y axes that data series are drawn against.</summary>
    /// <remarks>A data series selects an axis by its zero-based position in the list. The order of the list also follows the
    /// order in which the axes were added to the plot. The constructor creates three right-side axes. Use
    /// <see cref="YAxesSetup"/> to replace them.</remarks>
    public List<IYAxis> YAxisList { get; } = [];

    /// <summary>Gets or sets the X axis along the bottom of the chart.</summary>
    /// <remarks>Data series are attached to this axis. The axis is replaced by <see cref="CreateAxisWithTimeStamp"/>
    /// and <see cref="CreateAxisWithPoints"/>.</remarks>
    public IXAxis XAxis1 { get; set; } = null!;

    /// <summary>Gets or sets the logger used for chart diagnostics. The default logger discards all messages.</summary>
    public ILogger Logger { get; set; } = NullLogger.Instance;

    /// <summary>Creates an action that scales one X axis of a plot to fit its data.</summary>
    /// <param name="xaxis">The X axis to scale. It must not be null.</param>
    /// <returns>An action that scales the X axis of the plot in the <see cref="RenderPack"/> it receives.</returns>
    public static Action<RenderPack> AutoScaleX(IXAxis xaxis) => rp => rp.Plot.Axes.AutoScaleX(xaxis);

    /// <summary>Creates an action that scales the plot Y axis to fit the data.</summary>
    /// <returns>An action that rescales the Y axis of the plot in the <see cref="RenderPack"/> it receives, so that the visible data fits.</returns>
    /// <remarks>Use this method to keep all data points in view along the Y axis after the data changes. The action does
    /// not change the X-axis range.</remarks>
    public static Action<RenderPack> AutoScaleY() => static rp => rp.Plot.Axes.AutoScaleY();

    /// <summary>Creates an action that scales all axes in a plot to fit the data.</summary>
    /// <returns>An action that rescales all axes of the plot in the <see cref="RenderPack"/> it receives, so that all data points are shown.</returns>
    /// <remarks>Use this action after you add, remove or change plot data. An axis keeps its earlier limits when scaling
    /// would give it a range that is empty or not finite.</remarks>
    public static Action<RenderPack> AutoScaleAll()
    {
        List<(IAxis Axis, double Min, double Max)> previousRanges = [];
        return rp =>
        {
            previousRanges.Clear();
            foreach (var axis in rp.Plot.Axes.GetAxes())
            {
                previousRanges.Add((axis, axis.Min, axis.Max));
            }

            rp.Plot.Axes.AutoScale();
            foreach (var (axis, min, max) in previousRanges)
            {
                if (!HasFiniteRange(axis.Min, axis.Max))
                {
                    SetFiniteRange(axis, min, max);
                }
            }
        };
    }

    /// <summary>Hides every Y axis in <see cref="YAxisList"/>.</summary>
    /// <remarks>Use this method to hide the Y axes on the chart. It changes only their visibility. It does not remove the
    /// axes or change their data.</remarks>
    public void HideAllYAxis()
    {
        foreach (var axis in YAxisList)
        {
            axis.IsVisible = false;
        }
    }

    /// <summary>Replaces the bottom axis with one that shows date and time ticks.</summary>
    /// <remarks>Call this method when the plot shows time-based data. The new axis keeps the limits of an earlier date axis
    /// when they form a finite range. Otherwise it covers the current day. Items on the earlier bottom axis move to the new
    /// one, and the axis colors are set from the current theme. <see cref="MauiPlot1vm"/> must be set.</remarks>
    public void CreateAxisWithTimeStamp()
    {
        var previousAxis = MauiPlot1vm!.Plot.Axes.Bottom;
        var today = DateTime.Today.ToOADate();
        var min = previousAxis is CrissCross.Plot.AxisPanels.DateTimeXAxis ? previousAxis.Min : today;
        var max = previousAxis is CrissCross.Plot.AxisPanels.DateTimeXAxis ? previousAxis.Max : today + 1;
        XAxis1 = new CrissCross.Plot.AxisPanels.DateTimeXAxis();
        SetFiniteRange(XAxis1, min, max, today, today + 1);
        MauiPlot1vm.Plot.Axes.Remove(Edge.Bottom);
        MauiPlot1vm.Plot.Axes.AddBottomAxis(XAxis1);
        MauiPlot1vm.Plot.Axes.DefaultGrid.XAxis = XAxis1;
        foreach (var plottable in MauiPlot1vm.Plot.GetPlottables())
        {
            if (ReferenceEquals(plottable.Axes.XAxis, previousAxis))
            {
                plottable.Axes.XAxis = XAxis1;
            }
        }

        SetXAxisColour();
    }

    /// <summary>Removes the X-axis tick labels, tick marks and the plot frame.</summary>
    /// <remarks>Call this method for a clean, frameless chart. It hides the tick labels of the bottom axis, sets the major
    /// and minor tick lengths to zero, removes the major grid lines of the Y axis and removes the plot frame.
    /// <see cref="MauiPlot1vm"/> must be set.</remarks>
    public void AxisStyle()
    {
        MauiPlot1vm!.Plot!.Axes.Bottom.TickLabelStyle.IsVisible = false;
        MauiPlot1vm!.Plot!.Axes.Bottom.MajorTickStyle.Length = 0;
        MauiPlot1vm!.Plot!.Axes.Bottom.MinorTickStyle.Length = 0;

        XAxis1.TickLabelStyle.IsVisible = false;
        XAxis1.MajorTickStyle.Length = 0;
        XAxis1.MinorTickStyle.Length = 0;

        MauiPlot1vm!.Plot!.Grid.YAxisStyle.MajorLineStyle.Width = 0;
        MauiPlot1vm!.Plot!.Layout.Frameless();
    }

    /// <summary>Replaces the bottom axis with a numeric axis.</summary>
    /// <remarks>Call this method when the plot shows data with numeric X values, or to reset the bottom axis. The new axis
    /// keeps the earlier limits when they form a finite range. Otherwise it covers 0 to 1. Items on the earlier bottom axis
    /// move to the new one, and the axis colors are set from the current theme. <see cref="MauiPlot1vm"/> must be set.</remarks>
    public void CreateAxisWithPoints()
    {
        var previousAxis = MauiPlot1vm!.Plot.Axes.Bottom;
        var min = previousAxis.Min;
        var max = previousAxis.Max;
        MauiPlot1vm.Plot.Axes.Remove(previousAxis);
        XAxis1 = MauiPlot1vm.Plot.Axes.AddBottomAxis();
        SetFiniteRange(XAxis1, min, max);
        MauiPlot1vm.Plot.Axes.DefaultGrid.XAxis = XAxis1;
        foreach (var plottable in MauiPlot1vm.Plot.GetPlottables())
        {
            if (ReferenceEquals(plottable.Axes.XAxis, previousAxis))
            {
                plottable.Axes.XAxis = XAxis1;
            }
        }

        SetXAxisColour();
    }

    /// <summary>Sets the X-axis label, tick and frame colors.</summary>
    /// <remarks>The label uses a fixed blue color. The frame line, tick labels and tick marks use the axis color of the
    /// current theme. Other axes and chart elements do not change.</remarks>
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

    /// <summary>Removes all label markers and their text from the plot and empties <see cref="LabelCollection"/>.</summary>
    /// <remarks>The method redraws the plot after it removes the labels. It does nothing when there are no labels.</remarks>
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
            _ = MauiPlot1vm!.Plot.PlottableList.Remove(marker!);
            _ = MauiPlot1vm!.Plot.PlottableList.Remove(text!);
        }

        LabelCollection.Clear();

        MauiPlot1vm!.Refresh();
    }

    /// <summary>Removes all crosshair lines and markers from the plot.</summary>
    /// <remarks>The method removes the visual parts of each crosshair from the plot, disposes the crosshair and redraws the
    /// plot. It does nothing when there are no crosshairs.</remarks>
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
            _ = MauiPlot1vm!.Plot.PlottableList.Remove(item.PlotLine!);
            _ = MauiPlot1vm!.Plot.PlottableList.Remove(item.ChartSettings.Crosshair!);
            _ = MauiPlot1vm!.Plot.PlottableList.Remove(item.ChartSettings.Marker!);
            _ = MauiPlot1vm!.Plot.PlottableList.Remove(item.ChartSettings.MarkerText!);
            item.Dispose();
        }

        CrosshairCollection.Clear();

        MauiPlot1vm!.Refresh();
    }

    /// <summary>Removes all axis lines from the plot and releases their resources.</summary>
    /// <remarks>The method removes the drawn lines, disposes each axis line UI element and empties
    /// <see cref="AxisLinesUI"/>. It does not redraw the plot. It does nothing when there are no axis lines.</remarks>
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
            _ = MauiPlot1vm!.Plot.PlottableList.Remove(item.AxisLine!);
            item.Dispose();
        }

        AxisLinesUI.Clear();
    }

    /// <summary>Removes plot data, controls, and labels and releases their resources.</summary>
    /// <remarks>Call this method to empty the plot. It clears everything drawn on the plot, disposes the plot lines and
    /// control menu items, and removes the labels. Afterwards <see cref="PlotLinesCollectionUI"/>,
    /// <see cref="ControlMenu"/> and <see cref="LabelCollection"/> are empty.</remarks>
    public void ClearContent()
    {
        MauiPlot1vm?.Plot.Clear();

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

    /// <summary>Replaces the Y axes with new right-side axes that use the supplied names and colors, and hides the left axis.</summary>
    /// <param name="data">The axis names and their hexadecimal label colors, matched by position. When the lists differ in length, the extra entries are ignored.</param>
    public void YAxesSetup((IList<string> YNames, IList<string> HexColors) data)
    {
        var baseColor = Color.FromHex(CurrentTheme.Axis);

        // hide left axis always, i just want right ones
        HideLeftAxis(baseColor);

        // remove axes from graph and from the list
        foreach (var axis in YAxisList)
        {
            MauiPlot1vm?.Plot.Axes.Remove(axis);
        }

        YAxisList.Clear();

        var axisCount = Math.Min(data.YNames.Count, data.HexColors.Count);
        for (var index = 0; index < axisCount; index++)
        {
            var name = data.YNames[index];
            var color = data.HexColors[index];
            var rightAxis = MauiPlot1vm!.Plot.Axes.AddRightAxis();
            rightAxis.FrameLineStyle.Color = baseColor;
            rightAxis.TickLabelStyle.ForeColor = baseColor;
            rightAxis.MajorTickStyle.Color = baseColor;
            rightAxis.MinorTickStyle.Color = baseColor;
            rightAxis.LabelText = name;
            rightAxis.LabelFontColor = Color.FromHex(color);
            YAxisList.Add(rightAxis);
        }
    }

    /// <summary>Sets the limits of every Y axis in <see cref="YAxisList"/> to the range 0 to 100.</summary>
    /// <remarks>The method then redraws the plot. Use it to reset the Y-axis scale when you do not want automatic
    /// scaling.</remarks>
    public void ManualScaleY()
    {
        foreach (var axis in YAxisList)
        {
            MauiPlot1vm?.Plot.Axes.SetLimitsY(0, ManualYAxisMaximum, axis);
        }

        MauiPlot1vm?.Refresh();
    }

    /// <summary>Applies a theme to the plot, stores it in <see cref="CurrentTheme"/> and redraws the plot.</summary>
    /// <param name="theme">The theme to apply.</param>
    /// <exception cref="ArgumentNullException"><paramref name="theme"/> is null.</exception>
    public void ApplyTheme(ReactivePlotTheme theme)
    {
        ThrowHelper.ThrowIfNull(theme, nameof(theme));

        CurrentTheme = theme;
        var figureBackground = Color.FromHex(theme.FigureBackground);
        var dataBackground = Color.FromHex(theme.DataBackground);
        var axisColor = Color.FromHex(theme.Axis);
        MauiPlot1vm!.Plot.Add.Palette = new Penumbra();
        MauiPlot1vm.Plot.Axes.Color(axisColor);
        MauiPlot1vm.Plot.Grid.MajorLineColor = Color.FromHex(theme.Grid);
        MauiPlot1vm.Plot.FigureBackground.Color = figureBackground;
        MauiPlot1vm.Plot.DataBackground.Color = dataBackground;
        MauiPlot1vm.Plot.Legend.BackgroundColor = Color.FromHex(theme.LegendBackground);
        MauiPlot1vm.Plot.Legend.FontColor = Color.FromHex(theme.LegendForeground);
        MauiPlot1vm.Plot.Legend.OutlineColor = Color.FromHex(theme.LegendForeground);
        MauiPlot1vm.Refresh();
    }

    /// <summary>Adds a blue crosshair that uses the first Y axis and the bottom X axis, and follows the mouse coordinates.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="YAxisList"/> is empty.</exception>
    public void AddCrosshair()
    {
        CrosshairCollection.Add(
            new(
                MauiPlot1vm!,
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

    /// <summary>Checks that two axis limits form a finite range that is not empty.</summary>
    /// <param name="min">The first limit.</param>
    /// <param name="max">The second limit.</param>
    /// <returns><see langword="true"/> when both limits and their difference are finite and the limits differ; otherwise, <see langword="false"/>.</returns>
    private static bool HasFiniteRange(double min, double max) => double.IsFinite(min) && double.IsFinite(max) && Math.Abs(max - min) > 0 && double.IsFinite(max - min);

    /// <summary>Sets the axis limits to the requested values, or to fallback values when the requested range cannot be used.</summary>
    /// <param name="axis">The axis to change.</param>
    /// <param name="min">The requested first limit.</param>
    /// <param name="max">The requested second limit.</param>
    /// <param name="fallbackMin">The first limit to use instead. The default is 0.</param>
    /// <param name="fallbackMax">The second limit to use instead. The default is 1.</param>
    private static void SetFiniteRange(IAxis axis, double min, double max, double fallbackMin = 0, double fallbackMax = 1)
    {
        axis.Min = HasFiniteRange(min, max) ? min : fallbackMin;
        axis.Max = HasFiniteRange(min, max) ? max : fallbackMax;
    }

    /// <summary>Selects a color from a fixed list, based on the number of legend items.</summary>
    /// <typeparam name="T">The type of item in the legend collection.</typeparam>
    /// <param name="legend">The collection whose item count selects the color. It must not be null.</param>
    /// <returns>The name of the selected color.</returns>
    /// <remarks>The position of the color is the remainder after dividing the item count by the number of colors. An empty
    /// legend gets the first color.</remarks>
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

    /// <summary>Creates the plot view if needed, resets the chart collections and adds a date and time bottom axis.</summary>
    /// <param name="grid">The grid that hosts the plot view, or <see langword="null"/>.</param>
    private void InitializeChart(Grid grid)
    {
        if (MauiPlot1vm is null)
        {
            MauiPlot1vm = new();
            ApplyTheme(ReactivePlotTheme.Dark);
            grid?.Children.Clear();
            grid?.Children.Add(MauiPlot1vm);
        }

        PlotLinesCollectionUI = [];
        ControlMenu = [];
        AxisLinesUI = [];
        CrosshairCollection = [];
        LabelCollection = [];
        Axes.Clear();
        LeftPanelVisibility = true;
        MouseCoordinatesObservable = new();
        YAxisList.Clear();
        XAxis1 = MauiPlot1vm!.Plot.Axes.AddBottomAxis();
        CreateAxisWithTimeStamp();
    }

    /// <summary>Copies changes of the chart point count settings to every plot line.</summary>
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

    /// <summary>Sets up the axis colors, labels and units.</summary>
    /// <remarks>The method hides the left axis, sets the X-axis colors and adds three right Y axes. Their labels and colors
    /// are for phase (degrees), displacement (micrometres) and temperature (degrees Celsius). Call it while the plot is
    /// being set up, before data is shown.</remarks>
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
            var rightAxis = MauiPlot1vm!.Plot.Axes.AddRightAxis();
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

    /// <summary>Hides the right property panel.</summary>
    private void CollapseRightPropertyPanel() => RightPropertyVisibility = false;

    /// <summary>Writes a log entry when sending the mouse location fails.</summary>
    /// <param name="exception">The error that occurred.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void LogMouseLocationError(Exception exception) => MouseLocationErrorLog(Logger, exception);

    /// <summary>Hides the left axis labels and ticks and sets the color of its frame line.</summary>
    /// <param name="color">The color of the left axis frame line.</param>
    /// <remarks>The labels and ticks take the data background color of the current theme, so they cannot be seen. The frame
    /// line stays visible in <paramref name="color"/>.</remarks>
    private void HideLeftAxis(in Color color)
    {
        var l = MauiPlot1vm?.Plot.Axes.Left;
        var backColour = Color.FromHex(CurrentTheme.DataBackground);
        l!.Label.ForeColor = backColour;
        l.FrameLineStyle.Color = color;
        l.TickLabelStyle.ForeColor = backColour;
        l.MajorTickStyle.Color = backColour;
        l.MinorTickStyle.Color = backColour;
    }
}
