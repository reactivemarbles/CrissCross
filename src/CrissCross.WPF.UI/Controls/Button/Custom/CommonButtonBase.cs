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
    /// <summary>Property for <see cref="FocusBorderThickness"/>.</summary>
    public static readonly DependencyProperty FocusBorderThicknessProperty = DependencyProperty.Register(
        nameof(FocusBorderThickness),
        typeof(Thickness),
        typeof(CommonButtonBase),
        new(new Thickness(2.0)));

    /// <summary>Property for <see cref="FocusBrush"/>.</summary>
    public static readonly DependencyProperty FocusBrushProperty = DependencyProperty.Register(
        nameof(FocusBrush),
        typeof(Brush),
        typeof(CommonButtonBase),
        new(Brushes.Orange));

    /// <summary>Property for <see cref="MinorBorderBrush1"/>.</summary>
    public static readonly DependencyProperty MinorBorderBrush1Property = DependencyProperty.Register(
        nameof(MinorBorderBrush1),
        typeof(Brush),
        typeof(CommonButtonBase),
        new(
            new LinearGradientBrush(SystemColors.ControlDarkDarkColor, SystemColors.ControlDarkDarkColor, 45)));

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

        if (IsEnabled)
        {
            border.Background = null;
        }
        else
        {
            border.Background = new SolidColorBrush(Color.FromArgb(0x55, 0, 0, 0));
        }
    }

    /// <summary>Clears the template outline when the button loads.</summary>
    /// <param name="sender">The button that loaded.</param>
    /// <param name="e">The load notification. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CommonButtonBase_Loaded(object sender, RoutedEventArgs e) => SetIndicatorBorderSize(0);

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
            border.BorderThickness = new(0);
            return;
        }

        if (!DoubleComparison.AreClose(size, 1D))
        {
            border.BorderThickness = FocusBorderThickness;
            return;
        }

        border.BorderThickness = GetFocusedBorderThickness();
        if (GetType() != typeof(BezelButton))
        {
            return;
        }

        border.Margin = DoubleComparison.AreClose(border.BorderThickness.Left, 1D) ? new(1) : new(0);
    }

    /// <summary>Calculates the focus outline from the configured border thickness.</summary>
    /// <returns>On each edge, the configured thickness minus 2 if it exceeds 2; otherwise, 1.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Thickness GetFocusedBorderThickness() => ButtonBorderGeometry.GetFocusThickness(FocusBorderThickness);

    /// <summary>Finds the template border that shows the outline and disabled shading.</summary>
    /// <returns>The named border, or null if the template has no matching border.</returns>
    private System.Windows.Controls.Border? UserHintBorder() => Template is null
        ? null
        : Template.FindName("PART_UserHintBorder", this) as System.Windows.Controls.Border;
}
