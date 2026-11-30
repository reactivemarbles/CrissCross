// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.Xaml.Behaviors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Behaviors;
#else
namespace CrissCross.WPF.UI.Behaviors;
#endif

/// <summary>Adds text selection and focus shortcuts to a text box.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class TextBoxFocusBehavior : Behavior<TextBox>
{
    /// <summary>Property for <see cref="SelectOnMouseClick"/>.</summary>
    public static readonly DependencyProperty SelectOnMouseClickProperty = DependencyProperty.Register(
        nameof(SelectOnMouseClick),
        typeof(bool),
        typeof(TextBoxFocusBehavior),
        new(true));

    /// <summary>Property for <see cref="ConfirmOnEnter"/>.</summary>
    public static readonly DependencyProperty ConfirmOnEnterProperty = DependencyProperty.Register(
        nameof(ConfirmOnEnter),
        typeof(bool),
        typeof(TextBoxFocusBehavior),
        new(true));

    /// <summary>Property for <see cref="DeselectOnFocusLoss"/>.</summary>
    public static readonly DependencyProperty DeselectOnFocusLossProperty = DependencyProperty.Register(
        nameof(DeselectOnFocusLoss),
        typeof(bool),
        typeof(TextBoxFocusBehavior),
        new(true));

    /// <summary>Gets or sets a value indicating whether a click selects all text. The default is true.</summary>
    /// <remarks>Pressing Tab to focus the text box selects all text even when this property is false.</remarks>
    public bool SelectOnMouseClick
    {
        get => (bool)GetValue(SelectOnMouseClickProperty);
        set => SetValue(SelectOnMouseClickProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether Enter ends editing by clearing keyboard focus. The default is true.</summary>
    public bool ConfirmOnEnter
    {
        get => (bool)GetValue(ConfirmOnEnterProperty);
        set => SetValue(ConfirmOnEnterProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the selection clears when focus leaves. The default is true.</summary>
    public bool DeselectOnFocusLoss
    {
        get => (bool)GetValue(DeselectOnFocusLossProperty);
        set => SetValue(DeselectOnFocusLossProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.GotKeyboardFocus += AssociatedObjectGotKeyboardFocus;
        AssociatedObject.GotMouseCapture += AssociatedObjectGotMouseCapture;
        AssociatedObject.LostFocus += AssociatedObject_LostFocus;
        AssociatedObject.PreviewMouseLeftButtonDown += AssociatedObjectPreviewMouseLeftButtonDown;
        AssociatedObject.KeyUp += AssociatedObject_KeyUp;
    }

    /// <inheritdoc />
    protected override void OnDetaching()
    {
        base.OnDetaching();
        AssociatedObject.GotKeyboardFocus -= AssociatedObjectGotKeyboardFocus;
        AssociatedObject.GotMouseCapture -= AssociatedObjectGotMouseCapture;
        AssociatedObject.LostFocus -= AssociatedObject_LostFocus;
        AssociatedObject.PreviewMouseLeftButtonDown -= AssociatedObjectPreviewMouseLeftButtonDown;
        AssociatedObject.KeyUp -= AssociatedObject_KeyUp;
    }

    /// <summary>Leaves the text box when Enter is released and confirmation is enabled.</summary>
    /// <param name="sender">The text box that raised the event.</param>
    /// <param name="e">The key release data used to check for Enter.</param>
    private void AssociatedObject_KeyUp(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || !ConfirmOnEnter)
        {
            return;
        }

        RemoveFocus();
    }

    /// <summary>Sets logical focus to the nearest focusable parent and clears keyboard focus.</summary>
    private void RemoveFocus()
    {
        var scope = FocusManager.GetFocusScope(AssociatedObject);
        var parent = (FrameworkElement)AssociatedObject.Parent;

        while (parent is IInputElement element && !element.Focusable)
        {
            parent = (FrameworkElement)parent.Parent;
        }

        FocusManager.SetFocusedElement(scope, parent);
        Keyboard.ClearFocus();
    }

    /// <summary>Selects all text on keyboard focus when click selection is enabled or Tab is pressed.</summary>
    /// <param name="sender">The text box that gained keyboard focus.</param>
    /// <param name="e">The focus change data used to test whether Tab is down.</param>
    private void AssociatedObjectGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (!SelectOnMouseClick && !e.KeyboardDevice.IsKeyDown(Key.Tab))
        {
            return;
        }

        AssociatedObject.SelectAll();
    }

    /// <summary>Selects all text on mouse capture if click selection is enabled.</summary>
    /// <param name="sender">The text box that captured the mouse.</param>
    /// <param name="e">The capture notification. The handler does not use it.</param>
    private void AssociatedObjectGotMouseCapture(object sender, MouseEventArgs e)
    {
        if (!SelectOnMouseClick)
        {
            return;
        }

        AssociatedObject.SelectAll();
    }

    /// <summary>Clears the selection and moves the caret to the start when focus leaves, if enabled.</summary>
    /// <param name="sender">The text box that lost focus.</param>
    /// <param name="e">The focus notification. The handler does not use it.</param>
    private void AssociatedObject_LostFocus(object sender, RoutedEventArgs e)
    {
        if (!DeselectOnFocusLoss)
        {
            return;
        }

        AssociatedObject.Select(0, 0);
    }

    /// <summary>Focuses the text box on the first left click and handles the event when click selection is enabled.</summary>
    /// <param name="sender">The text box that received the click.</param>
    /// <param name="e">The click event marked handled if the text box did not have keyboard focus.</param>
    private void AssociatedObjectPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!SelectOnMouseClick)
        {
            return;
        }

        if (AssociatedObject.IsKeyboardFocusWithin)
        {
            return;
        }

        _ = AssociatedObject.Focus();
        e.Handled = true;
    }
}
