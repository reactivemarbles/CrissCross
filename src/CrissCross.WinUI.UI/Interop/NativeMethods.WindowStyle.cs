// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Interop;
#else
namespace CrissCross.WinUI.UI.Interop;
#endif

/// <summary>Calls the Windows functions that WinUI has no equivalent for.</summary>
internal static partial class NativeMethods
{
    /// <summary>The system metric for the width of the resize frame.</summary>
    internal const int ResizeFrameWidth = 32;

    /// <summary>The system metric for the height of the resize frame.</summary>
    internal const int ResizeFrameHeight = 33;

    /// <summary>The system metric for the padding around the resize frame.</summary>
    internal const int PaddedBorder = 92;

    /// <summary>The message that carries a system menu command.</summary>
    private const uint SystemCommandMessage = 0x0112;

    /// <summary>The system menu command that closes the window.</summary>
    private const nint CloseCommand = 0xF060;

    /// <summary>The system menu command that maximizes the window.</summary>
    private const uint MaximizeCommand = 0xF030;

    /// <summary>The system menu command that restores the window.</summary>
    private const uint RestoreCommand = 0xF120;

    /// <summary>The system menu command that moves the window.</summary>
    private const uint MoveCommand = 0xF010;

    /// <summary>The system menu command that resizes the window.</summary>
    private const uint SizeCommand = 0xF000;

    /// <summary>The menu flag that disables a command and grays its text.</summary>
    private const uint MenuGrayed = 1;

    /// <summary>The menu flag that makes the menu return the chosen command.</summary>
    private const uint ReturnCommand = 0x0100;

    /// <summary>The index of the owner in the window data.</summary>
    private const int OwnerIndex = -8;

    /// <summary>The size of a pointer in a 64-bit process.</summary>
    private const int PointerSize64 = 8;

    /// <summary>Reads a system metric for a DPI.</summary>
    /// <param name="index">The metric to read.</param>
    /// <param name="dpi">The DPI to scale the metric for.</param>
    /// <returns>The metric in physical pixels.</returns>
    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial int GetSystemMetricsForDpi(int index, uint dpi);

    /// <summary>Asks a window to close, as its own close button does.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <returns><see langword="true"/> if the request was queued.</returns>
    internal static bool RequestClose(nint windowHandle) =>
        IsValidWindow(windowHandle) && PostMessage(windowHandle, SystemCommandMessage, CloseCommand, 0);

    /// <summary>Shows the system menu of a window and runs the chosen command.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="x">The horizontal position in physical screen pixels.</param>
    /// <param name="y">The vertical position in physical screen pixels.</param>
    /// <param name="isMaximized"><see langword="true"/> if the window is maximized, so that it cannot move or resize.</param>
    internal static void ShowSystemMenu(nint windowHandle, int x, int y, bool isMaximized)
    {
        if (!IsValidWindow(windowHandle))
        {
            return;
        }

        var menu = GetSystemMenu(windowHandle, false);
        if (menu == 0)
        {
            return;
        }

        _ = EnableMenuItem(menu, RestoreCommand, isMaximized ? 0 : MenuGrayed);
        _ = EnableMenuItem(menu, MoveCommand, isMaximized ? MenuGrayed : 0);
        _ = EnableMenuItem(menu, SizeCommand, isMaximized ? MenuGrayed : 0);
        _ = EnableMenuItem(menu, MaximizeCommand, isMaximized ? MenuGrayed : 0);

        var command = TrackPopupMenuEx(menu, ReturnCommand, x, y, windowHandle, 0);
        if (command == 0)
        {
            return;
        }

        _ = PostMessage(windowHandle, SystemCommandMessage, command, 0);
    }

    /// <summary>Keeps a window in front of another one.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="ownerHandle">The window to stay in front of, or zero for none.</param>
    internal static void SetOwner(nint windowHandle, nint ownerHandle)
    {
        if (!IsValidWindow(windowHandle))
        {
            return;
        }

        if (nint.Size == PointerSize64)
        {
            _ = SetWindowLongPtr64(windowHandle, OwnerIndex, ownerHandle);
            return;
        }

        _ = SetWindowLong32(windowHandle, OwnerIndex, (int)ownerHandle);
    }

    /// <summary>Turns mouse and keyboard input of a window on or off.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="isEnabled"><see langword="true"/> to accept input.</param>
    /// <returns><see langword="true"/> if the window did not accept input before the call.</returns>
    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool EnableWindow(nint windowHandle, [MarshalAs(UnmanagedType.Bool)] bool isEnabled);

    /// <summary>Converts a position in a window to a position on the screen.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="point">The position in physical pixels. It is replaced by the screen position.</param>
    /// <returns><see langword="true"/> on success.</returns>
    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool ClientToScreen(nint windowHandle, ref ScreenPoint point);

    /// <summary>Queues a message for a window.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="message">The message.</param>
    /// <param name="wordParameter">The first message value.</param>
    /// <param name="longParameter">The second message value.</param>
    /// <returns><see langword="true"/> on success.</returns>
    [LibraryImport("user32.dll", EntryPoint = "PostMessageW")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PostMessage(nint windowHandle, uint message, nint wordParameter, nint longParameter);

    /// <summary>Gets the system menu of a window.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="revert"><see langword="true"/> to reset the menu to its default.</param>
    /// <returns>The menu, or zero when the window has none.</returns>
    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial nint GetSystemMenu(nint windowHandle, [MarshalAs(UnmanagedType.Bool)] bool revert);

    /// <summary>Enables or grays a menu command.</summary>
    /// <param name="menu">The menu.</param>
    /// <param name="command">The command.</param>
    /// <param name="flags">The new state.</param>
    /// <returns>The earlier state.</returns>
    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int EnableMenuItem(nint menu, uint command, uint flags);

    /// <summary>Shows a menu and waits for a choice.</summary>
    /// <param name="menu">The menu.</param>
    /// <param name="flags">The options of the menu.</param>
    /// <param name="x">The horizontal screen position.</param>
    /// <param name="y">The vertical screen position.</param>
    /// <param name="windowHandle">The window that owns the menu.</param>
    /// <param name="parameters">The area to avoid, or zero.</param>
    /// <returns>The chosen command, or zero.</returns>
    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int TrackPopupMenuEx(nint menu, uint flags, int x, int y, nint windowHandle, nint parameters);

    /// <summary>Writes a value to the window data in a 64-bit process.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="index">The value to write.</param>
    /// <param name="value">The new value.</param>
    /// <returns>The earlier value.</returns>
    [LibraryImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial nint SetWindowLongPtr64(nint windowHandle, int index, nint value);

    /// <summary>Writes a value to the window data in a 32-bit process.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="index">The value to write.</param>
    /// <param name="value">The new value.</param>
    /// <returns>The earlier value.</returns>
    [LibraryImport("user32.dll", EntryPoint = "SetWindowLongW")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int SetWindowLong32(nint windowHandle, int index, int value);
}
