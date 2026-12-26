// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the frame sizes of a <see cref="ClientAreaBorder"/>.</summary>
public sealed class ClientAreaBorderTests
{
    /// <summary>Each side of the whole frame is as thick as both frames.</summary>
    /// <param name="first">The left, top, right and bottom side of the first frame.</param>
    /// <param name="second">The sides of the second frame.</param>
    /// <param name="expected">The expected sides.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(new[] { 1D, 2D, 3D, 4D }, new[] { 10D, 20D, 30D, 40D }, new[] { 11D, 22D, 33D, 44D })]
    [Arguments(new[] { 1D, 2D, 3D, 4D }, new[] { 0D, 0D, 0D, 0D }, new[] { 1D, 2D, 3D, 4D })]
    public async Task Add_AddsEachSide(double[] first, double[] second, double[] expected) =>
        await Assert.That(ClientAreaBorder.Add(Create(first), Create(second))).IsEqualTo(Create(expected));

    /// <summary>Creates a frame.</summary>
    /// <param name="sides">The left, top, right and bottom side.</param>
    /// <returns>The frame.</returns>
    private static Thickness Create(double[] sides) =>
        sides is [var left, var top, var right, var bottom] ? new(left, top, right, bottom) : default;
}
