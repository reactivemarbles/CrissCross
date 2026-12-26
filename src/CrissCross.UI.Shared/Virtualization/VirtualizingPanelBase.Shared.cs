// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if !CRISSCROSS_WINUI
using System.Windows.Controls;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shared virtualization scroll commands and metrics.</summary>
public abstract partial class VirtualizingPanelBase
{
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

    /// <summary>Sets vertical scroll offset by given amount.</summary>
    /// <param name="amount">The value by which the offset is to be increased.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void ScrollVertical(double amount) => SetVerticalOffset(VerticalOffset + amount);

    /// <summary>Sets horizontal scroll offset by given amount.</summary>
    /// <param name="amount">The value by which the offset is to be increased.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void ScrollHorizontal(double amount) => SetHorizontalOffset(HorizontalOffset + amount);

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
}
