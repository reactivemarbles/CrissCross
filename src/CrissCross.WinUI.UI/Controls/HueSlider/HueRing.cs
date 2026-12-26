// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Holds the math of the color circle in a <see cref="HueSlider"/>.</summary>
internal static class HueRing
{
    /// <summary>The number of bytes for one pixel.</summary>
    internal const int BytesPerPixel = 4;

    /// <summary>The number of degrees in a full circle.</summary>
    internal const double DegreesInFullCircle = 360D;

    /// <summary>The position of the green byte in a pixel.</summary>
    private const int GreenOffset = 1;

    /// <summary>The position of the red byte in a pixel.</summary>
    private const int RedOffset = 2;

    /// <summary>The position of the alpha byte in a pixel.</summary>
    private const int AlphaOffset = 3;

    /// <summary>The number of degrees in half a circle.</summary>
    private const double DegreesInHalfCircle = 180D;

    /// <summary>The number of colors between which the hue moves.</summary>
    private const double SectorCount = 6D;

    /// <summary>The distance in sectors from the first channel to the second channel.</summary>
    private const double GreenSector = 4D;

    /// <summary>The distance in sectors from the first channel to the third channel.</summary>
    private const double BlueSector = 2D;

    /// <summary>The inner radius as a part of the outer edge of the picture.</summary>
    private const double InnerRadius = 0.84D;

    /// <summary>The outer radius as a part of the outer edge of the picture.</summary>
    private const double OuterRadius = 0.992D;

    /// <summary>The position of the middle of a pixel.</summary>
    private const double HalfPixel = 0.5D;

    /// <summary>Gets the hue at a position. Red is on the left, and the hue grows clockwise.</summary>
    /// <param name="x">The distance to the right of the center.</param>
    /// <param name="y">The distance below the center.</param>
    /// <returns>The hue from 0 to 360 degrees, or null at the center.</returns>
    internal static double? GetHue(double x, double y) =>
        x is 0D && y is 0D ? null : (Math.Atan2(y, x) * DegreesInHalfCircle / Math.PI) + DegreesInHalfCircle;

    /// <summary>Gets the hue after a turn of the mouse wheel.</summary>
    /// <param name="hue">The hue before the turn.</param>
    /// <param name="degrees">The number of degrees to add.</param>
    /// <returns>The hue from 0 up to, but not including, 360 degrees.</returns>
    internal static double Turn(double hue, double degrees)
    {
        var turned = (hue + degrees) % DegreesInFullCircle;
        if (turned >= 0D)
        {
            return turned;
        }

        // A tiny negative angle rounds to the full circle.
        turned += DegreesInFullCircle;
        return turned < DegreesInFullCircle ? turned : 0D;
    }

    /// <summary>Draws the ring with all hues.</summary>
    /// <param name="size">The width and the height of the picture in pixels.</param>
    /// <returns>The pixels as blue, green, red and alpha bytes, with the colors multiplied by alpha.</returns>
    internal static byte[] CreatePixels(int size)
    {
        var pixels = new byte[size * size * BytesPerPixel];
        var center = size * HalfPixel;
        var position = 0;
        for (var row = 0; row < size; row++)
        {
            var y = row + HalfPixel - center;
            for (var column = 0; column < size; column++)
            {
                var x = column + HalfPixel - center;
                var radius = Math.Sqrt((x * x) + (y * y));
                var coverage = Math.Min(
                    Math.Clamp(radius - (InnerRadius * center) + HalfPixel, 0D, 1D),
                    Math.Clamp((OuterRadius * center) - radius + HalfPixel, 0D, 1D));
                if (coverage > 0D)
                {
                    WritePixel(pixels.AsSpan(position, BytesPerPixel), GetHue(x, y) ?? 0D, coverage * byte.MaxValue);
                }

                position += BytesPerPixel;
            }
        }

        return pixels;
    }

    /// <summary>Writes one pixel of the ring.</summary>
    /// <param name="pixel">The four bytes of the pixel.</param>
    /// <param name="hue">The hue in degrees.</param>
    /// <param name="alpha">The alpha value from 0 to 255.</param>
    private static void WritePixel(Span<byte> pixel, double hue, double alpha)
    {
        var sector = hue * SectorCount / DegreesInFullCircle;
        pixel[0] = (byte)Math.Round(GetChannel(sector + BlueSector) * alpha);
        pixel[GreenOffset] = (byte)Math.Round(GetChannel(sector + GreenSector) * alpha);
        pixel[RedOffset] = (byte)Math.Round(GetChannel(sector) * alpha);
        pixel[AlphaOffset] = (byte)Math.Round(alpha);
    }

    /// <summary>Gets the strength of a color channel.</summary>
    /// <param name="sector">The position on the circle in sectors, from the channel's own color.</param>
    /// <returns>The strength from 0 to 1.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double GetChannel(double sector) =>
        Math.Clamp(Math.Abs((sector % SectorCount) - (SectorCount * HalfPixel)) - 1D, 0D, 1D);
}
