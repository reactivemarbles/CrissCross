// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Controls;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Border = Avalonia.Controls.Border;
using Slider = Avalonia.Controls.Slider;
using TextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the parts of the color picker and the hue slider always show the same color.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ColorPickerPropertyTests
{
    /// <summary>The number of ways a color can be set.</summary>
    private const int Ways = 3;

    /// <summary>The largest hue.</summary>
    private const double FullTurn = 360;

    /// <summary>The hue of pure green.</summary>
    private const double GreenHue = 120;

    /// <summary>The hue of pure blue.</summary>
    private const double BlueHue = 240;

    /// <summary>The hues given to the slider, some of them outside the color wheel.</summary>
    private static readonly Gen<double> Hues = Gen.Frequency((1, Gen.OneOf(0D, 60, 120, 180, 240, 300, 360)), (4, Gen.Double[-90, 450]));

    /// <summary>Checks the sliders, the text and the properties agree, however the color is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickerParts_ShowTheSameColor()
    {
        var picker = new ColorPicker();
        using var host = new ControlHost(picker);
        Slider[] sliders = [host.Find<Slider>("PART_RedSlider"), host.Find<Slider>("PART_GreenSlider"), host.Find<Slider>("PART_BlueSlider"), host.Find<Slider>("PART_AlphaSlider")];
        var text = host.Find<TextBox>("PART_HexTextBox");
        var preview = host.Find<Border>("PART_ColorPreview");
        Gen.Select(Gen.Byte.Array[4], Gen.Int[0, Ways - 1], Gen.Bool).Sample(
            (channels, way, isAlphaEnabled) =>
            {
                var color = Color.FromArgb(channels[3], channels[0], channels[1], channels[2]);
                picker.IsAlphaEnabled = isAlphaEnabled;
                SetColor(picker, sliders, color, way);
                var hex = isAlphaEnabled ? $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}" : $"#{color.R:X2}{color.G:X2}{color.B:X2}";
                return picker.Color == color
                    && Color.FromArgb(picker.Alpha, picker.Red, picker.Green, picker.Blue) == color
                    && Array.ConvertAll(sliders, static slider => (int)slider.Value).AsSpan().SequenceEqual(Array.ConvertAll(channels, static channel => (int)channel))
                    && picker.HexValue == hex
                    && text.Text == hex
                    && ((ISolidColorBrush)preview.Background!).Color == color;
            },
            threads: 1);
        await Assert.That(text.Text).IsEqualTo(picker.HexValue);
    }

    /// <summary>Checks the hue slider keeps its value, hue and color together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HueSlider_ShowsTheColorOfItsHue()
    {
        var slider = new HueSlider();
        Gen.Select(Hues, Gen.Bool).Sample(
            (hue, isValue) =>
            {
                if (isValue)
                {
                    slider.Value = hue;
                }
                else
                {
                    slider.SelectedHue = hue;
                }

                var expected = Math.Clamp(hue, 0, slider.Maximum);
                return Exactly.Same(slider.Value, expected)
                    && Exactly.Same(slider.SelectedHue, expected)
                    && slider.SelectedColor.A == byte.MaxValue
                    && IsNearest(slider.SelectedColor.R, expected, 0)
                    && IsNearest(slider.SelectedColor.G, expected, GreenHue)
                    && IsNearest(slider.SelectedColor.B, expected, BlueHue);
            },
            print: static sample => string.Create(CultureInfo.InvariantCulture, $"{sample.Item1} {sample.Item2}"),
            threads: 1);
        await Assert.That(slider.Maximum).IsEqualTo(FullTurn);
    }

    /// <summary>Checks a channel is a nearest whole number to its place on the color wheel. It is full within 60 degrees of its own hue and fades out over the next 60.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="hue">The hue of the color.</param>
    /// <param name="ownHue">The hue where only this channel is lit.</param>
    /// <returns>Whether the channel is right. Halves may round either way.</returns>
    private static bool IsNearest(byte channel, double hue, double ownHue)
    {
        const double fadeDegrees = 60;
        const double halfStep = 0.500001;
        var turn = Math.Abs(hue - ownHue);
        var distance = Math.Min(turn, FullTurn - turn);
        var strength = Math.Clamp(((fadeDegrees + fadeDegrees) - distance) / fadeDegrees, 0, 1);
        return Math.Abs(channel - (strength * byte.MaxValue)) <= halfStep;
    }

    /// <summary>Sets the color through the property, its channels or the sliders.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="sliders">The red, green, blue and alpha sliders.</param>
    /// <param name="color">The color.</param>
    /// <param name="way">Which way to use.</param>
    private static void SetColor(ColorPicker picker, Slider[] sliders, Color color, int way)
    {
        if (way == 0)
        {
            picker.Color = color;
        }
        else if (way == 1)
        {
            picker.Red = color.R;
            picker.Green = color.G;
            picker.Blue = color.B;
            picker.Alpha = color.A;
        }
        else
        {
            byte[] channels = [color.R, color.G, color.B, color.A];
            for (var index = 0; index < channels.Length; index++)
            {
                sliders[index].Value = channels[index];
            }
        }
    }
}
