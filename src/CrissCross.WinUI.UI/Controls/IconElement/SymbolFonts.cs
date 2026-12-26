// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Extensions;
#else
using CrissCross.WinUI.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Finds the font and the character of a symbol.</summary>
internal static class SymbolFonts
{
    /// <summary>The application resource that replaces the font of the outlined symbols.</summary>
    private const string RegularKey = "FluentSystemIcons";

    /// <summary>The application resource that replaces the font of the filled symbols.</summary>
    private const string FilledKey = "FluentSystemIconsFilled";

    /// <summary>Gets the font of a symbol style.</summary>
    /// <param name="filled">Whether the style is filled.</param>
    /// <returns>The font from the application resources, or the one in this package.</returns>
    internal static FontFamily GetFont(bool filled) =>
        UiApplication.Current.TryFindResource(filled ? FilledKey : RegularKey) as FontFamily
            ?? new(filled ? Markup.LibraryResources.FilledSymbolFont : Markup.LibraryResources.RegularSymbolFont);

    /// <summary>Gets the character of a symbol.</summary>
    /// <param name="symbol">The symbol, identified by its outlined form.</param>
    /// <param name="filled">Whether to use the filled form.</param>
    /// <returns>The character to draw.</returns>
    internal static string GetGlyph(SymbolRegular symbol, bool filled) => filled ? symbol.Swap().GetString() : symbol.GetString();
}
