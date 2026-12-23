// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Grids;
using CrissCross.Plot.TickGenerators;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the fills and lines of the grid.</summary>
public sealed class GridStyleTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Size = 300;

    /// <summary>The number of ticks.</summary>
    private const int TickCount = 9;

    /// <summary>The middle of a gap between ticks.</summary>
    private const double Middle = 0.5;

    /// <summary>Checks each gap between ticks keeps its color, on both axes, in both directions and with any spacing.</summary>
    /// <param name="spacing">The distance between ticks.</param>
    /// <param name="first">The number of the first tick.</param>
    /// <param name="isReversed">Whether the axis is reversed.</param>
    /// <param name="isVertical">Whether the fills follow the vertical axis.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task Fills_Alternate([Matrix(1D, 0.1, 1e10)] double spacing, [Matrix(-3, 0, 3)] int first, [Matrix(true, false)] bool isReversed, [Matrix(true, false)] bool isVertical)
    {
        const int Period = 2;
        using var plot = CreatePlot(out var grid);
        IAxis axis = isVertical ? plot.Axes.Left : plot.Axes.Bottom;
        var style = isVertical ? grid.YAxisStyle : grid.XAxisStyle;
        (style.FillColor1, style.FillColor2) = (Colors.Red, Colors.Blue);
        var positions = new double[TickCount];
        for (var i = 0; i < TickCount; i++)
        {
            positions[i] = (first + i) * spacing;
        }

        axis.TickGenerator = new NumericManual(positions, new string[TickCount]);
        var (start, end) = ((first - Middle) * spacing, (first + TickCount - Middle) * spacing);
        axis.Min = isReversed ? end : start;
        axis.Max = isReversed ? start : end;
        using var picture = Draw(plot);

        for (var i = 0; i < TickCount - 1; i++)
        {
            var position = (first + i + Middle) * spacing;
            var pixel = isVertical ? new(Size * (float)Middle, axis.GetPixel(position, plot.LastRender.DataRect)) : new Pixel(axis.GetPixel(position, plot.LastRender.DataRect), Size * (float)Middle);
            var expected = (first + i) % Period == 0 ? SKColors.Red : SKColors.Blue;
            await Assert.That(picture.GetPixel((int)pixel.X, (int)pixel.Y)).IsEqualTo(expected);
        }
    }

    /// <summary>Checks a hidden grid, and one that allows no lines, draws no lines.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Lines_AreLimitedAndHidden()
    {
        using var plot = CreatePlot(out var grid);
        (grid.LineColor, grid.LineWidth, grid.LinePattern) = (Colors.Red, 1, LinePattern.Solid);
        (grid.MinorLineColor, grid.MinorLineWidth) = (Colors.Red, 1);
        await Assert.That(HasRed(plot)).IsTrue();

        (grid.XAxisStyle.IsVisible, grid.YAxisStyle.MaximumNumberOfGridLines) = (false, 0);
        await Assert.That(HasRed(plot)).IsFalse();

        (grid.XAxisStyle.IsVisible, grid.IsVisible) = (true, false);
        await Assert.That(HasRed(plot)).IsFalse();
    }

    /// <summary>Checks the settings of the grid are shared by both axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_ApplyToBothAxes()
    {
        const float Width = 3;
        using var plot = CreatePlot(out var grid);
        (grid.LineColor, grid.LineWidth, grid.LinePattern) = (Colors.Red, Width, LinePattern.Dotted);
        (grid.MinorLineColor, grid.MinorLineWidth) = (Colors.Blue, 1);
        foreach (var style in new[] { grid.XAxisStyle, grid.YAxisStyle })
        {
            await Assert.That(style.MajorLineStyle.Color).IsEqualTo(grid.LineColor);
            await Assert.That(style.MajorLineStyle.Width).IsEqualTo(grid.LineWidth);
            await Assert.That(style.MajorLineStyle.Pattern).IsEqualTo(grid.LinePattern);
            await Assert.That(style.MinorLineStyle.Color).IsEqualTo(grid.MinorLineColor);
            await Assert.That(style.MinorLineStyle.Width).IsEqualTo(grid.MinorLineWidth);
        }
    }

    /// <summary>Creates a plot whose grid lines cannot be seen until they are styled.</summary>
    /// <param name="grid">The grid.</param>
    /// <returns>The plot.</returns>
    private static Plot CreatePlot(out DefaultGrid grid)
    {
        var plot = new Plot();
        grid = plot.Grid;
        (grid.LineWidth, grid.MinorLineWidth) = (0, 0);
        plot.Axes.SetLimits(0, 1, 0, 1);
        return plot;
    }

    /// <summary>Checks whether a picture of a plot has a red pixel.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>Whether it has.</returns>
    private static bool HasRed(Plot plot)
    {
        using var picture = Draw(plot);
        return Array.Exists(picture.Pixels, static pixel => pixel == SKColors.Red);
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
