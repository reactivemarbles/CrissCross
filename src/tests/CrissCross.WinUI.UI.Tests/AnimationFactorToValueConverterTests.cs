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

/// <summary>Checks the <see cref="AnimationFactorToValueConverter"/>.</summary>
public sealed class AnimationFactorToValueConverterTests
{
    /// <summary>A value is multiplied by the factor, whose sign can be reversed. Without two numbers the result is zero.</summary>
    /// <param name="value">The full value.</param>
    /// <param name="factor">The animation factor.</param>
    /// <param name="parameter">The converter argument.</param>
    /// <param name="expected">The expected value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(80D, 0.25D, null, 20D)]
    [Arguments(80D, 0.25D, "negative", -20D)]
    [Arguments(80D, 0.25D, "other", 20D)]
    [Arguments("80", 0.25D, null, 0D)]
    [Arguments(80D, "0.25", null, 0D)]
    public async Task Convert_ScalesTheValue(object value, object factor, object? parameter, double expected) =>
        await Assert.That(new AnimationFactorToValueConverter().Convert([value, factor], parameter)).IsEqualTo(expected);
}
