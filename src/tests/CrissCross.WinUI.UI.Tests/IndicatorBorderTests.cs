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

/// <summary>Checks the outline of <see cref="IndicatorBorder"/>.</summary>
public sealed class IndicatorBorderTests
{
    /// <summary>The pointer shows the full outline, focus a thinner one, and nothing shows at rest.</summary>
    /// <param name="isPointerOver">Whether the pointer is over the button.</param>
    /// <param name="isFocused">Whether the button has focus.</param>
    /// <param name="edge">The hover thickness.</param>
    /// <param name="expected">The expected thickness.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, false, 3D, 3D)]
    [Arguments(true, true, 3D, 3D)]
    [Arguments(false, true, 5D, 3D)]
    [Arguments(false, true, 2.5D, 0.5D)]
    [Arguments(false, true, 2D, 1D)]
    [Arguments(false, true, 0D, 1D)]
    [Arguments(false, false, 3D, 0D)]
    public async Task GetThickness_FitsTheState(bool isPointerOver, bool isFocused, double edge, double expected) =>
        await Assert.That(IndicatorBorder.GetThickness(isPointerOver, isFocused, new(edge))).IsEqualTo(new(expected));

    /// <summary>Each edge of the focus outline is made thinner on its own.</summary>
    /// <param name="left">The left hover thickness.</param>
    /// <param name="top">The top hover thickness.</param>
    /// <param name="right">The right hover thickness.</param>
    /// <param name="bottom">The bottom hover thickness.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(3D, 4D, 5D, 6D)]
    public async Task GetThickness_KeepsTheEdgesApart(double left, double top, double right, double bottom)
    {
        const double inset = 2D;

        var thickness = IndicatorBorder.GetThickness(false, true, new(left, top, right, bottom));

        await Assert.That(thickness).IsEqualTo(new(left - inset, top - inset, right - inset, bottom - inset));
    }
}
