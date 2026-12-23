// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that <see cref="ColorSpaceHelper"/> loses no color between the color models.</summary>
public sealed class ColorSpaceHelperPropertyTests
{
    /// <summary>The inputs to draw for each rule.</summary>
    private const int Iterations = 5_000;

    /// <summary>The largest accepted difference of a component from 0 to 1.</summary>
    private const double Tolerance = 1E-6;

    /// <summary>The largest accepted difference of a hue in degrees.</summary>
    private const double HueTolerance = 1E-3;

    /// <summary>The degrees in a circle.</summary>
    private const double Circle = 360D;

    /// <summary>The distance from black, white and gray, where a hue or a saturation has no meaning.</summary>
    private const double Margin = 0.01D;

    /// <summary>Colors with intensities from 0 to 1, including grays and colors of whole bytes.</summary>
    private static readonly Gen<(double Red, double Green, double Blue)> _rgb = Gen.OneOf(
        Gen.Select(Gen.Double[0D, 1D], Gen.Double[0D, 1D], Gen.Double[0D, 1D]),
        Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => (r / (double)byte.MaxValue, g / (double)byte.MaxValue, b / (double)byte.MaxValue)),
        Gen.Double[0D, 1D].Select(static level => (level, level, level)));

    /// <summary>A hue, a saturation, and a value or lightness that define a color.</summary>
    private static readonly Gen<(double Hue, double Saturation, double Level)> _hue =
        Gen.Select(Gen.Double[0D, Circle], Gen.Double[Margin, 1D], Gen.Double[Margin, 1D - Margin]);

    /// <summary>RGB survives the way through HSV and through HSL.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Rgb_SurvivesBothModels() =>
        await Assert.That(Check(_rgb, static color =>
        {
            var expected = Tuple.Create(color.Red, color.Green, color.Blue);
            var (hsvH, hsvS, hsvV) = ColorSpaceHelper.RgbToHsv(color.Red, color.Green, color.Blue);
            var (hslH, hslS, hslL) = ColorSpaceHelper.RgbToHsl(color.Red, color.Green, color.Blue);
            return AreClose(ColorSpaceHelper.HsvToRgb(hsvH, hsvS, hsvV), expected)
                && AreClose(ColorSpaceHelper.HslToRgb(hslH, hslS, hslL), expected);
        })).IsGreaterThan(0);

    /// <summary>HSV survives the way through RGB and through HSL.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Hsv_SurvivesBothModels() =>
        await Assert.That(Check(_hue, static color =>
        {
            var expected = Tuple.Create(color.Hue, color.Saturation, color.Level);
            var (r, g, b) = ColorSpaceHelper.HsvToRgb(color.Hue, color.Saturation, color.Level);
            var (h, s, l) = ColorSpaceHelper.HsvToHsl(color.Hue, color.Saturation, color.Level);
            return AreCloseHues(ColorSpaceHelper.RgbToHsv(r, g, b), expected)
                && AreCloseHues(ColorSpaceHelper.HslToHsv(h, s, l), expected);
        })).IsGreaterThan(0);

    /// <summary>HSL survives the way through RGB and through HSV.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Hsl_SurvivesBothModels() =>
        await Assert.That(Check(_hue, static color =>
        {
            var expected = Tuple.Create(color.Hue, color.Saturation, color.Level);
            var (r, g, b) = ColorSpaceHelper.HslToRgb(color.Hue, color.Saturation, color.Level);
            var (h, s, v) = ColorSpaceHelper.HslToHsv(color.Hue, color.Saturation, color.Level);
            return AreCloseHues(ColorSpaceHelper.RgbToHsl(r, g, b), expected)
                && AreCloseHues(ColorSpaceHelper.HsvToHsl(h, s, v), expected);
        })).IsGreaterThan(0);

    /// <summary>Every RGB color has a hue below a full circle, and components from 0 to 1, or the undefined marker.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task FromRgb_StaysInRange() =>
        await Assert.That(Check(_rgb, static color =>
            IsInRange(ColorSpaceHelper.RgbToHsv(color.Red, color.Green, color.Blue))
                && IsInRange(ColorSpaceHelper.RgbToHsl(color.Red, color.Green, color.Blue)))).IsGreaterThan(0);

    /// <summary>Checks a rule and counts the inputs. A broken rule throws with the smallest failing input.</summary>
    /// <typeparam name="T">The input type.</typeparam>
    /// <param name="inputs">The input generator.</param>
    /// <param name="rule">The rule.</param>
    /// <returns>The number of checked inputs.</returns>
    private static int Check<T>(Gen<T> inputs, Func<T, bool> rule)
    {
        var count = 0;
        inputs.Sample(
            input =>
            {
                _ = Interlocked.Increment(ref count);
                return rule(input);
            },
            iter: Iterations,
            threads: 1);
        return count;
    }

    /// <summary>Compares three components from 0 to 1.</summary>
    /// <param name="actual">The converted components.</param>
    /// <param name="expected">The original components.</param>
    /// <returns><see langword="true"/> when every component is close.</returns>
    private static bool AreClose(Tuple<double, double, double> actual, Tuple<double, double, double> expected) =>
        Math.Abs(actual.Item1 - expected.Item1) <= Tolerance
        && Math.Abs(actual.Item2 - expected.Item2) <= Tolerance
        && Math.Abs(actual.Item3 - expected.Item3) <= Tolerance;

    /// <summary>Compares a hue on the circle and two components from 0 to 1.</summary>
    /// <param name="actual">The converted components.</param>
    /// <param name="expected">The original components.</param>
    /// <returns><see langword="true"/> when every component is close.</returns>
    private static bool AreCloseHues(Tuple<double, double, double> actual, Tuple<double, double, double> expected)
    {
        var distance = Math.Abs(actual.Item1 - expected.Item1);
        return Math.Min(distance, Circle - distance) <= HueTolerance
            && Math.Abs(actual.Item2 - expected.Item2) <= Tolerance
            && Math.Abs(actual.Item3 - expected.Item3) <= Tolerance;
    }

    /// <summary>Checks the range of a hue and two components.</summary>
    /// <param name="color">The converted components.</param>
    /// <returns><see langword="true"/> when every component is in range or undefined.</returns>
    private static bool IsInRange(Tuple<double, double, double> color) =>
        color.Item1 is -1D or (>= 0D and <= Circle)
        && color.Item2 is -1D or (>= 0D and <= 1D + Tolerance)
        && color.Item3 is >= 0D and <= 1D;
}
