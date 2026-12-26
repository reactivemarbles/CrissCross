// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ContentDialogButton = Microsoft.UI.Xaml.Controls.ContentDialogButton;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the buttons of a <see cref="MessageBoxChrome"/>.</summary>
public sealed class MessageBoxChromeTests
{
    /// <summary>Each button of the template belongs to a button of the message box.</summary>
    /// <param name="button">The button of the template.</param>
    /// <param name="expected">The expected button.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ContentDialogButton.Primary, Controls.MessageBoxButton.Primary)]
    [Arguments(ContentDialogButton.Secondary, Controls.MessageBoxButton.Secondary)]
    [Arguments(ContentDialogButton.Close, Controls.MessageBoxButton.Close)]
    public async Task GetButton_KeepsTheRole(ContentDialogButton button, Controls.MessageBoxButton expected) =>
        await Assert.That(MessageBoxChrome.GetButton(button)).IsEqualTo(expected);
}
