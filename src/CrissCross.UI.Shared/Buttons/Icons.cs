// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Icons to display.</summary>
public enum Icons
{
    /// <summary>The none.</summary>
    None = 0,

    /// <summary>The tick.</summary>
    Tick = 1,

    /// <summary>The cross.</summary>
    Cross = 2,

    /// <summary>The stop sign.</summary>
    StopSign = 3,

    /// <summary>The bin.</summary>
    Bin = 4,

    /// <summary>The hand.</summary>
    Hand = 5,

    /// <summary>The thumbs down.</summary>
    ThumbsDown = 6,

    /// <summary>The zero circle.</summary>
    ZeroCircle = 7,

    /// <summary>The one circle.</summary>
    OneCircle = 8,

    /// <summary>The two circle.</summary>
    TwoCircle = 9,

    /// <summary>The three circle.</summary>
    ThreeCircle = 10,

    /// <summary>The four circle.</summary>
    FourCircle = 11,

    /// <summary>The five circle.</summary>
    FiveCircle = 12,

    /// <summary>The six circle.</summary>
    SixCircle = 13,

    /// <summary>The seven circle.</summary>
    SevenCircle = 14,

    /// <summary>The eight circle.</summary>
    EightCircle = 15,

    /// <summary>The nine circle.</summary>
    NineCircle = 16,

    /// <summary>The ten circle.</summary>
    TenCircle = 17,

    /// <summary>The zero solid.</summary>
    ZeroSolid = 18,

    /// <summary>The one solid.</summary>
    OneSolid = 19,

    /// <summary>The two solid.</summary>
    TwoSolid = 20,

    /// <summary>The three solid.</summary>
    ThreeSolid = 21,

    /// <summary>The four solid.</summary>
    FourSolid = 22,

    /// <summary>The five solid.</summary>
    FiveSolid = 23,

    /// <summary>The six solid.</summary>
    SixSolid = 24,

    /// <summary>The seven solid.</summary>
    SevenSolid = 25,

    /// <summary>The eight solid.</summary>
    EightSolid = 26,

    /// <summary>The nine solid.</summary>
    NineSolid = 27,

    /// <summary>The ten solid.</summary>
    TenSolid = 28,
}
