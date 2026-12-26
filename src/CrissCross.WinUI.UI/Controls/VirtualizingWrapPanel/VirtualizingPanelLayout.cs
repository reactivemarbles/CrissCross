// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Passes the layout passes of an items repeater to its panel.</summary>
/// <param name="measure">Measures the items.</param>
/// <param name="arrange">Places the items.</param>
/// <param name="itemsChanged">Receives the added and removed items.</param>
[DebuggerDisplay("{GetType().Name,nq}")]
internal sealed partial class VirtualizingPanelLayout(
    Func<VirtualizingLayoutContext, Size, Size> measure,
    Func<VirtualizingLayoutContext, Size, Size> arrange,
    Action<NotifyCollectionChangedEventArgs> itemsChanged) : VirtualizingLayout
{
    /// <summary>Requests a new measure pass.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Invalidate() => InvalidateMeasure();

    /// <summary>Lets the panel realize and measure the items near the visible area.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <param name="availableSize">The space for the panel.</param>
    /// <returns>The size of all items together.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected override Size MeasureOverride(VirtualizingLayoutContext context, Size availableSize) =>
        measure(context, availableSize);

    /// <summary>Lets the panel place the realized items.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <param name="finalSize">The space of the panel.</param>
    /// <returns>The used size.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected override Size ArrangeOverride(VirtualizingLayoutContext context, Size finalSize) =>
        arrange(context, finalSize);

    /// <summary>Tells the panel that its items changed.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <param name="source">The source of the change.</param>
    /// <param name="args">The added and removed items.</param>
    protected override void OnItemsChangedCore(VirtualizingLayoutContext context, object source, NotifyCollectionChangedEventArgs args)
    {
        itemsChanged(args);
        base.OnItemsChangedCore(context, source, args);
    }
}
