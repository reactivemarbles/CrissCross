// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>NavigatedEventArgs member.</summary>
/// <seealso cref="RoutedEventArgs" />
[System.Diagnostics.DebuggerDisplay("NavigatedEventArgs: {Page}")]
public class NavigatedEventArgs : RoutedEventArgs
{
    /// <summary>Initializes a new instance of the <see cref="NavigatedEventArgs"/> class.</summary>
    /// <param name="routedEvent">The routed event.</param>
    /// <param name="source">The source.</param>
    public NavigatedEventArgs(RoutedEvent routedEvent, object? source)
        : base(routedEvent, source)
    {
    }

    /// <summary>Gets the page that was navigated to.</summary>
    /// <value>
    /// The page.
    /// </value>
    public required object Page { get; init; }
}
