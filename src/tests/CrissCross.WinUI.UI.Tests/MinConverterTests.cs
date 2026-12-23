// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the <see cref="MinConverter"/>.</summary>
public sealed class MinConverterTests
{
    /// <summary>The smallest value is chosen, wherever it is.</summary>
    /// <param name="values">The values.</param>
    /// <param name="expected">The expected value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(new[] { 3D, 1D, 2D }, 1D)]
    [Arguments(new[] { -3D, 1D, 2D }, -3D)]
    [Arguments(new[] { 3D, 2D, 1D }, 1D)]
    [Arguments(new[] { 5D }, 5D)]
    public async Task Convert_ChoosesTheSmallest(double[] values, double expected) =>
        await Assert.That(new MinConverter().Convert(Array.ConvertAll(values, static value => (object)value), null)).IsEqualTo(expected);

    /// <summary>There is no smallest value of nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Convert_WithoutValues_Throws() =>
        await Assert.That(static () => new MinConverter().Convert([], null)).Throws<InvalidOperationException>();
}
