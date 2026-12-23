// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using NativeTextBox = Microsoft.UI.Xaml.Controls.TextBox;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Displays and edits the selected color as hexadecimal text.</summary>
/// <seealso cref="PickerControlBase" />
[TemplatePart(Name = TextBoxPart, Type = typeof(NativeTextBox))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class HexColorTextBox : PickerControlBase
{
    /// <summary>Property for <see cref="ShowAlpha"/>.</summary>
    public static readonly DependencyProperty ShowAlphaProperty = DependencyProperty.Register(
        nameof(ShowAlpha),
        typeof(bool),
        typeof(HexColorTextBox),
        new(true, static (d, _) => ((HexColorTextBox)d).UpdateText()));

    /// <summary>The name of the text box in the template.</summary>
    private const string TextBoxPart = "PART_TextBox";

    /// <summary>Connects the text box and the color.</summary>
    private readonly HexTextEditor _editor;

    /// <summary>Initializes a new instance of the <see cref="HexColorTextBox"/> class.</summary>
    public HexColorTextBox()
    {
        DefaultStyleKey = typeof(HexColorTextBox);
        _editor = new(color => SelectedColor = color, isLive: false);
        _ = RegisterPropertyChangedCallback(SelectedColorProperty, static (d, _) => ((HexColorTextBox)d).UpdateText());
    }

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

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _editor.Attach(GetTemplateChild(TextBoxPart) as NativeTextBox, SelectedColor, ShowAlpha);
    }

    /// <summary>Shows the current color.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateText() => _editor.Update(SelectedColor, ShowAlpha);
}
