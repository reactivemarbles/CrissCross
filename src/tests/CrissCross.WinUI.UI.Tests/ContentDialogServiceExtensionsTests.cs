// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the dialogs that <see cref="ContentDialogServiceExtensions"/> creates.</summary>
public sealed class ContentDialogServiceExtensionsTests
{
    /// <summary>The values of the dialog.</summary>
    private static readonly SimpleContentDialogCreateOptions _options = new("Title", "Text", "Close") { PrimaryButtonText = "Save", SecondaryButtonText = "Discard" };

    /// <summary>A simple dialog has all values of its options, and the answer is passed on.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowSimpleDialogAsync_CopiesTheOptions()
    {
        var service = new TestContentDialogService();
        var result = ContentDialogResult.None;
        SimpleContentDialogCreateOptions? shown = null;
        await WinUiThread.Run(async () =>
        {
            result = await service.ShowSimpleDialogAsync(_options);
            shown = Describe(service.Shown!);
        });

        await Assert.That(result).IsEqualTo(ContentDialogResult.Primary);
        await Assert.That(shown).IsEqualTo(_options);
    }

    /// <summary>An alert has only a close button.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowAlertAsync_HasOnlyACloseButton()
    {
        var service = new TestContentDialogService();
        SimpleContentDialogCreateOptions? shown = null;
        await WinUiThread.Run(async () =>
        {
            _ = await service.ShowAlertAsync("Title", "Text", "Close");
            shown = Describe(service.Shown!);
        });

        await Assert.That(shown).IsEqualTo(_options with { PrimaryButtonText = string.Empty, SecondaryButtonText = string.Empty });
    }

    /// <summary>A missing service or missing options are refused.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Show_WithoutAServiceOrOptions_Throws()
    {
        const IContentDialogService missing = null!;

        await Assert.That(static () => missing.ShowSimpleDialogAsync(_options)).Throws<ArgumentNullException>();
        await Assert.That(static () => missing.ShowAlertAsync("Title", "Text", "Close")).Throws<ArgumentNullException>();
        await Assert.That(static () => new TestContentDialogService().ShowSimpleDialogAsync(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Reads the values of a dialog.</summary>
    /// <param name="dialog">The dialog.</param>
    /// <returns>The values.</returns>
    private static SimpleContentDialogCreateOptions Describe(ContentDialog dialog) =>
        new((string)dialog.Title!, dialog.Content, dialog.CloseButtonText) { PrimaryButtonText = dialog.PrimaryButtonText, SecondaryButtonText = dialog.SecondaryButtonText };
}
