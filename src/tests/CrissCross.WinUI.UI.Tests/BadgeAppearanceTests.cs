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

/// <summary>Checks the colors of <see cref="BadgeAppearance"/>.</summary>
public sealed class BadgeAppearanceTests
{
    /// <summary>Each appearance uses the brushes of the WPF badge.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <param name="background">The expected background, or null for that of the style.</param>
    /// <param name="foreground">The expected text color, or null for that of the style.</param>
    /// <param name="border">The expected border, or null for none.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ControlAppearance.Primary, null, null, null)]
    [Arguments(ControlAppearance.Secondary, "ControlFillColorDefaultBrush", null, "ControlElevationBorderBrush")]
    [Arguments(ControlAppearance.Info, "PaletteLightBlueBrush", null, null)]
    [Arguments(ControlAppearance.Dark, "ControlStrongFillColorDarkBrush", "TextFillColorLightPrimaryBrush", "ControlElevationBorderBrush")]
    [Arguments(ControlAppearance.Light, "ControlStrongFillColorLightBrush", "TextFillColorDarkPrimaryBrush", "ControlElevationBorderBrush")]
    [Arguments(ControlAppearance.Danger, "PaletteRedBrush", null, null)]
    [Arguments(ControlAppearance.Success, "PaletteGreenBrush", null, null)]
    [Arguments(ControlAppearance.Caution, "PaletteOrangeBrush", null, null)]
    [Arguments(ControlAppearance.Transparent, "ButtonAppearanceTransparentBackground", null, "ControlElevationBorderBrush")]
    public async Task Keys_MatchTheAppearance(ControlAppearance appearance, string? background, string? foreground, string? border)
    {
        await Assert.That(BadgeAppearance.GetBackgroundKey(appearance)).IsEqualTo(background);
        await Assert.That(BadgeAppearance.GetForegroundKey(appearance)).IsEqualTo(foreground);
        await Assert.That(BadgeAppearance.GetBorderKey(appearance)).IsEqualTo(border);
    }

    /// <summary>Each property gets its own brush.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetKey_SelectsTheBrushOfTheProperty()
    {
        var keys = await WinUiThread.Run(static () => (
            BadgeAppearance.GetKey(ControlAppearance.Dark, Badge.BackgroundProperty),
            BadgeAppearance.GetKey(ControlAppearance.Dark, Badge.ForegroundProperty),
            BadgeAppearance.GetKey(ControlAppearance.Dark, Badge.BorderBrushProperty)));

        await Assert.That(keys).IsEqualTo(("ControlStrongFillColorDarkBrush", "TextFillColorLightPrimaryBrush", "ControlElevationBorderBrush"));
    }
}
