// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Interop;
#else
namespace CrissCross.WinUI.UI.Interop;
#endif

/// <summary>Calls the Windows functions that WinUI has no equivalent for.</summary>
internal static partial class NativeMethods
{
    /// <summary>The attribute that selects a dark window frame.</summary>
    private const uint UseImmersiveDarkMode = 20;

    /// <summary>The attribute that selects the shape of the window corners.</summary>
    private const uint WindowCornerPreferenceAttribute = 33;

    /// <summary>The attribute that selects the material behind the window.</summary>
    private const uint SystemBackdropType = 38;

    /// <summary>Checks whether a handle identifies a window.</summary>
    /// <param name="windowHandle">The handle to check.</param>
    /// <returns><see langword="true"/> if the window exists.</returns>
    internal static bool IsValidWindow(nint windowHandle) => windowHandle != 0 && IsWindow(windowHandle);

    /// <summary>Gets the DPI of the monitor that shows a window.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <returns>The DPI, or zero for a window that does not exist.</returns>
    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial uint GetDpiForWindow(nint windowHandle);

    /// <summary>Selects a dark or a light window frame.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="isDark"><see langword="true"/> for a dark frame.</param>
    /// <returns><see langword="true"/> if Windows accepted the change.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool SetDarkMode(nint windowHandle, bool isDark) =>
        SetAttribute(windowHandle, UseImmersiveDarkMode, isDark ? 1 : 0);

    /// <summary>Selects the shape of the window corners.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="preference">The DWM corner value.</param>
    /// <returns><see langword="true"/> if Windows accepted the change.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool SetCornerPreference(nint windowHandle, int preference) =>
        SetAttribute(windowHandle, WindowCornerPreferenceAttribute, preference);

    /// <summary>Selects the material behind the window.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="backdrop">The DWM material value.</param>
    /// <returns><see langword="true"/> if Windows accepted the change.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool SetBackdrop(nint windowHandle, int backdrop) =>
        SetAttribute(windowHandle, SystemBackdropType, backdrop);

    /// <summary>Writes one integer window attribute.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="attribute">The attribute to write.</param>
    /// <param name="value">The new value.</param>
    /// <returns><see langword="true"/> if Windows accepted the change.</returns>
    private static bool SetAttribute(nint windowHandle, uint attribute, int value) =>
        IsValidWindow(windowHandle) && DwmSetWindowAttribute(windowHandle, attribute, in value, sizeof(int)) == 0;

    /// <summary>Checks whether a handle identifies a window.</summary>
    /// <param name="windowHandle">The handle to check.</param>
    /// <returns><see langword="true"/> if the window exists.</returns>
    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool IsWindow(nint windowHandle);

    /// <summary>Writes a window attribute of the Desktop Window Manager.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="attribute">The attribute to write.</param>
    /// <param name="value">The new value.</param>
    /// <param name="size">The size of the value in bytes.</param>
    /// <returns>Zero on success; otherwise, an error code.</returns>
    [LibraryImport("dwmapi.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int DwmSetWindowAttribute(nint windowHandle, uint attribute, in int value, int size);
}
