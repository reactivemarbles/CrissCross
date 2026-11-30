// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays a color swatch with a title and subtitle.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class CardColor : System.Windows.Controls.Control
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
        new(Color.FromArgb(0, 0, 0, 0), OnColorPropertyChanged));

    /// <summary>Property for <see cref="Brush"/>.</summary>
    public static readonly DependencyProperty BrushProperty = DependencyProperty.Register(
        nameof(Brush),
        typeof(Brush),
        typeof(CardColor),
        new(new SolidColorBrush { Color = Color.FromArgb(0, 0, 0, 0) }, OnBrushPropertyChanged));

    /// <summary>Property for <see cref="CardBrush"/>.</summary>
    public static readonly DependencyProperty CardBrushProperty = DependencyProperty.Register(
        nameof(CardBrush),
        typeof(Brush),
        typeof(CardColor),
        new(new SolidColorBrush { Color = Color.FromArgb(0, 0, 0, 0) }));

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
}
