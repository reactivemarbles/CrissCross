// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.Graphics;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Computes window sizes and positions.</summary>
internal static class WindowPlacement
{
    /// <summary>The DPI of a monitor that is not scaled.</summary>
    private const double DefaultDpi = 96;

    /// <summary>The number of sides that share the free space.</summary>
    private const int Sides = 2;

    /// <summary>Gets the display scale of a DPI.</summary>
    /// <param name="dpi">The DPI, or zero when it is unknown.</param>
    /// <returns>The number of physical pixels in one effective pixel.</returns>
    internal static double GetScale(uint dpi) => dpi == 0 ? 1 : dpi / DefaultDpi;

    /// <summary>Converts a length to physical pixels.</summary>
    /// <param name="length">The length in effective pixels.</param>
    /// <param name="scale">The display scale.</param>
    /// <returns>The rounded length. It is zero for a length that is not a positive number.</returns>
    internal static int ToPixels(double length, double scale) =>
        double.IsFinite(length) && length > 0 ? (int)Math.Round(length * scale, MidpointRounding.AwayFromZero) : 0;

    /// <summary>Converts an area to physical pixels.</summary>
    /// <param name="area">The area in effective pixels.</param>
    /// <param name="scale">The display scale.</param>
    /// <returns>The smallest area on whole pixels that covers it.</returns>
    internal static RectInt32 ToPixels(Rect area, double scale)
    {
        if (area.IsEmpty)
        {
            return default;
        }

        var left = (int)Math.Floor(area.X * scale);
        var top = (int)Math.Floor(area.Y * scale);
        return new(
            left,
            top,
            (int)Math.Ceiling((area.X + area.Width) * scale) - left,
            (int)Math.Ceiling((area.Y + area.Height) * scale) - top);
    }

    /// <summary>Gets the position that centers a window in an area.</summary>
    /// <param name="area">The area, such as the part of the screen that windows may use.</param>
    /// <param name="size">The size of the window.</param>
    /// <returns>The position. A window that is larger than the area starts at its top left corner.</returns>
    internal static PointInt32 Center(RectInt32 area, SizeInt32 size) =>
        new(
            area.X + (Math.Max(0, area.Width - size.Width) / Sides),
            area.Y + (Math.Max(0, area.Height - size.Height) / Sides));

    /// <summary>Gets the padding that keeps the content of a maximized window on the screen.</summary>
    /// <param name="client">The size of the content in physical pixels.</param>
    /// <param name="workArea">The size of the usable screen in physical pixels.</param>
    /// <param name="scale">The display scale.</param>
    /// <returns>The padding in effective pixels. It is zero when the content fits.</returns>
    internal static Thickness GetMaximizedPadding(SizeInt32 client, SizeInt32 workArea, double scale)
    {
        var horizontal = Math.Max(0, client.Width - workArea.Width) / (Sides * scale);
        var vertical = Math.Max(0, client.Height - workArea.Height) / (Sides * scale);
        return new(horizontal, vertical, horizontal, vertical);
    }
}
