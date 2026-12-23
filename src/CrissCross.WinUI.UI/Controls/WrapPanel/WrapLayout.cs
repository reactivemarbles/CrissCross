// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Places children in lines, and starts a new line when the next child does not fit.</summary>
internal static class WrapLayout
{
    /// <summary>Allows for rounding when a line is compared with the available space.</summary>
    private const double Tolerance = 0.001D;

    /// <summary>Gets the space that the lines need.</summary>
    /// <param name="sizes">The size of each child.</param>
    /// <param name="extent">The available length of a line.</param>
    /// <param name="vertical">Whether lines run from top to bottom.</param>
    /// <returns>The size of all lines together.</returns>
    internal static Size Measure(ReadOnlySpan<Size> sizes, double extent, bool vertical)
    {
        var length = 0D;
        var thickness = 0D;
        for (var start = 0; start < sizes.Length;)
        {
            var line = MeasureLine(sizes, start, extent, vertical);
            length = Math.Max(length, line.Length);
            thickness += line.Thickness;
            start = line.End;
        }

        return vertical ? new(thickness, length) : new(length, thickness);
    }

    /// <summary>Gets the place of each child.</summary>
    /// <param name="sizes">The size of each child.</param>
    /// <param name="extent">The length of a line.</param>
    /// <param name="vertical">Whether lines run from top to bottom.</param>
    /// <param name="slots">Receives the place of each child. Each child gets the full thickness of its line.</param>
    internal static void Arrange(ReadOnlySpan<Size> sizes, double extent, bool vertical, Span<Rect> slots)
    {
        var offset = 0D;
        for (var start = 0; start < sizes.Length;)
        {
            var line = MeasureLine(sizes, start, extent, vertical);
            var position = 0D;
            for (var index = start; index < line.End; index++)
            {
                var length = vertical ? sizes[index].Height : sizes[index].Width;
                slots[index] = vertical
                    ? new(offset, position, line.Thickness, length)
                    : new(position, offset, length, line.Thickness);
                position += length;
            }

            offset += line.Thickness;
            start = line.End;
        }
    }

    /// <summary>Collects the children of one line. A line always has at least one child.</summary>
    /// <param name="sizes">The size of each child.</param>
    /// <param name="start">The first child of the line.</param>
    /// <param name="extent">The available length of the line.</param>
    /// <param name="vertical">Whether lines run from top to bottom.</param>
    /// <returns>The end of the line, its length and its thickness.</returns>
    private static (int End, double Length, double Thickness) MeasureLine(ReadOnlySpan<Size> sizes, int start, double extent, bool vertical)
    {
        var length = 0D;
        var thickness = 0D;
        var index = start;
        for (; index < sizes.Length; index++)
        {
            var (childLength, childThickness) = vertical
                ? (sizes[index].Height, sizes[index].Width)
                : (sizes[index].Width, sizes[index].Height);
            if (index > start && length + childLength > extent + Tolerance)
            {
                break;
            }

            length += childLength;
            thickness = Math.Max(thickness, childThickness);
        }

        return (index, length, thickness);
    }
}
