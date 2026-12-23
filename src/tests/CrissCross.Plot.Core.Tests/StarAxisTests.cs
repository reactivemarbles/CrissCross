// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.StarAxes;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the rings and spokes behind radial charts.</summary>
public sealed class StarAxisTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Size = 400;

    /// <summary>The number of spokes.</summary>
    private const int SpokeCount = 4;

    /// <summary>The axis limit on each side.</summary>
    private const double Limit = 1.25;

    /// <summary>Checks both kinds of axis draw their rings without being styled first.</summary>
    /// <param name="isPolygon">Whether the rings are polygons.</param>
    /// <param name="ring">The size of the ring.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task Rings_AreDrawnByDefault([Matrix(true, false)] bool isPolygon, [Matrix(0.25, 0.5, 1)] double ring)
    {
        const double HalfTurn = 0.5;
        IStarAxis axis = isPolygon ? new PolygonalStarAxis() : new CircularStarAxis();
        using var plot = new Plot();
        plot.HideAxesAndGrid();
        _ = plot.Add.Plottable(new StarAxisItem(axis, SpokeCount));
        plot.Axes.SetLimits(-Limit, Limit, -Limit, Limit);
        using var picture = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(picture);
        plot.Render(canvas, Size, Size);
        canvas.Flush();

        // Four spokes make a square ring, whose sides are closer to the center than its corners.
        var distance = isPolygon ? ring * Math.Sqrt(HalfTurn) : ring;
        var pixel = plot.GetPixel(new(distance, 0));
        await Assert.That(HasInk(picture, pixel)).IsTrue();
        await Assert.That(HasInk(picture, plot.GetPixel(new(Limit, 0)))).IsFalse();
    }

    /// <summary>Checks whether anything is drawn on or beside a pixel.</summary>
    /// <param name="picture">The picture.</param>
    /// <param name="pixel">The pixel.</param>
    /// <returns>Whether there is.</returns>
    private static bool HasInk(SKBitmap picture, Pixel pixel)
    {
        for (var x = Math.Max(0, (int)pixel.X - 1); x <= Math.Min(Size - 1, (int)pixel.X + 1); x++)
        {
            if (picture.GetPixel(x, (int)pixel.Y) != SKColors.White)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Draws a star axis on its own.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="spokes">The number of spokes.</param>
    private sealed class StarAxisItem(IStarAxis axis, int spokes) : IPlottable
    {
        /// <inheritdoc/>
        public bool IsVisible { get; set; } = true;

        /// <inheritdoc/>
        public IAxes Axes { get; set; } = new Axes();

        /// <inheritdoc/>
        public IEnumerable<LegendItem> LegendItems => LegendItem.None;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Render(RenderPack rp) => axis.Render(rp, Axes, 1, spokes);
    }
}
