// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

namespace CrissCross.WPF.UI.Test.ViewModels;

/// <summary>Shows the demo app's version and lets the user switch between light and dark themes.</summary>
/// <seealso cref="RxObject" />
/// <seealso cref="INavigationAware" />
[System.Diagnostics.DebuggerDisplay("SettingsViewModel: {ChangeThemeCommand}")]
public class SettingsViewModel : RxObject, INavigationAware
{
    /// <summary>Tracks whether application settings have been loaded.</summary>
    private bool _isInitialized;

    /// <summary>Initializes a new instance of the <see cref="SettingsViewModel"/> class.</summary>
    public SettingsViewModel() => ChangeThemeCommand = ReactiveCommand.Create<string>(OnChangeTheme);

    /// <summary>Gets the command that applies a theme to the app.</summary>
    /// <value>Pass <c>theme_light</c> for light mode. Any other value selects dark mode.</value>
    public ReactiveCommand<string, Unit> ChangeThemeCommand { get; }

    /// <summary>Gets or sets the version label shown on the settings page.</summary>
    /// <value>An empty label until the first visit. Then it shows the demo name followed by its assembly version.</value>
    public string AppVersion
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    } = string.Empty;

    /// <summary>Gets or sets the theme shown as selected on the settings page.</summary>
    /// <value>Unknown until the first visit. Changing this property alone changes the selection, not the app's theme.</value>
    public CrissCross.WPF.UI.Appearance.ApplicationTheme CurrentApplicationTheme
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    } = CrissCross.WPF.UI.Appearance.ApplicationTheme.Unknown;

    /// <summary>Reads the active theme and fills in the version label on the first visit.</summary>
    public void OnNavigatedTo()
    {
        if (_isInitialized)
        {
            return;
        }

        InitializeViewModel();
    }

    /// <summary>Keeps the displayed settings when the user navigates away.</summary>
    public void OnNavigatedFrom() { }

    /// <summary>Reads the version of the demo assembly.</summary>
    /// <returns>The version string, or an empty string when the assembly has no version.</returns>
    private static string GetAssemblyVersion() =>
        typeof(SettingsViewModel).Assembly.GetName().Version?.ToString() ?? string.Empty;

    /// <summary>Reads the app's theme and sets the version label.</summary>
    private void InitializeViewModel()
    {
        CurrentApplicationTheme = CrissCross.WPF.UI.Appearance.ApplicationThemeManager.GetAppTheme();
        AppVersion = $"CrissCross.WPF.UI.Test - {GetAssemblyVersion()}";

        _isInitialized = true;
    }

    /// <summary>Applies the requested theme only if it differs from the selected theme.</summary>
    /// <param name="parameter">Use <c>theme_light</c> for light mode. Any other value selects dark mode.</param>
    private void OnChangeTheme(string parameter)
    {
        var theme = parameter == "theme_light"
            ? Appearance.ApplicationTheme.Light
            : Appearance.ApplicationTheme.Dark;
        if (CurrentApplicationTheme == theme)
        {
            return;
        }

        Appearance.ApplicationThemeManager.Apply(theme);
        CurrentApplicationTheme = theme;
    }
}
