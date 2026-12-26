// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the channels of <see cref="ColorPicker"/>.</summary>
public sealed class ColorPickerTests
{
    /// <summary>A channel stays from 0 to 255 without rounding.</summary>
    /// <param name="value">The proposed value.</param>
    /// <param name="expected">The expected value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(-0.5D, 0D)]
    [Arguments(0D, 0D)]
    [Arguments(127.4D, 127.4D)]
    [Arguments(255D, 255D)]
    [Arguments(255.1D, 255D)]
    [Arguments(double.NegativeInfinity, 0D)]
    [Arguments(double.PositiveInfinity, 255D)]
    [Arguments(double.NaN, 0D)]
    public async Task ClampChannel_KeepsTheValueInRange(double value, double expected) =>
        await Assert.That(ColorPicker.ClampChannel(value)).IsEqualTo(expected);

    /// <summary>Each channel goes to its own place as the nearest whole number.</summary>
    /// <param name="a">The opacity.</param>
    /// <param name="r">The red channel.</param>
    /// <param name="g">The green channel.</param>
    /// <param name="b">The blue channel.</param>
    /// <param name="expected">The expected color as hexadecimal text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(254.6D, 1.4D, 2.6D, 3D, "#FF010303")]
    [Arguments(0D, 10D, 20D, 30D, "#000A141E")]
    public async Task BuildColor_RoundsTheChannels(double a, double r, double g, double b, string expected) =>
        await Assert.That(ColorPicker.BuildColor(a, r, g, b).ToString()).IsEqualTo(expected);

    /// <summary>The channels and the selected color follow each other.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SelectedColor_FollowsTheChannels()
    {
        var (built, channel) = await WinUiThread.Run(static () =>
        {
            var picker = new ColorPicker { R = double.MaxValue };
            var color = picker.SelectedColor;
            picker.SelectedColor = Color.FromArgb(byte.MaxValue, 1, 0, 0);
            return (color, picker.R);
        });

        await Assert.That(built).IsEqualTo(Color.FromArgb(byte.MaxValue, byte.MaxValue, 0, 0));
        await Assert.That(channel).IsEqualTo(1D);
    }
}
