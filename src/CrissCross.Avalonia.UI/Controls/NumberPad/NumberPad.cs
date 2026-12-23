// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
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

    /// <summary>The largest digit on the pad.</summary>
    private const int LargestDigit = 9;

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
        if (NumberPressedCommand is not { } command || !command.CanExecute(digit))
        {
            return;
        }

        command.Execute(digit);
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

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnApplyTemplate(e);
        for (var number = 0; number <= LargestDigit; number++)
        {
            var digit = number.ToString(CultureInfo.InvariantCulture);
            OnClick(e.NameScope, $"PART_Button{digit}", () => AppendDigit(digit));
        }

        OnClick(e.NameScope, "PART_ButtonDecimal", () => AppendDigit("."));
        OnClick(e.NameScope, "PART_ButtonBackspace", Backspace);
    }

    /// <summary>Runs an action when a button of the template is clicked. A template may leave the button out.</summary>
    /// <param name="scope">The template's names.</param>
    /// <param name="name">The button's name.</param>
    /// <param name="action">The action to run.</param>
    private static void OnClick(INameScope scope, string name, Action action)
    {
        if (scope.Find<global::Avalonia.Controls.Button>(name) is not { } button)
        {
            return;
        }

        button.Click += (_, _) => action();
    }
}
