// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks editing and stepping a number box.</summary>
public sealed class NumberBoxTests
{
    /// <summary>Stepping first commits an expression and applies the configured limit.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Increment_CommitsTypedExpressionAndLimitsTheResult()
    {
        const double maximum = 10D;
        const double smallChange = 3D;
        var result = await WinUiThread.Run(static () =>
        {
            var box = new NumberBox { Maximum = maximum, SmallChange = smallChange, Text = "2 * 4" };
            ((ICommand)box.TemplateButtonCommand).Execute("increment");
            return (box.Value, box.Text, ExpectedText: box.NumberFormatter.FormatDouble(maximum));
        });
        await Assert.That(result.Value).IsEqualTo(maximum);
        await Assert.That(result.Text).IsEqualTo(result.ExpectedText);
    }

    /// <summary>Invalid input is restored before a step when validation is enabled.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Decrement_RestoresInvalidTextBeforeStepping()
    {
        const double initialValue = 4D;
        const double smallChange = 2D;
        var result = await WinUiThread.Run(static () =>
        {
            var box = new NumberBox { Value = initialValue, SmallChange = smallChange };
            box.Text = "invalid";
            ((ICommand)box.TemplateButtonCommand).Execute("decrement");
            return (box.Value, box.Text, ExpectedText: box.NumberFormatter.FormatDouble(smallChange));
        });
        await Assert.That(result.Value).IsEqualTo(smallChange);
        await Assert.That(result.Text).IsEqualTo(result.ExpectedText);
    }

    /// <summary>Assigning a value clamps it and reports only a real change.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Value_ClampsAndRaisesOneEventForTheEffectiveChange()
    {
        const double maximum = 5D;
        const double firstValue = 9D;
        const double secondValue = 6D;
        var result = await WinUiThread.Run(static () =>
        {
            var box = new NumberBox { Minimum = 0D, Maximum = maximum };
            var events = 0;
            box.ValueChanged += (_, _) => events++;
            box.Value = firstValue;
            box.Value = secondValue;
            return (box.Value, Events: events, box.Text, ExpectedText: box.NumberFormatter.FormatDouble(maximum));
        });
        await Assert.That(result.Value).IsEqualTo(maximum);
        await Assert.That(result.Events).IsEqualTo(1);
        await Assert.That(result.Text).IsEqualTo(result.ExpectedText);
    }

    /// <summary>Applying the template commits text supplied before the control is loaded.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Template_CommitsInitialText()
    {
        const double ExpectedValue = 8D;
        double? value = null;
        await WinUiThread.Run(async () =>
        {
            var box = new NumberBox { Text = "2 * 4" };
            await TestWindow.Show(box, async () =>
            {
                value = box.Value;
                await Assert.That(box.Text).IsEqualTo(box.NumberFormatter.FormatDouble(ExpectedValue));
            });
        });

        await Assert.That(value).IsEqualTo(ExpectedValue);
    }

    /// <summary>Stepping a rounded display retains the precision of the underlying value.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Increment_PreservesPrecisionBeyondDisplayedDecimals()
    {
        const double value = 1.234D;
        var result = await WinUiThread.Run(static () =>
        {
            var box = new NumberBox { Value = value, MaxDecimalPlaces = 1, SmallChange = 1D };
            ((ICommand)box.TemplateButtonCommand).Execute("increment");
            return box.Value;
        });

        await Assert.That(result).IsEqualTo(value + 1D);
    }

    /// <summary>Stepping an empty box starts from zero.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Decrement_FromEmptyStartsAtZero()
    {
        const double Step = 2D;
        var result = await WinUiThread.Run(static () =>
        {
            var box = new NumberBox { SmallChange = Step };
            ((ICommand)box.TemplateButtonCommand).Execute("decrement");
            return box.Value;
        });

        await Assert.That(result).IsEqualTo(-Step);
    }
}
