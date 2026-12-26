// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Identifies the page accepted by a navigation request.</summary>
/// <seealso cref="RoutedEventArgs" />
[DebuggerDisplay("NavigatedEventArgs: {Page}")]
public class NavigatedEventArgs : RoutedEventArgs
{
    /// <summary>Gets the page that the navigation request accepted.</summary>
    public required object Page { get; init; }
}
