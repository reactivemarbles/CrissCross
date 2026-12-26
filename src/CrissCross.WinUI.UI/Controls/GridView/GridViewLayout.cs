// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Computes column widths and positions for the column view.</summary>
internal static class GridViewLayout
{
    /// <summary>The part of a column that the pointer must pass to reach the next gap.</summary>
    private const double Half = 0.5D;

    /// <summary>Works out the width that a column uses.</summary>
    /// <param name="width">The requested width. <c>NaN</c> fits the column to its content.</param>
    /// <param name="contentWidth">The width that the widest measured cell needs.</param>
    /// <param name="minWidth">The smallest allowed width. It wins over a smaller maximum.</param>
    /// <param name="maxWidth">The largest allowed width.</param>
    /// <returns>The width to use for the header and all cells.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double ResolveWidth(double width, double contentWidth, double minWidth, double maxWidth) =>
        Math.Max(minWidth, Math.Min(maxWidth, double.IsFinite(width) ? width : contentWidth));

    /// <summary>Finds the position that a dragged column takes when it is dropped.</summary>
    /// <param name="widths">The column widths in display order.</param>
    /// <param name="offset">The horizontal position of the pointer, measured from the first column.</param>
    /// <returns>The gap nearest to the pointer, from zero to the number of columns.</returns>
    internal static int GetGapIndex(ReadOnlySpan<double> widths, double offset)
    {
        var left = 0D;
        for (var i = 0; i < widths.Length; i++)
        {
            if (offset < left + (widths[i] * Half))
            {
                return i;
            }

            left += widths[i];
        }

        return widths.Length;
    }

    /// <summary>Converts a gap between columns to the index after the dragged column left its place.</summary>
    /// <param name="sourceIndex">The current index of the dragged column.</param>
    /// <param name="gapIndex">The gap where the column is dropped.</param>
    /// <returns>The new index of the dragged column.</returns>
    internal static int GetTargetIndex(int sourceIndex, int gapIndex) =>
        gapIndex > sourceIndex ? gapIndex - 1 : gapIndex;

    /// <summary>Gets the left edge of a gap between columns.</summary>
    /// <param name="widths">The column widths in display order.</param>
    /// <param name="gapIndex">The gap index, from zero to the number of columns.</param>
    /// <returns>The distance from the first column.</returns>
    internal static double GetGapOffset(ReadOnlySpan<double> widths, int gapIndex)
    {
        var left = 0D;
        for (var i = 0; i < gapIndex; i++)
        {
            left += widths[i];
        }

        return left;
    }
}
