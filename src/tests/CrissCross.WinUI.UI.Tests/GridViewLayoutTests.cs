// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the column widths and drop positions of <see cref="GridViewLayout"/>.</summary>
public sealed class GridViewLayoutTests
{
    /// <summary>The column widths used to drop columns.</summary>
    private static readonly double[] _widths = [100D, 50D, 200D];

    /// <summary>A width is limited, and an automatic width fits the content of 50.</summary>
    /// <param name="width">The requested width.</param>
    /// <param name="minimum">The smallest width.</param>
    /// <param name="maximum">The largest width.</param>
    /// <param name="expected">The expected width.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(100D, 20D, double.PositiveInfinity, 100D)]
    [Arguments(double.NaN, 20D, double.PositiveInfinity, 50D)]
    [Arguments(double.NaN, 60D, double.PositiveInfinity, 60D)]
    [Arguments(10D, 20D, 200D, 20D)]
    [Arguments(500D, 20D, 200D, 200D)]
    [Arguments(15D, 20D, 10D, 20D)]
    public async Task ResolveWidth_LimitsTheWidth(double width, double minimum, double maximum, double expected)
    {
        const double contentWidth = 50D;

        await Assert.That(GridViewLayout.ResolveWidth(width, contentWidth, minimum, maximum)).IsEqualTo(expected);
    }

    /// <summary>The pointer passes a column at its middle.</summary>
    /// <param name="offset">The position of the pointer.</param>
    /// <param name="expected">The expected gap.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(-5D, 0)]
    [Arguments(49D, 0)]
    [Arguments(51D, 1)]
    [Arguments(124D, 1)]
    [Arguments(126D, 2)]
    [Arguments(249D, 2)]
    [Arguments(251D, 3)]
    [Arguments(900D, 3)]
    public async Task GetGapIndex_FindsTheNearestGap(double offset, int expected) =>
        await Assert.That(GridViewLayout.GetGapIndex(_widths, offset)).IsEqualTo(expected);

    /// <summary>A list without columns has one gap.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetGapIndex_WithoutColumns_IsZero() =>
        await Assert.That(GridViewLayout.GetGapIndex([], 1D)).IsEqualTo(0);

    /// <summary>A gap starts after all columns before it.</summary>
    /// <param name="gapIndex">The gap.</param>
    /// <param name="expected">The expected distance.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, 0D)]
    [Arguments(2, 150D)]
    [Arguments(3, 350D)]
    public async Task GetGapOffset_AddsTheColumnsBeforeTheGap(int gapIndex, double expected) =>
        await Assert.That(GridViewLayout.GetGapOffset(_widths, gapIndex)).IsEqualTo(expected);

    /// <summary>A column that moves to the right leaves its place first. The gaps beside a column do not move it.</summary>
    /// <param name="sourceIndex">The column.</param>
    /// <param name="gapIndex">The gap.</param>
    /// <param name="expected">The expected order of three columns.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, 2, "bac")]
    [Arguments(0, 3, "bca")]
    [Arguments(2, 0, "cab")]
    [Arguments(1, 1, "abc")]
    [Arguments(1, 2, "abc")]
    public async Task GetTargetIndex_MovesTheColumnToTheGap(int sourceIndex, int gapIndex, string expected)
    {
        List<char> columns = ['a', 'b', 'c'];
        var column = columns[sourceIndex];

        columns.RemoveAt(sourceIndex);
        columns.Insert(GridViewLayout.GetTargetIndex(sourceIndex, gapIndex), column);

        await Assert.That(string.Concat(columns)).IsEqualTo(expected);
    }
}
