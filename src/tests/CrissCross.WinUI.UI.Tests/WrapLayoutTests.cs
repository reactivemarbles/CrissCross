// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Windows.Foundation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="WrapLayout"/> breaks lines.</summary>
public sealed class WrapLayoutTests
{
    /// <summary>The three children of most tests: the length and the thickness of each.</summary>
    private static readonly (double Length, double Thickness)[] Children = [(40D, 10D), (40D, 20D), (30D, 5D)];

    /// <summary>The lines need the longest length and the sum of the thicknesses.</summary>
    /// <param name="extent">The available length.</param>
    /// <param name="length">The expected length.</param>
    /// <param name="thickness">The expected thickness.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(double.PositiveInfinity, 110D, 20D)]
    [Arguments(110D, 110D, 20D)]
    [Arguments(109D, 80D, 25D)]
    [Arguments(80D, 80D, 25D)]
    [Arguments(79D, 70D, 30D)]
    [Arguments(10D, 40D, 35D)]
    [Arguments(0D, 40D, 35D)]
    public async Task Measure_BreaksLinesThatDoNotFit(double extent, double length, double thickness)
    {
        await Assert.That(WrapLayout.Measure(GetSizes(false), extent, false)).IsEqualTo(new(length, thickness));
        await Assert.That(WrapLayout.Measure(GetSizes(true), extent, true)).IsEqualTo(new(thickness, length));
    }

    /// <summary>No children need no space.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Measure_IsEmptyWithoutChildren() =>
        await Assert.That(WrapLayout.Measure([], double.PositiveInfinity, false)).IsEqualTo(new(0D, 0D));

    /// <summary>A rounding error does not break a line that fills the space.</summary>
    /// <param name="length">The length of each of three children.</param>
    /// <param name="extent">The available length.</param>
    /// <param name="thickness">The expected thickness with children one unit thick.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(33.3333D, 99.9999D, 1D)]
    [Arguments(33.34D, 100D, 2D)]
    public async Task Measure_AllowsForRounding(double length, double extent, double thickness)
    {
        var child = new Size(length, 1D);

        await Assert.That(WrapLayout.Measure([child, child, child], extent, false).Height).IsEqualTo(thickness);
    }

    /// <summary>Children follow each other and get the full thickness of their line.</summary>
    /// <param name="extent">The available length.</param>
    /// <param name="positions">The expected position of each child in its line.</param>
    /// <param name="offsets">The expected offset of each child's line.</param>
    /// <param name="thicknesses">The expected thickness of each child's line.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(200D, new[] { 0D, 40D, 80D }, new[] { 0D, 0D, 0D }, new[] { 20D, 20D, 20D })]
    [Arguments(80D, new[] { 0D, 40D, 0D }, new[] { 0D, 0D, 20D }, new[] { 20D, 20D, 5D })]
    [Arguments(75D, new[] { 0D, 0D, 40D }, new[] { 0D, 10D, 10D }, new[] { 10D, 20D, 20D })]
    [Arguments(1D, new[] { 0D, 0D, 0D }, new[] { 0D, 10D, 30D }, new[] { 10D, 20D, 5D })]
    public async Task Arrange_PlacesChildrenInLines(double extent, double[] positions, double[] offsets, double[] thicknesses)
    {
        var horizontal = new Rect[Children.Length];
        var vertical = new Rect[Children.Length];

        WrapLayout.Arrange(GetSizes(false), extent, false, horizontal);
        WrapLayout.Arrange(GetSizes(true), extent, true, vertical);

        for (var index = 0; index < Children.Length; index++)
        {
            var length = Children[index].Length;
            await Assert.That(horizontal[index]).IsEqualTo(new(positions[index], offsets[index], length, thicknesses[index]));
            await Assert.That(vertical[index]).IsEqualTo(new(offsets[index], positions[index], thicknesses[index], length));
        }
    }

    /// <summary>Gets the size of each child.</summary>
    /// <param name="vertical">Whether lines run from top to bottom.</param>
    /// <returns>The sizes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Size[] GetSizes(bool vertical) =>
        Array.ConvertAll(
            Children,
            child => vertical ? new Size(child.Thickness, child.Length) : new Size(child.Length, child.Thickness));
}
