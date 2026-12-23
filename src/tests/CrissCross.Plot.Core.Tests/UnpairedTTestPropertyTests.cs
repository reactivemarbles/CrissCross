// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the t-test against the exact probabilities known for even degrees of freedom.</summary>
public sealed class UnpairedTTestPropertyTests
{
    /// <summary>The largest sample value.</summary>
    private const int MaximumValue = 50;

    /// <summary>The number of samples in a test, each of which costs one degree of freedom.</summary>
    private const int SampleCount = 2;

    /// <summary>The fewest values in a sample.The approximation in the test is meant for more than a few degrees of freedom.</summary>
    private const int MinimumCount = 4;

    /// <summary>The most values in a sample.</summary>
    private const int MaximumCount = 12;

    /// <summary>The furthest that the approximation may be from the exact probability.</summary>
    private const double Tolerance = 0.001;

    /// <summary>Makes two samples of one length, so the degrees of freedom are even. The first value differs from the second, so no sample is constant.</summary>
    private static readonly Gen<(double[] First, double[] Second)> Samples =
        from count in Gen.Int[MinimumCount, MaximumCount]
        from first in Gen.Int[0, MaximumValue].Array[count]
        from second in Gen.Int[0, MaximumValue].Array[count]
        select (Vary(first), Vary(second));

    /// <summary>Checks the probability matches the exact one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task P_MatchesTheExactProbability() =>
        await Assert.That(static () => Samples.Sample(static samples =>
        {
            UnpairedTTest test = new(new(samples.First), new(samples.Second));
            return test.DF == samples.First.Length + samples.Second.Length - SampleCount
                && Math.Abs(test.P - ExactProbability(test.T, test.DF)) < Tolerance;
        })).ThrowsNothing();

    /// <summary>Checks swapping the samples only turns the statistic around.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Swap_ChangesOnlyTheSign() =>
        await Assert.That(static () => Samples.Sample(static samples =>
        {
            Population first = new(samples.First);
            Population second = new(samples.Second);
            UnpairedTTest test = new(first, second);
            UnpairedTTest swapped = new(second, first);
            return Exactly.Same(test.T + swapped.T, 0)
                && Exactly.Same(test.P, swapped.P)
                && ReferenceEquals(test.Population1, swapped.Population2)
                && ReferenceEquals(test.Population2, swapped.Population1);
        })).ThrowsNothing();

    /// <summary>Checks the normal curve against published values.</summary>
    /// <param name="z">The z-score.</param>
    /// <param name="expected">The published probability.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, 0.5)]
    [Arguments(1, 0.841345)]
    [Arguments(-1, 0.158655)]
    [Arguments(1.96, 0.975002)]
    [Arguments(-2.5, 0.00621)]
    [Arguments(3, 0.99865)]
    [Arguments(7, 1)]
    [Arguments(-7, 0)]
    public async Task Gauss_MatchesPublishedValues(double z, double expected)
    {
        const double TableTolerance = 1e-6;
        await Assert.That(Math.Abs(UnpairedTTest.Gauss(z) - expected)).IsLessThan(TableTolerance);
    }

    /// <summary>Makes the first value differ from the second.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The varied values.</returns>
    private static double[] Vary(int[] values)
    {
        var varied = Array.ConvertAll(values, static value => (double)value);
        varied[0] = varied[1] + 1;
        return varied;
    }

    /// <summary>Works out the two-tailed probability with the finite series that holds for even degrees of freedom.</summary>
    /// <param name="t">The statistic.</param>
    /// <param name="degrees">The degrees of freedom.</param>
    /// <returns>The probability.</returns>
    private static double ExactProbability(double t, int degrees)
    {
        const int EvenStep = 2;
        var squaredCosine = degrees / (degrees + (t * t));
        double term = 1;
        double sum = 1;
        for (var k = EvenStep; k < degrees; k += EvenStep)
        {
            term *= squaredCosine * (k - 1) / k;
            sum += term;
        }

        return 1 - (Math.Sqrt(1 - squaredCosine) * sum);
    }
}
