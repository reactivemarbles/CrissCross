// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Extensions;
#else
namespace CrissCross.Avalonia.UI.Extensions;
#endif

/// <summary>Adds an extension for <see cref="Color"/> that allows manipulation with HSL and HSV color spaces.</summary>
/// <remarks>
/// HSL describes a color by hue, saturation and lightness. HSV describes a color by hue, saturation and value, where value means brightness.
/// </remarks>
public static class ColorExtensions
{
    /// <summary>The largest change factor, in percentage points, that the update methods accept.</summary>
    private const float PercentFactorMaximum = 100F;

    /// <summary>The smallest change factor, in percentage points, that the update methods accept.</summary>
    private const float PercentFactorMinimum = -100F;

    /// <summary>The number that turns a percentage into a fraction from -1 to 1.</summary>
    private const double PercentDivisor = 100.0;

    /// <summary>Provides extension members for <see cref="Color"/>.</summary>
    /// <param name="color">The Color to extend.</param>
    extension(Color color)
    {
        /// <summary>Creates a <see cref="SolidColorBrush"/> from a <see cref="Color"/>.</summary>
        /// <returns>A new brush that paints with this color.</returns>
        public SolidColorBrush ToBrush() => new(color);

        /// <summary>Creates a SolidColorBrush from a Color with defined brush opacity.</summary>
        /// <param name="opacity">The brush opacity, from 0 (fully transparent) to 1 (fully opaque).</param>
        /// <returns>A new brush that paints with this color at the given opacity.</returns>
        public SolidColorBrush ToBrush(double opacity) => new(color, opacity);

        /// <summary>Gets <see cref="Color"/> luminance based on HSL space.</summary>
        /// <returns>The HSL lightness, from 0 (black) to 1 (white).</returns>
        public double GetLuminance()
        {
            var hsl = color.ToHsl();
            return hsl.L;
        }

        /// <summary>Gets <see cref="Color"/> brightness based on HSV space.</summary>
        /// <returns>The HSV value, from 0 (darkest) to 1 (brightest).</returns>
        public double GetBrightness()
        {
            var hsv = color.ToHsv();
            return hsv.V;
        }

        /// <summary>Gets <see cref="Color"/> hue based on HSV space.</summary>
        /// <returns>The hue as an angle in degrees, from 0 to 360.</returns>
        public double GetHue()
        {
            var hsv = color.ToHsv();
            return hsv.H;
        }

        /// <summary>Gets <see cref="Color"/> saturation based on HSV space.</summary>
        /// <returns>The HSV saturation, from 0 (grey) to 1 (full color).</returns>
        public double GetSaturation()
        {
            var hsv = color.ToHsv();
            return hsv.S;
        }

        /// <summary>Changes the luminance by a factor based on the HSL color space. The result stays within the valid range.</summary>
        /// <param name="factor">The value of the luminance change factor from 100 to -100. It is added to the lightness as percentage points.</param>
        /// <returns>A new <see cref="Color"/> with the changed lightness and the same alpha (transparency).</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="factor"/> is greater than 100 or less than -100.</exception>
        public Color UpdateLuminance(float factor)
        {
            ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThan(factor, PercentFactorMaximum);
            ArgumentOutOfRangeExceptionHelper.ThrowIfLessThan(factor, PercentFactorMinimum);

            var hsl = color.ToHsl();
            var newL = Math.Clamp(hsl.L + (factor / PercentDivisor), 0.0, 1.0);
            return HslColor.ToRgb(hsl.H, hsl.S, newL, hsl.A);
        }

        /// <summary>Changes the saturation by a factor based on the HSL color space. The result stays within the valid range.</summary>
        /// <param name="factor">The value of the saturation change factor from 100 to -100. It is added to the saturation as percentage points.</param>
        /// <returns>A new <see cref="Color"/> with the changed saturation and the same alpha (transparency).</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="factor"/> is greater than 100 or less than -100.</exception>
        public Color UpdateSaturation(float factor)
        {
            ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThan(factor, PercentFactorMaximum);
            ArgumentOutOfRangeExceptionHelper.ThrowIfLessThan(factor, PercentFactorMinimum);

            var hsl = color.ToHsl();
            var newS = Math.Clamp(hsl.S + (factor / PercentDivisor), 0.0, 1.0);
            return HslColor.ToRgb(hsl.H, newS, hsl.L, hsl.A);
        }

        /// <summary>Changes the brightness by a factor based on the HSV color space. The result stays within the valid range.</summary>
        /// <param name="factor">The value of the brightness change factor from 100 to -100. It is added to the HSV value as percentage points.</param>
        /// <returns>A new <see cref="Color"/> with the changed brightness and the same alpha (transparency).</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="factor"/> is greater than 100 or less than -100.</exception>
        public Color UpdateBrightness(float factor)
        {
            ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThan(factor, PercentFactorMaximum);
            ArgumentOutOfRangeExceptionHelper.ThrowIfLessThan(factor, PercentFactorMinimum);

            var hsv = color.ToHsv();
            var newV = Math.Clamp(hsv.V + (factor / PercentDivisor), 0.0, 1.0);
            return HsvColor.ToRgb(hsv.H, hsv.S, newV, hsv.A);
        }

        /// <summary>Converts a Color to a hex string.</summary>
        /// <returns>The text that Avalonia gives for the color: <c>#aarrggbb</c> hex, or the color name when it is a named color.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string ToHex() => color.ToString();

        /// <summary>Converts a Color to a hex string without alpha.</summary>
        /// <returns>The color as <c>#RRGGBB</c> in upper-case hex. Alpha, which is the transparency, is left out.</returns>
        public string ToHexWithoutAlpha() => $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }

    /// <summary>Provides extension members for <see cref="string"/>.</summary>
    /// <param name="hex">The string to extend.</param>
    extension(string hex)
    {
        /// <summary>Converts a hex string to a Color. It accepts any text that Avalonia can parse as a color, including color names.</summary>
        /// <returns>The color, or null if parsing fails.</returns>
        public Color? FromHex() => Color.TryParse(hex, out var color) ? color : null;
    }
}
