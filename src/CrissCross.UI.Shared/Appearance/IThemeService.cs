// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Reads the Windows theme and changes the application's theme and accent colors.</summary>
public interface IThemeService
{
    /// <summary>Gets the theme in use by the application.</summary>
    /// <returns>The active application theme, which may differ from the Windows theme.</returns>
    ApplicationTheme GetTheme();

    /// <summary>Gets the current Windows theme as an application theme.</summary>
    /// <returns>The application theme that corresponds to the Windows setting.</returns>
    ApplicationTheme GetSystemTheme();

    /// <summary>Gets the current Windows theme without converting it to an application theme.</summary>
    /// <returns>The Windows theme as a system theme value.</returns>
    SystemTheme GetNativeSystemTheme();

    /// <summary>Changes the application's active theme.</summary>
    /// <param name="applicationTheme">The theme to apply to the application.</param>
    /// <returns><see langword="true"/> if the operation succeeds. <see langword="false"/> otherwise.</returns>
    bool SetTheme(ApplicationTheme applicationTheme);

    /// <summary>Applies the current Windows accent color to the application.</summary>
    /// <returns><see langword="true"/> if the operation succeeds. <see langword="false"/> otherwise.</returns>
    bool SetSystemAccent();

    /// <summary>Applies a color to the application's accent resources.</summary>
    /// <param name="accentColor">The color to use as the application accent.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    bool SetAccent(Color accentColor);

    /// <summary>Applies a solid brush's color to the application's accent resources.</summary>
    /// <param name="accentSolidBrush">The brush that supplies the accent color and opacity.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    bool SetAccent(SolidColorBrush accentSolidBrush);
}
