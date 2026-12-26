// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using NativePasswordBox = Microsoft.UI.Xaml.Controls.PasswordBox;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="PasswordBox"/>.</summary>
public sealed class PasswordBoxTests
{
    /// <summary>The text is the password when it is revealed, or else one mask character for each of its characters.</summary>
    /// <param name="password">The password.</param>
    /// <param name="isRevealed">Whether the password is shown.</param>
    /// <param name="expected">The expected text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("pass", false, "****")]
    [Arguments("pass", true, "pass")]
    [Arguments("", false, "")]
    [Arguments("", true, "")]
    [Arguments(null, false, "")]
    [Arguments(null, true, "")]
    public async Task GetDisplayText_HidesThePassword(string? password, bool isRevealed, string expected) =>
        await Assert.That(PasswordBox.GetDisplayText(password, '*', isRevealed)).IsEqualTo(expected);

    /// <summary>The input, displayed text, placeholder and reveal command follow password changes in both directions.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Template_SynchronizesInputRevealAndClear()
    {
        const int expectedPasswordChanges = 2;
        const string replacementPassword = "second";
        var result = 0;
        await WinUiThread.Run(async () =>
        {
            var control = new PasswordBox { Password = "first", PasswordChar = '#' };
            var changes = 0;
            control.PasswordChanged += (_, _) => changes++;
            await TestWindow.Show(control, async () =>
            {
                var input = TestWindow.Find<NativePasswordBox>(control, "PART_Input")!;
                await Assert.That(input).IsNotNull();
                await Assert.That(input.Password).IsEqualTo("first");
                await Assert.That(input.PasswordChar).IsEqualTo("#");
                await Assert.That(control.Text).IsEqualTo("#####");
                await Assert.That(control.CurrentPlaceholderEnabled).IsFalse();

                input.Password = replacementPassword;
                await Assert.That(await TestWindow.WaitUntil(() => control.Password == replacementPassword)).IsTrue();
                await Assert.That(control.Password).IsEqualTo(replacementPassword);
                await Assert.That(control.Text).IsEqualTo("######");
                await Assert.That(changes).IsEqualTo(1);

                ((ICommand)control.TemplateButtonCommand).Execute("reveal");
                await Assert.That(control.IsPasswordRevealed).IsTrue();
                await Assert.That(control.Text).IsEqualTo(replacementPassword);
                await Assert.That(input.PasswordRevealMode).IsEqualTo(Microsoft.UI.Xaml.Controls.PasswordRevealMode.Visible);

                ((ICommand)control.TemplateButtonCommand).Execute("reveal");
                await Assert.That(control.IsPasswordRevealed).IsFalse();
                await Assert.That(control.Text).IsEqualTo("######");
                ((ICommand)control.TemplateButtonCommand).Execute("clear");
                await Assert.That(control.Password).IsEqualTo(string.Empty);
                await Assert.That(input.Password).IsEqualTo(string.Empty);
                await Assert.That(control.CurrentPlaceholderEnabled).IsTrue();
                await Assert.That(changes).IsEqualTo(expectedPasswordChanges);
                control.PlaceholderEnabled = false;
                await Assert.That(control.CurrentPlaceholderEnabled).IsFalse();
            });
            result = changes;
        });

        await Assert.That(result).IsEqualTo(expectedPasswordChanges);
    }
}
