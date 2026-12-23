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

/// <summary>Checks the rules of <see cref="NumberBoxInput"/>.</summary>
public sealed class NumberBoxInputTests
{
    /// <summary>A plain number is read, and an expression only when it is accepted.</summary>
    /// <param name="text">The text.</param>
    /// <param name="acceptsExpression">Whether expressions are accepted.</param>
    /// <param name="expected">The expected number.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("12", false, 12D)]
    [Arguments("12", true, 12D)]
    [Arguments("-3", false, -3D)]
    [Arguments("2*3", true, 6D)]
    [Arguments("2*3", false, null)]
    [Arguments("abc", true, null)]
    [Arguments("", true, null)]
    [Arguments("NaN", true, null)]
    public async Task Parse_ReadsTheNumber(string text, bool acceptsExpression, double? expected) =>
        await Assert
            .That(NumberBoxInput.Parse(text, new ValidateNumberFormatter(), acceptsExpression, CultureInfo.InvariantCulture))
            .IsEqualTo(expected);

    /// <summary>A number moves to the nearest limit. The minimum wins over a smaller maximum.</summary>
    /// <param name="value">The number.</param>
    /// <param name="minimum">The minimum.</param>
    /// <param name="maximum">The maximum.</param>
    /// <param name="expected">The expected number.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(5D, 0D, 10D, 5D)]
    [Arguments(-5D, 0D, 10D, 0D)]
    [Arguments(15D, 0D, 10D, 10D)]
    [Arguments(5D, 10D, 0D, 10D)]
    [Arguments(null, 1D, 10D, null)]
    public async Task Limit_StaysInTheRange(double? value, double minimum, double maximum, double? expected) =>
        await Assert.That(NumberBoxInput.Limit(value, minimum, maximum)).IsEqualTo(expected);

    /// <summary>The text has the rounded number. Decimal places outside the range are limited.</summary>
    /// <param name="value">The number.</param>
    /// <param name="decimalPlaces">The decimal places.</param>
    /// <param name="expected">The number in the text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1.2345D, 2, 1.23D)]
    [Arguments(1.2345D, 0, 1D)]
    [Arguments(1.6D, -1, 2D)]
    [Arguments(1.2345D, 99, 1.2345D)]
    public async Task Format_RoundsTheNumber(double value, int decimalPlaces, double expected) =>
        await Assert
            .That(NumberBoxInput.Format(value, new ValidateNumberFormatter(), decimalPlaces))
            .IsEqualTo(expected.ToString(CultureInfo.CurrentCulture));

    /// <summary>No number gives no text.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Format_IsEmptyWithoutANumber() =>
        await Assert.That(NumberBoxInput.Format(null, new ValidateNumberFormatter(), 0)).IsEmpty();

    /// <summary>Step buttons show only when the value can change, and compact ones expand with the focus.</summary>
    /// <param name="mode">The requested placement.</param>
    /// <param name="canEdit">Whether the value can change.</param>
    /// <param name="isFocused">Whether the box has the focus.</param>
    /// <param name="expected">The expected state.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(NumberBoxSpinButtonPlacementMode.Hidden, true, true, "SpinButtonsCollapsed")]
    [Arguments(NumberBoxSpinButtonPlacementMode.Inline, true, false, "SpinButtonsInline")]
    [Arguments(NumberBoxSpinButtonPlacementMode.Inline, false, false, "SpinButtonsCollapsed")]
    [Arguments(NumberBoxSpinButtonPlacementMode.Compact, true, false, "SpinButtonsCompact")]
    [Arguments(NumberBoxSpinButtonPlacementMode.Compact, true, true, "SpinButtonsInline")]
    [Arguments(NumberBoxSpinButtonPlacementMode.Compact, false, true, "SpinButtonsCollapsed")]
    public async Task GetSpinButtonState_FitsTheMode(NumberBoxSpinButtonPlacementMode mode, bool canEdit, bool isFocused, string expected) =>
        await Assert.That(NumberBoxInput.GetSpinButtonState(mode, canEdit, isFocused)).IsEqualTo(expected);
}
