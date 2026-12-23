// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;
using NativePasswordBox = Microsoft.UI.Xaml.Controls.PasswordBox;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Edits a password with optional reveal and a configurable mask character.</summary>
/// <remarks>The password property always holds plain text. The text property exposes it only while the password is revealed.</remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplatePart(Name = PartInput, Type = typeof(NativePasswordBox))]
[TemplatePart(Name = PartRevealIcon, Type = typeof(SymbolIcon))]
[TemplateVisualState(GroupName = InputStates.Group, Name = InputStates.Normal)]
[TemplateVisualState(GroupName = InputStates.Group, Name = InputStates.PointerOver)]
[TemplateVisualState(GroupName = InputStates.Group, Name = InputStates.Focused)]
[TemplateVisualState(GroupName = InputStates.Group, Name = InputStates.Disabled)]
[TemplateVisualState(GroupName = "IconPlacementStates", Name = IconPlacementStates.None)]
[TemplateVisualState(GroupName = "IconPlacementStates", Name = IconPlacementStates.Left)]
[TemplateVisualState(GroupName = "IconPlacementStates", Name = IconPlacementStates.Right)]
[TemplateVisualState(GroupName = "ClearButtonStates", Name = TextBox.ClearButtonVisibleState)]
[TemplateVisualState(GroupName = "ClearButtonStates", Name = TextBox.ClearButtonCollapsedState)]
[TemplateVisualState(GroupName = "PlaceholderStates", Name = TextBox.PlaceholderVisibleState)]
[TemplateVisualState(GroupName = "PlaceholderStates", Name = TextBox.PlaceholderCollapsedState)]
[TemplateVisualState(GroupName = "RevealButtonStates", Name = RevealButtonVisibleState)]
[TemplateVisualState(GroupName = "RevealButtonStates", Name = RevealButtonCollapsedState)]
public partial class PasswordBox : Control, IIconControl
{
    /// <summary>Identifies the <see cref="Password"/> dependency property.</summary>
    public static readonly DependencyProperty PasswordProperty = DependencyProperty.Register(
        nameof(Password),
        typeof(string),
        typeof(PasswordBox),
        new(string.Empty, static (d, _) => ((PasswordBox)d).OnPasswordChanged()));

    /// <summary>Identifies the <see cref="PasswordChar"/> dependency property.</summary>
    public static readonly DependencyProperty PasswordCharProperty = DependencyProperty.Register(
        nameof(PasswordChar),
        typeof(char),
        typeof(PasswordBox),
        new(DefaultPasswordChar, static (d, _) => ((PasswordBox)d).OnPasswordCharChanged()));

    /// <summary>Identifies the <see cref="IsPasswordRevealed"/> dependency property.</summary>
    public static readonly DependencyProperty IsPasswordRevealedProperty = DependencyProperty.Register(
        nameof(IsPasswordRevealed),
        typeof(bool),
        typeof(PasswordBox),
        new(false, static (d, _) => ((PasswordBox)d).OnPasswordRevealModeChanged()));

    /// <summary>Identifies the <see cref="RevealButtonEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty RevealButtonEnabledProperty = DependencyProperty.Register(
        nameof(RevealButtonEnabled),
        typeof(bool),
        typeof(PasswordBox),
        new(true, static (d, _) => ((PasswordBox)d).UpdateRevealButtonState()));

    /// <summary>Identifies the <see cref="Text"/> dependency property.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(PasswordBox),
        new(string.Empty));

    /// <summary>Identifies the <see cref="MaxLength"/> dependency property.</summary>
    public static readonly DependencyProperty MaxLengthProperty = DependencyProperty.Register(
        nameof(MaxLength),
        typeof(int),
        typeof(PasswordBox),
        new(0));

    /// <summary>Identifies the <see cref="Icon"/> dependency property.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(PasswordBox),
        new(null, static (d, _) => ((PasswordBox)d).UpdateIconState()));

    /// <summary>Identifies the <see cref="IconPlacement"/> dependency property.</summary>
    public static readonly DependencyProperty IconPlacementProperty = DependencyProperty.Register(
        nameof(IconPlacement),
        typeof(ElementPlacement),
        typeof(PasswordBox),
        new(ElementPlacement.Left, static (d, _) => ((PasswordBox)d).UpdateIconState()));

    /// <summary>Identifies the <see cref="PlaceholderText"/> dependency property.</summary>
    public static readonly DependencyProperty PlaceholderTextProperty = DependencyProperty.Register(
        nameof(PlaceholderText),
        typeof(string),
        typeof(PasswordBox),
        new(string.Empty));

    /// <summary>Identifies the <see cref="PlaceholderEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty PlaceholderEnabledProperty = DependencyProperty.Register(
        nameof(PlaceholderEnabled),
        typeof(bool),
        typeof(PasswordBox),
        new(true, static (d, _) => ((PasswordBox)d).OnPlaceholderEnabledChanged()));

    /// <summary>Identifies the <see cref="CurrentPlaceholderEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty CurrentPlaceholderEnabledProperty = DependencyProperty.Register(
        nameof(CurrentPlaceholderEnabled),
        typeof(bool),
        typeof(PasswordBox),
        new(true, static (d, _) => ((PasswordBox)d).UpdatePlaceholderState()));

    /// <summary>Identifies the <see cref="ClearButtonEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty ClearButtonEnabledProperty = DependencyProperty.Register(
        nameof(ClearButtonEnabled),
        typeof(bool),
        typeof(PasswordBox),
        new(true, static (d, _) => ((PasswordBox)d).UpdateClearButton()));

    /// <summary>Identifies the <see cref="ShowClearButton"/> dependency property.</summary>
    public static readonly DependencyProperty ShowClearButtonProperty = DependencyProperty.Register(
        nameof(ShowClearButton),
        typeof(bool),
        typeof(PasswordBox),
        new(false, static (d, _) => ((PasswordBox)d).UpdateClearButtonState()));

    /// <summary>Identifies the <see cref="TemplateButtonCommand"/> dependency property.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(ICommand),
        typeof(PasswordBox),
        new(null));

    /// <summary>The template part that edits the password.</summary>
    private const string PartInput = "PART_Input";

    /// <summary>The template part that shows whether the password is revealed.</summary>
    private const string PartRevealIcon = "PART_RevealIcon";

    /// <summary>The state that shows the reveal button.</summary>
    private const string RevealButtonVisibleState = "RevealButtonVisible";

    /// <summary>The state that hides the reveal button.</summary>
    private const string RevealButtonCollapsedState = "RevealButtonCollapsed";

    /// <summary>The mask character of a new password box.</summary>
    private const char DefaultPasswordChar = '*';

    /// <summary>The input that edits the password.</summary>
    private NativePasswordBox? _input;

    /// <summary>The icon of the reveal button.</summary>
    private SymbolIcon? _revealIcon;

    /// <summary>True while the pointer is over the control.</summary>
    private bool _isPointerOver;

    /// <summary>Initializes a new instance of the <see cref="PasswordBox"/> class.</summary>
    public PasswordBox()
    {
        DefaultStyleKey = typeof(PasswordBox);
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<string?>(OnTemplateButtonClick));
        IsEnabledChanged += static (sender, _) => ((PasswordBox)sender).OnIsEnabledChanged();
    }

    /// <summary>Occurs when the password changes, by the user or by code.</summary>
    public event EventHandler<RoutedEventArgs>? PasswordChanged;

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
        protected set => SetValue(IsPasswordRevealedProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the reveal button shows.</summary>
    public bool RevealButtonEnabled
    {
        get => (bool)GetValue(RevealButtonEnabledProperty);
        set => SetValue(RevealButtonEnabledProperty, value);
    }

    /// <summary>Gets the text on the screen: the password while it is revealed, and otherwise one mask character for each character of the password.</summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        protected set => SetValue(TextProperty, value);
    }

    /// <summary>Gets or sets the largest number of characters that the user can enter. Zero means no limit.</summary>
    public int MaxLength
    {
        get => (int)GetValue(MaxLengthProperty);
        set => SetValue(MaxLengthProperty, value);
    }

    /// <summary>Gets or sets displayed <see cref="IconElement"/>.</summary>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets which side the icon should be placed on.</summary>
    public ElementPlacement IconPlacement
    {
        get => (ElementPlacement)GetValue(IconPlacementProperty);
        set => SetValue(IconPlacementProperty, value);
    }

    /// <summary>Gets or sets placeholder text.</summary>
    public string PlaceholderText
    {
        get => (string)GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to enable the placeholder text.</summary>
    public bool PlaceholderEnabled
    {
        get => (bool)GetValue(PlaceholderEnabledProperty);
        set => SetValue(PlaceholderEnabledProperty, value);
    }

    /// <summary>Gets a value indicating whether the placeholder text shows now.</summary>
    public bool CurrentPlaceholderEnabled
    {
        get => (bool)GetValue(CurrentPlaceholderEnabledProperty);
        protected set => SetValue(CurrentPlaceholderEnabledProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to enable the clear button.</summary>
    public bool ClearButtonEnabled
    {
        get => (bool)GetValue(ClearButtonEnabledProperty);
        set => SetValue(ClearButtonEnabledProperty, value);
    }

    /// <summary>Gets a value indicating whether the clear button shows. It shows while the box has focus and a password.</summary>
    public bool ShowClearButton
    {
        get => (bool)GetValue(ShowClearButtonProperty);
        protected set => SetValue(ShowClearButtonProperty, value);
    }

    /// <summary>Gets the command triggered when clicking the button.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets a value indicating whether the input has the focus.</summary>
    private bool HasFocus => _input is not null && _input.FocusState != FocusState.Unfocused;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Selects all characters of the password.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SelectAll() => _input?.SelectAll();

    /// <summary>Gets the text to show for a password.</summary>
    /// <param name="password">The password.</param>
    /// <param name="mask">The mask character.</param>
    /// <param name="isRevealed">True to show the password itself.</param>
    /// <returns>The password or its mask.</returns>
    internal static string GetDisplayText(string? password, char mask, bool isRevealed)
    {
        if (string.IsNullOrEmpty(password))
        {
            return string.Empty;
        }

        return isRevealed ? password : new(mask, password.Length);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_input is not null)
        {
            _input.PasswordChanged -= OnInputPasswordChanged;
        }

        _input = GetTemplateChild(PartInput) as NativePasswordBox;
        _revealIcon = GetTemplateChild(PartRevealIcon) as SymbolIcon;
        if (_input is not null)
        {
            _input.Password = Password ?? string.Empty;
            _input.PasswordChar = PasswordChar.ToString();
            _input.PasswordChanged += OnInputPasswordChanged;
        }

        UpdateRevealMode();
        UpdateIconState();
        UpdatePlaceholderState();
        UpdateClearButtonState();
        UpdateRevealButtonState();
        UpdateCommonState();
    }

    /// <inheritdoc />
    protected override void OnGotFocus(RoutedEventArgs e)
    {
        base.OnGotFocus(e);
        UpdateClearButton();
        UpdateCommonState();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);
        UpdateClearButton();
        UpdateCommonState();
    }

    /// <inheritdoc />
    protected override void OnPointerEntered(PointerRoutedEventArgs e)
    {
        base.OnPointerEntered(e);
        _isPointerOver = true;
        UpdateCommonState();
    }

    /// <inheritdoc />
    protected override void OnPointerExited(PointerRoutedEventArgs e)
    {
        base.OnPointerExited(e);
        _isPointerOver = false;
        UpdateCommonState();
    }

    /// <summary>Is called when <see cref="Password"/> property is changing.</summary>
    protected virtual void OnPasswordChanged()
    {
        var password = Password ?? string.Empty;
        if (_input is not null && !string.Equals(_input.Password, password, StringComparison.Ordinal))
        {
            _input.Password = password;
        }

        UpdateText();
        UpdatePlaceholder();
        UpdateClearButton();
        PasswordChanged?.Invoke(this, new());
    }

    /// <summary>Is called when <see cref="PasswordChar"/> property is changing.</summary>
    protected virtual void OnPasswordCharChanged()
    {
        if (_input is not null)
        {
            _input.PasswordChar = PasswordChar.ToString();
        }

        UpdateText();
    }

    /// <summary>Switches the display between the unmasked password and the mask characters.</summary>
    protected virtual void OnPasswordRevealModeChanged()
    {
        UpdateRevealMode();
        UpdateText();
    }

    /// <summary>Triggered when the user clicks the clear text button.</summary>
    protected virtual void OnClearButtonClick() => Password = string.Empty;

    /// <summary>Triggered by clicking a button in the control template.</summary>
    /// <param name="parameter">The word "reveal" for the reveal button. Any other value clears the password.</param>
    protected virtual void OnTemplateButtonClick(string? parameter)
    {
        if (parameter is not "reveal")
        {
            OnClearButtonClick();
            return;
        }

        IsPasswordRevealed = !IsPasswordRevealed;
        _ = _input?.Focus(FocusState.Programmatic);
    }

    /// <summary>Checks whether the placeholder should appear after its enabled setting changes.</summary>
    protected virtual void OnPlaceholderEnabledChanged() => UpdatePlaceholder();

    /// <summary>Copies the edited password from the input.</summary>
    /// <param name="sender">The input.</param>
    /// <param name="e">The event data.</param>
    private void OnInputPasswordChanged(object sender, RoutedEventArgs e) => Password = ((NativePasswordBox)sender).Password;

    /// <summary>Updates the look after the control is enabled or disabled.</summary>
    private void OnIsEnabledChanged()
    {
        UpdateClearButtonState();
        UpdateRevealButtonState();
        UpdateCommonState();
    }

    /// <summary>Updates the text on the screen.</summary>
    private void UpdateText() => Text = GetDisplayText(Password, PasswordChar, IsPasswordRevealed);

    /// <summary>Shows or masks the password in the input and selects the icon of the reveal button.</summary>
    private void UpdateRevealMode()
    {
        if (_input is not null)
        {
            _input.PasswordRevealMode = IsPasswordRevealed ? PasswordRevealMode.Visible : PasswordRevealMode.Hidden;
        }

        if (_revealIcon is null)
        {
            return;
        }

        _revealIcon.Symbol = IsPasswordRevealed ? SymbolRegular.EyeOff24 : SymbolRegular.Eye24;
    }

    /// <summary>Decides whether the placeholder shows.</summary>
    private void UpdatePlaceholder() => CurrentPlaceholderEnabled = PlaceholderEnabled && string.IsNullOrEmpty(Password);

    /// <summary>Decides whether the clear button shows.</summary>
    private void UpdateClearButton()
    {
        ShowClearButton = HasFocus && ClearButtonEnabled && !string.IsNullOrEmpty(Password);
        UpdateClearButtonState();
    }

    /// <summary>Moves the icon to its side.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateIconState() => IconPlacementStates.Update(this, Icon, IconPlacement);

    /// <summary>Shows or hides the placeholder.</summary>
    private void UpdatePlaceholderState() => _ = VisualStateManager.GoToState(
        this,
        CurrentPlaceholderEnabled ? TextBox.PlaceholderVisibleState : TextBox.PlaceholderCollapsedState,
        false);

    /// <summary>Shows or hides the clear button.</summary>
    private void UpdateClearButtonState() => _ = VisualStateManager.GoToState(
        this,
        TextBox.IsClearButtonVisible(ShowClearButton, ClearButtonEnabled, false, IsEnabled)
            ? TextBox.ClearButtonVisibleState
            : TextBox.ClearButtonCollapsedState,
        false);

    /// <summary>Shows or hides the reveal button.</summary>
    private void UpdateRevealButtonState() => _ = VisualStateManager.GoToState(
        this,
        RevealButtonEnabled && IsEnabled ? RevealButtonVisibleState : RevealButtonCollapsedState,
        false);

    /// <summary>Moves to the state for the focus and the pointer.</summary>
    private void UpdateCommonState() =>
        _ = VisualStateManager.GoToState(this, InputStates.GetState(IsEnabled, HasFocus, _isPointerOver), false);
}
