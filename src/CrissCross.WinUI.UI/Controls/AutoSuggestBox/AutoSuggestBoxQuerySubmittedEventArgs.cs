// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Provides the text that the user submitted in an <see cref="AutoSuggestBox"/>.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class AutoSuggestBoxQuerySubmittedEventArgs : EventArgs
{
    /// <summary>Gets the text that the user submitted.</summary>
    public required string QueryText { get; init; }

    /// <summary>Gets or sets a value indicating whether a handler took care of the event.</summary>
    public bool Handled { get; set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
