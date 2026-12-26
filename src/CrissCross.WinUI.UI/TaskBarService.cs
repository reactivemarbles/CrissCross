// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using WinRT.Interop;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Shows progress on taskbar buttons and remembers the state of each window.</summary>
[System.Diagnostics.DebuggerDisplay("TaskBarService: {_progressStates}")]
public class TaskBarService : ITaskBarService
{
    /// <summary>The last state that the taskbar accepted for each window.</summary>
    private readonly Dictionary<nint, TaskBarProgressState> _progressStates = [];

    /// <inheritdoc />
    public virtual TaskBarProgressState GetState(nint windowHandle) =>
        _progressStates.TryGetValue(windowHandle, out var progressState) ? progressState : TaskBarProgressState.None;

    /// <inheritdoc />
    public virtual TaskBarProgressState GetState(Window? window) =>
        window is null ? TaskBarProgressState.None : GetState(WindowNative.GetWindowHandle(window));

    /// <inheritdoc />
    public virtual bool SetState(Window? window, TaskBarProgressState taskBarProgressState) =>
        window is not null && SetState(WindowNative.GetWindowHandle(window), taskBarProgressState);

    /// <inheritdoc />
    public virtual bool SetState(nint windowHandle, TaskBarProgressState taskBarProgressState) =>
        TaskBarProgress.SetState(windowHandle, taskBarProgressState) && Remember(windowHandle, taskBarProgressState);

    /// <inheritdoc />
    public virtual bool SetValue(Window? window, TaskBarProgressState taskBarProgressState, int current, int total) =>
        window is not null && SetValue(WindowNative.GetWindowHandle(window), taskBarProgressState, current, total);

    /// <inheritdoc />
    public virtual bool SetValue(Window? window, int current, int total) =>
        window is not null && SetValue(WindowNative.GetWindowHandle(window), current, total);

    /// <inheritdoc />
    public virtual bool SetValue(nint windowHandle, TaskBarProgressState taskBarProgressState, int current, int total) =>
        TaskBarProgress.SetValue(windowHandle, taskBarProgressState, current, total) && Remember(windowHandle, taskBarProgressState);

    /// <inheritdoc />
    public virtual bool SetValue(nint windowHandle, int current, int max) =>
        SetValue(
            windowHandle,
            _progressStates.TryGetValue(windowHandle, out var progressState) ? progressState : TaskBarProgressState.Normal,
            current,
            max);

    /// <summary>Stores the state that the taskbar accepted.</summary>
    /// <param name="windowHandle">The native handle of the window.</param>
    /// <param name="progressState">The accepted state.</param>
    /// <returns>Always <see langword="true"/>.</returns>
    private bool Remember(nint windowHandle, TaskBarProgressState progressState)
    {
        _progressStates[windowHandle] = progressState;
        return true;
    }
}
