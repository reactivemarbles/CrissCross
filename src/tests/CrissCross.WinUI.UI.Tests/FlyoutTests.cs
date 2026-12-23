// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the placement of a <see cref="Flyout"/>.</summary>
public sealed class FlyoutTests
{
    /// <summary>The popup opens on the requested side. A placement that a popup does not have is chosen automatically.</summary>
    /// <param name="placement">The requested placement.</param>
    /// <param name="expected">The expected placement of the popup.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(PlacementMode.Top, PopupPlacementMode.Top)]
    [Arguments(PlacementMode.Bottom, PopupPlacementMode.Bottom)]
    [Arguments(PlacementMode.Left, PopupPlacementMode.Left)]
    [Arguments(PlacementMode.Right, PopupPlacementMode.Right)]
    [Arguments(PlacementMode.Mouse, PopupPlacementMode.Auto)]
    public async Task GetPopupPlacement_KeepsTheSide(PlacementMode placement, PopupPlacementMode expected) =>
        await Assert.That(Controls.Flyout.GetPopupPlacement(placement)).IsEqualTo(expected);
}
