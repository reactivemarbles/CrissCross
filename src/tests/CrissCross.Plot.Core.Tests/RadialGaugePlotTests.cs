// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks where radial gauges are drawn, and how they are set up.</summary>
public sealed class RadialGaugePlotTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Size = 300;

    /// <summary>Half of a turn in degrees.</summary>
    private const double HalfTurn = 180;

    /// <summary>The distance that a smooth edge can move the middle.</summary>
    private const float Edge = 1.5F;

    /// <summary>The distance from a gauge's end to look for its cap, in pixels.</summary>
    private const float CapDistance = 8;

    /// <summary>Checks the gauge stays around the origin of its axes when the view moves.</summary>
    /// <param name="left">The left of the view.</param>
    /// <param name="bottom">The bottom of the view.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-2D, -2D)]
    [Arguments(-1.7, -2.4)]
    public async Task Gauge_IsAroundTheOrigin(double left, double bottom)
    {
        const double Span = 4;
        using var plot = CreatePlot(out _);
        plot.Axes.SetLimits(left, left + Span, bottom, bottom + Span);
        using var picture = Draw(plot);
        var origin = plot.GetPixel(Coordinates.Origin);
        var (first, last, top, low) = (Size, 0, Size, 0);
        for (var index = 0; index < Size * Size; index++)
        {
            var (row, column) = Math.DivRem(index, Size);
            if (picture.GetPixel(column, row) != SKColors.Red)
            {
                continue;
            }

            (first, last) = (Math.Min(first, column), Math.Max(last, column + 1));
            (top, low) = (Math.Min(top, row), Math.Max(low, row + 1));
        }

        await Assert.That(new PixelRect(first, last, low, top).Center.DistanceFrom(origin)).IsLessThan(Edge);
    }

    /// <summary>Checks each end of a gauge has its own cap.</summary>
    /// <param name="start">The cap at the base.</param>
    /// <param name="end">The cap at the tip.</param>
    /// <param name="isClockwise">Whether the gauge runs clockwise.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(SKStrokeCap.Butt, SKStrokeCap.Round, true)]
    [Arguments(SKStrokeCap.Round, SKStrokeCap.Butt, true)]
    [Arguments(SKStrokeCap.Square, SKStrokeCap.Butt, false)]
    [Arguments(SKStrokeCap.Butt, SKStrokeCap.Square, false)]
    [Arguments(SKStrokeCap.Round, SKStrokeCap.Round, true)]
    [Arguments(SKStrokeCap.Butt, SKStrokeCap.Butt, true)]
    public async Task Caps_ApplyToTheirOwnEnds(SKStrokeCap start, SKStrokeCap end, bool isClockwise)
    {
        using var plot = CreatePlot(out var gauge);
        (gauge.StartCap, gauge.EndCap, gauge.Clockwise, gauge.MaximumAngle) = (start, end, isClockwise, HalfTurn);
        using var picture = Draw(plot);
        var origin = plot.GetPixel(Coordinates.Origin);
        var radius = plot.GetPixel(new(1, 0)).X - origin.X;
        var beyond = (int)(origin.X + (isClockwise ? -CapDistance : CapDistance));

        await Assert.That(picture.GetPixel(beyond, (int)(origin.Y - radius)) == SKColors.Red).IsEqualTo(start != SKStrokeCap.Butt);
        await Assert.That(picture.GetPixel(beyond, (int)(origin.Y + radius)) == SKColors.Red).IsEqualTo(end != SKStrokeCap.Butt);
        await Assert.That(picture.GetPixel((int)(origin.X + (origin.X - beyond)), (int)(origin.Y + radius))).IsEqualTo(SKColors.Red);
    }

    /// <summary>Checks new levels keep the colors, and new colors are used whether or not the count changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Update_ReplacesLevelsAndColors()
    {
        var gauge = new RadialGaugePlot([1], [Colors.Red]);
        gauge.Update([0]);
        await Assert.That(gauge.Levels).IsEquivalentTo([0D]);
        await Assert.That(gauge.Colors).IsEquivalentTo([Colors.Red]);

        gauge.Update([1], [Colors.Blue]);
        await Assert.That(gauge.Colors).IsEquivalentTo([Colors.Blue]);
        gauge.Update([1, 1], [Colors.Red, Colors.Blue]);
        await Assert.That(gauge.GaugeCount).IsEqualTo(gauge.Colors.Length);
        await Assert.That(gauge.ToString()).Contains("2 gauges");

        await Assert.That(() => gauge.Update([1])).Throws<ArgumentException>();
        await Assert.That(() => gauge.Update([1, 1], [Colors.Red])).Throws<ArgumentException>();
        await Assert.That(() => gauge.Update([])).Throws<ArgumentException>();
        await Assert.That(() => gauge.Update(null!)).Throws<ArgumentException>();
    }

    /// <summary>Checks labels give each gauge a legend item in its own color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Labels_FillTheLegend()
    {
        var gauge = new RadialGaugePlot([1, 1], [Colors.Red, Colors.Blue]);
        await Assert.That(gauge.LegendItems).IsEmpty();
        gauge.SetLabels(["first", "second"]);
        List<LegendItem> items = [.. gauge.LegendItems];

        await Assert.That(items.ConvertAll(static item => item.LabelText)).IsEquivalentTo(["first", "second"]);
        await Assert.That(items.ConvertAll(static item => item.LineColor)).IsEquivalentTo([Colors.Red, Colors.Blue]);
        gauge.SetLabels(["only"]);
        await Assert.That(gauge.ValidateData).Throws<InvalidOperationException>();
        gauge.SetLabels(null);
        await Assert.That(gauge.LegendItems).IsEmpty();
    }

    /// <summary>Checks settings outside their range are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_AreValidated()
    {
        const double TooLarge = 361;
        foreach (var change in new Action<RadialGaugePlot>[]
        {
            static gauge => gauge.Colors = [],
            static gauge => gauge.MaximumAngle = -1,
            static gauge => gauge.MaximumAngle = TooLarge,
            static gauge => gauge.LabelPositionFraction = -1,
            static gauge => gauge.LabelPositionFraction = TooLarge,
            static gauge => gauge.SpaceFraction = -1,
            static gauge => gauge.SpaceFraction = TooLarge,
        })
        {
            var gauge = new RadialGaugePlot([1], [Colors.Red]);
            await Assert.That(gauge.ValidateData).ThrowsNothing();
            change(gauge);
            await Assert.That(gauge.ValidateData).Throws<InvalidOperationException>();
        }
    }

    /// <summary>Checks every layout can be drawn, with levels of any sign.</summary>
    /// <param name="mode">The layout.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(RadialGaugeMode.Stacked)]
    [Arguments(RadialGaugeMode.Sequential)]
    [Arguments(RadialGaugeMode.SingleGauge)]
    public async Task Modes_CanBeDrawn(RadialGaugeMode mode)
    {
        using var plot = CreatePlot(out var gauge);
        gauge.GaugeMode = mode;
        gauge.ShowLevels = true;
        foreach (var levels in new double[][] { [1, 1], [-1, 1], [0, 0] })
        {
            gauge.Update(levels, [Colors.Red, Colors.Red]);
            foreach (var position in new[] { 0D, 1D })
            {
                gauge.LabelPositionFraction = position;
                gauge.OrderInsideOut = position is 0D;
                gauge.Clockwise = position is 0D;
                using var picture = Draw(plot);
                await Assert.That(picture.IsEmpty).IsFalse();
            }
        }
    }

    /// <summary>Creates a plot with one full red gauge and no background or text.</summary>
    /// <param name="gauge">The gauge.</param>
    /// <returns>The plot.</returns>
    private static Plot CreatePlot(out RadialGaugePlot gauge)
    {
        const double Reach = 2;
        var plot = new Plot();
        gauge = plot.Add.RadialGaugePlot([1D]);
        gauge.Colors = [Colors.Red];
        gauge.GaugeMode = RadialGaugeMode.SingleGauge;
        gauge.ShowLevels = false;
        plot.Axes.SetLimits(-Reach, Reach, -Reach, Reach);
        return plot;
    }

    /// <summary>Draws a plot.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The picture.</returns>
    private static SKBitmap Draw(Plot plot)
    {
        var bitmap = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(bitmap);
        plot.Render(canvas, Size, Size);
        canvas.Flush();
        return bitmap;
    }
}
