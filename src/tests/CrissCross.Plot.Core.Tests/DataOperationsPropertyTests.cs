// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the operations on whole grids and lists of numbers.</summary>
public sealed class DataOperationsPropertyTests
{
    /// <summary>The most rows or columns to try.</summary>
    private const int MaximumSide = 7;

    /// <summary>The largest value.</summary>
    private const int MaximumValue = 9;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>Makes grids that may have missing values.</summary>
    private static readonly Gen<RectangularGrid<double>> _grids =
        from rows in Gen.Int[1, MaximumSide]
        from columns in Gen.Int[1, MaximumSide]
        from cells in Gen.Frequency((1, Gen.Const(double.NaN)), (MaximumValue, Gen.Int[-MaximumValue, MaximumValue].Select(static value => (double)value))).Array[rows * columns]
        select CreateGrid(rows, columns, cells);

    /// <summary>Checks missing values survive a change to nulls and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingValues_RoundTripAsNulls()
    {
        var checks = PropertyCheck.Holds(_grids, static grid =>
        {
            var nulls = DataOperations.ReplaceNaNWithNull(grid);
            var restored = DataOperations.ReplaceNullWithNaN(nulls);
            return Matches(grid, (row, column) => Exactly.Same(restored[row, column], grid[row, column])
                && nulls[row, column].HasValue != double.IsNaN(grid[row, column]));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks halving a grid averages each block of four cells, and drops an odd last row or column.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResizeHalf_AveragesBlocks()
    {
        const int Half = 2;
        var checks = PropertyCheck.Holds(_grids, static grid =>
        {
            var half = DataOperations.ResizeHalf(grid);
            return half.GetLength(0) == grid.GetLength(0) / Half && half.GetLength(1) == grid.GetLength(1) / Half
                && Matches(half, (row, column) =>
                {
                    var block = new List<double>();
                    for (var i = 0; i < Half * Half; i++)
                    {
                        block.Add(grid[(row * Half) + (i / Half), (column * Half) + (i % Half)]);
                    }

                    return IsClose(half[row, column], Descriptive.Mean(block));
                });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks multiplying changes every cell in place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Multiply2D_ScalesEveryCell()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_grids, Gen.Int[-MaximumValue, MaximumValue]), static input =>
        {
            var (grid, scale) = input;
            var before = Descriptive.ArrayTranspose(grid);
            DataOperations.Multiply2D(grid, scale);
            return Matches(grid, (row, column) => IsClose(grid[row, column], before[column, row] * scale));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks lists are added item by item, and must be the same length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SumVertically_AddsEachPosition()
    {
        var lists = Gen.Int[1, MaximumSide].SelectMany(static length => Gen.Int[-MaximumValue, MaximumValue].Select(static value => (double)value).Array[length].Array[1, MaximumSide]);
        var checks = PropertyCheck.Holds(lists, static arrays =>
        {
            var sums = DataOperations.SumVertically(arrays);
            for (var i = 0; i < sums.Length; i++)
            {
                var sum = 0D;
                foreach (var array in arrays)
                {
                    sum += array[i];
                }

                if (!IsClose(sums[i], sum))
                {
                    return false;
                }
            }

            return sums.Length == arrays[0].Length;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => DataOperations.SumVertically([])).Throws<InvalidOperationException>();
        await Assert.That(static () => DataOperations.SumVertically([[1], []])).Throws<InvalidDataException>();
    }

    /// <summary>Checks a range holds every real value of a list or grid, and maps its ends to 0 and 1.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Range_FitsTheValues()
    {
        var inputs = _grids.Where(static grid => CountDifferent(grid) > 1);
        var checks = PropertyCheck.Holds(inputs, static grid =>
        {
            var cells = GetCells(grid);
            var range = Range.GetRange(grid);
            foreach (var cell in cells)
            {
                if (!double.IsNaN(cell) && (cell < range.Min || cell > range.Max || !IsClose(range.Clamp(cell), cell)))
                {
                    return false;
                }
            }

            return range == Range.GetRange(cells)
                && cells.Contains(range.Min) && cells.Contains(range.Max)
                && IsClose(range.Normalize(range.Min), 0) && IsClose(range.Normalize(range.Max), 1)
                && IsClose(range.Normalize(range.Max + 1, true), 1) && range.Normalize(range.Max + 1) > 1
                && IsClose(range.Clamp(range.Min - 1), range.Min) && IsClose(range.Clamp(range.Max + 1), range.Max);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks ranges that make no sense are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Range_RefusesBadLimits()
    {
        foreach (var (minimum, maximum) in new[] { (double.NaN, 0), (0, double.NaN), (double.NegativeInfinity, 0), (0, double.PositiveInfinity), (1D, 0D) })
        {
            await Assert.That(() => new Range(minimum, maximum)).Throws<ArgumentException>();
        }

        await Assert.That(static () => new Range(1, 1).Normalize(1)).Throws<ArgumentException>();
        await Assert.That(new Range(0, 1).ToString()).IsEqualTo("Range: [0, 1]");
    }

    /// <summary>Checks a bell curve is highest at the mean, level on both sides, and falls as its formula says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProbabilityDensity_IsABellCurve()
    {
        var inputs = Gen.Select(Gen.Int[-MaximumValue, MaximumValue], Gen.Int[1, MaximumValue], Gen.Int[0, MaximumValue], Gen.Int[1, MaximumValue]);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (mean, deviation, distance, scale) = input;
            var density = new ProbabilityDensity(mean, deviation);
            var values = density.GetYs([mean, mean - distance, mean + distance], scale);
            var expected = scale / Math.Sqrt(Math.Exp((double)(distance * distance) / (deviation * deviation)));
            return IsClose(values[0], scale) && IsClose(values[1], values[^1]) && IsClose(values[1], expected);
        });

        await Assert.That(checks).IsGreaterThan(0);

        var fitted = new ProbabilityDensity([0, 1, 1, 0]);
        await Assert.That(IsClose(fitted.Mean, 1 - fitted.Mean)).IsTrue();
        await Assert.That(IsClose(fitted.StDev, Descriptive.StandardDeviation([0D, 1, 1, 0]))).IsTrue();
    }

    /// <summary>Checks the parts of a divided figure fill it without gaps.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FractionRect_CellsFillTheFigure()
    {
        const float Width = 300;
        const float Height = 200;
        const float PixelTolerance = 0.01F;
        var inputs =
            from columns in Gen.Int[1, MaximumSide]
            from rows in Gen.Int[1, MaximumSide]
            from column in Gen.Int[0, columns - 1]
            from row in Gen.Int[0, rows - 1]
            select (columns, rows, column, row);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (columns, rows, column, row) = input;
            var cell = FractionRect.GridCell(column, row, columns, rows).GetPixelRect(Width, Height);
            var left = FractionRect.Column(column, columns).GetPixelRect(new(0, Width, Height, 0));
            var top = FractionRect.Row(row, rows).GetPixelRect(Width, Height);
            return Math.Abs(cell.Left - (Width * column / columns)) < PixelTolerance && Math.Abs(cell.Right - (Width * (column + 1) / columns)) < PixelTolerance
                && Math.Abs(cell.Top - (Height * row / rows)) < PixelTolerance && Math.Abs(cell.Bottom - (Height * (row + 1) / rows)) < PixelTolerance
                && Math.Abs(left.Left - cell.Left) < PixelTolerance && Math.Abs(left.Height - Height) < PixelTolerance
                && Math.Abs(top.Top - cell.Top) < PixelTolerance && Math.Abs(top.Width - Width) < PixelTolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(FractionRect.Full.GetPixelRect(Width, Height).Width).IsEqualTo(Width);
    }

    /// <summary>Checks parts outside the figure are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FractionRect_RefusesPartsOutsideTheFigure()
    {
        const double Half = 0.5;
        foreach (var (left, top) in new[] { (-Half, 0), (1, 0), (0, -Half), (0D, 1D) })
        {
            await Assert.That(() => new FractionRect(left, top, 0, 0)).Throws<ArgumentOutOfRangeException>();
        }

        await Assert.That(static () => new FractionRect(Half, 0, 1, 1)).Throws<ArgumentException>();
        await Assert.That(static () => new FractionRect(0, Half, 1, 1)).Throws<ArgumentException>();
    }

    /// <summary>Checks a random walk repeats for the same seed, and never jumps further than its speed limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomWalker2D_TakesShortSteps()
    {
        const int Steps = 50;
        var checks = PropertyCheck.Holds(Gen.Int, static seed =>
        {
            Coordinates[] path = [.. new DataGenerators.RandomWalker2D(seed).Next(Steps)];
            Coordinates[] again = [.. new DataGenerators.RandomWalker2D(seed).Next(Steps)];
            var previous = Coordinates.Origin;
            foreach (var point in path)
            {
                if (Math.Abs(point.X - previous.X) > 1 || Math.Abs(point.Y - previous.Y) > 1)
                {
                    return false;
                }

                previous = point;
            }

            return path.AsSpan().SequenceEqual(again);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => new DataGenerators.RandomWalker2D(0).Next(-1)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks repeated names are reported with everything that uses them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DuplicateIdentifier_NamesEveryUser()
    {
        var names = new Testing.DuplicateIdentifier<string>("name");
        names.Add("one", "first");
        names.Add("two", "second");
        await Assert.That(names.ShouldHaveNoDuplicates).ThrowsNothing();

        names.Add("one", "third");
        await Assert.That(names.ShouldHaveNoDuplicates).Throws<InvalidOperationException>().WithMessageContaining("\"one\" is not unique as it is shared by: first, third");
    }

    /// <summary>Checks two numbers are the same, allowing for rounding.</summary>
    /// <param name="first">The first number.</param>
    /// <param name="second">The second number.</param>
    /// <returns>Whether they are.</returns>
    private static bool IsClose(double first, double second) => Exactly.Same(first, second) || Math.Abs(first - second) < Tolerance;

    /// <summary>Makes a grid.</summary>
    /// <param name="rows">The number of rows.</param>
    /// <param name="columns">The number of columns.</param>
    /// <param name="cells">The cells, row by row.</param>
    /// <returns>The grid.</returns>
    private static RectangularGrid<double> CreateGrid(int rows, int columns, double[] cells)
    {
        var grid = new RectangularGrid<double>(rows, columns);
        for (var i = 0; i < cells.Length; i++)
        {
            grid[i / columns, i % columns] = cells[i];
        }

        return grid;
    }

    /// <summary>Gets the cells of a grid, row by row.</summary>
    /// <param name="grid">The grid.</param>
    /// <returns>The cells.</returns>
    private static double[] GetCells(RectangularGrid<double> grid)
    {
        var cells = new List<double>();
        _ = Matches(grid, (row, column) =>
        {
            cells.Add(grid[row, column]);
            return true;
        });
        return [.. cells];
    }

    /// <summary>Counts the different real values of a grid.</summary>
    /// <param name="grid">The grid.</param>
    /// <returns>The number of values.</returns>
    private static int CountDifferent(RectangularGrid<double> grid)
    {
        HashSet<double> values = [.. GetCells(grid)];
        _ = values.Remove(double.NaN);
        return values.Count;
    }

    /// <summary>Checks a rule for every cell of a grid.</summary>
    /// <param name="grid">The grid.</param>
    /// <param name="rule">The rule for a row and column.</param>
    /// <returns>Whether the rule holds for every cell.</returns>
    private static bool Matches(RectangularGrid<double> grid, Func<int, int, bool> rule)
    {
        for (var row = 0; row < grid.GetLength(0); row++)
        {
            for (var column = 0; column < grid.GetLength(1); column++)
            {
                if (!rule(row, column))
                {
                    return false;
                }
            }
        }

        return true;
    }
}
