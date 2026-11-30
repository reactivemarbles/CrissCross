// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a theme preference picker over the platform theme service.</summary>
[System.Diagnostics.DebuggerDisplay("ThemeSwitcher: {SelectedChoice}")]
public class ThemeSwitcher : TemplatedControl
{
    /// <summary>Identifies the <see cref="SelectedChoice"/> styled property. The default is <see cref="ThemeChoice.System"/> and it binds two ways.</summary>
    public static readonly StyledProperty<ThemeChoice> SelectedChoiceProperty = AvaloniaProperty.Register<
        ThemeSwitcher,
        ThemeChoice
    >(nameof(SelectedChoice), ThemeChoice.System, defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the <see cref="SystemChoice"/> styled property. The default is <see cref="ThemeChoice.Light"/>.</summary>
    public static readonly StyledProperty<ThemeChoice> SystemChoiceProperty = AvaloniaProperty.Register<
        ThemeSwitcher,
        ThemeChoice
    >(nameof(SystemChoice), ThemeChoice.Light);

    /// <summary>Identifies the <see cref="SupportsHighContrast"/> styled property. The default is <see langword="true"/>.</summary>
    public static readonly StyledProperty<bool> SupportsHighContrastProperty = AvaloniaProperty.Register<
        ThemeSwitcher,
        bool
    >(nameof(SupportsHighContrast), true);

    /// <summary>Identifies the <see cref="CurrentState"/> styled property.</summary>
    public static readonly StyledProperty<ThemePreferenceState?> CurrentStateProperty = AvaloniaProperty.Register<
        ThemeSwitcher,
        ThemePreferenceState?
    >(nameof(CurrentState));

    /// <summary>Identifies the <see cref="ThemeService"/> styled property.</summary>
    public static readonly StyledProperty<IThemeService?> ThemeServiceProperty = AvaloniaProperty.Register<
        ThemeSwitcher,
        IThemeService?
    >(nameof(ThemeService));

    /// <summary>Identifies the <see cref="ThemeChangedCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> ThemeChangedCommandProperty = AvaloniaProperty.Register<
        ThemeSwitcher,
        ICommand?
    >(nameof(ThemeChangedCommand));

    /// <summary>Initializes a new instance of the <see cref="ThemeSwitcher"/> class.</summary>
    public ThemeSwitcher()
    {
        ApplyThemeCommand = new ThemeSwitcherCommand(ApplyChoice);
        CurrentState = CreateState();
    }

    /// <summary>Gets or sets the selected theme preference. Setting it updates <see cref="CurrentState"/> but does not apply the theme.</summary>
    public ThemeChoice SelectedChoice
    {
        get => GetValue(SelectedChoiceProperty);
        set => SetValue(SelectedChoiceProperty, value);
    }

    /// <summary>
    /// Gets or sets the current concrete system theme. A concrete theme is a real theme, not the "follow the system" choice.
    /// <see cref="ApplyChoice"/> reads it again from the theme service.
    /// </summary>
    public ThemeChoice SystemChoice
    {
        get => GetValue(SystemChoiceProperty);
        set => SetValue(SystemChoiceProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether high contrast should be offered.</summary>
    public bool SupportsHighContrast
    {
        get => GetValue(SupportsHighContrastProperty);
        set => SetValue(SupportsHighContrastProperty, value);
    }

    /// <summary>Gets or sets the current resolved theme preference state.</summary>
    public ThemePreferenceState? CurrentState
    {
        get => GetValue(CurrentStateProperty);
        set => SetValue(CurrentStateProperty, value);
    }

    /// <summary>Gets or sets the optional platform theme service used when applying a choice. When it is <see langword="null"/>, a new default service is used.</summary>
    public IThemeService? ThemeService
    {
        get => GetValue(ThemeServiceProperty);
        set => SetValue(ThemeServiceProperty, value);
    }

    /// <summary>Gets or sets a command invoked with the selected theme choice after a theme is applied.</summary>
    public ICommand? ThemeChangedCommand
    {
        get => GetValue(ThemeChangedCommandProperty);
        set => SetValue(ThemeChangedCommandProperty, value);
    }

    /// <summary>Gets the command that applies a selected theme choice.</summary>
    public ICommand ApplyThemeCommand { get; }

    /// <summary>Creates a platform-neutral theme preference state from the current control inputs.</summary>
    /// <returns>The resolved preference state.</returns>
    public ThemePreferenceState CreateState() => new(SelectedChoice, SystemChoice, SupportsHighContrast);

    /// <summary>Applies a theme choice and emits the selected choice.</summary>
    /// <param name="choice">
    /// The requested theme choice or name. Names ignore letter case. A <see langword="null"/> or unrecognised name selects <see cref="ThemeChoice.System"/>.
    /// </param>
    public void ApplyChoice(object? choice)
    {
        var themeService = ThemeService ?? new ThemeService();
        var selectedChoice = ParseChoice(choice);
        SystemChoice = ToThemeChoice(themeService.GetSystemTheme());
        SelectedChoice = selectedChoice;

        var state = CreateState();
        CurrentState = state;

        ApplyTheme(themeService, state.EffectiveChoice);

        if (ThemeChangedCommand?.CanExecute(selectedChoice) != true)
        {
            return;
        }

        ThemeChangedCommand.Execute(selectedChoice);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentNullException.ThrowIfNull(change);

        base.OnPropertyChanged(change);

        if (
            change.Property != SelectedChoiceProperty
            && change.Property != SystemChoiceProperty
            && change.Property != SupportsHighContrastProperty)
        {
            return;
        }

        CurrentState = CreateState();
    }

    /// <summary>Converts a command value to a theme choice.</summary>
    /// <param name="value">A theme choice or its name.</param>
    /// <returns>The matching choice, or <see cref="ThemeChoice.System"/> when the value cannot be read.</returns>
    private static ThemeChoice ParseChoice(object? value)
    {
        if (value is ThemeChoice choice)
        {
            return choice;
        }

        return Enum.TryParse(
            Convert.ToString(value, CultureInfo.InvariantCulture),
            ignoreCase: true,
            out ThemeChoice parsed)
            ? parsed
            : ThemeChoice.System;
    }

    /// <summary>Asks the theme service to apply a theme.</summary>
    /// <param name="themeService">The theme service. Nothing happens when it is <see langword="null"/>.</param>
    /// <param name="effectiveChoice">The theme to apply.</param>
    private static void ApplyTheme(IThemeService? themeService, ThemeChoice effectiveChoice)
    {
        if (themeService is null)
        {
            return;
        }

        _ = themeService.SetTheme(ToApplicationTheme(effectiveChoice));
    }

    /// <summary>Converts a theme choice to an application theme.</summary>
    /// <param name="choice">The theme choice.</param>
    /// <returns>The dark or high contrast theme when chosen; otherwise, the light theme.</returns>
    private static ApplicationTheme ToApplicationTheme(ThemeChoice choice) =>
        choice switch
        {
            ThemeChoice.Dark => ApplicationTheme.Dark,
            ThemeChoice.HighContrast => ApplicationTheme.HighContrast,
            _ => ApplicationTheme.Light,
        };

    /// <summary>Converts an application theme to a theme choice.</summary>
    /// <param name="theme">The application theme.</param>
    /// <returns>The dark or high contrast choice when it matches; otherwise, the light choice.</returns>
    private static ThemeChoice ToThemeChoice(ApplicationTheme theme) =>
        theme switch
        {
            ApplicationTheme.Dark => ThemeChoice.Dark,
            ApplicationTheme.HighContrast => ThemeChoice.HighContrast,
            _ => ThemeChoice.Light,
        };

    /// <summary>A command that applies the theme choice passed as its parameter.</summary>
    private sealed class ThemeSwitcherCommand : ICommand
    {
        /// <summary>The action that applies a theme choice.</summary>
        private readonly Action<object?> _execute;

        /// <summary>Initializes a new instance of the <see cref="ThemeSwitcherCommand"/> class.</summary>
        /// <param name="execute">The action that applies a theme choice.</param>
        public ThemeSwitcherCommand(Action<object?> execute) => _execute = execute;

        /// <summary>Occurs after the command runs.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Reports that the command can always run.</summary>
        /// <param name="parameter">Not used.</param>
        /// <returns>Always <c>true</c>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <summary>Applies the theme choice, then raises <see cref="CanExecuteChanged"/>.</summary>
        /// <param name="parameter">A theme choice or its name.</param>
        public void Execute(object? parameter)
        {
            _execute(parameter);
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
