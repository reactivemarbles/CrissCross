// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that <see cref="ColorExtensions"/> converts every color to both color models and back.</summary>
public sealed class ColorExtensionsPropertyTests
{
    /// <summary>The largest percentage, with room for rounding.</summary>
    private const float MaximumPercentage = 100.001F;

    /// <summary>The angle of a full turn.</summary>
    private const float FullTurn = 360F;

    /// <summary>Generates colors, with many equal, black and white channels among them.</summary>
    private static readonly Gen<Color> Colors = Gen.Select(
        Gen.Byte,
        Gen.OneOf(Gen.Byte, Gen.Const((byte)0), Gen.Const(byte.MaxValue)),
        Gen.OneOf(Gen.Byte, Gen.Const((byte)0), Gen.Const(byte.MaxValue)),
        Gen.OneOf(Gen.Byte, Gen.Const((byte)0), Gen.Const(byte.MaxValue)),
        Color.FromArgb);

    /// <summary>Hue, saturation and lightness are in range and give the color back.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ToHsl_GivesTheColorBack() =>
        await Assert.That(static () => Colors.Sample(
            static color =>
            {
                var (hue, saturation, lightness) = color.ToHsl();
                return IsInRange(hue, saturation, lightness) && IsNear(color, hue.FromHslToRgb(saturation, lightness));
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Hue, saturation and brightness are in range and give the color back.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ToHsv_GivesTheColorBack() =>
        await Assert.That(static () => Colors.Sample(
            static color =>
            {
                var (hue, saturation, brightness) = color.ToHsv();
                return IsInRange(hue, saturation, brightness) && IsNear(color, hue.FromHsvToRgb(saturation, brightness));
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the range of a hue and two percentages.</summary>
    /// <param name="hue">The hue.</param>
    /// <param name="first">The first percentage.</param>
    /// <param name="second">The second percentage.</param>
    /// <returns><see langword="true"/> if all are in range.</returns>
    private static bool IsInRange(float hue, float first, float second) =>
        hue is >= 0F and <= FullTurn && first is >= 0F and <= MaximumPercentage && second is >= 0F and <= MaximumPercentage;

    /// <summary>Compares a color with three channels, and allows one step for rounding in each.</summary>
    /// <param name="color">The color.</param>
    /// <param name="channels">The channels.</param>
    /// <returns><see langword="true"/> if they look the same.</returns>
    private static bool IsNear(Color color, (int R, int G, int B) channels) =>
        Math.Abs(color.R - channels.R) <= 1 && Math.Abs(color.G - channels.G) <= 1 && Math.Abs(color.B - channels.B) <= 1;
}
