// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Animations;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Animations;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the length and the start of the animations of <see cref="TransitionAnimationProvider"/>.</summary>
public sealed class TransitionAnimationProviderTests
{
    /// <summary>The distance of a vertical slide.</summary>
    private const double Vertical = 30D;

    /// <summary>The distance of a horizontal slide.</summary>
    private const double Horizontal = 50D;

    /// <summary>A duration below 10 milliseconds skips the animation, and 10 seconds is the longest one.</summary>
    /// <param name="milliseconds">The requested duration.</param>
    /// <param name="expected">The expected milliseconds, or null for no animation.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(-1, null)]
    [Arguments(9, null)]
    [Arguments(10, 10D)]
    [Arguments(500, 500D)]
    [Arguments(10_000, 10_000D)]
    [Arguments(10_001, 10_000D)]
    public async Task GetDuration_LimitsTheRequest(int milliseconds, double? expected) =>
        await Assert.That(TransitionAnimationProvider.GetDuration(milliseconds)?.TotalMilliseconds).IsEqualTo(expected);

    /// <summary>Each slide starts on the side in its name.</summary>
    /// <param name="type">The transition.</param>
    /// <param name="offsetX">The expected horizontal distance.</param>
    /// <param name="offsetY">The expected vertical distance.</param>
    /// <param name="fades">Whether the element fades in.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(Transition.FadeIn, 0D, 0D, true)]
    [Arguments(Transition.FadeInWithSlide, 0D, Vertical, true)]
    [Arguments(Transition.SlideBottom, 0D, Vertical, false)]
    [Arguments(Transition.SlideRight, Horizontal, 0D, false)]
    [Arguments(Transition.SlideLeft, -Horizontal, 0D, false)]
    public async Task GetEntrance_StartsOnTheNamedSide(Transition type, double offsetX, double offsetY, bool fades) =>
        await Assert.That(TransitionAnimationProvider.GetEntrance(type)).IsEqualTo((offsetX, offsetY, fades));

    /// <summary>A type without an animation has no start.</summary>
    /// <param name="type">The transition.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(Transition.None)]
    [Arguments((Transition)99)]
    public async Task GetEntrance_WithoutAnAnimation_IsNull(Transition type) =>
        await Assert.That(TransitionAnimationProvider.GetEntrance(type)).IsNull();
}
