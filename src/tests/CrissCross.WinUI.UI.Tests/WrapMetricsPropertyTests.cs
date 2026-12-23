// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="WrapMetrics"/> over generated layouts.</summary>
public sealed class WrapMetricsPropertyTests
{
    /// <summary>The largest length of a row or a span.</summary>
    private const int MaximumLength = 2_000;

    /// <summary>The largest size of an item.</summary>
    private const int MaximumItemSize = 300;

    /// <summary>The largest number of items.</summary>
    private const int MaximumCount = 500;

    /// <summary>The largest number of items in a row.</summary>
    private const int MaximumPerRow = 12;

    /// <summary>The distance allowed for rounding.</summary>
    private const double Tolerance = 1E-6;

    /// <summary>The items and all spaces between and around them fill the row exactly.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetSpacing_FillsTheRow()
    {
        var modes = Gen.OneOf(SpacingMode.Uniform, SpacingMode.StartAndEndOnly);
        var inputs = Gen.Select(modes, Gen.Int[1, MaximumLength], Gen.Int[1, MaximumItemSize]);

        await Assert.That(() => inputs.Sample(
            static (mode, rowWidth, itemWidth) =>
            {
                var count = WrapMetrics.GetItemsPerRow(rowWidth, itemWidth, MaximumCount);
                var (inner, outer) = WrapMetrics.GetSpacing(mode, rowWidth, itemWidth, count);
                var used = (count * itemWidth) + ((count - 1) * inner) + outer + outer;
                return inner >= 0D && outer >= 0D && Math.Abs(used - Math.Max(rowWidth, itemWidth)) < Tolerance;
            },
            threads: 1)).ThrowsNothing();
    }

    /// <summary>An item is in the range exactly when its row touches the span.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetItemRange_HoldsTheItemsOfTheTouchedRows()
    {
        var inputs = Gen.Select(
            Gen.Int[0, MaximumLength],
            Gen.Int[0, MaximumLength],
            Gen.Int[1, MaximumItemSize],
            Gen.Int[1, MaximumPerRow],
            Gen.Int[1, MaximumCount]);

        await Assert.That(() => inputs.Sample(
            static (offset, length, itemHeight, itemsPerRow, itemCount) =>
            {
                var contentHeight = WrapMetrics.GetRowCount(itemCount, itemsPerRow) * itemHeight;
                var start = Math.Min(offset, contentHeight - 1);
                var end = start + length;
                var range = WrapMetrics.GetItemRange(start, end, itemHeight, itemsPerRow, itemCount);
                for (var index = 0; index < itemCount; index++)
                {
                    var top = index / itemsPerRow * itemHeight;
                    if (range.Contains(index) != (top <= end && top + itemHeight > start))
                    {
                        return false;
                    }
                }

                return true;
            },
            threads: 1)).ThrowsNothing();
    }
}
