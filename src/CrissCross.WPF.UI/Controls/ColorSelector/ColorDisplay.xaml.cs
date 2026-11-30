// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Shows the selected and secondary colors, with an optional hint color the user can apply.</summary>
/// <seealso cref="DualPickerControlBase" />
/// <seealso cref="System.Windows.Markup.IComponentConnector" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ColorDisplay : DualPickerControlBase
{
    /// <summary>Property for <see cref="CornerRadius"/>.</summary>
    public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
        nameof(CornerRadius),
        typeof(double),
        typeof(ColorDisplay),
        new(0D));

    /// <summary>Initializes a new instance of the <see cref="ColorDisplay"/> class.</summary>
    public ColorDisplay() => InitializeComponent();

    /// <summary>Gets or sets the radius used to round each corner.</summary>
    /// <value>The radius in device-independent pixels. The default gives square corners.</value>
    public double CornerRadius
    {
        get => (double)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Exchanges the main and secondary color states when the swap button is clicked.</summary>
    /// <param name="sender">The swap button.</param>
    /// <param name="e">The click notification. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void SwapButton_Click(object sender, RoutedEventArgs e) => SwapColors();

    /// <summary>Copies the hint color state to the main color when the hint swatch is pressed.</summary>
    /// <param name="sender">The hint swatch.</param>
    /// <param name="e">The left mouse button notification. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void HintColor_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e) => SetMainColorFromHintColor();
}
