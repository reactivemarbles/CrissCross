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

/// <summary>Checks the <see cref="ProportialConverter"/>.</summary>
public sealed class ProportialConverterTests
{
    /// <summary>A value grows with the available size. Without three numbers the result is zero.</summary>
    /// <param name="value">The value.</param>
    /// <param name="available">The available size.</param>
    /// <param name="divisor">The divisor.</param>
    /// <param name="expected">The expected value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(10D, 8D, 2D, 40D)]
    [Arguments(10D, 1D, 4D, 2.5D)]
    [Arguments("10", 8D, 2D, 0D)]
    [Arguments(10D, "8", 2D, 0D)]
    [Arguments(10D, 8D, "2", 0D)]
    public async Task Convert_ScalesTheValue(object value, object available, object divisor, double expected) =>
        await Assert.That(new ProportialConverter().Convert([value, available, divisor], null)).IsEqualTo(expected);
}
