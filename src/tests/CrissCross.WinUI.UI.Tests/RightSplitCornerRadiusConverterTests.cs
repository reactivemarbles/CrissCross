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

/// <summary>Checks the <see cref="RightSplitCornerRadiusConverter"/>.</summary>
public sealed class RightSplitCornerRadiusConverterTests
{
    /// <summary>The corners on the left become square, and the others keep their radius.</summary>
    /// <param name="topLeft">The radius at the top left.</param>
    /// <param name="topRight">The radius at the top right.</param>
    /// <param name="bottomRight">The radius at the bottom right.</param>
    /// <param name="bottomLeft">The radius at the bottom left.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1D, 2D, 3D, 4D)]
    [Arguments(0D, 0D, 0D, 0D)]
    public async Task Convert_SquaresTheInnerCorners(double topLeft, double topRight, double bottomRight, double bottomLeft)
    {
        var radius = new CornerRadius(topLeft, topRight, bottomRight, bottomLeft);

        await Assert.That(new RightSplitCornerRadiusConverter().Convert(radius, typeof(CornerRadius), string.Empty, string.Empty))
            .IsEqualTo(new CornerRadius(0, topRight, bottomRight, 0));
    }

    /// <summary>A value of another type passes through.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Convert_KeepsAnotherValue() =>
        await Assert.That(new RightSplitCornerRadiusConverter().Convert("4", typeof(CornerRadius), string.Empty, string.Empty)).IsEqualTo("4");
}
