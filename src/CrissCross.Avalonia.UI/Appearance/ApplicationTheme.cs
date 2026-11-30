// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Appearance;
#else
namespace CrissCross.Avalonia.UI.Appearance;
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
