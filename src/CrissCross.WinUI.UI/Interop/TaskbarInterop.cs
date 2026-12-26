// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Interop;
#else
namespace CrissCross.WinUI.UI.Interop;
#endif

/// <summary>Shows progress on the taskbar button of a window.</summary>
internal static partial class TaskbarInterop
{
    /// <summary>The native value that hides the progress bar.</summary>
    internal const int NoProgress = 0;

    /// <summary>The native value of a progress bar without a fixed length.</summary>
    internal const int Indeterminate = 1;

    /// <summary>The native value of a normal progress bar.</summary>
    internal const int Normal = 2;

    /// <summary>The native value of a red progress bar.</summary>
    internal const int Error = 4;

    /// <summary>The native value of a yellow progress bar.</summary>
    internal const int Paused = 8;

    /// <summary>The context in which COM creates the taskbar object: in this process.</summary>
    private const uint InProcessServer = 1;

    /// <summary>The class of the taskbar object.</summary>
    private static readonly Guid _taskbarListClass = new("56fdf344-fd6d-11d0-958a-006097c9a090");

    /// <summary>The interface requested from the taskbar object.</summary>
    private static readonly Guid _taskbarListInterface = typeof(ITaskbarList3).GUID;

    /// <summary>The COM wrappers of the taskbar object.</summary>
    private static readonly StrategyBasedComWrappers _wrappers = new();

    /// <summary>Finds the native value of a progress state.</summary>
    /// <param name="state">The progress state.</param>
    /// <returns>The native value. An unknown state hides the progress bar.</returns>
    internal static int GetNativeState(TaskBarProgressState state) => state switch
    {
        TaskBarProgressState.Indeterminate => Indeterminate,
        TaskBarProgressState.Normal => Normal,
        TaskBarProgressState.Error => Error,
        TaskBarProgressState.Paused => Paused,
        _ => NoProgress,
    };

    /// <summary>Sets the kind of progress shown for a window.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="state">The progress state.</param>
    /// <returns><see langword="true"/> if the taskbar accepted the state.</returns>
    internal static bool SetState(nint windowHandle, TaskBarProgressState state)
    {
        if (Create(windowHandle) is not { } taskbar)
        {
            return false;
        }

        taskbar.SetProgressState(windowHandle, GetNativeState(state));
        return true;
    }

    /// <summary>Sets the kind and the amount of progress shown for a window.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="state">The progress state.</param>
    /// <param name="current">The completed amount.</param>
    /// <param name="total">The full amount.</param>
    /// <returns><see langword="true"/> if the taskbar accepted the values.</returns>
    internal static bool SetValue(nint windowHandle, TaskBarProgressState state, int current, int total)
    {
        if (Create(windowHandle) is not { } taskbar)
        {
            return false;
        }

        var nativeState = GetNativeState(state);
        taskbar.SetProgressState(windowHandle, nativeState);
        if (nativeState is not (NoProgress or Indeterminate))
        {
            taskbar.SetProgressValue(windowHandle, (ulong)Math.Max(0, current), (ulong)Math.Max(0, total));
        }

        return true;
    }

    /// <summary>Creates the taskbar object for a window.</summary>
    /// <param name="windowHandle">The window that shows the progress.</param>
    /// <returns>The initialized object, or null for a window that does not exist or without a taskbar.</returns>
    private static ITaskbarList3? Create(nint windowHandle)
    {
        if (!NativeMethods.IsValidWindow(windowHandle)
            || CoCreateInstance(in _taskbarListClass, 0, InProcessServer, in _taskbarListInterface, out var pointer) < 0)
        {
            return null;
        }

        try
        {
            var taskbar = (ITaskbarList3)_wrappers.GetOrCreateObjectForComInstance(pointer, CreateObjectFlags.None);
            taskbar.HrInit();
            return taskbar;
        }
        finally
        {
            _ = Marshal.Release(pointer);
        }
    }

    /// <summary>Creates a COM object.</summary>
    /// <param name="classId">The class to create.</param>
    /// <param name="outer">The outer object, or zero.</param>
    /// <param name="context">The context to create the object in.</param>
    /// <param name="interfaceId">The interface to return.</param>
    /// <param name="instance">The new object.</param>
    /// <returns>A negative value on failure.</returns>
    [LibraryImport("ole32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int CoCreateInstance(in Guid classId, nint outer, uint context, in Guid interfaceId, out nint instance);
}
