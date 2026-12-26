// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Describes a Fluent symbol that several controls can draw.</summary>
[System.Diagnostics.DebuggerDisplay("SymbolIconSource: {Symbol}")]
public partial class SymbolIconSource : Microsoft.UI.Xaml.Controls.FontIconSource
{
    /// <summary>Property for <see cref="Symbol"/>.</summary>
    public static readonly DependencyProperty SymbolProperty = DependencyProperty.Register(
        nameof(Symbol),
        typeof(SymbolRegular),
        typeof(SymbolIconSource),
        new(SymbolRegular.Empty, static (o, _) => ((SymbolIconSource)o).UpdateGlyph()));

    /// <summary>Property for <see cref="Filled"/>.</summary>
    public static readonly DependencyProperty FilledProperty = DependencyProperty.Register(
        nameof(Filled),
        typeof(bool),
        typeof(SymbolIconSource),
        new(false, static (o, _) => ((SymbolIconSource)o).UpdateStyle()));

    /// <summary>Initializes a new instance of the <see cref="SymbolIconSource"/> class.</summary>
    public SymbolIconSource() => UpdateStyle();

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
