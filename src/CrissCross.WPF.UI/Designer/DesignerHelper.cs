// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using System.Threading;
namespace CrissCross.Reactive.WPF.UI.Designer;
#else
namespace CrissCross.WPF.UI.Designer;
#endif

/// <summary>Helper class for Visual Studio designer.</summary>
public static class DesignerHelper
{
    /// <summary>Stores the _isValueAlreadyValidated value.</summary>
    private static int _isValueAlreadyValidated;

    /// <summary>Stores the _isInDesignMode value.</summary>
    private static bool _isInDesignMode;

    /// <summary>Gets a value indicating whether the project is currently in design mode.</summary>
    public static bool IsInDesignMode => IsCurrentAppInDebugMode();

    /// <summary>Gets a value indicating whether the project is currently debugged.</summary>
    public static bool IsDebugging => Debugger.IsAttached;

    /// <summary>Provides the IsCurrentAppInDebugMode member.</summary>
    /// <returns>The result.</returns>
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
