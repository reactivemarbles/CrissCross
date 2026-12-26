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

/// <summary>Checks the arc and the states of <see cref="ProgressRing"/>.</summary>
public sealed class ProgressRingTests
{
    /// <summary>The arc covers the same part of the circle as the progress, and a full ring stays visible.</summary>
    /// <param name="progress">The progress.</param>
    /// <param name="expected">The expected angle.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 0D)]
    [Arguments(25D, 90D)]
    [Arguments(50D, 180D)]
    [Arguments(100D, 359D)]
    [Arguments(-5D, 0D)]
    [Arguments(250D, 359D)]
    [Arguments(double.PositiveInfinity, 359D)]
    public async Task GetEndAngle_FollowsTheProgress(double progress, double expected) =>
        await Assert.That(ProgressRing.GetEndAngle(progress)).IsEqualTo(expected);

    /// <summary>A disabled ring without a value stops with half of the circle drawn.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task DisabledRing_ShowsHalfACircle()
    {
        const double halfCircle = 180D;
        var angle = 0D;
        await WinUiThread.Run(async () =>
        {
            var ring = new ProgressRing { IsIndeterminate = true, IsEnabled = false };
            await TestWindow.Show(ring, () => angle = TestWindow.Find<Arc>(ring, nameof(Arc))!.EndAngle);
        });

        await Assert.That(angle).IsEqualTo(halfCircle);
    }

    /// <summary>The ring turns only when it shows no value and is enabled.</summary>
    /// <param name="isIndeterminate">Whether the ring shows no value.</param>
    /// <param name="isEnabled">Whether the ring is enabled.</param>
    /// <param name="expected">The expected state.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, true, "Determinate")]
    [Arguments(false, false, "Determinate")]
    [Arguments(true, true, "Indeterminate")]
    [Arguments(true, false, "IndeterminateStopped")]
    public async Task GetProgressState_StopsADisabledRing(bool isIndeterminate, bool isEnabled, string expected) =>
        await Assert.That(ProgressRing.GetProgressState(isIndeterminate, isEnabled)).IsEqualTo(expected);
}
