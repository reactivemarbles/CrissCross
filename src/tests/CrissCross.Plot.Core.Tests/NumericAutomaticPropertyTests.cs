// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the automatic ticks of a number axis.</summary>
public sealed class NumericAutomaticPropertyTests
{
    /// <summary>The length of the axis in pixels.</summary>
    private const float AxisLength = 400;

    /// <summary>The most labels, and the most characters in a label.</summary>
    private const int MaximumLabels = 6;

    /// <summary>The largest value at the start of an axis.</summary>
    private const int MaximumStart = 1_000;

    /// <summary>The number of steps in one unit, so that axes can start and end between integers.</summary>
    private const double Fraction = 8;

    /// <summary>The furthest that an integer tick may be from an integer.</summary>
    private const double IntegerTolerance = 0.01;

    /// <summary>Makes the start and the length of an axis, and whether to keep only integers.</summary>
    private static readonly Gen<(double Start, double Length, bool IntegersOnly)> Axes =
        Gen.Select(Gen.Int[-MaximumStart, MaximumStart], Gen.Int[1, MaximumStart], Gen.Bool, static (start, length, integersOnly) => (start / Fraction, length / Fraction, integersOnly));

    /// <summary>Checks every tick is in view, major ticks come first and carry their label, and only integers stay when asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ticks_AreVisibleAndOrdered() =>
        await Assert.That(static () => Axes.Sample(static axis =>
        {
            NumericAutomatic generator = new() { IntegerTicksOnly = axis.IntegersOnly };
            CoordinateRange range = new(axis.Start, axis.Start + axis.Length);
            var ticks = Regenerate(generator, range);
            var majorCount = Array.FindAll(ticks, static tick => tick.IsMajor).Length;
            for (var index = 0; index < ticks.Length; index++)
            {
                var tick = ticks[index];
                var isLabelled = !tick.IsMajor || string.Equals(tick.Label, LabelFormatters.Numeric(tick.Position), StringComparison.Ordinal);
                var isKept = !tick.IsMajor || !axis.IntegersOnly || Math.Abs(tick.Position - Math.Round(tick.Position)) < IntegerTolerance;
                if (!range.Contains(tick.Position) || tick.IsMajor != index < majorCount || !isLabelled || !isKept)
                {
                    return false;
                }
            }

            return true;
        })).ThrowsNothing();

    /// <summary>Checks asking for integers only removes major ticks, and keeps every one that is an integer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IntegerTicksOnly_KeepsEveryInteger() =>
        await Assert.That(static () => Axes.Sample(static axis =>
        {
            CoordinateRange range = new(axis.Start, axis.Start + axis.Length);
            var all = Regenerate(new(), range);
            var integers = Regenerate(new() { IntegerTicksOnly = true }, range);
            var expected = Array.FindAll(all, static tick => tick.IsMajor && Math.Abs(tick.Position - Math.Round(tick.Position)) < IntegerTolerance);
            var actual = Array.FindAll(integers, static tick => tick.IsMajor);
            return Array.ConvertAll(actual, static tick => tick.Position).AsSpan().SequenceEqual(Array.ConvertAll(expected, static tick => tick.Position));
        })).ThrowsNothing();

    /// <summary>Checks the widest and highest labels are the ones that measure the most, with one line or several.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LargestLabels_MatchMeasuringEachLabel() =>
        await Assert.That(static () => Gen.String[Gen.Char["ab1.\n"], 0, MaximumLabels].Array[0, MaximumLabels].Sample(static labels =>
        {
            using var paint = Paint.NewDisposablePaint();
            LabelStyle style = new();
            float width = 0;
            float height = 0;
            foreach (var label in labels)
            {
                var size = style.Measure(label, paint).Size;
                width = Math.Max(width, size.Width);
                height = Math.Max(height, size.Height);
            }

            return Exactly.Same(style.MeasureWidestString(labels, paint).Width.Length, width)
                && Exactly.Same(style.MeasureHighestString(labels, paint).Height, height);
        })).ThrowsNothing();

    /// <summary>Makes the ticks for a range of a horizontal axis.</summary>
    /// <param name="generator">The generator.</param>
    /// <param name="range">The range.</param>
    /// <returns>The ticks.</returns>
    private static Tick[] Regenerate(NumericAutomatic generator, in CoordinateRange range)
    {
        using var paint = Paint.NewDisposablePaint();
        generator.Regenerate(range, Edge.Bottom, new(AxisLength), paint, new());
        return generator.Ticks;
    }
}
