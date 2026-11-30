// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Animations;
#else
namespace CrissCross.Avalonia.UI.Animations;
#endif

/// <summary>The kinds of animation, called transitions, that can bring an element into view.</summary>
public enum Transition
{
    /// <summary>No transition. The element appears without animation.</summary>
    None = 0,

    /// <summary>Fades the element in by changing its opacity.</summary>
    FadeIn = 1,

    /// <summary>Fades the element in while sliding it from the bottom.</summary>
    FadeInWithSlide = 2,

    /// <summary>Slides the element in from the bottom.</summary>
    SlideBottom = 3,

    /// <summary>Slides the element in from the right side.</summary>
    SlideRight = 4,

    /// <summary>Slides the element in from the left side.</summary>
    SlideLeft = 5,
}
