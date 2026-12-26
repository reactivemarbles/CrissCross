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

/// <summary>Checks when a <see cref="DynamicScrollViewer"/> reports scrolling.</summary>
public sealed class DynamicScrollViewerTests
{
    /// <summary>A delay from 10 seconds becomes one second, and a negative delay is skipped.</summary>
    /// <param name="timeout">The requested delay.</param>
    /// <param name="expected">The expected delay.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1_200, 1_200)]
    [Arguments(0, 0)]
    [Arguments(-5, 0)]
    [Arguments(9_999, 9_999)]
    [Arguments(10_000, 1_000)]
    [Arguments(int.MaxValue, 1_000)]
    public async Task GetInactivityDelay_IsLimited(int timeout, int expected) =>
        await Assert.That(DynamicScrollViewer.GetInactivityDelay(timeout)).IsEqualTo(expected);

    /// <summary>A change counts in both directions, but only above the threshold of 40.</summary>
    /// <param name="change">The offset change.</param>
    /// <param name="expected">Whether the change counts.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, false)]
    [Arguments(40D, false)]
    [Arguments(-40D, false)]
    [Arguments(40.5D, true)]
    [Arguments(-40.5D, true)]
    public async Task ExceedsMinimalChange_IgnoresSmallChanges(double change, bool expected)
    {
        const double minimalChange = 40D;

        await Assert.That(DynamicScrollViewer.ExceedsMinimalChange(change, minimalChange)).IsEqualTo(expected);
    }
}
