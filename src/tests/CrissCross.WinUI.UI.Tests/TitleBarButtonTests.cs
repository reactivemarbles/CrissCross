// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the command role and hover appearance of title bar buttons.</summary>
public sealed class TitleBarButtonTests
{
    /// <summary>The low sample color channel.</summary>
    private const byte LowColorChannel = 10;

    /// <summary>The middle sample color channel.</summary>
    private const byte MiddleColorChannel = 20;

    /// <summary>The high sample color channel.</summary>
    private const byte HighColorChannel = 30;

    /// <summary>Each button role becomes the command parameter.</summary>
    /// <param name="buttonType">The requested role.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(TitleBarButtonType.Unknown)]
    [Arguments(TitleBarButtonType.Minimize)]
    [Arguments(TitleBarButtonType.Maximize)]
    [Arguments(TitleBarButtonType.Restore)]
    [Arguments(TitleBarButtonType.Close)]
    [Arguments(TitleBarButtonType.Help)]
    public async Task ButtonType_SetsCommandParameter(TitleBarButtonType buttonType)
    {
        object? commandParameter = null;
        await WinUiThread.Run(async () =>
        {
            var button = new TitleBarButton();
            await TestWindow.Show(button, () =>
            {
                button.ButtonType = buttonType;
                commandParameter = button.CommandParameter;
            });
        });

        await Assert.That(commandParameter).IsEqualTo(buttonType);
    }

    /// <summary>Repeated hover calls keep the original local background and normal foreground.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task RemoveHover_RestoresLocalColors()
    {
        var finalStateMatches = false;
        await WinUiThread.Run(async () =>
        {
            var normal = new SolidColorBrush(Color.FromArgb(byte.MaxValue, LowColorChannel, MiddleColorChannel, HighColorChannel));
            var hover = new SolidColorBrush(Color.FromArgb(byte.MaxValue, HighColorChannel, MiddleColorChannel, LowColorChannel));
            var button = new TitleBarButton { Background = normal, ButtonsForeground = normal, MouseOverBackground = hover, MouseOverButtonsForeground = hover };

            button.RemoveHover();
            button.Hover();
            button.Hover();
            await Assert.That(button.IsHovered).IsTrue();
            await Assert.That(button.Background).IsSameReferenceAs(hover);
            await Assert.That(button.RenderButtonsForeground).IsSameReferenceAs(hover);
            button.RemoveHover();
            button.RemoveHover();
            await Assert.That(button.IsHovered).IsFalse();
            await Assert.That(button.Background).IsSameReferenceAs(normal);
            finalStateMatches = ReferenceEquals(button.RenderButtonsForeground, normal);
        });

        await Assert.That(finalStateMatches).IsTrue();
    }

    /// <summary>Without a hover foreground the button keeps its normal foreground and restores its style background.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task RemoveHover_WithoutLocalBackground_ClearsTheHoverValue()
    {
        var finalStateMatches = false;
        await WinUiThread.Run(async () =>
        {
            var normal = new SolidColorBrush(Color.FromArgb(byte.MaxValue, LowColorChannel, MiddleColorChannel, HighColorChannel));
            var button = new TitleBarButton { ButtonsForeground = normal };
            button.Hover();
            await Assert.That(button.RenderButtonsForeground).IsSameReferenceAs(normal);
            button.RemoveHover();
            finalStateMatches = ReferenceEquals(button.ReadLocalValue(Microsoft.UI.Xaml.Controls.Control.BackgroundProperty), DependencyProperty.UnsetValue);
        });

        await Assert.That(finalStateMatches).IsTrue();
    }
}
