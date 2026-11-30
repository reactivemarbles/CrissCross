// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Draws a Fluent symbol from the regular or filled icon font.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(SymbolIcon), "SymbolIcon.bmp")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class SymbolIcon : FontIcon
{
    /// <summary>Property for <see cref="Symbol"/>.</summary>
    public static readonly DependencyProperty SymbolProperty = DependencyProperty.Register(
        nameof(Symbol),
        typeof(SymbolRegular),
        typeof(SymbolIcon),
        new(SymbolRegular.Empty, static (o, _) => ((SymbolIcon)o).OnGlyphChanged()));

    /// <summary>Property for <see cref="Filled"/>.</summary>
    public static readonly DependencyProperty FilledProperty = DependencyProperty.Register(
        nameof(Filled),
        typeof(bool),
        typeof(SymbolIcon),
        new(false, OnFilledChanged));

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class.</summary>
    public SymbolIcon() { }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class.</summary>
    /// <param name="symbol">The regular symbol to draw at the default font size.</param>
    public SymbolIcon(SymbolRegular symbol)
        : this(symbol, DefaultFontSize, false) { }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class.</summary>
    /// <param name="symbol">The regular symbol to draw.</param>
    /// <param name="fontSize">The font size in device-independent units.</param>
    public SymbolIcon(SymbolRegular symbol, double fontSize)
        : this(symbol, fontSize, false) { }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class.</summary>
    /// <param name="symbol">The symbol to draw, identified by its regular form.</param>
    /// <param name="fontSize">The font size in device-independent units.</param>
    /// <param name="filled">True to use the filled form. False to use the regular form.</param>
    public SymbolIcon(SymbolRegular symbol, double fontSize, bool filled)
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
    /// <value>True for the filled form. The default is false.</value>
    public bool Filled
    {
        get => (bool)GetValue(FilledProperty);
        set => SetValue(FilledProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Sets the icon font after WPF initializes the control.</summary>
    /// <param name="e">The initialization data passed to WPF.</param>
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);

        SetFontReference();
    }

    /// <summary>Updates the icon font and character when the filled setting changes.</summary>
    /// <param name="d">The symbol icon whose filled setting changed.</param>
    /// <param name="e">The change data. The callback reads the current setting from the icon.</param>
    private static void OnFilledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        var self = (SymbolIcon)d;
        self.SetFontReference();
        self.OnGlyphChanged();
    }

    /// <summary>Looks up the character for the symbol in the active regular or filled style.</summary>
    private void OnGlyphChanged()
    {
        if (Filled)
        {
            Glyph = Symbol.Swap().GetString();
        }
        else
        {
            Glyph = Symbol.GetString();
        }
    }

    /// <summary>Sets the dynamic resource for the icon font that matches the active style.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetFontReference() =>
        SetResourceReference(FontFamilyProperty, Filled ? "FluentSystemIconsFilled" : "FluentSystemIcons");
}
