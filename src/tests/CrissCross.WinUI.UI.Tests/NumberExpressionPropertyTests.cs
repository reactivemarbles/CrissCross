// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="NumberExpression"/> with generated expressions.</summary>
public sealed class NumberExpressionPropertyTests
{
    /// <summary>The number of inputs for each property.</summary>
    private const int Iterations = 2_000;

    /// <summary>The longest random text.</summary>
    private const int MaximumLength = 24;

    /// <summary>The largest number in an expression.</summary>
    private const int MaximumNumber = 1_000;

    /// <summary>The depth of a generated expression.</summary>
    private const int Depth = 4;

    /// <summary>Any text gives a finite number or no number.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Evaluate_NeverFails()
    {
        var inputs = Gen.OneOf(Gen.String, Gen.String[Gen.Char["0123456789.,+-*/^() \0e"], 0, MaximumLength]);

        await Assert
            .That(() => inputs.Sample(
                static text => NumberExpression.Evaluate(text, CultureInfo.InvariantCulture) is not { } number || double.IsFinite(number),
                iter: Iterations,
                threads: 1))
            .ThrowsNothing();
    }

    /// <summary>A written expression gives the number that the same calculation gives.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Evaluate_AgreesWithTheCalculation() =>
        await Assert
            .That(static () => CreateExpression(Depth).Sample(
                static expression =>
                {
                    double? expected = double.IsFinite(expression.Value) ? expression.Value : null;
                    return Nullable.Equals(NumberExpression.Evaluate(expression.Text, CultureInfo.InvariantCulture), expected);
                },
                iter: Iterations,
                threads: 1))
            .ThrowsNothing();

    /// <summary>Generates an expression together with its value.</summary>
    /// <param name="depth">The number of nested operators.</param>
    /// <returns>The generator.</returns>
    private static Gen<(string Text, double Value)> CreateExpression(int depth)
    {
        const double fraction = 8D;
        var number = Gen.Int[0, MaximumNumber].Select(static value => ((value / fraction).ToString(CultureInfo.InvariantCulture), value / fraction));
        if (depth == 0)
        {
            return number;
        }

        var operand = CreateExpression(depth - 1);
        var calculation = Gen.Select(
            operand,
            Gen.Char["+-*/^"],
            operand,
            static (left, sign, right) => ($"({left.Text} {sign}{right.Text})", Calculate(left.Value, sign, right.Value)));
        return Gen.OneOf(number, calculation, operand.Select(static value => ($"(-{value.Text})", -value.Value)));
    }

    /// <summary>Calculates one operation.</summary>
    /// <param name="left">The left number.</param>
    /// <param name="sign">The operator.</param>
    /// <param name="right">The right number.</param>
    /// <returns>The result.</returns>
    private static double Calculate(double left, char sign, double right) =>
        sign switch
        {
            '+' => left + right,
            '-' => left - right,
            '*' => left * right,
            '/' => left / right,
            _ => Math.Pow(left, right),
        };
}
