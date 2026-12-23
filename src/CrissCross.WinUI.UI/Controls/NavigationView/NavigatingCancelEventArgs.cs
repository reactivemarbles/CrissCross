// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Identifies a proposed page and lets a handler cancel navigation to it.</summary>
/// <seealso cref="RoutedEventArgs" />
[DebuggerDisplay("NavigatingCancelEventArgs: {Page}")]
public class NavigatingCancelEventArgs : RoutedEventArgs
{
    /// <summary>Gets the page that will be opened if the request is not cancelled.</summary>
    public required object Page { get; init; }

    /// <summary>Gets or sets a value indicating whether the handler cancels the request.</summary>
    /// <value>True to keep the current page; otherwise, false.</value>
    public bool Cancel { get; set; }
}
