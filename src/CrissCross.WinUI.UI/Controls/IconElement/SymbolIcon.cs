// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Draws a Fluent symbol from the regular or filled icon font.</summary>
[System.Diagnostics.DebuggerDisplay("SymbolIcon: {Symbol}")]
public partial class SymbolIcon : FontIcon
{
    /// <summary>Property for <see cref="Symbol"/>.</summary>
    public static readonly DependencyProperty SymbolProperty = DependencyProperty.Register(
        nameof(Symbol),
        typeof(SymbolRegular),
        typeof(SymbolIcon),
        new(SymbolRegular.Empty, static (o, _) => ((SymbolIcon)o).UpdateGlyph()));

    /// <summary>Property for <see cref="Filled"/>.</summary>
    public static readonly DependencyProperty FilledProperty = DependencyProperty.Register(
        nameof(Filled),
        typeof(bool),
        typeof(SymbolIcon),
        new(false, static (o, _) => ((SymbolIcon)o).UpdateStyle()));

    /// <summary>The default size of a symbol.</summary>
    private const double DefaultFontSize = 14D;

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class.</summary>
    public SymbolIcon() => UpdateStyle();

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class.</summary>
    /// <param name="symbol">The regular symbol to draw at the default font size.</param>
    public SymbolIcon(SymbolRegular symbol)
        : this(symbol, DefaultFontSize, false) { }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class.</summary>
    /// <param name="symbol">The regular symbol to draw.</param>
    /// <param name="fontSize">The font size in effective pixels.</param>
    public SymbolIcon(SymbolRegular symbol, double fontSize)
        : this(symbol, fontSize, false) { }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class.</summary>
    /// <param name="symbol">The symbol to draw, identified by its regular form.</param>
    /// <param name="fontSize">The font size in effective pixels.</param>
    /// <param name="filled">True to use the filled form. False to use the regular form.</param>
    public SymbolIcon(SymbolRegular symbol, double fontSize, bool filled)
        : this()
    {
        Symbol = symbol;
        Filled = filled;
        FontSize = fontSize;
    }

    /// <summary>Gets or sets the symbol's identity. Use <see cref="Filled"/> to select its appearance.</summary>
    public SymbolRegular Symbol
    {
        get => (SymbolRegular)GetValue(SymbolProperty);
        set => SetValue(SymbolProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to draw the filled form of the symbol.</summary>
    public bool Filled
    {
        get => (bool)GetValue(FilledProperty);
        set => SetValue(FilledProperty, value);
    }

    /// <summary>Selects the font of the current style and updates the character.</summary>
    private void UpdateStyle()
    {
        FontFamily = SymbolFonts.GetFont(Filled);
        UpdateGlyph();
    }

    /// <summary>Looks up the character of the symbol in the current style.</summary>
    private void UpdateGlyph() => Glyph = SymbolFonts.GetGlyph(Symbol, Filled);
}
