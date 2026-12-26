// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Appearance;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <summary>Provides data for application theme changes.</summary>
/// <param name="currentApplicationTheme">Current application <see cref="ApplicationTheme"/>.</param>
/// <param name="systemAccent">Current base system accent <see cref="Color"/>.</param>
#if CRISSCROSS_WINUI
[System.Diagnostics.DebuggerDisplay("ThemeChangedEventArgs: {CurrentApplicationTheme}")]
#else
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#endif
public sealed class ThemeChangedEventArgs(ApplicationTheme currentApplicationTheme, Color systemAccent) : EventArgs
{
    /// <summary>Gets the current application theme.</summary>
    public ApplicationTheme CurrentApplicationTheme { get; } = currentApplicationTheme;

    /// <summary>Gets the current base system accent color.</summary>
    public Color SystemAccent { get; } = systemAccent;

#if !CRISSCROSS_WINUI
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
#endif
}
