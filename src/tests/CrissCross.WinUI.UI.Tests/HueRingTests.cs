// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the math of <see cref="HueRing"/>.</summary>
public sealed class HueRingTests
{
    /// <summary>The tolerance for an angle.</summary>
    private const double Tolerance = 0.000_001D;

    /// <summary>The width of the test picture.</summary>
    private const int PictureSize = 100;

    /// <summary>The largest difference of a color channel, because a pixel is not exactly on an axis.</summary>
    private const int ColorTolerance = 4;

    /// <summary>The hue grows clockwise from red on the left.</summary>
    /// <param name="x">The distance to the right.</param>
    /// <param name="y">The distance down.</param>
    /// <param name="expected">The expected hue.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(-1D, -1D, 45D)]
    [Arguments(0D, -5D, 90D)]
    [Arguments(3D, 0D, 180D)]
    [Arguments(0D, 2D, 270D)]
    [Arguments(-2D, 2D, 315D)]
    public async Task GetHue_GrowsClockwise(double x, double y, double expected) =>
        await Assert.That(HueRing.GetHue(x, y)!.Value).IsEqualTo(expected).Within(Tolerance);

    /// <summary>The left end is red, which is both ends of the range.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetHue_IsRedOnTheLeft() =>
        await Assert.That(HueRing.GetHue(-1D, 0D)!.Value % HueRing.DegreesInFullCircle).IsEqualTo(0D).Within(Tolerance);

    /// <summary>The center has no hue.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetHue_IsNullAtTheCenter() => await Assert.That(HueRing.GetHue(0D, 0D)).IsNull();

    /// <summary>A turn stays on the circle and never gives the full circle.</summary>
    /// <param name="hue">The hue.</param>
    /// <param name="degrees">The turn.</param>
    /// <param name="expected">The expected hue.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(10D, 5D, 15D)]
    [Arguments(350D, 20D, 10D)]
    [Arguments(10D, -20D, 350D)]
    [Arguments(359D, 1D, 0D)]
    [Arguments(0D, -720D, 0D)]
    [Arguments(0D, -730D, 350D)]
    [Arguments(0D, -1E-20D, 0D)]
    public async Task Turn_StaysOnTheCircle(double hue, double degrees, double expected) =>
        await Assert.That(HueRing.Turn(hue, degrees)).IsEqualTo(expected);

    /// <summary>The ring shows each hue where <see cref="HueRing.GetHue"/> finds it.</summary>
    /// <param name="column">The column of the pixel.</param>
    /// <param name="row">The row of the pixel.</param>
    /// <param name="red">The expected red.</param>
    /// <param name="green">The expected green.</param>
    /// <param name="blue">The expected blue.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(5, 50, 255, 0, 0)]
    [Arguments(50, 5, 128, 255, 0)]
    [Arguments(94, 50, 0, 255, 255)]
    [Arguments(50, 94, 128, 0, 255)]
    public async Task CreatePixels_DrawsTheHues(int column, int row, int red, int green, int blue)
    {
        var pixel = GetPixel(HueRing.CreatePixels(PictureSize), column, row);

        await Assert.That((int)pixel[0]).IsBetween(blue - ColorTolerance, blue + ColorTolerance);
        await Assert.That((int)pixel[1]).IsBetween(green - ColorTolerance, green + ColorTolerance);
        await Assert.That((int)pixel[2]).IsBetween(red - ColorTolerance, red + ColorTolerance);
        await Assert.That(pixel[^1]).IsEqualTo(byte.MaxValue);
    }

    /// <summary>The inside and the outside of the ring are transparent.</summary>
    /// <param name="column">The column of the pixel.</param>
    /// <param name="row">The row of the pixel.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(50, 50)]
    [Arguments(15, 50)]
    [Arguments(0, 0)]
    [Arguments(99, 99)]
    public async Task CreatePixels_IsTransparentBesideTheRing(int column, int row) =>
        await Assert.That(GetPixel(HueRing.CreatePixels(PictureSize), column, row)).IsEquivalentTo(new byte[HueRing.BytesPerPixel]);

    /// <summary>The colors are multiplied by alpha, so no channel exceeds it, and the edge is smooth.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CreatePixels_MultipliesTheColorsByAlpha()
    {
        var picture = HueRing.CreatePixels(PictureSize);
        var pixels = new byte[PictureSize * PictureSize][];
        for (var index = 0; index < pixels.Length; index++)
        {
            pixels[index] = GetPixel(picture, index % PictureSize, index / PictureSize);
        }

        await Assert.That(picture.Length).IsEqualTo(pixels.Length * HueRing.BytesPerPixel);
        await Assert.That(Array.TrueForAll(pixels, static pixel => Math.Max(pixel[0], Math.Max(pixel[1], pixel[2])) == pixel[^1])).IsTrue();
        await Assert.That(Array.Exists(pixels, static pixel => pixel[^1] is > 0 and < byte.MaxValue)).IsTrue();
    }

    /// <summary>A picture without a size has no pixels.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CreatePixels_AcceptsNoSize() => await Assert.That(HueRing.CreatePixels(0)).IsEmpty();

    /// <summary>Gets one pixel.</summary>
    /// <param name="pixels">The picture.</param>
    /// <param name="column">The column.</param>
    /// <param name="row">The row.</param>
    /// <returns>The bytes of the pixel.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static byte[] GetPixel(byte[] pixels, int column, int row) =>
        pixels.AsSpan(((row * PictureSize) + column) * HueRing.BytesPerPixel, HueRing.BytesPerPixel).ToArray();
}
