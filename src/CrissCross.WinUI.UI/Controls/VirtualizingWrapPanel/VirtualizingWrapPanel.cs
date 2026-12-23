// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Wraps equally sized items into rows or columns and creates elements only for those near the visible area.</summary>
/// <remarks>Place the panel in a <see cref="ScrollViewer"/> and set its items source and item template.</remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class VirtualizingWrapPanel : VirtualizingPanelBase
{
    /// <summary>Property for <see cref="SpacingMode"/>.</summary>
    public static readonly DependencyProperty SpacingModeProperty = DependencyProperty.Register(
        nameof(SpacingMode),
        typeof(SpacingMode),
        typeof(VirtualizingWrapPanel),
        new(SpacingMode.Uniform, OnLayoutPropertyChanged));

    /// <summary>Property for <see cref="Orientation"/>.</summary>
    public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
        nameof(Orientation),
        typeof(Orientation),
        typeof(VirtualizingWrapPanel),
        new(Orientation.Vertical, static (d, e) =>
        {
            ((VirtualizingWrapPanel)d).OnOrientationChanged();
            OnLayoutPropertyChanged(d, e);
        }));

    /// <summary>Property for <see cref="ItemSize"/>.</summary>
    public static readonly DependencyProperty ItemSizeProperty = DependencyProperty.Register(
        nameof(ItemSize),
        typeof(Size),
        typeof(VirtualizingWrapPanel),
        new(Size.Empty, OnLayoutPropertyChanged));

    /// <summary>Property for <see cref="StretchItems"/>.</summary>
    public static readonly DependencyProperty StretchItemsProperty = DependencyProperty.Register(
        nameof(StretchItems),
        typeof(bool),
        typeof(VirtualizingWrapPanel),
        new(false, OnLayoutPropertyChanged));

    /// <summary>The largest size of an item, taken from the first element.</summary>
    private Size _maximumSize = new(double.PositiveInfinity, double.PositiveInfinity);

    /// <summary>Indicates that <see cref="ChildSize"/> comes from the current items.</summary>
    private bool _isMeasured;

    /// <summary>Gets or sets the spacing mode used when arranging the items. The default value is Uniform.</summary>
    public SpacingMode SpacingMode
    {
        get => (SpacingMode)GetValue(SpacingModeProperty);
        set => SetValue(SpacingModeProperty, value);
    }

    /// <summary>Gets or sets the direction in which the rows follow each other. The default value is Vertical.</summary>
    public Orientation Orientation
    {
        get => (Orientation)GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Gets or sets a value that specifies the size of the items. The default value is <see cref="Size.Empty"/>, which
    /// takes the size of the first item.
    /// </summary>
    public Size ItemSize
    {
        get => (Size)GetValue(ItemSizeProperty);
        set => SetValue(ItemSizeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the items grow to fill the remaining space of a row.</summary>
    /// <remarks>
    /// The MaxWidth and MaxHeight properties of the root element in the item template limit the growth. The
    /// <see cref="SpacingMode"/> then distributes the rest.
    /// </remarks>
    public bool StretchItems
    {
        get => (bool)GetValue(StretchItemsProperty);
        set => SetValue(StretchItemsProperty, value);
    }

    /// <summary>Gets or sets the size of the single child element.</summary>
    protected Size ChildSize { get; set; }

    /// <summary>Gets or sets the number of rows.</summary>
    protected int RowCount { get; set; }

    /// <summary>Gets or sets the amount of displayed items per row.</summary>
    protected int ItemsPerRowCount { get; set; } = 1;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{GetType().Name}, {ItemCount} items in {RowCount} rows";

    /// <summary>Scrolls until the row of an item is at the start of the visible area.</summary>
    /// <param name="index">The index of the item.</param>
    public override void BringIndexIntoView(int index)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(index);
        ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThanOrEqual(index, ItemCount);
        var offset = Math.DivRem(index, ItemsPerRowCount).Quotient * GetHeight(ChildSize);
        if (Orientation == Orientation.Horizontal)
        {
            SetHorizontalOffset(offset);
            return;
        }

        SetVerticalOffset(offset);
    }

    /// <summary>Makes the mouse wheel follow the new <see cref="Orientation"/>.</summary>
    protected virtual void OnOrientationChanged() =>
        MouseWheelScrollDirection =
            Orientation == Orientation.Vertical ? ScrollDirection.Vertical : ScrollDirection.Horizontal;

    /// <summary>Measures the first item again, because the items changed.</summary>
    /// <param name="args">The added and removed items.</param>
    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs args)
    {
        base.OnItemsChanged(args);
        _isMeasured = false;
    }

    /// <summary>Updates the item size, the items per row and the number of rows.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <param name="availableSize">The space for the panel.</param>
    protected override void UpdateItemMetrics(VirtualizingLayoutContext context, Size availableSize)
    {
        ArgumentExceptionHelper.ThrowIfNull(context);
        if (!ItemSize.IsEmpty)
        {
            ChildSize = ItemSize;
        }
        else if (ItemCount == 0)
        {
            ChildSize = default;
        }
        else if (!_isMeasured || ItemRange.Contains(0))
        {
            ChildSize = MeasureFirstItem(context);
        }

        ItemsPerRowCount = WrapMetrics.GetItemsPerRow(GetWidth(availableSize), GetWidth(ChildSize), ItemCount);
        RowCount = WrapMetrics.GetRowCount(ItemCount, ItemsPerRowCount);
    }

    /// <inheritdoc />
    protected override void RealizeItems(VirtualizingLayoutContext context, Size availableSize)
    {
        ArgumentExceptionHelper.ThrowIfNull(context);
        var size = CalculateChildArrangeSize(availableSize);
        for (var i = ItemRange.StartIndex; i <= ItemRange.EndIndex; i++)
        {
            // The first item keeps its natural size, because the size of all items comes from it.
            var isReference = i == 0 && ItemSize.IsEmpty;
            context.GetOrCreateElementAt(i).Measure(isReference ? new(double.PositiveInfinity, double.PositiveInfinity) : size);
        }
    }

    /// <inheritdoc />
    protected override Size CalculateExtent(Size availableSize)
    {
        var rowWidth = GetWidth(availableSize);
        var extentWidth =
            SpacingMode != SpacingMode.None && !double.IsInfinity(rowWidth)
                ? rowWidth
                : GetWidth(ChildSize) * ItemsPerRowCount;
        return CreateSize(extentWidth, GetHeight(ChildSize) * RowCount);
    }

    /// <summary>Calculates desired spacing between items.</summary>
    /// <param name="finalSize">The final size.</param>
    /// <param name="innerSpacing">The inner spacing.</param>
    /// <param name="outerSpacing">The outer spacing.</param>
    protected void CalculateSpacing(Size finalSize, out double innerSpacing, out double outerSpacing)
    {
        var childWidth = GetWidth(CalculateChildArrangeSize(finalSize));
        (innerSpacing, outerSpacing) = WrapMetrics.GetSpacing(SpacingMode, GetWidth(finalSize), childWidth, ItemsPerRowCount);
    }

    /// <inheritdoc />
    protected override Size ArrangeItems(VirtualizingLayoutContext context, Size finalSize)
    {
        ArgumentExceptionHelper.ThrowIfNull(context);
        var childSize = CalculateChildArrangeSize(finalSize);
        CalculateSpacing(finalSize, out var innerSpacing, out var outerSpacing);
        for (var i = ItemRange.StartIndex; i <= Math.Min(ItemRange.EndIndex, context.ItemCount - 1); i++)
        {
            var (row, column) = Math.DivRem(i, ItemsPerRowCount);
            var x = outerSpacing + (column * (GetWidth(childSize) + innerSpacing));
            var y = row * GetHeight(childSize);
            context.GetOrCreateElementAt(i).Arrange(CreateRect(x, y, childSize.Width, childSize.Height));
        }

        return finalSize;
    }

    /// <summary>Calculates desired child arrange size.</summary>
    /// <param name="finalSize">The final size.</param>
    /// <returns>The size of each item, which includes the growth of <see cref="StretchItems"/>.</returns>
    protected Size CalculateChildArrangeSize(Size finalSize)
    {
        if (!StretchItems)
        {
            return ChildSize;
        }

        var width = WrapMetrics.GetStretchedWidth(GetWidth(finalSize), GetWidth(ChildSize), ItemsPerRowCount, GetWidth(_maximumSize));
        return CreateSize(width, GetHeight(ChildSize));
    }

    /// <inheritdoc />
    protected override ItemRange UpdateItemRange(Rect realizationRect)
    {
        var start = Orientation == Orientation.Vertical ? realizationRect.Y : realizationRect.X;
        var length = Orientation == Orientation.Vertical ? realizationRect.Height : realizationRect.Width;
        return WrapMetrics.GetItemRange(start, start + length, GetHeight(ChildSize), ItemsPerRowCount, ItemCount);
    }

    /// <inheritdoc />
    protected override double GetCachePages() =>
        WrapMetrics.GetCachePages(CacheLength, CacheLengthUnit, GetHeight(Viewport), GetHeight(ChildSize), ItemsPerRowCount);

    /// <inheritdoc />
    protected override double GetLineUpScrollAmount() => -Math.Min(ChildSize.Height * ScrollLineDeltaItem, Viewport.Height);

    /// <inheritdoc />
    protected override double GetLineDownScrollAmount() => Math.Min(ChildSize.Height * ScrollLineDeltaItem, Viewport.Height);

    /// <inheritdoc />
    protected override double GetLineLeftScrollAmount() => -Math.Min(ChildSize.Width * ScrollLineDeltaItem, Viewport.Width);

    /// <inheritdoc />
    protected override double GetLineRightScrollAmount() => Math.Min(ChildSize.Width * ScrollLineDeltaItem, Viewport.Width);

    /// <inheritdoc />
    protected override double GetMouseWheelUpScrollAmount() => -Math.Min(ChildSize.Height * MouseWheelDeltaItem, Viewport.Height);

    /// <inheritdoc />
    protected override double GetMouseWheelDownScrollAmount() => Math.Min(ChildSize.Height * MouseWheelDeltaItem, Viewport.Height);

    /// <inheritdoc />
    protected override double GetMouseWheelLeftScrollAmount() => -Math.Min(ChildSize.Width * MouseWheelDeltaItem, Viewport.Width);

    /// <inheritdoc />
    protected override double GetMouseWheelRightScrollAmount() => Math.Min(ChildSize.Width * MouseWheelDeltaItem, Viewport.Width);

    /// <inheritdoc />
    protected override double GetPageUpScrollAmount() => -Viewport.Height;

    /// <inheritdoc />
    protected override double GetPageDownScrollAmount() => Viewport.Height;

    /// <inheritdoc />
    protected override double GetPageLeftScrollAmount() => -Viewport.Width;

    /// <inheritdoc />
    protected override double GetPageRightScrollAmount() => Viewport.Width;

    /// <summary>Gets the position of a point along the row.</summary>
    /// <param name="point">The point.</param>
    /// <returns>A coordinate.</returns>
    protected double GetX(Point point) => Orientation == Orientation.Vertical ? point.X : point.Y;

    /// <summary>Gets the position of a point along the scroll direction.</summary>
    /// <param name="point">The point.</param>
    /// <returns>A coordinate.</returns>
    protected double GetY(Point point) => Orientation == Orientation.Vertical ? point.Y : point.X;

    /// <summary>Gets the length of a size along the row.</summary>
    /// <param name="size">The size.</param>
    /// <returns>A length.</returns>
    protected double GetWidth(Size size) => Orientation == Orientation.Vertical ? size.Width : size.Height;

    /// <summary>Gets the length of a size along the scroll direction.</summary>
    /// <param name="size">The size.</param>
    /// <returns>A length.</returns>
    protected double GetHeight(Size size) => Orientation == Orientation.Vertical ? size.Height : size.Width;

    /// <summary>Creates a size from lengths along the row and along the scroll direction.</summary>
    /// <param name="width">The length along the row.</param>
    /// <param name="height">The length along the scroll direction.</param>
    /// <returns>A size.</returns>
    protected Size CreateSize(double width, double height)
    {
        if (Orientation == Orientation.Horizontal)
        {
            (width, height) = (height, width);
        }

        return new(width, height);
    }

    /// <summary>Creates a rectangle at a position along the row and along the scroll direction.</summary>
    /// <param name="x">The position along the row.</param>
    /// <param name="y">The position along the scroll direction.</param>
    /// <param name="width">The width on the screen.</param>
    /// <param name="height">The height on the screen.</param>
    /// <returns>A rect.</returns>
    protected Rect CreateRect(double x, double y, double width, double height)
    {
        if (Orientation == Orientation.Horizontal)
        {
            (x, y) = (y, x);
        }

        return new(x, y, width, height);
    }

    /// <summary>Measures the first item without limits.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <returns>The size that the first item needs.</returns>
    private Size MeasureFirstItem(VirtualizingLayoutContext context)
    {
        var child = context.GetOrCreateElementAt(0);
        child.Measure(new(double.PositiveInfinity, double.PositiveInfinity));
        if (child is FrameworkElement element)
        {
            _maximumSize = new(element.MaxWidth, element.MaxHeight);
        }

        _isMeasured = true;
        return child.DesiredSize;
    }
}
