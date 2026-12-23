// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
#else
using CrissCross.WPF.UI.Appearance;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents a theme preference picker over the platform theme service.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ThemeSwitcher : Control
{
    /// <summary>Property for <see cref="SelectedChoice"/>.</summary>
    public static readonly DependencyProperty SelectedChoiceProperty = DependencyProperty.Register(
        nameof(SelectedChoice),
        typeof(ThemeChoice),
        typeof(ThemeSwitcher),
        new FrameworkPropertyMetadata(
            ThemeChoice.System,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnThemeInputChanged));

    /// <summary>Property for <see cref="SystemChoice"/>.</summary>
    public static readonly DependencyProperty SystemChoiceProperty = DependencyProperty.Register(
        nameof(SystemChoice),
        typeof(ThemeChoice),
        typeof(ThemeSwitcher),
        new(ThemeChoice.Light, OnThemeInputChanged));

    /// <summary>Property for <see cref="SupportsHighContrast"/>.</summary>
    public static readonly DependencyProperty SupportsHighContrastProperty = DependencyProperty.Register(
        nameof(SupportsHighContrast),
        typeof(bool),
        typeof(ThemeSwitcher),
        new(true, OnThemeInputChanged));

    /// <summary>Property for <see cref="CurrentState"/>.</summary>
    public static readonly DependencyProperty CurrentStateProperty = DependencyProperty.Register(
        nameof(CurrentState),
        typeof(ThemePreferenceState),
        typeof(ThemeSwitcher),
        new(null));

    /// <summary>Property for <see cref="ThemeService"/>.</summary>
    public static readonly DependencyProperty ThemeServiceProperty = DependencyProperty.Register(
        nameof(ThemeService),
        typeof(IThemeService),
        typeof(ThemeSwitcher),
        new(null));

    /// <summary>Property for <see cref="ThemeChangedCommand"/>.</summary>
    public static readonly DependencyProperty ThemeChangedCommandProperty = DependencyProperty.Register(
        nameof(ThemeChangedCommand),
        typeof(ICommand),
        typeof(ThemeSwitcher),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="ThemeSwitcher"/> class.</summary>
    public ThemeSwitcher()
    {
        ApplyThemeCommand = new ThemeSwitcherCommand(ApplyChoice);
        CurrentState = CreateState();
    }

    /// <summary>Gets or sets the selected theme preference.</summary>
    public ThemeChoice SelectedChoice
    {
        get => (ThemeChoice)GetValue(SelectedChoiceProperty);
        set => SetValue(SelectedChoiceProperty, value);
    }

    /// <summary>Gets or sets the current concrete system theme.</summary>
    public ThemeChoice SystemChoice
    {
        get => (ThemeChoice)GetValue(SystemChoiceProperty);
        set => SetValue(SystemChoiceProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether high contrast should be offered.</summary>
    public bool SupportsHighContrast
    {
        get => (bool)GetValue(SupportsHighContrastProperty);
        set => SetValue(SupportsHighContrastProperty, value);
    }

    /// <summary>Gets or sets the current resolved theme preference state.</summary>
    public ThemePreferenceState? CurrentState
    {
        get => (ThemePreferenceState?)GetValue(CurrentStateProperty);
        set => SetValue(CurrentStateProperty, value);
    }

    /// <summary>Gets or sets the optional platform theme service used when applying a choice.</summary>
    public IThemeService? ThemeService
    {
        get => (IThemeService?)GetValue(ThemeServiceProperty);
        set => SetValue(ThemeServiceProperty, value);
    }

    /// <summary>Gets or sets a command invoked with the selected theme choice after a theme is applied.</summary>
    public ICommand? ThemeChangedCommand
    {
        get => (ICommand?)GetValue(ThemeChangedCommandProperty);
        set => SetValue(ThemeChangedCommandProperty, value);
    }

    /// <summary>Gets the command that applies a selected theme choice.</summary>
    public ICommand ApplyThemeCommand { get; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Creates a platform-neutral theme preference state from the current control inputs.</summary>
    /// <returns>The resolved preference state.</returns>
    public ThemePreferenceState CreateState() => new(SelectedChoice, SystemChoice, SupportsHighContrast);

    /// <summary>Applies a theme choice and emits the current state.</summary>
    /// <param name="choice">The requested theme choice or name.</param>
    public void ApplyChoice(object? choice)
    {
        var themeService = ThemeService ?? new ThemeService();
        var selectedChoice = ParseChoice(choice);
        SetCurrentValue(SystemChoiceProperty, ToThemeChoice(themeService.GetSystemTheme()));
        SetCurrentValue(SelectedChoiceProperty, selectedChoice);

        var state = CreateState();
        SetCurrentValue(CurrentStateProperty, state);

        ApplyTheme(themeService, selectedChoice, state.EffectiveChoice);

        if (ThemeChangedCommand?.CanExecute(selectedChoice) != true)
        {
            return;
        }

        ThemeChangedCommand.Execute(selectedChoice);
    }

    /// <summary>Reads a theme choice from an enum value or its text form.</summary>
    /// <param name="value">The request to interpret. Text is matched without regard to letter case.</param>
    /// <returns>The parsed choice, or the system choice for unknown text or an unknown number.</returns>
    internal static ThemeChoice ParseChoice(object? value)
    {
        if (value is ThemeChoice choice)
        {
            return choice;
        }

        return Enum.TryParse(
            Convert.ToString(value, CultureInfo.InvariantCulture),
            ignoreCase: true,
            out ThemeChoice parsed) && parsed is >= ThemeChoice.System and <= ThemeChoice.HighContrast
            ? parsed
            : ThemeChoice.System;
    }

    /// <summary>Rebuilds the preference snapshot when any of its inputs changes.</summary>
    /// <param name="dependencyObject">The theme switcher that received the change.</param>
    /// <param name="_">Unused event arguments required by the dependency property callback.</param>
    private static void OnThemeInputChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs _)
    {
        if (dependencyObject is not ThemeSwitcher switcher)
        {
            return;
        }

        switcher.SetCurrentValue(CurrentStateProperty, switcher.CreateState());
    }

    /// <summary>Applies the system theme or the resolved explicit choice through the theme service.</summary>
    /// <param name="themeService">The service that reads the system theme and applies the application theme.</param>
    /// <param name="selectedChoice">The user's choice, including whether to follow the system.</param>
    /// <param name="effectiveChoice">The resolved theme to apply for an explicit choice.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ApplyTheme(
        IThemeService themeService,
        ThemeChoice selectedChoice,
        ThemeChoice effectiveChoice) =>
        themeService.SetTheme(
            selectedChoice == ThemeChoice.System ? themeService.GetSystemTheme() : ToApplicationTheme(effectiveChoice));

    /// <summary>Maps a theme preference to a theme the application can apply.</summary>
    /// <param name="choice">The resolved preference.</param>
    /// <returns>Dark or high contrast for a matching preference. Light otherwise.</returns>
    private static ApplicationTheme ToApplicationTheme(ThemeChoice choice) =>
        choice switch
        {
            ThemeChoice.Dark => ApplicationTheme.Dark,
            ThemeChoice.HighContrast => ApplicationTheme.HighContrast,
            _ => ApplicationTheme.Light,
        };

    /// <summary>Maps a theme from the service to a choice the switcher can display.</summary>
    /// <param name="theme">The application or system theme.</param>
    /// <returns>Dark or high contrast for a matching theme. Light otherwise.</returns>
    private static ThemeChoice ToThemeChoice(ApplicationTheme theme) =>
        theme switch
        {
            ApplicationTheme.Dark => ThemeChoice.Dark,
            ApplicationTheme.HighContrast => ThemeChoice.HighContrast,
            _ => ThemeChoice.Light,
        };

    /// <summary>Passes theme choices from WPF bindings to the switcher.</summary>
    private sealed class ThemeSwitcherCommand : ICommand
    {
        /// <summary>The action that applies a choice from a command argument.</summary>
        private readonly Action<object?> _execute;

        /// <summary>Initializes a new instance of the <see cref="ThemeSwitcherCommand"/> class.</summary>
        /// <param name="execute">The action that receives a theme choice or its text form.</param>
        public ThemeSwitcherCommand(Action<object?> execute) => _execute = execute;

        /// <summary>Occurs after the choice action returns.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Reports that the command can always run.</summary>
        /// <param name="parameter">The WPF command argument. It does not affect availability.</param>
        /// <returns>Always true.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <summary>Passes the choice to the action and then raises the availability event.</summary>
        /// <param name="parameter">The choice or text supplied by the caller.</param>
        public void Execute(object? parameter)
        {
            _execute(parameter);
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
