// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Describes the start of the animation that brings a view into a navigation region.</summary>
/// <param name="OffsetX">The horizontal distance from the final position, in device-independent pixels.</param>
/// <param name="OffsetY">The vertical distance from the final position, in device-independent pixels.</param>
/// <param name="Fades">True if the view starts transparent.</param>
/// <param name="Bounces">True if the view bounces before it comes to rest.</param>
internal readonly record struct ViewEntrance(double OffsetX, double OffsetY, bool Fades, bool Bounces)
{
    /// <summary>Gets the start of the animation for a transition in a region of the given size.</summary>
    /// <param name="transition">The transition.</param>
    /// <param name="width">The width of the region.</param>
    /// <param name="height">The height of the region.</param>
    /// <returns>The start of the animation.</returns>
    internal static ViewEntrance Create(TransitionType transition, double width, double height) => transition switch
    {
        TransitionType.Move => new(width, 0D, true, false),
        TransitionType.Slide => new(width, 0D, false, false),
        TransitionType.Drop => new(0D, -height, false, false),
        TransitionType.Bounce => new(width, 0D, false, true),
        _ => new(0D, 0D, true, false),
    };
}
