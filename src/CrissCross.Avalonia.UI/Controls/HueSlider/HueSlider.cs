// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A slider for selecting a hue from 0 to 360 degrees. A hue is a position on the colour wheel.</summary>
[System.Diagnostics.DebuggerDisplay("HueSlider: {SelectedHue}")]
public class HueSlider : RangeBase
{
    /// <summary>Identifies the <see cref="SelectedHue"/> styled property.</summary>
    public static readonly StyledProperty<double> SelectedHueProperty =
        AvaloniaProperty.Register<HueSlider, double>(nameof(SelectedHue), 0.0);

    /// <summary>Identifies the <see cref="SelectedColor"/> styled property.</summary>
    public static readonly StyledProperty<Color> SelectedColorProperty =
        AvaloniaProperty.Register<HueSlider, Color>(nameof(SelectedColor), Colors.Red);

    /// <summary>
    /// Initializes static members of the <see cref="HueSlider"/> class.
    /// It sets the default range to 0 to 360 and keeps the value, hue and colour in step.
    /// </summary>
    static HueSlider()
    {
        const double hueDegrees = 360.0;

        MinimumProperty.OverrideDefaultValue<HueSlider>(0.0);
        MaximumProperty.OverrideDefaultValue<HueSlider>(hueDegrees);
        _ = ValueProperty.Changed.AddClassHandler<HueSlider>(static (x, _) => x.OnValueChanged());
        _ = SelectedHueProperty.Changed.AddClassHandler<HueSlider>(static (x, e) => x.OnSelectedHueChanged(e));
    }

    /// <summary>
    /// Gets or sets the selected hue, in degrees from 0 to 360. The default is 0.
    /// It stays in step with the slider value, so the slider limits also apply to it.
    /// </summary>
    public double SelectedHue
    {
        get => GetValue(SelectedHueProperty);
        set => SetValue(SelectedHueProperty, value);
    }

    /// <summary>
    /// Gets or sets the colour for the selected hue, at full saturation and half lightness. The default is red.
    /// The control updates it when the hue changes. Setting it does not change the hue.
    /// </summary>
    public Color SelectedColor
    {
        get => GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    /// <summary>Converts a hue, saturation and lightness (HSL) colour to a red, green and blue (RGB) colour.</summary>
    /// <param name="h">The hue, in degrees from 0 to 360.</param>
    /// <param name="s">The saturation, from 0 to 1.</param>
    /// <param name="l">The lightness, from 0 to 1.</param>
    /// <returns>The matching opaque colour.</returns>
    private static Color HslToRgb(double h, double s, double l)
    {
        const double halfScale = 0.5;
        const double doubleScale = 2.0;
        const double complementaryHueOffset = 120.0;
        const double byteChannelScale = byte.MaxValue;

        double r;
        double g;
        double b;

        if (s == 0)
        {
            r = l;
            g = l;
            b = l;
        }
        else
        {
            var q = l < halfScale ? l * (1 + s) : l + s - (l * s);
            var p = (doubleScale * l) - q;
            r = HueToRgb(p, q, h + complementaryHueOffset);
            g = HueToRgb(p, q, h);
            b = HueToRgb(p, q, h - complementaryHueOffset);
        }

        return Color.FromRgb((byte)(r * byteChannelScale), (byte)(g * byteChannelScale), (byte)(b * byteChannelScale));
    }

    /// <summary>Calculates one RGB colour channel during the HSL conversion.</summary>
    /// <param name="p">The lower channel level, from 0 to 1.</param>
    /// <param name="q">The upper channel level, from 0 to 1.</param>
    /// <param name="t">The hue for this channel, in degrees. A value just outside 0 to 360 is wrapped once.</param>
    /// <returns>The channel strength, from 0 to 1.</returns>
    private static double HueToRgb(double p, double q, double t)
    {
        const double hueDegrees = 360.0;
        const double hueDegreesPerSector = 60.0;
        const double greenHueUpperBound = 180.0;
        const double blueHueUpperBound = 240.0;

        if (t < 0)
        {
            t += hueDegrees;
        }

        if (t > hueDegrees)
        {
            t -= hueDegrees;
        }

        if (t < hueDegreesPerSector)
        {
            return p + ((q - p) * t / hueDegreesPerSector);
        }

        if (t < greenHueUpperBound)
        {
            return q;
        }

        return t < blueHueUpperBound ? p + ((q - p) * (blueHueUpperBound - t) / hueDegreesPerSector) : p;
    }

    /// <summary>Copies the new slider value to <see cref="SelectedHue"/> and updates the colour.</summary>
    private void OnValueChanged()
    {
        SelectedHue = Value;
        UpdateSelectedColor();
    }

    /// <summary>Copies the new hue to the slider value and updates the colour.</summary>
    /// <param name="e">The details of the hue change.</param>
    private void OnSelectedHueChanged(AvaloniaPropertyChangedEventArgs e)
    {
        Value = (double)e.NewValue!;
        UpdateSelectedColor();
    }

    /// <summary>Sets <see cref="SelectedColor"/> from the selected hue.</summary>
    private void UpdateSelectedColor()
    {
        const double halfScale = 0.5;

        SelectedColor = HslToRgb(SelectedHue, 1.0, halfScale);
    }
}
