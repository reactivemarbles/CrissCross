// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Input;
using Windows.System;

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

    /// <summary>The command that clears the entry.</summary>
    private const string ClearCommand = "clear";

    /// <summary>The template part that accepts the entry.</summary>
    private const string AcceptButtonPart = "PART_AcceptButton";

    /// <summary>The number row and keypad map to the same entry symbols while navigation keys are ignored.</summary>
    /// <param name="key">A Windows virtual key.</param>
    /// <param name="symbol">The entry recognized by the number pad, if any.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(VirtualKey.Number0, "0")]
    [Arguments(VirtualKey.Number9, "9")]
    [Arguments(VirtualKey.NumberPad0, "0")]
    [Arguments(VirtualKey.NumberPad9, "9")]
    [Arguments((VirtualKey)0xBD, "-")]
    [Arguments(VirtualKey.Subtract, "-")]
    [Arguments((VirtualKey)0xBE, ".")]
    [Arguments((VirtualKey)0xBC, ".")]
    [Arguments(VirtualKey.Decimal, ".")]
    [Arguments(VirtualKey.Tab, null)]
    [Arguments(VirtualKey.Enter, null)]
    public async Task EntryKey_UsesTheSameSymbolsAsKeypadButtons(VirtualKey key, string? symbol) =>
        await Assert.That(NumberPad.GetEntryKey(key)).IsEqualTo(symbol);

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
            command.Execute(ClearCommand);
            command.Execute(AcceptCommand);
            var emptyEnabled = owner.IsEnabled;
            command.Execute("9");
            command.Execute("9");
            command.Execute(AcceptCommand);
            var invalidValue = owner.Value;
            var invalidEnabled = owner.IsEnabled;
            command.Execute(ClearCommand);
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

    /// <summary>The native keypad hosts the entry and unit, validates keys, and updates its mask.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Template_ShowsTheEntryAndUpdatesAcceptanceAndMask()
    {
        const double maximum = 10D;
        const double acceptedValue = 5D;
        var hostsEntry = false;
        var hostsUnit = false;
        var invalidDisabled = false;
        var validEnabled = false;
        var hidden = false;
        var visible = false;
        var ownerEnabled = false;
        var value = double.NaN;
        await WinUiThread.Run(async () =>
        {
            using var owner = new NumericPushButton { Minimum = 0D, Maximum = maximum, Units = "mm", UseCrissCrossThemeManager = false };
            await TestWindow.Show(owner, async () =>
            {
                ((ICommand)owner.ShowKeypad).Execute(null);
                var pad = FindOpenPad(owner);
                if (!await TestWindow.WaitUntil(() => TestWindow.Find<Microsoft.UI.Xaml.Controls.Control>(pad, AcceptButtonPart) is not null))
                {
                    throw new InvalidOperationException("The keypad template did not load.");
                }

                hostsEntry = ReferenceEquals(TestWindow.Find<Microsoft.UI.Xaml.Controls.ContentPresenter>(pad, "PART_ValueHost")?.Content, pad.Value);
                hostsUnit = ReferenceEquals(TestWindow.Find<Microsoft.UI.Xaml.Controls.ContentPresenter>(pad, "PART_UnitHost")?.Content, pad.Unit);
                var accept = TestWindow.Find<Microsoft.UI.Xaml.Controls.Control>(pad, AcceptButtonPart)!;
                var mask = TestWindow.Find<Microsoft.UI.Xaml.FrameworkElement>(pad, "PART_Mask")!;
                var command = (ICommand)pad.TemplateButtonCommand;
                command.Execute("9");
                command.Execute("9");
                invalidDisabled = !accept.IsEnabled;
                command.Execute(ClearCommand);
                command.Execute("5");
                validEnabled = accept.IsEnabled;
                pad.HideMask = true;
                hidden = mask.Visibility == Microsoft.UI.Xaml.Visibility.Collapsed;
                pad.HideMask = false;
                visible = mask.Visibility == Microsoft.UI.Xaml.Visibility.Visible;
                command.Execute(AcceptCommand);
                ownerEnabled = owner.IsEnabled;
                value = owner.Value;
            });
        });
        await Assert.That(hostsEntry).IsTrue();
        await Assert.That(hostsUnit).IsTrue();
        await Assert.That(invalidDisabled).IsTrue();
        await Assert.That(validEnabled).IsTrue();
        await Assert.That(hidden).IsTrue();
        await Assert.That(visible).IsTrue();
        await Assert.That(ownerEnabled).IsTrue();
        await Assert.That(value).IsEqualTo(acceptedValue);
    }

    /// <summary>An open keypad rereads the owner's units and limits and cancels without committing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OwnerChanges_RefreshUnitsAndLimitsWhileTheKeypadIsOpen()
    {
        const double enteredValue = 5D;
        const double initialValue = 2D;
        const double restrictedMaximum = 4D;
        var disabledByLimit = false;
        var enabledWithoutLimits = false;
        var unit = string.Empty;
        var value = double.NaN;
        var editedValue = double.NaN;
        var closed = false;
        await WinUiThread.Run(async () =>
        {
            using var owner = new NumericPushButton { Value = initialValue, UseCrissCrossThemeManager = false };
            await TestWindow.Show(owner, async () =>
            {
                ((ICommand)owner.ShowKeypad).Execute(null);
                var pad = FindOpenPad(owner);
                if (!await TestWindow.WaitUntil(() => TestWindow.Find<Microsoft.UI.Xaml.Controls.Control>(pad, AcceptButtonPart) is not null))
                {
                    throw new InvalidOperationException("The keypad template did not load.");
                }

                var accept = TestWindow.Find<Microsoft.UI.Xaml.Controls.Control>(pad, AcceptButtonPart)!;
                var command = (ICommand)pad.TemplateButtonCommand;
                command.Execute(enteredValue.ToString(CultureInfo.InvariantCulture));
                owner.Maximum = restrictedMaximum;
                disabledByLimit = !accept.IsEnabled;
                owner.Minimum = null;
                owner.Maximum = null;
                enabledWithoutLimits = accept.IsEnabled;
                owner.Units = "kg";
                unit = pad.Unit.Content?.ToString() ?? string.Empty;
                command.Execute("cancel");
                value = owner.Value;
                editedValue = owner.EditedValue;
                closed = await TestWindow.WaitUntil(() => !pad.IsLoaded && owner.IsEnabled);
            });
        });
        await Assert.That(disabledByLimit).IsTrue();
        await Assert.That(enabledWithoutLimits).IsTrue();
        await Assert.That(unit).IsEqualTo("kg");
        await Assert.That(value).IsEqualTo(initialValue);
        await Assert.That(editedValue).IsEqualTo(0D);
        await Assert.That(closed).IsTrue();
    }

    /// <summary>Empty commands leave the entry intact and disposal closes a loaded keypad without committing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Dispose_ClosesTheLoadedKeypadAndPreservesTheOwnerValue()
    {
        const double originalValue = 3D;
        var ignoredEmptyKeys = false;
        var closed = false;
        var value = double.NaN;
        await WinUiThread.Run(async () =>
        {
            using var owner = new NumericPushButton { Value = originalValue, UseCrissCrossThemeManager = false };
            await TestWindow.Show(owner, async () =>
            {
                ((ICommand)owner.ShowKeypad).Execute(null);
                var pad = FindOpenPad(owner);
                if (!await TestWindow.WaitUntil(() => pad.IsLoaded))
                {
                    throw new InvalidOperationException("The keypad did not load.");
                }

                var command = (ICommand)pad.TemplateButtonCommand;
                command.Execute("6");
                var entry = pad.Value.Text;
                command.Execute(null);
                command.Execute(string.Empty);
                ignoredEmptyKeys = string.Equals(entry, pad.Value.Text, StringComparison.Ordinal);
                owner.DisposeKeypad();
                owner.DisposeKeypad();
                closed = await TestWindow.WaitUntil(() => !pad.IsLoaded && owner.IsEnabled);
                value = owner.Value;
            });
        });
        await Assert.That(ignoredEmptyKeys).IsTrue();
        await Assert.That(closed).IsTrue();
        await Assert.That(value).IsEqualTo(originalValue);
    }

    /// <summary>Finds the keypad opened by the owner's public command.</summary>
    /// <param name="owner">The button with the open keypad.</param>
    /// <returns>The popup's keypad.</returns>
    /// <exception cref="InvalidOperationException">The keypad popup was not opened.</exception>
    private static NumberPad FindOpenPad(NumericPushButton owner)
    {
        foreach (var popup in Microsoft.UI.Xaml.Media.VisualTreeHelper.GetOpenPopupsForXamlRoot(owner.XamlRoot))
        {
            if (popup.Child is NumberPad pad)
            {
                return pad;
            }
        }

        throw new InvalidOperationException("The number pad popup was not opened.");
    }
}
