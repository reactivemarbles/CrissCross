// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Holds the math of the color square in a <see cref="SquareSlider"/>.</summary>
internal static class SquareGradient
{
    /// <summary>The number of bytes for one pixel.</summary>
    internal const int BytesPerPixel = 4;

    /// <summary>The position of the green byte in a pixel.</summary>
    private const int GreenOffset = 1;

    /// <summary>The position of the red byte in a pixel.</summary>
    private const int RedOffset = 2;

    /// <summary>The position of the alpha byte in a pixel.</summary>
    private const int AlphaOffset = 3;

    /// <summary>Draws the colors of one hue. Saturation grows to the right, and value or lightness grows to the top.</summary>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <param name="hue">The hue in degrees.</param>
    /// <param name="pickerType">The color space.</param>
    /// <returns>The pixels as blue, green, red and alpha bytes.</returns>
    internal static byte[] CreatePixels(int width, int height, double hue, PickerType pickerType)
    {
        var pixels = new byte[width * height * BytesPerPixel];
        var position = 0;
        for (var row = 0; row < height; row++)
        {
            var vertical = (height - 1 - row) / (double)Math.Max(1, height - 1);
            for (var column = 0; column < width; column++)
            {
                var saturation = column / (double)Math.Max(1, width - 1);
                var (red, green, blue) = pickerType == PickerType.HSV
                    ? ColorSpaceHelper.HsvToRgb(hue, saturation, vertical)
                    : ColorSpaceHelper.HslToRgb(hue, saturation, vertical);
                pixels[position] = (byte)(blue * byte.MaxValue);
                pixels[position + GreenOffset] = (byte)(green * byte.MaxValue);
                pixels[position + RedOffset] = (byte)(red * byte.MaxValue);
                pixels[position + AlphaOffset] = byte.MaxValue;
                position += BytesPerPixel;
            }
        }

        return pixels;
    }

    /// <summary>Gets the position of a coordinate on an axis.</summary>
    /// <param name="value">The coordinate.</param>
    /// <param name="range">The coordinate at the end of the axis.</param>
    /// <param name="length">The length of the axis.</param>
    /// <returns>The distance from the start of the axis. It is zero when the axis has no range.</returns>
    internal static double GetOffset(double value, double range, double length) => range == 0D ? 0D : length * value / range;

    /// <summary>Gets the coordinate at a position on an axis.</summary>
    /// <param name="offset">The distance from the start of the axis.</param>
    /// <param name="length">The length of the axis.</param>
    /// <param name="range">The coordinate at the end of the axis.</param>
    /// <returns>The coordinate from zero to the range.</returns>
    internal static double GetCoordinate(double offset, double length, double range) =>
        length <= 0D ? 0D : Math.Clamp(offset / length, 0D, 1D) * range;
}
