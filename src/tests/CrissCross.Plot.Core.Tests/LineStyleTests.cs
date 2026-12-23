// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks line styles are copied and drawn in full.</summary>
public sealed class LineStyleTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Size = 40;

    /// <summary>The middle of the picture.</summary>
    private const int Middle = 20;

    /// <summary>The width of a line.</summary>
    private const float Width = 6;

    /// <summary>Checks a copy has every setting, and changing it leaves the first alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clone_CopiesEverySetting()
    {
        const int Miter = 9;
        const double Length = 11;
        const double Jitter = 3;
        var style = new LineStyle(Width, Colors.Red, LinePattern.Dashed)
        {
            Hairline = true,
            HandDrawn = true,
            HandDrawnSegmentLength = Length,
            HandDrawnJitter = Jitter,
            IsVisible = false,
            AntiAlias = false,
            StrokeCap = SKStrokeCap.Square,
            StrokeJoin = SKStrokeJoin.Bevel,
            StrokeMiter = Miter,
        };

        var copy = style.Clone();
        await Assert.That(copy).IsNotSameReferenceAs(style);
        await Assert.That(copy).IsEquivalentTo(style);

        copy.Width = 1;
        await Assert.That(style.Width).IsEqualTo(Width);
    }

    /// <summary>Checks rounding sets both the ends and the corners.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Rounded_SetsEndsAndCorners()
    {
        var style = new LineStyle(Width, Colors.Red) { Rounded = true };
        await Assert.That(style.Rounded).IsTrue();
        await Assert.That(style.StrokeJoin).IsEqualTo(SKStrokeJoin.Round);

        style.Rounded = false;
        await Assert.That(style.Rounded).IsFalse();
        await Assert.That(style.StrokeJoin).IsEqualTo(SKStrokeJoin.Miter);
    }

    /// <summary>Checks an outline can be kept inside its rectangle.</summary>
    /// <param name="contract">Whether to keep it inside.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Outline_CanStayInside(bool contract)
    {
        const int Edge = 10;
        var style = new LineStyle(Width, Colors.Red) { AntiAlias = false };
        var outline = new PixelRect(Edge, Size - Edge, Size - Edge, Edge);
        using var picture = Draw((canvas, paint) => style.Render(canvas, outline, paint, contract));
        await Assert.That(picture.GetPixel(Edge + 1, Middle)).IsEqualTo(SKColors.Red);
        await Assert.That(picture.GetPixel(Edge - 1, Middle) == SKColors.Red).IsEqualTo(!contract);
    }

    /// <summary>Checks a hidden style draws nothing, and a visible one draws the same line in each way.</summary>
    /// <param name="isVisible">Whether the style is visible.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task EveryWayToDraw_FollowsVisibility(bool isVisible)
    {
        var style = new LineStyle(Width, Colors.Red) { IsVisible = isVisible };
        var line = new PixelLine(0, Middle, Size, Middle);
        Action<SKCanvas, Paint>[] drawings =
        [
            (canvas, paint) => style.Render(canvas, line, paint),
            (canvas, paint) => style.Render(canvas, [line], paint),
            (canvas, paint) => style.Render(canvas, [line.Pixel1], [line.Pixel2], paint),
            (canvas, paint) => style.Render(canvas, new PixelRect(0, Size, Size, Middle), paint),
            (canvas, paint) =>
            {
                using var builder = new SKPathBuilder();
                builder.MoveTo(0, Middle);
                builder.LineTo(Size, Middle);
                using var path = builder.Detach();
                style.Render(canvas, path, paint);
            },
        ];

        foreach (var drawing in drawings)
        {
            using var picture = Draw(drawing);
            await Assert.That(picture.GetPixel(Middle, Middle)).IsEqualTo(isVisible ? SKColors.Red : SKColors.White);
        }

        await Assert.That(() => Draw((canvas, paint) => style.Render(canvas, [line.Pixel1], [], paint))).Throws<ArgumentException>();
    }

    /// <summary>Checks a hand-drawn line is not straight, with or without a pattern.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HandDrawnLine_Wavers()
    {
        const int Away = 2;
        const double Jitter = 8;
        foreach (var pattern in new[] { LinePattern.Solid, LinePattern.Dashed })
        {
            var style = new LineStyle(1, Colors.Red, pattern) { HandDrawn = true, HandDrawnJitter = Jitter };
            using var picture = Draw((canvas, paint) => style.Render(canvas, new PixelLine(0, Middle, Size, Middle), paint));
            var hasInkElsewhere = false;
            for (var x = 0; x < Size; x++)
            {
                hasInkElsewhere |= picture.GetPixel(x, Middle + Away) != SKColors.White || picture.GetPixel(x, Middle - Away) != SKColors.White;
            }

            await Assert.That(hasInkElsewhere).IsTrue();
        }
    }

    /// <summary>Checks new ticks of a Smith chart use the style for their own kind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmithChartTicks_UseTheirOwnStyle()
    {
        using var plot = new Plot();
        var chart = plot.Add.SmithChartAxis();
        (chart.RealLineStyle.Color, chart.Imaginary.Color) = (Colors.Red, Colors.Blue);
        await Assert.That(chart.AddRealTick(1).LineStyle.Color).IsEqualTo(Colors.Red);
        await Assert.That(chart.AddImaginaryTick(1).LineStyle.Color).IsEqualTo(Colors.Blue);
    }

    /// <summary>Draws on a white picture.</summary>
    /// <param name="draw">Draws.</param>
    /// <returns>The picture.</returns>
    private static SKBitmap Draw(Action<SKCanvas, Paint> draw)
    {
        var picture = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(picture);
        using var paint = Paint.NewDisposablePaint();
        canvas.Clear(SKColors.White);
        draw(canvas, paint);
        canvas.Flush();
        return picture;
    }
}
