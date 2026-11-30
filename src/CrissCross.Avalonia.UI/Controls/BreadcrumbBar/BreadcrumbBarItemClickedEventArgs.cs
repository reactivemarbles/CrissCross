// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Holds the data for the <see cref="BreadcrumbBar.ItemClicked"/> event.</summary>
[System.Diagnostics.DebuggerDisplay("BreadcrumbBarItemClickedEventArgs: {Item}")]
public sealed class BreadcrumbBarItemClickedEventArgs : RoutedEventArgs
{
    /// <summary>Initializes a new instance of the <see cref="BreadcrumbBarItemClickedEventArgs"/> class.</summary>
    /// <param name="routedEvent">The routed event that this data belongs to. A routed event can travel through the control tree.</param>
    /// <param name="source">The object that raises the event.</param>
    /// <param name="item">The item that was clicked.</param>
    /// <param name="index">The position of the clicked item, starting at zero.</param>
    public BreadcrumbBarItemClickedEventArgs(RoutedEvent routedEvent, object source, object item, int index)
        : base(routedEvent, source)
    {
        Item = item;
        Index = index;
    }

    /// <summary>Gets the Content property value of the BreadcrumbBarItem that is clicked.</summary>
    public object Item { get; }

    /// <summary>Gets the position of the item that was clicked, starting at zero.</summary>
    public int Index { get; }
}
