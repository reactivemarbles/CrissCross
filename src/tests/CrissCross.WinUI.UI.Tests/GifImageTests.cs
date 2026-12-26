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

/// <summary>Checks the corners of <see cref="GifImage"/>.</summary>
public sealed class GifImageTests
{
    /// <summary>Each corner loses half the side that starts at it, in whole units and never below zero.</summary>
    /// <param name="outer">The outer radii: top left, top right, bottom right and bottom left.</param>
    /// <param name="border">The border: left, top, right and bottom.</param>
    /// <param name="expected">The expected radii, in the order of the outer radii.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(new[] { 10D, 20D, 30D, 1D }, new[] { 2D, 4D, 6.5D, 8D }, new[] { 9D, 18D, 27D, 0D })]
    [Arguments(new[] { 1D, 2D, 3D, 4D }, new[] { 0D, 0D, 0D, 0D }, new[] { 1D, 2D, 3D, 4D })]
    public async Task GetInnerCornerRadius_SubtractsHalfTheBorder(double[] outer, double[] border, double[] expected)
    {
        var (left, top, right, bottom) = Split(border);

        var inner = GifImage.GetInnerCornerRadius(GetRadius(outer), new(left, top, right, bottom));

        await Assert.That(inner).IsEqualTo(GetRadius(expected));
    }

    /// <summary>Makes corners from a list.</summary>
    /// <param name="values">The radii.</param>
    /// <returns>The corners.</returns>
    private static CornerRadius GetRadius(double[] values)
    {
        var (topLeft, topRight, bottomRight, bottomLeft) = Split(values);
        return new(topLeft, topRight, bottomRight, bottomLeft);
    }

    /// <summary>Names the values of a list of four.</summary>
    /// <param name="values">The list.</param>
    /// <returns>The four values.</returns>
    /// <exception cref="ArgumentException">The list does not hold four values.</exception>
    private static (double First, double Second, double Third, double Fourth) Split(double[] values) =>
        values is [var first, var second, var third, var fourth]
            ? (first, second, third, fourth)
            : throw new ArgumentException("Four values are expected.", nameof(values));
}
