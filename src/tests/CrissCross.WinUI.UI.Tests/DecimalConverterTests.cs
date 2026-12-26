// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Gauges.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the text of <see cref="DecimalConverter"/>.</summary>
public sealed class DecimalConverterTests
{
    /// <summary>A number with more decimal places than the tests ask for.</summary>
    private const double Number = 1234.5678D;

    /// <summary>The number of decimal places decides how the number is rounded.</summary>
    /// <param name="value">The number.</param>
    /// <param name="decimals">The number of decimal places.</param>
    /// <param name="expected">The expected text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1234.5678D, 2, "1234.57")]
    [Arguments(1234.5678D, 0, "1235")]
    [Arguments(1234.5678D, -3, "1235")]
    [Arguments(-0.25D, 3, "-0.250")]
    [Arguments(5D, 1, "5.0")]
    public async Task Format_UsesTheDecimalPlaces(double value, int decimals, string expected) =>
        await Assert.That(DecimalConverter.Format(value, decimals, CultureInfo.InvariantCulture)).IsEqualTo(expected);

    /// <summary>A count above the limit of a format does not fail.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Format_AcceptsAnyCount() =>
        await Assert.That(DecimalConverter.Format(0D, int.MaxValue, CultureInfo.InvariantCulture)).StartsWith("0.000");

    /// <summary>The separator comes from the culture.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Format_UsesTheSeparatorOfTheCulture()
    {
        var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.NumberFormat.NumberDecimalSeparator = ";";

        await Assert.That(DecimalConverter.Format(Number, 1, culture)).IsEqualTo("1234;6");
    }

    /// <summary>The parameter can be a number or text, and anything else stands for no decimal places.</summary>
    /// <param name="parameter">The converter parameter.</param>
    /// <param name="decimals">The expected number of decimal places.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(2, 2)]
    [Arguments("3", 3)]
    [Arguments("two", 0)]
    [Arguments(null, 0)]
    public async Task Convert_ReadsTheParameter(object? parameter, int decimals) =>
        await Assert.That(new DecimalConverter().Convert(Number, typeof(string), parameter!, string.Empty))
            .IsEqualTo(DecimalConverter.Format(Number, decimals, CultureInfo.CurrentCulture));

    /// <summary>A value that is not a number shows as zero.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("text")]
    [Arguments(null)]
    public async Task Convert_ShowsZeroForOtherValues(object? value) =>
        await Assert.That(new DecimalConverter().Convert(value!, typeof(string), 1, string.Empty)).IsEqualTo("0");

    /// <summary>The value passes back unchanged.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConvertBack_ReturnsTheValue() =>
        await Assert.That(new DecimalConverter().ConvertBack("12", typeof(double), 1, string.Empty)).IsEqualTo("12");
}
