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

/// <summary>The part of the Windows taskbar interface that shows progress. The order of the members is the native one.</summary>
[GeneratedComInterface]
[Guid("ea1afb91-9e28-4b86-90e9-9e9f8a5eefaf")]
internal partial interface ITaskbarList3
{
    /// <summary>Initializes the taskbar object.</summary>
    void HrInit();

    /// <summary>Adds a window to the taskbar.</summary>
    /// <param name="window">The window.</param>
    void AddTab(nint window);

    /// <summary>Removes a window from the taskbar.</summary>
    /// <param name="window">The window.</param>
    void DeleteTab(nint window);

    /// <summary>Activates a taskbar button without activating its window.</summary>
    /// <param name="window">The window.</param>
    void ActivateTab(nint window);

    /// <summary>Marks a taskbar button as active.</summary>
    /// <param name="window">The window.</param>
    void SetActiveAlt(nint window);

    /// <summary>Tells the taskbar whether a window is in full-screen mode.</summary>
    /// <param name="window">The window.</param>
    /// <param name="isFullscreen">Whether the window fills the screen.</param>
    void MarkFullscreenWindow(nint window, [MarshalAs(UnmanagedType.Bool)] bool isFullscreen);

    /// <summary>Sets how much of the progress bar is filled.</summary>
    /// <param name="window">The window.</param>
    /// <param name="completed">The completed amount.</param>
    /// <param name="total">The full amount.</param>
    void SetProgressValue(nint window, ulong completed, ulong total);

    /// <summary>Sets the kind of progress shown.</summary>
    /// <param name="window">The window.</param>
    /// <param name="flags">The native progress state.</param>
    void SetProgressState(nint window, int flags);
}
