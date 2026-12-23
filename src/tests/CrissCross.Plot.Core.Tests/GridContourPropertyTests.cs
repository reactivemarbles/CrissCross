// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks contours over a grid draw every piece of every line once.</summary>
public sealed class GridContourPropertyTests
{
    /// <summary>The number of decimal places that positions are compared with.</summary>
    private const int Decimals = 9;

    /// <summary>The number of corners of a cell.</summary>
    private const int Corners = 4;

    /// <summary>The number of ends of a piece of a line.</summary>
    private const int Ends = 2;

    /// <summary>Makes a grid of whole heights and a level. Few heights are used, so that ridges cross and levels meet corners often.</summary>
    private static readonly Gen<(int Width, int[] Heights, double Level)> Grids =
        from width in Gen.Int[2, 7]
        from height in Gen.Int[2, 7]
        from heights in Gen.Int[0, 4].Array[width * height]
        from level in Gen.Int[0, 8]
        select (width, heights, level / 2D);

    /// <summary>Checks the pieces match those worked out from each cell alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Contours_DrawEveryPieceOnce() =>
        await Assert.That(static () => Gen.Select(Grids, Gen.Bool).Sample(static (input, isOrdered) =>
        {
            var expected = GetExpectedPieces(input.Width, input.Heights, input.Level);
            List<string> actual = [];
            foreach (var contour in GetContours(input, isOrdered))
            {
                var points = contour.Path.Points;
                for (var i = 1; i < points.Length; i++)
                {
                    actual.Add(Describe(points[i - 1], points[i]));
                }
            }

            expected.Sort(StringComparer.Ordinal);
            actual.Sort(StringComparer.Ordinal);
            return expected.SequenceEqual(actual, StringComparer.Ordinal);
        })).ThrowsNothing();

    /// <summary>Checks lines are whole: each one is a loop, or runs between the sides of the grid.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Contours_AreNotCutShort() =>
        await Assert.That(static () => Grids.Sample(static input =>
        {
            var rows = input.Heights.Length / input.Width;
            foreach (var contour in GetContours(input, isOrdered: true))
            {
                var points = contour.Path.Points;
                var (first, last) = (points[0], points[^1]);
                var isLoop = first == last;
                if (!isLoop && (!IsOnSide(first) || !IsOnSide(last) || first.X > last.X))
                {
                    return false;
                }

                if (isLoop && Array.Exists(points, point => point.Y > first.Y))
                {
                    return false;
                }
            }

            return true;

            bool IsOnSide(Coordinates point) => point.X <= 0 || point.Y <= 0 || point.X >= input.Width - 1 || point.Y >= rows - 1;
        })).ThrowsNothing();

    /// <summary>Checks the scale of the grid does not change the lines.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmallGrids_KeepOpenLinesInOrder()
    {
        const double Scale = 1e-12;
        var grid = new RectangularGrid<Coordinates3d>(Ends, Ends);
        grid[0, 0] = new(0, 0, 1);
        grid[0, 1] = new(-Scale, 0, 0);
        grid[1, 0] = new(0, Scale, 1);
        grid[1, 1] = new(-Scale, Scale, 1);
        var points = Triangulation.RectangularGrid.GetContourLines(grid, [1D / Ends])[0].Path.Points;

        await Assert.That(points.Length).IsEqualTo(Ends);
        await Assert.That(points[0].X).IsLessThan(points[1].X);
    }

    /// <summary>Draws the contours of a grid.</summary>
    /// <param name="input">The grid and level.</param>
    /// <param name="isOrdered">Whether the points of each contour are put in order.</param>
    /// <returns>The contours.</returns>
    private static List<ContourLine> GetContours((int Width, int[] Heights, double Level) input, bool isOrdered)
    {
        var grid = new RectangularGrid<Coordinates3d>(input.Heights.Length / input.Width, input.Width);
        for (var i = 0; i < input.Heights.Length; i++)
        {
            var (row, column) = Math.DivRem(i, input.Width);
            grid[row, column] = new(column, row, input.Heights[i]);
        }

        return Triangulation.RectangularGrid.GetContourLines(grid, [input.Level], isOrdered);
    }

    /// <summary>Works out the pieces of the contours from each cell alone.</summary>
    /// <param name="width">The width of the grid.</param>
    /// <param name="heights">The heights.</param>
    /// <param name="level">The level.</param>
    /// <returns>A description of each piece.</returns>
    private static List<string> GetExpectedPieces(int width, int[] heights, double level)
    {
        List<string> pieces = [];
        for (var i = 0; i < heights.Length - width; i++)
        {
            if (i % width < width - 1)
            {
                AddCellPieces(pieces, width, heights, level, i);
            }
        }

        return pieces;
    }

    /// <summary>Adds the pieces of the contours in one cell.</summary>
    /// <param name="pieces">The descriptions to add to.</param>
    /// <param name="width">The width of the grid.</param>
    /// <param name="heights">The heights.</param>
    /// <param name="level">The level.</param>
    /// <param name="cell">The index of the cell's first corner.</param>
    private static void AddCellPieces(List<string> pieces, int width, int[] heights, double level, int cell)
    {
        // The corners run around the cell, so each one is next to the one before it.
        int[] corners = [cell, cell + 1, cell + width + 1, cell + width];
        var crossings = new Coordinates?[Corners];
        List<Coordinates> found = [];
        double total = 0;
        for (var corner = 0; corner < Corners; corner++)
        {
            total += heights[corners[corner]];
            crossings[corner] = GetCrossing(width, heights, level, corners[corner], corners[(corner + 1) % Corners]);
            if (crossings[corner] is { } crossing)
            {
                found.Add(crossing);
            }
        }

        if (found.Count is Ends)
        {
            pieces.Add(Describe(found[0], found[1]));
        }

        if (found.Count is not Corners)
        {
            return;
        }

        // Two ridges meet. The middle joins one pair of corners, and each of the others is cut off alone.
        var isMiddleAbove = total / Corners > level;
        for (var corner = 0; corner < Corners; corner++)
        {
            if (heights[corners[corner]] > level != isMiddleAbove)
            {
                pieces.Add(Describe(crossings[(corner + Corners - 1) % Corners]!.Value, crossings[corner]!.Value));
            }
        }
    }

    /// <summary>Works out where the level crosses one side of a cell.</summary>
    /// <param name="width">The width of the grid.</param>
    /// <param name="heights">The heights.</param>
    /// <param name="level">The level.</param>
    /// <param name="from">The index of one corner.</param>
    /// <param name="to">The index of the other corner.</param>
    /// <returns>The position, or <see langword="null"/> when the level does not cross the side.</returns>
    private static Coordinates? GetCrossing(int width, int[] heights, double level, int from, int to)
    {
        if (heights[from] > level == heights[to] > level)
        {
            return null;
        }

        var share = (level - heights[from]) / (heights[to] - heights[from]);
        var (startRow, startColumn) = Math.DivRem(from, width);
        var (endRow, endColumn) = Math.DivRem(to, width);
        return new(startColumn + ((endColumn - startColumn) * share), startRow + ((endRow - startRow) * share));
    }

    /// <summary>Describes a piece of a line, whichever way it runs.</summary>
    /// <param name="first">One end.</param>
    /// <param name="second">The other end.</param>
    /// <returns>The description.</returns>
    private static string Describe(Coordinates first, Coordinates second)
    {
        var start = Round(first);
        var end = Round(second);
        return string.CompareOrdinal(start, end) < 0 ? $"{start} to {end}" : $"{end} to {start}";

        static string Round(Coordinates point) => string.Create(CultureInfo.InvariantCulture, $"{Math.Round(point.X, Decimals) + 0D} {Math.Round(point.Y, Decimals) + 0D}");
    }
}
