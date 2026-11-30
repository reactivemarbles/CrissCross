// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Keeps a scroll bar active during scrolling or while the pointer is over it.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(DynamicScrollBar), "DynamicScrollBar.bmp")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class DynamicScrollBar : System.Windows.Controls.Primitives.ScrollBar
{
    /// <summary>Property for <see cref="IsScrolling"/>.</summary>
    public static readonly DependencyProperty IsScrollingProperty = DependencyProperty.Register(
        nameof(IsScrolling),
        typeof(bool),
        typeof(DynamicScrollBar),
        new(false, IsScrollingProperty_OnChange));

    /// <summary>Property for <see cref="IsInteracted"/>.</summary>
    public static readonly DependencyProperty IsInteractedProperty = DependencyProperty.Register(
        nameof(IsInteracted),
        typeof(bool),
        typeof(DynamicScrollBar),
        new(false, IsInteractedProperty_OnChange));

    /// <summary>Property for <see cref="Timeout"/>.</summary>
    public static readonly DependencyProperty TimeoutProperty = DependencyProperty.Register(
        nameof(Timeout),
        typeof(int),
        typeof(DynamicScrollBar),
        new(1000));

    /// <summary>Identifies which interaction check should publish its result.</summary>
    private readonly EventIdentifier _interactiveIdentifier = new();

    /// <summary>The last observed scrolling state.</summary>
    private bool _isScrolling;

    /// <summary>The last observed interaction state.</summary>
    private bool _isInteracted;

    /// <summary>Gets or sets a value indicating whether scrolling should keep the bar active.</summary>
    public bool IsScrolling
    {
        get => (bool)GetValue(IsScrollingProperty);
        set => SetValue(IsScrollingProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether scrolling or pointer activity keeps the bar active.</summary>
    public bool IsInteracted
    {
        get => (bool)GetValue(IsInteractedProperty);
        set
        {
            if ((bool)GetValue(IsInteractedProperty) == value)
            {
                return;
            }

            SetValue(IsInteractedProperty, value);
        }
    }

    /// <summary>Gets or sets the inactivity delay in milliseconds before the bar becomes inactive.</summary>
    /// <value>The delay after scrolling ends and the pointer leaves. The default is 1,000 milliseconds.</value>
    public int Timeout
    {
        get => (int)GetValue(TimeoutProperty);
        set => SetValue(TimeoutProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Rechecks whether the bar should be active when the pointer enters.</summary>
    /// <param name="e">The pointer enter event data.</param>
    protected override void OnMouseEnter(MouseEventArgs e)
    {
        base.OnMouseEnter(e);

        _ = UpdateScroll().GetAwaiter();
    }

    /// <summary>Rechecks whether the bar should be active when the pointer leaves.</summary>
    /// <param name="e">The pointer leave event data.</param>
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);

        _ = UpdateScroll().GetAwaiter();
    }

    /// <summary>Records a scrolling change and rechecks whether the bar should be active.</summary>
    /// <param name="d">The scroll bar whose scrolling state changed.</param>
    /// <param name="e">The property change data.</param>
    private static void IsScrollingProperty_OnChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not DynamicScrollBar bar)
        {
            return;
        }

        if (bar._isScrolling == bar.IsScrolling)
        {
            return;
        }

        bar._isScrolling = !bar._isScrolling;

        _ = bar.UpdateScroll().GetAwaiter();
    }

    /// <summary>Records an interaction change and rechecks whether the bar should be active.</summary>
    /// <param name="d">The scroll bar whose interaction state changed.</param>
    /// <param name="e">The property change data.</param>
    private static void IsInteractedProperty_OnChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not DynamicScrollBar bar)
        {
            return;
        }

        if (bar._isInteracted == bar.IsInteracted)
        {
            return;
        }

        bar._isInteracted = !bar._isInteracted;

        _ = bar.UpdateScroll().GetAwaiter();
    }

    /// <summary>Activates the bar immediately. Delays deactivation and skips updates superseded by a later check.</summary>
    /// <returns>A task that ends when the check applies or skips the state change.</returns>
    private async Task UpdateScroll()
    {
        var currentEvent = _interactiveIdentifier.GetNext();
        var shouldScroll = IsMouseOver || _isScrolling;

        if (shouldScroll == _isInteracted)
        {
            return;
        }

        if (!shouldScroll)
        {
            await Task.Delay(Timeout);
        }

        if (!_interactiveIdentifier.IsEqual(currentEvent))
        {
            return;
        }

        IsInteracted = shouldScroll;
    }
}
