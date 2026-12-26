// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI
using System.Runtime.CompilerServices;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays a color swatch with a title and subtitle.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#if CRISSCROSS_WINUI
[TemplatePart(Name = SwatchPart, Type = typeof(FrameworkElement))]
public partial class CardColor : Microsoft.UI.Xaml.Controls.Control
#else
public class CardColor : System.Windows.Controls.Control
#endif
{
    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(string),
        typeof(CardColor),
        new(string.Empty));

    /// <summary>Property for <see cref="Subtitle"/>.</summary>
    public static readonly DependencyProperty SubtitleProperty = DependencyProperty.Register(
        nameof(Subtitle),
        typeof(string),
        typeof(CardColor),
        new(string.Empty, OnSubtitlePropertyChanged));

    /// <summary>Property for <see cref="SubtitleFontSize"/>.</summary>
    public static readonly DependencyProperty SubtitleFontSizeProperty = DependencyProperty.Register(
        nameof(SubtitleFontSize),
        typeof(double),
        typeof(CardColor),
        new(11.0D));

    /// <summary>Property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(Color),
        typeof(CardColor),
        CreateColorMetadata());

    /// <summary>Property for <see cref="Brush"/>.</summary>
    public static readonly DependencyProperty BrushProperty = DependencyProperty.Register(
        nameof(Brush),
        typeof(Brush),
        typeof(CardColor),
        CreateBrushMetadata());

    /// <summary>Property for <see cref="CardBrush"/>.</summary>
    public static readonly DependencyProperty CardBrushProperty = DependencyProperty.Register(
        nameof(CardBrush),
        typeof(Brush),
        typeof(CardColor),
        CreateCardBrushMetadata());

#if CRISSCROSS_WINUI
    /// <summary>The name of the element that shows the color.</summary>
    private const string SwatchPart = "PART_Swatch";

    /// <summary>The element that shows the color.</summary>
    private FrameworkElement? _swatch;

    /// <summary>Initializes a new instance of the <see cref="CardColor"/> class.</summary>
    public CardColor() => DefaultStyleKey = typeof(CardColor);

#endif
    /// <summary>Gets or sets the main text displayed below the color.</summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the text shown below the title. The default is an empty string.</summary>
    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    /// <summary>Gets or sets the subtitle font size in device-independent pixels. The default is 11.</summary>
    public double SubtitleFontSize
    {
        get => (double)GetValue(SubtitleFontSizeProperty);
        set => SetValue(SubtitleFontSizeProperty, value);
    }

    /// <summary>Gets or sets the solid color for the swatch. Changing it replaces <see cref="CardBrush"/>.</summary>
    public Color Color
    {
        get => (Color)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>Gets or sets a brush for the swatch. Changing it replaces <see cref="CardBrush"/> without changing <see cref="Color"/>.</summary>
    public Brush Brush
    {
        get => (Brush)GetValue(BrushProperty);
        set => SetValue(BrushProperty, value);
    }

    /// <summary>Gets the brush the swatch displays. The default is transparent.</summary>
    public Brush CardBrush
    {
        get => (Brush)GetValue(CardBrushProperty);
        internal set => SetValue(CardBrushProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

#if CRISSCROSS_WINUI
    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_swatch is not null)
        {
            _swatch.SizeChanged -= OnSwatchSizeChanged;
        }

        _swatch = GetTemplateChild(SwatchPart) as FrameworkElement;
        if (_swatch is null)
        {
            return;
        }

        _swatch.SizeChanged += OnSwatchSizeChanged;
    }

#endif
    /// <summary>Lets a derived control respond to subtitle changes. The default implementation does nothing.</summary>
    protected virtual void OnSubtitlePropertyChanged() { }

    /// <summary>Updates the swatch to use a solid brush in the new color.</summary>
    protected virtual void OnColorPropertyChanged() => CardBrush = new SolidColorBrush(Color);

    /// <summary>Updates the swatch to use the new brush.</summary>
    protected virtual void OnBrushPropertyChanged() => CardBrush = Brush;

    /// <summary>Notifies the card when its subtitle changes.</summary>
    /// <param name="d">The card whose subtitle changed.</param>
    /// <param name="e">The property change. The callback does not use its contents.</param>
    private static void OnSubtitlePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not CardColor cardColor)
        {
            return;
        }

        cardColor.OnSubtitlePropertyChanged();
    }

    /// <summary>Notifies the card when its solid swatch color changes.</summary>
    /// <param name="d">The card whose color changed.</param>
    /// <param name="e">The property change. The callback does not use its contents.</param>
    private static void OnColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not CardColor cardColor)
        {
            return;
        }

        cardColor.OnColorPropertyChanged();
    }

    /// <summary>Creates the platform-specific color metadata.</summary>
    /// <returns>The color property metadata.</returns>
    private static PropertyMetadata CreateColorMetadata()
    {
#if CRISSCROSS_WINUI
        return new(default(Color), OnColorPropertyChanged);
#else
        return new(Color.FromArgb(0, 0, 0, 0), OnColorPropertyChanged);
#endif
    }

    /// <summary>Creates the platform-specific swatch brush metadata.</summary>
    /// <returns>The swatch brush property metadata.</returns>
    private static PropertyMetadata CreateBrushMetadata()
    {
#if CRISSCROSS_WINUI
        return PropertyMetadata.Create(CreateTransparentBrush, OnBrushPropertyChanged);
#else
        return new(new SolidColorBrush { Color = Color.FromArgb(0, 0, 0, 0) }, OnBrushPropertyChanged);
#endif
    }

    /// <summary>Creates the platform-specific card brush metadata.</summary>
    /// <returns>The card brush property metadata.</returns>
    private static PropertyMetadata CreateCardBrushMetadata()
    {
#if CRISSCROSS_WINUI
        return PropertyMetadata.Create(CreateTransparentBrush);
#else
        return new(new SolidColorBrush { Color = Color.FromArgb(0, 0, 0, 0) });
#endif
    }

    /// <summary>Notifies the card when its swatch brush changes.</summary>
    /// <param name="d">The card whose brush changed.</param>
    /// <param name="e">The property change. The callback does not use its contents.</param>
    private static void OnBrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not CardColor cardColor)
        {
            return;
        }

        cardColor.OnBrushPropertyChanged();
    }
#if CRISSCROSS_WINUI
    /// <summary>Creates the default brush of the swatch.</summary>
    /// <returns>A transparent brush.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static object CreateTransparentBrush() => new SolidColorBrush(default(Color));

    /// <summary>Keeps the swatch at least as high as it is wide.</summary>
    /// <param name="sender">The swatch.</param>
    /// <param name="e">The new size.</param>
    private static void OnSwatchSizeChanged(object sender, SizeChangedEventArgs e) => ((FrameworkElement)sender).MinHeight = e.NewSize.Width;
#endif
}
