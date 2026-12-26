// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.Foundation;
using Windows.Graphics;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the window sizes and positions of <see cref="WindowPlacement"/>.</summary>
public sealed class WindowPlacementTests
{
    /// <summary>A display with 96 DPI is not scaled, and neither is one with an unknown DPI.</summary>
    /// <param name="dpi">The DPI.</param>
    /// <param name="expected">The expected scale.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0U, 1D)]
    [Arguments(96U, 1D)]
    [Arguments(144U, 1.5D)]
    [Arguments(192U, 2D)]
    public async Task GetScale_ComparesWith96(uint dpi, double expected) =>
        await Assert.That(WindowPlacement.GetScale(dpi)).IsEqualTo(expected);

    /// <summary>A length is scaled and rounded. A length that is not a positive number has no pixels.</summary>
    /// <param name="length">The length.</param>
    /// <param name="scale">The display scale.</param>
    /// <param name="expected">The expected number of pixels.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(100D, 1.5D, 150)]
    [Arguments(0.5D, 1D, 1)]
    [Arguments(2.5D, 1D, 3)]
    [Arguments(100.2D, 1D, 100)]
    [Arguments(0D, 1D, 0)]
    [Arguments(-5D, 1D, 0)]
    [Arguments(double.NaN, 1D, 0)]
    [Arguments(double.PositiveInfinity, 1D, 0)]
    public async Task ToPixels_RoundsALength(double length, double scale, int expected) =>
        await Assert.That(WindowPlacement.ToPixels(length, scale)).IsEqualTo(expected);

    /// <summary>An area grows to the whole pixels that it touches.</summary>
    /// <param name="position">The distance from the left and from the top.</param>
    /// <param name="length">The width and the height.</param>
    /// <param name="scale">The display scale.</param>
    /// <param name="expectedPosition">The expected position in pixels.</param>
    /// <param name="expectedLength">The expected length in pixels.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(10D, 20D, 1D, 10, 20)]
    [Arguments(10.25D, 20D, 1D, 10, 21)]
    [Arguments(1D, 10D, 1.5D, 1, 16)]
    [Arguments(-0.5D, 1D, 1D, -1, 2)]
    public async Task ToPixels_CoversAnArea(double position, double length, double scale, int expectedPosition, int expectedLength) =>
        await Assert.That(WindowPlacement.ToPixels(new Rect(position, position, length, length), scale))
            .IsEqualTo(new(expectedPosition, expectedPosition, expectedLength, expectedLength));

    /// <summary>An empty area has no pixels.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ToPixels_OfAnEmptyArea_IsEmpty() =>
        await Assert.That(WindowPlacement.ToPixels(Rect.Empty, 1D)).IsEqualTo(default(RectInt32));

    /// <summary>A window is centered in an area of 1000 by 800. A side that is too long starts at the edge.</summary>
    /// <param name="left">The left edge of the area.</param>
    /// <param name="top">The top edge of the area.</param>
    /// <param name="width">The width of the window.</param>
    /// <param name="height">The height of the window.</param>
    /// <param name="expectedLeft">The expected left edge.</param>
    /// <param name="expectedTop">The expected top edge.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, 0, 400, 300, 300, 250)]
    [Arguments(-1920, 40, 400, 300, -1620, 290)]
    [Arguments(100, 50, 1200, 300, 100, 300)]
    [Arguments(100, 50, 400, 900, 400, 50)]
    public async Task Center_SharesTheFreeSpace(int left, int top, int width, int height, int expectedLeft, int expectedTop)
    {
        const int areaWidth = 1_000;
        const int areaHeight = 800;

        await Assert.That(WindowPlacement.Center(new(left, top, areaWidth, areaHeight), new(width, height)))
            .IsEqualTo(new(expectedLeft, expectedTop));
    }

    /// <summary>The part outside a screen of 1600 by 1000 is shared by both sides and measured in effective pixels.</summary>
    /// <param name="width">The width of the content.</param>
    /// <param name="height">The height of the content.</param>
    /// <param name="scale">The display scale.</param>
    /// <param name="horizontal">The expected padding on the left and on the right.</param>
    /// <param name="vertical">The expected padding at the top and at the bottom.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1616, 1016, 1D, 8D, 8D)]
    [Arguments(1616, 1000, 2D, 4D, 0D)]
    [Arguments(1600, 1000, 1D, 0D, 0D)]
    [Arguments(800, 600, 1D, 0D, 0D)]
    public async Task GetMaximizedPadding_CoversTheOverhang(int width, int height, double scale, double horizontal, double vertical)
    {
        const int screenWidth = 1_600;
        const int screenHeight = 1_000;

        await Assert.That(WindowPlacement.GetMaximizedPadding(new(width, height), new(screenWidth, screenHeight), scale))
            .IsEqualTo(new(horizontal, vertical, horizontal, vertical));
    }
}
