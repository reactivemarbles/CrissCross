// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Extended base class for VirtualizingPanel.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(VirtualizingWrapPanel), "VirtualizingWrapPanel.bmp")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class VirtualizingWrapPanel : VirtualizingPanelBase
{
    /// <summary>Property for <see cref="SpacingMode"/>.</summary>
    public static readonly DependencyProperty SpacingModeProperty = DependencyProperty.Register(
        nameof(SpacingMode),
        typeof(SpacingMode),
        typeof(VirtualizingWrapPanel),
        new FrameworkPropertyMetadata(SpacingMode.Uniform, FrameworkPropertyMetadataOptions.AffectsMeasure));

    /// <summary>Property for <see cref="Orientation"/>.</summary>
    public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
        nameof(Orientation),
        typeof(Orientation),
        typeof(VirtualizingWrapPanel),
        new FrameworkPropertyMetadata(
            Orientation.Vertical,
            FrameworkPropertyMetadataOptions.AffectsMeasure,
            OnOrientationChanged));

    /// <summary>Property for <see cref="ItemSize"/>.</summary>
    public static readonly DependencyProperty ItemSizeProperty = DependencyProperty.Register(
        nameof(ItemSize),
        typeof(Size),
        typeof(VirtualizingWrapPanel),
        new FrameworkPropertyMetadata(Size.Empty, FrameworkPropertyMetadataOptions.AffectsMeasure));

    /// <summary>Property for <see cref="StretchItems"/>.</summary>
    public static readonly DependencyProperty StretchItemsProperty = DependencyProperty.Register(
        nameof(StretchItems),
        typeof(bool),
        typeof(VirtualizingWrapPanel),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsArrange));

    /// <summary>Provides the number of outer edges sharing start-and-end spacing.</summary>
    private const int OuterEdgeCount = 2;

    /// <summary>Gets or sets the amount of displayed items per row.</summary>
    protected int ItemsPerRowCount { get; set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        UpdateChildSize(availableSize);

        return base.MeasureOverride(availableSize);
    }

    /// <inheritdoc />
    protected override Size CalculateExtent(Size availableSize)
    {
        var extentWidth =
            SpacingMode != SpacingMode.None && !double.IsInfinity(GetWidth(availableSize))
                ? GetWidth(availableSize)
                : GetWidth(ChildSize) * ItemsPerRowCount;

        if (ItemsOwner is IHierarchicalVirtualizationAndScrollInfo groupItem)
        {
            extentWidth =
                Orientation == Orientation.Vertical
                    ? Math.Max(extentWidth - (Margin.Left + Margin.Right), 0)
                    : Math.Max(extentWidth - (Margin.Top + Margin.Bottom), 0);
        }

        var extentHeight = GetHeight(ChildSize) * RowCount;

        return CreateSize(extentWidth, extentHeight);
    }

    /// <summary>Calculates desired spacing between items.</summary>
    /// <param name="finalSize">The final size.</param>
    /// <param name="innerSpacing">The inner spacing.</param>
    /// <param name="outerSpacing">The outer spacing.</param>
    protected void CalculateSpacing(Size finalSize, out double innerSpacing, out double outerSpacing)
    {
        var childSize = CalculateChildArrangeSize(finalSize);

        var finalWidth = GetWidth(finalSize);

        var totalItemsWidth = Math.Min(GetWidth(childSize) * ItemsPerRowCount, finalWidth);
        var unusedWidth = finalWidth - totalItemsWidth;

        (innerSpacing, outerSpacing) = SpacingMode switch
        {
            SpacingMode.Uniform => (unusedWidth / (ItemsPerRowCount + 1), unusedWidth / (ItemsPerRowCount + 1)),
            SpacingMode.BetweenItemsOnly => (unusedWidth / Math.Max(ItemsPerRowCount - 1, 1), 0),
            SpacingMode.StartAndEndOnly => (0, unusedWidth / OuterEdgeCount),
            _ => (0, 0),
        };
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var offsetX = GetX(Offset);
        var offsetY = GetY(Offset);

        /* When the items owner is a group item offset is handled by the parent panel. */
        if (ItemsOwner is IHierarchicalVirtualizationAndScrollInfo groupItem)
        {
            offsetY = 0;
        }

        var childSize = CalculateChildArrangeSize(finalSize);

        CalculateSpacing(finalSize, out var innerSpacing, out var outerSpacing);

        for (var childIndex = 0; childIndex < InternalChildren.Count; childIndex++)
        {
            var child = InternalChildren[childIndex];

            var itemIndex = GetItemIndexFromChildIndex(childIndex);

            var columnIndex = itemIndex % ItemsPerRowCount;
            var rowIndex = itemIndex / ItemsPerRowCount;

            var x = outerSpacing + (columnIndex * (GetWidth(childSize) + innerSpacing));
            var y = rowIndex * GetHeight(childSize);

            if (GetHeight(finalSize) == 0.0)
            {
                /* When the parent panel is grouping and a cached group item is not
                 * in the viewport it has no valid arrangement. That means that the
                 * height/width is 0. Therefore the items should not be visible so
                 * that they are not falsely displayed. */
                child.Arrange(new(0, 0, 0, 0));
            }
            else
            {
                child.Arrange(CreateRect(x - offsetX, y - offsetY, childSize.Width, childSize.Height));
            }
        }

        return finalSize;
    }

    /// <summary>Calculates desired child arrange size.</summary>
    /// <param name="finalSize">The final size.</param>
    /// <returns>A Size.</returns>
    protected Size CalculateChildArrangeSize(Size finalSize)
    {
        if (!StretchItems)
        {
            return ChildSize;
        }

        if (Orientation == Orientation.Vertical)
        {
            var childMaxWidth = ReadItemContainerStyle(MaxWidthProperty, double.PositiveInfinity);
            var childWidth = Math.Min(finalSize.Width / ItemsPerRowCount, childMaxWidth);

            return new(childWidth, ChildSize.Height);
        }

        var childMaxHeight = ReadItemContainerStyle(MaxHeightProperty, double.PositiveInfinity);
        var childHeight = Math.Min(finalSize.Height / ItemsPerRowCount, childMaxHeight);

        return new(ChildSize.Width, childHeight);
    }

    /// <inheritdoc />
    protected override ItemRange UpdateItemRange()
    {
        if (!IsVirtualizing)
        {
            return GetAllItemsRange();
        }

        return ItemsOwner is IHierarchicalVirtualizationAndScrollInfo groupItem
            ? GetGroupedItemRange(groupItem)
            : GetFlatItemRange();
    }

    /// <inheritdoc />
    protected override void BringIndexIntoView(int index)
    {
        if (index < 0 || index >= Items.Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(index),
                $"The argument {nameof(index)} must be >= 0 and < the number of items.");
        }

        if (ItemsPerRowCount == 0)
        {
            throw new InvalidOperationException();
        }

        var offset = Math.DivRem(index, ItemsPerRowCount, out _) * GetHeight(ChildSize);

        if (Orientation == Orientation.Horizontal)
        {
            SetHorizontalOffset(offset);
        }
        else
        {
            SetVerticalOffset(offset);
        }
    }

    /// <summary>Notifies the panel when its orientation changes so it can update the mouse-wheel scroll direction.</summary>
    /// <param name="d">The panel whose orientation changed.</param>
    /// <param name="_">Unused event arguments required by the dependency property callback.</param>
    private static void OnOrientationChanged(DependencyObject d, DependencyPropertyChangedEventArgs _)
    {
        if (d is not VirtualizingWrapPanel panel)
        {
            return;
        }

        panel.OnOrientationChanged();
    }

    /// <summary>Applies item-based cache length to an item range.</summary>
    /// <param name="startIndex">The start index.</param>
    /// <param name="endIndex">The end index.</param>
    /// <returns>The adjusted item range.</returns>
    private ItemRange ApplyItemCache(int startIndex, int endIndex) =>
        new(
            Math.Max(startIndex - (int)CacheLength.CacheBeforeViewport, 0),
            Math.Min(endIndex + (int)CacheLength.CacheAfterViewport, Items.Count - 1));

    /// <summary>Applies flat-panel cache length to an item range.</summary>
    /// <param name="startIndex">The start index.</param>
    /// <param name="endIndex">The end index.</param>
    /// <returns>The adjusted item range.</returns>
    private ItemRange ApplyFlatCache(int startIndex, int endIndex)
    {
        if (CacheLengthUnit == VirtualizationCacheLengthUnit.Page)
        {
            var itemsPerPage = endIndex - startIndex + 1;
            return new(
                Math.Max(startIndex - ((int)CacheLength.CacheBeforeViewport * itemsPerPage), 0),
                Math.Min(endIndex + ((int)CacheLength.CacheAfterViewport * itemsPerPage), Items.Count - 1));
        }

        return CacheLengthUnit == VirtualizationCacheLengthUnit.Item
            ? ApplyItemCache(startIndex, endIndex)
            : new(startIndex, endIndex);
    }

    /// <summary>Applies grouped-panel cache length to an item range.</summary>
    /// <param name="startIndex">The start index.</param>
    /// <param name="endIndex">The end index.</param>
    /// <param name="offsetInPixel">The offset in pixels.</param>
    /// <param name="viewportHeight">The viewport height.</param>
    /// <returns>The adjusted item range.</returns>
    private ItemRange ApplyGroupedCache(int startIndex, int endIndex, double offsetInPixel, double viewportHeight)
    {
        if (CacheLengthUnit == VirtualizationCacheLengthUnit.Item)
        {
            return ApplyItemCache(startIndex, endIndex);
        }

        if (CacheLengthUnit != VirtualizationCacheLengthUnit.Pixel)
        {
            return new(startIndex, endIndex);
        }

        var cacheBeforeInPixel = Math.Min(CacheLength.CacheBeforeViewport, offsetInPixel);
        var cacheAfterInPixel = Math.Min(
            CacheLength.CacheAfterViewport,
            GetHeight(Extent) - viewportHeight - offsetInPixel);

        var rowCountInCacheBefore = (int)(cacheBeforeInPixel / GetHeight(ChildSize));
        var rowCountInCacheAfter =
            ((int)Math.Ceiling((offsetInPixel + viewportHeight + cacheAfterInPixel) / GetHeight(ChildSize)))
            - (int)Math.Ceiling((offsetInPixel + viewportHeight) / GetHeight(ChildSize));

        return new(
            Math.Max(startIndex - (rowCountInCacheBefore * ItemsPerRowCount), 0),
            Math.Min(endIndex + (rowCountInCacheAfter * ItemsPerRowCount), Items.Count - 1));
    }

    /// <summary>Gets the full item range.</summary>
    /// <returns>The full item range.</returns>
    private ItemRange GetAllItemsRange() => new(0, Items.Count - 1);

    /// <summary>Gets the item range for a non-grouped panel.</summary>
    /// <returns>The item range.</returns>
    private ItemRange GetFlatItemRange()
    {
        var viewportStartPosition = GetY(Offset);
        var viewportEndPosition = GetY(Offset) + GetHeight(Viewport);

        if (CacheLengthUnit == VirtualizationCacheLengthUnit.Pixel)
        {
            viewportStartPosition = Math.Max(viewportStartPosition - CacheLength.CacheBeforeViewport, 0);
            viewportEndPosition = Math.Min(viewportEndPosition + CacheLength.CacheAfterViewport, GetHeight(Extent));
        }

        var startIndex = GetRowIndex(viewportStartPosition) * ItemsPerRowCount;
        var endRowIndex = GetRowIndex(viewportEndPosition);
        var endIndex = Math.Min((endRowIndex * ItemsPerRowCount) + (ItemsPerRowCount - 1), Items.Count - 1);

        return ApplyFlatCache(startIndex, endIndex);
    }

    /// <summary>Gets the item range for a grouped panel.</summary>
    /// <param name="groupItem">The grouped item.</param>
    /// <returns>The item range.</returns>
    private ItemRange GetGroupedItemRange(IHierarchicalVirtualizationAndScrollInfo groupItem)
    {
        if (!VirtualizingPanel.GetIsVirtualizingWhenGrouping(ItemsControl))
        {
            return GetAllItemsRange();
        }

        var offset = new Point(Offset.X, groupItem.Constraints.Viewport.Location.Y);
        var (offsetRowIndex, offsetInPixel) = GetGroupedOffset(groupItem, offset);
        var viewportHeight = Math.Min(GetHeight(Viewport), Math.Max(GetHeight(Extent) - offsetInPixel, 0));
        var rowCountInViewport =
            (int)Math.Ceiling((offsetInPixel + viewportHeight) / GetHeight(ChildSize))
            - (int)Math.Floor(offsetInPixel / GetHeight(ChildSize));
        var startIndex = offsetRowIndex * ItemsPerRowCount;
        var endIndex = Math.Min(((offsetRowIndex + rowCountInViewport) * ItemsPerRowCount) - 1, Items.Count - 1);

        return ApplyGroupedCache(startIndex, endIndex, offsetInPixel, viewportHeight);
    }

    /// <summary>Gets the grouped offset row and pixel value.</summary>
    /// <param name="groupItem">The grouped item.</param>
    /// <param name="offset">The offset.</param>
    /// <returns>The offset row index and pixel offset.</returns>
    private (int OffsetRowIndex, double OffsetInPixel) GetGroupedOffset(
        IHierarchicalVirtualizationAndScrollInfo groupItem,
        Point offset)
    {
        if (ScrollUnit == ScrollUnit.Item)
        {
            var offsetRowIndex = GetY(offset) >= 1 ? (int)GetY(offset) - 1 : 0;
            return (offsetRowIndex, offsetRowIndex * GetHeight(ChildSize));
        }

        var offsetInPixel = Math.Min(
            Math.Max(GetY(offset) - GetHeight(groupItem.HeaderDesiredSizes.PixelSize), 0),
            GetHeight(Extent));
        return (GetRowIndex(offsetInPixel), offsetInPixel);
    }

    /// <summary>Reads the first matching setter from the item container style.</summary>
    /// <typeparam name="T">The expected type of the setter value.</typeparam>
    /// <param name="property">The dependency property to look up.</param>
    /// <param name="fallbackValue">The value to use if the style has no non-null value for the property.</param>
    /// <returns>The matching setter value or <paramref name="fallbackValue"/>.</returns>
    private T ReadItemContainerStyle<T>(DependencyProperty property, T fallbackValue)
        where T : notnull
    {
        object? value = null;
        if (ItemsControl.ItemContainerStyle is { } style)
        {
            foreach (var candidate in style.Setters)
            {
                if (candidate is not Setter { Property: { } setterProperty } setter || setterProperty != property)
                {
                    continue;
                }

                value = setter.Value;
                break;
            }
        }

        return (T)(value ?? fallbackValue);
    }

    /// <summary>Converts a distance along the scroll axis to a zero-based row index.</summary>
    /// <param name="location">The distance from the panel's start along the scroll axis, in device-independent pixels.</param>
    /// <returns>The row index, clamped between zero and the row count, inclusive.</returns>
    private int GetRowIndex(double location)
    {
        var calculatedRowIndex = (int)Math.Floor(location / GetHeight(ChildSize));
        var maxRowIndex = (int)Math.Ceiling((double)Items.Count / (double)ItemsPerRowCount);

        return Math.Max(Math.Min(calculatedRowIndex, maxRowIndex), 0);
    }

    /// <summary>Updates the child size and row counts for the available space.</summary>
    /// <param name="availableSize">The space available to the panel before applying any group viewport constraints.</param>
    private void UpdateChildSize(Size availableSize)
    {
        if (
            ItemsOwner is IHierarchicalVirtualizationAndScrollInfo groupItem
            && VirtualizingPanel.GetIsVirtualizingWhenGrouping(ItemsControl))
        {
            if (Orientation == Orientation.Vertical)
            {
                availableSize.Width = groupItem.Constraints.Viewport.Size.Width;
                availableSize.Width = Math.Max(availableSize.Width - (Margin.Left + Margin.Right), 0);
            }
            else
            {
                availableSize.Height = groupItem.Constraints.Viewport.Size.Height;
                availableSize.Height = Math.Max(availableSize.Height - (Margin.Top + Margin.Bottom), 0);
            }
        }

        if (ItemSize != Size.Empty)
        {
            ChildSize = ItemSize;
        }
        else if (InternalChildren.Count != 0)
        {
            ChildSize = InternalChildren[0].DesiredSize;
        }
        else
        {
            ChildSize = CalculateChildSize();
        }

        ItemsPerRowCount = double.IsInfinity(GetWidth(availableSize))
            ? Items.Count
            : Math.Max(1, (int)Math.Floor(GetWidth(availableSize) / GetWidth(ChildSize)));

        RowCount = (int)Math.Ceiling((double)Items.Count / ItemsPerRowCount);
    }

    /// <summary>Creates and measures the first item container without size constraints.</summary>
    /// <returns>The first container's desired size, or zero width and height if the panel has no items.</returns>
    private Size CalculateChildSize()
    {
        if (Items.Count == 0)
        {
            return new(0, 0);
        }

        var startPosition = ItemContainerGenerator.GeneratorPositionFromIndex(0);

        using var at = ItemContainerGenerator.StartAt(startPosition, GeneratorDirection.Forward, true);

        var child = (UIElement)ItemContainerGenerator.GenerateNext();
        AddInternalChild(child);
        ItemContainerGenerator.PrepareItemContainer(child);
        child.Measure(new(double.PositiveInfinity, double.PositiveInfinity));

        return child.DesiredSize;
    }
}
