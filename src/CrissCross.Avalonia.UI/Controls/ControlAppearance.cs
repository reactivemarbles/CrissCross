// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Types of the available color accents of the controls.</summary>
public enum ControlAppearance
{
    /// <summary>Control color according to the current theme accent.</summary>
    Primary = 0,

    /// <summary>Control color according to the current theme element.</summary>
    Secondary = 1,

    /// <summary>Blue color theme.</summary>
    Info = 2,

    /// <summary>Dark color theme.</summary>
    Dark = 3,

    /// <summary>Light color theme.</summary>
    Light = 4,

    /// <summary>Red color theme.</summary>
    Danger = 5,

    /// <summary>Green color theme.</summary>
    Success = 6,

    /// <summary>Orange color theme.</summary>
    Caution = 7,

    /// <summary>Transparent color theme.</summary>
    Transparent = 8,
}
