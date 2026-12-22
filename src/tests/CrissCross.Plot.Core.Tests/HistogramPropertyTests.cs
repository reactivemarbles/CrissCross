// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="Histogram"/> keeps every value it is given.</summary>
public sealed class HistogramPropertyTests
{
    /// <summary>The most bins or values to try.</summary>
    private const int MaximumCount = 30;

    /// <summary>The largest value to count.</summary>
    private const double MaximumValue = 100;

    /// <summary>The largest rounding error allowed in a sum of shares.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>Lists that hold at least two different values.</summary>
    private static readonly Gen<double[]> _values = Gen.Double[-MaximumValue, MaximumValue].Array[2, MaximumCount]
        .Where(static values => Array.Exists(values, value => !Exactly.Same(value, values[0])));

    /// <summary>Checks a histogram with a set number of bins counts every value it was built from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithBinCount_CountsEveryValue()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_values, Gen.Int[1, MaximumCount]), static input =>
        {
            var histogram = Histogram.WithBinCount(input.Item2, input.Item1);
            return histogram.Counts.Length == input.Item2 && histogram.GetCumulativeCounts()[^1] == input.Item1.Length;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a histogram with a set bin size counts every value it was built from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithBinSize_CountsEveryValue()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_values, Gen.Double[1, MaximumValue]), static input =>
            Histogram.WithBinSize(input.Item2, input.Item1).GetCumulativeCounts()[^1] == input.Item1.Length);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a value just below the last edge is counted, not lost to rounding.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_AcceptsTheValueJustBelowTheLastEdge()
    {
        var inputs = Gen.Select(Gen.Int[1, MaximumCount], Gen.Double[-MaximumValue, 0], Gen.Double[1, MaximumValue]);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var histogram = Histogram.WithBinCount(input.Item1, input.Item2, input.Item3);
            histogram.Add(Math.BitDecrement(input.Item3));
            return histogram.Counts[^1] == 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks whole numbers land in the bin that starts at or below them, and outliers go only where asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_MatchesCountingByHand()
    {
        var inputs = Gen.Select(Gen.Int[1, MaximumCount], Gen.Int[-MaximumCount, MaximumCount + MaximumCount].Array[0, MaximumCount], Gen.Bool);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (bins, values, includeOutliers) = input;
            var expected = new int[bins];
            foreach (var value in values)
            {
                if (includeOutliers || (value >= 0 && value <= bins))
                {
                    expected[Math.Clamp(value, 0, bins - 1)]++;
                }
            }

            var histogram = Histogram.WithBinSize(1, 0, bins);
            histogram.IncludeOutliers = includeOutliers;
            histogram.AddRange(Array.ConvertAll(values, static value => (double)value));
            return histogram.Counts.SequenceEqual(expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks shares add up to the scale, the tallest bin reaches the maximum, and clearing empties every bin.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Shares_AddUpToTheScale()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_values, Gen.Double[1, MaximumValue]), static input =>
        {
            var histogram = Histogram.WithBinCount(MaximumCount, input.Item1);
            double total = 0;
            foreach (var share in histogram.GetProbability(input.Item2))
            {
                total += share;
            }

            double tallest = 0;
            foreach (var height in histogram.GetNormalized(input.Item2))
            {
                tallest = Math.Max(tallest, height);
            }

            var last = histogram.GetCumulativeProbability(input.Item2)[^1];
            histogram.Clear();
            return Math.Abs(total - input.Item2) < Tolerance
                && Math.Abs(tallest - input.Item2) < Tolerance
                && Math.Abs(last - input.Item2) < Tolerance
                && histogram.GetCumulativeCounts()[^1] == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a missing number is not counted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_IgnoresNaN()
    {
        var histogram = Histogram.WithBinCount(MaximumCount, 0, 1);
        histogram.IncludeOutliers = true;

        histogram.Add(double.NaN);

        await Assert.That(histogram.GetCumulativeCounts()[^1]).IsEqualTo(0);
    }
}
