// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using PasswordBox = CrissCross.Reactive.Avalonia.UI.Controls.PasswordBox;
#else
using PasswordBox = CrissCross.Avalonia.UI.Controls.PasswordBox;
#endif
using PlainTextBox = Avalonia.Controls.TextBox;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks a password box edits its hidden password the way a plain text box edits its text.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class PasswordBoxPropertyTests
{
    /// <summary>The number of random typing sessions.</summary>
    private const int SessionCount = 100;

    /// <summary>The most keys pressed in one session.</summary>
    private const int MaximumKeys = 25;

    /// <summary>The number of changes made by setting and then clearing a password.</summary>
    private const int TwoChanges = 2;

    /// <summary>The character that hides the password.</summary>
    private const char Mask = '*';

    /// <summary>Makes one key press: some text, or an editing key with or without Shift.</summary>
    private static readonly Gen<KeyStroke> Stroke = Gen.Frequency(
        (3, Gen.String[Gen.Char["abc1"], 1, 3].Select(static text => new KeyStroke(text, Key.None, KeyModifiers.None))),
        (2, Gen.OneOf(Key.Back, Key.Delete).Select(static key => new KeyStroke(string.Empty, key, KeyModifiers.None))),
        (3, Gen.Select(
            Gen.OneOf(Key.Left, Key.Right, Key.Home, Key.End),
            Gen.OneOf(KeyModifiers.None, KeyModifiers.Shift),
            static (key, modifiers) => new KeyStroke(string.Empty, key, modifiers))));

    /// <summary>Makes a key press that may also undo or redo.</summary>
    private static readonly Gen<KeyStroke> StrokeOrUndo = Gen.Frequency(
        (3, Stroke),
        (1, Gen.OneOf(Key.Z, Key.Y).Select(static key => new KeyStroke(string.Empty, key, KeyModifiers.Control))));

    /// <summary>Checks random typing, deleting and selecting gives the password a plain text box would hold.</summary>
    /// <param name="revealed">Whether the password is shown while typing.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Typing_EditsThePasswordLikePlainText(bool revealed) =>
        await Assert.That(() => Stroke.Array[1, MaximumKeys].Sample(
            strokes =>
            {
                var password = new PasswordBox { PasswordChar = Mask, RevealPassword = revealed };
                var plain = new PlainTextBox();
                foreach (var box in new[] { password, plain })
                {
                    Type(box, strokes);
                }

                var expected = plain.Text ?? string.Empty;
                return password.Password == expected && (password.Text ?? string.Empty) == expected && password.CaretIndex == plain.CaretIndex;
            },
            iter: SessionCount,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks undo and redo bring back real characters, never the mask. Avalonia groups undo steps by time, so the steps themselves are not compared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Undo_RestoresThePasswordNotTheMask() =>
        await Assert.That(static () => StrokeOrUndo.Array[1, MaximumKeys].Sample(
            static strokes =>
            {
                var box = new PasswordBox { PasswordChar = Mask };
                Type(box, strokes);
                return box.Password == (box.Text ?? string.Empty) && !box.Password.Contains(Mask);
            },
            iter: SessionCount,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the password is drawn as dots until it is revealed, and the text and event follow it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RevealButton_ShowsAndHidesThePassword()
    {
        const string secret = "secret";
        const char dot = '\u25CF';
        var changes = 0;
        EventHandler<RoutedEventArgs> count = (_, _) => changes++;
        var box = new PasswordBox { PlaceholderText = "Enter password" };
        box.PasswordChanged += count;
        var window = new Window { Content = box };
        try
        {
            window.Show();
            var presenter = Find<TextPresenter>(box, "PART_TextPresenter");
            var placeholder = Find<TextBlock>(box, "PART_Watermark");
            await Assert.That(placeholder.Text).IsEqualTo("Enter password");
            await Assert.That(placeholder.IsVisible).IsTrue();

            box.Password = secret;

            await Assert.That(box.Text).IsEqualTo(secret);
            await Assert.That(changes).IsEqualTo(1);
            await Assert.That(placeholder.IsVisible).IsFalse();
            await Assert.That(presenter.PasswordChar).IsEqualTo(dot);
            await Assert.That(presenter.RevealPassword).IsFalse();

            box.TemplateButtonCommand!.Execute("reveal");
            await Assert.That(presenter.RevealPassword).IsTrue();
            await Assert.That(box.IsPasswordRevealed).IsTrue();
            await Assert.That(box.CaretIndex).IsEqualTo(secret.Length);

            box.TemplateButtonCommand.Execute("reveal");
            await Assert.That(presenter.RevealPassword).IsFalse();
            await Assert.That(box.IsPasswordRevealed).IsFalse();

            box.TemplateButtonCommand.Execute(null);
            await Assert.That(box.Password).IsEmpty();

            box.PasswordChanged -= count;
            box.Text = null;
            box.Password = secret;
            box.Text = null;
            await Assert.That(box.Password).IsEmpty();
            await Assert.That(changes).IsEqualTo(TwoChanges);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Finds a named part of a control's template.</summary>
    /// <typeparam name="T">The part's type.</typeparam>
    /// <param name="control">The control.</param>
    /// <param name="name">The part's name.</param>
    /// <returns>The part.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the template has no such part.</exception>
    private static T Find<T>(Control control, string name)
        where T : Control
    {
        foreach (var visual in control.GetVisualDescendants())
        {
            if (visual is T part && part.Name == name)
            {
                return part;
            }
        }

        throw new InvalidOperationException($"The template has no {name}.");
    }

    /// <summary>Presses keys in a text box inside a window.</summary>
    /// <param name="box">The text box.</param>
    /// <param name="strokes">The keys to press.</param>
    private static void Type(PlainTextBox box, KeyStroke[] strokes)
    {
        var window = new Window { Content = box };
        try
        {
            window.Show();
            _ = box.Focus();
            foreach (var stroke in strokes)
            {
                if (stroke.Text.Length > 0)
                {
                    window.KeyTextInput(stroke.Text);
                    continue;
                }

                window.KeyPress(stroke.Key, ToRaw(stroke.Modifiers), PhysicalKey.None, null);
                window.KeyRelease(stroke.Key, ToRaw(stroke.Modifiers), PhysicalKey.None, null);
            }
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Converts modifier keys to the form the test window takes.</summary>
    /// <param name="modifiers">The modifier keys.</param>
    /// <returns>The converted keys.</returns>
    private static RawInputModifiers ToRaw(KeyModifiers modifiers) => modifiers switch
    {
        KeyModifiers.Shift => RawInputModifiers.Shift,
        KeyModifiers.Control => RawInputModifiers.Control,
        _ => RawInputModifiers.None,
    };

    /// <summary>Describes one key press.</summary>
    /// <param name="Text">The text typed, or empty for an editing key.</param>
    /// <param name="Key">The editing key.</param>
    /// <param name="Modifiers">The modifier keys held down.</param>
    private sealed record KeyStroke(string Text, Key Key, KeyModifiers Modifiers);
}
