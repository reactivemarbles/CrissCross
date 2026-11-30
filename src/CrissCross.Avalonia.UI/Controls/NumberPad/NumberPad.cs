// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a numeric keypad control for number input.</summary>
[System.Diagnostics.DebuggerDisplay("NumberPad: {Value}")]
public class NumberPad : TemplatedControl
{
    /// <summary>Property for <see cref="Value"/>.</summary>
    public static readonly StyledProperty<string> ValueProperty =
        AvaloniaProperty.Register<NumberPad, string>(nameof(Value), string.Empty);

    /// <summary>Property for <see cref="ButtonSize"/>.</summary>
    public static readonly StyledProperty<double> ButtonSizeProperty =
        AvaloniaProperty.Register<NumberPad, double>(nameof(ButtonSize), 48.0);

    /// <summary>Property for <see cref="Spacing"/>.</summary>
    public static readonly StyledProperty<double> SpacingProperty =
        AvaloniaProperty.Register<NumberPad, double>(nameof(Spacing), 4.0);

    /// <summary>Property for <see cref="ShowDecimal"/>.</summary>
    public static readonly StyledProperty<bool> ShowDecimalProperty =
        AvaloniaProperty.Register<NumberPad, bool>(nameof(ShowDecimal), true);

    /// <summary>Property for <see cref="NumberPressedCommand"/>.</summary>
    public static readonly StyledProperty<ICommand?> NumberPressedCommandProperty =
        AvaloniaProperty.Register<NumberPad, ICommand?>(nameof(NumberPressedCommand));

    /// <summary>Defines the <see cref="NumberPressed"/> event.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> NumberPressedEvent =
        RoutedEvent.Register<NumberPad, RoutedEventArgs>(nameof(NumberPressed), RoutingStrategies.Bubble);

    /// <summary>The template button for the digit 0.</summary>
    private global::Avalonia.Controls.Button? _button0;

    /// <summary>The template button for the digit 1.</summary>
    private global::Avalonia.Controls.Button? _button1;

    /// <summary>The template button for the digit 2.</summary>
    private global::Avalonia.Controls.Button? _button2;

    /// <summary>The template button for the digit 3.</summary>
    private global::Avalonia.Controls.Button? _button3;

    /// <summary>The template button for the digit 4.</summary>
    private global::Avalonia.Controls.Button? _button4;

    /// <summary>The template button for the digit 5.</summary>
    private global::Avalonia.Controls.Button? _button5;

    /// <summary>The template button for the digit 6.</summary>
    private global::Avalonia.Controls.Button? _button6;

    /// <summary>The template button for the digit 7.</summary>
    private global::Avalonia.Controls.Button? _button7;

    /// <summary>The template button for the digit 8.</summary>
    private global::Avalonia.Controls.Button? _button8;

    /// <summary>The template button for the digit 9.</summary>
    private global::Avalonia.Controls.Button? _button9;

    /// <summary>The template button for the decimal point.</summary>
    private global::Avalonia.Controls.Button? _buttonDecimal;

    /// <summary>The template button that removes the last character.</summary>
    private global::Avalonia.Controls.Button? _buttonBackspace;

    /// <summary>Occurs after <see cref="AppendDigit"/> adds a digit or a decimal point to the value.</summary>
    public event EventHandler<RoutedEventArgs>? NumberPressed
    {
        add => AddHandler(NumberPressedEvent, value);
        remove => RemoveHandler(NumberPressedEvent, value);
    }

    /// <summary>Gets or sets the text entered on the keypad. The default is an empty string.</summary>
    public string Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the size of each keypad button, in device-independent pixels. The default is 48.</summary>
    public double ButtonSize
    {
        get => GetValue(ButtonSizeProperty);
        set => SetValue(ButtonSizeProperty, value);
    }

    /// <summary>Gets or sets the spacing between buttons, in device-independent pixels. The default is 4.</summary>
    public double Spacing
    {
        get => GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to show the decimal button. The default is <see langword="true"/>.</summary>
    public bool ShowDecimal
    {
        get => GetValue(ShowDecimalProperty);
        set => SetValue(ShowDecimalProperty, value);
    }

    /// <summary>Gets or sets the command executed after a digit or decimal point is added. The command parameter is the added text.</summary>
    public ICommand? NumberPressedCommand
    {
        get => GetValue(NumberPressedCommandProperty);
        set => SetValue(NumberPressedCommandProperty, value);
    }

    /// <summary>Appends a digit to the value, raises <see cref="NumberPressed"/> and executes <see cref="NumberPressedCommand"/>.</summary>
    /// <param name="digit">The text to append. A "." is ignored if the value already contains a decimal point.</param>
    public void AppendDigit(string digit)
    {
        if (digit == "." && Value.Contains('.'))
        {
            return;
        }

        Value += digit;
        RaiseEvent(new(NumberPressedEvent));
        NumberPressedCommand?.Execute(digit);
    }

    /// <summary>Sets the value to an empty string.</summary>
    public void Clear() => Value = string.Empty;

    /// <summary>Removes the last character from the value. Does nothing if the value is empty.</summary>
    public void Backspace()
    {
        if (Value.Length == 0)
        {
            return;
        }

        Value = Value[..^1];
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnApplyTemplate(e);

        // Unsubscribe from old buttons
        UnsubscribeButtons();

        // Find and subscribe to new buttons
        _button0 = e.NameScope.Find<global::Avalonia.Controls.Button>("PART_Button0");
        _button1 = e.NameScope.Find<global::Avalonia.Controls.Button>("PART_Button1");
        _button2 = e.NameScope.Find<global::Avalonia.Controls.Button>("PART_Button2");
        _button3 = e.NameScope.Find<global::Avalonia.Controls.Button>("PART_Button3");
        _button4 = e.NameScope.Find<global::Avalonia.Controls.Button>("PART_Button4");
        _button5 = e.NameScope.Find<global::Avalonia.Controls.Button>("PART_Button5");
        _button6 = e.NameScope.Find<global::Avalonia.Controls.Button>("PART_Button6");
        _button7 = e.NameScope.Find<global::Avalonia.Controls.Button>("PART_Button7");
        _button8 = e.NameScope.Find<global::Avalonia.Controls.Button>("PART_Button8");
        _button9 = e.NameScope.Find<global::Avalonia.Controls.Button>("PART_Button9");
        _buttonDecimal = e.NameScope.Find<global::Avalonia.Controls.Button>("PART_ButtonDecimal");
        _buttonBackspace = e.NameScope.Find<global::Avalonia.Controls.Button>("PART_ButtonBackspace");

        SubscribeButtons();
    }

    /// <summary>Connects the click events of the template buttons to the keypad actions.</summary>
    private void SubscribeButtons()
    {
        SubscribeDigitButton(_button0, "0");
        SubscribeDigitButton(_button1, "1");
        SubscribeDigitButton(_button2, "2");
        SubscribeDigitButton(_button3, "3");
        SubscribeDigitButton(_button4, "4");
        SubscribeDigitButton(_button5, "5");
        SubscribeDigitButton(_button6, "6");
        SubscribeDigitButton(_button7, "7");
        SubscribeDigitButton(_button8, "8");
        SubscribeDigitButton(_button9, "9");
        SubscribeDigitButton(_buttonDecimal, ".");
        SubscribeBackspaceButton();
    }

    /// <summary>Subscribes a digit button when present.</summary>
    /// <param name="button">The button to subscribe.</param>
    /// <param name="digit">The digit appended by the button.</param>
    private void SubscribeDigitButton(global::Avalonia.Controls.Button? button, string digit)
    {
        if (button is null)
        {
            return;
        }

        button.Click += (_, _) => AppendDigit(digit);
    }

    /// <summary>Subscribes the backspace button when present.</summary>
    private void SubscribeBackspaceButton()
    {
        if (_buttonBackspace is null)
        {
            return;
        }

        _buttonBackspace.Click += (_, _) => Backspace();
    }

    /// <summary>Releases the references to the template buttons.</summary>
    private void UnsubscribeButtons()
    {
        // Clear references - event handlers will be garbage collected with the buttons
        _button0 = null;
        _button1 = null;
        _button2 = null;
        _button3 = null;
        _button4 = null;
        _button5 = null;
        _button6 = null;
        _button7 = null;
        _button8 = null;
        _button9 = null;
        _buttonDecimal = null;
        _buttonBackspace = null;
    }
}
