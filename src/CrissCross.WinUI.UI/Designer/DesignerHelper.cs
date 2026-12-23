// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.ApplicationModel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Designer;
#else
namespace CrissCross.WinUI.UI.Designer;
#endif

/// <summary>Reports whether the code runs in a designer or under a debugger.</summary>
public static class DesignerHelper
{
    /// <summary>Gets a value indicating whether a designer hosts the controls. The result is cached.</summary>
    public static bool IsInDesignMode { get; } = DesignMode.DesignModeEnabled || DesignMode.DesignMode2Enabled;

    /// <summary>Gets a value indicating whether a debugger is attached to the process.</summary>
    public static bool IsDebugging => Debugger.IsAttached;
}
