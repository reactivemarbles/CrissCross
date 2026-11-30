// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Colors for UI labels and static text.</summary>
public enum TextColor
{
    /// <summary>Rest or Hover.</summary>
    Primary = 0,

    /// <summary>Rest or Hover.</summary>
    Secondary = 1,

    /// <summary>Pressed only (not accessible).</summary>
    Tertiary = 2,

    /// <summary>Disabled only (not accessible).</summary>
    Disabled = 3,
}
