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

/// <summary>Checks the results of a <see cref="ContentDialog"/>.</summary>
public sealed class ContentDialogTests
{
    /// <summary>The primary and the secondary button have a result. The close button has none.</summary>
    /// <param name="button">The button.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ContentDialogButton.Primary, ContentDialogResult.Primary)]
    [Arguments(ContentDialogButton.Secondary, ContentDialogResult.Secondary)]
    [Arguments(ContentDialogButton.Close, ContentDialogResult.None)]
    [Arguments(ContentDialogButton.None, ContentDialogResult.None)]
    public async Task GetResult_IdentifiesTheButton(ContentDialogButton button, ContentDialogResult expected) =>
        await Assert.That(ContentDialog.GetResult(button)).IsEqualTo(expected);
}
