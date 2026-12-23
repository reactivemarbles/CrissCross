// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using AvaloniaInteractivity = global::Avalonia.Interactivity;
using RoutedEventArgs = global::Avalonia.Interactivity.RoutedEventArgs;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// A text box for passwords. It draws mask characters, or the plain password when <see cref="IsPasswordRevealed"/> is <see langword="true"/>.
/// <see cref="Password"/> and the text always hold the plain password.
/// </summary>
[System.Diagnostics.DebuggerDisplay("PasswordBox: IsPasswordRevealed = {IsPasswordRevealed}")]
public class PasswordBox : TextBox
{
    /// <summary>Property for <see cref="Password"/>.</summary>
    public static readonly StyledProperty<string> PasswordProperty = AvaloniaProperty.Register<PasswordBox, string>(
        nameof(Password),
        string.Empty);

    /// <summary>Property for <see cref="PasswordChar"/>.</summary>
    public static new readonly StyledProperty<char> PasswordCharProperty = global::Avalonia.Controls.TextBox.PasswordCharProperty;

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

    /// <summary>Property for <see cref="RevealPassword"/>.</summary>
    public static new readonly StyledProperty<bool> RevealPasswordProperty = global::Avalonia.Controls.TextBox.RevealPasswordProperty;

    /// <summary>Event for "Password has changed".</summary>
    public static readonly AvaloniaInteractivity.RoutedEvent<RoutedEventArgs> PasswordChangedEvent =
        AvaloniaInteractivity.RoutedEvent.Register<PasswordBox, RoutedEventArgs>(
            nameof(PasswordChanged),
            AvaloniaInteractivity.RoutingStrategies.Bubble);

    /// <summary>The character shown for each character of the password unless another is chosen.</summary>
    private const char DefaultPasswordChar = '\u25CF';

    /// <summary>Initializes static members of the <see cref="PasswordBox"/> class.</summary>
    static PasswordBox() => PasswordCharProperty.OverrideDefaultValue<PasswordBox>(DefaultPasswordChar);

    /// <summary>Occurs when the password changes, from typing or from code.</summary>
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

    /// <summary>Gets or sets a value indicating whether to reveal the password. Use this property in XAML. Setting it also sets <see cref="IsPasswordRevealed"/>.</summary>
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
        else if (change.Property == RevealPasswordProperty)
        {
            IsPasswordRevealed = RevealPassword;
        }
    }

    /// <inheritdoc />
    protected override void OnTextChanged()
    {
        SetCurrentValue(PasswordProperty, Text ?? string.Empty);
        base.OnTextChanged();
    }

    /// <summary>Copies a changed password to the text and raises <see cref="PasswordChanged"/>.</summary>
    protected virtual void OnPasswordChanged()
    {
        SetCurrentValue(TextProperty, Password);
        RaiseEvent(new(PasswordChangedEvent));
    }

    /// <inheritdoc />
    protected override void OnTemplateButtonClick(string? parameter)
    {
        if (parameter != "reveal")
        {
            base.OnTemplateButtonClick(parameter);
            return;
        }

        SetCurrentValue(RevealPasswordProperty, !RevealPassword);
        _ = Focus();
        CaretIndex = Password.Length;
    }
}
