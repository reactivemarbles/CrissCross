// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Carries the color reported by a WPF routed event.</summary>
/// <param name="routedEvent">The event that reports the color, such as a picker's color change event.</param>
/// <param name="color">The color to report to event handlers.</param>
/// <seealso cref="RoutedEventArgs" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ColorRoutedEventArgs(RoutedEvent routedEvent, Color color) : RoutedEventArgs(routedEvent)
{
    /// <summary>Gets the color carried by the event, including its opacity.</summary>
    public Color Color { get; } = color;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
