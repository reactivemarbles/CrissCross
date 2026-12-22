// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks diagonal lines cover any view, and carry the right labels.</summary>
public sealed class IsoLinesPropertyTests
{
    /// <summary>The width and height of each drawing.</summary>
    private const int Size = 400;

    /// <summary>The largest value at the start of an axis.</summary>
    private const int MaximumStart = 1000;

    /// <summary>The largest length of an axis.</summary>
    private const int MaximumLength = 60;

    /// <summary>The largest distance between lines.</summary>
    private const int MaximumSpacing = 9;

    /// <summary>A value far from zero.</summary>
    private const int Far = 500;

    /// <summary>A value that rounds to zero in a label.</summary>
    private const double Tiny = 1e-9;

    /// <summary>The label of the line through the middle.</summary>
    private const string MiddleLabel = "Middle";

    /// <summary>The length of the views in the drawing checks.</summary>
    private const int Length = 100;

    /// <summary>Checks the lines are those at the right spacing that cross the view, with none missing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Lines_CoverTheView()
    {
        var starts = Gen.Int[-MaximumStart, MaximumStart];
        var lengths = Gen.Int[1, MaximumLength];
        var checks = PropertyCheck.Holds(Gen.Select(starts, lengths, starts, lengths, starts, Gen.Int[1, MaximumSpacing]), static input =>
        {
            var (left, width, bottom, height, anchor, spacing) = input;
            var lines = IsoLines.GetIntercepts(new(left, left + width), new(bottom, bottom + height), anchor, spacing);
            var expected = new List<double>();
            for (var intercept = bottom - left - width; intercept <= bottom + height - left; intercept++)
            {
                if ((intercept - anchor) % spacing == 0)
                {
                    expected.Add(intercept);
                }
            }

            return lines.ToArray().AsSpan().SequenceEqual(expected.ToArray());
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks ticks in the same place, or missing, give no lines, and ticks very close together do not give endless ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnusableSpacing_IsLimited()
    {
        await Assert.That(IsoLines.GetIntercepts(new(0, 1), new(0, 1), 0, 0)).IsEmpty();
        await Assert.That(IsoLines.GetIntercepts(new(0, 1), new(0, 1), double.NaN, double.NaN)).IsEmpty();
        await Assert.That(IsoLines.GetIntercepts(new(0, 1), new(0, 1), 0, Tiny).Count).IsLessThan(MaximumStart);
    }

    /// <summary>Checks automatic lines are labelled wherever the view is, wide or tall, and in every label position.</summary>
    /// <param name="left">The value at the left.</param>
    /// <param name="bottom">The value at the bottom.</param>
    /// <param name="width">The length of the horizontal axis.</param>
    /// <param name="height">The length of the vertical axis.</param>
    /// <param name="rotates">Whether labels follow the lines.</param>
    /// <param name="outside">Whether labels are outside the data.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, 0, Length, Length, true, false)]
    [Arguments(0, Far, Length + Length, Length, true, true)]
    [Arguments(-Far, 0, Length + Length, Length, false, false)]
    [Arguments(0, -Far, Length, Length + Length, false, true)]
    [Arguments(Far, Far, Length, Length + Length, true, false)]
    public async Task AutomaticLines_AreLabelledInAnyView(int left, int bottom, int width, int height, bool rotates, bool outside)
    {
        var labels = new List<double>();
        using var plot = new Plot();
        var lines = new IsoLines { RotateLabels = rotates, ExteriorTickLabels = outside };
        lines.TickLabelFormatter = value =>
        {
            labels.Add(value);
            return IsoLines.DefaultTickFormatter(value);
        };
        _ = plot.Add.Plottable(lines);
        plot.Axes.SetLimits(left, left + width, bottom, bottom + height);

        plot.RenderInMemory(Size, Size);

        await Assert.That(labels).IsNotEmpty();
        await Assert.That(labels.TrueForAll(value => value >= bottom - left - width && value <= bottom + height - left)).IsTrue();
    }

    /// <summary>Checks manual lines are drawn in any order, even after one that is out of view, and keep their own labels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ManualLines_CanBeInAnyOrder()
    {
        (double, string)[] positions = [(-MaximumStart, "Hidden"), (0, MiddleLabel), (MaximumStart, "Hidden"), (MaximumLength, "High")];

        var picture = Draw(positions);
        Array.Reverse(positions);
        var reversed = Draw(positions);
        var visible = Draw([(0, MiddleLabel), (MaximumLength, "High")]);

        await Assert.That(picture.AsSpan().SequenceEqual(reversed)).IsTrue();
        await Assert.That(picture.AsSpan().SequenceEqual(visible)).IsTrue();
        await Assert.That(picture.AsSpan().SequenceEqual(Draw([(0, MiddleLabel)]))).IsFalse();
    }

    /// <summary>Checks a line that rounds to zero has no minus sign.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Zero_HasNoSign()
    {
        await Assert.That(IsoLines.DefaultTickFormatter(-Tiny)).IsEqualTo("0");
        await Assert.That(IsoLines.DefaultTickFormatter(-0D)).IsEqualTo("0");
    }

    /// <summary>Draws manual lines.</summary>
    /// <param name="positions">The lines.</param>
    /// <returns>The bytes of the picture.</returns>
    private static byte[] Draw((double Intercept, string Label)[] positions)
    {
        using var plot = new Plot();
        var lines = new IsoLines();
        lines.ManualPositions.AddRange(positions);
        _ = plot.Add.Plottable(lines);
        plot.Axes.SetLimits(0, Length, 0, Length);
        return plot.GetImageBytes(Size, Size);
    }
}
