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

/// <summary>Checks the <see cref="DividedSizeConverter"/>.</summary>
public sealed class DividedSizeConverterTests
{
    /// <summary>A size is divided by the argument.</summary>
    /// <param name="value">The size.</param>
    /// <param name="divisor">The divisor.</param>
    /// <param name="expected">The expected size.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(80D, 4D, 20D)]
    [Arguments(5D, 2D, 2.5D)]
    public async Task Convert_DividesTheSize(double value, double divisor, double expected) =>
        await Assert.That(new DividedSizeConverter().Convert(value, typeof(double), divisor, string.Empty)).IsEqualTo(expected);
}
