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

/// <summary>Represents a control that allows users to select a color using HSV model.</summary>
[System.Diagnostics.DebuggerDisplay("ColorSelector: {SelectedColor}")]
public class ColorSelector : TemplatedControl
{
    /// <summary>Property for <see cref="SelectedColor"/>.</summary>
    public static readonly StyledProperty<Color> SelectedColorProperty =
        AvaloniaProperty.Register<ColorSelector, Color>(nameof(SelectedColor), Colors.Red);

    /// <summary>Property for <see cref="Hue"/>.</summary>
    public static readonly StyledProperty<double> HueProperty =
        AvaloniaProperty.Register<ColorSelector, double>(nameof(Hue), 0.0);

    /// <summary>Property for <see cref="Saturation"/>.</summary>
    public static readonly StyledProperty<double> SaturationProperty =
        AvaloniaProperty.Register<ColorSelector, double>(nameof(Saturation), 1.0);

    /// <summary>Property for <see cref="Brightness"/>.</summary>
    public static readonly StyledProperty<double> BrightnessProperty =
        AvaloniaProperty.Register<ColorSelector, double>(nameof(Brightness), 1.0);

    /// <summary>Property for <see cref="Alpha"/>.</summary>
    public static readonly StyledProperty<double> AlphaProperty =
        AvaloniaProperty.Register<ColorSelector, double>(nameof(Alpha), 1.0);

    /// <summary>Property for <see cref="HueColor"/>.</summary>
    public static readonly StyledProperty<Color> HueColorProperty =
        AvaloniaProperty.Register<ColorSelector, Color>(nameof(HueColor), Colors.Red);

    /// <summary>Provides the ColorSelector member.</summary>
    static ColorSelector()
    {
        _ = HueProperty.Changed.AddClassHandler<ColorSelector>(static (x, _) => x.UpdateFromHsv());
        _ = SaturationProperty.Changed.AddClassHandler<ColorSelector>(static (x, _) => x.UpdateFromHsv());
        _ = BrightnessProperty.Changed.AddClassHandler<ColorSelector>(static (x, _) => x.UpdateFromHsv());
        _ = AlphaProperty.Changed.AddClassHandler<ColorSelector>(static (x, _) => x.UpdateFromHsv());
    }

    /// <summary>Gets or sets the selected color.</summary>
    public Color SelectedColor
    {
        get => GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    /// <summary>Gets or sets the hue (0-360).</summary>
    public double Hue
    {
        get => GetValue(HueProperty);
        set => SetValue(HueProperty, value);
    }

    /// <summary>Gets or sets the saturation (0-1).</summary>
    public double Saturation
    {
        get => GetValue(SaturationProperty);
        set => SetValue(SaturationProperty, value);
    }

    /// <summary>Gets or sets the brightness/value (0-1).</summary>
    public double Brightness
    {
        get => GetValue(BrightnessProperty);
        set => SetValue(BrightnessProperty, value);
    }

    /// <summary>Gets or sets the alpha (0-1).</summary>
    public double Alpha
    {
        get => GetValue(AlphaProperty);
        set => SetValue(AlphaProperty, value);
    }

    /// <summary>Gets or sets the pure hue color (full saturation and brightness).</summary>
    public Color HueColor
    {
        get => GetValue(HueColorProperty);
        set => SetValue(HueColorProperty, value);
    }

    /// <summary>Provides the HsvToRgb member.</summary>
    /// <param name="h">The h value.</param>
    /// <param name="s">The s value.</param>
    /// <param name="v">The v value.</param>
    /// <returns>The result.</returns>
    private static Color HsvToRgb(double h, double s, double v)
    {
        const int redHueSector = 0;
        const int yellowHueSector = 1;
        const int greenHueSector = 2;
        const int cyanHueSector = 3;
        const int blueHueSector = 4;
        const int hueSectorCount = 6;
        const double hueDegreesPerSector = 60.0;
        const double byteChannelScale = byte.MaxValue;

        var hi = (int)(h / hueDegreesPerSector) % hueSectorCount;
        var f = (h / hueDegreesPerSector) - Math.Floor(h / hueDegreesPerSector);
        var p = v * (1 - s);
        var q = v * (1 - (f * s));
        var t = v * (1 - ((1 - f) * s));

        var (r, g, b) = hi switch
        {
            redHueSector => (v, t, p),
            yellowHueSector => (q, v, p),
            greenHueSector => (p, v, t),
            cyanHueSector => (p, q, v),
            blueHueSector => (t, p, v),
            _ => (v, p, q),
        };

        return Color.FromRgb((byte)(r * byteChannelScale), (byte)(g * byteChannelScale), (byte)(b * byteChannelScale));
    }

    /// <summary>Provides the HsvToRgba member.</summary>
    /// <param name="h">The h value.</param>
    /// <param name="s">The s value.</param>
    /// <param name="v">The v value.</param>
    /// <param name="a">The a value.</param>
    /// <returns>The result.</returns>
    private static Color HsvToRgba(double h, double s, double v, double a)
    {
        var rgb = HsvToRgb(h, s, v);
        return Color.FromArgb((byte)(a * byte.MaxValue), rgb.R, rgb.G, rgb.B);
    }

    /// <summary>Provides the UpdateFromHsv member.</summary>
    private void UpdateFromHsv()
    {
        HueColor = HsvToRgb(Hue, 1.0, 1.0);
        SelectedColor = HsvToRgba(Hue, Saturation, Brightness, Alpha);
    }
}
