// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Leaves wheel input unhandled when another scroll viewer should receive it.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class PassiveScrollViewer : ScrollViewer
{
    /// <summary>Identifies the <see cref="IsScrollSpillEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty IsScrollSpillEnabledProperty = DependencyProperty.Register(
        nameof(IsScrollSpillEnabled),
        typeof(bool),
        typeof(PassiveScrollViewer),
        new(true));

    /// <summary>Gets or sets a value indicating whether blocked inner scrolling should be propagated forward.</summary>
    public bool IsScrollSpillEnabled
    {
        get => (bool)GetValue(IsScrollSpillEnabledProperty);
        set => SetValue(IsScrollSpillEnabledProperty, value);
    }

    /// <summary>Gets a value indicating whether vertical scrolling is disabled.</summary>
    private bool IsVerticalScrollingDisabled => VerticalScrollBarVisibility == ScrollBarVisibility.Disabled;

    /// <summary>Gets a value indicating whether the content has no vertical scroll range.</summary>
    private bool IsContentSmallerThanViewport => ScrollableHeight <= 0;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Scrolls with the wheel unless the viewer cannot move or should pass the input to a parent.</summary>
    /// <param name="e">The wheel event data, including the direction of travel.</param>
    /// <exception cref="ArgumentNullException"><paramref name="e"/> is null.</exception>
    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        ThrowHelper.ThrowIfNull(e, nameof(e));

        if (
            IsVerticalScrollingDisabled
            || IsContentSmallerThanViewport
            || (IsScrollSpillEnabled && HasReachedEndOfScrolling(e)))
        {
            return;
        }

        base.OnMouseWheel(e);
    }

    /// <summary>Checks whether the viewer is at the edge toward which the wheel is moving.</summary>
    /// <param name="e">The wheel event data that supplies the direction.</param>
    /// <returns><c>true</c> at the top for upward input or at the bottom for downward input; otherwise, <c>false</c>.</returns>
    private bool HasReachedEndOfScrolling(MouseWheelEventArgs e) => ((e.Delta > 0) && (VerticalOffset == 0)) || ((e.Delta < 0) && (VerticalOffset >= ScrollableHeight));
}
