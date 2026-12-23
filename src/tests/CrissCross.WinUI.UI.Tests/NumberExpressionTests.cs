// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the results of <see cref="NumberExpression"/>.</summary>
public sealed class NumberExpressionTests
{
    /// <summary>The operators have their usual order.</summary>
    /// <param name="text">The expression.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("42", 42D)]
    [Arguments(" 1.5 ", 1.5D)]
    [Arguments(".5", 0.5D)]
    [Arguments("2 * (3 + 4)", 14D)]
    [Arguments("2+3*4", 14D)]
    [Arguments("10-4-3", 3D)]
    [Arguments("100/10/5", 2D)]
    [Arguments("2*3^2", 18D)]
    [Arguments("2^3^2", 512D)]
    [Arguments("2^-1", 0.5D)]
    [Arguments("-2^2", -4D)]
    [Arguments("(-2)^2", 4D)]
    [Arguments("3--2", 5D)]
    [Arguments("+-+5", -5D)]
    [Arguments("((((7))))", 7D)]
    [Arguments("1\t+\n1", 2D)]
    public async Task Evaluate_CalculatesTheResult(string text, double expected) =>
        await Assert.That(NumberExpression.Evaluate(text, CultureInfo.InvariantCulture)).IsEqualTo(expected);

    /// <summary>Text that is not an expression, and a result that is not finite, give no number.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("  ")]
    [Arguments("abc")]
    [Arguments("1 +")]
    [Arguments("1 + x")]
    [Arguments("2 *")]
    [Arguments("2 ^")]
    [Arguments("-")]
    [Arguments("(1")]
    [Arguments("()")]
    [Arguments("1)")]
    [Arguments("1 2")]
    [Arguments("2(3)")]
    [Arguments(".")]
    [Arguments("1.2.3")]
    [Arguments("1e5")]
    [Arguments("1/0")]
    [Arguments("0/0")]
    [Arguments("10^999")]
    [Arguments("(-1)^0.5")]
    [Arguments("5\0")]
    [Arguments("5\0abc")]
    public async Task Evaluate_RefusesOtherText(string? text) =>
        await Assert.That(NumberExpression.Evaluate(text, CultureInfo.InvariantCulture)).IsNull();

    /// <summary>The culture sets the decimal separator, also when it has more than one character.</summary>
    /// <param name="separator">The separator.</param>
    /// <param name="text">The expression.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(",", "1,5 + 1,5", 3D)]
    [Arguments(",", "1.5", null)]
    [Arguments("::", "1::5 * 2", 3D)]
    public async Task Evaluate_UsesTheDecimalSeparatorOfTheCulture(string separator, string text, double? expected)
    {
        var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.NumberFormat.NumberGroupSeparator = " ";
        culture.NumberFormat.NumberDecimalSeparator = separator;

        await Assert.That(NumberExpression.Evaluate(text, culture)).IsEqualTo(expected);
    }

    /// <summary>Deep nesting is refused before it can exhaust the stack, and normal nesting is not.</summary>
    /// <param name="opening">The repeated text before the number.</param>
    /// <param name="closing">The repeated text after the number.</param>
    /// <param name="depth">The number of repetitions.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("(", ")", 50, 1D)]
    [Arguments("(", ")", 100_000, null)]
    [Arguments("-", "", 50, 1D)]
    [Arguments("-", "", 100_000, null)]
    [Arguments("1^", "", 100_000, null)]
    public async Task Evaluate_LimitsTheDepth(string opening, string closing, int depth, double? expected)
    {
        var text = new StringBuilder().Insert(0, opening, depth).Append('1').Insert(1 + (opening.Length * depth), closing, depth).ToString();

        await Assert.That(NumberExpression.Evaluate(text, CultureInfo.InvariantCulture)).IsEqualTo(expected);
    }
}
