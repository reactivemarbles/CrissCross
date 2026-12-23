// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Draws a border, a background, or both, around one child element.</summary>
/// <seealso cref="Microsoft.UI.Xaml.Controls.Border" />
[ContentProperty(Name = nameof(Child))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class Border : Microsoft.UI.Xaml.Controls.Grid
{
    /// <summary>Identifies the <see cref="Child"/> dependency property.</summary>
    public static readonly DependencyProperty ChildProperty = DependencyProperty.Register(
        nameof(Child),
        typeof(UIElement),
        typeof(Border),
        new(null, static (d, e) => ((Border)d).ShowChild(e.OldValue as UIElement, e.NewValue as UIElement)));

    /// <summary>Gets or sets the element inside the border.</summary>
    public UIElement? Child
    {
        get => (UIElement?)GetValue(ChildProperty);
        set => SetValue(ChildProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Puts the new child in the place of the old one.</summary>
    /// <param name="oldChild">The element to take out.</param>
    /// <param name="newChild">The element to show.</param>
    private void ShowChild(UIElement? oldChild, UIElement? newChild)
    {
        if (oldChild is not null)
        {
            _ = Children.Remove(oldChild);
        }

        if (newChild is null)
        {
            return;
        }

        Children.Add(newChild);
    }
}
