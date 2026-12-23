// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The side of a control where an element sits.</summary>
public enum Dock
{
    /// <summary>The left side.</summary>
    Left = 0,

    /// <summary>The top.</summary>
    Top = 1,

    /// <summary>The right side.</summary>
    Right = 2,

    /// <summary>The bottom.</summary>
    Bottom = 3,
}
