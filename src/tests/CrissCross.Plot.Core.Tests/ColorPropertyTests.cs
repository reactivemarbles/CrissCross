// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks colors survive each conversion, and that mixing stays between the two colors.</summary>
public sealed class ColorPropertyTests
{
    /// <summary>The number of equal parts in the color circle at which a pure color sits.</summary>
    private const float CircleParts = 6;

    /// <summary>Half of a color's strength.</summary>
    private const float Half = 0.5F;

    /// <summary>The channel value nearest to half.</summary>
    private const byte HalfChannel = 128;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-4;

    /// <summary>How many colors are made for each gray.</summary>
    private const int ColorsForEachGray = 4;

    /// <summary>Makes colors, including grays.</summary>
    private static readonly Gen<Color> _colors =
        from red in Gen.Byte
        from green in Gen.Byte
        from blue in Gen.Byte
        from alpha in Gen.Byte
        from isGray in Gen.Frequency((1, true), (ColorsForEachGray, false))
        select isGray ? new Color(red, red, red, alpha) : new Color(red, green, blue, alpha);

    /// <summary>Checks a color is unchanged by a trip through hue, saturation and luminance.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HueSaturationLuminance_RoundTrips()
    {
        var checks = PropertyCheck.Holds(_colors, static color =>
        {
            var (hue, saturation, luminance) = color.ToHSL();
            return Color.FromHSL(hue, saturation, luminance, (float)color.Opacity) == color
                && Color.FromHSL(hue + 1, saturation, luminance, (float)color.Opacity).A == color.A
                && Exactly.Same(color.Hue, hue)
                && Exactly.Same(color.Saturation, saturation)
                && Exactly.Same(color.Luminance, luminance);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the six pure colors, in the order they sit on the color circle.</summary>
    /// <param name="position">The position on the circle, in sixths.</param>
    /// <param name="hex">The color.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, "#FF0000")]
    [Arguments(1, "#FFFF00")]
    [Arguments(2, "#00FF00")]
    [Arguments(3, "#00FFFF")]
    [Arguments(4, "#0000FF")]
    [Arguments(5, "#FF00FF")]
    public async Task PureColors_SitRoundTheCircle(int position, string hex) =>
        await Assert.That(Color.FromHSL(position / CircleParts, 1, Half).ToHex()).IsEqualTo(hex);

    /// <summary>Checks black and gray keep the transparency asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorsWithNoHue_KeepTransparency()
    {
        await Assert.That(Color.FromHSL(0, 1, 0, Half)).IsEqualTo(new((byte)0, 0, 0, HalfChannel));
        await Assert.That(Color.FromHSL(0, 0, Half, Half)).IsEqualTo(new(HalfChannel, HalfChannel, HalfChannel, HalfChannel));
    }

    /// <summary>Checks a color is unchanged by each other form it can take.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherForms_RoundTrip()
    {
        var checks = PropertyCheck.Holds(_colors, static color =>
            Color.FromHex(color.ToHex()) == color
            && Color.FromHtml(color.ToStringRGBA()) == color
            && Color.FromHex(color.ToStringRGB()) == new Color(color.R, color.G, color.B)
            && Color.FromHex([color.ToHex()])[0] == color
            && Color.FromARGB(color.ARGB) == color
            && Color.FromARGB((int)color.ARGB) == color
            && Color.FromSKColor(color.ToSKColor()) == color
            && new Color(color.ToSKColor()) == color
            && Color.FromColor(color.ToSDColor()) == color
            && new Color(Color.ToColor(color)) == color
            && color.ToString().Contains(color.ToHex(), StringComparison.Ordinal));

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(Color.FromHex("not a color")).IsEqualTo(new((byte)0, 0, 0, 0));
    }

    /// <summary>Checks a mix moves evenly from one color to the other, and carries on past them until a channel is full or empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Mixes_MoveEvenlyBetweenTheirColors()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_colors, _colors, Gen.Double[-1, 1 + 1]), static input =>
        {
            var (first, second, fraction) = input;
            var mix = first.MixedWith(second, fraction);
            return IsMix(mix.R, first.R, second.R, fraction)
                && IsMix(mix.G, first.G, second.G, fraction)
                && IsMix(mix.B, first.B, second.B, fraction)
                && IsMix(mix.A, first.A, second.A, fraction)
                && first.MixedWith(second, 0) == first
                && first.MixedWith(second, 1) == second;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a list of mixes starts at one color and ends at the other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MixLists_StartAndEndAtTheirColors()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_colors, _colors, Gen.Int[1, byte.MaxValue]), static input =>
        {
            var (first, second, count) = input;
            var mixes = first.InterpolateArrayRgb(second, count);
            return mixes.Length == count && mixes[0] == first && (count == 1 || mixes[^1] == second);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(Color.InterpolateRgbArray(default, default, 0)).IsEmpty();
    }

    /// <summary>Checks lightening and darkening move every channel the right way and keep the transparency.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LighterAndDarker_AreOpposites()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_colors, Gen.Double[0, 1 + 1]), static input =>
        {
            var (color, amount) = input;
            var lighter = color.Lighten(amount);
            var darker = color.Darken(amount);
            return lighter.R >= color.R && lighter.G >= color.G && lighter.B >= color.B
                && darker.R <= color.R && darker.G <= color.G && darker.B <= color.B
                && lighter.A == color.A && darker.A == color.A
                && color.Darken(-amount) == lighter
                && (amount <= 0 || color.Lighten(-amount) == darker)
                && (amount < 1 || (lighter.ToStringRGB() == "#FFFFFF" && darker.ToStringRGB() == "#000000"));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each part of a color can be replaced alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplacedParts_LeaveTheOthers()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_colors, Gen.Byte), static input =>
        {
            var (color, part) = input;
            var share = part / (double)byte.MaxValue;
            var faded = color.WithAlpha(part);
            return color.WithRed(part) == new Color(part, color.G, color.B, color.A)
                && color.WithGreen(part) == new Color(color.R, part, color.B, color.A)
                && color.WithBlue(part) == new Color(color.R, color.G, part, color.A)
                && faded.A == part
                && Math.Abs(faded.R - color.R) <= 1
                && Math.Abs(color.WithAlpha(share).A - part) <= 1
                && Math.Abs(color.WithOpacity(share).A - part) <= 1
                && Math.Abs(color.WithLightness((float)share).Luminance - share) <= 1D / byte.MaxValue
                && color.InvertedHue().A == color.A;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a premultiplied color has each channel scaled by the transparency.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PremultipliedColors_ScaleEachChannel()
    {
        var checks = PropertyCheck.Holds(_colors, static color =>
        {
            var scaled = Color.FromARGB(color.PremultipliedARGB);
            return scaled.A == color.A
                && scaled.R == (int)((color.R * color.Opacity) + Tolerance)
                && scaled.G == (int)((color.G * color.Opacity) + Tolerance)
                && scaled.B == (int)((color.B * color.Opacity) + Tolerance);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(Color.RandomHue().Luminance).IsBetween(Half - (float)Tolerance, Half + (1F / byte.MaxValue));
        await Assert.That(Color.Gray(HalfChannel)).IsEqualTo(new(HalfChannel, HalfChannel, HalfChannel));
    }

    /// <summary>Checks a channel is a mix of two others, to within one step.</summary>
    /// <param name="value">The channel.</param>
    /// <param name="first">The channel at the start.</param>
    /// <param name="second">The channel at the end.</param>
    /// <param name="fraction">How far the mix is from the start to the end.</param>
    /// <returns>Whether it is the mix.</returns>
    private static bool IsMix(byte value, byte first, byte second, double fraction) =>
        Math.Abs(value - Math.Clamp(first + ((second - first) * fraction), 0, byte.MaxValue)) <= 1;
}
