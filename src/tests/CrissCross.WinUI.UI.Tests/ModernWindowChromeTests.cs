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

/// <summary>Checks how clicks open and close the app bar of a <see cref="ModernWindowChrome"/>.</summary>
public sealed class ModernWindowChromeTests
{
    /// <summary>An element of 100 by 50 includes its edges.</summary>
    /// <param name="x">The horizontal position.</param>
    /// <param name="y">The vertical position.</param>
    /// <param name="expected">Whether the point is inside.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 0D, true)]
    [Arguments(100D, 50D, true)]
    [Arguments(40D, 20D, true)]
    [Arguments(-1D, 20D, false)]
    [Arguments(40D, -1D, false)]
    [Arguments(101D, 20D, false)]
    [Arguments(40D, 51D, false)]
    public async Task IsInside_IncludesTheEdges(double x, double y, bool expected)
    {
        const double width = 100D;
        const double height = 50D;

        await Assert.That(ModernWindowChrome.IsInside(new(x, y), width, height)).IsEqualTo(expected);
    }

    /// <summary>A right click opens a closed app bar. A left click closes an open one, unless it is sticky.</summary>
    /// <param name="isOpen">Whether the app bar is open.</param>
    /// <param name="isSticky">Whether the app bar stays open.</param>
    /// <param name="isRightClick">Whether the right button is pressed.</param>
    /// <param name="expected">The new state, or null when nothing changes.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, false, true, true)]
    [Arguments(false, true, true, true)]
    [Arguments(true, false, true, null)]
    [Arguments(true, false, false, false)]
    [Arguments(true, true, false, null)]
    [Arguments(false, false, false, null)]
    public async Task GetClickAction_DependsOnTheButton(bool isOpen, bool isSticky, bool isRightClick, bool? expected) =>
        await Assert.That(ModernWindowChrome.GetClickAction(isOpen, isSticky, isRightClick)).IsEqualTo(expected);
}
