// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Defines the semantic importance presented by an <see cref="InfoBar"/>.</summary>
public enum InfoBarSeverity
{
    /// <summary>Displays a neutral or informational message.</summary>
    Informational = 0,

    /// <summary>Displays a success message.</summary>
    Success = 1,

    /// <summary>Displays a warning message.</summary>
    Warning = 2,

    /// <summary>Displays an error message.</summary>
    Error = 3,
}
