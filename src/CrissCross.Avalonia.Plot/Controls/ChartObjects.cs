// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;
using PlotColor = CrissCross.Plot.Color;

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>
/// Represents a collection of chart-related objects and appearance settings for managing visual elements such as
/// crosshairs, markers, and labels within a plot. Provides properties and methods to control the visibility, styling,
/// and interaction of these elements in an Avalonia desktop environment.
/// </summary>
/// <remarks>This class is intended for use with Avalonia plots and supports reactive updates to appearance and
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

    /// <summary>Whether the crosshair, marker and marker text are wanted. They stay hidden while the item is invisible. The default is <see langword="false"/>.</summary>
    [Reactive]
    private bool _isCrossHairVisible;

    /// <summary>The icon for the chart item. The default is <see langword="null"/>.</summary>
    [Reactive]
    private string? _icon;

    /// <summary>Whether automatic scaling is wanted for the item. The default is <see langword="false"/>.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>The item color, as a system color name or a hexadecimal color code. An unknown value is drawn as white. The default is <c>Green</c>.</summary>
    [Reactive]
    private string? _color;

    /// <summary>The text color, as a hexadecimal color code. The default is <c>#FFD3D3D3</c>, a light gray.</summary>
    [Reactive]
    private string? _colorText;

    /// <summary>The number held as the item's displayed value. The default is 0.</summary>
    [Reactive]
    private int _displayedValue;

    /// <summary>Whether the item is selected for display. The default is <see langword="true"/>.</summary>
    [Reactive]
    private bool _isChecked;

    /// <summary>Whether live updates of the item are paused. The default is <see langword="false"/>.</summary>
    [Reactive]
    private bool _isPaused;

    /// <summary>The visibility flag of the item. The default is <see langword="true"/>.</summary>
    [Reactive]
    private bool _isVisible;

    /// <summary>The visibility state, <c>Visible</c> or <c>Invisible</c>. The default is <c>Visible</c>.</summary>
    [Reactive]
    private string? _visibility;

    /// <summary>The display name of the item. The default is <c>---</c>.</summary>
    [Reactive]
    private string? _itemName;

    /// <summary>The width of the plot line. The default is 3.</summary>
    [Reactive]
    private double _lineWidth;

    /// <summary>The opacity setting for the item's check box, held as text. The default is <c>1</c>.</summary>
    [Reactive]
    private string? _opacityCheckBox;

    /// <summary>Initializes a new instance of the <see cref="ChartObjects"/> class.</summary>
    public ChartObjects()
        : this(DefaultItemName)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ChartObjects"/> class.</summary>
    /// <param name="itemName">The name of the chart item to be displayed.</param>
    public ChartObjects(string itemName)
        : this(itemName, DefaultColor)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ChartObjects"/> class.</summary>
    /// <param name="itemName">The name of the chart item to be displayed.</param>
    /// <param name="color">The color used to represent the chart item.</param>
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

    /// <summary>Initializes visual elements on the specified plot to highlight cursor positions, including a crosshair,
    /// marker, and text label using the provided color.</summary>
    /// <param name="avaPlot">The plot control that receives the new elements. If it is <see langword="null"/>, nothing happens.</param>
    /// <param name="colorName">A system color name or a hexadecimal color code. An empty or unknown value gives white.</param>
    /// <remarks>The new elements are hidden and replace <see cref="Crosshair"/>, <see cref="Marker"/> and <see cref="MarkerText"/>.</remarks>
    public void CreateCursorValues(AvaPlot avaPlot, string colorName)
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

    /// <summary>Synchronizes the appearance and visibility properties of the specified plotable object with the current
    /// view model state and updates the provided AvaPlot accordingly.</summary>
    /// <typeparam name="T">The kind of plot item, which must have a line and a marker.</typeparam>
    /// <param name="plot">The plot control to refresh when the line width, color or visibility changes.</param>
    /// <param name="plotable">The plot item whose line width, line color and visibility follow these settings.</param>
    public void AppearanceSubsriptions<T>(AvaPlot plot, T plotable)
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

    /// <summary>Keeps the crosshair, marker and marker text in step with these settings, and refreshes the plot after appearance changes.</summary>
    /// <param name="avaPlot">The plot control to refresh when appearance-related properties change.</param>
    /// <remarks>This method establishes reactive subscriptions to properties such as line width, color,
    /// visibility, and crosshair state. When these properties change, the plot control is refreshed to reflect the
    /// updated appearance. This ensures that UI elements remain synchronized with the underlying data model.</remarks>
    public void AppearanceSubsriptions(AvaPlot avaPlot)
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

    /// <summary>Does nothing. This method creates no crosshair subscription.</summary>
    public void CrosshairSubscription() { }

    /// <summary>Releases unmanaged and - optionally - managed resources, including <see cref="IsCheckedCmd"/>.</summary>
    /// <param name="disposing"><see langword="true"/> to release managed resources; otherwise, <see langword="false"/>.</param>
    protected override void Dispose(bool disposing)
    {
        IsCheckedCmd?.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>Converts a color name or hexadecimal color code to a plot color.</summary>
    /// <param name="colorName">A system color name, or a hexadecimal color code that starts with <c>#</c>.</param>
    /// <returns>The matching color, or white when the value is empty, unknown or badly formed.</returns>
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
