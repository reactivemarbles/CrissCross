// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Shows progress on taskbar buttons and remembers the state of each window.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class TaskBarService : ITaskBarService
{
    /// <summary>The last state that the taskbar accepted for each window handle.</summary>
    private readonly Dictionary<IntPtr, TaskBarProgressState> _progressStates = [];

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    public virtual TaskBarProgressState GetState(IntPtr windowHandle) =>
        _progressStates.TryGetValue(windowHandle, out var progressState) ? progressState : TaskBarProgressState.None;

    /// <inheritdoc />
    public virtual TaskBarProgressState GetState(Window? window) =>
        window is null ? TaskBarProgressState.None : GetState(new WindowInteropHelper(window).Handle);

    /// <inheritdoc />
    public virtual bool SetState(Window? window, TaskBarProgressState taskBarProgressState)
    {
        if (window is null)
        {
            return false;
        }

        if (window.IsLoaded)
        {
            return SetState(new WindowInteropHelper(window).Handle, taskBarProgressState);
        }

        window.Loaded += (_, _) => _ = SetState(new WindowInteropHelper(window).Handle, taskBarProgressState);
        return true;
    }

    /// <inheritdoc />
    public virtual bool SetState(IntPtr windowHandle, TaskBarProgressState taskBarProgressState) =>
        TaskBarProgress.SetState(windowHandle, taskBarProgressState) && Remember(windowHandle, taskBarProgressState);

    /// <inheritdoc />
    public virtual bool SetValue(Window? window, TaskBarProgressState taskBarProgressState, int current, int total)
    {
        if (window is null)
        {
            return false;
        }

        if (window.IsLoaded)
        {
            return SetValue(new WindowInteropHelper(window).Handle, taskBarProgressState, current, total);
        }

        window.Loaded += (_, _) =>
            _ = SetValue(new WindowInteropHelper(window).Handle, taskBarProgressState, current, total);
        return false;
    }

    /// <inheritdoc />
    public virtual bool SetValue(Window? window, int current, int total)
    {
        if (window is null)
        {
            return false;
        }

        if (window.IsLoaded)
        {
            return SetValue(new WindowInteropHelper(window).Handle, current, total);
        }

        // The state is looked up when the window loads, so an earlier SetState for the same window still counts.
        window.Loaded += (_, _) => _ = SetValue(new WindowInteropHelper(window).Handle, current, total);
        return false;
    }

    /// <inheritdoc/>
    public virtual bool SetValue(
        IntPtr windowHandle,
        TaskBarProgressState taskBarProgressState,
        int current,
        int total) =>
        TaskBarProgress.SetValue(windowHandle, taskBarProgressState, current, total)
        && Remember(windowHandle, taskBarProgressState);

    /// <inheritdoc />
    public virtual bool SetValue(IntPtr windowHandle, int current, int max) =>
        SetValue(
            windowHandle,
            _progressStates.TryGetValue(windowHandle, out var progressState) ? progressState : TaskBarProgressState.Normal,
            current,
            max);

    /// <summary>Stores the state that the taskbar accepted.</summary>
    /// <param name="windowHandle">The native handle of the window.</param>
    /// <param name="progressState">The accepted state.</param>
    /// <returns>Always <see langword="true"/>.</returns>
    private bool Remember(IntPtr windowHandle, TaskBarProgressState progressState)
    {
        _progressStates[windowHandle] = progressState;
        return true;
    }
}
