// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the color picker's conversions against the published HSV and HSL formulas.</summary>
public sealed class ColorStatePropertyTests
{
    /// <summary>The degrees in a full turn of the color wheel.</summary>
    private const double FullTurn = 360;

    /// <summary>The largest rounding difference allowed.</summary>
    private const double Tolerance = 1E-6;

    /// <summary>The number of channels that can be edited.</summary>
    private const int ChannelCount = 9;

    /// <summary>The most edits made in a row.</summary>
    private const int MaximumEdits = 12;

    /// <summary>The offsets of red, green and blue in the HSV formula.</summary>
    private static readonly double[] HsvOffsets = [5, 3, 1];

    /// <summary>The offsets of red, green and blue in the HSL formula.</summary>
    private static readonly double[] HslOffsets = [0, 8, 4];

    /// <summary>Makes a channel from 0 to 1, often at an end or in the middle.</summary>
    private static readonly Gen<double> Channel = Gen.Frequency((1, Gen.OneOf(0D, 1D, 0.5)), (2, Gen.Double.Unit));

    /// <summary>Makes a hue in degrees, often where two sectors of the wheel meet, both ends included.</summary>
    private static readonly Gen<double> Hue = Gen.Frequency((1, Gen.OneOf(0D, 60D, 120D, 180D, 240D, 300D, FullTurn)), (2, Gen.Double[0, FullTurn]));

    /// <summary>Checks HSV and HSL colors convert to the red, green and blue the formulas give.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HueColors_MatchThePublishedFormulas() =>
        await Assert.That(static () => Gen.Select(Hue, Channel, Channel).Sample(static (hue, saturation, level) =>
            AreClose(ColorSpaceHelper.HsvToRgb(hue, saturation, level), HsvFormula(hue, saturation, level))
            && AreClose(ColorSpaceHelper.HslToRgb(hue, saturation, level), HslFormula(hue, saturation, level)))).ThrowsNothing();

    /// <summary>Checks a color turned into HSV or HSL gives the same color back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RgbColors_SurviveARoundTrip() =>
        await Assert.That(static () => Gen.Select(Channel, Channel, Channel).Sample(static (red, green, blue) =>
        {
            var state = CreateState();
            state.SetARGB(1, red, green, blue);
            return AreClose(HsvFormula(state.HSV_H, state.HSV_S, state.HSV_V), (red, green, blue))
                && AreClose(HslFormula(state.HSL_H, state.HSL_S, state.HSL_L), (red, green, blue));
        })).ThrowsNothing();

    /// <summary>Checks the three descriptions of a color always agree, whichever channel was edited last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Edits_KeepEveryDescriptionInStep() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, ChannelCount - 1], Channel).Array[1, MaximumEdits].Sample(static edits =>
        {
            var state = CreateState();
            foreach (var (channel, value) in edits)
            {
                var written = Edit(state, channel, value);
                var color = (state.RGB_R, state.RGB_G, state.RGB_B);
                if (!Exactly.Same(written.Read, written.Expected)
                    || !AreClose(HsvFormula(state.HSV_H, state.HSV_S, state.HSV_V), color)
                    || !AreClose(HslFormula(state.HSL_H, state.HSL_S, state.HSL_L), color))
                {
                    return false;
                }
            }

            return true;
        })).ThrowsNothing();

    /// <summary>Checks the hue is remembered while a color is gray or black, so the picker does not jump to red.</summary>
    /// <param name="level">The gray level.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(0.5)]
    [Arguments(1)]
    public async Task Gray_KeepsTheLastHue(double level)
    {
        const double blue = 240;
        const double half = 0.5;
        var state = CreateState();
        state.SetARGB(half, 0, 0, 1);

        state.SetARGB(half, level, level, level);

        await Assert.That(state.A).IsEqualTo(half);
        await Assert.That(state.HSV_H).IsEqualTo(blue);
        await Assert.That(state.HSL_H).IsEqualTo(blue);
    }

    /// <summary>Creates a white color.</summary>
    /// <returns>The color.</returns>
    private static ColorState CreateState() => new(new(1, 1, 1), 1, new(0, 0, 1), new(0, 0, 1));

    /// <summary>Edits one channel.</summary>
    /// <param name="state">The color to edit.</param>
    /// <param name="channel">The channel's position.</param>
    /// <param name="value">The new value, from 0 to 1. It is scaled to degrees for a hue.</param>
    /// <returns>The value read back and the value that was set.</returns>
    private static (double Read, double Expected) Edit(ColorState state, int channel, double value)
    {
        (Func<double> Read, Action<double> Write, double Scale)[] channels =
        [
            (() => state.RGB_R, set => state.RGB_R = set, 1),
            (() => state.RGB_G, set => state.RGB_G = set, 1),
            (() => state.RGB_B, set => state.RGB_B = set, 1),
            (() => state.HSV_H, set => state.HSV_H = set, FullTurn),
            (() => state.HSV_S, set => state.HSV_S = set, 1),
            (() => state.HSV_V, set => state.HSV_V = set, 1),
            (() => state.HSL_H, set => state.HSL_H = set, FullTurn),
            (() => state.HSL_S, set => state.HSL_S = set, 1),
            (() => state.HSL_L, set => state.HSL_L = set, 1),
        ];
        var (read, write, scale) = channels[channel];
        write(value * scale);
        return (read(), value * scale);
    }

    /// <summary>Works out a color with the HSV formula.</summary>
    /// <param name="hue">The hue in degrees.</param>
    /// <param name="saturation">The saturation.</param>
    /// <param name="value">The value.</param>
    /// <returns>The red, green and blue channels.</returns>
    private static (double Red, double Green, double Blue) HsvFormula(double hue, double saturation, double value)
    {
        const double sectorDegrees = 60;
        const double sectors = 6;
        const double plateau = 4;
        var channels = Array.ConvertAll(HsvOffsets, offset =>
        {
            var position = (offset + (hue / sectorDegrees)) % sectors;
            return value - (value * saturation * Math.Clamp(Math.Min(position, plateau - position), 0, 1));
        });
        return (channels[0], channels[1], channels[^1]);
    }

    /// <summary>Works out a color with the HSL formula.</summary>
    /// <param name="hue">The hue in degrees.</param>
    /// <param name="saturation">The saturation.</param>
    /// <param name="lightness">The lightness.</param>
    /// <returns>The red, green and blue channels.</returns>
    private static (double Red, double Green, double Blue) HslFormula(double hue, double saturation, double lightness)
    {
        const double stepDegrees = 30;
        const double steps = 12;
        const double rise = 3;
        const double fall = 9;
        var reach = saturation * Math.Min(lightness, 1 - lightness);
        var channels = Array.ConvertAll(HslOffsets, offset =>
        {
            var position = (offset + (hue / stepDegrees)) % steps;
            return lightness - (reach * Math.Clamp(Math.Min(position - rise, fall - position), -1, 1));
        });
        return (channels[0], channels[1], channels[^1]);
    }

    /// <summary>Checks two colors match apart from rounding.</summary>
    /// <param name="left">The first color.</param>
    /// <param name="right">The second color.</param>
    /// <returns><see langword="true"/> when every channel matches.</returns>
    private static bool AreClose((double Red, double Green, double Blue) left, (double Red, double Green, double Blue) right) =>
        Math.Abs(left.Red - right.Red) < Tolerance && Math.Abs(left.Green - right.Green) < Tolerance && Math.Abs(left.Blue - right.Blue) < Tolerance;
}
