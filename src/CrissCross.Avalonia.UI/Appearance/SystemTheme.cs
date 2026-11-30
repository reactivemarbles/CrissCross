// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Appearance;
#else
namespace CrissCross.Avalonia.UI.Appearance;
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

    /// <summary>High-contrast theme: Aquatic.</summary>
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
