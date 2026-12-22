// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the grid overloads of <see cref="Descriptive"/> against the list overloads.</summary>
public sealed class DescriptiveGridPropertyTests
{
    /// <summary>The most rows or columns to try.</summary>
    private const int MaximumSide = 6;

    /// <summary>The largest cell value.</summary>
    private const int MaximumValue = 9;

    /// <summary>How many times more often a cell holds a number than NaN.</summary>
    private const int NumberWeight = 2;

    /// <summary>Checks each statistic of a chosen row or column equals that of the same values in a list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RowOrColumn_MatchesTheSameValuesInAList()
    {
        var cell = Gen.Frequency((1, Gen.Const(double.NaN)), (NumberWeight, Gen.Int[-MaximumValue, MaximumValue].Select(static value => (double)value)));
        var inputs =
            from rows in Gen.Int[1, MaximumSide]
            from columns in Gen.Int[1, MaximumSide]
            from cells in cell.Array[rows * columns]
            from row in Gen.Int[0, rows - 1]
            from column in Gen.Int[0, columns - 1]
            select (rows, columns, cells, row, column);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var grid = new RectangularGrid<double>(input.rows, input.columns);
            var rowValues = new double[input.columns];
            var columnValues = new double[input.rows];
            for (var index = 0; index < input.cells.Length; index++)
            {
                var (row, column) = Math.DivRem(index, input.columns);
                grid[row, column] = input.cells[index];
                if (row == input.row)
                {
                    rowValues[column] = input.cells[index];
                }

                if (column == input.column)
                {
                    columnValues[row] = input.cells[index];
                }
            }

            return Matches(grid, (uint)input.row, null, rowValues) && Matches(grid, 0, (uint)input.column, columnValues);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Compares every statistic of part of a grid with that of a list.</summary>
    /// <param name="grid">The grid.</param>
    /// <param name="row">The row.</param>
    /// <param name="column">The column, or <see langword="null"/> to use the row.</param>
    /// <param name="expected">The values the row or column holds.</param>
    /// <returns>Whether every statistic matches.</returns>
    private static bool Matches(RectangularGrid<double> grid, uint row, uint? column, double[] expected) =>
        Descriptive.ArrayToVector(grid, row, column).SequenceEqual(expected)
        && Exactly.Same(Descriptive.NanMean(grid, row, column), Descriptive.NanMean(expected))
        && Exactly.Same(Descriptive.NanVariance(grid, row, column), Descriptive.NanVariance(expected))
        && Exactly.Same(Descriptive.NanVarianceP(grid, row, column), Descriptive.NanVarianceP(expected))
        && Exactly.Same(Descriptive.NanStandardDeviation(grid, row, column), Descriptive.NanStandardDeviation(expected))
        && Exactly.Same(Descriptive.NanStandardDeviationP(grid, row, column), Descriptive.NanStandardDeviationP(expected))
        && Exactly.Same(Descriptive.NanStandardError(grid, row, column), Descriptive.NanStandardError(expected));
}
