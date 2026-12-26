// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Markup;
using Windows.UI.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Extensions;
#else
using CrissCross.WinUI.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays text using the typography and color styles from the active theme.</summary>
[ContentProperty(Name = nameof(Inlines))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplatePart(Name = PartTextHost, Type = typeof(ContentPresenter))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Primary))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Secondary))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Tertiary))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Disabled))]
public partial class TextBlock : Control
{
    /// <summary>Identifies the <see cref="FontTypography"/> dependency property.</summary>
    public static readonly DependencyProperty FontTypographyProperty = DependencyProperty.Register(
        nameof(FontTypography),
        typeof(FontTypography),
        typeof(TextBlock),
        new(FontTypography.Body, static (d, _) => ((TextBlock)d).ApplyTypography()));

    /// <summary>Identifies the <see cref="Appearance"/> dependency property.</summary>
    public static readonly DependencyProperty AppearanceProperty = DependencyProperty.Register(
        nameof(Appearance),
        typeof(TextColor),
        typeof(TextBlock),
        new(TextColor.Primary, static (d, _) => ((TextBlock)d).UpdateAppearanceState()));

    /// <summary>Identifies the <see cref="Text"/> dependency property.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(TextBlock),
        new(string.Empty, static (d, e) => ((TextBlock)d).OnTextChanged((string?)e.NewValue ?? string.Empty)));

    /// <summary>Identifies the <see cref="TextWrapping"/> dependency property.</summary>
    public static readonly DependencyProperty TextWrappingProperty = DependencyProperty.Register(
        nameof(TextWrapping),
        typeof(TextWrapping),
        typeof(TextBlock),
        new(TextWrapping.NoWrap, static (d, e) => ((TextBlock)d)._text.TextWrapping = (TextWrapping)e.NewValue));

    /// <summary>Identifies the <see cref="TextTrimming"/> dependency property.</summary>
    public static readonly DependencyProperty TextTrimmingProperty = DependencyProperty.Register(
        nameof(TextTrimming),
        typeof(TextTrimming),
        typeof(TextBlock),
        new(TextTrimming.None, static (d, e) => ((TextBlock)d)._text.TextTrimming = (TextTrimming)e.NewValue));

    /// <summary>Identifies the <see cref="TextAlignment"/> dependency property.</summary>
    public static readonly DependencyProperty TextAlignmentProperty = DependencyProperty.Register(
        nameof(TextAlignment),
        typeof(TextAlignment),
        typeof(TextBlock),
        new(TextAlignment.Left, static (d, e) => ((TextBlock)d)._text.TextAlignment = (TextAlignment)e.NewValue));

    /// <summary>Identifies the <see cref="TextDecorations"/> dependency property.</summary>
    public static readonly DependencyProperty TextDecorationsProperty = DependencyProperty.Register(
        nameof(TextDecorations),
        typeof(TextDecorations),
        typeof(TextBlock),
        new(TextDecorations.None, static (d, e) => ((TextBlock)d)._text.TextDecorations = (TextDecorations)e.NewValue));

    /// <summary>Identifies the <see cref="LineHeight"/> dependency property.</summary>
    public static readonly DependencyProperty LineHeightProperty = DependencyProperty.Register(
        nameof(LineHeight),
        typeof(double),
        typeof(TextBlock),
        new(0D, static (d, e) => ((TextBlock)d)._text.LineHeight = (double)e.NewValue));

    /// <summary>Identifies the <see cref="LineStackingStrategy"/> dependency property.</summary>
    public static readonly DependencyProperty LineStackingStrategyProperty = DependencyProperty.Register(
        nameof(LineStackingStrategy),
        typeof(LineStackingStrategy),
        typeof(TextBlock),
        new(LineStackingStrategy.MaxHeight, static (d, e) => ((TextBlock)d)._text.LineStackingStrategy = (LineStackingStrategy)e.NewValue));

    /// <summary>Identifies the <see cref="MaxLines"/> dependency property.</summary>
    public static readonly DependencyProperty MaxLinesProperty = DependencyProperty.Register(
        nameof(MaxLines),
        typeof(int),
        typeof(TextBlock),
        new(0, static (d, e) => ((TextBlock)d)._text.MaxLines = (int)e.NewValue));

    /// <summary>Identifies the <see cref="IsTextSelectionEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty IsTextSelectionEnabledProperty = DependencyProperty.Register(
        nameof(IsTextSelectionEnabled),
        typeof(bool),
        typeof(TextBlock),
        new(false, static (d, e) => ((TextBlock)d)._text.IsTextSelectionEnabled = (bool)e.NewValue));

    /// <summary>The template part that shows the text.</summary>
    private const string PartTextHost = "PART_TextHost";

    /// <summary>The element that lays out and draws the text.</summary>
    private readonly Microsoft.UI.Xaml.Controls.TextBlock _text = new() { Style = new(typeof(Microsoft.UI.Xaml.Controls.TextBlock)) };

    /// <summary>The template part that shows the text.</summary>
    private ContentPresenter? _host;

    /// <summary>Initializes a new instance of the <see cref="TextBlock"/> class.</summary>
    public TextBlock()
    {
        DefaultStyleKey = typeof(TextBlock);
        _ = RegisterPropertyChangedCallback(FontSizeProperty, static (d, _) => ((TextBlock)d).ApplyFont());
        _ = RegisterPropertyChangedCallback(FontWeightProperty, static (d, _) => ((TextBlock)d).ApplyFont());
        _ = RegisterPropertyChangedCallback(FontFamilyProperty, static (d, _) => ((TextBlock)d).ApplyFont());
        _ = RegisterPropertyChangedCallback(FontStyleProperty, static (d, _) => ((TextBlock)d).ApplyFont());
    }

    /// <summary>Gets or sets the theme's text style. The default is the body style.</summary>
    public FontTypography FontTypography
    {
        get => (FontTypography)GetValue(FontTypographyProperty);
        set => SetValue(FontTypographyProperty, value);
    }

    /// <summary>Gets or sets the text's color role in the theme. The default is primary text.</summary>
    public TextColor Appearance
    {
        get => (TextColor)GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>Gets or sets the text. Setting it replaces the <see cref="Inlines"/>.</summary>
    public string Text
    {
        get => _text.Text;
        set
        {
            if (string.Equals((string)GetValue(TextProperty), value, StringComparison.Ordinal))
            {
                OnTextChanged(value);
                return;
            }

            SetValue(TextProperty, value);
        }
    }

    /// <summary>Gets the parts of the text, each with its own format.</summary>
    public virtual InlineCollection Inlines => _text.Inlines;

    /// <summary>Gets or sets how lines break when they are wider than the space.</summary>
    public TextWrapping TextWrapping
    {
        get => (TextWrapping)GetValue(TextWrappingProperty);
        set => SetValue(TextWrappingProperty, value);
    }

    /// <summary>Gets or sets how text ends when there is no space for all of it.</summary>
    public TextTrimming TextTrimming
    {
        get => (TextTrimming)GetValue(TextTrimmingProperty);
        set => SetValue(TextTrimmingProperty, value);
    }

    /// <summary>Gets or sets the horizontal position of each line.</summary>
    public TextAlignment TextAlignment
    {
        get => (TextAlignment)GetValue(TextAlignmentProperty);
        set => SetValue(TextAlignmentProperty, value);
    }

    /// <summary>Gets or sets the lines drawn under or through the text.</summary>
    public TextDecorations TextDecorations
    {
        get => (TextDecorations)GetValue(TextDecorationsProperty);
        set => SetValue(TextDecorationsProperty, value);
    }

    /// <summary>Gets or sets the height of each line. Zero uses the height of the font.</summary>
    public double LineHeight
    {
        get => (double)GetValue(LineHeightProperty);
        set => SetValue(LineHeightProperty, value);
    }

    /// <summary>Gets or sets how <see cref="LineHeight"/> sets the height of each line.</summary>
    public LineStackingStrategy LineStackingStrategy
    {
        get => (LineStackingStrategy)GetValue(LineStackingStrategyProperty);
        set => SetValue(LineStackingStrategyProperty, value);
    }

    /// <summary>Gets or sets the largest number of lines to show. Zero shows all lines.</summary>
    public int MaxLines
    {
        get => (int)GetValue(MaxLinesProperty);
        set => SetValue(MaxLinesProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can select and copy the text.</summary>
    public bool IsTextSelectionEnabled
    {
        get => (bool)GetValue(IsTextSelectionEnabledProperty);
        set => SetValue(IsTextSelectionEnabledProperty, value);
    }

    /// <summary>Gets the element that the template shows.</summary>
    protected virtual FrameworkElement TextElement => _text;

    /// <summary>Gets the text element that has the style of the typography.</summary>
    private protected Microsoft.UI.Xaml.Controls.TextBlock StyledText => _text;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_host is not null)
        {
            _host.Content = null;
        }

        _host = GetTemplateChild(PartTextHost) as ContentPresenter;
        if (_host is not null)
        {
            _host.Content = TextElement;
        }

        ApplyTypography();
        UpdateAppearanceState();
    }

    /// <summary>Shows new text. A derived class can turn the text into something else.</summary>
    /// <param name="text">The new text.</param>
    protected virtual void OnTextChanged(string text) => _text.Text = text;

    /// <summary>Sets the font of the text from the typography. A font property set on this control wins over the typography.</summary>
    protected virtual void ApplyFont()
    {
        CopyLocalValue(this, FontSizeProperty, _text, Microsoft.UI.Xaml.Controls.TextBlock.FontSizeProperty);
        CopyLocalValue(this, FontWeightProperty, _text, Microsoft.UI.Xaml.Controls.TextBlock.FontWeightProperty);
        CopyLocalValue(this, FontFamilyProperty, _text, Microsoft.UI.Xaml.Controls.TextBlock.FontFamilyProperty);
        CopyLocalValue(this, FontStyleProperty, _text, Microsoft.UI.Xaml.Controls.TextBlock.FontStyleProperty);
    }

    /// <summary>Copies a value that was set on one object to another object, or clears it there.</summary>
    /// <param name="source">The object to read.</param>
    /// <param name="sourceProperty">The property to read.</param>
    /// <param name="target">The object to change.</param>
    /// <param name="targetProperty">The property to change.</param>
    private protected static void CopyLocalValue(
        DependencyObject source,
        DependencyProperty sourceProperty,
        DependencyObject target,
        DependencyProperty targetProperty)
    {
        if (source.ReadLocalValue(sourceProperty) == DependencyProperty.UnsetValue)
        {
            target.ClearValue(targetProperty);
            return;
        }

        target.SetValue(targetProperty, source.GetValue(sourceProperty));
    }

    /// <summary>Applies the theme style of the typography, then the fonts set on this control.</summary>
    private void ApplyTypography()
    {
        // The default typography adds nothing, so the text takes the font of the elements around it.
        _text.Style =
            ReadLocalValue(FontTypographyProperty) != DependencyProperty.UnsetValue
            && ThemeResources.Find(this, FontTypography.ToResourceValue()) is Style style
                ? style
                : new(typeof(Microsoft.UI.Xaml.Controls.TextBlock));
        ApplyFont();
    }

    /// <summary>Moves to the visual state that colors the text.</summary>
    private void UpdateAppearanceState() => _ = VisualStateManager.GoToState(this, Appearance.ToString(), false);
}
