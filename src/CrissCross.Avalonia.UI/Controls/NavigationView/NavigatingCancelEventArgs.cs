// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Provides data for the routed event raised before a navigation, and lets a handler cancel it.</summary>
/// <seealso cref="RoutedEventArgs" />
[System.Diagnostics.DebuggerDisplay("NavigatingCancelEventArgs: {Page}")]
public class NavigatingCancelEventArgs : RoutedEventArgs
{
    /// <summary>Initializes a new instance of the <see cref="NavigatingCancelEventArgs"/> class.</summary>
    /// <param name="routedEvent">The routed event that carries this data.</param>
    /// <param name="source">The object that raises the event. The value may be <see langword="null"/>.</param>
    public NavigatingCancelEventArgs(RoutedEvent routedEvent, object? source)
        : base(routedEvent, source) { }

    /// <summary>Gets the page being navigated to.</summary>
    /// <value>
    /// The page instance that is the target of the navigation.
    /// </value>
    public required object Page { get; init; }

    /// <summary>Gets or sets a value indicating whether to cancel the navigation.</summary>
    /// <value>
    ///   <c>true</c> to stop the navigation; otherwise, <c>false</c>. The default is <c>false</c>.
    /// </value>
    public bool Cancel { get; set; }
}
