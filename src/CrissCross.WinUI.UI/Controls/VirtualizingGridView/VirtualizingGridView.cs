// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation.Collections;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>
/// Shows selectable items that wrap into rows or columns. Containers exist only for the items near the visible area.
/// <para>In order to work properly all items must have the same size.</para>
/// </summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class VirtualizingGridView : ListView
{
    /// <summary>Property for <see cref="Orientation"/>.</summary>
    public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
        nameof(Orientation),
        typeof(Orientation),
        typeof(VirtualizingGridView),
        new(Orientation.Vertical, OnOrientationPropertyChanged));

    /// <summary>Property for <see cref="SpacingMode"/>.</summary>
    public static readonly DependencyProperty SpacingModeProperty = DependencyProperty.Register(
        nameof(SpacingMode),
        typeof(SpacingMode),
        typeof(VirtualizingGridView),
        new(SpacingMode.Uniform, OnPanelPropertyChanged));

    /// <summary>Property for <see cref="StretchItems"/>.</summary>
    public static readonly DependencyProperty StretchItemsProperty = DependencyProperty.Register(
        nameof(StretchItems),
        typeof(bool),
        typeof(VirtualizingGridView),
        new(false, OnPanelPropertyChanged));

    /// <summary>The number of pages that are kept around the visible area.</summary>
    private const double CachePages = 1D;

    /// <summary>The width taken off each cell against rounding errors.</summary>
    private const double CellSlack = 0.01;

    /// <summary>The first container, whose size counts for all items.</summary>
    private FrameworkElement? _firstContainer;

    /// <summary>The natural size of one item, or an empty size before the first item is measured.</summary>
    private Size _itemSize = Size.Empty;

    /// <summary>Initializes a new instance of the <see cref="VirtualizingGridView"/> class.</summary>
    public VirtualizingGridView()
    {
        DefaultStyleKey = typeof(VirtualizingGridView);
        SizeChanged += OnSizeChanged;
    }

    /// <summary>Gets or sets the direction in which the rows follow each other. The default value is Vertical.</summary>
    /// <remarks>A change also turns scrolling on in the new direction and off in the other one.</remarks>
    public Orientation Orientation
    {
        get => (Orientation)GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>Gets or sets the spacing mode used when arranging the items. The default value is Uniform.</summary>
    public SpacingMode SpacingMode
    {
        get => (SpacingMode)GetValue(SpacingModeProperty);
        set => SetValue(SpacingModeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the items grow to fill the remaining space of a row.</summary>
    /// <remarks>
    /// The MaxWidth and MaxHeight properties of the ItemContainerStyle can be used to limit the stretching.
    /// In this case the use of the remaining space will be determined by the SpacingMode property.
    /// </remarks>
    public bool StretchItems
    {
        get => (bool)GetValue(StretchItemsProperty);
        set => SetValue(StretchItemsProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{GetType().Name}, {Items.Count} items";

    /// <summary>Calculates the cell of an item together with the space around it.</summary>
    /// <param name="mode">How the unused space is distributed.</param>
    /// <param name="stretch">Whether the items grow.</param>
    /// <param name="rowWidth">The length of a row.</param>
    /// <param name="itemWidth">The natural length of an item along the row.</param>
    /// <param name="maximum">The largest length of an item.</param>
    /// <returns>The length of a cell, and the margin at both ends of a row. The margin can be negative.</returns>
    internal static (double Slot, double Margin) GetSlot(SpacingMode mode, bool stretch, double rowWidth, double itemWidth, double maximum)
    {
        const double half = 0.5;
        var perRow = WrapMetrics.GetItemsPerRow(rowWidth, itemWidth, 1);
        var width = stretch ? WrapMetrics.GetStretchedWidth(rowWidth, itemWidth, perRow, maximum) : itemWidth;
        var (inner, outer) = WrapMetrics.GetSpacing(mode, rowWidth, width, perRow);

        // Each cell holds half of the space on both sides of its item. The slack keeps rounding from moving an item to the next row.
        return (Math.Max(0D, width + inner - CellSlack), outer - (inner * half));
    }

    /// <summary>Applies the orientation, the spacing and the item size to the items panel.</summary>
    protected virtual void InitializeItemsPanel()
    {
        if (ItemsPanelRoot is not ItemsWrapGrid panel)
        {
            return;
        }

        panel.CacheLength = CachePages;
        panel.Orientation = Orientation == Orientation.Vertical ? Orientation.Horizontal : Orientation.Vertical;
        if (_itemSize.IsEmpty || ActualWidth <= 0D || ActualHeight <= 0D)
        {
            return;
        }

        if (Orientation == Orientation.Vertical)
        {
            ArrangeRows(panel);
            return;
        }

        ArrangeColumns(panel);
    }

    /// <summary>Takes the size of the first new container as the size of all items.</summary>
    /// <param name="element">The container.</param>
    /// <param name="item">The item to show.</param>
    protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
    {
        base.PrepareContainerForItemOverride(element, item);
        if (_firstContainer is not null || element is not FrameworkElement container)
        {
            return;
        }

        _firstContainer = container;
        container.SizeChanged += OnContainerSizeChanged;
    }

    /// <summary>Measures the items again after all of them were replaced.</summary>
    /// <param name="e">The change data.</param>
    protected override void OnItemsChanged(object e)
    {
        base.OnItemsChanged(e);
        if (e is not IVectorChangedEventArgs { CollectionChange: CollectionChange.Reset })
        {
            return;
        }

        ResetItemSize();
    }

    /// <summary>Measures the items again with the new template.</summary>
    /// <param name="oldItemTemplate">The previous template.</param>
    /// <param name="newItemTemplate">The new template.</param>
    protected override void OnItemTemplateChanged(DataTemplate oldItemTemplate, DataTemplate newItemTemplate)
    {
        base.OnItemTemplateChanged(oldItemTemplate, newItemTemplate);
        ResetItemSize();
    }

    /// <summary>Applies the new orientation to the panel and to the scroll viewer.</summary>
    /// <param name="d">The view.</param>
    /// <param name="e">The change data.</param>
    private static void OnOrientationPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var isVertical = (Orientation)e.NewValue == Orientation.Vertical;
        ScrollViewer.SetVerticalScrollMode(d, isVertical ? ScrollMode.Auto : ScrollMode.Disabled);
        ScrollViewer.SetVerticalScrollBarVisibility(d, isVertical ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled);
        ScrollViewer.SetHorizontalScrollMode(d, isVertical ? ScrollMode.Disabled : ScrollMode.Auto);
        ScrollViewer.SetHorizontalScrollBarVisibility(d, isVertical ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto);
        ((VirtualizingGridView)d).InitializeItemsPanel();
    }

    /// <summary>Applies a changed option to the panel.</summary>
    /// <param name="d">The view.</param>
    /// <param name="e">The change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPanelPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((VirtualizingGridView)d).InitializeItemsPanel();

    /// <summary>Sizes the cells for rows that follow each other downwards.</summary>
    /// <param name="panel">The items panel.</param>
    private void ArrangeRows(ItemsWrapGrid panel)
    {
        var length = ActualWidth - Padding.Left - Padding.Right;
        var maximum = _firstContainer?.MaxWidth ?? double.PositiveInfinity;
        var (slot, margin) = GetSlot(SpacingMode, StretchItems, length, _itemSize.Width, maximum);
        panel.ItemWidth = slot;
        panel.ItemHeight = _itemSize.Height;
        panel.Margin = new(margin, 0D, margin, 0D);
    }

    /// <summary>Sizes the cells for columns that follow each other to the right.</summary>
    /// <param name="panel">The items panel.</param>
    private void ArrangeColumns(ItemsWrapGrid panel)
    {
        var length = ActualHeight - Padding.Top - Padding.Bottom;
        var maximum = _firstContainer?.MaxHeight ?? double.PositiveInfinity;
        var (slot, margin) = GetSlot(SpacingMode, StretchItems, length, _itemSize.Height, maximum);
        panel.ItemWidth = _itemSize.Width;
        panel.ItemHeight = slot;
        panel.Margin = new(0D, margin, 0D, margin);
    }

    /// <summary>Distributes the space of the new size.</summary>
    /// <param name="sender">The view.</param>
    /// <param name="e">The old and new sizes.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnSizeChanged(object sender, SizeChangedEventArgs e) => InitializeItemsPanel();

    /// <summary>Remembers the natural size of the first container.</summary>
    /// <param name="sender">The container.</param>
    /// <param name="e">The old and new sizes.</param>
    private void OnContainerSizeChanged(object sender, SizeChangedEventArgs e)
    {
        var container = (FrameworkElement)sender;
        container.SizeChanged -= OnContainerSizeChanged;
        _itemSize = container.DesiredSize;
        InitializeItemsPanel();
    }

    /// <summary>Forgets the item size, so that the next container is measured without limits.</summary>
    private void ResetItemSize()
    {
        _firstContainer?.SizeChanged -= OnContainerSizeChanged;
        _firstContainer = null;
        _itemSize = Size.Empty;
        if (ItemsPanelRoot is not ItemsWrapGrid panel)
        {
            return;
        }

        panel.ItemWidth = double.NaN;
        panel.ItemHeight = double.NaN;
    }
}
