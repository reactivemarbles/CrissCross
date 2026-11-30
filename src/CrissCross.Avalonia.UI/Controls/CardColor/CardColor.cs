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

/// <summary>A color swatch card, in the style of a printed color reference card, that shows a color with a title and subtitle.</summary>
[System.Diagnostics.DebuggerDisplay("CardColor: {Title}")]
public class CardColor : global::Avalonia.Controls.Primitives.TemplatedControl
{
    /// <summary>Identifies the <see cref="Title"/> styled property. The default value is an empty string.</summary>
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<CardColor, string>(
        nameof(Title),
        string.Empty);

    /// <summary>Identifies the <see cref="Subtitle"/> styled property. The default value is an empty string.</summary>
    public static readonly StyledProperty<string> SubtitleProperty = AvaloniaProperty.Register<CardColor, string>(
        nameof(Subtitle),
        string.Empty);

    /// <summary>Identifies the <see cref="SubtitleFontSize"/> styled property. The default value is 11.</summary>
    public static readonly StyledProperty<double> SubtitleFontSizeProperty = AvaloniaProperty.Register<
        CardColor,
        double
    >(nameof(SubtitleFontSize), 11.0D);

    /// <summary>Identifies the <see cref="Color"/> styled property. The default value is fully transparent.</summary>
    public static readonly StyledProperty<Color> ColorProperty = AvaloniaProperty.Register<CardColor, Color>(
        nameof(Color),
        Color.FromArgb(0, 0, 0, 0));

    /// <summary>Identifies the <see cref="Brush"/> styled property. The default value is a transparent brush.</summary>
    public static readonly StyledProperty<IBrush> BrushProperty = AvaloniaProperty.Register<CardColor, IBrush>(
        nameof(Brush),
        new SolidColorBrush(Color.FromArgb(0, 0, 0, 0)));

    /// <summary>Identifies the <see cref="CardBrush"/> styled property. The default value is a transparent brush.</summary>
    public static readonly StyledProperty<IBrush> CardBrushProperty = AvaloniaProperty.Register<CardColor, IBrush>(
        nameof(CardBrush),
        new SolidColorBrush(Color.FromArgb(0, 0, 0, 0)));

    /// <summary>Initializes static members of the <see cref="CardColor"/> class. It registers handlers for subtitle, color and brush changes.</summary>
    static CardColor()
    {
        _ = SubtitleProperty.Changed.AddClassHandler<CardColor>(static (x, e) => x.OnSubtitlePropertyChanged());
        _ = ColorProperty.Changed.AddClassHandler<CardColor>(static (x, e) => x.OnColorPropertyChanged());
        _ = BrushProperty.Changed.AddClassHandler<CardColor>(static (x, e) => x.OnBrushPropertyChanged());
    }

    /// <summary>Gets or sets the main text displayed below the color.</summary>
    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets text displayed under main <see cref="Title"/>.</summary>
    public string Subtitle
    {
        get => GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    /// <summary>Gets or sets the font size of <see cref="Subtitle"/>.</summary>
    public double SubtitleFontSize
    {
        get => GetValue(SubtitleFontSizeProperty);
        set => SetValue(SubtitleFontSizeProperty, value);
    }

    /// <summary>Gets or sets the color of the card. A change replaces <see cref="CardBrush"/> with a solid brush of this color.</summary>
    public Color Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>Gets or sets a brush for the card. A change copies the brush to <see cref="CardBrush"/>.</summary>
    public IBrush Brush
    {
        get => GetValue(BrushProperty);
        set => SetValue(BrushProperty, value);
    }

    /// <summary>Gets the brush used to draw the background of the card. The latest change to <see cref="Color"/> or <see cref="Brush"/> sets it.</summary>
    public IBrush CardBrush
    {
        get => GetValue(CardBrushProperty);
        private set => SetValue(CardBrushProperty, value);
    }

    /// <summary>Called when <see cref="Subtitle"/> changes. The base method does nothing; override it to react to the change.</summary>
    protected virtual void OnSubtitlePropertyChanged() { }

    /// <summary>Called when <see cref="Color"/> changes. The base method sets <see cref="CardBrush"/> to a solid brush of the new color.</summary>
    protected virtual void OnColorPropertyChanged() => CardBrush = new SolidColorBrush(Color);

    /// <summary>Called when <see cref="Brush"/> changes. The base method sets <see cref="CardBrush"/> to the new brush.</summary>
    protected virtual void OnBrushPropertyChanged() => CardBrush = Brush;
}
