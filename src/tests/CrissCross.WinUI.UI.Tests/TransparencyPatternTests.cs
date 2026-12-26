// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rows of <see cref="TransparencyPattern"/>.</summary>
public sealed class TransparencyPatternTests
{
    /// <summary>Rows of four pixels cover the height, and the last row can be partly visible.</summary>
    /// <param name="height">The height to cover.</param>
    /// <param name="expected">The expected number of rows.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(-1D, 0)]
    [Arguments(0D, 0)]
    [Arguments(0.5D, 1)]
    [Arguments(4D, 1)]
    [Arguments(4.5D, 2)]
    [Arguments(20D, 5)]
    public async Task CountRows_CoversTheHeight(double height, int expected) =>
        await Assert.That(TransparencyPattern.CountRows(height)).IsEqualTo(expected);

    /// <summary>A row runs through the middle of its squares, and every other row starts one square later.</summary>
    /// <param name="row">The index of the row.</param>
    /// <param name="x">The expected horizontal start.</param>
    /// <param name="y">The expected center line.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, 0D, 2D)]
    [Arguments(1, 4D, 6D)]
    [Arguments(2, 0D, 10D)]
    [Arguments(3, 4D, 14D)]
    public async Task GetRowStart_AlternatesTheSquares(int row, double x, double y) =>
        await Assert.That(TransparencyPattern.GetRowStart(row)).IsEqualTo(new(x, y));
}
