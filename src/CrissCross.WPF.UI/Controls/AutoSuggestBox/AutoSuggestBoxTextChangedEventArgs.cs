// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides data for the <see cref="AutoSuggestBox.TextChanged"/> event.</summary>
/// <param name="eventArgs">The routed event identifier.</param>
/// <param name="sender">The control that raised the event.</param>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class AutoSuggestBoxTextChangedEventArgs(RoutedEvent eventArgs, object sender) : RoutedEventArgs(eventArgs, sender)
{
    /// <summary>Gets the text after the change.</summary>
    public required string Text { get; init; }

    /// <summary>Gets whether the change came from typing, choosing a suggestion or setting the text in code.</summary>
    public required AutoSuggestionBoxTextChangeReason Reason { get; init; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
