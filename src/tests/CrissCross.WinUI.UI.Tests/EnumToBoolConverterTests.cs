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

/// <summary>Checks the <see cref="EnumToBoolConverter{TEnum}"/>.</summary>
public sealed class EnumToBoolConverterTests
{
    /// <summary>The result is true for the expected value only.</summary>
    /// <param name="value">The value.</param>
    /// <param name="parameter">The expected value.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(DayOfWeek.Monday, DayOfWeek.Monday, true)]
    [Arguments(DayOfWeek.Monday, DayOfWeek.Friday, false)]
    public async Task Convert_ComparesTheValues(DayOfWeek value, DayOfWeek parameter, bool expected) =>
        await Assert.That(new EnumToBoolConverter<DayOfWeek>().Convert(value, typeof(bool), parameter, string.Empty)).IsEqualTo(expected);

    /// <summary>Both values must have the type of the converter.</summary>
    /// <param name="value">The value.</param>
    /// <param name="parameter">The expected value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1, DayOfWeek.Monday)]
    [Arguments(DayOfWeek.Monday, "Monday")]
    public async Task Convert_WithAnotherType_Throws(object value, object parameter) =>
        await Assert.That(() => new EnumToBoolConverter<DayOfWeek>().Convert(value, typeof(bool), parameter, string.Empty))
            .Throws<ArgumentException>();
}
