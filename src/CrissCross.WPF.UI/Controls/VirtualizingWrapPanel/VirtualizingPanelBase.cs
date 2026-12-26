// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Base abstract class for creating virtualized panels.</summary>
[System.Diagnostics.DebuggerDisplay("VirtualizingPanelBase: {ScrollOwner}")]
public abstract partial class VirtualizingPanelBase : VirtualizingPanel, IScrollInfo
{
    /// <summary>Property for <see cref="ScrollLineDelta"/>.</summary>
    public static readonly DependencyProperty ScrollLineDeltaProperty = DependencyProperty.Register(
        nameof(ScrollLineDelta),
        typeof(double),
        typeof(VirtualizingPanelBase),
        new FrameworkPropertyMetadata(16.0));

    /// <summary>Property for <see cref="MouseWheelDelta"/>.</summary>
    public static readonly DependencyProperty MouseWheelDeltaProperty = DependencyProperty.Register(
        nameof(MouseWheelDelta),
        typeof(double),
        typeof(VirtualizingPanelBase),
        new FrameworkPropertyMetadata(48.0));

    /// <summary>Property for <see cref="ScrollLineDeltaItem"/>.</summary>
    public static readonly DependencyProperty ScrollLineDeltaItemProperty = DependencyProperty.Register(
        nameof(ScrollLineDeltaItem),
        typeof(int),
        typeof(VirtualizingPanelBase),
        new FrameworkPropertyMetadata(1));

    /// <summary>Property for <see cref="MouseWheelDeltaItem"/>.</summary>
    public static readonly DependencyProperty MouseWheelDeltaItemProperty = DependencyProperty.Register(
        nameof(MouseWheelDeltaItem),
        typeof(int),
        typeof(VirtualizingPanelBase),
        new FrameworkPropertyMetadata(3));

    /// <summary>Provides the left margin reserved for grouped items.</summary>
    private const double GroupedItemLeftMargin = 5D;

    /// <summary>The last measured vertical scrollbar visibility, used to detect when an automatic scrollbar hides.</summary>
    private Visibility _previousVerticalScrollBarVisibility = Visibility.Collapsed;

    /// <summary>The last measured horizontal scrollbar visibility, used to detect when an automatic scrollbar hides.</summary>
    private Visibility _previousHorizontalScrollBarVisibility = Visibility.Collapsed;

    /// <summary>Gets or sets the scroll owner.</summary>
    public ScrollViewer? ScrollOwner { get; set; }

    /// <summary>Gets or sets a value indicating whether the content can scroll vertically.</summary>
    public bool CanVerticallyScroll { get; set; }

    /// <summary>Gets or sets a value indicating whether the content can scroll horizontally.</summary>
    public bool CanHorizontallyScroll { get; set; }

    /// <inheritdoc />
    protected override bool CanHierarchicallyScrollAndVirtualizeCore => true;

    /// <summary>Gets the scroll unit.</summary>
    protected ScrollUnit ScrollUnit => GetScrollUnit(ItemsControl);

    /// <summary>Gets whether gets a value that inidicates whether the virtualizing is enabled.</summary>
    protected bool IsVirtualizing => GetIsVirtualizing(ItemsControl);

    /// <summary>Gets the virtualization mode.</summary>
    protected VirtualizationMode VirtualizationMode => GetVirtualizationMode(ItemsControl);

    /// <summary>Gets whether returns true if the panel is in VirtualizationMode.Recycling, otherwise false.</summary>
    protected bool IsRecycling => VirtualizationMode == VirtualizationMode.Recycling;

    /// <summary>Gets the cache length before and after the viewport.</summary>
    protected VirtualizationCacheLength CacheLength { get; private set; }

    /// <summary>
    /// Gets the Unit of the cache length. Can be Pixel, Item or Page.
    /// When the ItemsOwner is a group item it can only be pixel or item.
    /// </summary>
    protected VirtualizationCacheLengthUnit CacheLengthUnit { get; private set; }

    /// <summary>Gets the ItemsControl (e.g. ListView).</summary>
    protected ItemsControl ItemsControl => ItemsControl.GetItemsOwner(this);

    /// <summary>Gets the ItemsControl (e.g. ListView) or if the ItemsControl is grouping a GroupItem.</summary>
    protected DependencyObject ItemsOwner => System.Windows.Controls.ItemsControl.GetItemsOwner(this);

    /// <summary>Gets items collection.</summary>
    protected ReadOnlyCollection<object> Items => ((ItemContainerGenerator)ItemContainerGenerator).Items;

    /// <summary>Gets the current horizontal and vertical scroll offsets in device-independent pixels.</summary>
    protected Point Offset { get; private set; } = new(0, 0);

    /// <summary>Gets items container.</summary>
    protected IRecyclingItemContainerGenerator RecyclingItemContainerGenerator
    {
        get
        {
            if (field is not null)
            {
                return field;
            }

            /* Because of a bug in the framework the ItemContainerGenerator
               is null until InternalChildren accessed at least one time. */
            _ = InternalChildren;
            field = (IRecyclingItemContainerGenerator)ItemContainerGenerator;

            return field;
        }
    }

    /// <summary>Gets or sets the range of items that a realized in <see cref="Viewport"/> or cache.</summary>
    protected ItemRange ItemRange { get; set; }

    /// <summary>Gets the <see cref="Extent"/>.</summary>
    protected Size Extent { get; private set; } = new(0, 0);

    /// <summary>Gets the size of the visible area in device-independent pixels.</summary>
    protected Size Viewport { get; private set; } = new(0, 0);

    /// <inheritdoc />
    public virtual Rect MakeVisible(Visual visual, Rect rectangle)
    {
        if (visual is null)
        {
            return default;
        }

        var pos = visual.TransformToAncestor(this).Transform(Offset);

        var scrollAmountX = 0D;
        var scrollAmountY = 0D;

        if (pos.X < Offset.X)
        {
            scrollAmountX = -(Offset.X - pos.X);
        }
        else if ((pos.X + rectangle.Width) > (Offset.X + Viewport.Width))
        {
            var notVisibleX = pos.X + rectangle.Width - (Offset.X + Viewport.Width);
            scrollAmountX = Math.Min(notVisibleX, pos.X - Offset.X);
        }

        if (pos.Y < Offset.Y)
        {
            scrollAmountY = -(Offset.Y - pos.Y);
        }
        else if ((pos.Y + rectangle.Height) > (Offset.Y + Viewport.Height))
        {
            var notVisibleY = pos.Y + rectangle.Height - (Offset.Y + Viewport.Height);
            scrollAmountY = Math.Min(notVisibleY, pos.Y - Offset.Y);
        }

        SetHorizontalOffset(Offset.X + scrollAmountX);
        SetVerticalOffset(Offset.Y + scrollAmountY);

        var visibleRectWidth = Math.Min(rectangle.Width, Viewport.Width);
        var visibleRectHeight = Math.Min(rectangle.Height, Viewport.Height);

        return new(scrollAmountX, scrollAmountY, visibleRectWidth, visibleRectHeight);
    }

    /// <summary>Sets the vertical offset.</summary>
    /// <param name="offset">The offset.</param>
    public void SetVerticalOffset(double offset)
    {
        if (offset < 0 || Viewport.Height >= Extent.Height)
        {
            offset = 0;
        }
        else if (offset + Viewport.Height >= Extent.Height)
        {
            offset = Extent.Height - Viewport.Height;
        }

        Offset = new(Offset.X, offset);
        ScrollOwner?.InvalidateScrollInfo();

        InvalidateMeasure();
    }

    /// <summary>Sets the horizontal offset.</summary>
    /// <param name="offset">The offset.</param>
    public void SetHorizontalOffset(double offset)
    {
        if (offset < 0 || Viewport.Width >= Extent.Width)
        {
            offset = 0;
        }
        else if (offset + Viewport.Width >= Extent.Width)
        {
            offset = Extent.Width - Viewport.Width;
        }

        Offset = new(offset, Offset.Y);
        ScrollOwner?.InvalidateScrollInfo();
        InvalidateMeasure();
    }

    /// <inheritdoc />
    protected override void OnItemsChanged(object sender, ItemsChangedEventArgs args)
    {
        if (args is null)
        {
            return;
        }

        _ = args.Action switch
        {
            NotifyCollectionChangedAction.Remove or NotifyCollectionChangedAction.Replace =>
                RemoveInternalChildRangeAndReturnTrue(args.Position.Index, args.ItemUICount),
            NotifyCollectionChangedAction.Move => RemoveInternalChildRangeAndReturnTrue(args.OldPosition.Index, args.ItemUICount),
            _ => false,
        };

        bool RemoveInternalChildRangeAndReturnTrue(int index, int count)
        {
            RemoveInternalChildRange(index, count);
            return true;
        }
    }

    /// <summary>Updates scroll offset, extent and viewport.</summary>
    /// <param name="availableSize">Size of the available.</param>
    /// <param name="extent">The extent.</param>
    protected virtual void UpdateScrollInfo(Size availableSize, Size extent)
    {
        var invalidateScrollInfo = UpdateExtent(extent);
        invalidateScrollInfo |= UpdateViewport(availableSize);
        invalidateScrollInfo |= CoerceVerticalOffset(availableSize, extent);
        invalidateScrollInfo |= CoerceHorizontalOffset(availableSize, extent);

        if (!invalidateScrollInfo)
        {
            return;
        }

        ScrollOwner?.InvalidateScrollInfo();
    }

    /// <summary>Gets item index from the generator.</summary>
    /// <param name="childIndex">Index of the child.</param>
    /// <returns>An Int.</returns>
    protected int GetItemIndexFromChildIndex(int childIndex)
    {
        var generatorPosition = GetGeneratorPositionFromChildIndex(childIndex);
        return RecyclingItemContainerGenerator.IndexFromGeneratorPosition(generatorPosition);
    }

    /// <summary>Gets the position of children from the generator.</summary>
    /// <param name="childIndex">Index of the child.</param>
    /// <returns>
    /// A GeneratorPosition.
    /// </returns>
    protected virtual GeneratorPosition GetGeneratorPositionFromChildIndex(int childIndex) => new(childIndex, 0);

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        /* Sometimes when scrolling the scrollbar gets hidden without any reason. In this case the "IsMeasureValid"
         * property of the ScrollOwner is false. To prevent a infinite circle the mesasure call is ignored. */
        if (ScrollOwner is not null)
        {
            var verticalScrollBarGotHidden =
                ScrollOwner.VerticalScrollBarVisibility == ScrollBarVisibility.Auto
                && ScrollOwner.ComputedVerticalScrollBarVisibility != Visibility.Visible
                && ScrollOwner.ComputedVerticalScrollBarVisibility != _previousVerticalScrollBarVisibility;

            var horizontalScrollBarGotHidden =
                ScrollOwner.HorizontalScrollBarVisibility == ScrollBarVisibility.Auto
                && ScrollOwner.ComputedHorizontalScrollBarVisibility != Visibility.Visible
                && ScrollOwner.ComputedHorizontalScrollBarVisibility != _previousHorizontalScrollBarVisibility;

            _previousVerticalScrollBarVisibility = ScrollOwner.ComputedVerticalScrollBarVisibility;
            _previousHorizontalScrollBarVisibility = ScrollOwner.ComputedHorizontalScrollBarVisibility;

            if ((!ScrollOwner.IsMeasureValid && verticalScrollBarGotHidden) || horizontalScrollBarGotHidden)
            {
                return availableSize;
            }
        }

        Size extent;
        Size desiredSize;

        if (ItemsOwner is IHierarchicalVirtualizationAndScrollInfo groupItem)
        {
            /* If the ItemsOwner is a group item the availableSize is ifinity.
             * Therfore the vieport size provided by the group item is used. */
            var viewportSize = groupItem.Constraints.Viewport.Size;
            var headerSize = groupItem.HeaderDesiredSizes.PixelSize;
            var availableWidth = Math.Max(viewportSize.Width - GroupedItemLeftMargin, 0);
            var availableHeight = Math.Max(viewportSize.Height - headerSize.Height, 0);
            availableSize = new(availableWidth, availableHeight);

            extent = CalculateExtent(availableSize);

            desiredSize = new(extent.Width, extent.Height);

            Extent = extent;
            Offset = groupItem.Constraints.Viewport.Location;
            Viewport = groupItem.Constraints.Viewport.Size;
            CacheLength = groupItem.Constraints.CacheLength;
            CacheLengthUnit = groupItem.Constraints.CacheLengthUnit; // can be Item or Pixel
        }
        else
        {
            extent = CalculateExtent(availableSize);
            var desiredWidth = Math.Min(availableSize.Width, extent.Width);
            var desiredHeight = Math.Min(availableSize.Height, extent.Height);
            desiredSize = new(desiredWidth, desiredHeight);

            UpdateScrollInfo(desiredSize, extent);
            CacheLength = GetCacheLength(ItemsOwner);
            CacheLengthUnit = GetCacheLengthUnit(ItemsOwner); // can be Page, Item or Pixel
        }

        ItemRange = UpdateItemRange();

        RealizeItems();
        VirtualizeItems();

        return desiredSize;
    }

    /// <summary>Realizes visible and cached items.</summary>
    protected virtual void RealizeItems()
    {
        var startPosition = RecyclingItemContainerGenerator.GeneratorPositionFromIndex(ItemRange.StartIndex);
        var childIndex = startPosition.Offset == 0 ? startPosition.Index : startPosition.Index + 1;

        using var at = RecyclingItemContainerGenerator.StartAt(startPosition, GeneratorDirection.Forward, true);

        for (var i = ItemRange.StartIndex; i <= ItemRange.EndIndex; i++, childIndex++)
        {
            var child = (UIElement)RecyclingItemContainerGenerator.GenerateNext(out var isNewlyRealized);

            if (
                isNewlyRealized
                || !InternalChildren.Contains(child))
            {
                if (childIndex >= InternalChildren.Count)
                {
                    AddInternalChild(child);
                }
                else
                {
                    InsertInternalChild(childIndex, child);
                }

                RecyclingItemContainerGenerator.PrepareItemContainer(child);

                child.Measure(new(double.PositiveInfinity, double.PositiveInfinity));
            }

            if (child is not IHierarchicalVirtualizationAndScrollInfo groupItem)
            {
                continue;
            }

            groupItem.Constraints = new(
                new VirtualizationCacheLength(0),
                VirtualizationCacheLengthUnit.Item,
                new Rect(0, 0, ViewportWidth, ViewportHeight));

            child.Measure(new(ViewportWidth, ViewportHeight));
        }
    }

    /// <summary>Virtualizes (cleanups) no longer visible or cached items.</summary>
    protected virtual void VirtualizeItems()
    {
        for (var childIndex = InternalChildren.Count - 1; childIndex >= 0; childIndex--)
        {
            var generatorPosition = GetGeneratorPositionFromChildIndex(childIndex);

            var itemIndex = RecyclingItemContainerGenerator.IndexFromGeneratorPosition(generatorPosition);

            if (itemIndex == -1 || ItemRange.Contains(itemIndex))
            {
                continue;
            }

            if (VirtualizationMode == VirtualizationMode.Recycling)
            {
                RecyclingItemContainerGenerator.Recycle(generatorPosition, 1);
            }
            else
            {
                RecyclingItemContainerGenerator.Remove(generatorPosition, 1);
            }

            RemoveInternalChildRange(childIndex, 1);
        }
    }

    /// <summary>Calculates the extent that would be needed to show all items.</summary>
    /// <param name="availableSize">Size of the available.</param>
    /// <returns>A Size.</returns>
    protected abstract Size CalculateExtent(Size availableSize);

    /// <summary>Calculates the item range that is visible in the viewport or cached.</summary>
    /// <returns>ItemRange.</returns>
    protected abstract ItemRange UpdateItemRange();

    /// <summary>Coerces the horizontal offset when the viewport reaches the extent.</summary>
    /// <param name="availableSize">The available size.</param>
    /// <param name="extent">The extent.</param>
    /// <returns><c>true</c> if the offset changed; otherwise, <c>false</c>.</returns>
    private bool CoerceHorizontalOffset(Size availableSize, Size extent)
    {
        if (ViewportWidth == 0 || HorizontalOffset == 0 || HorizontalOffset + ViewportWidth + 1 < ExtentWidth)
        {
            return false;
        }

        Offset = new(extent.Width - availableSize.Width, Offset.Y);
        return true;
    }

    /// <summary>Coerces the vertical offset when the viewport reaches the extent.</summary>
    /// <param name="availableSize">The available size.</param>
    /// <param name="extent">The extent.</param>
    /// <returns><c>true</c> if the offset changed; otherwise, <c>false</c>.</returns>
    private bool CoerceVerticalOffset(Size availableSize, Size extent)
    {
        if (ViewportHeight == 0 || VerticalOffset == 0 || VerticalOffset + ViewportHeight + 1 < ExtentHeight)
        {
            return false;
        }

        Offset = new(Offset.X, extent.Height - availableSize.Height);
        return true;
    }

    /// <summary>Updates the extent.</summary>
    /// <param name="extent">The extent.</param>
    /// <returns><c>true</c> if the extent changed; otherwise, <c>false</c>.</returns>
    private bool UpdateExtent(Size extent)
    {
        if (extent == Extent)
        {
            return false;
        }

        Extent = extent;
        return true;
    }

    /// <summary>Updates the viewport.</summary>
    /// <param name="availableSize">The available size.</param>
    /// <returns><c>true</c> if the viewport changed; otherwise, <c>false</c>.</returns>
    private bool UpdateViewport(Size availableSize)
    {
        if (availableSize == Viewport)
        {
            return false;
        }

        Viewport = availableSize;
        return true;
    }
}
