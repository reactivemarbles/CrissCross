// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Identifies the item that was clicked in a <see cref="BreadcrumbBar"/>.</summary>
/// <param name="item">The item.</param>
/// <param name="index">The index.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="BreadcrumbBarItemClickedEventArgs"/> class.
/// </remarks>
/// <seealso cref="RoutedEventArgs" />
[DebuggerDisplay("BreadcrumbBarItemClickedEventArgs: {Item}")]
public sealed class BreadcrumbBarItemClickedEventArgs(object item, int index) : RoutedEventArgs
{
    /// <summary>Gets the clicked item. For a data item this is the data, not its container.</summary>
    public object Item { get; } = item;

    /// <summary>Gets the index of the item that was clicked.</summary>
    public int Index { get; } = index;
}
