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

/// <summary>Checks the rules of <see cref="AppBar"/>.</summary>
public sealed class AppBarTests
{
    /// <summary>Only a right click opens a closed bar.</summary>
    /// <param name="isVisible">Whether the bar is open.</param>
    /// <param name="isRightButton">Whether the right button is pressed.</param>
    /// <param name="expected">Whether the bar opens.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, true, true)]
    [Arguments(false, false, false)]
    [Arguments(true, true, false)]
    [Arguments(true, false, false)]
    public async Task Opens_NeedsARightClick(bool isVisible, bool isRightButton, bool expected) =>
        await Assert.That(AppBar.Opens(isVisible, isRightButton)).IsEqualTo(expected);

    /// <summary>Any other click closes an open bar that is not sticky.</summary>
    /// <param name="isVisible">Whether the bar is open.</param>
    /// <param name="isRightButton">Whether the right button is pressed.</param>
    /// <param name="isSticky">Whether the bar stays open.</param>
    /// <param name="expected">Whether the bar closes.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, false, false, true)]
    [Arguments(true, false, true, false)]
    [Arguments(true, true, false, false)]
    [Arguments(false, false, false, false)]
    public async Task Closes_KeepsAStickyBar(bool isVisible, bool isRightButton, bool isSticky, bool expected) =>
        await Assert.That(AppBar.Closes(isVisible, isRightButton, isSticky)).IsEqualTo(expected);
}
