// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks a style can be read from a plot, compared, and applied to another.</summary>
public sealed class PlotStyleTests
{
    /// <summary>Checks applying a style and reading it back gives every value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_ThenFromPlot_GivesTheSameStyle()
    {
        using var plot = new Plot();
        var style = CreateStyle();

        style.Apply(plot);
        var read = PlotStyle.FromPlot(plot);

        await Assert.That(read.Palette).IsSameReferenceAs(style.Palette);
        await Assert.That(read.FigureBackgroundColor).IsEqualTo(style.FigureBackgroundColor);
        await Assert.That(read.DataBackgroundColor).IsEqualTo(style.DataBackgroundColor);
        await Assert.That(read.AxisColor).IsEqualTo(style.AxisColor);
        await Assert.That(read.GridMajorLineColor).IsEqualTo(style.GridMajorLineColor);
        await Assert.That(read.LegendBackgroundColor).IsEqualTo(style.LegendBackgroundColor);
        await Assert.That(read.LegendFontColor).IsEqualTo(style.LegendFontColor);
        await Assert.That(read.LegendOutlineColor).IsEqualTo(style.LegendOutlineColor);
    }

    /// <summary>Checks a style with no values leaves a plot alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_WithNoValues_ChangesNothing()
    {
        using var plot = new Plot();
        CreateStyle().Apply(plot);
        var before = PlotStyle.FromPlot(plot);

        new PlotStyle().Apply(plot);

        await Assert.That(CountValues(PlotStyle.FromPlot(plot).WhereDifferentFrom(before))).IsEqualTo(0);
    }

    /// <summary>Checks a comparison keeps only the values that differ.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WhereDifferentFrom_KeepsOnlyChanges()
    {
        var style = CreateStyle();
        var other = CreateStyle();
        other.Palette = style.Palette;
        other.AxisColor = Colors.Black;

        var changes = style.WhereDifferentFrom(other);

        await Assert.That(changes.AxisColor).IsEqualTo(style.AxisColor);
        await Assert.That(CountValues(changes)).IsEqualTo(1);
        await Assert.That(CountValues(style.WhereDifferentFrom(new()))).IsEqualTo(CountValues(style));
    }

    /// <summary>Makes a style whose values all differ, so that mixing two up shows.</summary>
    /// <returns>The style.</returns>
    private static PlotStyle CreateStyle() => new()
    {
        Palette = new Palettes.Amber(),
        FigureBackgroundColor = Colors.Red,
        DataBackgroundColor = Colors.Green,
        AxisColor = Colors.Blue,
        GridMajorLineColor = Colors.Orange,
        LegendBackgroundColor = Colors.Purple,
        LegendFontColor = Colors.Yellow,
        LegendOutlineColor = Colors.Brown,
    };

    /// <summary>Counts the values a style sets.</summary>
    /// <param name="style">The style.</param>
    /// <returns>The number of values.</returns>
    private static int CountValues(PlotStyle style)
    {
        Color?[] colors =
        [
            style.FigureBackgroundColor,
            style.DataBackgroundColor,
            style.AxisColor,
            style.GridMajorLineColor,
            style.LegendBackgroundColor,
            style.LegendFontColor,
            style.LegendOutlineColor,
        ];
        var count = style.Palette is null ? 0 : 1;
        foreach (var color in colors)
        {
            count += color.HasValue ? 1 : 0;
        }

        return count;
    }
}
