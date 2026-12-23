// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the color, the sliders and the text of a color selector always agree.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ColorSelectorPropertyTests
{
    /// <summary>The degrees in the color wheel.</summary>
    private const double FullCircle = 360;

    /// <summary>The degrees between two neighboring main colors.</summary>
    private const double Sector = 60;

    /// <summary>The largest difference of a channel from rounding.</summary>
    private const double Rounding = 0.5001;

    /// <summary>The number of colors to try.</summary>
    private const int Iterations = 1000;

    /// <summary>Checks the sliders give the color of the HSV formula, rounded to the nearest channel value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Sliders_GiveTheColor()
    {
        var fraction = Gen.OneOf(Gen.OneOf(0D, 1D), Gen.Double.Unit);
        var hue = Gen.OneOf(Gen.Int[0, (int)(FullCircle / Sector)].Select(static sector => sector * Sector), Gen.Double[0, FullCircle]);
        await Assert.That(() => Gen.Select(hue, fraction, fraction, fraction).Sample(
            static (hue, saturation, brightness, alpha) =>
            {
                var selector = new ColorSelector { Hue = hue, Saturation = saturation, Brightness = brightness, Alpha = alpha };
                return IsNear(selector.SelectedColor, hue, saturation, brightness, alpha) && IsNear(selector.HueColor, hue, 1, 1, 1);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();
    }

    /// <summary>Checks a color is kept exactly, and moves the sliders to positions that give it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Color_MovesTheSliders()
    {
        var channel = Gen.OneOf(Gen.OneOf(byte.MinValue, byte.MaxValue), Gen.Byte);
        await Assert.That(() => Gen.Select(channel, channel, channel, channel, Color.FromArgb).Sample(
            static color =>
            {
                var selector = new ColorSelector { SelectedColor = color };
                return selector.SelectedColor == color && IsNear(color, selector.Hue, selector.Saturation, selector.Brightness, selector.Alpha);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();
    }

    /// <summary>Checks a gray keeps the hue, and black keeps the saturation too, so the sliders do not jump.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Gray_KeepsTheHue()
    {
        const double chosen = 0.5;
        var selector = new ColorSelector { Hue = Sector, Saturation = chosen };
        selector.SelectedColor = Colors.Black;
        await Assert.That((selector.Hue, selector.Saturation, selector.Brightness)).IsEqualTo((Sector, chosen, 0D));
        selector.SelectedColor = Colors.White;
        await Assert.That((selector.Hue, selector.Saturation, selector.Brightness)).IsEqualTo((Sector, 0D, 1D));
        await Assert.That(selector.HueColor).IsEqualTo(Colors.Yellow);
    }

    /// <summary>Checks a typed color stays when another slider moves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedColor_MovesTheSliders()
    {
        var selector = new ColorSelector();
        using var host = new ControlHost(selector);
        HexColorTextBox? text = null;
        foreach (var visual in global::Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(selector))
        {
            text ??= visual as HexColorTextBox;
        }

        text!.Text = "#0000FF";
        await Assert.That(selector.SelectedColor).IsEqualTo(Colors.Blue);
        host.Find<AlphaSlider>("PART_AlphaSlider").Value = 0;
        await Assert.That(selector.SelectedColor).IsEqualTo(Color.FromArgb(0, 0, 0, byte.MaxValue));
        await Assert.That(text.Color).IsEqualTo(selector.SelectedColor);
    }

    /// <summary>Checks a color against the HSV formula with one line per channel.</summary>
    /// <param name="color">The color.</param>
    /// <param name="hue">The hue.</param>
    /// <param name="saturation">The saturation.</param>
    /// <param name="brightness">The brightness.</param>
    /// <param name="alpha">The alpha.</param>
    /// <returns><see langword="true"/> when every channel is the nearest value.</returns>
    private static bool IsNear(Color color, double hue, double saturation, double brightness, double alpha)
    {
        const double red = 5;
        const double green = 3;
        const double blue = 1;
        return Math.Abs(color.R - GetChannel(red)) <= Rounding
            && Math.Abs(color.G - GetChannel(green)) <= Rounding
            && Math.Abs(color.B - GetChannel(blue)) <= Rounding
            && Math.Abs(color.A - (alpha * byte.MaxValue)) <= Rounding;

        double GetChannel(double offset)
        {
            const double sectors = FullCircle / Sector;
            const double fall = 4;
            var position = (offset + (hue / Sector)) % sectors;
            return byte.MaxValue * brightness * (1 - (saturation * Math.Clamp(Math.Min(position, fall - position), 0, 1)));
        }
    }
}
