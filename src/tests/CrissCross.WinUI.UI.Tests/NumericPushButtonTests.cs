// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="NumericPushButton"/>.</summary>
public sealed class NumericPushButtonTests
{
    /// <summary>A value outside the limits is replaced by the previous value, moved within the limits.</summary>
    /// <param name="value">The requested value.</param>
    /// <param name="fallback">The previous value.</param>
    /// <param name="minimum">The lower limit.</param>
    /// <param name="maximum">The upper limit.</param>
    /// <param name="expected">The expected value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(5D, 1D, 0D, 10D, 5D)]
    [Arguments(0D, 1D, 0D, 10D, 0D)]
    [Arguments(10D, 1D, 0D, 10D, 10D)]
    [Arguments(11D, 1D, 0D, 10D, 1D)]
    [Arguments(-1D, 1D, 0D, 10D, 1D)]
    [Arguments(11D, 20D, 0D, 10D, 10D)]
    [Arguments(-1D, -5D, 0D, 10D, 0D)]
    [Arguments(double.NaN, 1D, 0D, 10D, 1D)]
    [Arguments(1000D, 1D, null, null, 1000D)]
    [Arguments(-1000D, 1D, null, 10D, -1000D)]
    [Arguments(double.PositiveInfinity, 1D, null, null, 1D)]
    public async Task Coerce_KeepsTheValueInTheLimits(double value, double fallback, double? minimum, double? maximum, double expected) =>
        await Assert.That(NumericPushButton.Coerce(value, fallback, minimum, maximum)).IsEqualTo(expected);

    /// <summary>The text has the rounded value and its units, on one line or on two.</summary>
    /// <param name="value">The value.</param>
    /// <param name="decimalPlaces">The number of decimal places.</param>
    /// <param name="units">The units.</param>
    /// <param name="unitsOnNewLine">Whether the units start a new line.</param>
    /// <param name="number">The expected number.</param>
    /// <param name="suffix">The expected text after the number.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(12.345D, 1, "mm", false, 12.3D, " mm")]
    [Arguments(12.345D, 0, "mm", true, 12D, "\r\nmm")]
    [Arguments(12.6D, -1, "mm", false, 13D, " mm")]
    [Arguments(12.5D, 99, null, false, 12.5D, " ")]
    public async Task FormatContent_RoundsAndAddsTheUnits(double value, int decimalPlaces, string? units, bool unitsOnNewLine, double number, string suffix) =>
        await Assert
            .That(NumericPushButton.FormatContent(value, decimalPlaces, units, unitsOnNewLine))
            .IsEqualTo(number.ToString(CultureInfo.CurrentCulture) + suffix);

    /// <summary>Changes outside the range retain the previous value; tighter limits move it into range.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Value_RejectsOutOfRangeChanges()
    {
        const double maximum = 10D;
        const double initialValue = 4D;
        const double rejectedValue = 11D;
        const double tighterMaximum = 3D;
        var result = await WinUiThread.Run(static () =>
        {
            using var button = new NumericPushButton { Minimum = 0D, Maximum = maximum, Value = initialValue };
            var changes = 0;
            button.ValueChanged += (_, _) => changes++;
            button.Value = rejectedValue;
            var retainedValue = button.Value;
            changes = 0;
            button.Maximum = tighterMaximum;
            return (RetainedValue: retainedValue, button.Value, Changes: changes);
        });
        await Assert.That(result.RetainedValue).IsEqualTo(initialValue);
        await Assert.That(result.Value).IsEqualTo(tighterMaximum);
        await Assert.That(result.Changes).IsEqualTo(1);
    }

    /// <summary>A user change is reported once, and formatting follows the configured units.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ValueChanged_ReportsUserChangesAndUpdatesContent()
    {
        const double enteredValue = 12.34D;
        const double roundedValue = 12.3D;
        var result = await WinUiThread.Run(static () =>
        {
            using var button = new NumericPushButton { DecimalPlaces = 1, Units = "mm" };
            NumberPadValueChangedEventArgs? last = null;
            button.ValueChanged += (_, args) => last = args;
            button.UserChanged = true;
            button.Value = enteredValue;
            var userChanged = last?.UserChanged;
            var value = last?.Value;
            var flag = button.UserChanged;
            var content = button.Content;
            var expectedContent = $"{roundedValue.ToString(CultureInfo.CurrentCulture)} mm";
            button.UnitsOnNewLine = true;
            return (
                UserChanged: userChanged,
                Value: value,
                Flag: flag,
                Content: content,
                ExpectedContent: expectedContent,
                MultilineContent: button.Content,
                ExpectedMultilineContent: $"{roundedValue.ToString(CultureInfo.CurrentCulture)}\r\nmm");
        });
        await Assert.That(result.UserChanged).IsTrue();
        await Assert.That(result.Value).IsEqualTo(enteredValue);
        await Assert.That(result.Flag).IsFalse();
        await Assert.That(result.Content).IsEqualTo(result.ExpectedContent);
        await Assert.That(result.MultilineContent).IsEqualTo(result.ExpectedMultilineContent);
    }
}
