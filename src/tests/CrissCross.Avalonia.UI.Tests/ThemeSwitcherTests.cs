// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
#endif
using ReactiveUI;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the theme switcher passes the chosen theme to its service and reports the choice.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ThemeSwitcherTests
{
    /// <summary>Checks a choice, given as a value or as text, reaches the service and the command.</summary>
    /// <param name="choice">The choice.</param>
    /// <param name="system">The system theme.</param>
    /// <param name="selected">The choice the control should report.</param>
    /// <param name="applied">The theme the service should receive.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ThemeChoice.Dark, ApplicationTheme.Light, ThemeChoice.Dark, ApplicationTheme.Dark)]
    [Arguments("dark", ApplicationTheme.Light, ThemeChoice.Dark, ApplicationTheme.Dark)]
    [Arguments("Light", ApplicationTheme.Dark, ThemeChoice.Light, ApplicationTheme.Light)]
    [Arguments(ThemeChoice.HighContrast, ApplicationTheme.Light, ThemeChoice.HighContrast, ApplicationTheme.HighContrast)]
    [Arguments(ThemeChoice.System, ApplicationTheme.HighContrast, ThemeChoice.System, ApplicationTheme.HighContrast)]
    [Arguments("not a theme", ApplicationTheme.Dark, ThemeChoice.System, ApplicationTheme.Dark)]
    [Arguments(null, ApplicationTheme.Light, ThemeChoice.System, ApplicationTheme.Light)]
    public async Task Choice_ReachesTheServiceAndTheCommand(object? choice, ApplicationTheme system, ThemeChoice selected, ApplicationTheme applied)
    {
        List<ThemeChoice> reported = [];
        var service = new RecordingThemeService(system);
        var switcher = new ThemeSwitcher { ThemeService = service, ThemeChangedCommand = ReactiveCommand.Create<ThemeChoice>(reported.Add) };

        switcher.ApplyThemeCommand.Execute(choice);

        await Assert.That(switcher.SelectedChoice).IsEqualTo(selected);
        await Assert.That(switcher.CurrentState!.SelectedChoice).IsEqualTo(selected);
        await Assert.That(service.Applied.SequenceEqual([applied])).IsTrue();
        await Assert.That(reported.SequenceEqual([selected])).IsTrue();
    }

    /// <summary>Checks high contrast falls back to the system theme when it is not supported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnsupportedHighContrast_UsesTheSystemTheme()
    {
        var service = new RecordingThemeService(ApplicationTheme.Dark);
        var switcher = new ThemeSwitcher { ThemeService = service, SupportsHighContrast = false };

        switcher.ApplyChoice(ThemeChoice.HighContrast);

        await Assert.That(service.Applied.SequenceEqual([ApplicationTheme.Dark])).IsTrue();
        await Assert.That(switcher.CurrentState!.SupportsHighContrast).IsFalse();
    }

    /// <summary>Records the themes it is given instead of applying them.</summary>
    /// <param name="systemTheme">The system theme to report.</param>
    private sealed class RecordingThemeService(ApplicationTheme systemTheme) : IThemeService
    {
        /// <summary>Gets the themes it was given.</summary>
        internal List<ApplicationTheme> Applied { get; } = [];

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ApplicationTheme GetTheme() => systemTheme;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ApplicationTheme GetSystemTheme() => systemTheme;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SystemTheme GetNativeSystemTheme() => SystemTheme.Unknown;

        /// <inheritdoc/>
        public bool SetTheme(ApplicationTheme applicationTheme)
        {
            Applied.Add(applicationTheme);
            return true;
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SetSystemAccent() => false;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SetAccent(Color accentColor) => false;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SetAccent(SolidColorBrush accentSolidBrush) => false;
    }
}
