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

/// <summary>Checks where a <see cref="PassiveScrollViewer"/> sends wheel input.</summary>
public sealed class PassiveScrollViewerTests
{
    /// <summary>The parent gets the input when the viewer cannot scroll, or at an edge when spilling is on.</summary>
    /// <param name="isScrollingDisabled">Whether scrolling is off.</param>
    /// <param name="scrollableHeight">The largest offset.</param>
    /// <param name="verticalOffset">The current offset.</param>
    /// <param name="wheelDelta">The wheel movement.</param>
    /// <param name="isSpillEnabled">Whether input at an edge continues to the parent.</param>
    /// <param name="expected">Whether the parent gets the input.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, 500D, 100D, 120, false, true)]
    [Arguments(false, 0D, 0D, 120, false, true)]
    [Arguments(false, 500D, 0D, 120, true, true)]
    [Arguments(false, 500D, 0D, 120, false, false)]
    [Arguments(false, 500D, 0D, -120, true, false)]
    [Arguments(false, 500D, 500D, -120, true, true)]
    [Arguments(false, 500D, 500D, -120, false, false)]
    [Arguments(false, 500D, 500D, 120, true, false)]
    [Arguments(false, 500D, 100D, 120, true, false)]
    [Arguments(false, 500D, 100D, -120, true, false)]
    [Arguments(false, 500D, 0D, 0, true, false)]
    public async Task ShouldPassWheelToParent_DependsOnTheEdge(
        bool isScrollingDisabled,
        double scrollableHeight,
        double verticalOffset,
        int wheelDelta,
        bool isSpillEnabled,
        bool expected) =>
        await Assert.That(PassiveScrollViewer.ShouldPassWheelToParent(
            isScrollingDisabled,
            scrollableHeight,
            verticalOffset,
            wheelDelta,
            isSpillEnabled)).IsEqualTo(expected);
}
