// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the squares of <see cref="SquareLayout"/>.</summary>
public sealed class SquareLayoutTests
{
    /// <summary>The shorter side decides the square, also in endless space.</summary>
    /// <param name="width">The available width.</param>
    /// <param name="height">The available height.</param>
    /// <param name="expected">The expected side.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(100D, 60D, 60D)]
    [Arguments(60D, 100D, 60D)]
    [Arguments(double.PositiveInfinity, 60D, 60D)]
    [Arguments(double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity)]
    [Arguments(0D, 60D, 0D)]
    public async Task Constrain_UsesTheShorterSide(double width, double height, double expected) =>
        await Assert.That(SquareLayout.Constrain(new(width, height))).IsEqualTo(new(expected, expected));

    /// <summary>The square is in the center of the longer side.</summary>
    /// <param name="width">The width of the control.</param>
    /// <param name="height">The height of the control.</param>
    /// <param name="x">The expected left edge.</param>
    /// <param name="y">The expected top edge.</param>
    /// <param name="side">The expected side.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(100D, 60D, 20D, 0D, 60D)]
    [Arguments(60D, 100D, 0D, 20D, 60D)]
    [Arguments(60D, 60D, 0D, 0D, 60D)]
    [Arguments(0D, 60D, 0D, 30D, 0D)]
    public async Task Place_CentersTheSquare(double width, double height, double x, double y, double side) =>
        await Assert.That(SquareLayout.Place(new(width, height))).IsEqualTo(new(x, y, side, side));
}
