// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks pictures are placed and scaled inside an area as their position says.</summary>
public sealed class ImagePositionPropertyTests
{
    /// <summary>The largest side.</summary>
    private const int Maximum = 500;

    /// <summary>The largest rounding error allowed.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>Makes an area and the size of a picture.</summary>
    private static readonly Gen<(PixelRect Area, PixelSize Image)> _inputs =
        from left in Gen.Int[0, Maximum]
        from top in Gen.Int[0, Maximum]
        from width in Gen.Int[1, Maximum]
        from height in Gen.Int[1, Maximum]
        from imageWidth in Gen.Int[1, Maximum]
        from imageHeight in Gen.Int[1, Maximum]
        select (new PixelRect(left, left + width, top + height, top), new PixelSize(imageWidth, imageHeight));

    /// <summary>Checks a picture at its own size starts in the corner or sits in the middle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnscaledPicture_KeepsItsSize() =>
        await Assert.That(static () => _inputs.Sample(static input =>
        {
            var corner = ImagePosition.TopLeft.GetRect(input.Image, input.Area);
            var center = ImagePosition.Center.GetRect(input.Image, input.Area);
            return corner.TopLeft == input.Area.TopLeft && center.Center.DistanceFrom(input.Area.Center) < Tolerance
                && HasSize(corner, input.Image) && HasSize(center, input.Image);
        })).ThrowsNothing();

    /// <summary>Checks a scaled picture keeps its shape, and either just fits the area or just covers it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScaledPicture_KeepsItsShape() =>
        await Assert.That(static () => _inputs.Sample(static input =>
        {
            var (area, image) = input;
            var fitted = ImagePosition.Fill.GetRect(image, area);
            var covering = ImagePosition.Zoom.GetRect(image, area);
            var (ratioX, ratioY) = (area.Width / image.Width, area.Height / image.Height);
            return ImagePosition.Stretch.GetRect(image, area) == area
                && HasSize(fitted, new(image.Width * Math.Min(ratioX, ratioY), image.Height * Math.Min(ratioX, ratioY)))
                && HasSize(covering, new(image.Width * Math.Max(ratioX, ratioY), image.Height * Math.Max(ratioX, ratioY)))
                && fitted.Center.DistanceFrom(area.Center) < Tolerance && covering.Center.DistanceFrom(area.Center) < Tolerance;
        })).ThrowsNothing();

    /// <summary>Checks an unknown position is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnknownPosition_IsRefused() =>
        await Assert.That(static () => ((ImagePosition)(-1)).GetRect(new(1, 1), new(0, 1, 1, 0))).Throws<ArgumentOutOfRangeException>();

    /// <summary>Checks the size of an area.</summary>
    /// <param name="area">The area.</param>
    /// <param name="size">The size.</param>
    /// <returns>Whether they match, allowing for the rounding of large values.</returns>
    private static bool HasSize(PixelRect area, PixelSize size) =>
        Math.Abs(area.Width - size.Width) <= Tolerance * Math.Max(1, size.Width) && Math.Abs(area.Height - size.Height) <= Tolerance * Math.Max(1, size.Height);
}
