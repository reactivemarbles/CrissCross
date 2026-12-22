// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Finance;
using CrissCross.Plot.Statistics;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks moving averages, moving deviations and the price studies built on them against their definitions.</summary>
public sealed class SeriesPropertyTests
{
    /// <summary>The largest price.</summary>
    private const int MaximumPrice = 1_000;

    /// <summary>The most prices in a series.</summary>
    private const int MaximumCount = 30;

    /// <summary>The furthest that two ways of adding the same numbers may differ.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>The first day of a price series.</summary>
    private static readonly DateTime FirstDay = new(2_024, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>Makes prices and the length of a window that fits in them. A window often covers every price.</summary>
    private static readonly Gen<(int[] Prices, int Window)> Windows =
        from prices in Gen.Int[0, MaximumPrice].Array[2, MaximumCount]
        from window in Gen.Frequency((1, Gen.Const(prices.Length)), (1, Gen.Const(2)), (2, Gen.Int[2, prices.Length]))
        select (prices, window);

    /// <summary>Checks there is one average for each full window, worked out from the values in it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MovingAverage_CoversEveryFullWindow() =>
        await Assert.That(static () => Windows.Sample(static sample =>
        {
            var values = Array.ConvertAll(sample.Prices, static price => (double)price);
            return Matches(Series.MovingAverage(values, sample.Window), sample.Prices, sample.Window, MeanOf);
        })).ThrowsNothing();

    /// <summary>Checks there is one sample deviation for each full window, worked out from the values in it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MovingDeviation_CoversEveryFullWindow() =>
        await Assert.That(static () => Windows.Sample(static sample =>
        {
            var values = Array.ConvertAll(sample.Prices, static price => (double)price);
            return Matches(Series.SimpleMovingStandardDeviation(values, sample.Window), sample.Prices, sample.Window, DeviationOf);
        })).ThrowsNothing();

    /// <summary>Checks keeping the length only adds NaN in front.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PreserveLength_OnlyAddsNaNInFront() =>
        await Assert.That(static () => Windows.Sample(static sample =>
        {
            var values = Array.ConvertAll(sample.Prices, static price => (double)price);
            var full = Series.MovingAverage(values, sample.Window, preserveLength: true);
            var isPadded = Array.TrueForAll(full[..(sample.Window - 1)], double.IsNaN);
            return full.Length == values.Length && isPadded && full.AsSpan(sample.Window - 1).SequenceEqual(Series.MovingAverage(values, sample.Window));
        })).ThrowsNothing();

    /// <summary>Checks a window must hold two values, and no more than there are.</summary>
    /// <param name="window">The length of the window.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1)]
    [Arguments(4)]
    public async Task Window_MustFitTheValues(int window)
    {
        double[] values = [1, 1, 1];
        await Assert.That(() => Series.MovingAverage(values, window)).Throws<ArgumentException>();
        await Assert.That(() => Series.SimpleMovingStandardDeviation(values, window)).Throws<ArgumentException>();
    }

    /// <summary>Checks each average and band is drawn at the last day of its window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceStudies_UseTheLastDayOfEachWindow() =>
        await Assert.That(static () => Windows.Sample(static sample =>
        {
            const double Width = 1.5;
            List<OHLC> prices = [];
            foreach (var price in sample.Prices)
            {
                prices.Add(new(price, price, price, price, FirstDay.AddDays(prices.Count), TimeSpan.FromDays(1)));
            }

            SimpleMovingAverage average = new(prices, sample.Window);
            BollingerBands bands = new(prices, sample.Window, Width);
            var firstDay = FirstDay.AddDays(sample.Window - 1);
            for (var i = 0; i < average.Means.Length; i++)
            {
                var window = sample.Prices[i..(i + sample.Window)];
                var isOnDay = average.DateTimes[i] == firstDay.AddDays(i)
                    && Exactly.Same(average.Dates[i], firstDay.AddDays(i).ToOADate())
                    && bands.DateTimes[i] == average.DateTimes[i]
                    && Exactly.Same(bands.Dates[i], average.Dates[i]);
                var isAroundMean = Math.Abs(bands.UpperValues[i] - MeanOf(window) - (Width * DeviationOf(window))) < Tolerance
                    && Math.Abs(MeanOf(window) - bands.LowerValues[i] - (Width * DeviationOf(window))) < Tolerance;
                if (!isOnDay || !isAroundMean)
                {
                    return false;
                }
            }

            return Matches(average.Means, sample.Prices, sample.Window, MeanOf) && bands.Means.AsSpan().SequenceEqual(average.Means);
        })).ThrowsNothing();

    /// <summary>Compares results with a calculation over each window.</summary>
    /// <param name="actual">The results.</param>
    /// <param name="prices">The prices.</param>
    /// <param name="window">The length of the window.</param>
    /// <param name="calculate">The calculation.</param>
    /// <returns><see langword="true"/> when they match; otherwise, <see langword="false"/>.</returns>
    private static bool Matches(double[] actual, int[] prices, int window, Func<int[], double> calculate)
    {
        if (actual.Length != prices.Length - window + 1)
        {
            return false;
        }

        for (var i = 0; i < actual.Length; i++)
        {
            if (Math.Abs(actual[i] - calculate(prices[i..(i + window)])) >= Tolerance)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Works out a mean from a whole-number total.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The mean.</returns>
    private static double MeanOf(int[] values)
    {
        long total = 0;
        foreach (var value in values)
        {
            total += value;
        }

        return (double)total / values.Length;
    }

    /// <summary>Works out a sample deviation from whole-number totals.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The sample standard deviation.</returns>
    private static double DeviationOf(int[] values)
    {
        long total = 0;
        long squares = 0;
        foreach (var value in values)
        {
            total += value;
            squares += (long)value * value;
        }

        return Math.Sqrt((double)((values.Length * squares) - (total * total)) / values.Length / (values.Length - 1));
    }
}
