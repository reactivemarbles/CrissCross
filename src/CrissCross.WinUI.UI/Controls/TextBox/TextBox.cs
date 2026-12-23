// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A text box with an icon and a button that clears the text.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplateVisualState(GroupName = "IconPlacementStates", Name = IconPlacementStates.None)]
[TemplateVisualState(GroupName = "IconPlacementStates", Name = IconPlacementStates.Left)]
[TemplateVisualState(GroupName = "IconPlacementStates", Name = IconPlacementStates.Right)]
[TemplateVisualState(GroupName = "ClearButtonStates", Name = ClearButtonVisibleState)]
[TemplateVisualState(GroupName = "ClearButtonStates", Name = ClearButtonCollapsedState)]
[TemplateVisualState(GroupName = "PlaceholderStates", Name = PlaceholderVisibleState)]
[TemplateVisualState(GroupName = "PlaceholderStates", Name = PlaceholderCollapsedState)]
public partial class TextBox : Microsoft.UI.Xaml.Controls.TextBox, IIconControl
{
    /// <summary>Identifies the <see cref="Icon"/> dependency property.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(TextBox),
        new(null, static (d, _) => ((TextBox)d).UpdateIconState()));

    /// <summary>Identifies the <see cref="IconPlacement"/> dependency property.</summary>
    public static readonly DependencyProperty IconPlacementProperty = DependencyProperty.Register(
        nameof(IconPlacement),
        typeof(ElementPlacement),
        typeof(TextBox),
        new(ElementPlacement.Left, static (d, _) => ((TextBox)d).UpdateIconState()));

    /// <summary>Identifies the <see cref="PlaceholderEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty PlaceholderEnabledProperty = DependencyProperty.Register(
        nameof(PlaceholderEnabled),
        typeof(bool),
        typeof(TextBox),
        new(true, static (d, _) => ((TextBox)d).OnPlaceholderEnabledChanged()));

    /// <summary>Identifies the <see cref="CurrentPlaceholderEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty CurrentPlaceholderEnabledProperty = DependencyProperty.Register(
        nameof(CurrentPlaceholderEnabled),
        typeof(bool),
        typeof(TextBox),
        new(true, static (d, _) => ((TextBox)d).UpdatePlaceholderState()));

    /// <summary>Identifies the <see cref="ClearButtonEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty ClearButtonEnabledProperty = DependencyProperty.Register(
        nameof(ClearButtonEnabled),
        typeof(bool),
        typeof(TextBox),
        new(true, static (d, _) => ((TextBox)d).OnClearButtonEnabledChanged()));

    /// <summary>Identifies the <see cref="ShowClearButton"/> dependency property.</summary>
    public static readonly DependencyProperty ShowClearButtonProperty = DependencyProperty.Register(
        nameof(ShowClearButton),
        typeof(bool),
        typeof(TextBox),
        new(false, static (d, _) => ((TextBox)d).UpdateClearButtonState()));

    /// <summary>Identifies the <see cref="IsTextSelectionEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty IsTextSelectionEnabledProperty = DependencyProperty.Register(
        nameof(IsTextSelectionEnabled),
        typeof(bool),
        typeof(TextBox),
        new(false, static (d, e) => SelectableText.Apply((TextBox)d, IsReadOnlyProperty, "DefaultUiTextBoxTextSelectionEnabledControlTemplate", (bool)e.NewValue)));

    /// <summary>Identifies the <see cref="TemplateButtonCommand"/> dependency property.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(ICommand),
        typeof(TextBox),
        new(null));

    /// <summary>The state that shows the clear button.</summary>
    internal const string ClearButtonVisibleState = "ClearButtonVisible";

    /// <summary>The state that hides the clear button.</summary>
    internal const string ClearButtonCollapsedState = "ClearButtonCollapsed";

    /// <summary>The state that shows the placeholder.</summary>
    internal const string PlaceholderVisibleState = "PlaceholderVisible";

    /// <summary>The state that hides the placeholder.</summary>
    internal const string PlaceholderCollapsedState = "PlaceholderCollapsed";

    /// <summary>Initializes a new instance of the <see cref="TextBox"/> class.</summary>
    public TextBox()
    {
        DefaultStyleKey = typeof(TextBox);
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<string?>(OnTemplateButtonClick));
        TextChanged += static (sender, e) => ((TextBox)sender).OnTextChanged(e);
        IsEnabledChanged += static (sender, _) => ((TextBox)sender).UpdateClearButtonState();
        _ = RegisterPropertyChangedCallback(IsReadOnlyProperty, static (d, _) => ((TextBox)d).UpdateClearButtonState());
        _ = RegisterPropertyChangedCallback(TextProperty, static (d, _) => ((TextBox)d).SetPlaceholderTextVisibility());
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

    /// <summary>Gets a value indicating whether the clear button shows. It shows while the text box has focus and text.</summary>
    public bool ShowClearButton
    {
        get => (bool)GetValue(ShowClearButtonProperty);
        protected set => SetValue(ShowClearButtonProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the text box shows as plain text that the user can select but not change.</summary>
    public bool IsTextSelectionEnabled
    {
        get => (bool)GetValue(IsTextSelectionEnabledProperty);
        set => SetValue(IsTextSelectionEnabledProperty, value);
    }

    /// <summary>Gets the command triggered when clicking the button.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets a value indicating whether the text box has the focus.</summary>
    private protected bool HasFocus => FocusState != FocusState.Unfocused;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Checks whether the clear button may show.</summary>
    /// <param name="requested">True if the text box asks for the button.</param>
    /// <param name="clearButtonEnabled">True if the button is turned on.</param>
    /// <param name="isReadOnly">True if the user cannot change the text.</param>
    /// <param name="isEnabled">True if the control is enabled.</param>
    /// <returns>True if the button shows; otherwise, false.</returns>
    internal static bool IsClearButtonVisible(bool requested, bool clearButtonEnabled, bool isReadOnly, bool isEnabled) =>
        requested && clearButtonEnabled && !isReadOnly && isEnabled;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateIconState();
        UpdateClearButtonState();
        UpdatePlaceholderState();
    }

    /// <summary>Updates the placeholder and the clear button after the text changes.</summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnTextChanged(TextChangedEventArgs e)
    {
        SetPlaceholderTextVisibility();

        RevealClearButton();
    }

    /// <summary>Sets the placeholder text visibility.</summary>
    protected void SetPlaceholderTextVisibility() => CurrentPlaceholderEnabled = PlaceholderEnabled && Text.Length == 0;

    /// <inheritdoc />
    protected override void OnGotFocus(RoutedEventArgs e)
    {
        base.OnGotFocus(e);

        // A click already puts the caret at the pointer.
        if (FocusState != FocusState.Pointer)
        {
            SelectionStart = Text.Length;
        }

        RevealClearButton();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);

        HideClearButton();
    }

    /// <summary>Reveals the clear button by <see cref="ShowClearButton"/> property.</summary>
    protected void RevealClearButton()
    {
        if (!ClearButtonEnabled || !HasFocus)
        {
            return;
        }

        ShowClearButton = Text.Length > 0;
    }

    /// <summary>Hides the clear button by <see cref="ShowClearButton"/> property.</summary>
    protected void HideClearButton()
    {
        if (!ClearButtonEnabled || HasFocus || !ShowClearButton)
        {
            return;
        }

        ShowClearButton = false;
    }

    /// <summary>Triggered when the user clicks the clear text button.</summary>
    protected virtual void OnClearButtonClick()
    {
        if (Text.Length == 0)
        {
            return;
        }

        Text = string.Empty;
    }

    /// <summary>Triggered by clicking a button in the control template.</summary>
    /// <param name="parameter">The parameter.</param>
    protected virtual void OnTemplateButtonClick(string? parameter) => OnClearButtonClick();

    /// <summary>Checks whether the placeholder should appear after its enabled setting changes.</summary>
    protected virtual void OnPlaceholderEnabledChanged() => SetPlaceholderTextVisibility();

    /// <summary>Shows or hides the clear button after its enabled setting changes.</summary>
    private void OnClearButtonEnabledChanged()
    {
        RevealClearButton();
        UpdateClearButtonState();
    }

    /// <summary>Moves the icon to its side.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateIconState() => IconPlacementStates.Update(this, Icon, IconPlacement);

    /// <summary>Shows or hides the clear button.</summary>
    private void UpdateClearButtonState() => _ = VisualStateManager.GoToState(
        this,
        IsClearButtonVisible(ShowClearButton, ClearButtonEnabled, IsReadOnly, IsEnabled) ? ClearButtonVisibleState : ClearButtonCollapsedState,
        false);

    /// <summary>Shows or hides the placeholder.</summary>
    private void UpdatePlaceholderState() => _ = VisualStateManager.GoToState(
        this,
        CurrentPlaceholderEnabled ? PlaceholderVisibleState : PlaceholderCollapsedState,
        false);
}
