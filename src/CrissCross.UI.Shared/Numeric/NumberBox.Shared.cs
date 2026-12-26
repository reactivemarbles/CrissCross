// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shares the common NumberBox contract and behavior.</summary>
public partial class NumberBox
{
    /// <summary>Property for <see cref="Maximum"/>.</summary>
    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum),
        typeof(double),
        typeof(NumberBox),
        new(double.MaxValue));

    /// <summary>Property for <see cref="Minimum"/>.</summary>
    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum),
        typeof(double),
        typeof(NumberBox),
        new(double.MinValue));

    /// <summary>Property for <see cref="AcceptsExpression"/>.</summary>
    public static readonly DependencyProperty AcceptsExpressionProperty = DependencyProperty.Register(
        nameof(AcceptsExpression),
        typeof(bool),
        typeof(NumberBox),
        new(true));

    /// <summary>Property for <see cref="ValidationMode"/>.</summary>
    public static readonly DependencyProperty ValidationModeProperty = DependencyProperty.Register(
        nameof(ValidationMode),
        typeof(NumberBoxValidationMode),
        typeof(NumberBox),
        new(NumberBoxValidationMode.InvalidInputOverwritten));

    /// <summary>Gets or sets the edited number, or null for an empty box.</summary>
    /// <remarks>Values outside the minimum or maximum are clamped. Bindings use two-way updates by default.</remarks>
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

    /// <summary>Gets or sets a value indicating whether expression input is requested.</summary>
    /// <remarks>The input path passes text to the number parser. This flag does not make the default parser evaluate formulas.</remarks>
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

    /// <summary>Gets or sets the requested validation mode. The built-in validation does not branch on this setting.</summary>
    public NumberBoxValidationMode ValidationMode
    {
        get => (NumberBoxValidationMode)GetValue(ValidationModeProperty);
        set => SetValue(ValidationModeProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Creates the formatter used when the box has no custom formatter.</summary>
    /// <returns>A formatter that uses the current culture to parse and display numbers.</returns>
    private static ValidateNumberFormatter GetRegionalSettingsAwareDecimalFormatter() => new();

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
}
