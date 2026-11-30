// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A font icon that shows a named <see cref="SymbolRegular"/> symbol, in its regular or filled form.</summary>
[System.Diagnostics.DebuggerDisplay("SymbolIcon: {Symbol}")]
public class SymbolIcon : FontIcon
{
    /// <summary>Identifies the <see cref="Symbol"/> styled property.</summary>
    public static readonly StyledProperty<SymbolRegular> SymbolProperty =
        AvaloniaProperty.Register<SymbolIcon, SymbolRegular>(nameof(Symbol), SymbolRegular.Empty);

    /// <summary>Identifies the <see cref="Filled"/> styled property.</summary>
    public static readonly StyledProperty<bool> FilledProperty =
        AvaloniaProperty.Register<SymbolIcon, bool>(nameof(Filled), false);

    /// <summary>The font size used by the constructor that takes only a symbol.</summary>
    private const double DefaultFontSize = 14D;

    /// <summary>
    /// Initializes static members of the <see cref="SymbolIcon"/> class.
    /// It updates the glyph when the symbol or filled setting changes.
    /// </summary>
    static SymbolIcon()
    {
        _ = SymbolProperty.Changed.AddClassHandler<SymbolIcon>(static (x, _) => x.OnGlyphChanged());
        _ = FilledProperty.Changed.AddClassHandler<SymbolIcon>(static (x, _) => x.OnFilledChanged());
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SymbolIcon"/> class.
    /// It sets the font family to "Segoe Fluent Icons", with "Segoe MDL2 Assets" as the fallback.
    /// These fonts come with Windows, so other systems may not have them.
    /// </summary>
    public SymbolIcon() => FontFamily = new("Segoe Fluent Icons, Segoe MDL2 Assets");

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class. The icon is not filled and has a font size of 14.</summary>
    /// <param name="symbol">The symbol to show.</param>
    public SymbolIcon(SymbolRegular symbol)
        : this(symbol, DefaultFontSize, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class. The icon is not filled.</summary>
    /// <param name="symbol">The symbol to show.</param>
    /// <param name="fontSize">The font size of the icon, in device-independent pixels.</param>
    public SymbolIcon(SymbolRegular symbol, double fontSize)
        : this(symbol, fontSize, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class.</summary>
    /// <param name="symbol">The symbol to show.</param>
    /// <param name="fontSize">The font size of the icon, in device-independent pixels.</param>
    /// <param name="filled">True to use the filled form of the symbol; false to use the regular form.</param>
    public SymbolIcon(SymbolRegular symbol, double fontSize, bool filled)
        : this()
    {
        Symbol = symbol;
        Filled = filled;
        FontSize = fontSize;
    }

    /// <summary>
    /// Gets or sets the <see cref="SymbolRegular"/> to show. The default is <see cref="SymbolRegular.Empty"/>.
    /// Changing it replaces the glyph.
    /// </summary>
    public SymbolRegular Symbol
    {
        get => GetValue(SymbolProperty);
        set => SetValue(SymbolProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to use the filled form of the symbol. The default is false.</summary>
    public bool Filled
    {
        get => GetValue(FilledProperty);
        set => SetValue(FilledProperty, value);
    }

    /// <inheritdoc/>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        OnGlyphChanged();
    }

    /// <summary>Updates the glyph after <see cref="Filled"/> changes.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnFilledChanged() => OnGlyphChanged();

    /// <summary>Sets the glyph to match the current symbol and filled setting.</summary>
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
}
