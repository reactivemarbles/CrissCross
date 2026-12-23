// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the theme service changes the theme and accent color of the application.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ThemeServiceTests
{
    /// <summary>Checks a new theme is applied once, and a theme that is not known never is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Theme_IsAppliedOnce()
    {
        var application = Application.Current!;
        var before = (application.RequestedThemeVariant, Theme: ApplicationThemeManager.GetAppTheme());
        var service = new ThemeService();
        try
        {
            ApplicationThemeManager.Apply(ApplicationTheme.Light);
            await Assert.That(service.SetTheme(ApplicationTheme.Dark)).IsTrue();
            await Assert.That(service.SetTheme(ApplicationTheme.Dark)).IsFalse();
            await Assert.That(service.SetTheme(ApplicationTheme.Unknown)).IsFalse();
            await Assert.That(service.GetTheme()).IsEqualTo(ApplicationTheme.Dark);
            await Assert.That(service.GetNativeSystemTheme()).IsEqualTo(SystemThemeManager.GetSystemTheme());
            _ = service.SetTheme(service.GetSystemTheme());
            await Assert.That(ApplicationThemeManager.IsAppMatchesSystem()).IsTrue();
        }
        finally
        {
            ApplicationThemeManager.Apply(before.Theme);
            application.RequestedThemeVariant = before.RequestedThemeVariant;
        }
    }

    /// <summary>Checks an accent color can be a color or a brush.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Accent_IsAColorOrABrush()
    {
        var before = ApplicationThemeManager.AccentColor;
        var service = new ThemeService();
        try
        {
            await Assert.That(service.SetAccent(Colors.Lime)).IsTrue();
            await Assert.That(ApplicationThemeManager.AccentColor).IsEqualTo(Colors.Lime);
            await Assert.That(service.SetAccent(new SolidColorBrush(Colors.Red))).IsTrue();
            await Assert.That(ApplicationThemeManager.AccentColor).IsEqualTo(Colors.Red);
            await Assert.That(() => service.SetAccent(null!)).Throws<ArgumentNullException>();
        }
        finally
        {
            ApplicationThemeManager.SetAccentColor(before);
        }
    }
}
