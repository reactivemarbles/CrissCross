// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Shows a colour swatch with a title and subtitle. A swatch is a small block filled with one colour.</summary>
[System.Diagnostics.DebuggerDisplay("CardColor: {Title}")]
public class CardColor : ContentView
{
    /// <summary>Bindable property for <see cref="Title"/>.</summary>
    public static readonly BindableProperty TitleProperty = CreateProperty(nameof(Title), string.Empty);

    /// <summary>Bindable property for <see cref="Subtitle"/>.</summary>
    public static readonly BindableProperty SubtitleProperty = CreateProperty(nameof(Subtitle), string.Empty);

    /// <summary>Bindable property for <see cref="Color"/>.</summary>
    public static readonly BindableProperty ColorProperty = CreateProperty(nameof(Color), Colors.Transparent);

    /// <summary>The space between the swatch and the text labels.</summary>
    private const double ContentSpacing = 4;

    /// <summary>The border that shows the colour swatch.</summary>
    private readonly Border _swatch = new Border { HeightRequest = 48, StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 6 } };

    /// <summary>The bold label that shows the title.</summary>
    private readonly Label _title = new() { FontAttributes = FontAttributes.Bold };

    /// <summary>The label that shows the subtitle.</summary>
    private readonly Label _subtitle = new();

    /// <summary>Initializes a new instance of the <see cref="CardColor"/> class.</summary>
    public CardColor()
    {
        Content = new VerticalStackLayout { Spacing = ContentSpacing, Children = { _swatch, _title, _subtitle } };
        Refresh();
    }

    /// <summary>Gets or sets the main text shown under the swatch. The default is empty text.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the extra text shown under the title. The label is hidden when the text is null or blank.</summary>
    public string? Subtitle
    {
        get => (string?)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    /// <summary>Gets or sets the colour of the swatch. The default is transparent.</summary>
    public Color Color
    {
        get => (Color)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>Creates a bindable property that updates the card when its value changes.</summary>
    /// <typeparam name="T">The property value type.</typeparam>
    /// <param name="name">The public property name.</param>
    /// <param name="defaultValue">The value used when none is set.</param>
    /// <returns>The new bindable property.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static BindableProperty CreateProperty<T>(string name, T defaultValue) => BindableProperty.Create(
        name,
        typeof(T),
        typeof(CardColor),
        defaultValue,
        propertyChanged: static (view, _, _) => ((CardColor)view).Refresh());

    /// <summary>Updates the swatch, labels and accessibility description from the property values.</summary>
    private void Refresh()
    {
        _swatch.Background = new SolidColorBrush(Color);
        _title.Text = Title;
        _subtitle.Text = Subtitle;
        _subtitle.IsVisible = !string.IsNullOrWhiteSpace(Subtitle);
        SemanticProperties.SetDescription(this, $"{Title}: {Subtitle} {Color}");
    }
}
