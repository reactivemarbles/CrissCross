// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Provides data for the routed event that reports a navigation to a page.</summary>
/// <remarks><see cref="NavigationView"/> raises the event after the navigation is approved and before it shows the page.</remarks>
/// <seealso cref="RoutedEventArgs" />
[System.Diagnostics.DebuggerDisplay("NavigatedEventArgs: {Page}")]
public class NavigatedEventArgs : RoutedEventArgs
{
    /// <summary>Initializes a new instance of the <see cref="NavigatedEventArgs"/> class.</summary>
    /// <param name="routedEvent">The routed event that carries this data.</param>
    /// <param name="source">The object that raises the event. The value may be <see langword="null"/>.</param>
    public NavigatedEventArgs(RoutedEvent routedEvent, object? source)
        : base(routedEvent, source)
    {
    }

    /// <summary>Gets the page that was navigated to.</summary>
    /// <value>
    /// The page instance that is the target of the navigation.
    /// </value>
    public required object Page { get; init; }
}
