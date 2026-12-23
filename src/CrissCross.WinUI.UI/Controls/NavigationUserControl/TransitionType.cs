// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Defines how a view enters a navigation region.</summary>
public enum TransitionType
{
    /// <summary>The view fades in.</summary>
    Fade = 0,

    /// <summary>The view moves in from the right while it fades in.</summary>
    Move = 1,

    /// <summary>The view slides in from the right.</summary>
    Slide = 2,

    /// <summary>The view drops in from the top.</summary>
    Drop = 3,

    /// <summary>The view moves in from the right and bounces before it comes to rest.</summary>
    Bounce = 4,
}
