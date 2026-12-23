// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Colormaps;

/// <summary>A custom palette which smoothly blends across a collection of colors using linear interpolation.</summary>
[System.Diagnostics.DebuggerDisplay("CustomInterpolated: {Name}")]
public class CustomInterpolated : IColormap
{
    /// <summary>The number of colors that each position lies between.</summary>
    private const int LastPair = 2;

    /// <summary>The colors used to interpolate the palette.</summary>
    private readonly Color[] _colors;

    /// <summary>Initializes a new instance of the <see cref="CustomInterpolated"/> class.</summary>
    /// <param name="colors">The colors used by the palette.</param>
    public CustomInterpolated(Color[] colors)
    {
        if (colors.Length == 0)
        {
            // user supplied no colors so make it transparent
            _colors = [CrissCross.Plot.Colors.Transparent, CrissCross.Plot.Colors.Transparent];
        }
        else if (colors.Length == 1)
        {
            // user supplied a single color to place it twice so interpolation doesn't crash
            _colors = [colors[0], colors[0]];
        }
        else
        {
            _colors = colors;
        }
    }

    /// <summary>Gets the name of the colormap.</summary>
    public string Name => "Interpolated";

    /// <summary>Gets the interpolated color at the specified normalized position.</summary>
    /// <param name="position">The position within the colormap.</param>
    /// <returns>The color at the requested position.</returns>
    public Color GetColor(double position)
    {
        if (double.IsNaN(position))
        {
            return CrissCross.Plot.Colors.Transparent;
        }

        if (position <= 0)
        {
            return _colors[0];
        }

        if (position >= 1)
        {
            return _colors[^1];
        }

        var rangeSize = 1.0 / (_colors.Length - 1);

        // Rounding can carry a position just below 1 onto the last color, which has no color after it.
        var firstColorIndex = Math.Min((int)(position / rangeSize), _colors.Length - LastPair);
        var positionInRange = (position - (rangeSize * firstColorIndex)) / rangeSize;

        var color1 = _colors[firstColorIndex];
        var color2 = _colors[firstColorIndex + 1];

        return color1.MixedWith(color2, positionInRange);
    }
}
