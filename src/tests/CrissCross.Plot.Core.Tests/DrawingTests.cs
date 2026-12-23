// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the drawing of bitmaps, markers and plain lines.</summary>
public sealed class DrawingTests
{
    /// <summary>The width and height of the canvas.</summary>
    private const int Size = 40;

    /// <summary>The middle of the canvas.</summary>
    private const int Middle = Size / 2;

    /// <summary>The largest rounding error allowed in a part of a color.</summary>
    private const int Rounding = 2;

    /// <summary>A half transparent orange.</summary>
    private static readonly Color _translucent = new(200, 100, 50, 128);

    /// <summary>Checks a bitmap shows the colors it is given, even when they are translucent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bitmap_KeepsTranslucentColors()
    {
        using var bitmap = Drawing.BitmapFromArgbs([_translucent.ARGB, Colors.Blue.ARGB], Rounding, 1);
        var first = bitmap.GetPixel(0, 0);

        await Assert.That(first.Alpha).IsEqualTo(_translucent.Alpha);
        await Assert.That(Math.Abs(first.Red - _translucent.Red)).IsLessThanOrEqualTo(Rounding);
        await Assert.That(Math.Abs(first.Green - _translucent.Green)).IsLessThanOrEqualTo(Rounding);
        await Assert.That(bitmap.GetPixel(1, 0)).IsEqualTo(SKColors.Blue);
    }

    /// <summary>Checks a translucent heatmap cell is blended the same way by both ways of drawing.</summary>
    /// <param name="isBitmap">Whether the cells are drawn as a bitmap.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task TranslucentHeatmap_IsBlended(bool isBitmap)
    {
        const double InsideCell = 0.1;
        using var plot = new Plot();
        RectangularGrid<double> values = new([[double.NaN]]);
        var heatmap = plot.Add.Heatmap(values);
        heatmap.NaNCellColor = _translucent;
        heatmap.RenderStrategy = isBitmap ? new Heatmap.RenderStrategies.Bitmap() : new Heatmap.RenderStrategies.Rectangles();
        plot.HideAxesAndGrid();
        plot.FigureBackground.Color = Colors.White;
        plot.Axes.SetLimits(0, InsideCell, 0, InsideCell);
        using var bitmap = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(bitmap);
        plot.Render(canvas, Size, Size);
        canvas.Flush();
        var pixel = bitmap.GetPixel(Middle, Middle);
        var share = _translucent.Alpha / (double)byte.MaxValue;
        var white = byte.MaxValue * (1 - share);

        await Assert.That(Math.Abs(pixel.Red - (_translucent.Red * share) - white)).IsLessThanOrEqualTo(Rounding);
        await Assert.That(Math.Abs(pixel.Green - (_translucent.Green * share) - white)).IsLessThanOrEqualTo(Rounding);
        await Assert.That(Math.Abs(pixel.Blue - (_translucent.Blue * share) - white)).IsLessThanOrEqualTo(Rounding);
    }

    /// <summary>Checks markers take their colors from the colormap, and keep their own color for later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Markers_KeepTheirColorAfterAColormap()
    {
        var style = new MarkerStyle(MarkerShape.FilledSquare, Middle) { FillColor = Colors.Red, LineColor = Colors.Blue };
        var colormap = new CrissCross.Plot.Colormaps.Grayscale();
        Pixel[] pixels = [new(0, Middle), new(Size - 1, Middle)];
        using var picture = Draw((canvas, paint) => Drawing.DrawMarkers(canvas, paint, pixels, style, colormap));

        await Assert.That(picture.GetPixel(0, Middle)).IsEqualTo(SKColors.Black);
        await Assert.That(picture.GetPixel(Size - 1, Middle)).IsEqualTo(SKColors.White);
        await Assert.That(style.FillColor).IsEqualTo(Colors.Red);
        await Assert.That(style.LineColor).IsEqualTo(Colors.Blue);
    }

    /// <summary>Checks hidden markers and markers without a shape draw nothing.</summary>
    /// <param name="shape">The shape.</param>
    /// <param name="isVisible">Whether the markers are visible.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(MarkerShape.None, true)]
    [Arguments(MarkerShape.FilledSquare, false)]
    public async Task HiddenMarkers_DrawNothing(MarkerShape shape, bool isVisible)
    {
        var style = new MarkerStyle(shape, Middle, Colors.Red) { IsVisible = isVisible };
        Pixel[] pixels = [new(Middle, Middle)];
        using var picture = Draw((canvas, paint) =>
        {
            Drawing.DrawMarkers(canvas, paint, pixels, style, new CrissCross.Plot.Colormaps.Viridis());
            Drawing.DrawMarkers(canvas, paint, pixels, style);
            Drawing.DrawMarker(canvas, paint, pixels[0], style);
        });

        await Assert.That(Array.TrueForAll(picture.Pixels, static pixel => pixel == SKColor.Empty)).IsTrue();
    }

    /// <summary>Checks a plain line is drawn with its width, and not at all without one.</summary>
    /// <param name="width">The width.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(10)]
    public async Task PlainLine_HasItsWidth(int width)
    {
        using var picture = Draw((canvas, paint) => Drawing.DrawLine(canvas, paint, new(0, Middle), new(Size, Middle), Colors.Red, width));
        var count = 0;
        for (var row = 0; row < Size; row++)
        {
            count += picture.GetPixel(Middle, row) == SKColors.Red ? 1 : 0;
        }

        await Assert.That(count).IsEqualTo(width);
    }

    /// <summary>Checks a surface is saved to a file.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Surface_IsSaved()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(folder.FullName, "surface.png");
            using var surface = Drawing.CreateSurface(Size, Size);
            surface.Canvas.Clear(SKColors.Red);
            Drawing.SavePng(surface, path);
            using var picture = SKBitmap.Decode(path);

            await Assert.That(picture.Width).IsEqualTo(Size);
            await Assert.That(picture.GetPixel(Middle, Middle)).IsEqualTo(SKColors.Red);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    /// <summary>Draws on an empty canvas.</summary>
    /// <param name="draw">The drawing.</param>
    /// <returns>The picture.</returns>
    private static SKBitmap Draw(Action<SKCanvas, Paint> draw)
    {
        var bitmap = new SKBitmap(Size, Size);
        bitmap.Erase(SKColor.Empty);
        using var canvas = new SKCanvas(bitmap);
        using var paint = Paint.NewDisposablePaint();
        draw(canvas, paint);
        canvas.Flush();
        return bitmap;
    }
}
