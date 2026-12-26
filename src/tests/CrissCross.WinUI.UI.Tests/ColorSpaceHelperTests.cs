// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks known colors in <see cref="ColorSpaceHelper"/>.</summary>
public sealed class ColorSpaceHelperTests
{
    /// <summary>The number of compared decimals.</summary>
    private const int Decimals = 9;

    /// <summary>The marker for a component without a defined value.</summary>
    private const double Undefined = -1D;

    /// <summary>The primary colors, their mixtures and grays have known HSV components.</summary>
    /// <param name="r">The red intensity.</param>
    /// <param name="g">The green intensity.</param>
    /// <param name="b">The blue intensity.</param>
    /// <param name="h">The expected hue.</param>
    /// <param name="s">The expected saturation.</param>
    /// <param name="v">The expected value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1D, 0D, 0D, 0D, 1D, 1D)]
    [Arguments(1D, 1D, 0D, 60D, 1D, 1D)]
    [Arguments(0D, 1D, 0D, 120D, 1D, 1D)]
    [Arguments(0D, 1D, 1D, 180D, 1D, 1D)]
    [Arguments(0D, 0D, 1D, 240D, 1D, 1D)]
    [Arguments(1D, 0D, 1D, 300D, 1D, 1D)]
    [Arguments(1D, 0D, 0.5D, 330D, 1D, 1D)]
    [Arguments(0.25D, 0.5D, 0.25D, 120D, 0.5D, 0.5D)]
    [Arguments(0.5D, 0.5D, 0.5D, Undefined, 0D, 0.5D)]
    [Arguments(1D, 1D, 1D, Undefined, 0D, 1D)]
    [Arguments(0D, 0D, 0D, Undefined, Undefined, 0D)]
    public async Task RgbToHsv_ConvertsKnownColors(double r, double g, double b, double h, double s, double v) =>
        await Assert.That(Round(ColorSpaceHelper.RgbToHsv(r, g, b))).IsEqualTo((h, s, v));

    /// <summary>The primary colors, their mixtures and grays have known HSL components.</summary>
    /// <param name="r">The red intensity.</param>
    /// <param name="g">The green intensity.</param>
    /// <param name="b">The blue intensity.</param>
    /// <param name="h">The expected hue.</param>
    /// <param name="s">The expected saturation.</param>
    /// <param name="l">The expected lightness.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1D, 0D, 0D, 0D, 1D, 0.5D)]
    [Arguments(1D, 1D, 0D, 60D, 1D, 0.5D)]
    [Arguments(0D, 1D, 0D, 120D, 1D, 0.5D)]
    [Arguments(0D, 1D, 1D, 180D, 1D, 0.5D)]
    [Arguments(0D, 0D, 1D, 240D, 1D, 0.5D)]
    [Arguments(1D, 0D, 1D, 300D, 1D, 0.5D)]
    [Arguments(1D, 0.5D, 0.5D, 0D, 1D, 0.75D)]
    [Arguments(0.25D, 0.5D, 0.25D, 120D, 0.333333333D, 0.375D)]
    [Arguments(0.5D, 0.5D, 0.5D, Undefined, 0D, 0.5D)]
    [Arguments(1D, 1D, 1D, Undefined, 0D, 1D)]
    [Arguments(0D, 0D, 0D, Undefined, Undefined, 0D)]
    public async Task RgbToHsl_ConvertsKnownColors(double r, double g, double b, double h, double s, double l) =>
        await Assert.That(Round(ColorSpaceHelper.RgbToHsl(r, g, b))).IsEqualTo((h, s, l));

    /// <summary>Each sector of the hue circle has its own order of the intensities, and 360 degrees is 0.</summary>
    /// <param name="h">The hue.</param>
    /// <param name="r">The expected red intensity.</param>
    /// <param name="g">The expected green intensity.</param>
    /// <param name="b">The expected blue intensity.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 1D, 0D, 0D)]
    [Arguments(30D, 1D, 0.5D, 0D)]
    [Arguments(90D, 0.5D, 1D, 0D)]
    [Arguments(150D, 0D, 1D, 0.5D)]
    [Arguments(210D, 0D, 0.5D, 1D)]
    [Arguments(270D, 0.5D, 0D, 1D)]
    [Arguments(330D, 1D, 0D, 0.5D)]
    [Arguments(360D, 1D, 0D, 0D)]
    public async Task ToRgb_CoversTheHueCircle(double h, double r, double g, double b)
    {
        const double pureLightness = 0.5D;
        await Assert.That(Round(ColorSpaceHelper.HsvToRgb(h, 1D, 1D))).IsEqualTo((r, g, b));
        await Assert.That(Round(ColorSpaceHelper.HslToRgb(h, 1D, pureLightness))).IsEqualTo((r, g, b));
    }

    /// <summary>A color without saturation is gray at any hue.</summary>
    /// <param name="h">The hue.</param>
    /// <param name="level">The intensity.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(Undefined, 0.25D)]
    [Arguments(200D, 0.75D)]
    public async Task ToRgb_WithoutSaturation_IsGray(double h, double level)
    {
        await Assert.That(Round(ColorSpaceHelper.HsvToRgb(h, 0D, level))).IsEqualTo((level, level, level));
        await Assert.That(Round(ColorSpaceHelper.HslToRgb(h, 0D, level))).IsEqualTo((level, level, level));
    }

    /// <summary>The hue stays, and black and white have no HSL saturation.</summary>
    /// <param name="h">The hue.</param>
    /// <param name="s">The HSV saturation.</param>
    /// <param name="v">The value.</param>
    /// <param name="expected">The expected HSL saturation.</param>
    /// <param name="l">The expected lightness.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(40D, 1D, 1D, 1D, 0.5D)]
    [Arguments(40D, 0.5D, 1D, 1D, 0.75D)]
    [Arguments(40D, 0D, 0.5D, 0D, 0.5D)]
    [Arguments(40D, 0D, 1D, Undefined, 1D)]
    [Arguments(40D, 1D, 0D, Undefined, 0D)]
    public async Task HsvToHsl_ConvertsKnownColors(double h, double s, double v, double expected, double l) =>
        await Assert.That(Round(ColorSpaceHelper.HsvToHsl(h, s, v))).IsEqualTo((h, expected, l));

    /// <summary>The hue stays, and black has no HSV saturation.</summary>
    /// <param name="h">The hue.</param>
    /// <param name="s">The HSL saturation.</param>
    /// <param name="l">The lightness.</param>
    /// <param name="expected">The expected HSV saturation.</param>
    /// <param name="v">The expected value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(40D, 1D, 0.5D, 1D, 1D)]
    [Arguments(40D, 1D, 0.75D, 0.5D, 1D)]
    [Arguments(40D, 0D, 0.5D, 0D, 0.5D)]
    [Arguments(40D, 1D, 1D, 0D, 1D)]
    [Arguments(40D, 1D, 0D, Undefined, 0D)]
    public async Task HslToHsv_ConvertsKnownColors(double h, double s, double l, double expected, double v) =>
        await Assert.That(Round(ColorSpaceHelper.HslToHsv(h, s, l))).IsEqualTo((h, expected, v));

    /// <summary>Removes rounding errors from three components.</summary>
    /// <param name="color">The converted components.</param>
    /// <returns>The components with nine decimals.</returns>
    private static (double First, double Second, double Third) Round(Tuple<double, double, double> color) =>
        (Math.Round(color.Item1, Decimals), Math.Round(color.Item2, Decimals), Math.Round(color.Item3, Decimals));
}
