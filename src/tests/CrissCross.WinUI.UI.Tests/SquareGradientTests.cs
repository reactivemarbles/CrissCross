// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the math of <see cref="SquareGradient"/>.</summary>
public sealed class SquareGradientTests
{
    /// <summary>The width and the height of the test picture.</summary>
    private const int PictureSize = 3;

    /// <summary>The tolerance for a coordinate.</summary>
    private const double Tolerance = 0.000_001D;

    /// <summary>Saturation grows to the right, and value or lightness grows to the top.</summary>
    /// <param name="type">The color space.</param>
    /// <param name="hue">The hue.</param>
    /// <param name="column">The column of the pixel.</param>
    /// <param name="row">The row of the pixel.</param>
    /// <param name="expected">The expected blue, green, red and alpha bytes.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(PickerType.HSV, 0D, 0, 0, "FFFFFFFF")]
    [Arguments(PickerType.HSV, 0D, 2, 0, "0000FFFF")]
    [Arguments(PickerType.HSV, 120D, 2, 0, "00FF00FF")]
    [Arguments(PickerType.HSV, 240D, 2, 0, "FF0000FF")]
    [Arguments(PickerType.HSV, 0D, 1, 0, "7F7FFFFF")]
    [Arguments(PickerType.HSV, 0D, 0, 1, "7F7F7FFF")]
    [Arguments(PickerType.HSV, 0D, 0, 2, "000000FF")]
    [Arguments(PickerType.HSV, 0D, 2, 2, "000000FF")]
    [Arguments(PickerType.HSL, 0D, 0, 0, "FFFFFFFF")]
    [Arguments(PickerType.HSL, 0D, 2, 0, "FFFFFFFF")]
    [Arguments(PickerType.HSL, 0D, 2, 1, "0000FFFF")]
    [Arguments(PickerType.HSL, 240D, 2, 1, "FF0000FF")]
    [Arguments(PickerType.HSL, 0D, 2, 2, "000000FF")]
    public async Task CreatePixels_DrawsTheAxes(PickerType type, double hue, int column, int row, string expected)
    {
        var pixels = SquareGradient.CreatePixels(PictureSize, PictureSize, hue, type);

        var pixel = pixels.AsSpan(((row * PictureSize) + column) * SquareGradient.BytesPerPixel, SquareGradient.BytesPerPixel);

        await Assert.That(Convert.ToHexString(pixel)).IsEqualTo(expected);
    }

    /// <summary>The WPF bitmap uses RGB bytes while keeping the same color axes.</summary>
    /// <param name="type">The color space.</param>
    /// <param name="hue">The hue.</param>
    /// <param name="column">The column of the pixel.</param>
    /// <param name="row">The row of the pixel.</param>
    /// <param name="expected">The expected red, green and blue bytes.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(PickerType.HSV, 0D, 2, 0, "FF0000")]
    [Arguments(PickerType.HSV, 240D, 2, 0, "0000FF")]
    [Arguments(PickerType.HSV, 0D, 1, 0, "FF7F7F")]
    [Arguments(PickerType.HSL, 0D, 2, 1, "FF0000")]
    [Arguments(PickerType.HSL, 240D, 2, 1, "0000FF")]
    public async Task CreateRgbPixels_DrawsTheAxes(PickerType type, double hue, int column, int row, string expected)
    {
        const int rgbBytesPerPixel = 3;
        var pixels = SquareGradient.CreateRgbPixels(PictureSize, PictureSize, hue, type);
        var pixel = pixels.AsSpan(((row * PictureSize) + column) * rgbBytesPerPixel, rgbBytesPerPixel);

        await Assert.That(Convert.ToHexString(pixel)).IsEqualTo(expected);
    }

    /// <summary>The picture has the requested size, also when an axis has one pixel or none.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(4, 2)]
    [Arguments(1, 1)]
    [Arguments(0, 5)]
    public async Task CreatePixels_HasTheRequestedSize(int width, int height) =>
        await Assert
            .That(SquareGradient.CreatePixels(width, height, 0D, PickerType.HSV).Length)
            .IsEqualTo(width * height * SquareGradient.BytesPerPixel);

    /// <summary>A coordinate has a proportional position.</summary>
    /// <param name="value">The coordinate.</param>
    /// <param name="range">The end of the axis.</param>
    /// <param name="length">The length of the axis.</param>
    /// <param name="expected">The expected position.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 1D, 200D, 0D)]
    [Arguments(0.5D, 1D, 200D, 100D)]
    [Arguments(100D, 100D, 200D, 200D)]
    [Arguments(5D, 0D, 200D, 0D)]
    public async Task GetOffset_IsProportional(double value, double range, double length, double expected) =>
        await Assert.That(SquareGradient.GetOffset(value, range, length)).IsEqualTo(expected).Within(Tolerance);

    /// <summary>A position outside the axis gives its nearest end.</summary>
    /// <param name="offset">The position.</param>
    /// <param name="length">The length of the axis.</param>
    /// <param name="range">The end of the axis.</param>
    /// <param name="expected">The expected coordinate.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(100D, 200D, 1D, 0.5D)]
    [Arguments(-10D, 200D, 1D, 0D)]
    [Arguments(300D, 200D, 100D, 100D)]
    [Arguments(10D, 0D, 100D, 0D)]
    public async Task GetCoordinate_StaysOnTheAxis(double offset, double length, double range, double expected) =>
        await Assert.That(SquareGradient.GetCoordinate(offset, length, range)).IsEqualTo(expected).Within(Tolerance);
}
