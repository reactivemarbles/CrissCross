// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Extensions;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Converts colors to brushes and adjusts hue, saturation, lightness and brightness.</summary>
/// <remarks>HSL means hue, saturation and lightness. HSV means hue, saturation and value, also called brightness.</remarks>
public static class ColorExtensions
{
    /// <summary>Maximum <see cref="byte"/> size with the current <see cref="float"/> precision.</summary>
    private const float ByteMax = (float)byte.MaxValue;

    /// <summary>Provides the maximum percentage value.</summary>
    private const float MaximumPercentage = 100F;

    /// <summary>Provides the minimum percentage adjustment.</summary>
    private const float MinimumAdjustmentPercentage = -MaximumPercentage;

    /// <summary>Provides the angle of a complete hue rotation in degrees.</summary>
    private const float FullHueAngle = 360F;

    /// <summary>Provides the angle of one hue sector in degrees.</summary>
    private const float HueSectorAngle = 60F;

    /// <summary>Provides the number of hue sectors.</summary>
    private const float HueSectorCount = 6F;

    /// <summary>Provides the green hue-sector offset.</summary>
    private const float GreenHueOffset = 2F;

    /// <summary>Provides the blue hue-sector offset.</summary>
    private const float BlueHueOffset = 4F;

    /// <summary>Provides one third of a normalized hue rotation.</summary>
    private const float OneThirdHue = 1F / 3F;

    /// <summary>Provides two thirds of a normalized hue rotation.</summary>
    private const float TwoThirdsHue = 2F / 3F;

    /// <summary>Provides the divisor used to average minimum and maximum channels.</summary>
    private const float LightnessAverageDivisor = 2F;

    /// <summary>Provides the midpoint of a normalized channel.</summary>
    private const float NormalizedMidpoint = 0.5F;

    /// <summary>Provides the tolerance used to compare color-channel values.</summary>
    private const float ColorComparisonTolerance = 0.01F;

    /// <summary>Provides the offset used to round normalized channels to byte values.</summary>
    private const float ChannelRoundingOffset = 0.5F;

    /// <summary>Provides the scale used to test the upper HSL segment.</summary>
    private const float HslUpperSegmentScale = 3F;

    /// <summary>Provides the boundary used to test the upper HSL segment.</summary>
    private const float HslUpperSegmentBoundary = 2F;

    /// <summary>Provides the blue HSV sector index.</summary>
    private const int BlueHueSector = 2;

    /// <summary>Provides the magenta HSV sector index.</summary>
    private const int MagentaHueSector = 3;

    /// <summary>Provides the red HSV sector index.</summary>
    private const int RedHueSector = 4;

    /// <summary>Provides the yellow HSV sector index.</summary>
    private const int YellowHueSector = 5;

    /// <summary>Provides extension members for <see cref="Color"/>.</summary>
    /// <param name="color">The Color to extend.</param>
    extension(Color color)
    {
        /// <summary>Creates a <see cref="SolidColorBrush"/> from a <see cref="Color"/>.</summary>
        /// <returns>A new brush that uses the original color.</returns>
        public SolidColorBrush ToBrush() => new(color);

        /// <summary>Creates a solid brush with a separate opacity setting.</summary>
        /// <param name="opacity">The brush opacity from 0 for transparent to 1 for opaque.</param>
        /// <returns>A new brush with the supplied opacity and the color's original alpha channel.</returns>
        public SolidColorBrush ToBrush(double opacity) => new() { Color = color, Opacity = opacity };

        /// <summary>Reads the color's lightness in HSL.</summary>
        /// <returns>The lightness as a percentage from 0 to 100.</returns>
        public double GetLuminance()
        {
            (var _, var _, var luminance) = color.ToHsl();

            return (double)luminance;
        }

        /// <summary>Reads the color's brightness in HSV.</summary>
        /// <returns>The brightest red, green or blue channel as a percentage from 0 to 100.</returns>
        public double GetBrightness()
        {
            (var _, var _, var brightness) = color.ToHsv();

            return (double)brightness;
        }

        /// <summary>Reads the color's hue in HSV.</summary>
        /// <returns>The hue angle in degrees. Gray returns zero.</returns>
        public double GetHue()
        {
            (var hue, var _, var _) = color.ToHsv();

            return (double)hue;
        }

        /// <summary>Reads the color's saturation in HSV.</summary>
        /// <returns>The saturation as a percentage from 0 to 100.</returns>
        public double GetSaturation()
        {
            (var _, var saturation, var _) = color.ToHsv();

            return (double)saturation;
        }

        /// <summary>Adds to the color's lightness in HSL.</summary>
        /// <param name="factor">The change in percentage points, from -100 to 100.</param>
        /// <returns>The adjusted color with the original alpha channel. Lightness is limited to 0 through 100.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The adjustment is outside the allowed range.</exception>
        public Color UpdateLuminance(float factor)
        {
            if (factor > MaximumPercentage || factor < MinimumAdjustmentPercentage)
            {
                throw new ArgumentOutOfRangeException(nameof(factor));
            }

            var (hue, saturation, rawLuminance) = color.ToHsl();

            var (red, green, blue) = FromHslToRgb(hue, saturation, ToPercentage(rawLuminance + factor));

            return Color.FromArgb(color.A, ToColorByte(red), ToColorByte(green), ToColorByte(blue));
        }

        /// <summary>Adds to the color's saturation in HSL.</summary>
        /// <param name="factor">The change in percentage points, from -100 to 100.</param>
        /// <returns>The adjusted color with the original alpha channel. Saturation is limited to 0 through 100.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The adjustment is outside the allowed range.</exception>
        public Color UpdateSaturation(float factor)
        {
            if (factor > MaximumPercentage || factor < MinimumAdjustmentPercentage)
            {
                throw new ArgumentOutOfRangeException(nameof(factor));
            }

            var (hue, rawSaturation, brightness) = color.ToHsl();

            var (red, green, blue) = FromHslToRgb(hue, ToPercentage(rawSaturation + factor), brightness);

            return Color.FromArgb(color.A, ToColorByte(red), ToColorByte(green), ToColorByte(blue));
        }

        /// <summary>Adds to the color's brightness in HSV.</summary>
        /// <param name="factor">The change in percentage points, from -100 to 100.</param>
        /// <returns>The adjusted color with the original alpha channel. Brightness is limited to 0 through 100.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The adjustment is outside the allowed range.</exception>
        public Color UpdateBrightness(float factor)
        {
            if (factor > MaximumPercentage || factor < MinimumAdjustmentPercentage)
            {
                throw new ArgumentOutOfRangeException(nameof(factor));
            }

            var (hue, saturation, rawBrightness) = color.ToHsv();

            var (red, green, blue) = FromHsvToRgb(hue, saturation, ToPercentage(rawBrightness + factor));

            return Color.FromArgb(color.A, ToColorByte(red), ToColorByte(green), ToColorByte(blue));
        }

        /// <summary>Adds to the color's brightness without applying a saturation or lightness adjustment.</summary>
        /// <param name="brightnessFactor">The change in percentage points, from -100 to 100.</param>
        /// <returns>The new color with the original alpha channel.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Color Update(float brightnessFactor) => color.Update(brightnessFactor, 0, 0);

        /// <summary>Updates the color brightness and saturation.</summary>
        /// <param name="brightnessFactor">The brightness change in percentage points, from -100 to 100.</param>
        /// <param name="saturationFactor">The saturation change in percentage points, from -100 to 100.</param>
        /// <returns>The new color with the original alpha channel.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Color Update(float brightnessFactor, float saturationFactor) =>
            color.Update(brightnessFactor, saturationFactor, 0);

        /// <summary>Adjusts brightness and saturation in HSV, then applies a lightness adjustment in HSL if requested.</summary>
        /// <param name="brightnessFactor">The brightness change in percentage points, from -100 to 100.</param>
        /// <param name="saturationFactor">The saturation change in percentage points, from -100 to 100.</param>
        /// <param name="luminanceFactor">The lightness change in percentage points, from -100 to 100. Zero skips the HSL step.</param>
        /// <returns>The new color with the original alpha channel.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Any adjustment is outside the allowed range.</exception>
        public Color Update(float brightnessFactor, float saturationFactor, float luminanceFactor)
        {
            if (brightnessFactor > MaximumPercentage || brightnessFactor < MinimumAdjustmentPercentage)
            {
                throw new ArgumentOutOfRangeException(nameof(brightnessFactor));
            }

            if (saturationFactor > MaximumPercentage || saturationFactor < MinimumAdjustmentPercentage)
            {
                throw new ArgumentOutOfRangeException(nameof(saturationFactor));
            }

            if (luminanceFactor > MaximumPercentage || luminanceFactor < MinimumAdjustmentPercentage)
            {
                throw new ArgumentOutOfRangeException(nameof(luminanceFactor));
            }

            var (hue, rawSaturation, rawBrightness) = color.ToHsv();

            var (red, green, blue) = FromHsvToRgb(
                hue,
                ToPercentage(rawSaturation + saturationFactor),
                ToPercentage(rawBrightness + brightnessFactor));

            if (luminanceFactor == 0)
            {
                return Color.FromArgb(color.A, ToColorByte(red), ToColorByte(green), ToColorByte(blue));
            }

            (hue, var saturation, var rawLuminance) = Color
                .FromArgb(color.A, ToColorByte(red), ToColorByte(green), ToColorByte(blue))
                .ToHsl();

            (red, green, blue) = FromHslToRgb(hue, saturation, ToPercentage(rawLuminance + luminanceFactor));

            return Color.FromArgb(color.A, ToColorByte(red), ToColorByte(green), ToColorByte(blue));
        }

        /// <summary>Converts color bytes to hue, saturation and lightness without using the alpha channel.</summary>
        /// <returns>The hue angle in degrees, followed by saturation and lightness as percentages.</returns>
        public (float Hue, float Saturation, float Lightness) ToHsl()
        {
            int red = color.R;
            int green = color.G;
            int blue = color.B;

            var max = Math.Max(red, Math.Max(green, blue));
            var min = Math.Min(red, Math.Min(green, blue));

            var delta = (max - min) / ByteMax;

            float hue;
            float saturation;
            float lightness;

            if (max <= 0)
            {
                return (0F, 0F, 0F);
            }

            saturation = 0.0F;
            lightness = (max + min) / ByteMax / LightnessAverageDivisor;

            if (delta <= 0.0)
            {
                return (0F, saturation * MaximumPercentage, lightness * MaximumPercentage);
            }

            saturation = delta / (1F - Math.Abs((lightness * LightnessAverageDivisor) - 1F));

            hue = max switch
            {
                _ when max == red => (green - blue) / ByteMax / delta,
                _ when max == green => GreenHueOffset + ((blue - red) / ByteMax / delta),
                _ => BlueHueOffset + ((red - green) / ByteMax / delta),
            };

            if (hue < 0)
            {
                hue += HueSectorCount;
            }

            return (hue * HueSectorAngle, saturation * MaximumPercentage, lightness * MaximumPercentage);
        }

        /// <summary>Converts color bytes to hue, saturation and brightness without using the alpha channel.</summary>
        /// <returns>The hue angle in degrees, followed by saturation and brightness as percentages.</returns>
        public (float Hue, float Saturation, float Value) ToHsv()
        {
            int red = color.R;
            int green = color.G;
            int blue = color.B;

            var max = Math.Max(red, Math.Max(green, blue));
            var min = Math.Min(red, Math.Min(green, blue));

            var delta = (max - min) / ByteMax;

            float hue;
            float saturation;
            float value;

            if (max <= 0)
            {
                return (0F, 0F, 0F);
            }

            saturation = delta / (max / ByteMax);
            value = max / ByteMax;

            if (delta <= 0.0)
            {
                return (0F, saturation * MaximumPercentage, value * MaximumPercentage);
            }

            hue = max switch
            {
                _ when max == red => (green - blue) / ByteMax / delta,
                _ when max == green => GreenHueOffset + ((blue - red) / ByteMax / delta),
                _ => BlueHueOffset + ((red - green) / ByteMax / delta),
            };

            if (hue < 0)
            {
                hue += HueSectorCount;
            }

            return (hue * HueSectorAngle, saturation * MaximumPercentage, value * MaximumPercentage);
        }
    }

    /// <summary>Converts hue and two color components to red, green and blue channels.</summary>
    /// <param name="hue">The hue angle in degrees.</param>
    extension(float hue)
    {
        /// <summary>Converts hue, saturation and lightness to red, green and blue channels.</summary>
        /// <param name="saturation">The saturation percentage.</param>
        /// <param name="lightness">The lightness percentage.</param>
        /// <returns>The red, green and blue channel integers. This method does not clamp them to byte range.</returns>
        public (int R, int G, int B) FromHslToRgb(float saturation, float lightness)
        {
            if (AlmostEquals(saturation, 0, ColorComparisonTolerance))
            {
                var color = (int)(lightness / MaximumPercentage * ByteMax);

                return (color, color, color);
            }

            lightness /= MaximumPercentage;
            saturation /= MaximumPercentage;

            var hueAngle = hue / FullHueAngle;

            return (
                CalcHslChannel(hueAngle + OneThirdHue, saturation, lightness),
                CalcHslChannel(hueAngle, saturation, lightness),
                CalcHslChannel(hueAngle - OneThirdHue, saturation, lightness));
        }

        /// <summary>Converts hue, saturation and brightness to red, green and blue channels.</summary>
        /// <param name="saturation">The saturation percentage. Near-zero values give a gray.</param>
        /// <param name="brightness">The brightness percentage.</param>
        /// <returns>The three channel integers. With percentages from 0 to 100, they range from 0 to 255.</returns>
        public (int R, int G, int B) FromHsvToRgb(float saturation, float brightness)
        {
            if (AlmostEquals(saturation, 0, ColorComparisonTolerance))
            {
                var channel = ToHsvChannel(brightness / MaximumPercentage);

                return (channel, channel, channel);
            }

            var normalizedHue = hue / FullHueAngle;
            brightness /= MaximumPercentage;
            saturation /= MaximumPercentage;

            var hueAngle = (normalizedHue - (float)Math.Floor(normalizedHue)) * HueSectorCount;
            var f = hueAngle - (float)Math.Floor(hueAngle);

            var p = brightness * (1.0F - saturation);
            var q = brightness * (1.0F - (saturation * f));
            var t = brightness * (1.0F - (saturation * (1.0F - f)));

            return (int)hueAngle switch
            {
                0 => ToHsvRgb(brightness, t, p),
                1 => ToHsvRgb(q, brightness, p),
                BlueHueSector => ToHsvRgb(p, brightness, t),
                MagentaHueSector => ToHsvRgb(p, q, brightness),
                RedHueSector => ToHsvRgb(t, p, brightness),
                YellowHueSector => ToHsvRgb(brightness, p, q),
                _ => (0, 0, 0),
            };
        }
    }

    /// <summary>Converts normalized HSV channels to RGB bytes.</summary>
    /// <param name="red">The red channel.</param>
    /// <param name="green">The green channel.</param>
    /// <param name="blue">The blue channel.</param>
    /// <returns>The RGB channels.</returns>
    private static (int R, int G, int B) ToHsvRgb(float red, float green, float blue) =>
        (ToHsvChannel(red), ToHsvChannel(green), ToHsvChannel(blue));

    /// <summary>Converts a normalized HSV channel to a byte-range integer.</summary>
    /// <param name="channel">The normalized channel.</param>
    /// <returns>The byte-range channel.</returns>
    private static int ToHsvChannel(float channel) => (int)((channel * ByteMax) + ChannelRoundingOffset);

    /// <summary>Calculates one color channel from its position in the hue rotation.</summary>
    /// <param name="color">The hue fraction for the channel, offset by a third of a turn for red or blue.</param>
    /// <param name="saturation">The saturation fraction from 0 to 1.</param>
    /// <param name="lightness">The lightness fraction from 0 to 1.</param>
    /// <returns>The resulting channel as an integer scaled to the byte range.</returns>
    private static int CalcHslChannel(float color, float saturation, float lightness)
    {
        float num1;
        float num2;

        if (color > 1)
        {
            color--;
        }

        if (color < 0)
        {
            color++;
        }

        num1 =
            lightness < NormalizedMidpoint
                ? lightness * (1F + saturation)
                : lightness + saturation - (lightness * saturation);

        num2 = lightness + lightness - num1;

        if (color * HueSectorCount < 1)
        {
            return (int)((num2 + ((num1 - num2) * HueSectorCount * color)) * ByteMax);
        }

        if (color + color < 1)
        {
            return (int)(num1 * ByteMax);
        }

        return color * HslUpperSegmentScale < HslUpperSegmentBoundary
            ? (int)((num2 + ((num1 - num2) * (TwoThirdsHue - color) * HueSectorCount)) * ByteMax)
            : (int)(num2 * ByteMax);
    }

    /// <summary>Compares two numbers using an absolute tolerance.</summary>
    /// <param name="numberOne">The number to test.</param>
    /// <param name="numberTwo">The center of the tolerance range.</param>
    /// <param name="precision">The distance allowed on either side. A nonpositive value uses the smallest positive float.</param>
    /// <returns>True if the first number falls within the inclusive range; otherwise, false.</returns>
    private static bool AlmostEquals(float numberOne, float numberTwo, float precision = 0)
    {
        if (precision <= 0)
        {
            precision = float.Epsilon;
        }

        return numberOne >= (numberTwo - precision) && numberOne <= (numberTwo + precision);
    }

    /// <summary>Clamps a number to the normal percentage range.</summary>
    /// <param name="value">The proposed percentage.</param>
    /// <returns>0 below the range, 100 above the range, or the original value otherwise.</returns>
    private static float ToPercentage(float value) =>
        value switch
        {
            > MaximumPercentage => MaximumPercentage,
            < 0F => 0F,
            _ => value,
        };

    /// <summary>Clamps an integer to the range of a color byte.</summary>
    /// <param name="value">The proposed color channel.</param>
    /// <returns>The value as a byte, limited to 0 through 255.</returns>
    private static byte ToColorByte(int value)
    {
        if (value > byte.MaxValue)
        {
            value = byte.MaxValue;
        }
        else if (value < byte.MinValue)
        {
            value = byte.MinValue;
        }

        return Convert.ToByte(value);
    }
}
