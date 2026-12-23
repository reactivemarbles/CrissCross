// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;
using NativeTextBox = Microsoft.UI.Xaml.Controls.TextBox;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Behaviors;
#else
namespace CrissCross.WinUI.UI.Behaviors;
#endif

/// <summary>Adds text selection and focus shortcuts to a text box.</summary>
/// <remarks>Set the attached <c>TextBoxFocusBehavior.Behavior</c> property of a text box to an instance. Use one instance for each text box.</remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class TextBoxFocusBehavior : DependencyObject
{
    /// <summary>Identifies the attached property that adds a behavior to a text box.</summary>
    public static readonly DependencyProperty BehaviorProperty = DependencyProperty.RegisterAttached(
        "Behavior",
        typeof(TextBoxFocusBehavior),
        typeof(TextBoxFocusBehavior),
        new(null, OnBehaviorChanged));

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

    /// <summary>Handles the end of a click, which the text box itself marks as handled.</summary>
    private readonly PointerEventHandler _pointerReleased;

    /// <summary>The text box that uses the behavior.</summary>
    private NativeTextBox? _textBox;

    /// <summary>Whether the current click gave focus to the text box, so that its end selects the text.</summary>
    private bool _isFocusClick;

    /// <summary>Initializes a new instance of the <see cref="TextBoxFocusBehavior"/> class.</summary>
    public TextBoxFocusBehavior() => _pointerReleased = OnPointerReleased;

    /// <summary>Gets or sets a value indicating whether a click selects all text. The default is true.</summary>
    /// <remarks>Focus from the keyboard selects all text even when this property is false.</remarks>
    public bool SelectOnMouseClick
    {
        get => (bool)GetValue(SelectOnMouseClickProperty);
        set => SetValue(SelectOnMouseClickProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether Enter ends editing by moving focus away. The default is true.</summary>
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

    /// <summary>Gets the behavior of a text box.</summary>
    /// <param name="textBox">The text box to read.</param>
    /// <returns>The behavior, or <see langword="null"/> when the text box has none.</returns>
    public static TextBoxFocusBehavior? GetBehavior(NativeTextBox textBox)
    {
        ArgumentExceptionHelper.ThrowIfNull(textBox);

        return (TextBoxFocusBehavior?)textBox.GetValue(BehaviorProperty);
    }

    /// <summary>Adds a behavior to a text box, in place of the current one.</summary>
    /// <param name="textBox">The text box to change.</param>
    /// <param name="value">The behavior, or <see langword="null"/> to remove it.</param>
    public static void SetBehavior(NativeTextBox textBox, TextBoxFocusBehavior? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(textBox);

        textBox.SetValue(BehaviorProperty, value);
    }

    /// <summary>Decides whether new focus selects all text at once.</summary>
    /// <param name="focus">How the text box received focus.</param>
    /// <param name="selectOnClick">Whether clicks select the text.</param>
    /// <returns><see langword="true"/> for keyboard focus, and for any focus when clicks select the text.</returns>
    internal static bool SelectsOnFocus(FocusState focus, bool selectOnClick) => selectOnClick || focus == FocusState.Keyboard;

    /// <summary>Detaches the old behavior and attaches the new one.</summary>
    /// <param name="d">The text box.</param>
    /// <param name="e">The old and new behaviors.</param>
    private static void OnBehaviorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        (e.OldValue as TextBoxFocusBehavior)?.Detach();
        if (d is NativeTextBox textBox)
        {
            (e.NewValue as TextBoxFocusBehavior)?.Attach(textBox);
        }
    }

    /// <summary>Starts to follow a text box.</summary>
    /// <param name="textBox">The text box.</param>
    private void Attach(NativeTextBox textBox)
    {
        Detach();
        _textBox = textBox;
        textBox.GotFocus += OnGotFocus;
        textBox.LostFocus += OnLostFocus;
        textBox.KeyUp += OnKeyUp;
        textBox.AddHandler(UIElement.PointerReleasedEvent, _pointerReleased, true);
    }

    /// <summary>Stops following the text box.</summary>
    private void Detach()
    {
        if (_textBox is not { } textBox)
        {
            return;
        }

        textBox.GotFocus -= OnGotFocus;
        textBox.LostFocus -= OnLostFocus;
        textBox.KeyUp -= OnKeyUp;
        textBox.RemoveHandler(UIElement.PointerReleasedEvent, _pointerReleased);
        _textBox = null;
    }

    /// <summary>Selects all text when the text box receives focus.</summary>
    /// <param name="sender">The text box.</param>
    /// <param name="e">The focus notification. The handler does not use it.</param>
    private void OnGotFocus(object sender, RoutedEventArgs e)
    {
        if (_textBox is not { } textBox || !SelectsOnFocus(textBox.FocusState, SelectOnMouseClick))
        {
            return;
        }

        // The same click places the caret after this event, so the selection repeats when the click ends.
        _isFocusClick = textBox.FocusState == FocusState.Pointer;
        textBox.SelectAll();
    }

    /// <summary>Selects all text after the click that gave focus, unless the user dragged over a part of it.</summary>
    /// <param name="sender">The text box.</param>
    /// <param name="e">The pointer data. The handler does not use it.</param>
    private void OnPointerReleased(object sender, PointerRoutedEventArgs e)
    {
        if (!_isFocusClick)
        {
            return;
        }

        _isFocusClick = false;
        if (_textBox is not { SelectionLength: 0 } textBox)
        {
            return;
        }

        textBox.SelectAll();
    }

    /// <summary>Clears the selection and moves the caret to the start when focus leaves, if enabled.</summary>
    /// <param name="sender">The text box.</param>
    /// <param name="e">The focus notification. The handler does not use it.</param>
    private void OnLostFocus(object sender, RoutedEventArgs e)
    {
        _isFocusClick = false;
        if (!DeselectOnFocusLoss)
        {
            return;
        }

        _textBox?.Select(0, 0);
    }

    /// <summary>Leaves the text box when Enter is released and confirmation is enabled.</summary>
    /// <param name="sender">The text box.</param>
    /// <param name="e">The key release data used to check for Enter.</param>
    private void OnKeyUp(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Enter || !ConfirmOnEnter)
        {
            return;
        }

        RemoveFocus();
    }

    /// <summary>Moves focus to the nearest parent that accepts it, or else to the next control.</summary>
    private void RemoveFocus()
    {
        if (_textBox is not { XamlRoot.Content: { } root } textBox)
        {
            return;
        }

        for (var parent = VisualTreeHelper.GetParent(textBox); parent is not null; parent = VisualTreeHelper.GetParent(parent))
        {
            if (parent is Control { IsTabStop: true } control && control.Focus(FocusState.Programmatic))
            {
                return;
            }
        }

        _ = FocusManager.TryMoveFocus(FocusNavigationDirection.Next, new FindNextElementOptions { SearchRoot = root });
    }
}
