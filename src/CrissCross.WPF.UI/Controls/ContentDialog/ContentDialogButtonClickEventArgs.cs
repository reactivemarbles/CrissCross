// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Reports which button the user activated in a content dialog.</summary>
/// <param name="routedEvent">The button click event that carries these details.</param>
/// <param name="source">The dialog that raised the event.</param>
/// <seealso cref="RoutedEventArgs" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ContentDialogButtonClickEventArgs(RoutedEvent routedEvent, object source) : RoutedEventArgs(routedEvent, source)
{
    /// <summary>Gets the dialog button that raised the event: primary, secondary, or close.</summary>
    public required ContentDialogButton Button { get; init; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
