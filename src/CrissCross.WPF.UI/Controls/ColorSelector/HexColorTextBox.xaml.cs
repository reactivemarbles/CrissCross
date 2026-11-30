// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Displays and edits the selected color as hexadecimal text.</summary>
/// <seealso cref="PickerControlBase" />
/// <seealso cref="System.Windows.Markup.IComponentConnector" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class HexColorTextBox : PickerControlBase
{
    /// <summary>Property for <see cref="ShowAlpha"/>.</summary>
    public static readonly DependencyProperty ShowAlphaProperty = DependencyProperty.Register(
        nameof(ShowAlpha),
        typeof(bool),
        typeof(HexColorTextBox),
        new(true));

    /// <summary>Initializes a new instance of the <see cref="HexColorTextBox"/> class.</summary>
    public HexColorTextBox() => InitializeComponent();

    /// <summary>Gets or sets a value indicating whether the hexadecimal text includes the alpha channel.</summary>
    /// <value>True to include the color's opacity; otherwise, false. The default is true.</value>
    public bool ShowAlpha
    {
        get => (bool)GetValue(ShowAlphaProperty);
        set => SetValue(ShowAlphaProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Refreshes the displayed text when the converter changes whether it includes the alpha channel.</summary>
    /// <param name="sender">The converter bound to the text box.</param>
    /// <param name="e">The alpha setting change notification. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void ColorToHexConverter_OnShowAlphaChange(object sender, EventArgs e) =>
        textbox.GetBindingExpression(System.Windows.Controls.TextBox.TextProperty).UpdateTarget();
}
