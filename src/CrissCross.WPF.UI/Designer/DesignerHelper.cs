// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using System.Threading;
namespace CrissCross.Reactive.WPF.UI.Designer;
#else
namespace CrissCross.WPF.UI.Designer;
#endif

/// <summary>Distinguishes running in a XAML designer from running under a debugger.</summary>
public static class DesignerHelper
{
    /// <summary>Marks the cached design-mode result as ready to read.</summary>
    private static int _isValueAlreadyValidated;

    /// <summary>The design-mode setting read from WPF metadata.</summary>
    private static bool _isInDesignMode;

    /// <summary>Gets a value indicating whether WPF reports design mode. The result is cached.</summary>
    public static bool IsInDesignMode => IsCurrentAppInDebugMode();

    /// <summary>Gets a value indicating whether a debugger is attached to the process.</summary>
    public static bool IsDebugging => Debugger.IsAttached;

    /// <summary>Reads and caches the default design-mode flag from WPF.</summary>
    /// <returns>True when the flag indicates design mode; otherwise, false.</returns>
    private static bool IsCurrentAppInDebugMode()
    {
        if (Volatile.Read(ref _isValueAlreadyValidated) != 0)
        {
            return _isInDesignMode;
        }

        _isInDesignMode = (bool)(
            DesignerProperties.IsInDesignModeProperty.GetMetadata(typeof(DependencyObject))?.DefaultValue ?? false);

        Volatile.Write(ref _isValueAlreadyValidated, 1);

        return _isInDesignMode;
    }
}
