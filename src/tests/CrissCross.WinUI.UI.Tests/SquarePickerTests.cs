// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="SquarePicker"/> maps colors to positions.</summary>
public sealed class SquarePickerTests
{
    /// <summary>The largest accepted difference.</summary>
    private const double Tolerance = 1E-9;

    /// <summary>The scale between a component and a position.</summary>
    private const double Scale = 100D;

    /// <summary>The opacity of the tested color.</summary>
    private const double Opacity = 0.4D;

    /// <summary>The hue of the tested color.</summary>
    private const double Hue = 120D;

    /// <summary>The square shows the saturation, and the value or the lightness, of the color model.</summary>
    /// <param name="type">The color model.</param>
    /// <param name="x">The expected horizontal position.</param>
    /// <param name="y">The expected vertical position.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(PickerType.HSV, 50D, 80D)]
    [Arguments(PickerType.HSL, 50D, 60D)]
    public async Task GetSquare_FollowsTheColorModel(PickerType type, double x, double y)
    {
        // Red 0.4, green 0.8 and blue 0.4: value 0.8 with saturation 0.4 / 0.8, and lightness 0.6 with saturation 0.4 / 0.8.
        var (actualX, actualY) = SquarePicker.GetSquare(CreateColor(), type);

        await Assert.That(actualX).IsEqualTo(x).Within(Tolerance);
        await Assert.That(actualY).IsEqualTo(y).Within(Tolerance);
    }

    /// <summary>A move changes only the components of the square.</summary>
    /// <param name="type">The color model.</param>
    /// <param name="x">The new horizontal position.</param>
    /// <param name="y">The new vertical position.</param>
    /// <param name="red">The expected red intensity.</param>
    /// <param name="green">The expected green intensity.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(PickerType.HSV, 100D, 50D, 0D, 0.5D)]
    [Arguments(PickerType.HSV, 0D, 80D, 0.8D, 0.8D)]
    [Arguments(PickerType.HSV, 50D, 0D, 0D, 0D)]
    [Arguments(PickerType.HSL, 100D, 50D, 0D, 1D)]
    [Arguments(PickerType.HSL, 50D, 100D, 1D, 1D)]
    [Arguments(PickerType.HSL, 0D, 60D, 0.6D, 0.6D)]
    public async Task WithSquare_MovesTheColor(PickerType type, double x, double y, double red, double green)
    {
        var moved = SquarePicker.WithSquare(CreateColor(), type, x, y);

        var (movedX, movedY) = SquarePicker.GetSquare(moved, type);
        await Assert.That(movedX).IsEqualTo(x).Within(Tolerance);
        await Assert.That(movedY).IsEqualTo(y).Within(Tolerance);
        await Assert.That(moved.RGB_R).IsEqualTo(red).Within(Tolerance);
        await Assert.That(moved.RGB_G).IsEqualTo(green).Within(Tolerance);
        await Assert.That(moved.RGB_B).IsEqualTo(red).Within(Tolerance);
        await Assert.That(moved.HSV_H).IsEqualTo(Hue).Within(Tolerance);
        await Assert.That(moved.A).IsEqualTo(Opacity);
    }

    /// <summary>A position that is already right leaves the color exactly as it is.</summary>
    /// <param name="type">The color model.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(PickerType.HSV)]
    [Arguments(PickerType.HSL)]
    public async Task WithSquare_AtTheSamePosition_KeepsTheColor(PickerType type)
    {
        var color = CreateColor();
        var (x, y) = SquarePicker.GetSquare(color, type);

        var moved = SquarePicker.WithSquare(color, type, x, y);

        await Assert.That(moved.RGB_R).IsEqualTo(color.RGB_R).Within(Tolerance);
        await Assert.That(moved.RGB_G).IsEqualTo(color.RGB_G).Within(Tolerance);
        await Assert.That(moved.HSV_S * Scale).IsEqualTo(color.HSV_S * Scale).Within(Tolerance);
        await Assert.That(moved.HSL_S * Scale).IsEqualTo(color.HSL_S * Scale).Within(Tolerance);
    }

    /// <summary>Creates a light green color.</summary>
    /// <returns>The color.</returns>
    private static ColorState CreateColor()
    {
        const double low = 0.4D;
        const double high = 0.8D;
        var color = default(ColorState);
        color.SetARGB(Opacity, low, high, low);
        return color;
    }
}
