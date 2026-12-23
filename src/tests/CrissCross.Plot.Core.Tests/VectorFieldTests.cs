// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Numerics;
using CrissCross.Plot.Plottables;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks which way the arrows of a vector field point, and their colors.</summary>
public sealed class VectorFieldTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Size = 200;

    /// <summary>The distance from the center to each side of the view.</summary>
    private const double Reach = 2;

    /// <summary>The distance along an arrow to look for it, in pixels.</summary>
    private const float Along = 10;

    /// <summary>Checks an arrow points the way its vector does on the axes, even when they are reversed.</summary>
    /// <param name="x">The horizontal part of the vector.</param>
    /// <param name="y">The vertical part of the vector.</param>
    /// <param name="isReversedX">Whether the horizontal axis is reversed.</param>
    /// <param name="isReversedY">Whether the vertical axis is reversed.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task Arrow_FollowsTheAxes([Matrix(-1, 0, 1)] int x, [Matrix(-1, 1)] int y, [Matrix(true, false)] bool isReversedX, [Matrix(true, false)] bool isReversedY)
    {
        using var plot = CreatePlot([new(Coordinates.Origin, new(x, y))], out var field);
        field.ArrowAnchor = ArrowAnchor.Tail;
        var (right, top) = (isReversedX ? -Reach : Reach, isReversedY ? -Reach : Reach);
        plot.Axes.SetLimits(-right, right, -top, top);
        using var picture = Draw(plot);
        var origin = plot.GetPixel(Coordinates.Origin);
        var tip = plot.GetPixel(new(x, y));
        var share = Along / origin.DistanceFrom(tip);
        var (moveX, moveY) = ((tip.X - origin.X) * share, (tip.Y - origin.Y) * share);

        await Assert.That(IsRed((int)(origin.X + moveX), (int)(origin.Y + moveY))).IsTrue();
        await Assert.That(IsRed((int)(origin.X - moveX), (int)(origin.Y - moveY))).IsFalse();

        // The edges of a sloped arrow are smoothed, so its pixels are not all pure red.
        bool IsRed(int column, int row) => picture.GetPixel(column, row).Green < sbyte.MaxValue;
    }

    /// <summary>Checks vectors of one length use the color for the longest one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Colormap_HandlesEqualLengths()
    {
        using var plot = CreatePlot([new(new(-1, 0), Vector2.UnitX), new(new(1, 0), Vector2.UnitX)], out var field);
        field.Colormap = new CrissCross.Plot.Colormaps.Viridis();
        using var picture = Draw(plot);
        var highest = field.Colormap.GetColor(1);
        foreach (var x in new[] { -1, 1 })
        {
            var pixel = plot.GetPixel(new(x, 0));
            await Assert.That(picture.GetPixel((int)pixel.X, (int)pixel.Y)).IsEqualTo(new(highest.R, highest.G, highest.B));
        }

        await Assert.That(field.ArrowLineColor).IsEqualTo(Colors.Red);
    }

    /// <summary>Checks nothing is drawn for hidden and empty fields.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HiddenAndEmptyFields_DrawNothing()
    {
        using var empty = CreatePlot([], out _);
        using var hidden = CreatePlot([new(Coordinates.Origin, Vector2.UnitX)], out var field);
        field.IsVisible = false;
        foreach (var plot in new[] { empty, hidden })
        {
            plot.Axes.SetLimits(-Reach, Reach, -Reach, Reach);
            using var picture = Draw(plot);
            await Assert.That(Array.Exists(picture.Pixels, static pixel => pixel == SKColors.Red)).IsFalse();
        }
    }

    /// <summary>Checks the arrow settings are those of the arrow style, and are shown in the legend.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ArrowSettings_AreShared()
    {
        const float Value = 3;
        using var plot = CreatePlot([], out var field);
        (field.ArrowLineWidth, field.ArrowMinimumLength, field.ArrowMaximumLength, field.ArrowOffset) = (Value, Value, Value, Value);
        (field.ArrowWidth, field.ArrowheadAxisLength, field.ArrowheadLength, field.ArrowheadWidth) = (Value, Value, Value, Value);
        (field.ArrowFillColor, field.LegendText) = (Colors.Blue, "wind");
        var style = field.ArrowStyle;

        float[] styled = [style.LineWidth, style.MinimumLength, style.MaximumLength, style.Offset, style.ArrowWidth, style.ArrowheadAxisLength, style.ArrowheadLength, style.ArrowheadWidth];
        float[] exposed =
        [
            field.ArrowLineWidth, field.ArrowMinimumLength, field.ArrowMaximumLength, field.ArrowOffset,
            field.ArrowWidth, field.ArrowheadAxisLength, field.ArrowheadLength, field.ArrowheadWidth,
        ];
        await Assert.That(Array.TrueForAll(styled, static value => value is Value)).IsTrue();
        await Assert.That(Array.TrueForAll(exposed, static value => value is Value)).IsTrue();
        await Assert.That(field.ArrowFillColor).IsEqualTo(style.FillColor);
        await Assert.That(field.ArrowAnchor).IsEqualTo(style.Anchor);
        List<LegendItem> items = [.. field.LegendItems];
        await Assert.That(items[0].LabelText).IsEqualTo("wind");
        await Assert.That(items[0].ArrowStyle).IsSameReferenceAs(style);
    }

    /// <summary>Creates a plot with a red vector field and no grid.</summary>
    /// <param name="vectors">The vectors.</param>
    /// <param name="field">The vector field.</param>
    /// <returns>The plot.</returns>
    private static Plot CreatePlot(RootedCoordinateVector[] vectors, out VectorField field)
    {
        var plot = new Plot();
        field = plot.Add.VectorField(vectors, Colors.Red);
        plot.HideAxesAndGrid();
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
