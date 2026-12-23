// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="MinMaxCache"/> against a plain scan of the same values.</summary>
public sealed class MinMaxCachePropertyTests
{
    /// <summary>The most values to cache.</summary>
    private const int MaximumLength = 60;

    /// <summary>The longest cached period, so that some data has no complete period.</summary>
    private const int MaximumPeriod = 12;

    /// <summary>Checks every range matches a scan, whatever the cached period.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetMinMax_MatchesAScan()
    {
        var inputs = Gen.Select(Gen.Int[-MaximumPeriod, MaximumPeriod].Array[1, MaximumLength], Gen.Int[1, MaximumPeriod]);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var values = Array.ConvertAll(input.Item1, static value => (double)value);
            return MatchesScan(new(values, input.Item2), values);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Compares every range of a cache with a scan.</summary>
    /// <param name="cache">The cache.</param>
    /// <param name="values">The cached values.</param>
    /// <returns>Whether every range matches.</returns>
    private static bool MatchesScan(MinMaxCache cache, double[] values)
    {
        for (var start = 0; start < values.Length; start++)
        {
            var lowest = values[start];
            var highest = values[start];
            for (var end = start + 1; end <= values.Length; end++)
            {
                lowest = Math.Min(lowest, values[end - 1]);
                highest = Math.Max(highest, values[end - 1]);
                var actual = cache.GetMinMax(start, end);
                if (!Exactly.Same(actual.Min, lowest) || !Exactly.Same(actual.Max, highest))
                {
                    return false;
                }
            }
        }

        return true;
    }
}
