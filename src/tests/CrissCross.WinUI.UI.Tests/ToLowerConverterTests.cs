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

/// <summary>Checks the <see cref="ToLowerConverter"/>.</summary>
public sealed class ToLowerConverterTests
{
    /// <summary>Text becomes lower case. A missing value stays missing.</summary>
    /// <param name="value">The value.</param>
    /// <param name="expected">The expected text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("MiXed 1", "mixed 1")]
    [Arguments(true, "true")]
    [Arguments(null, null)]
    public async Task Convert_ChangesTheCase(object? value, string? expected) =>
        await Assert.That(new ToLowerConverter().Convert(value, typeof(string), null, string.Empty)).IsEqualTo(expected);

    /// <summary>The way back does not change the value.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConvertBack_KeepsTheValue() =>
        await Assert.That(new ToLowerConverter().ConvertBack("MiXed", typeof(string), null, string.Empty)).IsEqualTo("MiXed");
}
