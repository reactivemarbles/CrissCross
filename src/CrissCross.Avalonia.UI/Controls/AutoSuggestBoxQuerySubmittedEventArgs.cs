// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Provides the AutoSuggestBoxQuerySubmittedEventArgs member.</summary>
[System.Diagnostics.DebuggerDisplay("AutoSuggestBoxQuerySubmittedEventArgs: {QueryText}")]
public sealed class AutoSuggestBoxQuerySubmittedEventArgs : RoutedEventArgs
{
    /// <summary>Initializes a new instance of the <see cref="AutoSuggestBoxQuerySubmittedEventArgs"/> class.</summary>
    /// <param name="routedEvent">The routed event.</param>
    /// <param name="sender">The sender.</param>
    public AutoSuggestBoxQuerySubmittedEventArgs(RoutedEvent routedEvent, object sender)
        : base(routedEvent, sender) { }

    /// <summary>Gets the query text.</summary>
    public string QueryText { get; init; } = string.Empty;
}
