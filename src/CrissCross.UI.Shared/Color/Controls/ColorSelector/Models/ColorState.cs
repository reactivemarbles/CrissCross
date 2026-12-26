// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>
/// Holds a color in red, green, and blue (RGB), hue, saturation, and value (HSV), and hue, saturation, and lightness (HSL).
/// Changing a component updates the other two color models. Opacity is independent.
/// </summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public struct ColorState : IEquatable<ColorState>
{
    /// <summary>Stores the red RGB channel.</summary>
    private double _rgbR;

    /// <summary>Stores the green RGB channel.</summary>
    private double _rgbG;

    /// <summary>Stores the blue RGB channel.</summary>
    private double _rgbB;

    /// <summary>Stores the HSV hue channel.</summary>
    private double _hsvH;

    /// <summary>Stores the HSV saturation channel.</summary>
    private double _hsvS;

    /// <summary>The brightness component of the HSV model.</summary>
    private double _hsvV;

    /// <summary>Stores the HSL hue channel.</summary>
    private double _hslH;

    /// <summary>Stores the HSL saturation channel.</summary>
    private double _hslS;

    /// <summary>Stores the HSL lightness channel.</summary>
    private double _hslL;

    /// <summary>Initializes a new instance of the <see cref="ColorState"/> struct.</summary>
    /// <param name="rgb">The red, green, and blue intensities from 0 to 1.</param>
    /// <param name="alpha">Opacity from 0 (transparent) to 1 (opaque).</param>
    /// <param name="hsv">Hue in degrees, with saturation and value from 0 to 1.</param>
    /// <param name="hsl">Hue in degrees, with saturation and lightness from 0 to 1.</param>
    /// <remarks>The constructor stores each model as supplied. Pass components that describe the same color.</remarks>
    public ColorState(RgbColorComponents rgb, double alpha, HsvColorComponents hsv, HslColorComponents hsl)
    {
        _rgbR = rgb.Red;
        _rgbG = rgb.Green;
        _rgbB = rgb.Blue;
        A = alpha;
        _hsvH = hsv.Hue;
        _hsvS = hsv.Saturation;
        _hsvV = hsv.Value;
        _hslH = hsl.Hue;
        _hslS = hsl.Saturation;
        _hslL = hsl.Lightness;
    }

    /// <summary>Gets or sets opacity without changing any color component.</summary>
    /// <value>Opacity from 0 (transparent) to 1 (opaque).</value>
    public double A { get; set; }

    /// <summary>Gets or sets the red intensity. Setting it updates the HSV and HSL models.</summary>
    /// <value>Red intensity from 0 to 1.</value>
    public double RGB_R
    {
        readonly get => _rgbR;
        set
        {
            _rgbR = value;
            RecalculateHSVFromRGB();
            RecalculateHSLFromRGB();
        }
    }

    /// <summary>Gets or sets the green intensity. Setting it updates the HSV and HSL models.</summary>
    /// <value>Green intensity from 0 to 1.</value>
    public double RGB_G
    {
        readonly get => _rgbG;
        set
        {
            _rgbG = value;
            RecalculateHSVFromRGB();
            RecalculateHSLFromRGB();
        }
    }

    /// <summary>Gets or sets the blue intensity. Setting it updates the HSV and HSL models.</summary>
    /// <value>Blue intensity from 0 to 1.</value>
    public double RGB_B
    {
        readonly get => _rgbB;
        set
        {
            _rgbB = value;
            RecalculateHSVFromRGB();
            RecalculateHSLFromRGB();
        }
    }

    /// <summary>Gets or sets the HSV hue. Setting it also updates the RGB and HSL models.</summary>
    /// <value>The angle in degrees around the color wheel.</value>
    public double HSV_H
    {
        readonly get => _hsvH;
        set
        {
            _hsvH = value;
            RecalculateRGBFromHSV();
            RecalculateHSLFromHSV();
        }
    }

    /// <summary>Gets or sets the HSV saturation. Setting it updates the RGB and HSL models.</summary>
    /// <value>Saturation from 0 to 1.</value>
    public double HSV_S
    {
        readonly get => _hsvS;
        set
        {
            _hsvS = value;
            RecalculateRGBFromHSV();
            RecalculateHSLFromHSV();
        }
    }

    /// <summary>Gets or sets the HSV brightness. Setting it updates the RGB and HSL models.</summary>
    /// <value>Brightness from 0 to 1.</value>
    public double HSV_V
    {
        readonly get => _hsvV;
        set
        {
            _hsvV = value;
            RecalculateRGBFromHSV();
            RecalculateHSLFromHSV();
        }
    }

    /// <summary>Gets or sets the HSL hue. Setting it updates the RGB and HSV models.</summary>
    /// <value>The angle in degrees around the color wheel.</value>
    public double HSL_H
    {
        readonly get => _hslH;
        set
        {
            _hslH = value;
            RecalculateRGBFromHSL();
            RecalculateHSVFromHSL();
        }
    }

    /// <summary>Gets or sets the HSL saturation. Setting it updates the RGB and HSV models.</summary>
    /// <value>Saturation from 0 to 1.</value>
    public double HSL_S
    {
        readonly get => _hslS;
        set
        {
            _hslS = value;
            RecalculateRGBFromHSL();
            RecalculateHSVFromHSL();
        }
    }

    /// <summary>Gets or sets the HSL lightness. Setting it updates the RGB and HSV models.</summary>
    /// <value>Lightness from 0 (black) to 1 (white).</value>
    public double HSL_L
    {
        readonly get => _hslL;
        set
        {
            _hslL = value;
            RecalculateRGBFromHSL();
            RecalculateHSVFromHSL();
        }
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Compares opacity and every stored color component.</summary>
    /// <param name="left">The first color state to compare.</param>
    /// <param name="right">The second color state to compare.</param>
    /// <returns>True if all components match. Otherwise, false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ColorState left, ColorState right) => left.Equals(right);

    /// <summary>Checks whether opacity or any stored color component differs.</summary>
    /// <param name="left">The first color state to compare.</param>
    /// <param name="right">The second color state to compare.</param>
    /// <returns>True if any component differs. Otherwise, false.</returns>
    public static bool operator !=(ColorState left, ColorState right) => !left.Equals(right);

    /// <inheritdoc/>
    public readonly bool Equals(ColorState other) =>
        EqualityComparer<double>.Default.Equals(_rgbR, other._rgbR)
        && EqualityComparer<double>.Default.Equals(_rgbG, other._rgbG)
        && EqualityComparer<double>.Default.Equals(_rgbB, other._rgbB)
        && EqualityComparer<double>.Default.Equals(A, other.A)
        && EqualityComparer<double>.Default.Equals(_hsvH, other._hsvH)
        && EqualityComparer<double>.Default.Equals(_hsvS, other._hsvS)
        && EqualityComparer<double>.Default.Equals(_hsvV, other._hsvV)
        && EqualityComparer<double>.Default.Equals(_hslH, other._hslH)
        && EqualityComparer<double>.Default.Equals(_hslS, other._hslS)
        && EqualityComparer<double>.Default.Equals(_hslL, other._hslL);

    /// <inheritdoc/>
    public override readonly bool Equals(object? obj) => obj is ColorState other && Equals(other);

    /// <inheritdoc/>
    public override readonly int GetHashCode() => typeof(ColorState).GetHashCode();

    /// <summary>Sets opacity and the three RGB components. Then it updates the HSV and HSL models.</summary>
    /// <param name="a">Opacity from 0 (transparent) to 1 (opaque).</param>
    /// <param name="r">Red intensity from 0 to 1.</param>
    /// <param name="g">Green intensity from 0 to 1.</param>
    /// <param name="b">Blue intensity from 0 to 1.</param>
    /// <remarks>If the new color has no defined hue or saturation, the affected model keeps that component's existing setting.</remarks>
    public void SetARGB(double a, double r, double g, double b)
    {
        A = a;
        _rgbR = r;
        _rgbG = g;
        _rgbB = b;
        RecalculateHSVFromRGB();
        RecalculateHSLFromRGB();
    }

    /// <summary>Updates HSL from RGB. It keeps the stored hue or saturation if the new color does not define it.</summary>
    private void RecalculateHSLFromRGB()
    {
        var hsltuple = ColorSpaceHelper.RgbToHsl(_rgbR, _rgbG, _rgbB);
        var h = hsltuple.Item1;
        var s = hsltuple.Item2;
        var l = hsltuple.Item3;
        if (!DoubleComparison.AreClose(h, -1D))
        {
            _hslH = h;
        }

        if (!DoubleComparison.AreClose(s, -1D))
        {
            _hslS = s;
        }

        _hslL = l;
    }

    /// <summary>Updates HSL from HSV, keeping the stored saturation if the new color does not define it.</summary>
    private void RecalculateHSLFromHSV()
    {
        var hsltuple = ColorSpaceHelper.HsvToHsl(_hsvH, _hsvS, _hsvV);
        var h = hsltuple.Item1;
        var s = hsltuple.Item2;
        var l = hsltuple.Item3;
        _hslH = h;
        if (!DoubleComparison.AreClose(s, -1D))
        {
            _hslS = s;
        }

        _hslL = l;
    }

    /// <summary>Updates HSV from RGB. It keeps the stored hue or saturation if the new color does not define it.</summary>
    private void RecalculateHSVFromRGB()
    {
        var hsvtuple = ColorSpaceHelper.RgbToHsv(_rgbR, _rgbG, _rgbB);
        var h = hsvtuple.Item1;
        var s = hsvtuple.Item2;
        var v = hsvtuple.Item3;
        if (!DoubleComparison.AreClose(h, -1D))
        {
            _hsvH = h;
        }

        if (!DoubleComparison.AreClose(s, -1D))
        {
            _hsvS = s;
        }

        _hsvV = v;
    }

    /// <summary>Updates HSV from HSL, keeping the stored saturation if the new color does not define it.</summary>
    private void RecalculateHSVFromHSL()
    {
        var hsvtuple = ColorSpaceHelper.HslToHsv(_hslH, _hslS, _hslL);
        var h = hsvtuple.Item1;
        var s = hsvtuple.Item2;
        var v = hsvtuple.Item3;
        _hsvH = h;
        if (!DoubleComparison.AreClose(s, -1D))
        {
            _hsvS = s;
        }

        _hsvV = v;
    }

    /// <summary>Updates the three RGB intensities from the stored HSL components.</summary>
    private void RecalculateRGBFromHSL()
    {
        var rgbtuple = ColorSpaceHelper.HslToRgb(_hslH, _hslS, _hslL);
        _rgbR = rgbtuple.Item1;
        _rgbG = rgbtuple.Item2;
        _rgbB = rgbtuple.Item3;
    }

    /// <summary>Updates the three RGB intensities from the stored HSV components.</summary>
    private void RecalculateRGBFromHSV()
    {
        var rgbtuple = ColorSpaceHelper.HsvToRgb(_hsvH, _hsvS, _hsvV);
        _rgbR = rgbtuple.Item1;
        _rgbG = rgbtuple.Item2;
        _rgbB = rgbtuple.Item3;
    }
}
