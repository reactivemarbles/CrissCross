// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Markup;
#else
namespace CrissCross.WinUI.UI.Markup;
#endif

/// <summary>Creates a <see cref="Controls.FontIcon"/> in markup.</summary>
[System.Diagnostics.DebuggerDisplay("FontIconExtension: {Glyph}")]
[ContentProperty(Name = nameof(Glyph))]
[MarkupExtensionReturnType(ReturnType = typeof(FontIcon))]
public partial class FontIconExtension : MarkupExtension
{
    /// <summary>Initializes a new instance of the <see cref="FontIconExtension"/> class.</summary>
    public FontIconExtension() { }

    /// <summary>Initializes a new instance of the <see cref="FontIconExtension"/> class.</summary>
    /// <param name="glyph">The character to draw.</param>
    public FontIconExtension(string glyph) => Glyph = glyph;

    /// <summary>Initializes a new instance of the <see cref="FontIconExtension"/> class.</summary>
    /// <param name="glyph">The character to draw.</param>
    /// <param name="fontFamily">The font that holds the character.</param>
    public FontIconExtension(string glyph, FontFamily fontFamily)
        : this(glyph) => FontFamily = fontFamily;

    /// <summary>Gets or sets the character to draw.</summary>
    public string? Glyph { get; set; }

    /// <summary>Gets or sets the font. The default is Segoe Fluent Icons.</summary>
    public FontFamily FontFamily { get; set; } = new("Segoe Fluent Icons");

    /// <summary>Gets or sets the size of the icon. Zero keeps the default size.</summary>
    public double FontSize { get; set; }

    /// <inheritdoc/>
    protected override object ProvideValue()
    {
        FontIcon icon = new() { Glyph = Glyph ?? string.Empty, FontFamily = FontFamily };
        if (FontSize > 0)
        {
            icon.FontSize = FontSize;
        }

        return icon;
    }
}
