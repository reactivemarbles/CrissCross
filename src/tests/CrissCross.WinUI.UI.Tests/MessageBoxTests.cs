// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the results of a <see cref="MessageBox"/>.</summary>
public sealed class MessageBoxTests
{
    /// <summary>The primary and the secondary button have a result. The close button has none.</summary>
    /// <param name="button">The button.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(Controls.MessageBoxButton.Primary, Controls.MessageBoxResult.Primary)]
    [Arguments(Controls.MessageBoxButton.Secondary, Controls.MessageBoxResult.Secondary)]
    [Arguments(Controls.MessageBoxButton.Close, Controls.MessageBoxResult.None)]
    public async Task GetResult_IdentifiesTheButton(Controls.MessageBoxButton button, Controls.MessageBoxResult expected) =>
        await Assert.That(MessageBox.GetResult(button)).IsEqualTo(expected);
}
