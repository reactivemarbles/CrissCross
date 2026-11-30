// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Edits a password with optional reveal and a configurable mask character.</summary>
/// <remarks>The password property always holds plain text. The text property exposes it only while the password is revealed.</remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class PasswordBox : TextBox
{
    /// <summary>Property for <see cref="Password"/>.</summary>
    public static readonly DependencyProperty PasswordProperty = DependencyProperty.Register(
        nameof(Password),
        typeof(string),
        typeof(PasswordBox),
        new(string.Empty, static (d, _) => OnPasswordPropertyChanged((PasswordBox)d)));

    /// <summary>Property for <see cref="PasswordChar"/>.</summary>
    public static readonly DependencyProperty PasswordCharProperty = DependencyProperty.Register(
        nameof(PasswordChar),
        typeof(char),
        typeof(PasswordBox),
        new('*', static (d, _) => OnPasswordCharPropertyChanged((PasswordBox)d)));

    /// <summary>Property for <see cref="IsPasswordRevealed"/>.</summary>
    public static readonly DependencyProperty IsPasswordRevealedProperty = DependencyProperty.Register(
        nameof(IsPasswordRevealed),
        typeof(bool),
        typeof(PasswordBox),
        new(false, static (d, _) => OnPasswordRevealModePropertyChanged((PasswordBox)d)));

    /// <summary>Property for <see cref="RevealButtonEnabled"/>.</summary>
    public static readonly DependencyProperty RevealButtonEnabledProperty = DependencyProperty.Register(
        nameof(RevealButtonEnabled),
        typeof(bool),
        typeof(PasswordBox),
        new(true));

    /// <summary>Event for "Password has changed".</summary>
    public static readonly RoutedEvent PasswordChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(PasswordChanged),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(PasswordBox));

    /// <summary>Reconstructs the password from edits to the masked text.</summary>
    private PasswordHelper _passwordHelper = null!;

    /// <summary>Prevents a content update from handling the property changes that it causes.</summary>
    private int _lockUpdatingContents;

    /// <summary>Initializes a new instance of the <see cref="PasswordBox"/> class.</summary>
    public PasswordBox() => Volatile.Write(ref _lockUpdatingContents, 0);

    /// <summary>Event fired from this text box when its inner content has been changed.</summary>
    /// <remarks>
    /// It is redirected from inner TextContainer.Changed event.
    /// </remarks>
    public event EventHandler<RoutedEventArgs> PasswordChanged
    {
        add => AddHandler(PasswordChangedEvent, value);
        remove => RemoveHandler(PasswordChangedEvent, value);
    }

    /// <summary>Gets or sets the unmasked password. The value is plain text even when the control masks it.</summary>
    public string Password
    {
        get => (string)GetValue(PasswordProperty);
        set => SetValue(PasswordProperty, value);
    }

    /// <summary>Gets or sets the character used to mask the password. The default is an asterisk.</summary>
    public char PasswordChar
    {
        get => (char)GetValue(PasswordCharProperty);
        set => SetValue(PasswordCharProperty, value);
    }

    /// <summary>Gets a value indicating whether the password is revealed.</summary>
    public bool IsPasswordRevealed
    {
        get => (bool)GetValue(IsPasswordRevealedProperty);
        private set => SetValue(IsPasswordRevealedProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the template enables the reveal button.</summary>
    public bool RevealButtonEnabled
    {
        get => (bool)GetValue(RevealButtonEnabledProperty);
        set => SetValue(RevealButtonEnabledProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnTextChanged(TextChangedEventArgs e)
    {
        UpdateTextContents(true);

        if (Volatile.Read(ref _lockUpdatingContents) != 0)
        {
            base.OnTextChanged(e);
        }
        else
        {
            SetPlaceholderTextVisibility();
            RevealClearButton();
        }
    }

    /// <summary>Is called when <see cref="Password"/> property is changing.</summary>
    protected virtual void OnPasswordChanged() => UpdateTextContents(false);

    /// <summary>Is called when <see cref="PasswordChar"/> property is changing.</summary>
    protected virtual void OnPasswordCharChanged()
    {
        // If password is currently revealed,
        // do not replace displayed text with asterisks
        if (IsPasswordRevealed)
        {
            return;
        }

        Volatile.Write(ref _lockUpdatingContents, 1);

        Text = new(PasswordChar, Password.Length);

        Volatile.Write(ref _lockUpdatingContents, 0);
    }

    /// <summary>Switches the display between the unmasked password and the mask characters.</summary>
    protected virtual void OnPasswordRevealModeChanged()
    {
        Volatile.Write(ref _lockUpdatingContents, 1);

        Text = IsPasswordRevealed ? Password : new string(PasswordChar, Password.Length);

        Volatile.Write(ref _lockUpdatingContents, 0);
    }

    /// <summary>Triggered by clicking a button in the control template.</summary>
    /// <param name="parameter">Additional parameters.</param>
    protected override void OnTemplateButtonClick(string? parameter)
    {
#if DEBUG
        System.Diagnostics.Debug.WriteLine(
            $"INFO: {typeof(PasswordBox)} button clicked with param: {parameter}",
            "CrissCross.WPF.UI.PasswordBox");
#endif

        if (parameter is "reveal")
        {
            IsPasswordRevealed = !IsPasswordRevealed;
            _ = Focus();
            CaretIndex = Text.Length;
            return;
        }

        base.OnTemplateButtonClick(parameter);
    }

    /// <summary>Called when <see cref="Password"/> is changed.</summary>
    /// <param name="control">The password box.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPasswordPropertyChanged(PasswordBox control) => control.OnPasswordChanged();

    /// <summary>Notifies the box when the mask character changes.</summary>
    /// <param name="control">The box that owns the mask setting.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPasswordCharPropertyChanged(PasswordBox control) => control.OnPasswordCharChanged();

    /// <summary>Notifies the box when the reveal state changes.</summary>
    /// <param name="control">The box that owns the reveal state.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPasswordRevealModePropertyChanged(PasswordBox control) => control.OnPasswordRevealModeChanged();

    /// <summary>Synchronizes the password and displayed text without reentering an active update.</summary>
    /// <param name="isTriggeredByTextInput"><c>true</c> to read the edit from the text box; otherwise, <c>false</c> to use the password property.</param>
    private void UpdateTextContents(bool isTriggeredByTextInput)
    {
        if (Volatile.Read(ref _lockUpdatingContents) != 0)
        {
            return;
        }

        if (IsPasswordRevealed)
        {
            if (Password == Text)
            {
                return;
            }

            Volatile.Write(ref _lockUpdatingContents, 1);

            if (isTriggeredByTextInput)
            {
                Password = Text;
            }
            else
            {
                Text = Password;
                CaretIndex = Text.Length;
            }

            RaiseEvent(new(PasswordChangedEvent));

            Volatile.Write(ref _lockUpdatingContents, 0);

            return;
        }

        var caretIndex = CaretIndex;
        var newPasswordValue = _passwordHelper.GetPassword();

        if (isTriggeredByTextInput)
        {
            newPasswordValue = _passwordHelper.GetNewPassword();
        }

        Volatile.Write(ref _lockUpdatingContents, 1);

        Text = new(PasswordChar, newPasswordValue?.Length ?? 0);
        Password = newPasswordValue ?? string.Empty;
        CaretIndex = caretIndex;

        RaiseEvent(new(PasswordChangedEvent));

        Volatile.Write(ref _lockUpdatingContents, 0);
    }

    /// <summary>Applies edits from a masked text box to its unmasked password.</summary>
    /// <param name="passwordBox">The box that supplies the edit, caret position and mask character.</param>
    private sealed class PasswordHelper(PasswordBox passwordBox)
    {
        /// <summary>The edited text, which can contain both mask characters and new input.</summary>
        private string _currentText = string.Empty;

        /// <summary>The password being reconstructed from the edit.</summary>
        private string _newPasswordValue = string.Empty;

        /// <summary>The unmasked password before applying the edit.</summary>
        private string _currentPassword = string.Empty;

        /// <summary>Applies deleted, inserted or replaced text to the unmasked password.</summary>
        /// <returns>The password after applying the edit.</returns>
        public string GetNewPassword()
        {
            _currentPassword = GetPassword();
            _newPasswordValue = _currentPassword;
            _currentText = passwordBox.Text;
            var selectionIndex = passwordBox.SelectionStart;
            var passwordChar = passwordBox.PasswordChar;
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
                UpdatePasswordWithInputCharacter(selectionIndex - 1, passwordChar.ToString());
            }

            return _newPasswordValue;
        }

        /// <summary>Reads the unmasked password from the control.</summary>
        /// <returns>The current password, or an empty string if none is set.</returns>
        public string GetPassword() => passwordBox.Password ?? string.Empty;

        /// <summary>Replaces a character for an edit of the same length, or inserts new text for a longer edit.</summary>
        /// <param name="insertIndex">The zero-based insertion position in the password.</param>
        /// <param name="insertValue">The text to insert at that position.</param>
        private void UpdatePasswordWithInputCharacter(int insertIndex, string insertValue)
        {
            Debug.Assert(_currentText == passwordBox.Text, "_currentText == _passwordBox.Text");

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

        /// <summary>Checks whether the edit shortened the displayed text.</summary>
        /// <returns><c>true</c> if the edited text is shorter than the prior password; otherwise, <c>false</c>.</returns>
        private bool IsDeleteOption()
        {
            Debug.Assert(_currentText == passwordBox.Text, "_currentText == _passwordBox.Text");
            Debug.Assert(_currentPassword == passwordBox.Password, "_currentPassword == _passwordBox.Password");

            return _currentText.Length < _currentPassword.Length;
        }
    }
}
