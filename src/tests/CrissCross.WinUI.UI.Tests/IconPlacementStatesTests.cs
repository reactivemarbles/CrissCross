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

/// <summary>Checks the states of <see cref="IconPlacementStates"/>.</summary>
public sealed class IconPlacementStatesTests
{
    /// <summary>The state tells the side of the icon.</summary>
    /// <param name="icon">The icon.</param>
    /// <param name="placement">The side.</param>
    /// <param name="expected">The expected state.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(null, ElementPlacement.Left, "IconCollapsed")]
    [Arguments(null, ElementPlacement.Right, "IconCollapsed")]
    [Arguments("icon", ElementPlacement.Left, "IconLeft")]
    [Arguments("icon", ElementPlacement.Right, "IconRight")]
    public async Task GetState_FitsTheSide(object? icon, ElementPlacement placement, string expected) =>
        await Assert.That(IconPlacementStates.GetState(icon, placement)).IsEqualTo(expected);
}
