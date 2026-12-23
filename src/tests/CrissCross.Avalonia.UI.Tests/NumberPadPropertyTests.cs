// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Interactivity;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using CsCheck;
using ReactiveUI;
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the number pad types what its buttons say.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class NumberPadPropertyTests
{
    /// <summary>The largest digit.</summary>
    private const int LargestDigit = 9;

    /// <summary>The most buttons pressed in a row.</summary>
    private const int MostPresses = 20;

    /// <summary>The decimal point.</summary>
    private const string Point = ".";

    /// <summary>The number that stands for the backspace button.</summary>
    private const int Backspace = 11;

    /// <summary>Checks random button presses give the text a plain list of characters would hold, with one decimal point at most.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Buttons_TypeTheirDigits()
    {
        var pad = new NumberPad();
        using var host = new ControlHost(pad);
        var buttons = new Button[Backspace + 1];
        for (var i = 0; i <= Backspace; i++)
        {
            var name = i switch
            {
                <= LargestDigit => i.ToString(CultureInfo.InvariantCulture),
                Backspace => nameof(Backspace),
                _ => nameof(Decimal),
            };
            buttons[i] = host.Find<Button>($"PART_Button{name}");
        }

        await Assert.That(() => Gen.Int[0, Backspace].Array[0, MostPresses].Sample(
            presses =>
            {
                pad.Clear();
                List<string> expected = [];
                foreach (var press in presses)
                {
                    buttons[press].RaiseEvent(new(Button.ClickEvent));
                    Press(expected, press);
                }

                return pad.Value == string.Concat(expected);
            },
            threads: 1)).ThrowsNothing();
    }

    /// <summary>Checks each digit raises the event, and runs the command only when the command accepts it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Digits_RunTheCommandWhenItAcceptsThem()
    {
        List<string> received = [];
        var raised = 0;
        EventHandler<RoutedEventArgs> count = (_, _) => raised++;
        var pad = new NumberPad();
        pad.NumberPressed += count;
        pad.AppendDigit("1");
        pad.NumberPressedCommand = ReactiveCommand.Create<string>(received.Add);
        pad.AppendDigit("2");
        pad.NumberPressedCommand = new RefusingCommand();
        pad.AppendDigit("3");
        pad.NumberPressed -= count;
        pad.AppendDigit("4");

        await Assert.That(received.SequenceEqual(["2"])).IsTrue();
        await Assert.That(raised).IsEqualTo("123".Length);
        await Assert.That(pad.Value).IsEqualTo("1234");
    }

    /// <summary>Applies a button press to the expected characters.</summary>
    /// <param name="expected">The expected characters.</param>
    /// <param name="press">The button.</param>
    private static void Press(List<string> expected, int press)
    {
        if (press == Backspace)
        {
            expected.RemoveRange(Math.Max(0, expected.Count - 1), Math.Min(1, expected.Count));
        }
        else if (press <= LargestDigit)
        {
            expected.Add(press.ToString(CultureInfo.InvariantCulture));
        }
        else if (!expected.Contains(Point))
        {
            expected.Add(Point);
        }
    }

    /// <summary>A command that accepts nothing.</summary>
    private sealed class RefusingCommand : System.Windows.Input.ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => false;

        /// <inheritdoc/>
        public void Execute(object? parameter) => throw new InvalidOperationException("The command does not accept this.");
    }
}
