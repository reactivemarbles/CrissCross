// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the areas of <see cref="GifRect"/>.</summary>
public sealed class GifRectTests
{
    /// <summary>The width of the canvas.</summary>
    private const int CanvasWidth = 10;

    /// <summary>The height of the canvas.</summary>
    private const int CanvasHeight = 5;

    /// <summary>An area needs both a width and a height.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <param name="expected">Whether the area is empty.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1, 1, false)]
    [Arguments(0, 1, true)]
    [Arguments(1, 0, true)]
    [Arguments(-1, 1, true)]
    public async Task IsEmpty_NeedsBothSides(int width, int height, bool expected) =>
        await Assert.That(new GifRect(1, 1, width, height).IsEmpty).IsEqualTo(expected);

    /// <summary>The visible part ends at the edge of the canvas.</summary>
    /// <param name="frame">The position and size of the frame.</param>
    /// <param name="width">The expected width.</param>
    /// <param name="height">The expected height.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(new[] { 0, 0, 10, 5 }, 10, 5)]
    [Arguments(new[] { 8, 4, 10, 5 }, 2, 1)]
    [Arguments(new[] { 10, 0, 1, 5 }, 0, 5)]
    [Arguments(new[] { 0, 60, 3, 5 }, 3, 0)]
    public async Task Clip_StopsAtTheCanvas(int[] frame, int width, int height)
    {
        var area = GetRect(frame);

        await Assert.That(GifRect.Clip(area, CanvasWidth, CanvasHeight)).IsEqualTo(area with { Width = width, Height = height });
    }

    /// <summary>The common area covers both, in any order, and an empty area does not count.</summary>
    /// <param name="first">One area.</param>
    /// <param name="second">The other area.</param>
    /// <param name="expected">The expected area.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(new[] { 1, 2, 3, 4 }, new[] { 6, 0, 1, 1 }, new[] { 1, 0, 6, 6 })]
    [Arguments(new[] { 0, 0, 9, 9 }, new[] { 2, 2, 1, 1 }, new[] { 0, 0, 9, 9 })]
    [Arguments(new[] { 5, 5, 2, 2 }, new[] { 0, 0, 0, 3 }, new[] { 5, 5, 2, 2 })]
    public async Task Union_CoversBothAreas(int[] first, int[] second, int[] expected)
    {
        await Assert.That(GetRect(first).Union(GetRect(second))).IsEqualTo(GetRect(expected));
        await Assert.That(GetRect(second).Union(GetRect(first))).IsEqualTo(GetRect(expected));
    }

    /// <summary>Makes an area from a list.</summary>
    /// <param name="values">The left edge, the top edge, the width and the height.</param>
    /// <returns>The area.</returns>
    /// <exception cref="ArgumentException">The list does not hold four values.</exception>
    private static GifRect GetRect(int[] values) =>
        values is [var left, var top, var width, var height]
            ? new(left, top, width, height)
            : throw new ArgumentException("Four values are expected.", nameof(values));
}
