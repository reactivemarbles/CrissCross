// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Markup;
#else
namespace CrissCross.WinUI.UI.Markup;
#endif

/// <summary>Holds the addresses of the markup that ships with this package.</summary>
internal static class LibraryResources
{
#if REACTIVE_SHIM
    /// <summary>The root of the package's files.</summary>
    internal const string Root = "ms-appx:///CrissCross.WinUI.UI.Reactive/";
#else
    /// <summary>The root of the package's files.</summary>
    internal const string Root = "ms-appx:///CrissCross.WinUI.UI/";
#endif

    /// <summary>The dictionary with every control style.</summary>
    internal const string ControlsUri = $"{Root}Themes/Generic.xaml";

    /// <summary>The font with the outlined symbols.</summary>
    internal const string RegularSymbolFont = $"{Root}Resources/Fonts/FluentSystemIcons-Regular.ttf#FluentSystemIcons-Regular";

    /// <summary>The font with the filled symbols.</summary>
    internal const string FilledSymbolFont = $"{Root}Resources/Fonts/FluentSystemIcons-Filled.ttf#FluentSystemIcons-Filled";

    /// <summary>Gets the address of a theme's colors and brushes.</summary>
    /// <param name="themeName">The name of the theme file, without its extension.</param>
    /// <returns>The address of the dictionary.</returns>
    internal static Uri GetThemeUri(string themeName) => new($"{Root}Resources/Theme/{themeName}.xaml");
}
