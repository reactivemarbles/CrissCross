// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Animations;
#else
namespace CrissCross.Avalonia.UI.Animations;
#endif

/// <summary>Available types of transitions.</summary>
public enum Transition
{
    /// <summary>None member.</summary>
    None = 0,

    /// <summary>Change opacity.</summary>
    FadeIn = 1,

    /// <summary>Change opacity and slide from bottom.</summary>
    FadeInWithSlide = 2,

    /// <summary>Slide from bottom.</summary>
    SlideBottom = 3,

    /// <summary>Slide from the right side.</summary>
    SlideRight = 4,

    /// <summary>Slide from the left side.</summary>
    SlideLeft = 5,
}
