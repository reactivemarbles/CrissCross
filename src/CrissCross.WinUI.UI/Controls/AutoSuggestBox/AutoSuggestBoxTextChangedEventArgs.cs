// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Describes a change of the text in an <see cref="AutoSuggestBox"/>.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class AutoSuggestBoxTextChangedEventArgs : EventArgs
{
    /// <summary>Gets the text after the change.</summary>
    public required string Text { get; init; }

    /// <summary>Gets whether the change came from typing, choosing a suggestion or setting the text in code.</summary>
    public required AutoSuggestionBoxTextChangeReason Reason { get; init; }

    /// <summary>Gets or sets a value indicating whether a handler took care of the event. The built-in filter then does not run.</summary>
    public bool Handled { get; set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
