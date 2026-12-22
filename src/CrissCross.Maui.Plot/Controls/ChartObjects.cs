// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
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
using PlotColor = CrissCross.Plot.Color;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>
/// Represents a collection of chart-related objects and appearance settings for managing visual elements such as
/// crosshairs, markers, and labels within a plot. Provides properties and methods to control the visibility, styling,
/// and interaction of these elements in an MAUI desktop environment.
/// </summary>
/// <remarks>This class is intended for use with MAUI plots and supports reactive updates to appearance and
/// visibility properties. It enables dynamic control of chart elements, including crosshair and marker display, color
/// customization, and visibility toggling. Thread safety is not guaranteed; access from multiple threads should be
/// synchronized. The class is supported only on cross-platform desktops.</remarks>
[System.Diagnostics.DebuggerDisplay("ChartObjects: {Crosshair}")]
public partial class ChartObjects : RxObject, IAppearance
{
    /// <summary>The default chart item name.</summary>
    private const string DefaultItemName = "---";

    /// <summary>The default chart item color.</summary>
    private const string DefaultColor = "Green";

    /// <summary>The visible state value.</summary>
    private const string VisibleState = "Visible";

    /// <summary>The invisible state value.</summary>
    private const string InvisibleState = "Invisible";

    /// <summary>The default chart line width.</summary>
    private const double DefaultLineWidth = 3;

    /// <summary>The cursor marker size.</summary>
    private const float CursorMarkerSize = 17;

    /// <summary>The cursor marker stroke width.</summary>
    private const float CursorMarkerLineWidth = 2;

    /// <summary>The cursor marker text offset.</summary>
    private const float CursorMarkerTextOffset = 7;

    /// <summary>Whether the cursor crosshair, marker and text label are shown. They stay hidden while the item is invisible. The default is <c>false</c>.</summary>
    [Reactive]
    private bool _isCrossHairVisible;

    /// <summary>An optional icon for the chart item. It is null until you set it.</summary>
    [Reactive]
    private string? _icon;

    /// <summary>The automatic scaling flag of the chart item. The default is <c>false</c>.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>The item color, as a color name or a hexadecimal code that starts with "#". Blank or unknown values are drawn as white.</summary>
    [Reactive]
    private string? _color;

    /// <summary>The color of the text for the item, as a hexadecimal code. The default is "#FFD3D3D3", a light grey.</summary>
    [Reactive]
    private string? _colorText;

    /// <summary>A number to display for the item. The default is 0.</summary>
    [Reactive]
    private int _displayedValue;

    /// <summary>Whether the item is ticked. Changing it sets <c>Visibility</c> once the appearance subscriptions are active. The default is <c>true</c>.</summary>
    [Reactive]
    private bool _isChecked;

    /// <summary>Whether plot updates are paused for the item. The default is <c>false</c>.</summary>
    [Reactive]
    private bool _isPaused;

    /// <summary>The visible flag of the item. The default is <c>true</c>.</summary>
    [Reactive]
    private bool _isVisible;

    /// <summary>The visibility state, either "Visible" or "Invisible". The default is "Visible".</summary>
    [Reactive]
    private string? _visibility;

    /// <summary>The name of the chart item.</summary>
    [Reactive]
    private string? _itemName;

    /// <summary>The width of the plotted line, in pixels. The default is 3.</summary>
    [Reactive]
    private double _lineWidth;

    /// <summary>The opacity of the item's check box, as text. The default is "1".</summary>
    [Reactive]
    private string? _opacityCheckBox;

    /// <summary>Initializes a new instance of the <see cref="ChartObjects"/> class. It uses the name "---" and the color "Green".</summary>
    public ChartObjects()
        : this(DefaultItemName)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ChartObjects"/> class. It uses the color "Green".</summary>
    /// <param name="itemName">The name of the chart item to be displayed.</param>
    public ChartObjects(string itemName)
        : this(itemName, DefaultColor)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ChartObjects"/> class.</summary>
    /// <param name="itemName">The name of the chart item to be displayed.</param>
    /// <param name="color">The color of the chart item, as a color name or a hexadecimal code that starts with "#".</param>
    public ChartObjects(string itemName, string color)
    {
        Color = color;
        ItemName = itemName;
        ColorText = "#FFD3D3D3";
        OpacityCheckBox = "1";
        LineWidth = DefaultLineWidth;
        IsVisible = true;
        IsChecked = true;
        DisplayedValue = 0;
        Visibility = VisibleState;
        AutoScale = false;
        IsPaused = false;
        IsCrossHairVisible = false;
        Crosshair = new();
        Marker = new();
        MarkerText = new();
    }

    /// <summary>Gets or sets the crosshair configuration used for rendering or interaction purposes.</summary>
    public Crosshair Crosshair { get; set; }

    /// <summary>Gets or sets the marker associated with the current instance.</summary>
    public Marker Marker { get; set; }

    /// <summary>Gets or sets the text displayed by the marker.</summary>
    public Text MarkerText { get; set; }

    /// <summary>Gets or sets the command that is executed when the checked state changes.</summary>
    /// <remarks>This command can be bound to UI elements to handle changes in checked or selected state, such
    /// as toggling a checkbox. The command executes with no parameters and does not return a value.</remarks>
    public ReactiveCommand<Unit, Unit>? IsCheckedCmd { get; set; }

    /// <summary>Adds a crosshair, a marker and a text label to the plot to highlight cursor positions. All three start hidden.</summary>
    /// <param name="avaPlot">The plot that receives the elements. If it is null, the method does nothing.</param>
    /// <param name="colorName">A color name or a hexadecimal code that starts with "#". Blank or unknown values give white.</param>
    public void CreateCursorValues(MauiPlot avaPlot, string colorName)
    {
        if (avaPlot is null)
        {
            return;
        }

        // Create a crosshair to highlight the point under the cursor
        Crosshair = avaPlot.Plot.Add.Crosshair(0, 0);
        Crosshair.IsVisible = false;
        Crosshair!.LineColor = ResolveColor(colorName);

        // Create a marker to highlight the point under the cursor
        Marker = avaPlot!.Plot.Add.Marker(0, 0);
        Marker.Shape = MarkerShape.OpenCircle;
        Marker.Size = CursorMarkerSize;
        Marker.LineWidth = CursorMarkerLineWidth;
        Marker.IsVisible = false;
        Marker!.Color = ResolveColor(colorName);

        // Create a text label to place near the highlighted value
        MarkerText = avaPlot!.Plot.Add.Text(" ", 0, 0);
        MarkerText.LabelAlignment = Alignment.LowerLeft;
        MarkerText.LabelBold = true;
        MarkerText.OffsetX = CursorMarkerTextOffset;
        MarkerText.OffsetY = -CursorMarkerTextOffset;
        MarkerText.IsVisible = false;
        MarkerText!.LabelFontColor = ResolveColor(colorName);
        MarkerText.LabelStyle.BackgroundColor = Colors.White;
    }

    /// <summary>Keeps the appearance and visibility of a plotted item, and of the cursor elements, in step with these settings.
    /// It applies changes to line width, color, visibility and the crosshair flag, until this object is disposed.</summary>
    /// <typeparam name="T">The type of the plotted item. It must have a line and a marker and be able to be plotted.</typeparam>
    /// <param name="plot">The plot control to refresh after a change to line width, color or visibility.</param>
    /// <param name="plotable">The plotted item that receives the line width, line color and visibility.</param>
    public void AppearanceSubsriptions<T>(MauiPlot plot, T plotable)
        where T : IHasLine, IHasMarker, IPlottable
    {
        _ = this.WhenAnyValue(static x => x.LineWidth, static x => x.Color, static x => x.Visibility, static (width, color, visibility) => (Value1: width, Value2: color, Value3: visibility))
            .SubscribeSynchronized(plot.Plot, x =>
            {
                var color = ResolveColor(x.Value2);
                plotable!.LineStyle.Width = (float)x.Value1;
                plotable!.LineStyle.Color = color;
                IsChecked = x.Value3 != InvisibleState;
                plotable!.IsVisible = x.Value3 != InvisibleState;
                Crosshair!.LineColor = color;
                Marker!.Color = color;
                MarkerText!.LabelFontColor = color;
                plot.Refresh();
            })
            .DisposeWith(Disposables);

        _ = this.WhenAnyValue(static x => x.IsChecked)
            .Subscribe(x => Visibility = !x ? InvisibleState : VisibleState)
            .DisposeWith(Disposables);

        _ = this.WhenAnyValue(static x => x.IsCrossHairVisible, static x => x.Visibility, static (visible, visibility) => (Value1: visible, Value2: visibility))
            .SubscribeSynchronized(plot.Plot, x =>
            {
                var visibility = x.Value1 && x.Value2 != InvisibleState;
                Marker.IsVisible = visibility;
                Crosshair.IsVisible = visibility;
                MarkerText.IsVisible = visibility;
            })
            .DisposeWith(Disposables);
    }

    /// <summary>Keeps the appearance and visibility of the cursor crosshair, marker and text label in step with these settings.</summary>
    /// <param name="avaPlot">The plot control to refresh when appearance-related properties change.</param>
    /// <remarks>This method establishes reactive subscriptions to properties such as line width, color,
    /// visibility, and crosshair state. When these properties change, the plot control is refreshed to reflect the
    /// updated appearance. This ensures that UI elements remain synchronized with the underlying data model.</remarks>
    public void AppearanceSubsriptions(MauiPlot avaPlot)
    {
        _ = this.WhenAnyValue(static x => x.LineWidth, static x => x.Color, static x => x.Visibility, static (width, color, visibility) => (Value1: width, Value2: color, Value3: visibility))
            .SubscribeSynchronized(avaPlot.Plot, x =>
            {
                var color = ResolveColor(x.Value2);
                IsChecked = x.Value3 != InvisibleState;
                Crosshair!.LineColor = color;
                Marker!.Color = color;
                MarkerText!.LabelFontColor = color;
                avaPlot.Refresh();
            })
            .DisposeWith(Disposables);

        _ = this.WhenAnyValue(static x => x.IsChecked)
            .Subscribe(x => Visibility = !x ? InvisibleState : VisibleState)
            .DisposeWith(Disposables);

        _ = this.WhenAnyValue(static x => x.IsCrossHairVisible, static x => x.Visibility, static (visible, visibility) => (Value1: visible, Value2: visibility))
            .SubscribeSynchronized(avaPlot.Plot, x =>
            {
                var visibility = x.Value1 && x.Value2 != InvisibleState;
                Marker.IsVisible = visibility;
                Crosshair.IsVisible = visibility;
                MarkerText.IsVisible = visibility;
            })
            .DisposeWith(Disposables);
    }

    /// <summary>Does nothing. The method has an empty body and creates no subscription.</summary>
    public void CrosshairSubscription() { }

    /// <summary>Releases the checked command and the other resources of this object.</summary>
    /// <param name="disposing"><c>true</c> to release managed resources; otherwise, <c>false</c>. The checked command is disposed in both cases.</param>
    protected override void Dispose(bool disposing)
    {
        IsCheckedCmd?.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>Converts a color name or hexadecimal code to a plot color.</summary>
    /// <param name="colorName">A system color name, or a hexadecimal code that starts with "#". It may be null.</param>
    /// <returns>The matching plot color, or white if the value is blank, unknown or not a valid hexadecimal code.</returns>
    private static PlotColor ResolveColor(string? colorName)
    {
        if (string.IsNullOrWhiteSpace(colorName))
        {
            return Colors.White;
        }

        if (colorName!.StartsWith('#'))
        {
            try
            {
                return PlotColor.FromHex(colorName!);
            }
            catch (FormatException)
            {
                return Colors.White;
            }
        }

        var systemColor = System.Drawing.Color.FromName(colorName);
        return systemColor.A == 0
               && !string.Equals(
                   colorName,
                   nameof(System.Drawing.Color.Transparent),
                   StringComparison.OrdinalIgnoreCase)
            ? Colors.White
            : PlotColor.FromColor(systemColor);
    }
}
