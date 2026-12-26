// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the <see cref="RightSplitThicknessConverter"/>.</summary>
public sealed class RightSplitThicknessConverterTests
{
    /// <summary>The left edge is removed, and the others keep their thickness.</summary>
    /// <param name="left">The left edge.</param>
    /// <param name="top">The top edge.</param>
    /// <param name="right">The right edge.</param>
    /// <param name="bottom">The bottom edge.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1D, 2D, 3D, 4D)]
    [Arguments(0D, 0D, 0D, 0D)]
    public async Task Convert_RemovesTheInnerEdge(double left, double top, double right, double bottom)
    {
        var thickness = new Thickness(left, top, right, bottom);

        await Assert.That(new RightSplitThicknessConverter().Convert(thickness, typeof(Thickness), string.Empty, string.Empty))
            .IsEqualTo(new Thickness(0, top, right, bottom));
    }

    /// <summary>A value of another type passes through.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Convert_KeepsAnotherValue() =>
        await Assert.That(new RightSplitThicknessConverter().Convert("4", typeof(Thickness), string.Empty, string.Empty)).IsEqualTo("4");
}
