// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Lets event handlers inspect the proposed result and keep the dialog open if needed.</summary>
/// <param name="routedEvent">The closing event that carries the proposed result.</param>
/// <param name="source">The dialog that is about to close.</param>
/// <seealso cref="RoutedEventArgs" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ContentDialogClosingEventArgs(RoutedEvent routedEvent, object source) : RoutedEventArgs(routedEvent, source)
{
    /// <summary>Gets the result that the dialog will return if this close request goes ahead.</summary>
    public required ContentDialogResult Result { get; init; }

    /// <summary>Gets or sets a value indicating whether to keep the dialog open.</summary>
    /// <value>True to cancel this close request. False to let it proceed.</value>
    public bool Cancel { get; set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
