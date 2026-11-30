// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>Holds one color in three color spaces: RGB (red, green, blue), HSV (hue, saturation, value) and HSL (hue, saturation, lightness).</summary>
/// <remarks>
/// Hue is in degrees from 0 to 360. All other components, including alpha, range from 0 to 1.
/// Setting an RGB, HSV or HSL component recalculates the other two color spaces. A hue or saturation that cannot be worked out, for example for black, usually keeps its last value.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("ColorState: {A}")]
public sealed class ColorState
{
    /// <summary>The special value that means a color component cannot be worked out.</summary>
    private const double UndefinedChannel = -1D;

    /// <summary>The largest difference at which a value counts as equal to <see cref="UndefinedChannel"/>.</summary>
    private const double ComparisonTolerance = 1E-10D;

    /// <summary>The RGB red component.</summary>
    private double _rgbR;

    /// <summary>The RGB green component.</summary>
    private double _rgbG;

    /// <summary>The RGB blue component.</summary>
    private double _rgbB;

    /// <summary>The HSV hue, in degrees.</summary>
    private double _hsvH;

    /// <summary>The HSV saturation.</summary>
    private double _hsvS;

    /// <summary>The HSV value.</summary>
    private double _hsvV;

    /// <summary>The HSL hue, in degrees.</summary>
    private double _hslH;

    /// <summary>The HSL saturation.</summary>
    private double _hslS;

    /// <summary>The HSL lightness.</summary>
    private double _hslL;

    /// <summary>Initializes a new instance of the <see cref="ColorState"/> class. The values are stored as given and are not checked against each other.</summary>
    /// <param name="rgb">The red, green and blue components, each from 0 to 1.</param>
    /// <param name="a">The alpha, or opacity, from 0 to 1.</param>
    /// <param name="hsv">The hue (0 to 360), saturation and value (0 to 1) of the same color.</param>
    /// <param name="hsl">The hue (0 to 360), saturation and lightness (0 to 1) of the same color.</param>
    public ColorState(RgbColorComponents rgb, double a, HsvColorComponents hsv, HslColorComponents hsl)
    {
        _rgbR = rgb.Red;
        _rgbG = rgb.Green;
        _rgbB = rgb.Blue;
        A = a;
        _hsvH = hsv.Hue;
        _hsvS = hsv.Saturation;
        _hsvV = hsv.Value;
        _hslH = hsl.Hue;
        _hslS = hsl.Saturation;
        _hslL = hsl.Lightness;
    }

    /// <summary>Gets or sets the alpha, or opacity, from 0 (transparent) to 1 (opaque).</summary>
    public double A { get; set; }

    /// <summary>Gets or sets the RGB red component, from 0 to 1. Setting it recalculates the HSV and HSL values.</summary>
    public double RGB_R
    {
        get => _rgbR;
        set
        {
            _rgbR = value;
            RecalculateHSVFromRGB();
            RecalculateHSLFromRGB();
        }
    }

    /// <summary>Gets or sets the RGB green component, from 0 to 1. Setting it recalculates the HSV and HSL values.</summary>
    public double RGB_G
    {
        get => _rgbG;
        set
        {
            _rgbG = value;
            RecalculateHSVFromRGB();
            RecalculateHSLFromRGB();
        }
    }

    /// <summary>Gets or sets the RGB blue component, from 0 to 1. Setting it recalculates the HSV and HSL values.</summary>
    public double RGB_B
    {
        get => _rgbB;
        set
        {
            _rgbB = value;
            RecalculateHSVFromRGB();
            RecalculateHSLFromRGB();
        }
    }

    /// <summary>Gets or sets the HSV hue, from 0 to 360 degrees. Setting it recalculates the RGB and HSL values.</summary>
    public double HSV_H
    {
        get => _hsvH;
        set
        {
            _hsvH = value;
            RecalculateRGBFromHSV();
            RecalculateHSLFromHSV();
        }
    }

    /// <summary>Gets or sets the HSV saturation, from 0 to 1. Setting it recalculates the RGB and HSL values.</summary>
    public double HSV_S
    {
        get => _hsvS;
        set
        {
            _hsvS = value;
            RecalculateRGBFromHSV();
            RecalculateHSLFromHSV();
        }
    }

    /// <summary>Gets or sets the HSV value, or brightness, from 0 to 1. Setting it recalculates the RGB and HSL values.</summary>
    public double HSV_V
    {
        get => _hsvV;
        set
        {
            _hsvV = value;
            RecalculateRGBFromHSV();
            RecalculateHSLFromHSV();
        }
    }

    /// <summary>Gets or sets the HSL hue, from 0 to 360 degrees. Setting it recalculates the RGB and HSV values.</summary>
    public double HSL_H
    {
        get => _hslH;
        set
        {
            _hslH = value;
            RecalculateRGBFromHSL();
            RecalculateHSVFromHSL();
        }
    }

    /// <summary>Gets or sets the HSL saturation, from 0 to 1. Setting it recalculates the RGB and HSV values.</summary>
    public double HSL_S
    {
        get => _hslS;
        set
        {
            _hslS = value;
            RecalculateRGBFromHSL();
            RecalculateHSVFromHSL();
        }
    }

    /// <summary>Gets or sets the HSL lightness, from 0 (black) to 1 (white). Setting it recalculates the RGB and HSV values.</summary>
    public double HSL_L
    {
        get => _hslL;
        set
        {
            _hslL = value;
            RecalculateRGBFromHSL();
            RecalculateHSVFromHSL();
        }
    }

    /// <summary>Sets alpha, red, green and blue together, then recalculates the HSV and HSL values once.</summary>
    /// <param name="a">The alpha, from 0 to 1.</param>
    /// <param name="r">The red component, from 0 to 1.</param>
    /// <param name="g">The green component, from 0 to 1.</param>
    /// <param name="b">The blue component, from 0 to 1.</param>
    public void SetARGB(double a, double r, double g, double b)
    {
        A = a;
        _rgbR = r;
        _rgbG = g;
        _rgbB = b;
        RecalculateHSVFromRGB();
        RecalculateHSLFromRGB();
    }

    /// <summary>Updates the HSL values from RGB. An undefined hue or saturation keeps its last value.</summary>
    private void RecalculateHSLFromRGB()
    {
        var (h, s, l) = ColorSpaceHelper.RgbToHsl(_rgbR, _rgbG, _rgbB);
        if (Math.Abs(h - UndefinedChannel) > ComparisonTolerance)
        {
            _hslH = h;
        }

        if (Math.Abs(s - UndefinedChannel) > ComparisonTolerance)
        {
            _hslS = s;
        }

        _hslL = l;
    }

    /// <summary>Updates the HSL values from HSV. An undefined saturation keeps its last value.</summary>
    private void RecalculateHSLFromHSV()
    {
        var (h, s, l) = ColorSpaceHelper.HsvToHsl(_hsvH, _hsvS, _hsvV);
        _hslH = h;
        if (Math.Abs(s - UndefinedChannel) > ComparisonTolerance)
        {
            _hslS = s;
        }

        _hslL = l;
    }

    /// <summary>Updates the HSV values from RGB. An undefined hue or saturation keeps its last value.</summary>
    private void RecalculateHSVFromRGB()
    {
        var (h, s, v) = ColorSpaceHelper.RgbToHsv(_rgbR, _rgbG, _rgbB);
        if (Math.Abs(h - UndefinedChannel) > ComparisonTolerance)
        {
            _hsvH = h;
        }

        if (Math.Abs(s - UndefinedChannel) > ComparisonTolerance)
        {
            _hsvS = s;
        }

        _hsvV = v;
    }

    /// <summary>Updates the HSV values from HSL. An undefined saturation keeps its last value.</summary>
    private void RecalculateHSVFromHSL()
    {
        var (h, s, v) = ColorSpaceHelper.HslToHsv(_hslH, _hslS, _hslL);
        _hsvH = h;
        if (Math.Abs(s - UndefinedChannel) > ComparisonTolerance)
        {
            _hsvS = s;
        }

        _hsvV = v;
    }

    /// <summary>Updates the RGB values from the HSL values.</summary>
    private void RecalculateRGBFromHSL()
    {
        var (r, g, b) = ColorSpaceHelper.HslToRgb(_hslH, _hslS, _hslL);
        _rgbR = r;
        _rgbG = g;
        _rgbB = b;
    }

    /// <summary>Updates the RGB values from the HSV values.</summary>
    private void RecalculateRGBFromHSV()
    {
        var (r, g, b) = ColorSpaceHelper.HsvToRgb(_hsvH, _hsvS, _hsvV);
        _rgbR = r;
        _rgbG = g;
        _rgbB = b;
    }

    /// <summary>Holds the red, green and blue components of a color, scaled from 0 to 1.</summary>
    /// <param name="Red">The red component, from 0 to 1.</param>
    /// <param name="Green">The green component, from 0 to 1.</param>
    /// <param name="Blue">The blue component, from 0 to 1.</param>
    [System.Diagnostics.DebuggerDisplay("RgbColorComponents: {ToString(),nq}")]
    public readonly record struct RgbColorComponents(double Red, double Green, double Blue);

    /// <summary>Holds the hue, saturation and value of a color.</summary>
    /// <param name="Hue">The hue in degrees, from 0 to 360.</param>
    /// <param name="Saturation">The saturation, from 0 to 1.</param>
    /// <param name="Value">The value, or brightness, from 0 to 1.</param>
    [System.Diagnostics.DebuggerDisplay("HsvColorComponents: {ToString(),nq}")]
    public readonly record struct HsvColorComponents(double Hue, double Saturation, double Value);

    /// <summary>Holds the hue, saturation and lightness of a color.</summary>
    /// <param name="Hue">The hue in degrees, from 0 to 360.</param>
    /// <param name="Saturation">The saturation, from 0 to 1.</param>
    /// <param name="Lightness">The lightness, from 0 to 1.</param>
    [System.Diagnostics.DebuggerDisplay("HslColorComponents: {ToString(),nq}")]
    public readonly record struct HslColorComponents(double Hue, double Saturation, double Lightness);
}
