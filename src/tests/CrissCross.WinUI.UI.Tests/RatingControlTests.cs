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

/// <summary>Checks the rules of <see cref="RatingControl"/>.</summary>
public sealed class RatingControlTests
{
    /// <summary>A position selects half stars, or whole stars when half stars are off.</summary>
    /// <param name="percentage">The position.</param>
    /// <param name="starCount">The number of stars.</param>
    /// <param name="isHalfStarEnabled">Whether half stars can be selected.</param>
    /// <param name="expected">The expected number of half stars.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 5, true, 0)]
    [Arguments(1D, 5, true, 0)]
    [Arguments(3D, 5, true, 1)]
    [Arguments(10D, 5, true, 1)]
    [Arguments(15D, 5, true, 2)]
    [Arguments(100D, 5, true, 10)]
    [Arguments(150D, 5, true, 10)]
    [Arguments(-20D, 5, true, 0)]
    [Arguments(10D, 5, false, 0)]
    [Arguments(20D, 5, false, 2)]
    [Arguments(25D, 5, false, 4)]
    [Arguments(100D, 5, false, 10)]
    [Arguments(100D, 3, false, 6)]
    [Arguments(50D, 10, true, 10)]
    public async Task GetUnits_FitsThePosition(double percentage, int starCount, bool isHalfStarEnabled, int expected) =>
        await Assert.That(RatingControl.GetUnits(percentage, starCount, isHalfStarEnabled)).IsEqualTo(expected);

    /// <summary>A star is empty, half or full.</summary>
    /// <param name="index">The position of the star.</param>
    /// <param name="units">The rating in half stars.</param>
    /// <param name="symbol">The expected symbol.</param>
    /// <param name="isFilled">Whether the star is filled.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, 0, SymbolRegular.Star28, false)]
    [Arguments(0, 1, SymbolRegular.StarHalf28, false)]
    [Arguments(0, 2, SymbolRegular.Star28, true)]
    [Arguments(2, 4, SymbolRegular.Star28, false)]
    [Arguments(2, 5, SymbolRegular.StarHalf28, false)]
    [Arguments(2, 10, SymbolRegular.Star28, true)]
    public async Task GetStar_FitsTheRating(int index, int units, SymbolRegular symbol, bool isFilled) =>
        await Assert.That(RatingControl.GetStar(index, units)).IsEqualTo((symbol, isFilled));
}
