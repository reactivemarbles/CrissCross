// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks lines fitted to points, and smooth estimates of how values are spread.</summary>
public sealed class LinearRegressionPropertyTests
{
    /// <summary>The fewest points that define a line.</summary>
    private const int MinimumLength = 2;

    /// <summary>The most points in a sample.</summary>
    private const int MaximumLength = 30;

    /// <summary>The largest value in a sample.</summary>
    private const int MaximumValue = 50;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>The number of steps used to measure the area under an estimate.</summary>
    private const int AreaSteps = 2000;

    /// <summary>How far from the middle of a sample to measure, as a multiple of its range. The widest estimate fits inside.</summary>
    private const double Reach = 12;

    /// <summary>The largest error allowed in that area.</summary>
    private const double AreaTolerance = 0.05;

    /// <summary>Checks points on a line give that line back, whichever way they are passed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointsOnALine_GiveThatLine()
    {
        var number = Gen.Int[-MaximumValue, MaximumValue];
        var checks = PropertyCheck.Holds(Gen.Select(number, number, number, Gen.Int[1, MaximumValue], Gen.Int[MinimumLength, MaximumLength]), static input =>
        {
            var (slope, offset, first, spacing, count) = input;
            var xs = Generate.Consecutive(count, spacing, first);
            var ys = Array.ConvertAll(xs, x => (slope * x) + offset);
            Coordinates[] points = [.. Array.ConvertAll(Generate.Consecutive(count), index => new Coordinates(xs[(int)index], ys[(int)index]))];
            var fit = new LinearRegression(xs, ys);
            return Math.Abs(fit.Slope - slope) < Tolerance
                && Math.Abs(fit.Offset - offset) < Tolerance
                && Math.Abs(fit.GetValues(xs)[^1] - ys[^1]) < Tolerance
                && fit == new LinearRegression(points)
                && fit == new LinearRegression(new List<Coordinates>(points))
                && fit == new LinearRegression(ys, first, spacing)
                && fit.GetHashCode() == new LinearRegression(points).GetHashCode();
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks no nearby line fits better, and the quality of the fit is between 0 and 1.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fit_IsBetterThanNearbyLines()
    {
        var checks = PropertyCheck.Holds(Gen.Select(CreateSamples(), Gen.Double[-1, 1], Gen.Double[-1, 1]), static input =>
        {
            var (ys, turn, shift) = input;
            var fit = new LinearRegression(ys);
            return GetError(ys, fit.Slope, fit.Offset) <= GetError(ys, fit.Slope + turn, fit.Offset + shift) + Tolerance
                && fit.Rsquared >= -Tolerance
                && fit.Rsquared <= 1 + Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the area under an estimate is 1, which makes it a probability.</summary>
    /// <param name="kernel">The shape placed on each value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(KdeKernel.Epanechnikov)]
    [Arguments(KdeKernel.Gaussian)]
    [Arguments(KdeKernel.Uniform)]
    [Arguments(KdeKernel.Triangular)]
    public async Task DensityEstimate_HasAnAreaOfOne(KdeKernel kernel)
    {
        var checks = PropertyCheck.Holds(CreateSamples(), values =>
        {
            var range = CoordinateRange.Extrema(values);
            var start = range.Center - (Reach * range.Span);
            var step = (range.Center - start) / AreaSteps * MinimumLength;
            double area = 0;
            foreach (var density in KernelDensity.Estimate(Generate.Consecutive(AreaSteps, step, start), values, kernel))
            {
                area += density * step;
            }

            return Math.Abs(area - 1) < AreaTolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks inputs that define no line are refused, and that an empty sample has no density.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TooFewPoints_AreRefused()
    {
        await Assert.That(static () => new LinearRegression([new Coordinates(0, 0)])).Throws<ArgumentException>();
        await Assert.That(static () => new LinearRegression((IEnumerable<Coordinates>)[])).Throws<ArgumentException>();
        await Assert.That(static () => new LinearRegression((IEnumerable<Coordinates>)null!)).Throws<ArgumentException>();
        await Assert.That(static () => new LinearRegression([1D, 1D], [1D])).Throws<ArgumentException>();
        await Assert.That(static () => new LinearRegression([1D], [1D])).Throws<ArgumentException>();
        await Assert.That(static () => new LinearRegression([1D])).Throws<ArgumentException>();
        await Assert.That(static () => new LinearRegression([1D, 1D], 0, 0)).Throws<ArgumentException>();
        await Assert.That(KernelDensity.Estimate(0, [])).IsEqualTo(0D);
        await Assert.That(static () => KernelDensity.Estimate(0, [1D], (KdeKernel)(-1))).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => KernelDensity.Estimate(0, [1D], KdeKernel.Gaussian, (KdeBandWidthRule)(-1))).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Makes samples with at least two different values.</summary>
    /// <returns>The generator.</returns>
    private static Gen<double[]> CreateSamples() =>
        from start in Gen.Int[-MaximumValue, MaximumValue - 1]
        from rest in Gen.Int[-MaximumValue, MaximumValue].Array[0, MaximumLength]
        select (double[])[start, start + 1, .. Array.ConvertAll(rest, static value => (double)value)];

    /// <summary>Adds up the squared distances from a line to points one unit apart.</summary>
    /// <param name="ys">The points.</param>
    /// <param name="slope">The slope of the line.</param>
    /// <param name="offset">The height of the line at the first point.</param>
    /// <returns>The error.</returns>
    private static double GetError(double[] ys, double slope, double offset)
    {
        double error = 0;
        for (var index = 0; index < ys.Length; index++)
        {
            var distance = ys[index] - ((slope * index) + offset);
            error += distance * distance;
        }

        return error;
    }
}
