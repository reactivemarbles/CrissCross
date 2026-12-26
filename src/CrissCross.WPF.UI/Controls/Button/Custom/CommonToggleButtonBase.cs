// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Applies an embedded style to a toggle button and updates its outline for focus and hover.</summary>
/// <seealso cref="System.Windows.Controls.Primitives.ToggleButton" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class CommonToggleButtonBase : System.Windows.Controls.Primitives.ToggleButton
{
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

    /// <summary>Property for <see cref="MinorBorderBrush1"/>.</summary>
    public static readonly DependencyProperty MinorBorderBrush1Property = DependencyProperty.Register(
        nameof(MinorBorderBrush1),
        typeof(Brush),
        typeof(CommonToggleButtonBase),
        new(
            new LinearGradientBrush(SystemColors.ControlDarkDarkColor, SystemColors.ControlDarkDarkColor, 45)));

    /// <summary>The border thickness used while the pointer hovers over the button.</summary>
    private const double HoverIndicatorBorderSize = 2D;

    /// <summary>Initializes a new instance of the <see cref="CommonToggleButtonBase"/> class.</summary>
    /// <param name="styleName">The manifest resource name of the style, without the .xaml extension.</param>
    /// <remarks>If the style loads, the button sets its content to "Checked" when it becomes checked.</remarks>
    protected CommonToggleButtonBase(string styleName)
    {
        if (ControlStyle(styleName) is not { } style)
        {
            return;
        }

        Style = style;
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

    /// <summary>Loads a toggle button style from an embedded XAML resource.</summary>
    /// <param name="styleName">The manifest resource name, without the .xaml extension.</param>
    /// <returns>The loaded style, or null if the resource is missing or cannot be loaded.</returns>
    /// <remarks>A style that cannot be read is written to the trace output.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static Style? ControlStyle(string styleName) => EmbeddedButtonStyle.Load(styleName);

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
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CommonButtonBase_IsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e) => ButtonOutline.UpdateEnabled(this);

    /// <summary>Clears the template outline when the button loads.</summary>
    /// <param name="sender">The button that loaded.</param>
    /// <param name="e">The load notification. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CommonToggleButtonBase_Loaded(object sender, RoutedEventArgs e) => SetIndicatorBorderSize(0.0);

    /// <summary>Applies the outline for the given state if the template contains a hint border.</summary>
    /// <param name="size">Pass 0 to clear the outline, 1 for the focus outline, or another value for the hover outline.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetIndicatorBorderSize(double size) => ButtonOutline.Update(this, size, FocusBorderThickness, GetType() == typeof(BezelToggleButton));
}
