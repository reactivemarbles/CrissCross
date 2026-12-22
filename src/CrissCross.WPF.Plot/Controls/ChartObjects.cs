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
using PlotColor = CrissCross.Plot.Color;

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
/// Holds the appearance settings of one item on a chart, together with its cursor crosshair, marker and text label.
/// Its properties and methods control how these elements look and whether they are visible.
/// </summary>
/// <remarks>This class works with WPF plots. After you call an appearance subscription method, changes to the settings are applied to the plot.
/// The class is not guaranteed to be thread safe, so synchronize access from more than one thread. It runs only on Windows.</remarks>
[System.Diagnostics.DebuggerDisplay("ChartObjects: {Crosshair}")]
[SupportedOSPlatform("windows")]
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

    /// <summary>Whether the cursor crosshair, marker and label are requested. They stay hidden while the item is invisible. The default is false.</summary>
    [Reactive]
    private bool _isCrossHairVisible;

    /// <summary>The icon for the item, or null if none is set.</summary>
    [Reactive]
    private string? _icon;

    /// <summary>Whether automatic scaling is requested for the item. The default is false.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>The item color, as a color name or a hexadecimal string that starts with "#". The default is "Green".</summary>
    [Reactive]
    private string? _color;

    /// <summary>The color for the item text, as a hexadecimal string. The default is "#FFD3D3D3", a light gray.</summary>
    [Reactive]
    private string? _colorText;

    /// <summary>The number held as the displayed value of the item. The default is 0.</summary>
    [Reactive]
    private int _displayedValue;

    /// <summary>Whether the item is checked. Clearing it sets the visibility to "Invisible". The default is true.</summary>
    [Reactive]
    private bool _isChecked;

    /// <summary>Whether display updates for the item are paused. The default is false.</summary>
    [Reactive]
    private bool _isPaused;

    /// <summary>The visible flag of the item. The default is true.</summary>
    [Reactive]
    private bool _isVisible;

    /// <summary>The visibility state, normally "Visible" or "Invisible". The default is "Visible".</summary>
    [Reactive]
    private string? _visibility;

    /// <summary>The name of the chart item. The default is "---".</summary>
    [Reactive]
    private string? _itemName;

    /// <summary>The width of the plot line. The default is 3.</summary>
    [Reactive]
    private double _lineWidth;

    /// <summary>The opacity value for the item check box, held as text. The default is "1".</summary>
    [Reactive]
    private string? _opacityCheckBox;

    /// <summary>Initializes a new instance of the <see cref="ChartObjects"/> class. The name is "---" and the color is "Green".</summary>
    public ChartObjects()
        : this(DefaultItemName)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ChartObjects"/> class. The color is "Green".</summary>
    /// <param name="itemName">The name of the chart item to show.</param>
    public ChartObjects(string itemName)
        : this(itemName, DefaultColor)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ChartObjects"/> class.</summary>
    /// <param name="itemName">The name of the chart item to show.</param>
    /// <param name="color">The item color, as a color name or a hexadecimal string that starts with "#".</param>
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

    /// <summary>Gets or sets the crosshair that marks the point under the cursor.</summary>
    public Crosshair Crosshair { get; set; }

    /// <summary>Gets or sets the marker that highlights the point under the cursor.</summary>
    public Marker Marker { get; set; }

    /// <summary>Gets or sets the text label shown next to the marker.</summary>
    public Text MarkerText { get; set; }

    /// <summary>Gets or sets the command to run when the checked state changes, or null if none is set.</summary>
    /// <remarks>You can bind this command to a user interface element, such as a check box.
    /// The command takes no input and returns no value. This class does not run it, but disposes it when the object is disposed.</remarks>
    public ReactiveCommand<Unit, Unit>? IsCheckedCmd { get; set; }

    /// <summary>Adds a hidden crosshair, marker and text label to the plot, used to highlight the point under the cursor.</summary>
    /// <param name="wpfPlot">The plot control that receives the elements. If it is null, the method does nothing.</param>
    /// <param name="colorName">A color name or hexadecimal string. A blank or unrecognised value gives white.</param>
    public void CreateCursorValues(WpfPlot wpfPlot, string colorName)
    {
        if (wpfPlot is null)
        {
            return;
        }

        // Create a crosshair to highlight the point under the cursor
        Crosshair = wpfPlot.Plot.Add.Crosshair(0, 0);
        Crosshair.IsVisible = false;
        Crosshair!.LineColor = ResolveColor(colorName);

        // Create a marker to highlight the point under the cursor
        Marker = wpfPlot!.Plot.Add.Marker(0, 0);
        Marker.Shape = MarkerShape.OpenCircle;
        Marker.Size = CursorMarkerSize;
        Marker.LineWidth = CursorMarkerLineWidth;
        Marker.IsVisible = false;
        Marker!.Color = ResolveColor(colorName);

        // Create a text label to place near the highlighted value
        MarkerText = wpfPlot!.Plot.Add.Text(" ", 0, 0);
        MarkerText.LabelAlignment = Alignment.LowerLeft;
        MarkerText.LabelBold = true;
        MarkerText.OffsetX = CursorMarkerTextOffset;
        MarkerText.OffsetY = -CursorMarkerTextOffset;
        MarkerText.IsVisible = false;
        MarkerText!.LabelFontColor = ResolveColor(colorName);
        MarkerText.LabelStyle.BackgroundColor = Colors.White;
    }

    /// <summary>Keeps a plot item in step with these settings, and refreshes the plot when line width, color or visibility changes.</summary>
    /// <typeparam name="T">The type of the plot item. It must have a line and a marker.</typeparam>
    /// <param name="plot">The plot control to refresh.</param>
    /// <param name="plotable">The plot item that receives the line width, color and visibility.</param>
    /// <remarks>The current settings are applied at once. The method also keeps the checked state and visibility in step,
    /// and shows or hides the cursor elements. The subscriptions end when this object is disposed.</remarks>
    public void AppearanceSubsriptions<T>(WpfPlot plot, T plotable)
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

    /// <summary>Keeps the cursor elements in step with these settings, without a separate plot item.</summary>
    /// <param name="wpfPlot">The plot control to refresh when line width, color or visibility changes.</param>
    /// <remarks>The method watches line width, color, visibility, checked state and crosshair state.
    /// It applies the color and visibility to the crosshair, marker and label. The current settings are applied at once.
    /// The plot is refreshed after a change to line width, color or visibility. The subscriptions end when this object is disposed.</remarks>
    public void AppearanceSubsriptions(WpfPlot wpfPlot)
    {
        _ = this.WhenAnyValue(static x => x.LineWidth, static x => x.Color, static x => x.Visibility, static (width, color, visibility) => (Value1: width, Value2: color, Value3: visibility))
            .SubscribeSynchronized(wpfPlot.Plot, x =>
            {
                var color = ResolveColor(x.Value2);
                IsChecked = x.Value3 != InvisibleState;
                Crosshair!.LineColor = color;
                Marker!.Color = color;
                MarkerText!.LabelFontColor = color;
                wpfPlot.Refresh();
            })
            .DisposeWith(Disposables);

        _ = this.WhenAnyValue(static x => x.IsChecked)
            .Subscribe(x => Visibility = !x ? InvisibleState : VisibleState)
            .DisposeWith(Disposables);

        _ = this.WhenAnyValue(static x => x.IsCrossHairVisible, static x => x.Visibility, static (visible, visibility) => (Value1: visible, Value2: visibility))
            .SubscribeSynchronized(wpfPlot.Plot, x =>
            {
                var visibility = x.Value1 && x.Value2 != InvisibleState;
                Marker.IsVisible = visibility;
                Crosshair.IsVisible = visibility;
                MarkerText.IsVisible = visibility;
            })
            .DisposeWith(Disposables);
    }

    /// <summary>Does nothing. The appearance subscription methods handle crosshair visibility.</summary>
    public void CrosshairSubscription() { }

    /// <summary>Disposes the checked state command and releases the other resources of this object.</summary>
    /// <param name="disposing"><c>true</c> to release managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        IsCheckedCmd?.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>Converts a color name or hexadecimal string to a plot color.</summary>
    /// <param name="colorName">A color name, or a hexadecimal string that starts with "#".</param>
    /// <returns>The matching color, or white when the value is null, blank or not recognised.</returns>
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
