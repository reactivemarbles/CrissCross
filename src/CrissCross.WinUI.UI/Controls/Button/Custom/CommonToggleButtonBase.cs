// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A toggle button that draws an outline while the pointer is over it or it has focus.</summary>
[TemplatePart(Name = IndicatorBorder.PartName, Type = typeof(Microsoft.UI.Xaml.Controls.Border))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class CommonToggleButtonBase : Microsoft.UI.Xaml.Controls.Primitives.ToggleButton
{
    /// <summary>Property for <see cref="CornerRadius1"/>.</summary>
    public static readonly DependencyProperty CornerRadius1Property = DependencyProperty.Register(
        nameof(CornerRadius1),
        typeof(CornerRadius),
        typeof(CommonToggleButtonBase),
        new(new CornerRadius(3D)));

    /// <summary>Property for <see cref="CornerRadius2"/>.</summary>
    public static readonly DependencyProperty CornerRadius2Property = DependencyProperty.Register(
        nameof(CornerRadius2),
        typeof(CornerRadius),
        typeof(CommonToggleButtonBase),
        new(new CornerRadius(2D)));

    /// <summary>Property for <see cref="FocusBorderThickness"/>.</summary>
    public static readonly DependencyProperty FocusBorderThicknessProperty = DependencyProperty.Register(
        nameof(FocusBorderThickness),
        typeof(Thickness),
        typeof(CommonToggleButtonBase),
        new(new Thickness(2D), static (d, _) => ((CommonToggleButtonBase)d).UpdateIndicator()));

    /// <summary>Property for <see cref="FocusBrush"/>.</summary>
    public static readonly DependencyProperty FocusBrushProperty = DependencyProperty.Register(
        nameof(FocusBrush),
        typeof(Brush),
        typeof(CommonToggleButtonBase),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.Orange)));

    /// <summary>Property for <see cref="GlareBrush"/>.</summary>
    public static readonly DependencyProperty GlareBrushProperty = DependencyProperty.Register(
        nameof(GlareBrush),
        typeof(Brush),
        typeof(CommonToggleButtonBase),
        new(null));

    /// <summary>Property for <see cref="MinorBorderBrush1"/>.</summary>
    public static readonly DependencyProperty MinorBorderBrush1Property = DependencyProperty.Register(
        nameof(MinorBorderBrush1),
        typeof(Brush),
        typeof(CommonToggleButtonBase),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.DimGray)));

    /// <summary>Property for <see cref="MinorBorderThickness1"/>.</summary>
    public static readonly DependencyProperty MinorBorderThickness1Property = DependencyProperty.Register(
        nameof(MinorBorderThickness1),
        typeof(Thickness),
        typeof(CommonToggleButtonBase),
        new(new Thickness(0D)));

    /// <summary>The template border that shows the outline.</summary>
    private Microsoft.UI.Xaml.Controls.Border? _indicator;

    /// <summary>Whether the pointer is over the button.</summary>
    private bool _isPointerOver;

    /// <summary>Initializes a new instance of the <see cref="CommonToggleButtonBase"/> class.</summary>
    protected CommonToggleButtonBase() { }

    /// <summary>Initializes a new instance of the <see cref="CommonToggleButtonBase"/> class.</summary>
    /// <param name="styleName">The key of a style in the application resources or in this library.</param>
    protected CommonToggleButtonBase(string styleName)
        : this()
    {
        if (ControlStyle(styleName) is not { } style)
        {
            return;
        }

        Style = style;
    }

    /// <summary>Gets or sets the outer corner radii supplied to the button style.</summary>
    /// <value>The radii in effective pixels. Each corner defaults to 3.</value>
    public CornerRadius CornerRadius1
    {
        get => (CornerRadius)GetValue(CornerRadius1Property);
        set => SetValue(CornerRadius1Property, value);
    }

    /// <summary>Gets or sets the inner corner radii supplied to the button style.</summary>
    /// <value>The radii in effective pixels. Each corner defaults to 2.</value>
    public CornerRadius CornerRadius2
    {
        get => (CornerRadius)GetValue(CornerRadius2Property);
        set => SetValue(CornerRadius2Property, value);
    }

    /// <summary>Gets or sets the hover outline thickness that also sets the basis for the focus outline.</summary>
    /// <value>The thickness on each edge in effective pixels. Each edge defaults to 2.</value>
    public Thickness FocusBorderThickness
    {
        get => (Thickness)GetValue(FocusBorderThicknessProperty);
        set => SetValue(FocusBorderThicknessProperty, value);
    }

    /// <summary>Gets or sets the brush of the hover and focus outline.</summary>
    /// <value>The outline brush. The default is orange.</value>
    public Brush FocusBrush
    {
        get => (Brush)GetValue(FocusBrushProperty);
        set => SetValue(FocusBrushProperty, value);
    }

    /// <summary>Gets or sets the brush of the glare highlight.</summary>
    /// <value>The highlight brush, or null if no brush is set.</value>
    public Brush GlareBrush
    {
        get => (Brush)GetValue(GlareBrushProperty);
        set => SetValue(GlareBrushProperty, value);
    }

    /// <summary>Gets or sets the brush of the inner border.</summary>
    /// <value>The inner brush. The default is dark gray.</value>
    public Brush MinorBorderBrush1
    {
        get => (Brush)GetValue(MinorBorderBrush1Property);
        set => SetValue(MinorBorderBrush1Property, value);
    }

    /// <summary>Gets or sets the thickness of the inner border.</summary>
    /// <value>The thickness in effective pixels. The default is zero.</value>
    public Thickness MinorBorderThickness1
    {
        get => (Thickness)GetValue(MinorBorderThickness1Property);
        set => SetValue(MinorBorderThickness1Property, value);
    }

    /// <summary>Gets a value indicating whether a thin focus outline moves inside the edge of the button.</summary>
    private protected virtual bool IsIndicatorInset => false;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Finds a button style by its key.</summary>
    /// <param name="styleName">The resource key.</param>
    /// <returns>The style, or null if no dictionary has a style with the key.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static Style? ControlStyle(string styleName) => ThemeResources.FindStyle(styleName);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _indicator = GetTemplateChild(IndicatorBorder.PartName) as Microsoft.UI.Xaml.Controls.Border;
        UpdateIndicator();
    }

    /// <summary>Shows the focus outline.</summary>
    /// <param name="e">The focus event data.</param>
    protected override void OnGotFocus(RoutedEventArgs e)
    {
        base.OnGotFocus(e);
        UpdateIndicator();
    }

    /// <summary>Clears the focus outline.</summary>
    /// <param name="e">The focus event data.</param>
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);
        UpdateIndicator();
    }

    /// <summary>Shows the hover outline when the pointer enters the button.</summary>
    /// <param name="e">The pointer event data.</param>
    protected override void OnPointerEntered(PointerRoutedEventArgs e)
    {
        base.OnPointerEntered(e);
        _isPointerOver = true;
        UpdateIndicator();
    }

    /// <summary>Restores the focus outline if the button has focus, or clears the outline otherwise.</summary>
    /// <param name="e">The pointer event data.</param>
    protected override void OnPointerExited(PointerRoutedEventArgs e)
    {
        base.OnPointerExited(e);
        _isPointerOver = false;
        UpdateIndicator();
    }

    /// <summary>Applies the outline for the pointer and focus state.</summary>
    private void UpdateIndicator()
    {
        if (_indicator is null)
        {
            return;
        }

        IndicatorBorder.Update(_indicator, _isPointerOver, FocusState != FocusState.Unfocused, FocusBorderThickness, IsIndicatorInset);
    }
}
