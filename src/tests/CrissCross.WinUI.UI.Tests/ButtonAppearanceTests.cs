// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the brush names of <see cref="ButtonAppearance"/>.</summary>
public sealed class ButtonAppearanceTests
{
    /// <summary>An appearance names the brushes that it changes and leaves the others to the style.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <param name="property">The name of the property.</param>
    /// <param name="expected">The expected key.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ControlAppearance.Primary, "Background", "AccentButtonBackground")]
    [Arguments(ControlAppearance.Primary, "MouseOverBackground", "AccentButtonBackgroundPointerOver")]
    [Arguments(ControlAppearance.Primary, "PressedBackground", "AccentButtonBackgroundPressed")]
    [Arguments(ControlAppearance.Primary, "Foreground", "AccentButtonForeground")]
    [Arguments(ControlAppearance.Primary, "PressedForeground", "AccentButtonForegroundPointerOver")]
    [Arguments(ControlAppearance.Primary, "BorderBrush", "AccentControlElevationBorderBrush")]
    [Arguments(ControlAppearance.Primary, "PressedBorderBrush", "AccentButtonBorderBrushPressed")]
    [Arguments(ControlAppearance.Primary, "Padding", null)]
    [Arguments(ControlAppearance.Secondary, "Background", null)]
    [Arguments(ControlAppearance.Transparent, "Background", "ButtonAppearanceTransparentBackground")]
    [Arguments(ControlAppearance.Transparent, "PressedBackground", null)]
    [Arguments(ControlAppearance.Dark, "PressedForeground", "ButtonAppearanceDarkPressedForeground")]
    [Arguments(ControlAppearance.Light, "MouseOverBackground", "ButtonAppearanceLightMouseOverBackground")]
    [Arguments(ControlAppearance.Light, "BorderBrush", null)]
    [Arguments(ControlAppearance.Dark, "PressedBorderBrush", null)]
    [Arguments(ControlAppearance.Info, "Foreground", "ButtonAppearanceDarkForeground")]
    [Arguments(ControlAppearance.Info, "PressedForeground", null)]
    [Arguments(ControlAppearance.Danger, "PressedBackground", "ButtonAppearanceDangerPressedBackground")]
    [Arguments(ControlAppearance.Success, "Foreground", null)]
    [Arguments(ControlAppearance.Caution, "Background", "ButtonAppearanceCautionBackground")]
    public async Task GetKey_NamesTheChangedBrushes(ControlAppearance appearance, string property, string? expected)
    {
        var key = await WinUiThread.Run(() => ButtonAppearance.GetKey(appearance, GetProperty(property)));

        await Assert.That(key).IsEqualTo(expected);
    }

    /// <summary>Finds a property of the button.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The property.</returns>
    private static DependencyProperty GetProperty(string name) =>
        name switch
        {
            "Background" => Microsoft.UI.Xaml.Controls.Control.BackgroundProperty,
            "MouseOverBackground" => Button.MouseOverBackgroundProperty,
            "PressedBackground" => Button.PressedBackgroundProperty,
            "Foreground" => Microsoft.UI.Xaml.Controls.Control.ForegroundProperty,
            "PressedForeground" => Button.PressedForegroundProperty,
            "BorderBrush" => Microsoft.UI.Xaml.Controls.Control.BorderBrushProperty,
            "PressedBorderBrush" => Button.PressedBorderBrushProperty,
            _ => Microsoft.UI.Xaml.Controls.Control.PaddingProperty,
        };
}
