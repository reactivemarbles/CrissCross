// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks where a view starts in <see cref="ViewEntrance"/>.</summary>
public sealed class ViewEntranceTests
{
    /// <summary>The width of the region.</summary>
    private const double Width = 640D;

    /// <summary>The height of the region.</summary>
    private const double Height = 480D;

    /// <summary>A moving view starts one region to the right or one region above.</summary>
    /// <param name="transition">The transition.</param>
    /// <param name="offsetX">The expected horizontal distance.</param>
    /// <param name="offsetY">The expected vertical distance.</param>
    /// <param name="fades">Whether the view fades in.</param>
    /// <param name="bounces">Whether the view bounces.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(TransitionType.Fade, 0D, 0D, true, false)]
    [Arguments(TransitionType.Move, Width, 0D, true, false)]
    [Arguments(TransitionType.Slide, Width, 0D, false, false)]
    [Arguments(TransitionType.Drop, 0D, -Height, false, false)]
    [Arguments(TransitionType.Bounce, Width, 0D, false, true)]
    public async Task Create_StartsOutsideTheRegion(TransitionType transition, double offsetX, double offsetY, bool fades, bool bounces) =>
        await Assert.That(ViewEntrance.Create(transition, Width, Height)).IsEqualTo(new(offsetX, offsetY, fades, bounces));
}
