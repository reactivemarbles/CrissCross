// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Calculates how equally sized items are wrapped into rows. Rows lie across the scroll direction.</summary>
internal static class WrapMetrics
{
    /// <summary>The number of outer edges that share the space at the start and the end.</summary>
    private const int OuterEdgeCount = 2;

    /// <summary>Gets the number of items that fit into one row.</summary>
    /// <param name="availableWidth">The length of a row, which can be infinite.</param>
    /// <param name="itemWidth">The length of one item along the row.</param>
    /// <param name="itemCount">The number of all items.</param>
    /// <returns>At least one item.</returns>
    internal static int GetItemsPerRow(double availableWidth, double itemWidth, int itemCount)
    {
        if (double.IsInfinity(availableWidth))
        {
            return Math.Max(1, itemCount);
        }

        return itemWidth > 0D ? Math.Max(1, (int)Math.Floor(availableWidth / itemWidth)) : 1;
    }

    /// <summary>Gets the number of rows that hold all items.</summary>
    /// <param name="itemCount">The number of all items.</param>
    /// <param name="itemsPerRow">The number of items in one row.</param>
    /// <returns>The number of rows.</returns>
    internal static int GetRowCount(int itemCount, int itemsPerRow) =>
        itemsPerRow > 0 ? (int)Math.Ceiling((double)itemCount / itemsPerRow) : 0;

    /// <summary>Distributes the unused space of a row.</summary>
    /// <param name="mode">How the space is distributed.</param>
    /// <param name="rowWidth">The length of the row.</param>
    /// <param name="itemWidth">The length of one item along the row.</param>
    /// <param name="itemsPerRow">The number of items in one row.</param>
    /// <returns>The space between two items, and the space before the first item.</returns>
    internal static (double Inner, double Outer) GetSpacing(SpacingMode mode, double rowWidth, double itemWidth, int itemsPerRow)
    {
        if (itemsPerRow <= 0 || double.IsInfinity(rowWidth))
        {
            return default;
        }

        var unused = Math.Max(0D, rowWidth - (itemWidth * itemsPerRow));
        var uniform = unused / (itemsPerRow + 1);
        return mode switch
        {
            SpacingMode.Uniform => (uniform, uniform),
            SpacingMode.BetweenItemsOnly => (unused / Math.Max(itemsPerRow - 1, 1), 0D),
            SpacingMode.StartAndEndOnly => (0D, unused / OuterEdgeCount),
            _ => default,
        };
    }

    /// <summary>Gets the length of an item that fills its share of the row.</summary>
    /// <param name="rowWidth">The length of the row.</param>
    /// <param name="itemWidth">The natural length of one item, used for an endless row.</param>
    /// <param name="itemsPerRow">The number of items in one row.</param>
    /// <param name="maximum">The largest length of an item.</param>
    /// <returns>The length of the item.</returns>
    internal static double GetStretchedWidth(double rowWidth, double itemWidth, int itemsPerRow, double maximum) =>
        itemsPerRow <= 0 || double.IsInfinity(rowWidth) ? itemWidth : Math.Min(rowWidth / itemsPerRow, maximum);

    /// <summary>Gets the items whose rows touch a span along the scroll direction.</summary>
    /// <param name="start">The start of the span.</param>
    /// <param name="end">The end of the span.</param>
    /// <param name="itemHeight">The height of one row.</param>
    /// <param name="itemsPerRow">The number of items in one row.</param>
    /// <param name="itemCount">The number of all items.</param>
    /// <returns>The first and the last item. The range is empty when its end is before its start.</returns>
    internal static ItemRange GetItemRange(double start, double end, double itemHeight, int itemsPerRow, int itemCount)
    {
        if (itemCount <= 0)
        {
            return new(0, -1);
        }

        if (itemHeight <= 0D || itemsPerRow <= 0)
        {
            return new(0, 0);
        }

        var lastRow = GetRowCount(itemCount, itemsPerRow) - 1;
        var firstVisible = (int)Math.Clamp(Math.Floor(start / itemHeight), 0D, lastRow);
        var lastVisible = (int)Math.Clamp(Math.Floor(end / itemHeight), firstVisible, lastRow);
        return new(firstVisible * itemsPerRow, Math.Min(((lastVisible + 1) * itemsPerRow) - 1, itemCount - 1));
    }

    /// <summary>Converts a cache length to the unit of <c>ItemsRepeater</c>, which counts the pages of both sides together.</summary>
    /// <param name="length">The cache on each side of the visible area.</param>
    /// <param name="unit">The unit of the length.</param>
    /// <param name="viewport">The visible length along the scroll direction.</param>
    /// <param name="itemHeight">The height of one row.</param>
    /// <param name="itemsPerRow">The number of items in one row.</param>
    /// <returns>The number of pages on both sides.</returns>
    internal static double GetCachePages(
        double length,
        VirtualizationCacheLengthUnit unit,
        double viewport,
        double itemHeight,
        int itemsPerRow)
    {
        var both = Math.Max(0D, length) * OuterEdgeCount;
        if (unit == VirtualizationCacheLengthUnit.Page)
        {
            return both;
        }

        if (viewport <= 0D)
        {
            return 0D;
        }

        return unit == VirtualizationCacheLengthUnit.Pixel
            ? both / viewport
            : both / Math.Max(1, itemsPerRow) * itemHeight / viewport;
    }

    /// <summary>Limits a scroll offset to the content.</summary>
    /// <param name="offset">The requested offset.</param>
    /// <param name="viewport">The visible length.</param>
    /// <param name="extent">The length of the content.</param>
    /// <returns>An offset between zero and the last position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double CoerceOffset(double offset, double viewport, double extent) =>
        Math.Clamp(offset, 0D, Math.Max(0D, extent - viewport));

    /// <summary>Gets the distance to scroll so that an element becomes visible.</summary>
    /// <param name="position">The start of the element.</param>
    /// <param name="length">The length of the element.</param>
    /// <param name="offset">The current scroll offset.</param>
    /// <param name="viewport">The visible length.</param>
    /// <returns>The distance, or zero when the element is visible.</returns>
    internal static double GetScrollDistance(double position, double length, double offset, double viewport)
    {
        if (position < offset)
        {
            return position - offset;
        }

        var hidden = position + length - (offset + viewport);
        return hidden > 0D ? Math.Min(hidden, position - offset) : 0D;
    }

    /// <summary>Adds a wheel movement and takes out the whole notches.</summary>
    /// <param name="remainder">The movement left over from earlier events. It receives the new rest.</param>
    /// <param name="delta">The new movement.</param>
    /// <param name="notch">The movement of one notch.</param>
    /// <returns>The number of whole notches. It is negative for a movement towards the user.</returns>
    internal static int TakeNotches(ref int remainder, int delta, int notch)
    {
        // A change of direction starts again, so that the first notch back is not lost.
        var total = Math.Sign(delta) == -Math.Sign(remainder) ? delta : remainder + delta;
        remainder = total % notch;
        return total / notch;
    }
}
