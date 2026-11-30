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

/// <summary>Represents a text element containing an icon glyph.</summary>
[System.Diagnostics.DebuggerDisplay("SymbolIcon: {Symbol}")]
public class SymbolIcon : FontIcon
{
    /// <summary>Property for <see cref="Symbol"/>.</summary>
    public static readonly StyledProperty<SymbolRegular> SymbolProperty =
        AvaloniaProperty.Register<SymbolIcon, SymbolRegular>(nameof(Symbol), SymbolRegular.Empty);

    /// <summary>Property for <see cref="Filled"/>.</summary>
    public static readonly StyledProperty<bool> FilledProperty =
        AvaloniaProperty.Register<SymbolIcon, bool>(nameof(Filled), false);

    /// <summary>Default icon font size.</summary>
    private const double DefaultFontSize = 14D;

    /// <summary>Provides the SymbolIcon member.</summary>
    static SymbolIcon()
    {
        _ = SymbolProperty.Changed.AddClassHandler<SymbolIcon>(static (x, _) => x.OnGlyphChanged());
        _ = FilledProperty.Changed.AddClassHandler<SymbolIcon>(static (x, _) => x.OnFilledChanged());
    }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class.</summary>
    public SymbolIcon() => FontFamily = new("Segoe Fluent Icons, Segoe MDL2 Assets");

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class.</summary>
    /// <param name="symbol">The symbol.</param>
    public SymbolIcon(SymbolRegular symbol)
        : this(symbol, DefaultFontSize, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class.</summary>
    /// <param name="symbol">The symbol.</param>
    /// <param name="fontSize">Size of the font.</param>
    public SymbolIcon(SymbolRegular symbol, double fontSize)
        : this(symbol, fontSize, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class.</summary>
    /// <param name="symbol">The symbol.</param>
    /// <param name="fontSize">Size of the font.</param>
    /// <param name="filled">if set to <c>true</c> use filled variant.</param>
    public SymbolIcon(SymbolRegular symbol, double fontSize, bool filled)
        : this()
    {
        Symbol = symbol;
        Filled = filled;
        FontSize = fontSize;
    }

    /// <summary>Gets or sets displayed <see cref="SymbolRegular"/>.</summary>
    public SymbolRegular Symbol
    {
        get => GetValue(SymbolProperty);
        set => SetValue(SymbolProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to use the filled version of the symbol.</summary>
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

    /// <summary>Provides the OnFilledChanged member.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnFilledChanged() => OnGlyphChanged();

    /// <summary>Provides the OnGlyphChanged member.</summary>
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
