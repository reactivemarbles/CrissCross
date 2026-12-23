// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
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

    /// <summary>1 while the control is changing its own properties, and 0 otherwise.</summary>
    private int _updating;

    /// <summary>Initializes static members of the <see cref="ColorSelector"/> class. It keeps the colors in step with hue, saturation, brightness and alpha.</summary>
    static ColorSelector()
    {
        _ = SelectedColorProperty.Changed.AddClassHandler<ColorSelector>(static (x, _) => x.UpdateFromColor());
        _ = HueProperty.Changed.AddClassHandler<ColorSelector>(static (x, _) => x.UpdateFromHsv());
        _ = SaturationProperty.Changed.AddClassHandler<ColorSelector>(static (x, _) => x.UpdateFromHsv());
        _ = BrightnessProperty.Changed.AddClassHandler<ColorSelector>(static (x, _) => x.UpdateFromHsv());
        _ = AlphaProperty.Changed.AddClassHandler<ColorSelector>(static (x, _) => x.UpdateFromHsv());
    }

    /// <summary>Gets or sets the selected color. Setting it also sets the hue, saturation, brightness and alpha. A gray keeps the hue, and black keeps the saturation too.</summary>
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

    /// <summary>Recalculates <see cref="HueColor"/> and <see cref="SelectedColor"/> from the hue, saturation, brightness and alpha.</summary>
    private void UpdateFromHsv()
    {
        if (Interlocked.Exchange(ref _updating, 1) != 0)
        {
            return;
        }

        try
        {
            SetCurrentValue(SelectedColorProperty, new HsvColor(Alpha, Hue, Saturation, Brightness).ToRgb());
            SetCurrentValue(HueColorProperty, new HsvColor(1, Hue, 1, 1).ToRgb());
        }
        finally
        {
            Volatile.Write(ref _updating, 0);
        }
    }

    /// <summary>Recalculates the hue, saturation, brightness and alpha from <see cref="SelectedColor"/>.</summary>
    private void UpdateFromColor()
    {
        if (Interlocked.Exchange(ref _updating, 1) != 0)
        {
            return;
        }

        try
        {
            var color = SelectedColor.ToHsv();

            // Black has no saturation and gray has no hue, so those keep the values the user chose.
            if (color.V > 0)
            {
                SetCurrentValue(SaturationProperty, color.S);
            }

            if (color.V > 0 && color.S > 0)
            {
                SetCurrentValue(HueProperty, color.H);
            }

            SetCurrentValue(BrightnessProperty, color.V);
            SetCurrentValue(AlphaProperty, color.A);
            SetCurrentValue(HueColorProperty, new HsvColor(1, Hue, 1, 1).ToRgb());
        }
        finally
        {
            Volatile.Write(ref _updating, 0);
        }
    }
}
