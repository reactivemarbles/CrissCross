// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Applies an embedded style to a toggle button and updates its outline for focus and hover.</summary>
/// <seealso cref="System.Windows.Controls.Primitives.ToggleButton" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class CommonToggleButtonBase : System.Windows.Controls.Primitives.ToggleButton
{
    /// <summary>Property for <see cref="CornerRadius1"/>.</summary>
    public static readonly DependencyProperty CornerRadius1Property = DependencyProperty.Register(
        nameof(CornerRadius1),
        typeof(CornerRadius),
        typeof(CommonToggleButtonBase),
        new(new CornerRadius(3.0)));

    /// <summary>Property for <see cref="CornerRadius2"/>.</summary>
    public static readonly DependencyProperty CornerRadius2Property = DependencyProperty.Register(
        nameof(CornerRadius2),
        typeof(CornerRadius),
        typeof(CommonToggleButtonBase),
        new(new CornerRadius(2.0)));

    /// <summary>Property for <see cref="FocusBorderThickness"/>.</summary>
    public static readonly DependencyProperty FocusBorderThicknessProperty = DependencyProperty.Register(
        nameof(FocusBorderThickness),
        typeof(Thickness),
        typeof(CommonToggleButtonBase),
        new(new Thickness(2.0)));

    /// <summary>Property for <see cref="FocusBrush"/>.</summary>
    public static readonly DependencyProperty FocusBrushProperty = DependencyProperty.Register(
        nameof(FocusBrush),
        typeof(Brush),
        typeof(CommonToggleButtonBase),
        new(Brushes.Orange));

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
        new(
            new LinearGradientBrush(SystemColors.ControlDarkDarkColor, SystemColors.ControlDarkDarkColor, 45)));

    /// <summary>Property for <see cref="MinorBorderThickness1"/>.</summary>
    public static readonly DependencyProperty MinorBorderThickness1Property = DependencyProperty.Register(
        nameof(MinorBorderThickness1),
        typeof(Thickness),
        typeof(CommonToggleButtonBase),
        new(new Thickness(0.0)));

    /// <summary>The inset subtracted from the configured focus border thickness.</summary>
    private const double FocusBorderInset = 2D;

    /// <summary>The border thickness used while the pointer hovers over the button.</summary>
    private const double HoverIndicatorBorderSize = 2D;

    /// <summary>Initializes a new instance of the <see cref="CommonToggleButtonBase"/> class.</summary>
    /// <param name="styleName">The manifest resource name of the style, without the .xaml extension.</param>
    /// <remarks>If the style loads, the button sets its content to "Checked" when it becomes checked.</remarks>
    protected CommonToggleButtonBase(string styleName)
    {
        try
        {
            var style = CommonToggleButtonBase.ControlStyle(styleName);
            if (style is null)
            {
                return;
            }

            Style = style;
        }
        catch (Exception exception)
        {
            _ = System.Windows.MessageBox.Show(
                exception.Message,
                exception.TargetSite?.ToString(),
                System.Windows.MessageBoxButton.OK,
                MessageBoxImage.Hand);
        }

        IsEnabledChanged += CommonButtonBase_IsEnabledChanged;
        Loaded += CommonToggleButtonBase_Loaded;
        Checked += static (sender, e) =>
        {
            if (sender is not CommonToggleButtonBase button || button.IsChecked is not bool isChecked)
            {
                return;
            }

            button.Content = isChecked ? "Checked" : "Unchecked";
        };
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

    /// <summary>Loads a toggle button style from an embedded XAML resource.</summary>
    /// <param name="styleName">The manifest resource name, without the .xaml extension.</param>
    /// <returns>The loaded style, or null if the resource is missing or cannot be loaded.</returns>
    /// <remarks>If loading throws an exception, the method shows the error in a message box.</remarks>
    protected static Style? ControlStyle(string styleName)
    {
        try
        {
            var manifestResourceStream = typeof(CommonToggleButtonBase).Module.Assembly.GetManifestResourceStream(
                $"{styleName}.xaml");
            if (manifestResourceStream is null)
            {
                return null;
            }

            var style = (Style)XamlReader.Load(manifestResourceStream);
            manifestResourceStream.Close();
            return style;
        }
        catch (Exception exception)
        {
            _ = System.Windows.MessageBox.Show(exception.ToString(), exception.TargetSite?.ToString());
            return null;
        }
    }

    /// <summary>Clears the focus outline after the base class handles focus loss.</summary>
    /// <param name="e">The routed event data for lost focus.</param>
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);
        SetIndicatorBorderSize(0.0);
    }

    /// <summary>Shows the hover outline when the pointer enters the button.</summary>
    /// <param name="e">The mouse-enter event data.</param>
    protected override void OnMouseEnter(MouseEventArgs e)
    {
        base.OnMouseEnter(e);
        SetIndicatorBorderSize(HoverIndicatorBorderSize);
    }

    /// <summary>Restores the focus outline if the button has focus, or clears the outline otherwise.</summary>
    /// <param name="e">The mouse-leave event data.</param>
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        SetIndicatorBorderSize(IsFocused ? 1.0 : 0.0);
    }

    /// <summary>Excludes the style when serializing the toggle button.</summary>
    /// <param name="dp">The dependency property to check.</param>
    /// <returns>False for the style property. For other properties, the base class decides.</returns>
    protected override bool ShouldSerializeProperty(DependencyProperty dp) => dp != StyleProperty && base.ShouldSerializeProperty(dp);

    /// <summary>Dims the button through its template border when it is disabled. Clears the dimming when enabled.</summary>
    /// <param name="sender">The button that raised the event.</param>
    /// <param name="e">The property change. The handler reads the enabled state from the button.</param>
    private void CommonButtonBase_IsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        _ = sender;
        _ = e;
        var border = UserHintBorder();

        if (border is null)
        {
            return;
        }

        border.Background = IsEnabled ? null : new SolidColorBrush(Color.FromArgb(0x55, 0, 0, 0));
    }

    /// <summary>Clears the template outline when the button loads.</summary>
    /// <param name="sender">The button that loaded.</param>
    /// <param name="e">The load notification. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CommonToggleButtonBase_Loaded(object sender, RoutedEventArgs e) => SetIndicatorBorderSize(0.0);

    /// <summary>Applies the outline for the given state if the template contains a hint border.</summary>
    /// <param name="size">Pass 0 to clear the outline, 1 for the focus outline, or another value for the hover outline.</param>
    private void SetIndicatorBorderSize(double size)
    {
        var border = UserHintBorder();

        if (border is null)
        {
            return;
        }

        if (size == 0)
        {
            border.BorderThickness = new(0.0);
            return;
        }

        if (!DoubleComparison.AreClose(size, 1D))
        {
            border.BorderThickness = FocusBorderThickness;
            return;
        }

        border.BorderThickness = GetFocusedBorderThickness();
        if (GetType() != typeof(BezelToggleButton))
        {
            return;
        }

        border.Margin = DoubleComparison.AreClose(border.BorderThickness.Left, 1D) ? new(1D) : new(0);
    }

    /// <summary>Calculates the focus outline from the configured border thickness.</summary>
    /// <returns>On each edge, the configured thickness minus 2 if it exceeds 2; otherwise, 1.</returns>
    private Thickness GetFocusedBorderThickness() =>
        new(
            FocusBorderThickness.Left <= FocusBorderInset ? 1 : (FocusBorderThickness.Left - FocusBorderInset),
            FocusBorderThickness.Top <= FocusBorderInset ? 1 : (FocusBorderThickness.Top - FocusBorderInset),
            FocusBorderThickness.Right <= FocusBorderInset ? 1 : (FocusBorderThickness.Right - FocusBorderInset),
            FocusBorderThickness.Bottom <= FocusBorderInset ? 1 : (FocusBorderThickness.Bottom - FocusBorderInset));

    /// <summary>Finds the template border that shows the outline and disabled shading.</summary>
    /// <returns>The named border, or null if the template has no matching border.</returns>
    private Border? UserHintBorder() => Template is null ? null : Template.FindName("PART_UserHintBorder", this) as Border;
}
