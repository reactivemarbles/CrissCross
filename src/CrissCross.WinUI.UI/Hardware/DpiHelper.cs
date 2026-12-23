// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using WinRT.Interop;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Hardware;
#else
namespace CrissCross.WinUI.UI.Hardware;
#endif

/// <summary>Reads the DPI of windows and converts between effective and physical pixels.</summary>
internal static class DpiHelper
{
    /// <summary>The DPI of a monitor that is not scaled.</summary>
    internal const int DefaultDpi = 96;

    /// <summary>Gets the DPI of a window.</summary>
    /// <param name="window">The window, or null for the default DPI.</param>
    /// <returns>The DPI of the monitor that shows the window.</returns>
    internal static DisplayDpi GetWindowDpi(Window? window) =>
        window is null ? new(DefaultDpi, DefaultDpi) : GetWindowDpi(WindowNative.GetWindowHandle(window));

    /// <summary>Gets the DPI of a window.</summary>
    /// <param name="windowHandle">The native handle of the window.</param>
    /// <returns>The DPI of the monitor that shows the window, or the default DPI if the window does not exist.</returns>
    internal static DisplayDpi GetWindowDpi(nint windowHandle)
    {
        if (!NativeMethods.IsValidWindow(windowHandle))
        {
            return new(DefaultDpi, DefaultDpi);
        }

        var dpi = (int)NativeMethods.GetDpiForWindow(windowHandle);
        return new(dpi, dpi);
    }

    /// <summary>Converts a position in effective pixels to physical pixels.</summary>
    /// <param name="point">The position in effective pixels.</param>
    /// <param name="dpi">The DPI of the window.</param>
    /// <returns>The position in physical pixels.</returns>
    internal static Point LogicalPixelsToDevice(Point point, in DisplayDpi dpi) =>
        new(point.X * dpi.DpiScaleX, point.Y * dpi.DpiScaleY);

    /// <summary>Converts a position in physical pixels to effective pixels.</summary>
    /// <param name="point">The position in physical pixels.</param>
    /// <param name="dpi">The DPI of the window.</param>
    /// <returns>The position in effective pixels.</returns>
    internal static Point DevicePixelsToLogical(Point point, in DisplayDpi dpi) =>
        new(point.X / dpi.DpiScaleX, point.Y / dpi.DpiScaleY);
}
