// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the native window and visual lifecycle of <see cref="FluentWindow"/>.</summary>
public sealed class FluentWindowTests
{
    /// <summary>A new window uses its fluent dimensions and hides the native title bar.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Construction_SetsFluentDimensionsAndHidesTitleBar()
    {
        const double Tolerance = 1D;
        const double DefaultWidth = 970D;
        const double DefaultHeight = 600D;
        const double MinimumWidth = 518D;
        const double MinimumHeight = 320D;
        var matches = false;
        await WinUiThread.Run(() =>
        {
            var window = new FluentWindow();
            try
            {
                matches = Math.Abs(window.Width - DefaultWidth) <= Tolerance
                    && Math.Abs(window.Height - DefaultHeight) <= Tolerance
                    && Math.Abs(window.MinWidth - MinimumWidth) <= Tolerance
                    && Math.Abs(window.MinHeight - MinimumHeight) <= Tolerance
                    && window.WindowCornerPreference == WindowCornerPreference.Round
                    && window.WindowBackdropType == WindowBackdropType.None
                    && !window.ExtendsContentIntoTitleBar
                    && ((Microsoft.UI.Xaml.Window)window).ExtendsContentIntoTitleBar
                    && window.AppWindow.TitleBar.PreferredHeightOption == TitleBarHeightOption.Collapsed;
            }
            finally
            {
                window.Close();
            }

            return Task.CompletedTask;
        });

        await Assert.That(matches).IsTrue();
    }

    /// <summary>Settings made before activation apply when the chrome loads and can be changed afterward.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Activation_AppliesAndRemovesTheConfiguredBackdrop()
    {
        var loaded = false;
        var configured = false;
        var removed = false;
        await WinUiThread.Run(async () =>
        {
            var window = new FluentWindow
            {
                Content = new Microsoft.UI.Xaml.Controls.Grid(),
                ExtendsContentIntoTitleBar = true,
                WindowCornerPreference = WindowCornerPreference.DoNotRound,
                WindowBackdropType = WindowBackdropType.Mica,
            };
            try
            {
                window.Activate();
                loaded = await TestWindow.WaitUntil(() => window.Chrome.IsLoaded);
                var shouldUseMica = WindowBackdrop.IsSupported(WindowBackdropType.Mica)
                    && ApplicationThemeManager.GetAppTheme() != ApplicationTheme.HighContrast;
                configured = (window.SystemBackdrop is not null) == shouldUseMica
                    && window.WindowCornerPreference == WindowCornerPreference.DoNotRound;

                window.WindowCornerPreference = WindowCornerPreference.RoundSmall;
                window.ExtendsContentIntoTitleBar = false;
                window.Chrome.Background = new SolidColorBrush(Microsoft.UI.Colors.Red);
                window.WindowBackdropType = WindowBackdropType.None;
                removed = window.SystemBackdrop is null
                    && window.Chrome.ReadLocalValue(Control.BackgroundProperty) == DependencyProperty.UnsetValue
                    && window.WindowCornerPreference == WindowCornerPreference.RoundSmall
                    && ((Microsoft.UI.Xaml.Window)window).ExtendsContentIntoTitleBar
                    && window.AppWindow.TitleBar.PreferredHeightOption == TitleBarHeightOption.Collapsed;
            }
            finally
            {
                window.Close();
            }
        });

        await Assert.That(loaded).IsTrue();
        await Assert.That(configured).IsTrue();
        await Assert.That(removed).IsTrue();
    }
}
