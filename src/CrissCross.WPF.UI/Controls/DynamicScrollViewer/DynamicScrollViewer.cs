// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Reports recent horizontal and vertical scrolling separately.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(DynamicScrollViewer), "DynamicScrollViewer.bmp")]
[DefaultEvent("ScrollChangedEvent")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class DynamicScrollViewer : PassiveScrollViewer
{
    /// <summary>Property for <see cref="IsScrollingVertically"/>.</summary>
    public static readonly DependencyProperty IsScrollingVerticallyProperty = DependencyProperty.Register(
        nameof(IsScrollingVertically),
        typeof(bool),
        typeof(DynamicScrollViewer),
        new(false, IsScrollingVerticallyProperty_OnChanged));

    /// <summary>Property for <see cref="IsScrollingHorizontally"/>.</summary>
    public static readonly DependencyProperty IsScrollingHorizontallyProperty = DependencyProperty.Register(
        nameof(IsScrollingHorizontally),
        typeof(bool),
        typeof(DynamicScrollViewer),
        new(false, IsScrollingHorizontally_OnChanged));

    /// <summary>Property for <see cref="MinimalChange"/>.</summary>
    public static readonly DependencyProperty MinimalChangeProperty = DependencyProperty.Register(
        nameof(MinimalChange),
        typeof(double),
        typeof(DynamicScrollViewer),
        new(40D, MinimalChangeProperty_OnChanged));

    /// <summary>Property for <see cref="Timeout"/>.</summary>
    public static readonly DependencyProperty TimeoutProperty = DependencyProperty.Register(
        nameof(Timeout),
        typeof(int),
        typeof(DynamicScrollViewer),
        new(1200, TimeoutProperty_OnChanged));

    /// <summary>The maximum requested timeout that is used without clamping.</summary>
    private const int MaximumRequestedDelayMilliseconds = 10_000;

    /// <summary>The timeout used when the requested delay is too large.</summary>
    private const int MaximumScrollDelayMilliseconds = 1000;

    /// <summary>Identifies the latest vertical scroll check.</summary>
    private readonly EventIdentifier _verticalIdentifier = new();

    /// <summary>Identifies the latest horizontal scroll check.</summary>
    private readonly EventIdentifier _horizontalIdentifier = new();

    /// <summary>Caches the vertical state to avoid reading the dependency property on each scroll event.</summary>
    private bool _scrollingVertically;

    /// <summary>Caches the horizontal state to avoid reading the dependency property on each scroll event.</summary>
    private bool _scrollingHorizontally;

    /// <summary>The inactivity delay cached for vertical scroll checks, in milliseconds.</summary>
    private int _timeout = 1200;

    /// <summary>The minimum offset change cached for scroll events.</summary>
    private double _minimalChange = 40D;

    /// <summary>Gets or sets a value indicating whether recent vertical scrolling keeps the axis active.</summary>
    public bool IsScrollingVertically
    {
        get => (bool)GetValue(IsScrollingVerticallyProperty);
        set => SetValue(IsScrollingVerticallyProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether recent horizontal scrolling keeps the axis active.</summary>
    public bool IsScrollingHorizontally
    {
        get => (bool)GetValue(IsScrollingHorizontallyProperty);
        set => SetValue(IsScrollingHorizontallyProperty, value);
    }

    /// <summary>Gets or sets the offset threshold that a single scroll event must exceed to mark an axis active.</summary>
    /// <value>The threshold in the viewer's scroll units. The default is 40.</value>
    public double MinimalChange
    {
        get => (double)GetValue(MinimalChangeProperty);
        set => SetValue(MinimalChangeProperty, value);
    }

    /// <summary>Gets or sets the inactivity delay in milliseconds before clearing a scrolling flag.</summary>
    /// <value>The default is 1,200 milliseconds. Values of 10,000 milliseconds or more use a 1,000 millisecond delay.</value>
    public int Timeout
    {
        get => (int)GetValue(TimeoutProperty);
        set => SetValue(TimeoutProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Updates each axis whose offset change exceeds the threshold after raising the scroll event.</summary>
    /// <param name="e">The scroll event data, including both offset changes.</param>
    /// <remarks>Overrides should call the base method to keep the scroll event and axis updates.</remarks>
    protected override void OnScrollChanged(ScrollChangedEventArgs e)
    {
        base.OnScrollChanged(e);

        if (e?.HorizontalChange > _minimalChange || e?.HorizontalChange < -_minimalChange)
        {
            _ = UpdateHorizontalScrollingStateAsync();
        }

        if ((e is null || e.VerticalChange <= _minimalChange) && (e is null || e.VerticalChange >= -_minimalChange))
        {
            return;
        }

        _ = UpdateVerticalScrollingStateAsync();
    }

    /// <summary>Copies the vertical scrolling property to the cached state.</summary>
    /// <param name="d">The viewer whose vertical state changed.</param>
    /// <param name="e">The property change data.</param>
    private static void IsScrollingVerticallyProperty_OnChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not DynamicScrollViewer scroll)
        {
            return;
        }

        scroll._scrollingVertically = scroll.IsScrollingVertically;
    }

    /// <summary>Copies the horizontal scrolling property to the cached state.</summary>
    /// <param name="d">The viewer whose horizontal state changed.</param>
    /// <param name="e">The property change data.</param>
    private static void IsScrollingHorizontally_OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not DynamicScrollViewer scroll)
        {
            return;
        }

        scroll._scrollingHorizontally = scroll.IsScrollingHorizontally;
    }

    /// <summary>Copies the offset threshold to the cache used by scroll events.</summary>
    /// <param name="d">The viewer whose threshold changed.</param>
    /// <param name="e">The property change data.</param>
    private static void MinimalChangeProperty_OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not DynamicScrollViewer scroll)
        {
            return;
        }

        scroll._minimalChange = scroll.MinimalChange;
    }

    /// <summary>Copies the inactivity delay to the cache used by vertical scroll checks.</summary>
    /// <param name="d">The viewer whose delay changed.</param>
    /// <param name="e">The property change data.</param>
    private static void TimeoutProperty_OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not DynamicScrollViewer scroll)
        {
            return;
        }

        scroll._timeout = scroll.Timeout;
    }

    /// <summary>Marks vertical scrolling active, then clears it if no later check replaced this one.</summary>
    /// <returns>A task that ends after the inactivity check. Negative delays skip the wait.</returns>
    private async Task UpdateVerticalScrollingStateAsync()
    {
        // TODO: Optimize
        // My main assumption here is that each scroll causes a new "event / thread" to be assigned.
        // If more than Timeout has passed since the last event, there is no interaction.
        // We pass this value to the ScrollBar and link it to IsMouseOver.
        // This way we have a dynamic scrollbar that responds to scroll / mouse over.
        var currentEvent = _verticalIdentifier.GetNext();

        if (!_scrollingVertically)
        {
            IsScrollingVertically = true;
        }

        if (_timeout > -1)
        {
            await Task.Delay(_timeout < MaximumRequestedDelayMilliseconds ? _timeout : MaximumScrollDelayMilliseconds);
        }

        if (!_verticalIdentifier.IsEqual(currentEvent) || !_scrollingVertically)
        {
            return;
        }

        IsScrollingVertically = false;
    }

    /// <summary>Marks horizontal scrolling active, then clears it if no later check replaced this one.</summary>
    /// <returns>A task that ends after the inactivity check.</returns>
    private async Task UpdateHorizontalScrollingStateAsync()
    {
        // TODO: Optimize
        // My main assumption here is that each scroll causes a new "event / thread" to be assigned.
        // If more than Timeout has passed since the last event, there is no interaction.
        // We pass this value to the ScrollBar and link it to IsMouseOver.
        // This way we have a dynamic scrollbar that responds to scroll / mouse over.
        var currentEvent = _horizontalIdentifier.GetNext();

        if (!_scrollingHorizontally)
        {
            IsScrollingHorizontally = true;
        }

        await Task.Delay(Timeout < MaximumRequestedDelayMilliseconds ? Timeout : MaximumScrollDelayMilliseconds);

        if (!_horizontalIdentifier.IsEqual(currentEvent) || !_scrollingHorizontally)
        {
            return;
        }

        IsScrollingHorizontally = false;
    }
}
