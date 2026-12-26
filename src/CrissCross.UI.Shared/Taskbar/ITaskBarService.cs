// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !CRISSCROSS_WINUI
using Window = System.Windows.Window;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Reads and updates progress indicators on Windows taskbar buttons.</summary>
public interface ITaskBarService
{
    /// <summary>Gets the progress state recorded for a native window handle.</summary>
    /// <param name="windowHandle">The handle of the window whose taskbar button to query.</param>
    /// <returns>The recorded state, or <see cref="TaskBarProgressState.None"/> if none was set.</returns>
    TaskBarProgressState GetState(IntPtr windowHandle);

    /// <summary>Gets the progress state recorded for a window.</summary>
    /// <param name="window">The window whose taskbar button to query.</param>
    /// <returns>The recorded state, or <see cref="TaskBarProgressState.None"/> if the window is null or has no recorded state.</returns>
    TaskBarProgressState GetState(Window? window);

    /// <summary>Changes the taskbar progress state for a native window handle.</summary>
    /// <param name="windowHandle">The handle of the window whose taskbar button to update.</param>
    /// <param name="taskBarProgressState">The state to display, such as normal, paused, or error.</param>
    /// <returns><see langword="true"/> if the operation succeeds. <see langword="false"/> otherwise.</returns>
    bool SetState(IntPtr windowHandle, TaskBarProgressState taskBarProgressState);

    /// <summary>Changes the taskbar progress state for a window.</summary>
    /// <param name="window">The window whose taskbar button to update.</param>
    /// <param name="taskBarProgressState">The state to display, such as normal, paused, or error.</param>
    /// <returns><see langword="true"/> if the operation succeeds. <see langword="false"/> otherwise.</returns>
    bool SetState(Window? window, TaskBarProgressState taskBarProgressState);

    /// <summary>Sets both the progress amount and display state for a native window handle.</summary>
    /// <param name="windowHandle">The handle of the window whose taskbar button to update.</param>
    /// <param name="taskBarProgressState">The display state to apply.</param>
    /// <param name="current">The completed units of work.</param>
    /// <param name="total">The total units of work at completion.</param>
    /// <returns><see langword="true"/> if the operation succeeds. <see langword="false"/> otherwise.</returns>
    bool SetValue(IntPtr windowHandle, TaskBarProgressState taskBarProgressState, int current, int total);

    /// <summary>Sets progress for a native window handle using its recorded state or normal if no state was set.</summary>
    /// <param name="windowHandle">The handle of the window whose taskbar button to update.</param>
    /// <param name="current">The completed units of work.</param>
    /// <param name="max">The total units of work at completion.</param>
    /// <returns><see langword="true"/> if the operation succeeds. <see langword="false"/> otherwise.</returns>
    bool SetValue(IntPtr windowHandle, int current, int max);

    /// <summary>Sets both the progress amount and display state for a window.</summary>
    /// <param name="window">The window whose taskbar button to update.</param>
    /// <param name="taskBarProgressState">The display state to apply.</param>
    /// <param name="current">The completed units of work.</param>
    /// <param name="total">The total units of work at completion.</param>
    /// <returns><see langword="true"/> if the operation succeeds. <see langword="false"/> otherwise.</returns>
    bool SetValue(Window? window, TaskBarProgressState taskBarProgressState, int current, int total);

    /// <summary>Sets progress for a window using its recorded state or normal if no state was set.</summary>
    /// <param name="window">The window whose taskbar button to update.</param>
    /// <param name="current">The completed units of work.</param>
    /// <param name="total">The total units of work at completion.</param>
    /// <returns><see langword="true"/> if the operation succeeds. <see langword="false"/> otherwise.</returns>
    bool SetValue(Window? window, int current, int total);
}
