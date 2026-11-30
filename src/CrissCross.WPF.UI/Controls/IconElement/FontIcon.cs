// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Windows.Documents;
using FontFamily = System.Windows.Media.FontFamily;
using FontStyle = System.Windows.FontStyle;
using SystemFonts = System.Windows.SystemFonts;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Draws an icon using text from the selected font. The text supplies the icon shape, or glyph.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(FontIcon), "FontIcon.bmp")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class FontIcon : IconElement
{
    /// <summary>Property for <see cref="FontFamily"/>.</summary>
    public static readonly DependencyProperty FontFamilyProperty = DependencyProperty.Register(
        nameof(FontFamily),
        typeof(FontFamily),
        typeof(FontIcon),
        new FrameworkPropertyMetadata(SystemFonts.MessageFontFamily, OnFontFamilyChanged));

    /// <summary>Property for <see cref="FontSize"/>.</summary>
    public static readonly DependencyProperty FontSizeProperty = TextElement.FontSizeProperty.AddOwner(
        typeof(FontIcon),
        new FrameworkPropertyMetadata(
            SystemFonts.MessageFontSize,
            FrameworkPropertyMetadataOptions.Inherits,
            OnFontSizeChanged));

    /// <summary>Property for <see cref="FontStyle"/>.</summary>
    public static readonly DependencyProperty FontStyleProperty = DependencyProperty.Register(
        nameof(FontStyle),
        typeof(FontStyle),
        typeof(FontIcon),
        new FrameworkPropertyMetadata(FontStyles.Normal, OnFontStyleChanged));

    /// <summary>Property for <see cref="FontWeight"/>.</summary>
    public static readonly DependencyProperty FontWeightProperty = DependencyProperty.Register(
        nameof(FontWeight),
        typeof(FontWeight),
        typeof(FontIcon),
        new FrameworkPropertyMetadata(FontWeights.Normal, OnFontWeightChanged));

    /// <summary>Property for <see cref="Glyph"/>.</summary>
    public static readonly DependencyProperty GlyphProperty = DependencyProperty.Register(
        nameof(Glyph),
        typeof(string),
        typeof(FontIcon),
        new FrameworkPropertyMetadata(string.Empty, OnGlyphChanged));

    /// <summary>Gets or sets the font family used to render the icon glyph.</summary>
    /// <value>The icon font. It starts with the system message font.</value>
    [Bindable(true)]
    [Category("Appearance")]
    [Localizability(LocalizationCategory.Font)]
    public FontFamily FontFamily
    {
        get => (FontFamily)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    /// <summary>Gets or sets the font size used to render the icon glyph.</summary>
    /// <value>The size in device-independent units. It can inherit from the parent.</value>
    [TypeConverter(typeof(FontSizeConverter))]
    [Bindable(true)]
    [Category("Appearance")]
    [Localizability(LocalizationCategory.None)]
    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    /// <summary>Gets or sets the font style used to render the icon glyph.</summary>
    /// <value>The style, such as italic. The default is normal.</value>
    [Bindable(true)]
    [Category("Appearance")]
    public FontStyle FontStyle
    {
        get => (FontStyle)GetValue(FontStyleProperty);
        set => SetValue(FontStyleProperty, value);
    }

    /// <summary>Gets or sets the font weight used to render the icon glyph.</summary>
    /// <value>The weight, such as bold. The default is normal.</value>
    [Bindable(true)]
    [Category("Appearance")]
    public FontWeight FontWeight
    {
        get => (FontWeight)GetValue(FontWeightProperty);
        set => SetValue(FontWeightProperty, value);
    }

    /// <summary>Gets or sets the text to draw from the selected font.</summary>
    /// <value>The glyph text, not a string of hexadecimal digits. The default is an empty string.</value>
    public string? Glyph
    {
        get => (string?)GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    /// <summary>Gets or sets the child that draws the glyph, or null before the child is created.</summary>
    protected TextBlock? TextBlock { get; set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Creates a centered text block that draws the glyph using the icon's font settings.</summary>
    /// <returns>The text block used to display the icon.</returns>
    /// <remarks>If the font size is still the system message size, the icon looks for a default icon size or a font size from its parent.</remarks>
    protected override UIElement InitializeChildren()
    {
        if (DoubleComparison.AreClose(FontSize, SystemFonts.MessageFontSize))
        {
            SetResourceReference(FontSizeProperty, "DefaultIconFontSize");

            // If the FontSize is the default, set it to the parent's FontSize.
            if (
                VisualParent is not null
                && !DoubleComparison.AreClose(TextElement.GetFontSize(VisualParent), SystemFonts.MessageFontSize))
            {
                SetCurrentValue(FontSizeProperty, TextElement.GetFontSize(VisualParent));
            }
        }

        var fontFamily = FontFamily;
        var fontSize = FontSize;
        var fontStyle = FontStyle;
        var fontWeight = FontWeight;

        TextBlock = new TextBlock
        {
            Style = null,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Center,
            TextAlignment = TextAlignment.Center,
            FontFamily = fontFamily,
            FontSize = fontSize,
            FontStyle = fontStyle,
            FontWeight = fontWeight,
            Text = Glyph,
            Visibility = Visibility.Visible,
            Focusable = false,
        };

        Focusable = false;

        return TextBlock;
    }

    /// <summary>Updates the font family if the icon has created its text block.</summary>
    /// <param name="d">The icon whose font family changed.</param>
    /// <param name="e">The change data that supplies the new font family.</param>
    private static void OnFontFamilyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var self = (FontIcon)d;
        if (self.TextBlock is null)
        {
            return;
        }

        self.TextBlock.FontFamily = (FontFamily)e.NewValue;
    }

    /// <summary>Updates the font size if the icon has created its text block.</summary>
    /// <param name="d">The icon whose font size changed.</param>
    /// <param name="e">The change data that supplies the new size.</param>
    private static void OnFontSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var self = (FontIcon)d;
        if (self.TextBlock is null)
        {
            return;
        }

        self.TextBlock.FontSize = (double)e.NewValue;
    }

    /// <summary>Updates the font style if the icon has created its text block.</summary>
    /// <param name="d">The icon whose font style changed.</param>
    /// <param name="e">The change data that supplies the new style.</param>
    private static void OnFontStyleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var self = (FontIcon)d;
        if (self.TextBlock is null)
        {
            return;
        }

        self.TextBlock.FontStyle = (FontStyle)e.NewValue;
    }

    /// <summary>Updates the font weight if the icon has created its text block.</summary>
    /// <param name="d">The icon whose font weight changed.</param>
    /// <param name="e">The change data that supplies the new weight.</param>
    private static void OnFontWeightChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var self = (FontIcon)d;
        if (self.TextBlock is null)
        {
            return;
        }

        self.TextBlock.FontWeight = (FontWeight)e.NewValue;
    }

    /// <summary>Updates the displayed glyph if the icon has created its text block.</summary>
    /// <param name="d">The icon whose glyph changed.</param>
    /// <param name="e">The change data that supplies the new glyph text.</param>
    private static void OnGlyphChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var self = (FontIcon)d;
        if (self.TextBlock is null)
        {
            return;
        }

        self.TextBlock.Text = (string)e.NewValue;
    }
}
