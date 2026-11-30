// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Extended TextBox with additional parameters like PlaceholderText.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class TextBox : System.Windows.Controls.TextBox
{
    /// <summary>Identifies the <see cref="Icon"/> dependency property.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(TextBox),
        new(null, null, IconElement.Coerce));

    /// <summary>Identifies the <see cref="IconPlacement"/> dependency property.</summary>
    public static readonly DependencyProperty IconPlacementProperty = DependencyProperty.Register(
        nameof(IconPlacement),
        typeof(ElementPlacement),
        typeof(TextBox),
        new(ElementPlacement.Left));

    /// <summary>Identifies the <see cref="PlaceholderText"/> dependency property.</summary>
    public static readonly DependencyProperty PlaceholderTextProperty = DependencyProperty.Register(
        nameof(PlaceholderText),
        typeof(string),
        typeof(TextBox),
        new(string.Empty));

    /// <summary>Identifies the <see cref="PlaceholderEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty PlaceholderEnabledProperty = DependencyProperty.Register(
        nameof(PlaceholderEnabled),
        typeof(bool),
        typeof(TextBox),
        new(true, OnPlaceholderEnabledChanged));

    /// <summary>Identifies the <see cref="CurrentPlaceholderEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty CurrentPlaceholderEnabledProperty = DependencyProperty.Register(
        nameof(CurrentPlaceholderEnabled),
        typeof(bool),
        typeof(TextBox),
        new(true));

    /// <summary>Identifies the <see cref="ClearButtonEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty ClearButtonEnabledProperty = DependencyProperty.Register(
        nameof(ClearButtonEnabled),
        typeof(bool),
        typeof(TextBox),
        new(true));

    /// <summary>Identifies the <see cref="ShowClearButton"/> dependency property.</summary>
    public static readonly DependencyProperty ShowClearButtonProperty = DependencyProperty.Register(
        nameof(ShowClearButton),
        typeof(bool),
        typeof(TextBox),
        new(false));

    /// <summary>Identifies the <see cref="IsTextSelectionEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty IsTextSelectionEnabledProperty = DependencyProperty.Register(
        nameof(IsTextSelectionEnabled),
        typeof(bool),
        typeof(TextBox),
        new(false));

    /// <summary>Identifies the <see cref="TemplateButtonCommand"/> dependency property.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(TextBox),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="TextBox"/> class.</summary>
    public TextBox()
    {
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<string?>(OnTemplateButtonClick));
        CurrentPlaceholderEnabled = PlaceholderEnabled;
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

    /// <summary>Gets the Gets or sets a value indicating whether to display the placeholder text. value.</summary>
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

    /// <summary>Gets the Gets or sets whether to show the clear button when TextBox is focused. value.</summary>
    public bool ShowClearButton
    {
        get => (bool)GetValue(ShowClearButtonProperty);
        protected set => SetValue(ShowClearButtonProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether text selection is enabled.</summary>
    public bool IsTextSelectionEnabled
    {
        get => (bool)GetValue(IsTextSelectionEnabledProperty);
        set => SetValue(IsTextSelectionEnabledProperty, value);
    }

    /// <summary>Gets the command triggered when clicking the button.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnTextChanged(TextChangedEventArgs e)
    {
        base.OnTextChanged(e);

        SetPlaceholderTextVisibility();

        RevealClearButton();
    }

    /// <summary>Sets the placeholder text visibility.</summary>
    protected void SetPlaceholderTextVisibility()
    {
        if (PlaceholderEnabled)
        {
            if (CurrentPlaceholderEnabled && Text.Length > 0)
            {
                SetCurrentValue(CurrentPlaceholderEnabledProperty, false);
            }

            if (!CurrentPlaceholderEnabled && Text.Length < 1)
            {
                SetCurrentValue(CurrentPlaceholderEnabledProperty, true);
            }
        }
        else if (CurrentPlaceholderEnabled)
        {
            SetCurrentValue(CurrentPlaceholderEnabledProperty, false);
        }
    }

    /// <inheritdoc />
    protected override void OnGotFocus(RoutedEventArgs e)
    {
        base.OnGotFocus(e);

        CaretIndex = Text.Length;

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
        if (!ClearButtonEnabled || !IsKeyboardFocusWithin)
        {
            return;
        }

        SetCurrentValue(ShowClearButtonProperty, Text.Length > 0);
    }

    /// <summary>Hides the clear button by <see cref="ShowClearButton"/> property.</summary>
    protected void HideClearButton()
    {
        if (!ClearButtonEnabled || IsKeyboardFocusWithin || !ShowClearButton)
        {
            return;
        }

        SetCurrentValue(ShowClearButtonProperty, false);
    }

    /// <summary>Triggered when the user clicks the clear text button.</summary>
    protected virtual void OnClearButtonClick()
    {
        if (Text.Length == 0)
        {
            return;
        }

        SetCurrentValue(TextProperty, string.Empty);
    }

    /// <summary>Triggered by clicking a button in the control template.</summary>
    /// <param name="parameter">The parameter.</param>
    protected virtual void OnTemplateButtonClick(string? parameter)
    {
        Debug.WriteLine($"INFO: {typeof(TextBox)} button clicked", "Wpf.Ui.TextBox");

        OnClearButtonClick();
    }

    /// <summary>Checks whether the placeholder should appear after its enabled setting changes.</summary>
    protected virtual void OnPlaceholderEnabledChanged() => SetPlaceholderTextVisibility();

    /// <summary>Notifies a text box that its placeholder setting changed.</summary>
    /// <param name="d">The object that received the change. The callback acts only on text boxes.</param>
    /// <param name="_">Unused event arguments required by the dependency property callback.</param>
    private static void OnPlaceholderEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs _)
    {
        if (d is not TextBox control)
        {
            return;
        }

        control.OnPlaceholderEnabledChanged();
    }
}
