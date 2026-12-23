// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays and edits a number using a culture-aware formatter and optional step buttons.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplateVisualState(GroupName = "SpinButtonStates", Name = NumberBoxInput.SpinButtonsCollapsed)]
[TemplateVisualState(GroupName = "SpinButtonStates", Name = NumberBoxInput.SpinButtonsCompact)]
[TemplateVisualState(GroupName = "SpinButtonStates", Name = NumberBoxInput.SpinButtonsInline)]
public partial class NumberBox : TextBox
{
    /// <summary>Identifies the <see cref="Value"/> dependency property.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double?),
        typeof(NumberBox),
        new(null, static (d, e) => ((NumberBox)d).OnValueChanged(d, (double?)e.OldValue)));

    /// <summary>Identifies the <see cref="MaxDecimalPlaces"/> dependency property.</summary>
    public static readonly DependencyProperty MaxDecimalPlacesProperty = DependencyProperty.Register(
        nameof(MaxDecimalPlaces),
        typeof(int),
        typeof(NumberBox),
        new(DefaultDecimalPlaces, static (d, _) => ((NumberBox)d).UpdateTextToValue()));

    /// <summary>Identifies the <see cref="SmallChange"/> dependency property.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(NumberBox),
        new(1D));

    /// <summary>Identifies the <see cref="LargeChange"/> dependency property.</summary>
    public static readonly DependencyProperty LargeChangeProperty = DependencyProperty.Register(
        nameof(LargeChange),
        typeof(double),
        typeof(NumberBox),
        new(10D));

    /// <summary>Identifies the <see cref="Maximum"/> dependency property.</summary>
    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum),
        typeof(double),
        typeof(NumberBox),
        new(double.MaxValue));

    /// <summary>Identifies the <see cref="Minimum"/> dependency property.</summary>
    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum),
        typeof(double),
        typeof(NumberBox),
        new(double.MinValue));

    /// <summary>Identifies the <see cref="AcceptsExpression"/> dependency property.</summary>
    public static readonly DependencyProperty AcceptsExpressionProperty = DependencyProperty.Register(
        nameof(AcceptsExpression),
        typeof(bool),
        typeof(NumberBox),
        new(true));

    /// <summary>Identifies the <see cref="SpinButtonPlacementMode"/> dependency property.</summary>
    public static readonly DependencyProperty SpinButtonPlacementModeProperty = DependencyProperty.Register(
        nameof(SpinButtonPlacementMode),
        typeof(NumberBoxSpinButtonPlacementMode),
        typeof(NumberBox),
        new(NumberBoxSpinButtonPlacementMode.Inline, static (d, _) => ((NumberBox)d).UpdateSpinButtonState()));

    /// <summary>Identifies the <see cref="ValidationMode"/> dependency property.</summary>
    public static readonly DependencyProperty ValidationModeProperty = DependencyProperty.Register(
        nameof(ValidationMode),
        typeof(NumberBoxValidationMode),
        typeof(NumberBox),
        new(NumberBoxValidationMode.InvalidInputOverwritten));

    /// <summary>Identifies the <see cref="NumberFormatter"/> dependency property.</summary>
    public static readonly DependencyProperty NumberFormatterProperty = DependencyProperty.Register(
        nameof(NumberFormatter),
        typeof(INumberFormatter),
        typeof(NumberBox),
        new(null, static (d, e) => ((NumberBox)d).OnNumberFormatterChanged(e.NewValue)));

    /// <summary>The default number of decimal places.</summary>
    private const int DefaultDecimalPlaces = 6;

    /// <summary>One while a value change is in progress, so that the limits do not start another one.</summary>
    private int _isUpdatingValue;

    /// <summary>True if the next text change comes from the clipboard.</summary>
    private bool _isPasting;

    /// <summary>Initializes a new instance of the <see cref="NumberBox"/> class.</summary>
    public NumberBox()
    {
        DefaultStyleKey = typeof(NumberBox);
        NumberFormatter = GetRegionalSettingsAwareDecimalFormatter();
        Paste += OnClipboardPaste;
        IsEnabledChanged += static (sender, _) => ((NumberBox)sender).UpdateSpinButtonState();
        _ = RegisterPropertyChangedCallback(IsReadOnlyProperty, static (d, _) => ((NumberBox)d).UpdateSpinButtonState());
    }

    /// <summary>Occurs when the value changes, including when a user commits input or code assigns a different value.</summary>
    public event EventHandler<RoutedEventArgs>? ValueChanged;

    /// <summary>Gets or sets the edited number, or null for an empty box.</summary>
    /// <remarks>Values outside the minimum or maximum are clamped.</remarks>
    public double? Value
    {
        get => (double?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the number of decimal places used when rounding the displayed text. The default is six.</summary>
    public int MaxDecimalPlaces
    {
        get => (int)GetValue(MaxDecimalPlacesProperty);
        set => SetValue(MaxDecimalPlacesProperty, value);
    }

    /// <summary>Gets or sets the step used by the arrow keys and spin buttons. The default is 1.</summary>
    public double SmallChange
    {
        get => (double)GetValue(SmallChangeProperty);
        set => SetValue(SmallChangeProperty, value);
    }

    /// <summary>Gets or sets the step used by Page Up and Page Down. The default is 10.</summary>
    public double LargeChange
    {
        get => (double)GetValue(LargeChangeProperty);
        set => SetValue(LargeChangeProperty, value);
    }

    /// <summary>Gets or sets the numerical maximum for <see cref="Value"/>.</summary>
    public double Maximum
    {
        get => (double)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    /// <summary>Gets or sets the numerical minimum for <see cref="Value"/>.</summary>
    public double Minimum
    {
        get => (double)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can enter a sum such as "2 * (3 + 4)".</summary>
    public bool AcceptsExpression
    {
        get => (bool)GetValue(AcceptsExpressionProperty);
        set => SetValue(AcceptsExpressionProperty, value);
    }

    /// <summary>Gets or sets the formatter that converts numbers to text. It must also implement <see cref="INumberParser"/>.</summary>
    public INumberFormatter NumberFormatter
    {
        get => (INumberFormatter)GetValue(NumberFormatterProperty);
        set => SetValue(NumberFormatterProperty, value);
    }

    /// <summary>Gets or sets where to show the spin buttons. The default is inline.</summary>
    public NumberBoxSpinButtonPlacementMode SpinButtonPlacementMode
    {
        get => (NumberBoxSpinButtonPlacementMode)GetValue(SpinButtonPlacementModeProperty);
        set => SetValue(SpinButtonPlacementModeProperty, value);
    }

    /// <summary>Gets or sets what happens to text that is not a number.</summary>
    public NumberBoxValidationMode ValidationMode
    {
        get => (NumberBoxValidationMode)GetValue(ValidationModeProperty);
        set => SetValue(ValidationModeProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateSpinButtonState();

        // Markup can set only the text. The value then comes from the text.
        if (Value is null && !string.IsNullOrEmpty(Text))
        {
            ValidateInput();
            return;
        }

        UpdateTextToValue();
    }

    /// <inheritdoc />
    protected override void OnKeyUp(KeyRoutedEventArgs e)
    {
        base.OnKeyUp(e);

        if (IsReadOnly || e is null)
        {
            return;
        }

        _ = HandleKeyUp(e.Key);
    }

    /// <inheritdoc />
    protected override void OnTemplateButtonClick(string? parameter)
    {
        switch (parameter)
        {
            case "clear":
            {
                OnClearButtonClick();
                break;
            }

            case "increment":
            {
                StepValue(SmallChange);
                break;
            }

            case "decrement":
            {
                StepValue(-SmallChange);
                break;
            }
        }

        _ = Focus(FocusState.Programmatic);
    }

    /// <inheritdoc />
    protected override void OnTextChanged(TextChangedEventArgs e)
    {
        base.OnTextChanged(e);
        if (!_isPasting)
        {
            return;
        }

        _isPasting = false;
        ValidateInput();
        MoveCaretToTextEnd();
    }

    /// <inheritdoc />
    protected override void OnGotFocus(RoutedEventArgs e)
    {
        base.OnGotFocus(e);

        UpdateSpinButtonState();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);

        ValidateInput();
        UpdateSpinButtonState();
    }

    /// <summary>Is called when <see cref="Value" /> in this <see cref="NumberBox" /> changes.</summary>
    /// <param name="d">The number box.</param>
    /// <param name="oldValue">The previous value, or null if the box had no number.</param>
    protected virtual void OnValueChanged(DependencyObject d, double? oldValue)
    {
        if (Interlocked.Exchange(ref _isUpdatingValue, 1) != 0)
        {
            return;
        }

        try
        {
            var limited = NumberBoxInput.Limit(Value, Minimum, Maximum);
            if (!Equals(limited, Value))
            {
                Value = limited;
            }
        }
        finally
        {
            Volatile.Write(ref _isUpdatingValue, 0);
        }

        UpdateTextToValue();
        if (Equals(Value, oldValue))
        {
            return;
        }

        ValueChanged?.Invoke(this, new());
    }

    /// <summary>Is called when something is pasted in this <see cref="NumberBox" />. The pasted text is checked after it is in the box.</summary>
    /// <param name="sender">The number box.</param>
    /// <param name="e">The event data. The paste is cancelled if the event is handled.</param>
    protected virtual void OnClipboardPaste(object sender, TextControlPasteEventArgs e) => _isPasting = e is { Handled: false } && !IsReadOnly;

    /// <summary>Creates the formatter used when the box has no custom formatter.</summary>
    /// <returns>A formatter that uses the current culture to parse and display numbers.</returns>
    private static ValidateNumberFormatter GetRegionalSettingsAwareDecimalFormatter() => new();

    /// <summary>Checks that the changed formatter can also parse user input, and shows the value with it.</summary>
    /// <param name="newValue">The formatter assigned to the number box.</param>
    /// <exception cref="ArgumentException">The formatter does not implement <see cref="INumberParser"/>.</exception>
    private void OnNumberFormatterChanged(object newValue)
    {
        if (newValue is not INumberParser)
        {
            throw new ArgumentException(
                $"{nameof(NumberFormatter)} must implement {typeof(INumberParser)}",
                nameof(newValue));
        }

        if (Value is null)
        {
            return;
        }

        UpdateTextToValue();
    }

    /// <summary>Handles keyboard shortcuts for value stepping and validation.</summary>
    /// <param name="key">The released key.</param>
    /// <returns><see langword="true"/> when the key was handled.</returns>
    private bool HandleKeyUp(VirtualKey key) =>
        key switch
        {
            VirtualKey.PageUp => StepValueAndReturnTrue(LargeChange),
            VirtualKey.PageDown => StepValueAndReturnTrue(-LargeChange),
            VirtualKey.Up => StepValueAndReturnTrue(SmallChange),
            VirtualKey.Down => StepValueAndReturnTrue(-SmallChange),
            VirtualKey.Enter => ValidateInputAndReturnHandled(),
            _ => false,
        };

    /// <summary>Steps the value and reports the key as handled.</summary>
    /// <param name="change">The value change.</param>
    /// <returns><see langword="true"/>.</returns>
    private bool StepValueAndReturnTrue(double change)
    {
        StepValue(change);
        return true;
    }

    /// <summary>Validates editable text when enter commits input.</summary>
    /// <returns><see langword="true"/> when enter committed input.</returns>
    private bool ValidateInputAndReturnHandled()
    {
        if (TextWrapping == TextWrapping.Wrap)
        {
            return false;
        }

        ValidateInput();
        MoveCaretToTextEnd();
        return true;
    }

    /// <summary>Commits the typed text before stepping the value, then moves the caret to the end.</summary>
    /// <param name="change">The signed amount to add. The step starts from zero when the box is empty.</param>
    private void StepValue(double change)
    {
        // The step starts from the number that the user typed.
        ValidateInput();

        Value = (Value ?? 0D) + change;

        MoveCaretToTextEnd();
    }

    /// <summary>Displays the value rounded to the configured decimal places, or clears the text if the value is null.</summary>
    private void UpdateTextToValue()
    {
        var text = NumberBoxInput.Format(Value, NumberFormatter, MaxDecimalPlaces);
        if (string.Equals(text, Text, StringComparison.Ordinal))
        {
            return;
        }

        Text = text;
    }

    /// <summary>Turns the edited text into the value, or restores the text if it is not a number.</summary>
    private void ValidateInput()
    {
        var text = Text.Trim();

        if (text.Length == 0)
        {
            Value = null;
            return;
        }

        // The text can be rounded. Reading it back would then lose digits of the value.
        if (Value is not null && string.Equals(text, NumberBoxInput.Format(Value, NumberFormatter, MaxDecimalPlaces), StringComparison.Ordinal))
        {
            return;
        }

        var value = NumberBoxInput.Parse(text, (INumberParser)NumberFormatter, AcceptsExpression, CultureInfo.CurrentCulture);
        if (value is null && ValidationMode == NumberBoxValidationMode.Disabled)
        {
            return;
        }

        if (value is not null)
        {
            Value = NumberBoxInput.Limit(value, Minimum, Maximum);
        }

        UpdateTextToValue();
    }

    /// <summary>Places the caret after the last character of the displayed text.</summary>
    private void MoveCaretToTextEnd() => SelectionStart = Text.Length;

    /// <summary>Shows the step buttons that fit the placement mode and the focus.</summary>
    private void UpdateSpinButtonState() => _ = VisualStateManager.GoToState(
        this,
        NumberBoxInput.GetSpinButtonState(SpinButtonPlacementMode, IsEnabled && !IsReadOnly, HasFocus),
        false);
}
