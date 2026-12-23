// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks how contour lines are drawn.</summary>
public sealed class ContourLinesPropertyTests
{
    /// <summary>The width and height of the drawing.</summary>
    private const int Size = 120;

    /// <summary>The number of points along each side of the surface.</summary>
    private const int Side = 5;

    /// <summary>The largest height of the surface.</summary>
    private const int MaximumHeight = 20;

    /// <summary>Checks contour lines look the same as drawing each line on its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_MatchesDrawingEachLineOnItsOwn() =>
        await Assert.That(static () => Gen.Int[0, MaximumHeight].Array[Side * Side].Sample(static heights =>
        {
            using var plot = new Plot();
            var contours = plot.Add.ContourLines(CreateSurface(heights));
            using var actual = Draw(plot, contours, static (contours, pack) => contours.Render(pack));
            using var expected = Draw(plot, contours, static (contours, pack) =>
            {
                foreach (var line in contours.Lines)
                {
                    Drawing.DrawPath(pack.Canvas, pack.Paint, contours.Axes.GetPixelPath(line.Path), contours.LineStyle);
                }
            });
            return actual.Bytes.AsSpan().SequenceEqual(expected.Bytes);
        })).ThrowsNothing();

    /// <summary>Draws something with the layout of a plot.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="contours">The contour lines.</param>
    /// <param name="draw">Draws the contour lines.</param>
    /// <returns>The picture.</returns>
    private static SKBitmap Draw(Plot plot, ContourLines contours, Action<ContourLines, RenderPack> draw)
    {
        SKBitmap bitmap = new(Size, Size);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.White);
        using var pack = new RenderPack(plot, new(0, Size, Size, 0), canvas);
        plot.Axes.SetLimits(0, Side - 1, 0, Side - 1);
        pack.CalculateLayout();
        contours.Axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left, DataRect = pack.DataRect };
        draw(contours, pack);
        return bitmap;
    }

    /// <summary>Places heights on a square grid.</summary>
    /// <param name="heights">The heights.</param>
    /// <returns>The points of the surface.</returns>
    private static Coordinates3d[] CreateSurface(int[] heights)
    {
        var points = new Coordinates3d[heights.Length];
        for (var index = 0; index < points.Length; index++)
        {
            var (row, column) = Math.DivRem(index, Side);
            points[index] = new(column, row, heights[index]);
        }

        return points;
    }
}
