// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shared properties of the CommonToggleButtonBase control.</summary>
public partial class CommonToggleButtonBase
{
    /// <summary>Property for <see cref="CornerRadius1"/>.</summary>
    public static readonly DependencyProperty CornerRadius1Property;

    /// <summary>Property for <see cref="CornerRadius2"/>.</summary>
    public static readonly DependencyProperty CornerRadius2Property;

    /// <summary>Property for <see cref="GlareBrush"/>.</summary>
    public static readonly DependencyProperty GlareBrushProperty;

    /// <summary>Property for <see cref="MinorBorderThickness1"/>.</summary>
    public static readonly DependencyProperty MinorBorderThickness1Property;

    /// <summary>Property for <see cref="FocusBorderThickness"/>.</summary>
    public static readonly DependencyProperty FocusBorderThicknessProperty;

    /// <summary>Property for <see cref="FocusBrush"/>.</summary>
    public static readonly DependencyProperty FocusBrushProperty;

    /// <summary>Property for <see cref="MinorBorderBrush1"/>.</summary>
    public static readonly DependencyProperty MinorBorderBrush1Property;

    /// <summary>Initializes static members of the <see cref="CommonToggleButtonBase"/> class.</summary>
    static CommonToggleButtonBase()
    {
        var appearanceProperties = CreateAppearanceProperties();
        CornerRadius1Property = appearanceProperties.CornerRadius1;
        CornerRadius2Property = appearanceProperties.CornerRadius2;
        GlareBrushProperty = appearanceProperties.GlareBrush;
        MinorBorderThickness1Property = appearanceProperties.MinorBorderThickness1;
        FocusBorderThicknessProperty = appearanceProperties.FocusBorderThickness;
        FocusBrushProperty = appearanceProperties.FocusBrush;
        MinorBorderBrush1Property = appearanceProperties.MinorBorderBrush1;
    }

    /// <summary>Gets or sets the outer corner radii supplied to the toggle button style.</summary>
    /// <value>The radii in device-independent pixels. Each corner defaults to 3.</value>
    public CornerRadius CornerRadius1
    {
        get => (CornerRadius)GetValue(CornerRadius1Property);
        set => SetValue(CornerRadius1Property, value);
    }

    /// <summary>Gets or sets the inner corner radii supplied to the toggle button style.</summary>
    /// <value>The radii in device-independent pixels. Each corner defaults to 2.</value>
    public CornerRadius CornerRadius2
    {
        get => (CornerRadius)GetValue(CornerRadius2Property);
        set => SetValue(CornerRadius2Property, value);
    }

    /// <summary>Gets or sets the hover outline thickness that also sets the basis for the focus outline.</summary>
    /// <value>The thickness on each edge in device-independent pixels. Each edge defaults to 2.</value>
    public Thickness FocusBorderThickness
    {
        get => (Thickness)GetValue(FocusBorderThicknessProperty);
        set => SetValue(FocusBorderThicknessProperty, value);
    }

    /// <summary>Gets or sets the brush supplied to the style for the focus outline.</summary>
    /// <value>The focus brush. The default is orange.</value>
    public Brush FocusBrush
    {
        get => (Brush)GetValue(FocusBrushProperty);
        set => SetValue(FocusBrushProperty, value);
    }

    /// <summary>Gets or sets the brush supplied to the style for the glare highlight.</summary>
    /// <value>The highlight brush, or null if no brush is set.</value>
    public Brush GlareBrush
    {
        get => (Brush)GetValue(GlareBrushProperty);
        set => SetValue(GlareBrushProperty, value);
    }

    /// <summary>Gets or sets the brush supplied to the style for the inner border.</summary>
    /// <value>The default brush uses the system dark control color.</value>
    public Brush MinorBorderBrush1
    {
        get => (Brush)GetValue(MinorBorderBrush1Property);
        set => SetValue(MinorBorderBrush1Property, value);
    }

    /// <summary>Gets or sets the thickness supplied to the style for the inner border.</summary>
    /// <value>The thickness in device-independent pixels. The default is zero.</value>
    public Thickness MinorBorderThickness1
    {
        get => (Thickness)GetValue(MinorBorderThickness1Property);
        set => SetValue(MinorBorderThickness1Property, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
