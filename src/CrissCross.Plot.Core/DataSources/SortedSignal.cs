// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <summary>
/// Searches and draws points whose X values are in ascending order.
/// Each pixel column shows only the range of the points behind it, so a line never needs more than four pixels per column.
/// </summary>
/// <typeparam name="TPoints">The points. A struct, so that reading a point needs no virtual call.</typeparam>
/// <param name="Points">The points.</param>
/// <param name="Shown">The indexes of the points to show.</param>
/// <param name="Scale">The scale of the X and Y values.</param>
/// <param name="Offset">The offset added after scaling.</param>
internal readonly record struct SortedSignal<TPoints>(TPoints Points, IndexRange Shown, Coordinates Scale, Coordinates Offset) : ISortedSignal
    where TPoints : struct, ISortedPoints
{
    /// <summary>The most pixels that one line needs: enter, two extremes and exit.</summary>
    private const int PixelsPerLine = 4;

    /// <summary>The points outside the plot, one on each side.</summary>
    private const int OutsidePoints = 2;

    /// <summary>The fewest points that can have an extreme between the first and the last.</summary>
    private const int MinimumPointsWithExtremes = 3;

    /// <summary>The part of a pixel by which rows overlap, which hides gaps between them.</summary>
    private const double RowOverlap = 0.01;

    /// <inheritdoc/>
    public Pixel[] GetPixels(PixelRect dataRect, IAxes axes, ConnectStyle connectStyle, bool rotated)
    {
        if (Points.Count == 0)
        {
            return [];
        }

        var range = GetRange(axes, rotated);
        var visible = GetVisibleIndexes(range);
        ThrowIfDescending(visible);

        var (before, after) = range.Span < 0 ? (visible.Max + 1, visible.Min - 1) : (visible.Min - 1, visible.Max + 1);
        var lines = visible.IsValid ? (int)Math.Ceiling(GetLength(dataRect, rotated)) : 0;
        var buffer = ArrayPool<Pixel>.Shared.Rent((lines * PixelsPerLine) + OutsidePoints);
        var hasBefore = TryAddOutside(buffer, before, axes, rotated);
        var count = hasBefore ? 1 : 0;
        for (var line = 0; line < lines; line++)
        {
            count += AddLine(buffer.AsSpan(count), line, visible, dataRect, axes, rotated);
        }

        var hasAfter = TryAddOutside(buffer.AsSpan(count), after, axes, rotated);
        var pixels = buffer.AsSpan(0, hasAfter ? count + 1 : count).ToArray();
        ArrayPool<Pixel>.Shared.Return(buffer);
        SignalInterpolation.InterpolateOutside(dataRect, pixels, connectStyle, rotated, hasBefore, hasAfter);
        return pixels;
    }

    /// <inheritdoc/>
    public int AddLine(Span<Pixel> pixels, int line, IndexRange visible, PixelRect dataRect, IAxes axes, bool rotated)
    {
        var range = GetRange(axes, rotated);
        var unitsPerLine = range.Span / GetLength(dataRect, rotated);
        var start = range.Min + (unitsPerLine * line);

        // Worked out like the start of the next line, so rounding cannot lose a point between the two.
        var end = range.Min + (unitsPerLine * (line + 1)) + (rotated ? unitsPerLine * RowOverlap : 0);
        var from = FindPosition(start, visible);
        var to = FindPosition(end, visible);
        if (from == to)
        {
            return 0;
        }

        // On a reversed axis the line starts at the higher index.
        var (first, last) = from < to ? (from, to - 1) : (from - 1, to);
        var position = rotated ? dataRect.Bottom - line : dataRect.Left + line;
        var firstY = GetY(first);
        pixels[0] = ToPixel(position, firstY, axes, rotated);
        if (first == last)
        {
            return 1;
        }

        var lastY = GetY(last);
        var exit = ToPixel(position, lastY, axes, rotated);
        var pointCount = Math.Abs(to - from);
        if (pointCount < MinimumPointsWithExtremes)
        {
            pixels[1] = exit;
            return pointCount;
        }

        // Drawing the extreme nearer the first point first avoids an extra stroke.
        var extremes = GetRangeY(first, last);
        var lowest = ToPixel(position, extremes.Min, axes, rotated);
        var highest = ToPixel(position, extremes.Max, axes, rotated);
        (pixels[1], pixels[PixelsPerLine - OutsidePoints]) = firstY > lastY ? (highest, lowest) : (lowest, highest);
        pixels[PixelsPerLine - 1] = exit;
        return PixelsPerLine;
    }

    /// <inheritdoc/>
    public CoordinateRange GetRangeY(int first, int last)
    {
        var lowest = Points.GetY(first);
        var highest = lowest;
        var end = Math.Max(first, last);
        for (var index = Math.Min(first, last); index <= end; index++)
        {
            var value = Points.GetY(index);
            lowest = Math.Min(lowest, value);
            highest = Math.Max(highest, value);
        }

        return new((lowest * Scale.Y) + Offset.Y, (highest * Scale.Y) + Offset.Y);
    }

    /// <inheritdoc/>
    public AxisLimits GetLimits() => Points.Count == 0
        ? AxisLimits.NoLimits
        : new(new CoordinateRange(GetX(Shown.Min), GetX(Shown.Max)), GetRangeY(Shown.Min, Shown.Max));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int FindIndex(double x, IndexRange indexes) => Math.Min(FindPosition(x, indexes), indexes.Max);

    /// <summary>Gets the axis that X values run along.</summary>
    /// <param name="axes">The axes.</param>
    /// <param name="rotated">Whether X values run up the vertical axis.</param>
    /// <returns>The range the axis shows.</returns>
    private static CoordinateRangeMutable GetRange(IAxes axes, bool rotated) => rotated ? axes.YAxis.Range : axes.XAxis.Range;

    /// <summary>Gets the length of the plot along the X values.</summary>
    /// <param name="dataRect">The area to draw in.</param>
    /// <param name="rotated">Whether X values run up the vertical axis.</param>
    /// <returns>The length, in pixels.</returns>
    private static float GetLength(PixelRect dataRect, bool rotated) => rotated ? dataRect.Height : dataRect.Width;

    /// <summary>Combines a position along the signal with a Y value.</summary>
    /// <param name="position">The column or row.</param>
    /// <param name="y">The Y value.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="rotated">Whether X values run up the vertical axis.</param>
    /// <returns>The pixel.</returns>
    private static Pixel ToPixel(float position, double y, IAxes axes, bool rotated) =>
        rotated ? new(axes.GetPixelX(y), position) : new(position, axes.GetPixelY(y));

    /// <summary>Finds where an X value belongs among the points.</summary>
    /// <param name="x">The X value.</param>
    /// <param name="indexes">The indexes to search.</param>
    /// <returns>The index of a point with that value, or of the next larger one, which can be one past the last index.</returns>
    private int FindPosition(double x, IndexRange indexes)
    {
        var value = (x - Offset.X) / Scale.X;
        var (low, high) = indexes;
        while (low <= high)
        {
            var middle = low + ((high - low) >> 1);
            var order = Points.GetX(middle).CompareTo(value);
            if (order == 0)
            {
                return middle;
            }

            if (order < 0)
            {
                low = middle + 1;
            }
            else
            {
                high = middle - 1;
            }
        }

        return low;
    }

    /// <summary>Gets the indexes of the points inside the plot. A single point always counts as inside.</summary>
    /// <param name="range">The range the axis shows, which may be reversed.</param>
    /// <returns>The indexes, which are not valid when no point is inside.</returns>
    private IndexRange GetVisibleIndexes(CoordinateRangeMutable range) => Points.Count == 1
        ? Shown
        : new(FindPosition(Math.Min(range.Min, range.Max), Shown), FindPosition(Math.Max(range.Min, range.Max), Shown) - 1);

    /// <summary>Checks the ends of the visible points are in order.</summary>
    /// <param name="visible">The visible indexes.</param>
    /// <exception cref="InvalidDataException">The first X value is larger than the last.</exception>
    private void ThrowIfDescending(IndexRange visible)
    {
        if (!visible.IsValid || Points.GetX(visible.Min) <= Points.GetX(visible.Max))
        {
            return;
        }

        throw new InvalidDataException("Xs must contain only ascending values. "
            + $"The value at index {visible.Min} ({Points.GetX(visible.Min)}) is greater than the value at index {visible.Max} ({Points.GetX(visible.Max)})");
    }

    /// <summary>Adds a point beyond the edge of the plot, unless it does not exist or is hidden.</summary>
    /// <param name="pixels">Receives the pixel.</param>
    /// <param name="index">The index of the point.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="rotated">Whether X values run up the vertical axis.</param>
    /// <returns>Whether the point was added.</returns>
    private bool TryAddOutside(Span<Pixel> pixels, int index, IAxes axes, bool rotated)
    {
        if (index < Shown.Min || index > Shown.Max)
        {
            return false;
        }

        var position = rotated ? axes.GetPixelY(GetX(index)) : axes.GetPixelX(GetX(index));
        pixels[0] = ToPixel(position, GetY(index), axes, rotated);
        return true;
    }

    /// <summary>Gets an X value with its scale and offset.</summary>
    /// <param name="index">The index.</param>
    /// <returns>The value.</returns>
    private double GetX(int index) => (Points.GetX(index) * Scale.X) + Offset.X;

    /// <summary>Gets a Y value with its scale and offset.</summary>
    /// <param name="index">The index.</param>
    /// <returns>The value.</returns>
    private double GetY(int index) => (Points.GetY(index) * Scale.Y) + Offset.Y;
}
