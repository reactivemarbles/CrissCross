// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>An icon drawn from a glyph, which is a character shape, in a chosen font. The glyph is centred in the control.</summary>
[System.Diagnostics.DebuggerDisplay("FontIcon: {FontFamily}")]
public class FontIcon : IconElement
{
    /// <summary>Identifies the <see cref="FontFamily"/> styled property.</summary>
    public static readonly StyledProperty<FontFamily> FontFamilyProperty =
        AvaloniaProperty.Register<FontIcon, FontFamily>(nameof(FontFamily), FontFamily.Default);

    /// <summary>Identifies the <see cref="FontSize"/> styled property.</summary>
    public static readonly StyledProperty<double> FontSizeProperty =
        AvaloniaProperty.Register<FontIcon, double>(nameof(FontSize), 20.0);

    /// <summary>Identifies the <see cref="FontStyle"/> styled property.</summary>
    public static readonly StyledProperty<FontStyle> FontStyleProperty =
        AvaloniaProperty.Register<FontIcon, FontStyle>(nameof(FontStyle), FontStyle.Normal);

    /// <summary>Identifies the <see cref="FontWeight"/> styled property.</summary>
    public static readonly StyledProperty<FontWeight> FontWeightProperty =
        AvaloniaProperty.Register<FontIcon, FontWeight>(nameof(FontWeight), FontWeight.Normal);

    /// <summary>Identifies the <see cref="Glyph"/> styled property.</summary>
    public static readonly StyledProperty<string?> GlyphProperty =
        AvaloniaProperty.Register<FontIcon, string?>(nameof(Glyph), string.Empty);

    /// <summary>
    /// Initializes static members of the <see cref="FontIcon"/> class.
    /// It makes the icon redraw when its foreground, font or glyph changes.
    /// </summary>
    static FontIcon() => AffectsRender<FontIcon>(
            ForegroundProperty,
            FontFamilyProperty,
            FontSizeProperty,
            FontStyleProperty,
            FontWeightProperty,
            GlyphProperty);

    /// <summary>Gets or sets the font family used to draw the glyph. The default is <see cref="global::Avalonia.Media.FontFamily.Default"/>.</summary>
    public FontFamily FontFamily
    {
        get => GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    /// <summary>Gets or sets the font size of the glyph, in device-independent pixels. The default is 20.</summary>
    public double FontSize
    {
        get => GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    /// <summary>Gets or sets the font style of the glyph, such as italic. The default is normal.</summary>
    public FontStyle FontStyle
    {
        get => GetValue(FontStyleProperty);
        set => SetValue(FontStyleProperty, value);
    }

    /// <summary>Gets or sets the font weight of the glyph, such as bold. The default is normal.</summary>
    public FontWeight FontWeight
    {
        get => GetValue(FontWeightProperty);
        set => SetValue(FontWeightProperty, value);
    }

    /// <summary>Gets or sets the character or characters that identify the icon glyph in the font.</summary>
    /// <value>The text to draw. The default is an empty string. Nothing is drawn if it is null or empty.</value>
    public string? Glyph
    {
        get => GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    /// <inheritdoc/>
    public override void Render(DrawingContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        base.Render(context);

        if (string.IsNullOrEmpty(Glyph))
        {
            return;
        }

        var typeface = new Typeface(FontFamily, FontStyle, FontWeight);
        var formattedText = new FormattedText(
            Glyph,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            typeface,
            FontSize,
            Foreground);

        const double half = 2.0;

        var origin = new Point(
            (Bounds.Width - formattedText.Width) / half,
            (Bounds.Height - formattedText.Height) / half);

        context.DrawText(formattedText, origin);
    }

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize)
    {
        if (string.IsNullOrEmpty(Glyph))
        {
            return default;
        }

        var typeface = new Typeface(FontFamily, FontStyle, FontWeight);
        var formattedText = new FormattedText(
            Glyph,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            typeface,
            FontSize,
            Foreground);

        return new(
            Math.Max(formattedText.Width, FontSize),
            Math.Max(formattedText.Height, FontSize));
    }
}
