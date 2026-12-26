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

/// <summary>Checks the <see cref="ProgressThicknessConverter"/>.</summary>
public sealed class ProgressThicknessConverterTests
{
    /// <summary>The ring is one eighth of the height thick, or 12 without a height.</summary>
    /// <param name="value">The height.</param>
    /// <param name="expected">The expected thickness.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(80D, 10D)]
    [Arguments(0D, 0D)]
    [Arguments("80", 12D)]
    [Arguments(null, 12D)]
    public async Task Convert_DependsOnTheHeight(object? value, double expected) =>
        await Assert.That(new ProgressThicknessConverter().Convert(value!, typeof(double), string.Empty, string.Empty)).IsEqualTo(expected);
}
