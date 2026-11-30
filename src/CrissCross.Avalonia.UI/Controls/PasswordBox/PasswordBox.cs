// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using Avalonia;
using AvaloniaInteractivity = global::Avalonia.Interactivity;
using RoutedEventArgs = global::Avalonia.Interactivity.RoutedEventArgs;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// A text box for passwords. The text shows mask characters, or the plain password when <see cref="IsPasswordRevealed"/> is <see langword="true"/>.
/// <see cref="Password"/> always holds the plain password.
/// </summary>
[System.Diagnostics.DebuggerDisplay("PasswordBox: {Password}")]
public class PasswordBox : TextBox
{
    /// <summary>Property for <see cref="Password"/>.</summary>
    public static readonly StyledProperty<string> PasswordProperty = AvaloniaProperty.Register<PasswordBox, string>(
        nameof(Password),
        string.Empty);

    /// <summary>Property for <see cref="PasswordChar"/>.</summary>
    public static new readonly StyledProperty<char> PasswordCharProperty = AvaloniaProperty.Register<PasswordBox, char>(
        nameof(PasswordChar),
        '�');

    /// <summary>Property for <see cref="IsPasswordRevealed"/>.</summary>
    public static readonly StyledProperty<bool> IsPasswordRevealedProperty = AvaloniaProperty.Register<
        PasswordBox,
        bool
    >(nameof(IsPasswordRevealed), false);

    /// <summary>Property for <see cref="RevealButtonEnabled"/>.</summary>
    public static readonly StyledProperty<bool> RevealButtonEnabledProperty = AvaloniaProperty.Register<
        PasswordBox,
        bool
    >(nameof(RevealButtonEnabled), true);

    /// <summary>Property for RevealPassword (alias for IsPasswordRevealed for XAML compatibility).</summary>
    public static new readonly StyledProperty<bool> RevealPasswordProperty = AvaloniaProperty.Register<
        PasswordBox,
        bool
    >(nameof(RevealPassword), false);

    /// <summary>Event for "Password has changed".</summary>
    public static readonly AvaloniaInteractivity.RoutedEvent<RoutedEventArgs> PasswordChangedEvent =
        AvaloniaInteractivity.RoutedEvent.Register<PasswordBox, RoutedEventArgs>(
            nameof(PasswordChanged),
            AvaloniaInteractivity.RoutingStrategies.Bubble);

    /// <summary>Works out the new password from the edited masked text.</summary>
    private readonly PasswordHelper _passwordHelper;

    /// <summary>Whether the control is changing its own text or password, so that further updates are skipped.</summary>
    private bool _lockUpdatingContents;

    /// <summary>Initializes a new instance of the <see cref="PasswordBox"/> class.</summary>
    public PasswordBox()
    {
        _lockUpdatingContents = false;
        _passwordHelper = new();
    }

    /// <summary>Occurs when the control synchronizes the password and the text after a change.</summary>
    public event EventHandler<AvaloniaInteractivity.RoutedEventArgs>? PasswordChanged
    {
        add => AddHandler(PasswordChangedEvent, value);
        remove => RemoveHandler(PasswordChangedEvent, value);
    }

    /// <summary>Gets or sets the plain, unmasked password. The default is an empty string.</summary>
    public string Password
    {
        get => GetValue(PasswordProperty);
        set => SetValue(PasswordProperty, value);
    }

    /// <summary>Gets or sets the character used to mask the password.</summary>
    public new char PasswordChar
    {
        get => GetValue(PasswordCharProperty);
        set => SetValue(PasswordCharProperty, value);
    }

    /// <summary>Gets a value indicating whether the password is shown as plain text. The default is <see langword="false"/>.</summary>
    public bool IsPasswordRevealed
    {
        get => GetValue(IsPasswordRevealedProperty);
        private set => SetValue(IsPasswordRevealedProperty, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether to reveal the password. Use this property in XAML. Setting it also sets <see cref="IsPasswordRevealed"/>.
    /// </summary>
    public new bool RevealPassword
    {
        get => GetValue(RevealPasswordProperty);
        set => SetValue(RevealPasswordProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to display the reveal password button. The default is <see langword="true"/>.</summary>
    public bool RevealButtonEnabled
    {
        get => GetValue(RevealButtonEnabledProperty);
        set => SetValue(RevealButtonEnabledProperty, value);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change is null)
        {
            return;
        }

        if (change.Property == PasswordProperty)
        {
            OnPasswordChanged();
        }
        else if (change.Property == PasswordCharProperty)
        {
            OnPasswordCharChanged();
        }
        else if (change.Property == IsPasswordRevealedProperty)
        {
            OnPasswordRevealModeChanged();
        }
        else if (change.Property == RevealPasswordProperty)
        {
            IsPasswordRevealed = RevealPassword;
        }
    }

    /// <inheritdoc />
    protected override void OnTextChanged()
    {
        UpdateTextContents(true);

        if (_lockUpdatingContents)
        {
            // Call base to handle basic text change
        }
        else
        {
            SetPlaceholderTextVisibility();
            RevealClearButton();
        }
    }

    /// <summary>Updates the displayed text after <see cref="Password"/> changes.</summary>
    protected virtual void OnPasswordChanged() => UpdateTextContents(false);

    /// <summary>Masks the text again after <see cref="PasswordChar"/> changes. Does nothing while the password is revealed.</summary>
    protected virtual void OnPasswordCharChanged()
    {
        // If password is currently revealed, do not replace displayed text with asterisks
        if (IsPasswordRevealed)
        {
            return;
        }

        _lockUpdatingContents = true;
        Text = new(PasswordChar, Password.Length);
        _lockUpdatingContents = false;
    }

    /// <summary>Shows the plain password or the masked text after <see cref="IsPasswordRevealed"/> changes.</summary>
    protected virtual void OnPasswordRevealModeChanged()
    {
        _lockUpdatingContents = true;
        Text = IsPasswordRevealed ? Password : new string(PasswordChar, Password.Length);
        _lockUpdatingContents = false;
    }

    /// <summary>Handles a click on a button in the control template.</summary>
    /// <param name="parameter">The button parameter. "reveal" shows or hides the password. The base class handles other values.</param>
    protected override void OnTemplateButtonClick(string? parameter)
    {
        Debug.WriteLine(
            $"INFO: {typeof(PasswordBox)} button clicked with param: {parameter}",
            "CrissCross.Avalonia.UI.PasswordBox");

        if (parameter == "reveal")
        {
            IsPasswordRevealed = !IsPasswordRevealed;
            RevealPassword = IsPasswordRevealed;
            _ = Focus();
            CaretIndex = (Text ?? string.Empty).Length;
            return;
        }

        base.OnTemplateButtonClick(parameter);
    }

    /// <summary>Synchronizes the password and the displayed text.</summary>
    /// <param name="isTriggeredByTextInput"><see langword="true"/> if the text changed; <see langword="false"/> if the password changed.</param>
    private void UpdateTextContents(bool isTriggeredByTextInput)
    {
        if (_lockUpdatingContents)
        {
            return;
        }

        if (IsPasswordRevealed)
        {
            UpdateRevealedTextContents(isTriggeredByTextInput);
            return;
        }

        UpdateMaskedTextContents(isTriggeredByTextInput);
    }

    /// <summary>Synchronizes text and password while the password is visible.</summary>
    /// <param name="isTriggeredByTextInput">Whether a text input change triggered the update.</param>
    private void UpdateRevealedTextContents(bool isTriggeredByTextInput)
    {
        if (Password == Text)
        {
            return;
        }

        _lockUpdatingContents = true;
        if (isTriggeredByTextInput)
        {
            Password = Text ?? string.Empty;
        }
        else
        {
            Text = Password;
            CaretIndex = (Text ?? string.Empty).Length;
        }

        RaiseEvent(new(PasswordChangedEvent));
        _lockUpdatingContents = false;
    }

    /// <summary>Synchronizes masked text with the stored password.</summary>
    /// <param name="isTriggeredByTextInput">Whether a text input change triggered the update.</param>
    private void UpdateMaskedTextContents(bool isTriggeredByTextInput)
    {
        var caretIndex = CaretIndex;
        var newPasswordValue = Password;

        if (isTriggeredByTextInput)
        {
            newPasswordValue = _passwordHelper.GetNewPassword(
                Password,
                Text ?? string.Empty,
                SelectionStart,
                PasswordChar);
        }

        _lockUpdatingContents = true;

        Text = new(PasswordChar, newPasswordValue?.Length ?? 0);
        Password = newPasswordValue ?? string.Empty;
        CaretIndex = caretIndex;

        RaiseEvent(new(PasswordChangedEvent));
        _lockUpdatingContents = false;
    }

    /// <summary>Rebuilds the plain password from edits made to the masked text.</summary>
    private sealed class PasswordHelper
    {
        /// <summary>The displayed text being processed.</summary>
        private string _currentText = string.Empty;

        /// <summary>The password being built.</summary>
        private string _newPasswordValue = string.Empty;

        /// <summary>The password before the edit.</summary>
        private string _currentPassword = string.Empty;

        /// <summary>Applies the edit in the displayed text to the password.</summary>
        /// <param name="password">The current password.</param>
        /// <param name="text">The current displayed text.</param>
        /// <param name="selectionIndex">The current selection index.</param>
        /// <param name="passwordChar">The masking character.</param>
        /// <returns>The new plain password.</returns>
        public string GetNewPassword(string password, string text, int selectionIndex, char passwordChar)
        {
            _currentPassword = password;
            _newPasswordValue = _currentPassword;
            _currentText = text;
            var newCharacters = _currentText.Replace(passwordChar.ToString(), string.Empty);
            var isDeleted = false;

            if (IsDeleteOption())
            {
                _newPasswordValue = _currentPassword.Remove(
                    selectionIndex,
                    _currentPassword.Length - _currentText.Length);
                isDeleted = true;
            }

            if (newCharacters.Length > 1)
            {
                var index = _currentText.IndexOf(newCharacters[0]);

                _newPasswordValue =
                    index > _newPasswordValue.Length - 1
                        ? _newPasswordValue + newCharacters
                        : _newPasswordValue.Insert(index, newCharacters);
            }
            else if (newCharacters.Length == 1)
            {
                for (var i = 0; i < _currentText.Length; i++)
                {
                    if (_currentText[i] == passwordChar)
                    {
                        continue;
                    }

                    UpdatePasswordWithInputCharacter(i, _currentText[i].ToString());
                    break;
                }
            }
            else if (!isDeleted)
            {
                // The input is a PasswordChar, which is to be inserted at the designated position.
                var insertIndex = selectionIndex - 1;
                if (insertIndex >= 0)
                {
                    UpdatePasswordWithInputCharacter(insertIndex, passwordChar.ToString());
                }
            }

            return _newPasswordValue;
        }

        /// <summary>Puts typed text into the new password, and replaces a character if the lengths already match.</summary>
        /// <param name="insertIndex">The zero-based position in the password.</param>
        /// <param name="insertValue">The text to put at that position.</param>
        private void UpdatePasswordWithInputCharacter(int insertIndex, string insertValue)
        {
            if (_currentText.Length == _newPasswordValue.Length)
            {
                // If it's a direct character replacement, remove the existing one before inserting the new one.
                _newPasswordValue = _newPasswordValue.Remove(insertIndex, 1).Insert(insertIndex, insertValue);
            }
            else
            {
                _newPasswordValue = _newPasswordValue.Insert(insertIndex, insertValue);
            }
        }

        /// <summary>Checks whether the edit removed characters.</summary>
        /// <returns><see langword="true"/> if the displayed text is shorter than the old password; otherwise, <see langword="false"/>.</returns>
        private bool IsDeleteOption() => _currentText.Length < _currentPassword.Length;
    }
}
