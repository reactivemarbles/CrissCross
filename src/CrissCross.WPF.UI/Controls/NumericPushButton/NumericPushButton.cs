// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using System.Windows.Threading;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Numeric Push Button.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class NumericPushButton : System.Windows.Controls.Button, INumberPadButton, IDisposable
{
    /// <summary>Defaults decimal points.</summary>
    public static readonly DependencyProperty DecimalPlacesProperty = DependencyProperty.Register(
        nameof(DecimalPlaces),
        typeof(int),
        typeof(NumericPushButton),
        new UIPropertyMetadata(0, UpdateDecimalPlaces));

    /// <summary>The error visible property.</summary>
    public static readonly DependencyProperty ErrorVisibleProperty = DependencyProperty.Register(
        nameof(ErrorVisible),
        typeof(Visibility),
        typeof(NumericPushButton),
        new(Visibility.Hidden));

    /// <summary>The mask color property.</summary>
    public static readonly DependencyProperty MaskColorProperty = DependencyProperty.Register(
        nameof(MaskColor),
        typeof(Brush),
        typeof(NumericPushButton),
        new(Brushes.Black, UpdateMask));

    /// <summary>Maximum of the size of value.</summary>
    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum),
        typeof(double?),
        typeof(NumericPushButton),
        new UIPropertyMetadata(double.MaxValue, MaximumChanged));

    /// <summary>Minimum size of value.</summary>
    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum),
        typeof(double?),
        typeof(NumericPushButton),
        new UIPropertyMetadata(double.MinValue, MinimumChanged));

    /// <summary>The units on new line property.</summary>
    public static readonly DependencyProperty UnitsOnNewLineProperty = DependencyProperty.Register(
        nameof(UnitsOnNewLine),
        typeof(bool),
        typeof(NumericPushButton),
        new(false, UpdateNewLine));

    /// <summary>The units on new line property.</summary>
    public static readonly DependencyProperty UseSeperateEditValueProperty = DependencyProperty.Register(
        nameof(UseSeperateEditValue),
        typeof(bool),
        typeof(NumericPushButton),
        new(false, UpdateValue));

    /// <summary>Units Dependency Property.</summary>
    public static readonly DependencyProperty UnitsProperty = DependencyProperty.Register(
        nameof(Units),
        typeof(string),
        typeof(NumericPushButton),
        new("Units", UnitsChanged));

    /// <summary>Value Change.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(NumericPushButton),
        new(0D, UpdateValue));

    /// <summary>Edited Value Change.</summary>
    public static readonly DependencyProperty EditedValueProperty = DependencyProperty.Register(
        nameof(EditedValue),
        typeof(double),
        typeof(NumericPushButton),
        new(0D, UpdateValue));

    /// <summary>The use criss cross theme manager property.</summary>
    public static readonly DependencyProperty UseCrissCrossThemeManagerProperty = DependencyProperty.Register(
        nameof(UseCrissCrossThemeManager),
        typeof(bool),
        typeof(NumericPushButton),
        new(true, UpdateUseCrissCross));

    /// <summary>Owns subscriptions that end when the button is disposed.</summary>
    private readonly CompositeDisposable _keypadDisposable = [];

    /// <summary>The timer used to clear the visible error state.</summary>
    private DispatcherTimer _errrorTimer = null!;

    /// <summary>The timer used for temporary button disablement.</summary>
    private DispatcherTimer _isEnabledFalseTimer = null!;

    /// <summary>Initializes a new instance of the <see cref="NumericPushButton"/> class.</summary>
    public NumericPushButton() => DefaultStyleKey = typeof(NumericPushButton);

    /// <summary>Gets a value indicating whether this instance is in design mode.</summary>
    /// <value>
    ///   <c>true</c> if this instance is in design mode; otherwise, <c>false</c>.
    /// </value>
    protected bool InDesignMode => DesignerProperties.GetIsInDesignMode(this);

    /// <summary>Disposes the keypad.</summary>
    public void DisposeKeypad()
    {
        _keypad?.Dispose();
        _keypad = null;
    }

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Disposes the specified disposing.</summary>
    /// <param name="disposing">if set to <c>true</c> [disposing].</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposedValue, 1) != 0)
        {
            return;
        }

        if (!disposing)
        {
            return;
        }

        _errrorTimer?.Stop();
        _isEnabledFalseTimer?.Stop();
        _valueD.Dispose();
        _valueF.Dispose();
        _keypad?.Dispose();
        _keypadDisposable.Dispose();
    }

    /// <summary>Maximum Changed Dependency.</summary>
    /// <param name="d">Dependency Object.</param>
    /// <param name="e">Dependency Property Changed Event Arguments.</param>
    private static void MaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NumericPushButton sb || sb._keypad is not NumberPad keypad || e.NewValue is not double max)
        {
            return;
        }

        keypad.Value.Maximum = max;
        if (sb.Value <= max)
        {
            return;
        }

        sb.Value = max;
        keypad.Value.Value = sb.Value;
    }

    /// <summary>The minimum Changed.</summary>
    /// <param name="d">Dependency Object.</param>
    /// <param name="e">Dependency Property Changed Event Arguments.</param>
    private static void MinimumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NumericPushButton sb || sb._keypad is not NumberPad keypad || e.NewValue is not double minVal)
        {
            return;
        }

        keypad.Value.Minimum = minVal;
        if (sb.Value >= minVal)
        {
            return;
        }

        sb.Value = minVal;
        keypad.Value.Value = minVal;
    }

    /// <summary>Change the units displayed.</summary>
    /// <param name="d">Dependency Object.</param>
    /// <param name="e">Dependency Property Changed Event Arguments.</param>
    private static void UnitsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NumericPushButton sb || e.OldValue == e.NewValue)
        {
            return;
        }

        if (sb._keypad is not null)
        {
            sb._keypad.Unit.Content = e.NewValue.ToString();
        }

        _ = sb.UpdateSpinButtonContent();
    }

    /// <summary>Update the decimals.</summary>
    /// <param name="d">the dependency object.</param>
    /// <param name="e">Dependency Property Changed Event Arguments.</param>
    private static void UpdateDecimalPlaces(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NumericPushButton sb || sb._keypad is not NumberPad keypad || e.OldValue == e.NewValue)
        {
            return;
        }

        keypad.Value.MaxDecimalPlaces = (int)e.NewValue;
        _ = sb.UpdateSpinButtonContent();
    }

    /// <summary>Updates the mask.</summary>
    /// <param name="d">The dependency object.</param>
    /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
    private static void UpdateMask(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NumericPushButton c || c._keypad is not NumberPad keypad)
        {
            return;
        }

        c.MaskColor = (Brush)e.NewValue;
        keypad.MaskColor = c.MaskColor;
    }

    /// <summary>Updates the new line.</summary>
    /// <param name="d">The dependency object.</param>
    /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
    private static void UpdateNewLine(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NumericPushButton sb || e.OldValue == e.NewValue)
        {
            return;
        }

        _ = sb.UpdateSpinButtonContent();
    }

    /// <summary>Updates the use criss cross.</summary>
    /// <param name="d">The d.</param>
    /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
    private static void UpdateUseCrissCross(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NumericPushButton c || c._keypad is not NumberPad keypad)
        {
            return;
        }

        c.UseCrissCrossThemeManager = (bool)e.NewValue;
        keypad.UseCrissCrossThemeManager = c.UseCrissCrossThemeManager;
    }

    /// <summary>Updates the Value that was changed.</summary>
    /// <param name="d">the dependency object.</param>
    /// <param name="e">Dependency Property Changed Event Arguments.</param>
    private static void UpdateValue(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (
            e.NewValue is not double newdbl
            || e.OldValue is not double olddbl
            || DoubleComparison.AreClose(newdbl, olddbl)
            || d is not NumericPushButton sb)
        {
            return;
        }

        if (newdbl <= sb.Maximum && newdbl >= sb.Minimum)
        {
            sb.UpdateText();
        }
        else
        {
            sb.Value = olddbl;
        }
    }

    /// <summary>Update the text of button.</summary>
    private void UpdateText()
    {
        _ = this.UpdateSpinButtonContent();
        var v = (UserChanged, Value);
        if (_valueD.HasObservers)
        {
            _valueD.OnNext(v);
        }

        if (_valueF.HasObservers)
        {
            _valueF.OnNext((UserChanged, (float)Value));
        }

        ValueChanged?.Invoke(this, new NumberPadValueChangedEventArgs(UserChanged, Value));
        UserChanged = false;
    }
}
