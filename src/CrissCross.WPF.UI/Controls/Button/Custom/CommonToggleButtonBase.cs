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

/// <summary>Represents CommonToggleButtonBase.</summary>
/// <seealso cref="System.Windows.Controls.Primitives.ToggleButton" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class CommonToggleButtonBase : System.Windows.Controls.Primitives.ToggleButton
{
    /// <summary>The corner radius1 property.</summary>
    public static readonly DependencyProperty CornerRadius1Property = DependencyProperty.Register(
        nameof(CornerRadius1),
        typeof(CornerRadius),
        typeof(CommonToggleButtonBase),
        new(new CornerRadius(3.0)));

    /// <summary>The corner radius2 property.</summary>
    public static readonly DependencyProperty CornerRadius2Property = DependencyProperty.Register(
        nameof(CornerRadius2),
        typeof(CornerRadius),
        typeof(CommonToggleButtonBase),
        new(new CornerRadius(2.0)));

    /// <summary>The focus border thickness property.</summary>
    public static readonly DependencyProperty FocusBorderThicknessProperty = DependencyProperty.Register(
        nameof(FocusBorderThickness),
        typeof(Thickness),
        typeof(CommonToggleButtonBase),
        new(new Thickness(2.0)));

    /// <summary>The focus brush property.</summary>
    public static readonly DependencyProperty FocusBrushProperty = DependencyProperty.Register(
        nameof(FocusBrush),
        typeof(Brush),
        typeof(CommonToggleButtonBase),
        new(Brushes.Orange));

    /// <summary>The glare brush property.</summary>
    public static readonly DependencyProperty GlareBrushProperty = DependencyProperty.Register(
        nameof(GlareBrush),
        typeof(Brush),
        typeof(CommonToggleButtonBase),
        new(null));

    /// <summary>The minor border brush1 property.</summary>
    public static readonly DependencyProperty MinorBorderBrush1Property = DependencyProperty.Register(
        nameof(MinorBorderBrush1),
        typeof(Brush),
        typeof(CommonToggleButtonBase),
        new(
            new LinearGradientBrush(SystemColors.ControlDarkDarkColor, SystemColors.ControlDarkDarkColor, 45)));

    /// <summary>The minor border thickness1 property.</summary>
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
    /// <param name="styleName">Name of the style.</param>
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

    /// <summary>Gets or sets the corner radius1.</summary>
    /// <value>
    /// The corner radius1.
    /// </value>
    public CornerRadius CornerRadius1
    {
        get => (CornerRadius)GetValue(CornerRadius1Property);
        set => SetValue(CornerRadius1Property, value);
    }

    /// <summary>Gets or sets the corner radius2.</summary>
    /// <value>
    /// The corner radius2.
    /// </value>
    public CornerRadius CornerRadius2
    {
        get => (CornerRadius)GetValue(CornerRadius2Property);
        set => SetValue(CornerRadius2Property, value);
    }

    /// <summary>Gets or sets the focus border thickness.</summary>
    /// <value>
    /// The focus border thickness.
    /// </value>
    public Thickness FocusBorderThickness
    {
        get => (Thickness)GetValue(FocusBorderThicknessProperty);
        set => SetValue(FocusBorderThicknessProperty, value);
    }

    /// <summary>Gets or sets the focus brush.</summary>
    /// <value>
    /// The focus brush.
    /// </value>
    public Brush FocusBrush
    {
        get => (Brush)GetValue(FocusBrushProperty);
        set => SetValue(FocusBrushProperty, value);
    }

    /// <summary>Gets or sets the glare brush.</summary>
    /// <value>
    /// The glare brush.
    /// </value>
    public Brush GlareBrush
    {
        get => (Brush)GetValue(GlareBrushProperty);
        set => SetValue(GlareBrushProperty, value);
    }

    /// <summary>Gets or sets the minor border brush1.</summary>
    /// <value>
    /// The minor border brush1.
    /// </value>
    public Brush MinorBorderBrush1
    {
        get => (Brush)GetValue(MinorBorderBrush1Property);
        set => SetValue(MinorBorderBrush1Property, value);
    }

    /// <summary>Gets or sets the minor border thickness1.</summary>
    /// <value>
    /// The minor border thickness1.
    /// </value>
    public Thickness MinorBorderThickness1
    {
        get => (Thickness)GetValue(MinorBorderThickness1Property);
        set => SetValue(MinorBorderThickness1Property, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Controls the style.</summary>
    /// <param name="styleName">Name of the style.</param>
    /// <returns>A Style.</returns>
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

    /// <summary>Raises the LostFocus routed event by using the event data that is provided.</summary>
    /// <param name="e">A <see cref="T:System.Windows.RoutedEventArgs" /> that contains event data. This event data must
    /// contain the identifier for the <see cref="E:System.Windows.UIElement.LostFocus" /> event.</param>
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);
        SetIndicatorBorderSize(0.0);
    }

    /// <summary>Provides class handling for the <see cref="P:System.Windows.Controls.Primitives.ButtonBase.ClickMode"
    /// /> routed event that occurs when the mouse enters this control.</summary>
    /// <param name="e">The event data for the <see cref="E:System.Windows.Input.Mouse.MouseEnter" /> event.</param>
    protected override void OnMouseEnter(MouseEventArgs e)
    {
        base.OnMouseEnter(e);
        SetIndicatorBorderSize(HoverIndicatorBorderSize);
    }

    /// <summary>Provides class handling for the <see cref="E:System.Windows.UIElement.MouseLeave" /> routed event that
    /// occurs when the mouse leaves an element.</summary>
    /// <param name="e">The event data for the <see cref="E:System.Windows.Input.Mouse.MouseLeave" /> event.</param>
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        SetIndicatorBorderSize(IsFocused ? 1.0 : 0.0);
    }

    /// <summary>Returns a value that indicates whether serialization processes should serialize the value for the
    /// provided dependency property.</summary>
    /// <param name="dp">The identifier for the dependency property that should be serialized.</param>
    /// <returns>
    /// true if the dependency property that is supplied should be value-serialized; otherwise, false.
    /// </returns>
    protected override bool ShouldSerializeProperty(DependencyProperty dp) => dp != StyleProperty && base.ShouldSerializeProperty(dp);

    /// <summary>Provides the CommonButtonBase_IsEnabledChanged member.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event arguments.</param>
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

    /// <summary>Provides the CommonToggleButtonBase_Loaded member.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CommonToggleButtonBase_Loaded(object sender, RoutedEventArgs e) => SetIndicatorBorderSize(0.0);

    /// <summary>Provides the SetIndicatorBorderSize member.</summary>
    /// <param name="size">The size value.</param>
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

    /// <summary>Gets the focused border thickness.</summary>
    /// <returns>The focused border thickness.</returns>
    private Thickness GetFocusedBorderThickness() =>
        new(
            FocusBorderThickness.Left <= FocusBorderInset ? 1 : (FocusBorderThickness.Left - FocusBorderInset),
            FocusBorderThickness.Top <= FocusBorderInset ? 1 : (FocusBorderThickness.Top - FocusBorderInset),
            FocusBorderThickness.Right <= FocusBorderInset ? 1 : (FocusBorderThickness.Right - FocusBorderInset),
            FocusBorderThickness.Bottom <= FocusBorderInset ? 1 : (FocusBorderThickness.Bottom - FocusBorderInset));

    /// <summary>Provides the UserHintBorder member.</summary>
    /// <returns>The result.</returns>
    private Border? UserHintBorder() => Template is null ? null : Template.FindName("PART_UserHintBorder", this) as Border;
}
