// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Hatches;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks background pictures and hatched fills.</summary>
public sealed class BackgroundStyleTests
{
    /// <summary>The width and height of the plot.</summary>
    private const int Size = 120;

    /// <summary>The width and height of the background picture.</summary>
    private const int PictureSize = 30;

    /// <summary>Checks the picture covers its own rectangle and nothing else, and goes away when it is removed.</summary>
    /// <param name="position">Where to put the picture.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ImagePosition.TopLeft)]
    [Arguments(ImagePosition.Center)]
    [Arguments(ImagePosition.Stretch)]
    public async Task Picture_CoversItsRectangle(ImagePosition position)
    {
        const int Inside = 2;
        using var plot = new Plot();
        plot.HideAxesAndGrid();
        using var image = new Image(PictureSize, PictureSize, Colors.Red);
        var figure = new PixelRect(0, Size, Size, 0);
        await Assert.That(plot.FigureBackground.GetImageRect(figure)).IsEqualTo(PixelRect.Zero);

        (plot.FigureBackground.Color, plot.DataBackground.Color) = (Colors.Blue, Colors.Transparent);
        (plot.FigureBackground.Image, plot.FigureBackground.ImagePosition) = (image, position);
        var area = plot.FigureBackground.GetImageRect(figure);
        using (var picture = Draw(plot))
        {
            await Assert.That(picture.GetPixel((int)area.Left + Inside, (int)area.Top + Inside)).IsEqualTo(SKColors.Red);
            await Assert.That(picture.GetPixel((int)area.Right - Inside, (int)area.Bottom - Inside)).IsEqualTo(SKColors.Red);
            await Assert.That(picture.GetPixel(Size - 1, Size - 1)).IsEqualTo(position is ImagePosition.Stretch ? SKColors.Red : SKColors.Blue);
        }

        plot.FigureBackground.Image = null;
        using var plain = Draw(plot);
        await Assert.That(Array.TrueForAll(plain.Pixels, static pixel => pixel == SKColors.Blue)).IsTrue();
    }

    /// <summary>Checks the background leaves the picture for its owner to dispose.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_LeavesThePicture()
    {
        using var image = new Image(PictureSize, PictureSize, Colors.Red);
        var style = new BackgroundStyle { Image = image };
        style.Dispose();
        await Assert.That(image.GetImageBytes()).IsNotEmpty();
    }

    /// <summary>Checks straight stripes do not change along their length, and show both colors.</summary>
    /// <param name="direction">The direction of the stripes.</param>
    /// <param name="stepX">The horizontal step along a stripe.</param>
    /// <param name="stepY">The vertical step along a stripe.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(StripeDirection.Horizontal, 1, 0)]
    [Arguments(StripeDirection.Vertical, 0, 1)]
    [Arguments(StripeDirection.DiagonalUp, 1, -1)]
    [Arguments(StripeDirection.DiagonalDown, 1, 1)]
    public async Task Stripes_FollowTheirDirection(StripeDirection direction, int stepX, int stepY)
    {
        using var picture = Fill(new Striped(direction));
        var (along, across) = (0, 0);
        for (var x = 1; x < Size - 1; x++)
        {
            for (var y = 1; y < Size - 1; y++)
            {
                var pixel = picture.GetPixel(x, y);
                along += picture.GetPixel(x + stepX, y + stepY) == pixel ? 0 : 1;
                across += picture.GetPixel(x - stepY, y + stepX) == pixel ? 0 : 1;
            }
        }

        await Assert.That(along).IsLessThan(across);
        await Assert.That(HasBothColors(picture)).IsTrue();
    }

    /// <summary>Checks every other pattern shows both colors, and changes when it is turned.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherPatterns_ShowBothColors()
    {
        using var straight = Fill(new Grid());
        using var turned = Fill(new Grid { Rotate = true });
        using var dots = Fill(new Dots());
        using var checker = Fill(new Checker());
        foreach (var picture in new[] { straight, turned, dots, checker })
        {
            await Assert.That(HasBothColors(picture)).IsTrue();
        }

        await Assert.That(straight.Pixels.AsSpan().SequenceEqual(turned.Pixels)).IsFalse();
        await Assert.That(static () => Fill(new Striped((StripeDirection)(-1)))).Throws<ArgumentOutOfRangeException>();
        await Assert.That(new Striped().StripeDirection).IsEqualTo(StripeDirection.DiagonalUp);
    }

    /// <summary>Fills a picture with a pattern.</summary>
    /// <param name="hatch">The pattern.</param>
    /// <returns>The picture.</returns>
    private static SKBitmap Fill(IHatch hatch)
    {
        var picture = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(picture);
        using var paint = Paint.NewDisposablePaint();
        Drawing.FillRectangle(canvas, new(0, Size, Size, 0), paint, new FillStyle { Color = Colors.Blue, HatchColor = Colors.Red, Hatch = hatch });
        canvas.Flush();
        return picture;
    }

    /// <summary>Checks both the fill and hatch colors are in a picture.</summary>
    /// <param name="picture">The picture.</param>
    /// <returns>Whether they are.</returns>
    private static bool HasBothColors(SKBitmap picture) =>
        Array.Exists(picture.Pixels, static pixel => pixel == SKColors.Red) && Array.Exists(picture.Pixels, static pixel => pixel == SKColors.Blue);

    /// <summary>Draws a plot.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The picture.</returns>
    private static SKBitmap Draw(Plot plot)
    {
        var picture = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(picture);
        plot.Render(canvas, Size, Size);
        canvas.Flush();
        return picture;
    }
}
