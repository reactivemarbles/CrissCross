// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Base class for panels that create elements only for the items near the visible area.</summary>
/// <remarks>The panel scrolls with the nearest <see cref="ScrollViewer"/> around it.</remarks>
[DebuggerDisplay("VirtualizingPanelBase: {ScrollOwner}")]
public abstract class VirtualizingPanelBase : ItemsRepeater
{
    /// <summary>Property for <see cref="ScrollLineDelta"/>.</summary>
    public static readonly DependencyProperty ScrollLineDeltaProperty = DependencyProperty.Register(
        nameof(ScrollLineDelta),
        typeof(double),
        typeof(VirtualizingPanelBase),
        new(DefaultScrollLineDelta));

    /// <summary>Property for <see cref="MouseWheelDelta"/>.</summary>
    public static readonly DependencyProperty MouseWheelDeltaProperty = DependencyProperty.Register(
        nameof(MouseWheelDelta),
        typeof(double),
        typeof(VirtualizingPanelBase),
        new(DefaultMouseWheelDelta));

    /// <summary>Property for <see cref="ScrollLineDeltaItem"/>.</summary>
    public static readonly DependencyProperty ScrollLineDeltaItemProperty = DependencyProperty.Register(
        nameof(ScrollLineDeltaItem),
        typeof(int),
        typeof(VirtualizingPanelBase),
        new(1));

    /// <summary>Property for <see cref="MouseWheelDeltaItem"/>.</summary>
    public static readonly DependencyProperty MouseWheelDeltaItemProperty = DependencyProperty.Register(
        nameof(MouseWheelDeltaItem),
        typeof(int),
        typeof(VirtualizingPanelBase),
        new(DefaultMouseWheelDeltaItem));

    /// <summary>Property for <see cref="ScrollUnit"/>.</summary>
    public static readonly DependencyProperty ScrollUnitProperty = DependencyProperty.Register(
        nameof(ScrollUnit),
        typeof(ScrollUnit),
        typeof(VirtualizingPanelBase),
        new(ScrollUnit.Item));

    /// <summary>Property for <see cref="IsVirtualizing"/>.</summary>
    public static readonly DependencyProperty IsVirtualizingProperty = DependencyProperty.Register(
        nameof(IsVirtualizing),
        typeof(bool),
        typeof(VirtualizingPanelBase),
        new(true, OnLayoutPropertyChanged));

    /// <summary>Property for <see cref="CacheLength"/>.</summary>
    public static readonly DependencyProperty CacheLengthProperty = DependencyProperty.Register(
        nameof(CacheLength),
        typeof(double),
        typeof(VirtualizingPanelBase),
        new(1D, OnLayoutPropertyChanged));

    /// <summary>Property for <see cref="CacheLengthUnit"/>.</summary>
    public static readonly DependencyProperty CacheLengthUnitProperty = DependencyProperty.Register(
        nameof(CacheLengthUnit),
        typeof(VirtualizationCacheLengthUnit),
        typeof(VirtualizingPanelBase),
        new(VirtualizationCacheLengthUnit.Page, OnLayoutPropertyChanged));

    /// <summary>The distance of one line in pixels.</summary>
    private const double DefaultScrollLineDelta = 16D;

    /// <summary>The distance of one wheel notch in pixels.</summary>
    private const double DefaultMouseWheelDelta = 48D;

    /// <summary>The distance of one wheel notch in items.</summary>
    private const int DefaultMouseWheelDeltaItem = 3;

    /// <summary>The wheel movement that Windows reports for one notch.</summary>
    private const int WheelNotch = 120;

    /// <summary>Connects the items repeater to this panel.</summary>
    private readonly VirtualizingPanelLayout _layout;

    /// <summary>The wheel movement that is not yet a whole notch.</summary>
    private int _wheelRemainder;

    /// <summary>Initializes a new instance of the <see cref="VirtualizingPanelBase"/> class.</summary>
    protected VirtualizingPanelBase()
    {
        _layout = new(MeasurePanel, ArrangeItems, OnItemsChanged);
        Layout = _layout;
        Loaded += OnLoaded;
        Unloaded += UnloadedEvents.Create<VirtualizingPanelBase>(static element => element.OnUnloaded());
        PointerWheelChanged += OnPointerWheelChanged;
    }

    /// <summary>Gets or sets the scroll viewer that shows the panel. The panel finds it when it is loaded.</summary>
    public ScrollViewer? ScrollOwner
    {
        get;
        set
        {
            if (ReferenceEquals(field, value))
            {
                return;
            }

            field?.ViewChanged -= OnViewChanged;
            field?.SizeChanged -= OnScrollOwnerSizeChanged;
            field = value;
            value?.ViewChanged += OnViewChanged;
            value?.SizeChanged += OnScrollOwnerSizeChanged;
            UpdateScrollInfo();
        }
    }

    /// <summary>Gets a value indicating whether the content can scroll vertically.</summary>
    public bool CanVerticallyScroll => ScrollOwner is { VerticalScrollMode: not ScrollMode.Disabled };

    /// <summary>Gets a value indicating whether the content can scroll horizontally.</summary>
    public bool CanHorizontallyScroll => ScrollOwner is { HorizontalScrollMode: not ScrollMode.Disabled };

    /// <summary>Gets or sets scroll line delta for pixel based scrolling. The default value is 16 dp.</summary>
    public double ScrollLineDelta
    {
        get => (double)GetValue(ScrollLineDeltaProperty);
        set => SetValue(ScrollLineDeltaProperty, value);
    }

    /// <summary>Gets or sets mouse wheel delta for pixel based scrolling. The default value is 48 dp.</summary>
    public double MouseWheelDelta
    {
        get => (double)GetValue(MouseWheelDeltaProperty);
        set => SetValue(MouseWheelDeltaProperty, value);
    }

    /// <summary>Gets or sets scroll line delta for item based scrolling. The default value is 1 item.</summary>
    public int ScrollLineDeltaItem
    {
        get => (int)GetValue(ScrollLineDeltaItemProperty);
        set => SetValue(ScrollLineDeltaItemProperty, value);
    }

    /// <summary>Gets or sets mouse wheel delta for item based scrolling. The default value is 3 items.</summary>
    public int MouseWheelDeltaItem
    {
        get => (int)GetValue(MouseWheelDeltaItemProperty);
        set => SetValue(MouseWheelDeltaItemProperty, value);
    }

    /// <summary>Gets or sets whether the line and wheel methods scroll by pixels or by items. The default value is Item.</summary>
    public ScrollUnit ScrollUnit
    {
        get => (ScrollUnit)GetValue(ScrollUnitProperty);
        set => SetValue(ScrollUnitProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether only the items near the visible area have elements.</summary>
    public bool IsVirtualizing
    {
        get => (bool)GetValue(IsVirtualizingProperty);
        set => SetValue(IsVirtualizingProperty, value);
    }

    /// <summary>Gets or sets the length of the cache on each side of the visible area. The default value is 1.</summary>
    public double CacheLength
    {
        get => (double)GetValue(CacheLengthProperty);
        set => SetValue(CacheLengthProperty, value);
    }

    /// <summary>Gets or sets the unit of <see cref="CacheLength"/>. The default value is Page.</summary>
    public VirtualizationCacheLengthUnit CacheLengthUnit
    {
        get => (VirtualizationCacheLengthUnit)GetValue(CacheLengthUnitProperty);
        set => SetValue(CacheLengthUnitProperty, value);
    }

    /// <summary>Gets width of the <see cref="Extent"/>.</summary>
    public double ExtentWidth => Extent.Width;

    /// <summary>Gets height of the <see cref="Extent"/>.</summary>
    public double ExtentHeight => Extent.Height;

    /// <summary>Gets the horizontal offset.</summary>
    public double HorizontalOffset => Offset.X;

    /// <summary>Gets the vertical offset.</summary>
    public double VerticalOffset => Offset.Y;

    /// <summary>Gets the <see cref="Viewport"/> width.</summary>
    public double ViewportWidth => Viewport.Width;

    /// <summary>Gets the <see cref="Viewport"/> height.</summary>
    public double ViewportHeight => Viewport.Height;

    /// <summary>Gets or sets the direction in which the panel scrolls when user turns the mouse wheel.</summary>
    protected ScrollDirection MouseWheelScrollDirection { get; set; } = ScrollDirection.Vertical;

    /// <summary>Gets the number of items in the panel.</summary>
    protected int ItemCount { get; private set; }

    /// <summary>Gets or sets the range of items that have elements.</summary>
    protected ItemRange ItemRange { get; set; } = new(0, -1);

    /// <summary>Gets the current horizontal and vertical scroll offsets in device-independent pixels.</summary>
    protected Point Offset { get; private set; }

    /// <summary>Gets the size of all items together.</summary>
    protected Size Extent { get; private set; }

    /// <summary>Gets the size of the visible area in device-independent pixels.</summary>
    protected Size Viewport { get; private set; }

    /// <summary>Scrolls until an element of the panel is visible.</summary>
    /// <param name="visual">The element.</param>
    /// <param name="rectangle">The part of the element to show. Its size is used.</param>
    /// <returns>The scrolled distance, and the size of the visible part.</returns>
    public virtual Rect MakeVisible(UIElement? visual, Rect rectangle)
    {
        if (visual is null)
        {
            return default;
        }

        var position = visual.TransformToVisual(this).TransformPoint(default);
        var distanceX = WrapMetrics.GetScrollDistance(position.X, rectangle.Width, Offset.X, Viewport.Width);
        var distanceY = WrapMetrics.GetScrollDistance(position.Y, rectangle.Height, Offset.Y, Viewport.Height);
        SetHorizontalOffset(Offset.X + distanceX);
        SetVerticalOffset(Offset.Y + distanceY);
        return new(distanceX, distanceY, Math.Min(rectangle.Width, Viewport.Width), Math.Min(rectangle.Height, Viewport.Height));
    }

    /// <summary>Scrolls until the item with an index is visible.</summary>
    /// <param name="index">The index of the item.</param>
    public abstract void BringIndexIntoView(int index);

    /// <summary>Sets the vertical offset.</summary>
    /// <param name="offset">The offset.</param>
    public void SetVerticalOffset(double offset)
    {
        Offset = new(Offset.X, WrapMetrics.CoerceOffset(offset, Viewport.Height, Extent.Height));
        _ = ScrollOwner?.ChangeView(null, Offset.Y, null, true);
    }

    /// <summary>Sets the horizontal offset.</summary>
    /// <param name="offset">The offset.</param>
    public void SetHorizontalOffset(double offset)
    {
        Offset = new(WrapMetrics.CoerceOffset(offset, Viewport.Width, Extent.Width), Offset.Y);
        _ = ScrollOwner?.ChangeView(Offset.X, null, null, true);
    }

    /// <summary>Scrolls up by one line.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LineUp() => ScrollVertical(ScrollUnit == ScrollUnit.Pixel ? -ScrollLineDelta : GetLineUpScrollAmount());

    /// <summary>Scrolls down by one line.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LineDown() => ScrollVertical(ScrollUnit == ScrollUnit.Pixel ? ScrollLineDelta : GetLineDownScrollAmount());

    /// <summary>Scrolls left by one line.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LineLeft() => ScrollHorizontal(ScrollUnit == ScrollUnit.Pixel ? -ScrollLineDelta : GetLineLeftScrollAmount());

    /// <summary>Scrolls right by one line.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LineRight() => ScrollHorizontal(ScrollUnit == ScrollUnit.Pixel ? ScrollLineDelta : GetLineRightScrollAmount());

    /// <summary>Scrolls back by one notch of the mouse wheel.</summary>
    public void MouseWheelUp()
    {
        if (MouseWheelScrollDirection == ScrollDirection.Vertical)
        {
            ScrollVertical(ScrollUnit == ScrollUnit.Pixel ? -MouseWheelDelta : GetMouseWheelUpScrollAmount());
            return;
        }

        MouseWheelLeft();
    }

    /// <summary>Scrolls forward by one notch of the mouse wheel.</summary>
    public void MouseWheelDown()
    {
        if (MouseWheelScrollDirection == ScrollDirection.Vertical)
        {
            ScrollVertical(ScrollUnit == ScrollUnit.Pixel ? MouseWheelDelta : GetMouseWheelDownScrollAmount());
            return;
        }

        MouseWheelRight();
    }

    /// <summary>Scrolls left by one notch of the mouse wheel.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void MouseWheelLeft() =>
        ScrollHorizontal(ScrollUnit == ScrollUnit.Pixel ? -MouseWheelDelta : GetMouseWheelLeftScrollAmount());

    /// <summary>Scrolls right by one notch of the mouse wheel.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void MouseWheelRight() =>
        ScrollHorizontal(ScrollUnit == ScrollUnit.Pixel ? MouseWheelDelta : GetMouseWheelRightScrollAmount());

    /// <summary>Scrolls up by one page.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PageUp() => ScrollVertical(ScrollUnit == ScrollUnit.Pixel ? -ViewportHeight : GetPageUpScrollAmount());

    /// <summary>Scrolls down by one page.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PageDown() => ScrollVertical(ScrollUnit == ScrollUnit.Pixel ? ViewportHeight : GetPageDownScrollAmount());

    /// <summary>Scrolls left by one page.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PageLeft() => ScrollHorizontal(ScrollUnit == ScrollUnit.Pixel ? -ViewportWidth : GetPageLeftScrollAmount());

    /// <summary>Scrolls right by one page.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PageRight() => ScrollHorizontal(ScrollUnit == ScrollUnit.Pixel ? ViewportWidth : GetPageRightScrollAmount());

    /// <summary>Starts a new measure pass after an option of a panel changed.</summary>
    /// <param name="d">The panel.</param>
    /// <param name="e">The change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static void OnLayoutPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((VirtualizingPanelBase)d).InvalidateItems();

    /// <summary>Requests a new measure pass for the items.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void InvalidateItems() => _layout.Invalidate();

    /// <summary>Lets a derived panel respond when items are added or removed.</summary>
    /// <param name="args">The added and removed items.</param>
    protected virtual void OnItemsChanged(NotifyCollectionChangedEventArgs args)
    {
    }

    /// <summary>Updates the sizes that the other calculations need. It runs first in each measure pass.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <param name="availableSize">The space for the panel.</param>
    protected virtual void UpdateItemMetrics(VirtualizingLayoutContext context, Size availableSize)
    {
    }

    /// <summary>Creates and measures the elements of the current item range. Other elements are recycled.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <param name="availableSize">The space for the panel.</param>
    protected virtual void RealizeItems(VirtualizingLayoutContext context, Size availableSize)
    {
        ArgumentExceptionHelper.ThrowIfNull(context);
        for (var i = ItemRange.StartIndex; i <= ItemRange.EndIndex; i++)
        {
            context.GetOrCreateElementAt(i).Measure(new(double.PositiveInfinity, double.PositiveInfinity));
        }
    }

    /// <summary>Places the realized items.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <param name="finalSize">The space of the panel.</param>
    /// <returns>The used size.</returns>
    protected abstract Size ArrangeItems(VirtualizingLayoutContext context, Size finalSize);

    /// <summary>Gets the cache in the unit of the items repeater, which counts the pages of both sides together.</summary>
    /// <returns>The number of pages.</returns>
    protected abstract double GetCachePages();

    /// <summary>Sets vertical scroll offset by given amount.</summary>
    /// <param name="amount">The value by which the offset is to be increased.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void ScrollVertical(double amount) => SetVerticalOffset(VerticalOffset + amount);

    /// <summary>Sets horizontal scroll offset by given amount.</summary>
    /// <param name="amount">The value by which the offset is to be increased.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void ScrollHorizontal(double amount) => SetHorizontalOffset(HorizontalOffset + amount);

    /// <summary>Calculates the extent that would be needed to show all items.</summary>
    /// <param name="availableSize">The space for the panel.</param>
    /// <returns>The size of all items together.</returns>
    protected abstract Size CalculateExtent(Size availableSize);

    /// <summary>Calculates the item range that is visible in the viewport or cached.</summary>
    /// <param name="realizationRect">The visible area together with the cache.</param>
    /// <returns>The first and last item.</returns>
    protected abstract ItemRange UpdateItemRange(Rect realizationRect);

    /// <summary>Gets line up scroll amount.</summary>
    /// <returns>A negative distance.</returns>
    protected abstract double GetLineUpScrollAmount();

    /// <summary>Gets line down scroll amount.</summary>
    /// <returns>A positive distance.</returns>
    protected abstract double GetLineDownScrollAmount();

    /// <summary>Gets line left scroll amount.</summary>
    /// <returns>A negative distance.</returns>
    protected abstract double GetLineLeftScrollAmount();

    /// <summary>Gets line right scroll amount.</summary>
    /// <returns>A positive distance.</returns>
    protected abstract double GetLineRightScrollAmount();

    /// <summary>Gets mouse wheel up scroll amount.</summary>
    /// <returns>A negative distance.</returns>
    protected abstract double GetMouseWheelUpScrollAmount();

    /// <summary>Gets mouse wheel down scroll amount.</summary>
    /// <returns>A positive distance.</returns>
    protected abstract double GetMouseWheelDownScrollAmount();

    /// <summary>Gets mouse wheel left scroll amount.</summary>
    /// <returns>A negative distance.</returns>
    protected abstract double GetMouseWheelLeftScrollAmount();

    /// <summary>Gets mouse wheel right scroll amount.</summary>
    /// <returns>A positive distance.</returns>
    protected abstract double GetMouseWheelRightScrollAmount();

    /// <summary>Gets page up scroll amount.</summary>
    /// <returns>A negative distance.</returns>
    protected abstract double GetPageUpScrollAmount();

    /// <summary>Gets page down scroll amount.</summary>
    /// <returns>A positive distance.</returns>
    protected abstract double GetPageDownScrollAmount();

    /// <summary>Gets page left scroll amount.</summary>
    /// <returns>A negative distance.</returns>
    protected abstract double GetPageLeftScrollAmount();

    /// <summary>Gets page right scroll amount.</summary>
    /// <returns>A positive distance.</returns>
    protected abstract double GetPageRightScrollAmount();

    /// <summary>Realizes and measures the items near the visible area.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <param name="availableSize">The space for the panel.</param>
    /// <returns>The size of all items together.</returns>
    private Size MeasurePanel(VirtualizingLayoutContext context, Size availableSize)
    {
        ItemCount = context.ItemCount;
        UpdateItemMetrics(context, availableSize);
        Extent = CalculateExtent(availableSize);
        ItemRange = IsVirtualizing ? UpdateItemRange(context.RealizationRect) : new(0, ItemCount - 1);
        RealizeItems(context, availableSize);
        UpdateCache();
        return Extent;
    }

    /// <summary>Finds the scroll viewer around the panel.</summary>
    /// <param name="sender">The panel.</param>
    /// <param name="e">The event data.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        var current = VisualTreeHelper.GetParent(this);
        while (current is not null and not ScrollViewer)
        {
            current = VisualTreeHelper.GetParent(current);
        }

        ScrollOwner = current as ScrollViewer;
    }

    /// <summary>Lets go of the scroll viewer.</summary>
    private void OnUnloaded() => ScrollOwner = null;

    /// <summary>Takes over the position that the user scrolled to.</summary>
    /// <param name="sender">The scroll viewer.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnViewChanged(object? sender, ScrollViewerViewChangedEventArgs e) => UpdateScrollInfo();

    /// <summary>Takes over the new size of the visible area.</summary>
    /// <param name="sender">The scroll viewer.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnScrollOwnerSizeChanged(object sender, SizeChangedEventArgs e) => UpdateScrollInfo();

    /// <summary>Copies the position and the visible size from the scroll viewer.</summary>
    private void UpdateScrollInfo()
    {
        if (ScrollOwner is not { } owner)
        {
            return;
        }

        Offset = new(owner.HorizontalOffset, owner.VerticalOffset);
        Viewport = new(owner.ViewportWidth, owner.ViewportHeight);
        UpdateCache();
    }

    /// <summary>Passes the cache length to the items repeater.</summary>
    private void UpdateCache()
    {
        const double tolerance = 0.01;
        var pages = GetCachePages();
        if (Math.Abs(VerticalCacheLength - pages) <= tolerance && Math.Abs(HorizontalCacheLength - pages) <= tolerance)
        {
            return;
        }

        VerticalCacheLength = pages;
        HorizontalCacheLength = pages;
    }

    /// <summary>Scrolls by the distance that is set for the wheel.</summary>
    /// <param name="sender">The panel.</param>
    /// <param name="e">The wheel movement.</param>
    private void OnPointerWheelChanged(object sender, PointerRoutedEventArgs e)
    {
        var properties = e.GetCurrentPoint(this).Properties;
        if (ScrollOwner is null || properties.IsHorizontalMouseWheel || e.KeyModifiers != Windows.System.VirtualKeyModifiers.None)
        {
            return;
        }

        var before = Offset;
        var notches = WrapMetrics.TakeNotches(ref _wheelRemainder, properties.MouseWheelDelta, WheelNotch);
        for (var i = 0; i < Math.Abs(notches); i++)
        {
            if (notches > 0)
            {
                MouseWheelUp();
            }
            else
            {
                MouseWheelDown();
            }
        }

        // At the end of the content, a scroll viewer further out can take the movement.
        e.Handled = notches == 0 || before != Offset;
    }
}
