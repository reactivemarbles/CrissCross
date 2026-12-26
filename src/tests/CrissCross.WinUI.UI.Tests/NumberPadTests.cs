// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks entry and acceptance on the number pad.</summary>
public sealed class NumberPadTests
{
    /// <summary>The command that accepts the entered number.</summary>
    private const string AcceptCommand = "accept";

    /// <summary>Digits replace the initial value, while sign and separator preserve the entry.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Keys_BuildAnEntryAndCancelWithoutChangingTheOwner()
    {
        const double initialValue = 7D;
        var result = await WinUiThread.Run(static () =>
        {
            using var owner = new NumericPushButton { Value = initialValue, Units = "mm" };
            using var pad = new NumberPad(owner);
            var command = (ICommand)pad.TemplateButtonCommand;
            var initiallyEnabled = owner.IsEnabled;
            var unit = pad.Unit.Content;
            command.Execute("1");
            command.Execute(".");
            command.Execute("5");
            command.Execute("-");
            var text = pad.Value.Text;
            var expectedText = $"-1{CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator}5";
            command.Execute("cancel");
            return (InitiallyEnabled: initiallyEnabled, Unit: unit, Text: text, ExpectedText: expectedText, owner.Value, owner.IsEnabled);
        });
        await Assert.That(result.InitiallyEnabled).IsFalse();
        await Assert.That(result.Unit).IsEqualTo("mm");
        await Assert.That(result.Text).IsEqualTo(result.ExpectedText);
        await Assert.That(result.Value).IsEqualTo(initialValue);
        await Assert.That(result.IsEnabled).IsTrue();
    }

    /// <summary>An out-of-range or empty entry cannot be accepted; a valid entry can.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Accept_RejectsInvalidEntriesAndCommitsAValidEntry()
    {
        const double maximum = 10D;
        const double initialValue = 2D;
        const double acceptedValue = 5D;
        var result = await WinUiThread.Run(static () =>
        {
            using var owner = new NumericPushButton { Minimum = 0D, Maximum = maximum, Value = initialValue };
            using var pad = new NumberPad(owner);
            var command = (ICommand)pad.TemplateButtonCommand;
            command.Execute("clear");
            command.Execute(AcceptCommand);
            var emptyEnabled = owner.IsEnabled;
            command.Execute("9");
            command.Execute("9");
            command.Execute(AcceptCommand);
            var invalidValue = owner.Value;
            var invalidEnabled = owner.IsEnabled;
            command.Execute("clear");
            command.Execute("5");
            command.Execute(AcceptCommand);
            return (EmptyEnabled: emptyEnabled, InvalidValue: invalidValue, InvalidEnabled: invalidEnabled, owner.Value, owner.EditedValue, owner.IsEnabled);
        });
        await Assert.That(result.EmptyEnabled).IsFalse();
        await Assert.That(result.InvalidValue).IsEqualTo(initialValue);
        await Assert.That(result.InvalidEnabled).IsFalse();
        await Assert.That(result.Value).IsEqualTo(acceptedValue);
        await Assert.That(result.EditedValue).IsEqualTo(acceptedValue);
        await Assert.That(result.IsEnabled).IsTrue();
    }

    /// <summary>A separate edit updates only the edited value.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Accept_WithSeparateEditPreservesTheOriginalValue()
    {
        const double initialValue = 3D;
        const double editedValue = 8D;
        var result = await WinUiThread.Run(static () =>
        {
            using var owner = new NumericPushButton { Value = initialValue, UseSeperateEditValue = true };
            using var pad = new NumberPad(owner);
            var command = (ICommand)pad.TemplateButtonCommand;
            command.Execute("8");
            command.Execute(AcceptCommand);
            return (owner.Value, owner.EditedValue, owner.IsEnabled);
        });
        await Assert.That(result.Value).IsEqualTo(initialValue);
        await Assert.That(result.EditedValue).IsEqualTo(editedValue);
        await Assert.That(result.IsEnabled).IsTrue();
    }
}
