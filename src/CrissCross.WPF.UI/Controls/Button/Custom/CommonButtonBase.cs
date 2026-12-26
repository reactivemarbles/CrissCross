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

/// <summary>Applies an embedded style to a button and updates the border for focus, hover and disabled states.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class CommonButtonBase : System.Windows.Controls.Button
{
    /// <summary>The border thickness used while the pointer hovers over the button.</summary>
    private const double HoverIndicatorBorderSize = 2D;

    // Methods
    /// <summary>Initializes a new instance of the <see cref="CommonButtonBase"/> class.</summary>
    /// <param name="styleName">The manifest resource name of the style, without the .xaml extension.</param>
    /// <remarks>If the style cannot be loaded, the button does not attach its load and enabled-state handlers.</remarks>
    protected CommonButtonBase(string styleName)
    {
        if (ControlStyle(styleName) is not { } style)
        {
            return;
        }

        Style = style;
        IsEnabledChanged += CommonButtonBase_IsEnabledChanged;
        Loaded += CommonButtonBase_Loaded;
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Loads a button style from an embedded XAML resource.</summary>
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
        SetIndicatorBorderSize(0);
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
        if (IsFocused)
        {
            SetIndicatorBorderSize(1);
        }
        else
        {
            SetIndicatorBorderSize(0);
        }
    }

    /// <summary>Excludes the style when serializing the button.</summary>
    /// <param name="dp">The dependency property to check.</param>
    /// <returns>False for the style property. For other properties, the base class decides.</returns>
    protected override bool ShouldSerializeProperty(DependencyProperty dp) => dp != StyleProperty && base.ShouldSerializeProperty(dp);

    /// <summary>Creates the property registrations with WPF brush defaults.</summary>
    /// <returns>The appearance properties owned by this button type.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ButtonAppearanceProperties CreateAppearanceProperties() => ButtonAppearanceProperties.CreateWithSystemBrushes(typeof(CommonButtonBase));

    /// <summary>Dims the button through its template border when it is disabled. Clears the dimming when enabled.</summary>
    /// <param name="sender">The button that raised the event.</param>
    /// <param name="e">The property change. The handler reads the enabled state from the button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CommonButtonBase_IsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e) => ButtonOutline.UpdateEnabled(this);

    /// <summary>Clears the template outline when the button loads.</summary>
    /// <param name="sender">The button that loaded.</param>
    /// <param name="e">The load notification. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CommonButtonBase_Loaded(object sender, RoutedEventArgs e) => SetIndicatorBorderSize(0);

    /// <summary>Applies the outline for the given state if the template contains a hint border.</summary>
    /// <param name="size">Pass 0 to clear the outline, 1 for the focus outline, or another value for the hover outline.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetIndicatorBorderSize(double size) => ButtonOutline.Update(this, size, FocusBorderThickness, GetType() == typeof(BezelButton));
}
