// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Ways you can round windows.</summary>
public enum WindowCornerPreference
{
    /// <summary>Determined by system or application preference.</summary>
    Default = 0,

    /// <summary>Do not round the corners.</summary>
    DoNotRound = 1,

    /// <summary>Round the corners.</summary>
    Round = 2,

    /// <summary>Round the corners slightly.</summary>
    RoundSmall = 3,
}
