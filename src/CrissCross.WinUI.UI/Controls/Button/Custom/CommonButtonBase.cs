// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A button that draws an outline while the pointer is over it or it has focus.</summary>
[TemplatePart(Name = IndicatorBorder.PartName, Type = typeof(Microsoft.UI.Xaml.Controls.Border))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class CommonButtonBase : Microsoft.UI.Xaml.Controls.Button
{
    /// <summary>Property for <see cref="FocusBorderThickness"/>.</summary>
    public static readonly DependencyProperty FocusBorderThicknessProperty = DependencyProperty.Register(
        nameof(FocusBorderThickness),
        typeof(Thickness),
        typeof(CommonButtonBase),
        new(new Thickness(2D), static (d, _) => ((CommonButtonBase)d).UpdateIndicator()));

    /// <summary>Property for <see cref="FocusBrush"/>.</summary>
    public static readonly DependencyProperty FocusBrushProperty = DependencyProperty.Register(
        nameof(FocusBrush),
        typeof(Brush),
        typeof(CommonButtonBase),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.Orange)));

    /// <summary>Property for <see cref="MinorBorderBrush1"/>.</summary>
    public static readonly DependencyProperty MinorBorderBrush1Property = DependencyProperty.Register(
        nameof(MinorBorderBrush1),
        typeof(Brush),
        typeof(CommonButtonBase),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.DimGray)));

    /// <summary>The template border that shows the outline.</summary>
    private Microsoft.UI.Xaml.Controls.Border? _indicator;

    /// <summary>Whether the pointer is over the button.</summary>
    private bool _isPointerOver;

    /// <summary>Initializes a new instance of the <see cref="CommonButtonBase"/> class.</summary>
    protected CommonButtonBase() { }

    /// <summary>Initializes a new instance of the <see cref="CommonButtonBase"/> class.</summary>
    /// <param name="styleName">The key of a style in the application resources or in this library.</param>
    protected CommonButtonBase(string styleName)
        : this()
    {
        if (ControlStyle(styleName) is not { } style)
        {
            return;
        }

        Style = style;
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
