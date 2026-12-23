// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WinRT.Interop;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.TaskBar;
#else
namespace CrissCross.WinUI.UI.TaskBar;
#endif

/// <summary>Shows progress on the taskbar button of a window.</summary>
public static class TaskBarProgress
{
    /// <summary>The full amount used when a caller gives a percentage.</summary>
    private const int MaximumProgressValue = 100;

    /// <summary>Changes the progress state of a window.</summary>
    /// <param name="window">The window. A null window is ignored.</param>
    /// <param name="taskBarProgressState">The state to show.</param>
    /// <returns><see langword="true"/> if the taskbar accepted the state.</returns>
    public static bool SetState(Window? window, TaskBarProgressState taskBarProgressState) =>
        window is not null && SetState(WindowNative.GetWindowHandle(window), taskBarProgressState);

    /// <summary>Changes the progress state of a window.</summary>
    /// <param name="windowHandle">The native handle of the window.</param>
    /// <param name="taskBarProgressState">The state to show.</param>
    /// <returns><see langword="true"/> if the taskbar accepted the state.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool SetState(nint windowHandle, TaskBarProgressState taskBarProgressState) =>
        TaskbarInterop.SetState(windowHandle, taskBarProgressState);

    /// <summary>Shows a percentage on a window.</summary>
    /// <param name="window">The window. A null window is ignored.</param>
    /// <param name="taskBarProgressState">The state to show.</param>
    /// <param name="current">The percentage. It is limited to the range from 0 to 100.</param>
    /// <returns><see langword="true"/> if the taskbar accepted the values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool SetValue(Window? window, TaskBarProgressState taskBarProgressState, int current) =>
        SetValue(window, taskBarProgressState, Math.Clamp(current, 0, MaximumProgressValue), MaximumProgressValue);

    /// <summary>Shows a part of a total on a window.</summary>
    /// <param name="window">The window. A null window is ignored.</param>
    /// <param name="taskBarProgressState">The state to show.</param>
    /// <param name="current">The completed amount.</param>
    /// <param name="total">The full amount.</param>
    /// <returns><see langword="true"/> if the taskbar accepted the values.</returns>
    public static bool SetValue(Window? window, TaskBarProgressState taskBarProgressState, int current, int total) =>
        window is not null && SetValue(WindowNative.GetWindowHandle(window), taskBarProgressState, current, total);

    /// <summary>Shows a percentage on a window.</summary>
    /// <param name="windowHandle">The native handle of the window.</param>
    /// <param name="taskBarProgressState">The state to show.</param>
    /// <param name="current">The percentage. It is limited to the range from 0 to 100.</param>
    /// <returns><see langword="true"/> if the taskbar accepted the values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool SetValue(nint windowHandle, TaskBarProgressState taskBarProgressState, int current) =>
        SetValue(windowHandle, taskBarProgressState, Math.Clamp(current, 0, MaximumProgressValue), MaximumProgressValue);

    /// <summary>Shows a part of a total on a window.</summary>
    /// <param name="windowHandle">The native handle of the window.</param>
    /// <param name="taskBarProgressState">The state to show.</param>
    /// <param name="current">The completed amount.</param>
    /// <param name="total">The full amount.</param>
    /// <returns><see langword="true"/> if the taskbar accepted the values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool SetValue(nint windowHandle, TaskBarProgressState taskBarProgressState, int current, int total) =>
        TaskbarInterop.SetValue(windowHandle, taskBarProgressState, current, total);
}
