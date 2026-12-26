// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Markup;
#else
namespace CrissCross.WinUI.UI.Markup;
#endif

/// <summary>Creates a <see cref="SymbolIcon"/> in markup.</summary>
[System.Diagnostics.DebuggerDisplay("SymbolIconExtension: {Symbol}")]
[ContentProperty(Name = nameof(Symbol))]
[MarkupExtensionReturnType(ReturnType = typeof(SymbolIcon))]
public partial class SymbolIconExtension : MarkupExtension
{
    /// <summary>Initializes a new instance of the <see cref="SymbolIconExtension"/> class.</summary>
    public SymbolIconExtension() { }

    /// <summary>Initializes a new instance of the <see cref="SymbolIconExtension"/> class.</summary>
    /// <param name="symbol">The symbol to draw.</param>
    public SymbolIconExtension(SymbolRegular symbol) => Symbol = symbol;

    /// <summary>Initializes a new instance of the <see cref="SymbolIconExtension"/> class.</summary>
    /// <param name="symbol">The symbol to draw.</param>
    /// <param name="filled">Whether to draw the filled form.</param>
    public SymbolIconExtension(SymbolRegular symbol, bool filled)
        : this(symbol) => Filled = filled;

    /// <summary>Gets or sets the symbol to draw.</summary>
    public SymbolRegular Symbol { get; set; }

    /// <summary>Gets or sets a value indicating whether to draw the filled form.</summary>
    public bool Filled { get; set; }

    /// <summary>Gets or sets the size of the symbol. Zero keeps the default size.</summary>
    public double FontSize { get; set; }

    /// <inheritdoc/>
    protected override object ProvideValue() =>
        FontSize > 0 ? new SymbolIcon(Symbol, FontSize, Filled) : new SymbolIcon { Symbol = Symbol, Filled = Filled };
}
