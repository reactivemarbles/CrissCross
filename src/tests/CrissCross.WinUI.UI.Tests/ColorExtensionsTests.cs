// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the color models and adjustments of <see cref="ColorExtensions"/>.</summary>
public sealed class ColorExtensionsTests
{
    /// <summary>The opacity of the tested colors. No adjustment may change it.</summary>
    private const byte Alpha = 0x80;

    /// <summary>The distance allowed for a hue or a percentage.</summary>
    private const float Tolerance = 0.1F;

    /// <summary>A color has the documented hue, saturation and lightness.</summary>
    /// <param name="rgb">The color.</param>
    /// <param name="hue">The expected hue.</param>
    /// <param name="saturation">The expected saturation.</param>
    /// <param name="lightness">The expected lightness.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(new byte[] { 255, 0, 0 }, 0F, 100F, 50F)]
    [Arguments(new byte[] { 0, 255, 0 }, 120F, 100F, 50F)]
    [Arguments(new byte[] { 0, 0, 255 }, 240F, 100F, 50F)]
    [Arguments(new byte[] { 255, 0, 255 }, 300F, 100F, 50F)]
    [Arguments(new byte[] { 153, 51, 102 }, 330F, 50F, 40F)]
    [Arguments(new byte[] { 51, 102, 153 }, 210F, 50F, 40F)]
    [Arguments(new byte[] { 102, 153, 204 }, 210F, 50F, 60F)]
    [Arguments(new byte[] { 51, 51, 51 }, 0F, 0F, 20F)]
    [Arguments(new byte[] { 255, 255, 255 }, 0F, 0F, 100F)]
    [Arguments(new byte[] { 0, 0, 0 }, 0F, 0F, 0F)]
    public async Task ToHsl_DescribesTheColor(byte[] rgb, float hue, float saturation, float lightness)
    {
        var actual = Create(rgb).ToHsl();

        await Assert.That(actual.Hue).IsEqualTo(hue).Within(Tolerance);
        await Assert.That(actual.Saturation).IsEqualTo(saturation).Within(Tolerance);
        await Assert.That(actual.Lightness).IsEqualTo(lightness).Within(Tolerance);
        await Assert.That(Create(rgb).GetLuminance()).IsEqualTo(lightness).Within(Tolerance);
    }

    /// <summary>A color has the documented hue, saturation and brightness.</summary>
    /// <param name="rgb">The color.</param>
    /// <param name="hue">The expected hue.</param>
    /// <param name="saturation">The expected saturation.</param>
    /// <param name="brightness">The expected brightness.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(new byte[] { 255, 0, 0 }, 0F, 100F, 100F)]
    [Arguments(new byte[] { 0, 255, 0 }, 120F, 100F, 100F)]
    [Arguments(new byte[] { 255, 0, 255 }, 300F, 100F, 100F)]
    [Arguments(new byte[] { 153, 51, 102 }, 330F, 66.67F, 60F)]
    [Arguments(new byte[] { 51, 102, 153 }, 210F, 66.67F, 60F)]
    [Arguments(new byte[] { 51, 51, 51 }, 0F, 0F, 20F)]
    [Arguments(new byte[] { 0, 0, 0 }, 0F, 0F, 0F)]
    public async Task ToHsv_DescribesTheColor(byte[] rgb, float hue, float saturation, float brightness)
    {
        var color = Create(rgb);

        await Assert.That(color.GetHue()).IsEqualTo(hue).Within(Tolerance);
        await Assert.That(color.GetSaturation()).IsEqualTo(saturation).Within(Tolerance);
        await Assert.That(color.GetBrightness()).IsEqualTo(brightness).Within(Tolerance);
    }

    /// <summary>A lightness change keeps the hue, also for reds beyond 300 degrees and for grays.</summary>
    /// <param name="rgb">The color.</param>
    /// <param name="factor">The change.</param>
    /// <param name="expected">The expected color.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(new byte[] { 51, 102, 153 }, 20F, new byte[] { 102, 153, 204 })]
    [Arguments(new byte[] { 153, 51, 102 }, 20F, new byte[] { 204, 102, 153 })]
    [Arguments(new byte[] { 51, 51, 51 }, 20F, new byte[] { 102, 102, 102 })]
    [Arguments(new byte[] { 51, 102, 153 }, 100F, new byte[] { 255, 255, 255 })]
    [Arguments(new byte[] { 51, 102, 153 }, -100F, new byte[] { 0, 0, 0 })]
    public async Task UpdateLuminance_ChangesTheLightness(byte[] rgb, float factor, byte[] expected) =>
        await Assert.That(IsNear(Create(rgb).UpdateLuminance(factor), Create(expected))).IsTrue();

    /// <summary>A saturation change moves a color towards or away from the gray of the same lightness.</summary>
    /// <param name="rgb">The color.</param>
    /// <param name="factor">The change.</param>
    /// <param name="expected">The expected color.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(new byte[] { 51, 102, 153 }, -100F, new byte[] { 102, 102, 102 })]
    [Arguments(new byte[] { 51, 102, 153 }, 100F, new byte[] { 0, 102, 204 })]
    public async Task UpdateSaturation_KeepsTheLightness(byte[] rgb, float factor, byte[] expected) =>
        await Assert.That(IsNear(Create(rgb).UpdateSaturation(factor), Create(expected))).IsTrue();

    /// <summary>A brightness change scales all channels.</summary>
    /// <param name="rgb">The color.</param>
    /// <param name="factor">The change.</param>
    /// <param name="expected">The expected color.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(new byte[] { 51, 102, 153 }, 20F, new byte[] { 68, 136, 204 })]
    [Arguments(new byte[] { 51, 102, 153 }, 100F, new byte[] { 85, 170, 255 })]
    [Arguments(new byte[] { 51, 102, 153 }, -100F, new byte[] { 0, 0, 0 })]
    [Arguments(new byte[] { 51, 51, 51 }, 20F, new byte[] { 102, 102, 102 })]
    public async Task UpdateBrightness_ScalesTheChannels(byte[] rgb, float factor, byte[] expected)
    {
        var color = Create(rgb);

        await Assert.That(IsNear(color.UpdateBrightness(factor), Create(expected))).IsTrue();
        await Assert.That(IsNear(color.Update(factor), Create(expected))).IsTrue();
    }

    /// <summary>The changes are applied one after the other: brightness and saturation, then lightness.</summary>
    /// <param name="brightness">The brightness change.</param>
    /// <param name="saturation">The saturation change.</param>
    /// <param name="luminance">The lightness change.</param>
    /// <param name="expected">The expected color.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0F, 0F, 0F, new byte[] { 51, 102, 153 })]
    [Arguments(0F, -100F, 0F, new byte[] { 153, 153, 153 })]
    [Arguments(0F, -100F, 20F, new byte[] { 204, 204, 204 })]
    [Arguments(0F, 0F, 20F, new byte[] { 102, 153, 204 })]
    public async Task Update_CombinesTheChanges(float brightness, float saturation, float luminance, byte[] expected)
    {
        byte[] rgb = [51, 102, 153];

        await Assert.That(IsNear(Create(rgb).Update(brightness, saturation, luminance), Create(expected))).IsTrue();
    }

    /// <summary>A change of more than 100 points is refused.</summary>
    /// <param name="factor">The change.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(100.5F)]
    [Arguments(-100.5F)]
    public async Task Updates_OutsideTheRange_Throw(float factor)
    {
        var color = Create([0, 0, 0]);

        await Assert.That(() => color.UpdateLuminance(factor)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => color.UpdateSaturation(factor)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => color.UpdateBrightness(factor)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => color.Update(factor)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => color.Update(0F, factor)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => color.Update(0F, 0F, factor)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Creates a half transparent color.</summary>
    /// <param name="rgb">The red, green and blue part.</param>
    /// <returns>The color.</returns>
    private static Color Create(byte[] rgb) =>
        rgb is [var red, var green, var blue] ? Color.FromArgb(Alpha, red, green, blue) : default;

    /// <summary>Compares two colors, and allows one step for rounding in each channel.</summary>
    /// <param name="first">The first color.</param>
    /// <param name="second">The second color.</param>
    /// <returns><see langword="true"/> if the colors look the same.</returns>
    private static bool IsNear(Color first, Color second) =>
        first.A == second.A
        && Math.Abs(first.R - second.R) <= 1
        && Math.Abs(first.G - second.G) <= 1
        && Math.Abs(first.B - second.B) <= 1;
}
