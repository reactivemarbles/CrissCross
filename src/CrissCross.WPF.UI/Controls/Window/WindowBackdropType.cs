// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents WindowBackdropType.</summary>
public enum WindowBackdropType
{
    /// <summary>No backdrop effect.</summary>
    None = 0,

    /// <summary>Sets <c>DWMWA_SYSTEMBACKDROP_TYPE</c> to <see langword="0"></see>.</summary>
    Auto = 1,

    /// <summary>Windows 11 Mica effect.</summary>
    Mica = 2,

    /// <summary>Windows Acrylic effect.</summary>
    Acrylic = 3,

    /// <summary>Windows 11 wallpaper blur effect.</summary>
    Tabbed = 4,
}
