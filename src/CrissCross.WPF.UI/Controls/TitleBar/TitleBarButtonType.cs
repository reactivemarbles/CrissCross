// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Type of the Title Bar button.</summary>
public enum TitleBarButtonType
{
    /// <summary>Unknown button.</summary>
    Unknown = 0,

    /// <summary>Maximize button.</summary>
    Minimize = 1,

    /// <summary>Close button.</summary>
    Close = 2,

    /// <summary>Maximize button.</summary>
    Maximize = 3,

    /// <summary>Restore button.</summary>
    Restore = 4,

    /// <summary>Help button.</summary>
    Help = 5,
}
