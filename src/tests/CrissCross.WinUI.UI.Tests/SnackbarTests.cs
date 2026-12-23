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

/// <summary>Checks the colors of a <see cref="Snackbar"/>.</summary>
public sealed class SnackbarTests
{
    /// <summary>An appearance changes the background and both text colors. The secondary one keeps the colors of the style.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <param name="background">The expected key of the background.</param>
    /// <param name="title">The expected key of the title color.</param>
    /// <param name="content">The expected key of the text color.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ControlAppearance.Secondary, null, null, null)]
    [Arguments(ControlAppearance.Transparent, "SnackBarAppearanceTransparentBackground", null, null)]
    [Arguments(
        ControlAppearance.Primary,
        "SystemAccentColorSecondaryBrush",
        "TextOnAccentFillColorPrimaryBrush",
        "TextOnAccentFillColorSecondaryBrush")]
    [Arguments(
        ControlAppearance.Light,
        "SnackBarAppearanceLightBackground",
        "SnackBarAppearanceLightForeground",
        "SnackBarAppearanceLightContentForeground")]
    [Arguments(
        ControlAppearance.Dark,
        "SnackBarAppearanceDarkBackground",
        "SnackBarAppearanceDarkForeground",
        "SnackBarAppearanceDarkContentForeground")]
    [Arguments(
        ControlAppearance.Danger,
        "SnackBarAppearanceDangerBackground",
        "SnackBarAppearanceDarkForeground",
        "SnackBarAppearanceDarkContentForeground")]
    public async Task GetBrushKey_FollowsTheAppearance(ControlAppearance appearance, string? background, string? title, string? content)
    {
        var keys = await WinUiThread.Run(() => (
            Snackbar.GetBrushKey(appearance, Microsoft.UI.Xaml.Controls.Control.BackgroundProperty),
            Snackbar.GetBrushKey(appearance, Microsoft.UI.Xaml.Controls.Control.ForegroundProperty),
            Snackbar.GetBrushKey(appearance, Snackbar.ContentForegroundProperty)));

        await Assert.That(keys).IsEqualTo((background, title, content));
    }
}
