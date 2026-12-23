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

/// <summary>Checks how <see cref="WrapMetrics"/> wraps items into rows and scrolls them.</summary>
public sealed class WrapMetricsTests
{
    /// <summary>The distance allowed for rounding.</summary>
    private const double Tolerance = 1E-9;

    /// <summary>A row holds as many whole items as fit, and at least one.</summary>
    /// <param name="availableWidth">The length of the row.</param>
    /// <param name="itemWidth">The length of an item.</param>
    /// <param name="itemCount">The number of items.</param>
    /// <param name="expected">The expected number of items in the row.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(350D, 100D, 9, 3)]
    [Arguments(300D, 100D, 9, 3)]
    [Arguments(299D, 100D, 9, 2)]
    [Arguments(50D, 100D, 9, 1)]
    [Arguments(300D, 0D, 9, 1)]
    [Arguments(double.PositiveInfinity, 100D, 9, 9)]
    [Arguments(double.PositiveInfinity, 100D, 0, 1)]
    public async Task GetItemsPerRow_CountsWholeItems(double availableWidth, double itemWidth, int itemCount, int expected) =>
        await Assert.That(WrapMetrics.GetItemsPerRow(availableWidth, itemWidth, itemCount)).IsEqualTo(expected);

    /// <summary>The last row counts even when it is not full.</summary>
    /// <param name="itemCount">The number of items.</param>
    /// <param name="itemsPerRow">The number of items in a row.</param>
    /// <param name="expected">The expected number of rows.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(10, 3, 4)]
    [Arguments(9, 3, 3)]
    [Arguments(0, 3, 0)]
    [Arguments(5, 0, 0)]
    public async Task GetRowCount_IncludesAPartialRow(int itemCount, int itemsPerRow, int expected) =>
        await Assert.That(WrapMetrics.GetRowCount(itemCount, itemsPerRow)).IsEqualTo(expected);

    /// <summary>The spacing mode decides where the unused space of a row goes.</summary>
    /// <param name="mode">The spacing mode.</param>
    /// <param name="rowWidth">The length of the row.</param>
    /// <param name="itemsPerRow">The number of items in the row, each 100 long.</param>
    /// <param name="inner">The expected space between items.</param>
    /// <param name="outer">The expected space before the first item.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(SpacingMode.None, 340D, 3, 0D, 0D)]
    [Arguments(SpacingMode.Uniform, 340D, 3, 10D, 10D)]
    [Arguments(SpacingMode.BetweenItemsOnly, 340D, 3, 20D, 0D)]
    [Arguments(SpacingMode.BetweenItemsOnly, 140D, 1, 40D, 0D)]
    [Arguments(SpacingMode.StartAndEndOnly, 340D, 3, 0D, 20D)]
    [Arguments(SpacingMode.Uniform, 80D, 1, 0D, 0D)]
    [Arguments(SpacingMode.Uniform, 340D, 0, 0D, 0D)]
    [Arguments(SpacingMode.Uniform, double.PositiveInfinity, 3, 0D, 0D)]
    public async Task GetSpacing_SharesTheUnusedSpace(SpacingMode mode, double rowWidth, int itemsPerRow, double inner, double outer)
    {
        const double itemWidth = 100D;

        await Assert.That(WrapMetrics.GetSpacing(mode, rowWidth, itemWidth, itemsPerRow)).IsEqualTo((inner, outer));
    }

    /// <summary>Stretched items share the row, up to their largest length.</summary>
    /// <param name="rowWidth">The length of the row.</param>
    /// <param name="itemsPerRow">The number of items in the row, each 100 long.</param>
    /// <param name="maximum">The largest length of an item.</param>
    /// <param name="expected">The expected length.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(330D, 3, double.PositiveInfinity, 110D)]
    [Arguments(330D, 3, 105D, 105D)]
    [Arguments(double.PositiveInfinity, 3, 105D, 100D)]
    [Arguments(330D, 0, 105D, 100D)]
    public async Task GetStretchedWidth_FillsTheRow(double rowWidth, int itemsPerRow, double maximum, double expected)
    {
        const double itemWidth = 100D;

        await Assert.That(WrapMetrics.GetStretchedWidth(rowWidth, itemWidth, itemsPerRow, maximum)).IsEqualTo(expected);
    }

    /// <summary>A span selects all items in the rows that it touches.</summary>
    /// <param name="start">The start of the span.</param>
    /// <param name="end">The end of the span.</param>
    /// <param name="itemHeight">The height of a row.</param>
    /// <param name="itemsPerRow">The number of items in a row.</param>
    /// <param name="itemCount">The number of items.</param>
    /// <param name="first">The expected first item.</param>
    /// <param name="last">The expected last item.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 110D, 50D, 3, 20, 0, 8)]
    [Arguments(60D, 120D, 50D, 3, 20, 3, 8)]
    [Arguments(300D, 400D, 50D, 3, 20, 18, 19)]
    [Arguments(1000D, 1100D, 50D, 3, 20, 18, 19)]
    [Arguments(-50D, 10D, 50D, 3, 20, 0, 2)]
    [Arguments(0D, 100D, 50D, 3, 0, 0, -1)]
    [Arguments(0D, 100D, 0D, 3, 20, 0, 0)]
    [Arguments(0D, 100D, 50D, 0, 20, 0, 0)]
    public async Task GetItemRange_CoversTheTouchedRows(
        double start,
        double end,
        double itemHeight,
        int itemsPerRow,
        int itemCount,
        int first,
        int last) =>
        await Assert.That(WrapMetrics.GetItemRange(start, end, itemHeight, itemsPerRow, itemCount)).IsEqualTo(new(first, last));

    /// <summary>The cache of both sides is counted in visible pages, whatever its unit is.</summary>
    /// <param name="length">The cache on each side.</param>
    /// <param name="unit">The unit of the length.</param>
    /// <param name="viewport">The visible length, with rows of three items that are 50 high.</param>
    /// <param name="expected">The expected number of pages.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1D, VirtualizationCacheLengthUnit.Page, 400D, 2D)]
    [Arguments(1D, VirtualizationCacheLengthUnit.Page, 0D, 2D)]
    [Arguments(100D, VirtualizationCacheLengthUnit.Pixel, 400D, 0.5D)]
    [Arguments(12D, VirtualizationCacheLengthUnit.Item, 400D, 1D)]
    [Arguments(12D, VirtualizationCacheLengthUnit.Item, 0D, 0D)]
    [Arguments(-1D, VirtualizationCacheLengthUnit.Page, 400D, 0D)]
    public async Task GetCachePages_CountsBothSides(double length, VirtualizationCacheLengthUnit unit, double viewport, double expected)
    {
        const double itemHeight = 50D;
        const int itemsPerRow = 3;

        await Assert.That(WrapMetrics.GetCachePages(length, unit, viewport, itemHeight, itemsPerRow)).IsEqualTo(expected).Within(Tolerance);
    }

    /// <summary>A scroll offset stays between the start and the last position.</summary>
    /// <param name="offset">The requested offset.</param>
    /// <param name="viewport">The visible length.</param>
    /// <param name="extent">The length of the content.</param>
    /// <param name="expected">The expected offset.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(-5D, 100D, 500D, 0D)]
    [Arguments(200D, 100D, 500D, 200D)]
    [Arguments(450D, 100D, 500D, 400D)]
    [Arguments(50D, 100D, 80D, 0D)]
    public async Task CoerceOffset_StaysInTheContent(double offset, double viewport, double extent, double expected) =>
        await Assert.That(WrapMetrics.CoerceOffset(offset, viewport, extent)).IsEqualTo(expected);

    /// <summary>The view, from 100 to 300, moves only as far as an element needs. The start of a large element stays visible.</summary>
    /// <param name="position">The start of the element.</param>
    /// <param name="length">The length of the element.</param>
    /// <param name="expected">The expected distance.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(50D, 20D, -50D)]
    [Arguments(150D, 20D, 0D)]
    [Arguments(100D, 200D, 0D)]
    [Arguments(290D, 30D, 20D)]
    [Arguments(150D, 500D, 50D)]
    public async Task GetScrollDistance_BringsTheElementIntoView(double position, double length, double expected)
    {
        const double offset = 100D;
        const double viewport = 200D;

        await Assert.That(WrapMetrics.GetScrollDistance(position, length, offset, viewport)).IsEqualTo(expected);
    }

    /// <summary>Small wheel movements add up to notches of 120, and a change of direction starts again.</summary>
    /// <param name="remainder">The movement left over from earlier events.</param>
    /// <param name="delta">The new movement.</param>
    /// <param name="notches">The expected number of notches.</param>
    /// <param name="rest">The expected new rest.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, 120, 1, 0)]
    [Arguments(0, 60, 0, 60)]
    [Arguments(60, 60, 1, 0)]
    [Arguments(60, 0, 0, 60)]
    [Arguments(60, -120, -1, 0)]
    [Arguments(-30, -100, -1, -10)]
    [Arguments(0, 300, 2, 60)]
    public async Task TakeNotches_KeepsTheRest(int remainder, int delta, int notches, int rest)
    {
        const int notch = 120;
        var left = remainder;

        var taken = WrapMetrics.TakeNotches(ref left, delta, notch);

        await Assert.That(taken).IsEqualTo(notches);
        await Assert.That(left).IsEqualTo(rest);
    }
}
