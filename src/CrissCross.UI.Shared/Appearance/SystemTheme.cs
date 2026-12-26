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

/// <summary>Windows 11 themes.</summary>
public enum SystemTheme
{
    /// <summary>Unknown Windows theme.</summary>
    Unknown = 0,

    /// <summary>Custom Windows theme.</summary>
    Custom = 1,

    /// <summary>Default light theme.</summary>
    Light = 2,

    /// <summary>Default dark theme.</summary>
    Dark = 3,

    /// <summary>High-contrast theme: Desert.</summary>
    HCWhite = 4,

    /// <summary>High-contrast theme: Acquatic.</summary>
    HCBlack = 5,

    /// <summary>High-contrast theme: Dusk.</summary>
    HC1 = 6,

    /// <summary>High-contrast theme: Nightsky.</summary>
    HC2 = 7,

    /// <summary>Dark theme: Glow.</summary>
    Glow = 8,

    /// <summary>Dark theme: Captured Motion.</summary>
    CapturedMotion = 9,

    /// <summary>Light theme: Sunrise.</summary>
    Sunrise = 10,

    /// <summary>Light theme: Flow.</summary>
    Flow = 11,
}
