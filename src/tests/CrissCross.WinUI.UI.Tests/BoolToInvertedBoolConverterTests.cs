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

/// <summary>Checks the <see cref="BoolToInvertedBoolConverter"/>.</summary>
public sealed class BoolToInvertedBoolConverterTests
{
    /// <summary>Only false becomes true.</summary>
    /// <param name="value">The value.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, true)]
    [Arguments(true, false)]
    [Arguments("false", false)]
    [Arguments(null, false)]
    public async Task Convert_InvertsABoolean(object? value, bool expected) =>
        await Assert.That(new BoolToInvertedBoolConverter().Convert(value!, typeof(bool), string.Empty, string.Empty)).IsEqualTo(expected);
}
