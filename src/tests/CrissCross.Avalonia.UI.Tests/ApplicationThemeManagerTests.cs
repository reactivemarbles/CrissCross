// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks themes reach the running application and match the system theme.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ApplicationThemeManagerTests
{
    /// <summary>Checks an applied theme changes the application, the answers about it, and tells listeners.</summary>
    /// <param name="theme">The theme to apply.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ApplicationTheme.Dark)]
    [Arguments(ApplicationTheme.Light)]
    [Arguments(ApplicationTheme.HighContrast)]
    public async Task AppliedTheme_ReachesTheApplication(ApplicationTheme theme)
    {
        const int expectedChanges = 2;
        var application = Application.Current!;
        var before = (application.RequestedThemeVariant, Accent: ApplicationThemeManager.AccentColor, Theme: ApplicationThemeManager.GetAppTheme());
        List<ThemeChangedEventArgs> changes = [];
        EventHandler<ThemeChangedEventArgs> record = (_, e) => changes.Add(e);
        ApplicationThemeManager.Changed += record;
        try
        {
            ApplicationThemeManager.Apply(theme, Colors.Red);
            ApplicationThemeManager.Apply(ApplicationTheme.Unknown);
            ApplicationThemeManager.SetAccentColor(Colors.Lime);

            await Assert.That(ApplicationThemeManager.GetAppTheme()).IsEqualTo(theme);
            await Assert.That(ApplicationThemeManager.IsDark()).IsEqualTo(theme == ApplicationTheme.Dark);
            await Assert.That(ApplicationThemeManager.IsLight()).IsEqualTo(theme == ApplicationTheme.Light);
            await Assert.That(ApplicationThemeManager.IsHighContrast).IsEqualTo(theme == ApplicationTheme.HighContrast);
            await Assert.That(application.ActualThemeVariant).IsEqualTo(ApplicationThemeManager.GetVariant(theme));
            await Assert.That(ApplicationThemeManager.GetTheme(application.ActualThemeVariant)).IsEqualTo(theme);
            await Assert.That(changes.Count).IsEqualTo(expectedChanges);
            await Assert.That(ApplicationThemeManager.AccentColor).IsEqualTo(Colors.Lime);
        }
        finally
        {
            ApplicationThemeManager.Changed -= record;
            ApplicationThemeManager.Apply(before.Theme, before.Accent);
            application.RequestedThemeVariant = before.RequestedThemeVariant;
        }
    }

    /// <summary>Checks the application matches the system after the system theme is applied, and not after another one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SystemTheme_MatchesOnceApplied()
    {
        var application = Application.Current!;
        var before = (application.RequestedThemeVariant, Theme: ApplicationThemeManager.GetAppTheme());
        try
        {
            ApplicationThemeManager.ApplySystemTheme();
            await Assert.That(ApplicationThemeManager.IsAppMatchesSystem()).IsTrue();

            ApplicationThemeManager.Apply(ApplicationThemeManager.IsDark() ? ApplicationTheme.Light : ApplicationTheme.Dark);
            await Assert.That(ApplicationThemeManager.IsAppMatchesSystem()).IsFalse();
        }
        finally
        {
            ApplicationThemeManager.Apply(before.Theme);
            application.RequestedThemeVariant = before.RequestedThemeVariant;
        }
    }

    /// <summary>Checks each system theme maps to its application theme.</summary>
    /// <param name="system">The system theme.</param>
    /// <param name="expected">The application theme.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(SystemTheme.Dark, ApplicationTheme.Dark)]
    [Arguments(SystemTheme.CapturedMotion, ApplicationTheme.Dark)]
    [Arguments(SystemTheme.Glow, ApplicationTheme.Dark)]
    [Arguments(SystemTheme.HC1, ApplicationTheme.HighContrast)]
    [Arguments(SystemTheme.HC2, ApplicationTheme.HighContrast)]
    [Arguments(SystemTheme.HCBlack, ApplicationTheme.HighContrast)]
    [Arguments(SystemTheme.HCWhite, ApplicationTheme.HighContrast)]
    [Arguments(SystemTheme.Light, ApplicationTheme.Light)]
    [Arguments(SystemTheme.Flow, ApplicationTheme.Light)]
    [Arguments(SystemTheme.Sunrise, ApplicationTheme.Light)]
    [Arguments(SystemTheme.Custom, ApplicationTheme.Light)]
    [Arguments(SystemTheme.Unknown, ApplicationTheme.Light)]
    public async Task SystemThemes_MapToApplicationThemes(SystemTheme system, ApplicationTheme expected) =>
        await Assert.That(ApplicationThemeManager.GetTheme(system)).IsEqualTo(expected);

    /// <summary>Checks an unknown theme uses Avalonia's default, and no application counts as light.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnknownTheme_UsesTheDefault()
    {
        await Assert.That(ApplicationThemeManager.GetVariant(ApplicationTheme.Unknown)).IsEqualTo(ThemeVariant.Default);
        await Assert.That(ApplicationThemeManager.GetTheme(variant: null)).IsEqualTo(ApplicationTheme.Light);
    }
}
