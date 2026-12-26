// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shared properties and behavior of the AppBarButton control.</summary>
public partial class AppBarButton
{
    /// <summary>Identifies the IconWidth property.</summary>
    public static readonly DependencyProperty IconWidthProperty = DependencyProperty.Register(
        nameof(IconWidth),
        typeof(double),
        typeof(AppBarButton),
        new(25D));

    /// <summary>Identifies the StandardIcon property.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(AppBarIcons),
        typeof(AppBarButton),
        new(AppBarIcons.None, SetIcon));

    /// <summary>Identifies the IconHeight property.</summary>
    public static readonly DependencyProperty IconHeightProperty = DependencyProperty.Register(
        nameof(IconHeight),
        typeof(double),
        typeof(AppBarButton),
        new(25D));

    /// <summary>Identifies the IconData property.</summary>
    public static readonly DependencyProperty IconDataProperty = DependencyProperty.Register(
        nameof(IconData),
        typeof(Geometry),
        typeof(AppBarButton),
        CreateIconDataMetadata());

    /// <summary>The foreground glyph property.</summary>
    public static readonly DependencyProperty ForegroundGlyphProperty = DependencyProperty.Register(
        nameof(ForegroundGlyph),
        typeof(string),
        typeof(AppBarButton),
        new(string.Empty));

    /// <summary>The foreground glyph font size property.</summary>
    public static readonly DependencyProperty ForegroundGlyphFontSizeProperty = DependencyProperty.Register(
        nameof(ForegroundGlyphFontSize),
        typeof(double),
        typeof(AppBarButton),
        new(33D));

    /// <summary>The foreground glyph color property.</summary>
    public static readonly DependencyProperty ForegroundGlyphColorProperty = DependencyProperty.Register(
        nameof(ForegroundGlyphColor),
        typeof(Brush),
        typeof(AppBarButton),
        CreateForegroundGlyphColorMetadata());

    /// <summary>Identifies the Ellipse Diameter property.</summary>
    public static readonly DependencyProperty ElipseDiameterProperty = DependencyProperty.Register(
        nameof(ElipseDiameter),
        typeof(double),
        typeof(AppBarButton),
        new(40D));

    /// <summary>The background glyph property.</summary>
    public static readonly DependencyProperty BackgroundGlyphProperty = DependencyProperty.Register(
        nameof(BackgroundGlyph),
        typeof(string),
        typeof(AppBarButton),
        new(string.Empty));

    /// <summary>The background glyph font size property.</summary>
    public static readonly DependencyProperty BackgroundGlyphFontSizeProperty = DependencyProperty.Register(
        nameof(BackgroundGlyphFontSize),
        typeof(double),
        typeof(AppBarButton),
        new(33D));

    /// <summary>Gets or sets the background glyph.</summary>
    /// <value>The background glyph.</value>
    [Description("Gets/Sets the Background Glyph value")]
    [Category("Common")]
    public string BackgroundGlyph
    {
        get => (string)GetValue(BackgroundGlyphProperty);
        set => SetValue(BackgroundGlyphProperty, value);
    }

    /// <summary>Gets or sets the size of the background glyph font.</summary>
    /// <value>The size of the background glyph font.</value>
    [Description("Gets/Sets the Background Glyph FontSize value")]
    [Category("Common")]
    public double BackgroundGlyphFontSize
    {
        get => (double)GetValue(BackgroundGlyphFontSizeProperty);
        set => SetValue(BackgroundGlyphFontSizeProperty, value);
    }

    /// <summary>Gets or sets the Ellipse Diameter.</summary>
    /// <value>The Ellipse Diameter.</value>
    [Description("Gets/Sets the Ellipse Diameter value")]
    [Category("Layout")]
    public double ElipseDiameter
    {
        get => (double)GetValue(ElipseDiameterProperty);
        set => SetValue(ElipseDiameterProperty, value);
    }

    /// <summary>Gets or sets the foreground glyph.</summary>
    /// <value>The foreground glyph.</value>
    [Description("Gets/Sets the Foreground Glyph value")]
    [Category("Common")]
    public string ForegroundGlyph
    {
        get => (string)GetValue(ForegroundGlyphProperty);
        set => SetValue(ForegroundGlyphProperty, value);
    }

    /// <summary>Gets or sets the color of the foreground glyph.</summary>
    /// <value>The color of the foreground glyph.</value>
    [Description("Gets/Sets the Foreground Glyph Color value")]
    [Category("Brush")]
    public Brush ForegroundGlyphColor
    {
        get => (Brush)GetValue(ForegroundGlyphColorProperty);
        set => SetValue(ForegroundGlyphColorProperty, value);
    }

    /// <summary>Gets or sets the size of the foreground glyph font.</summary>
    /// <value>The size of the foreground glyph font.</value>
    [Description("Gets/Sets the Foreground Glyph FontSize value")]
    [Category("Common")]
    public double ForegroundGlyphFontSize
    {
        get => (double)GetValue(ForegroundGlyphFontSizeProperty);
        set => SetValue(ForegroundGlyphFontSizeProperty, value);
    }

    /// <summary>Gets or sets the icon path data from a list of default Icons.</summary>
    /// <value>The icon path data.</value>
    [Description("Gets/Sets the Icon value")]
    [Category("Common")]
    public AppBarIcons Icon
    {
        get
        {
            var icon = GetValue(IconProperty);
            return icon is null ? default : (AppBarIcons)icon;
        }
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the icon path data.</summary>
    /// <value>The icon path data.</value>
    [Description("Gets/Sets the IconData value")]
    [Category("Common")]
    public Geometry? IconData
    {
        get
        {
            var iconData = GetValue(IconDataProperty);
            return iconData is null ? default : (Geometry)iconData;
        }
        set => SetValue(IconDataProperty, value);
    }

    /// <summary>Gets or sets the icon height.</summary>
    /// <value>The icon height.</value>
    [Description("Gets/Sets the Icon Height value")]
    [Category("Layout")]
    public double IconHeight
    {
        get => (double)GetValue(IconHeightProperty);
        set => SetValue(IconHeightProperty, value);
    }

    /// <summary>Gets or sets the icon width.</summary>
    /// <value>The icon width.</value>
    [Description("Gets/Sets the Icon Width value")]
    [Category("Layout")]
    public double IconWidth
    {
        get => (double)GetValue(IconWidthProperty);
        set => SetValue(IconWidthProperty, value);
    }

#if CRISSCROSS_WINUI
    /// <summary>Provides the WinUI icon data metadata.</summary>
    /// <returns>Metadata with a null default value.</returns>
    private static PropertyMetadata CreateIconDataMetadata() => new(null);
#else
    /// <summary>Uses the default WPF icon data metadata.</summary>
    /// <returns>Null to request the framework's default metadata.</returns>
    private static PropertyMetadata? CreateIconDataMetadata() => null;
#endif

    /// <summary>Creates the metadata for the foreground glyph color.</summary>
    /// <returns>The metadata containing the platform's default brush.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata CreateForegroundGlyphColorMetadata() =>
#if CRISSCROSS_WINUI
        CreateIconDataMetadata();
#else
        new(Brushes.LightGray);
#endif
}
