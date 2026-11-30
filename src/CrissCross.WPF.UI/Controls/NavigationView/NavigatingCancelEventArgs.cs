// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Identifies a proposed page and lets a handler cancel navigation to it.</summary>
/// <param name="routedEvent">The routed <c>Navigating</c> event identifier.</param>
/// <param name="source">The object that raised the event.</param>
/// <seealso cref="RoutedEventArgs" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class NavigatingCancelEventArgs(RoutedEvent routedEvent, object source) : RoutedEventArgs(routedEvent, source)
{
    /// <summary>Gets the page that will be opened if the request is not cancelled.</summary>
    public required object Page { get; init; }

    /// <summary>Gets or sets a value indicating whether the handler cancels the request.</summary>
    /// <value>True to keep the current page; otherwise, false.</value>
    public bool Cancel { get; set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
