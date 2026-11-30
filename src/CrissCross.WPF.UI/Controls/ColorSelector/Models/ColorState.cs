// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Represents color channel state.</summary>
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

    /// <summary>Stores the HSV value channel.</summary>
    private double _hsvV;

    /// <summary>Stores the HSL hue channel.</summary>
    private double _hslH;

    /// <summary>Stores the HSL saturation channel.</summary>
    private double _hslS;

    /// <summary>Stores the HSL lightness channel.</summary>
    private double _hslL;

    /// <summary>Initializes a new instance of the <see cref="ColorState"/> struct.</summary>
    /// <param name="rgb">The RGB components.</param>
    /// <param name="alpha">The alpha channel.</param>
    /// <param name="hsv">The HSV components.</param>
    /// <param name="hsl">The HSL components.</param>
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

    /// <summary>Gets or sets a.</summary>
    /// <value>
    /// a.
    /// </value>
    public double A { get; set; }

    /// <summary>Gets or sets the RGB r.</summary>
    /// <value>
    /// The RGB r.
    /// </value>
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

    /// <summary>Gets or sets the RGB g.</summary>
    /// <value>
    /// The RGB g.
    /// </value>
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

    /// <summary>Gets or sets the RGB b.</summary>
    /// <value>
    /// The RGB b.
    /// </value>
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

    /// <summary>Gets or sets the HSV h.</summary>
    /// <value>
    /// The HSV h.
    /// </value>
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

    /// <summary>Gets or sets the HSV s.</summary>
    /// <value>
    /// The HSV s.
    /// </value>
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

    /// <summary>Gets or sets the HSV v.</summary>
    /// <value>
    /// The HSV v.
    /// </value>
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

    /// <summary>Gets or sets the HSL h.</summary>
    /// <value>
    /// The HSL h.
    /// </value>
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

    /// <summary>Gets or sets the HSL s.</summary>
    /// <value>
    /// The HSL s.
    /// </value>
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

    /// <summary>Gets or sets the HSL l.</summary>
    /// <value>
    /// The HSL l.
    /// </value>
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

    /// <summary>Determines whether two instances are equal.</summary>
    /// <param name="left">The left value.</param>
    /// <param name="right">The right value.</param>
    /// <returns><see langword="true"/> when the values are equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ColorState left, ColorState right) => left.Equals(right);

    /// <summary>Determines whether two instances are different.</summary>
    /// <param name="left">The left value.</param>
    /// <param name="right">The right value.</param>
    /// <returns><see langword="true"/> when the values are different.</returns>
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

    /// <summary>Sets the ARGB.</summary>
    /// <param name="a">a.</param>
    /// <param name="r">The r.</param>
    /// <param name="g">The g.</param>
    /// <param name="b">The b.</param>
    public void SetARGB(double a, double r, double g, double b)
    {
        A = a;
        _rgbR = r;
        _rgbG = g;
        _rgbB = b;
        RecalculateHSVFromRGB();
        RecalculateHSLFromRGB();
    }

    /// <summary>Provides the RecalculateHSLFromRGB member.</summary>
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

    /// <summary>Provides the RecalculateHSLFromHSV member.</summary>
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

    /// <summary>Provides the RecalculateHSVFromRGB member.</summary>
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

    /// <summary>Provides the RecalculateHSVFromHSL member.</summary>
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

    /// <summary>Provides the RecalculateRGBFromHSL member.</summary>
    private void RecalculateRGBFromHSL()
    {
        var rgbtuple = ColorSpaceHelper.HslToRgb(_hslH, _hslS, _hslL);
        _rgbR = rgbtuple.Item1;
        _rgbG = rgbtuple.Item2;
        _rgbB = rgbtuple.Item3;
    }

    /// <summary>Provides the RecalculateRGBFromHSV member.</summary>
    private void RecalculateRGBFromHSV()
    {
        var rgbtuple = ColorSpaceHelper.HsvToRgb(_hsvH, _hsvS, _hsvV);
        _rgbR = rgbtuple.Item1;
        _rgbG = rgbtuple.Item2;
        _rgbB = rgbtuple.Item3;
    }
}
