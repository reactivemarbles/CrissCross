// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Appearance;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <summary>Theme in which an application using CrissCross UI is displayed.</summary>
public enum ApplicationTheme
{
    /// <summary>Unknown application theme.</summary>
    Unknown = 0,

    /// <summary>Dark application theme.</summary>
    Dark = 1,

    /// <summary>Light application theme.</summary>
    Light = 2,

    /// <summary>High contract application theme.</summary>
    HighContrast = 3,
}
