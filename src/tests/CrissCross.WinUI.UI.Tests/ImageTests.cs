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

/// <summary>Checks the corners of <see cref="Image"/>.</summary>
public sealed class ImageTests
{
    /// <summary>The corner loses half the border, in whole units.</summary>
    /// <param name="outer">The outer radius.</param>
    /// <param name="first">The thickness of one side.</param>
    /// <param name="second">The thickness of the other side.</param>
    /// <param name="expected">The expected radius.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(8D, 0D, 0D, 8D)]
    [Arguments(8D, 2D, 2D, 7D)]
    [Arguments(8D, 2D, 6D, 6D)]
    [Arguments(8D, 1.5D, 1.5D, 7D)]
    [Arguments(1D, 10D, 10D, 0D)]
    public async Task GetInnerRadius_SubtractsHalfTheBorder(double outer, double first, double second, double expected) =>
        await Assert.That(Image.GetInnerRadius(outer, first, second)).IsEqualTo(expected);
}
