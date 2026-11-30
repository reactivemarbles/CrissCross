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

/// <summary>A control for selecting a color with the HSV model, which describes a color by hue, saturation and value (brightness).</summary>
[System.Diagnostics.DebuggerDisplay("ColorSelector: {SelectedColor}")]
public class ColorSelector : TemplatedControl
{
    /// <summary>Identifies the <see cref="SelectedColor"/> styled property. The default value is red.</summary>
    public static readonly StyledProperty<Color> SelectedColorProperty =
        AvaloniaProperty.Register<ColorSelector, Color>(nameof(SelectedColor), Colors.Red);

    /// <summary>Identifies the <see cref="Hue"/> styled property. The default value is 0.</summary>
    public static readonly StyledProperty<double> HueProperty =
        AvaloniaProperty.Register<ColorSelector, double>(nameof(Hue), 0.0);

    /// <summary>Identifies the <see cref="Saturation"/> styled property. The default value is 1.</summary>
    public static readonly StyledProperty<double> SaturationProperty =
        AvaloniaProperty.Register<ColorSelector, double>(nameof(Saturation), 1.0);

    /// <summary>Identifies the <see cref="Brightness"/> styled property. The default value is 1.</summary>
    public static readonly StyledProperty<double> BrightnessProperty =
        AvaloniaProperty.Register<ColorSelector, double>(nameof(Brightness), 1.0);

    /// <summary>Identifies the <see cref="Alpha"/> styled property. The default value is 1.</summary>
    public static readonly StyledProperty<double> AlphaProperty =
        AvaloniaProperty.Register<ColorSelector, double>(nameof(Alpha), 1.0);

    /// <summary>Identifies the <see cref="HueColor"/> styled property. The default value is red.</summary>
    public static readonly StyledProperty<Color> HueColorProperty =
        AvaloniaProperty.Register<ColorSelector, Color>(nameof(HueColor), Colors.Red);

    /// <summary>Initializes static members of the <see cref="ColorSelector"/> class. It updates the colors when hue, saturation, brightness or alpha change.</summary>
    static ColorSelector()
    {
        _ = HueProperty.Changed.AddClassHandler<ColorSelector>(static (x, _) => x.UpdateFromHsv());
        _ = SaturationProperty.Changed.AddClassHandler<ColorSelector>(static (x, _) => x.UpdateFromHsv());
        _ = BrightnessProperty.Changed.AddClassHandler<ColorSelector>(static (x, _) => x.UpdateFromHsv());
        _ = AlphaProperty.Changed.AddClassHandler<ColorSelector>(static (x, _) => x.UpdateFromHsv());
    }

    /// <summary>Gets or sets the selected color. Setting it does not change the hue, saturation, brightness or alpha values.</summary>
    public Color SelectedColor
    {
        get => GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    /// <summary>Gets or sets the hue, the position on the color wheel in degrees from 0 to 360. The default is 0, which is red.</summary>
    public double Hue
    {
        get => GetValue(HueProperty);
        set => SetValue(HueProperty, value);
    }

    /// <summary>Gets or sets the saturation, or color strength, from 0 (gray) to 1 (full color). The default is 1.</summary>
    public double Saturation
    {
        get => GetValue(SaturationProperty);
        set => SetValue(SaturationProperty, value);
    }

    /// <summary>Gets or sets the brightness, also called value, from 0 (black) to 1 (brightest). The default is 1.</summary>
    public double Brightness
    {
        get => GetValue(BrightnessProperty);
        set => SetValue(BrightnessProperty, value);
    }

    /// <summary>Gets or sets the alpha, or opacity, from 0 (transparent) to 1 (opaque). The default is 1.</summary>
    public double Alpha
    {
        get => GetValue(AlphaProperty);
        set => SetValue(AlphaProperty, value);
    }

    /// <summary>Gets or sets the pure color for the current hue, with full saturation and brightness. The control overwrites it when its inputs change.</summary>
    public Color HueColor
    {
        get => GetValue(HueColorProperty);
        set => SetValue(HueColorProperty, value);
    }

    /// <summary>Converts hue, saturation and value to an opaque red, green and blue color.</summary>
    /// <param name="h">The hue in degrees, from 0 to 360.</param>
    /// <param name="s">The saturation, from 0 to 1.</param>
    /// <param name="v">The value, or brightness, from 0 to 1.</param>
    /// <returns>The opaque color.</returns>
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

    /// <summary>Converts hue, saturation, value and alpha to a color.</summary>
    /// <param name="h">The hue in degrees, from 0 to 360.</param>
    /// <param name="s">The saturation, from 0 to 1.</param>
    /// <param name="v">The value, or brightness, from 0 to 1.</param>
    /// <param name="a">The alpha, from 0 (transparent) to 1 (opaque).</param>
    /// <returns>The color including its alpha.</returns>
    private static Color HsvToRgba(double h, double s, double v, double a)
    {
        var rgb = HsvToRgb(h, s, v);
        return Color.FromArgb((byte)(a * byte.MaxValue), rgb.R, rgb.G, rgb.B);
    }

    /// <summary>Recalculates <see cref="HueColor"/> and <see cref="SelectedColor"/> from the hue, saturation, brightness and alpha.</summary>
    private void UpdateFromHsv()
    {
        HueColor = HsvToRgb(Hue, 1.0, 1.0);
        SelectedColor = HsvToRgba(Hue, Saturation, Brightness, Alpha);
    }
}
