// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Hardware;
#else
namespace CrissCross.WPF.UI.Hardware;
#endif

/// <summary>Reads window DPI and converts between WPF logical units and device pixels.</summary>
internal static class DpiHelper
{
    /// <summary>Defines the default WPF resolution of 96 dots per inch.</summary>
    internal const int DefaultDpi = 96;

    /// <summary>Stores the current thread's transform from logical units to device pixels.</summary>
    [ThreadStatic]
    private static Matrix _transformToDevice;

    /// <summary>Stores the current thread's transform from device pixels to logical units.</summary>
    [ThreadStatic]
    private static Matrix _transformToDip;

    /// <summary>Gets both DPI axes for a WPF window.</summary>
    /// <param name="window">The window to query, or <see langword="null"/> to use the default DPI.</param>
    /// <returns>The window DPI, or 96 on both axes if the window has no valid handle.</returns>
    internal static DisplayDpi GetWindowDpi(Window? window) => window is null
        ? new DisplayDpi(DefaultDpi, DefaultDpi)
        : GetWindowDpi(new WindowInteropHelper(window).Handle);

    /// <summary>Gets both DPI axes for a native window handle.</summary>
    /// <param name="windowHandle">The window handle to query.</param>
    /// <returns>The window DPI, or 96 on both axes if the handle is zero or invalid.</returns>
    internal static DisplayDpi GetWindowDpi(IntPtr windowHandle)
    {
        if (windowHandle == IntPtr.Zero || !UnsafeNativeMethods.IsValidWindow(windowHandle))
        {
            return new(DefaultDpi, DefaultDpi);
        }

        var windowDpi = (int)User32.GetDpiForWindow(windowHandle);

        return new(windowDpi, windowDpi);
    }

    /// <summary>Gets the DPI values when no visual is available.</summary>
    /// <returns>The standard WPF device-independent DPI values.</returns>
    internal static DisplayDpi GetSystemDpi() => new(DefaultDpi, DefaultDpi);

    /// <summary>Converts a point in WPF units of 1/96 inch to device pixels.</summary>
    /// <param name="logicalPoint">The point in WPF coordinates.</param>
    /// <param name="dpiScaleX">The horizontal scale factor.</param>
    /// <param name="dpiScaleY">The vertical scale factor.</param>
    /// <returns>The point scaled to device pixels.</returns>
    internal static Point LogicalPixelsToDevice(Point logicalPoint, double dpiScaleX, double dpiScaleY)
    {
        _transformToDevice = Matrix.Identity;
        _transformToDevice.Scale(dpiScaleX, dpiScaleY);

        return _transformToDevice.Transform(logicalPoint);
    }

    /// <summary>Converts a point in device pixels to WPF units of 1/96 inch.</summary>
    /// <param name="devicePoint">The point in device pixels.</param>
    /// <param name="dpiScaleX">The nonzero horizontal scale factor.</param>
    /// <param name="dpiScaleY">The nonzero vertical scale factor.</param>
    /// <returns>The point scaled to WPF coordinates.</returns>
    internal static Point DevicePixelsToLogical(Point devicePoint, double dpiScaleX, double dpiScaleY)
    {
        _transformToDip = Matrix.Identity;
        _transformToDip.Scale(1D / dpiScaleX, 1D / dpiScaleY);

        return _transformToDip.Transform(devicePoint);
    }

    /// <summary>Converts a rectangle from WPF units to device pixels.</summary>
    /// <param name="logicalRectangle">The rectangle in WPF coordinates.</param>
    /// <param name="dpiScaleX">The horizontal scale factor.</param>
    /// <param name="dpiScaleY">The vertical scale factor.</param>
    /// <returns>A rectangle with both corners scaled to device pixels.</returns>
    internal static Rect LogicalRectToDevice(Rect logicalRectangle, double dpiScaleX, double dpiScaleY)
    {
        var topLeft = LogicalPixelsToDevice(
            new(logicalRectangle.Left, logicalRectangle.Top),
            dpiScaleX,
            dpiScaleY);
        var bottomRight = LogicalPixelsToDevice(
            new(logicalRectangle.Right, logicalRectangle.Bottom),
            dpiScaleX,
            dpiScaleY);

        return new(topLeft, bottomRight);
    }

    /// <summary>Converts a rectangle from device pixels to WPF units.</summary>
    /// <param name="deviceRectangle">The rectangle in device pixels.</param>
    /// <param name="dpiScaleX">The nonzero horizontal scale factor.</param>
    /// <param name="dpiScaleY">The nonzero vertical scale factor.</param>
    /// <returns>A rectangle with both corners scaled to WPF coordinates.</returns>
    internal static Rect DeviceRectToLogical(Rect deviceRectangle, double dpiScaleX, double dpiScaleY)
    {
        var topLeft = DevicePixelsToLogical(new(deviceRectangle.Left, deviceRectangle.Top), dpiScaleX, dpiScaleY);
        var bottomRight = DevicePixelsToLogical(
            new(deviceRectangle.Right, deviceRectangle.Bottom),
            dpiScaleX,
            dpiScaleY);

        return new(topLeft, bottomRight);
    }

    /// <summary>Converts a width and height from WPF units to device pixels.</summary>
    /// <param name="logicalSize">The dimensions in WPF units.</param>
    /// <param name="dpiScaleX">The horizontal scale factor.</param>
    /// <param name="dpiScaleY">The vertical scale factor.</param>
    /// <returns>The dimensions scaled to device pixels.</returns>
    internal static Size LogicalSizeToDevice(Size logicalSize, double dpiScaleX, double dpiScaleY)
    {
        var pt = LogicalPixelsToDevice(new(logicalSize.Width, logicalSize.Height), dpiScaleX, dpiScaleY);

        return new Size { Width = pt.X, Height = pt.Y };
    }

    /// <summary>Converts a width and height from device pixels to WPF units.</summary>
    /// <param name="deviceSize">The dimensions in device pixels.</param>
    /// <param name="dpiScaleX">The nonzero horizontal scale factor.</param>
    /// <param name="dpiScaleY">The nonzero vertical scale factor.</param>
    /// <returns>The dimensions scaled to WPF units.</returns>
    internal static Size DeviceSizeToLogical(Size deviceSize, double dpiScaleX, double dpiScaleY)
    {
        var pt = DevicePixelsToLogical(new(deviceSize.Width, deviceSize.Height), dpiScaleX, dpiScaleY);

        return new(pt.X, pt.Y);
    }

    /// <summary>Converts all four thickness values from WPF units to device pixels.</summary>
    /// <param name="logicalThickness">The four edge values in WPF units.</param>
    /// <param name="dpiScaleX">The scale factor for the left and right edges.</param>
    /// <param name="dpiScaleY">The scale factor for the top and bottom edges.</param>
    /// <returns>The thickness scaled to device pixels.</returns>
    internal static Thickness LogicalThicknessToDevice(Thickness logicalThickness, double dpiScaleX, double dpiScaleY)
    {
        var topLeft = LogicalPixelsToDevice(
            new(logicalThickness.Left, logicalThickness.Top),
            dpiScaleX,
            dpiScaleY);
        var bottomRight = LogicalPixelsToDevice(
            new(logicalThickness.Right, logicalThickness.Bottom),
            dpiScaleX,
            dpiScaleY);

        return new(topLeft.X, topLeft.Y, bottomRight.X, bottomRight.Y);
    }
}
