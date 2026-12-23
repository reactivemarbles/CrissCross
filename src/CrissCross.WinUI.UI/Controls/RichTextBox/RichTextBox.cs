// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Edits text with formats, and can show as plain text that the user can only select.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class RichTextBox : Microsoft.UI.Xaml.Controls.RichEditBox
{
    /// <summary>Identifies the <see cref="IsTextSelectionEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty IsTextSelectionEnabledProperty = DependencyProperty.Register(
        nameof(IsTextSelectionEnabled),
        typeof(bool),
        typeof(RichTextBox),
        new(false, static (d, e) => SelectableText.Apply((RichTextBox)d, IsReadOnlyProperty, "DefaultUiRichTextBoxTextSelectionEnabledControlTemplate", (bool)e.NewValue)));

    /// <summary>Initializes a new instance of the <see cref="RichTextBox"/> class.</summary>
    public RichTextBox() => DefaultStyleKey = typeof(RichTextBox);

    /// <summary>Gets or sets a value indicating whether the box shows as plain text that the user can select but not change.</summary>
    public bool IsTextSelectionEnabled
    {
        get => (bool)GetValue(IsTextSelectionEnabledProperty);
        set => SetValue(IsTextSelectionEnabledProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
