// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using Microsoft.UI.Dispatching;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Numeric Push Button.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class NumericPushButton : Microsoft.UI.Xaml.Controls.Button, INumberPadButton, IDisposable
{
    /// <summary>Defaults decimal points.</summary>
    public static readonly DependencyProperty DecimalPlacesProperty = DependencyProperty.Register(
        nameof(DecimalPlaces),
        typeof(int),
        typeof(NumericPushButton),
        new(0, static (d, _) => ((NumericPushButton)d).Refresh()));

    /// <summary>The error visible property.</summary>
    public static readonly DependencyProperty ErrorVisibleProperty = DependencyProperty.Register(
        nameof(ErrorVisible),
        typeof(Visibility),
        typeof(NumericPushButton),
        new(Visibility.Collapsed, static (d, _) => ((NumericPushButton)d).StartErrorTimer()));

    /// <summary>The mask color property.</summary>
    public static readonly DependencyProperty MaskColorProperty = DependencyProperty.Register(
        nameof(MaskColor),
        typeof(Brush),
        typeof(NumericPushButton),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.Black), static (d, _) => ((NumericPushButton)d).ApplyKeypadStyle()));

    /// <summary>Maximum of the size of value.</summary>
    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum),
        typeof(double?),
        typeof(NumericPushButton),
        new(double.MaxValue, static (d, _) => ((NumericPushButton)d).ApplyLimits()));

    /// <summary>Minimum size of value.</summary>
    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum),
        typeof(double?),
        typeof(NumericPushButton),
        new(double.MinValue, static (d, _) => ((NumericPushButton)d).ApplyLimits()));

    /// <summary>The units on new line property.</summary>
    public static readonly DependencyProperty UnitsOnNewLineProperty = DependencyProperty.Register(
        nameof(UnitsOnNewLine),
        typeof(bool),
        typeof(NumericPushButton),
        new(false, static (d, _) => ((NumericPushButton)d).Refresh()));

    /// <summary>The units on new line property.</summary>
    public static readonly DependencyProperty UseSeperateEditValueProperty = DependencyProperty.Register(
        nameof(UseSeperateEditValue),
        typeof(bool),
        typeof(NumericPushButton),
        new(false));

    /// <summary>Units Dependency Property.</summary>
    public static readonly DependencyProperty UnitsProperty = DependencyProperty.Register(
        nameof(Units),
        typeof(string),
        typeof(NumericPushButton),
        new("Units", static (d, _) => ((NumericPushButton)d).Refresh()));

    /// <summary>Value Change.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(NumericPushButton),
        new(0D, static (d, e) => ((NumericPushButton)d).OnValueChanged(e.Property, (double)e.NewValue, (double)e.OldValue)));

    /// <summary>Edited Value Change.</summary>
    public static readonly DependencyProperty EditedValueProperty = DependencyProperty.Register(
        nameof(EditedValue),
        typeof(double),
        typeof(NumericPushButton),
        new(0D, static (d, e) => ((NumericPushButton)d).OnValueChanged(e.Property, (double)e.NewValue, (double)e.OldValue)));

    /// <summary>The use criss cross theme manager property.</summary>
    public static readonly DependencyProperty UseCrissCrossThemeManagerProperty = DependencyProperty.Register(
        nameof(UseCrissCrossThemeManager),
        typeof(bool),
        typeof(NumericPushButton),
        new(true, static (d, _) => ((NumericPushButton)d).ApplyKeypadStyle()));

    /// <summary>The most decimal places that a value can be rounded to.</summary>
    private const int MaximumDecimalPlaces = 15;

    /// <summary>The timer used to clear the visible error state.</summary>
    private readonly DispatcherTimer _errorTimer = new() { Interval = TimeSpan.FromSeconds(ErrorVisibilityDelaySeconds) };

    /// <summary>The timer used to close the keypad of a disabled button.</summary>
    private readonly DispatcherTimer _isEnabledFalseTimer = new() { Interval = TimeSpan.FromMilliseconds(IsEnabledFalseDelayMilliseconds) };

    /// <summary>Initializes a new instance of the <see cref="NumericPushButton"/> class.</summary>
    public NumericPushButton()
    {
        DefaultStyleKey = typeof(NumericPushButton);
        ShowKeypad = ReactiveCommand.Create(OpenKeypad);
        _isEnabledFalseTimer.Tick += (_, _) => DisposeKeypad();
        _errorTimer.Tick += (_, _) => ErrorVisible = Visibility.Collapsed;
        Click += (_, _) => (ShowKeypad as System.Windows.Input.ICommand)?.Execute(null);
        IsEnabledChanged += (_, _) => OnEnabledChanged();
        Loaded += OnLoaded;
        Unloaded += UnloadedEvents.Create<NumericPushButton>(static element => element.OnUnloaded());
    }

    /// <summary>Gets a value indicating whether this instance is in design mode.</summary>
    /// <value>
    ///   <c>true</c> if this instance is in design mode; otherwise, <c>false</c>.
    /// </value>
    protected static bool InDesignMode => Windows.ApplicationModel.DesignMode.DesignModeEnabled;

    /// <summary>Disposes the keypad.</summary>
    public void DisposeKeypad()
    {
        _isEnabledFalseTimer.Stop();
        _keypad?.Dispose();
        _keypad = null;
    }

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Formats a value and its units.</summary>
    /// <param name="value">The value.</param>
    /// <param name="decimalPlaces">The number of decimal places, limited to 0 to 15.</param>
    /// <param name="units">The units.</param>
    /// <param name="unitsOnNewLine">Whether the units start a new line.</param>
    /// <returns>The text.</returns>
    internal static string FormatContent(double value, int decimalPlaces, string? units, bool unitsOnNewLine)
    {
        var rounded = Math.Round(value, Math.Clamp(decimalPlaces, 0, MaximumDecimalPlaces));
        return $"{rounded}{(unitsOnNewLine ? "\r\n" : " ")}{units}";
    }

    /// <summary>Selects an allowed value.</summary>
    /// <param name="value">The requested value.</param>
    /// <param name="fallback">The previous value.</param>
    /// <param name="minimum">The lower limit, or null for no limit.</param>
    /// <param name="maximum">The upper limit, or null for no limit.</param>
    /// <returns>The requested value if it is within the limits; otherwise, the previous value, moved within the limits.</returns>
    internal static double Coerce(double value, double fallback, double? minimum, double? maximum)
    {
        var low = minimum ?? double.MinValue;
        var high = maximum ?? double.MaxValue;
        return value >= low && value <= high ? value : Math.Max(low, Math.Min(high, fallback));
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

        _errorTimer.Stop();
        _isEnabledFalseTimer.Stop();
        _valueD.Dispose();
        _valueF.Dispose();
        DisposeKeypad();
    }

    /// <summary>Opens the keypad and closes the previous one.</summary>
    private void OpenKeypad()
    {
        if (Volatile.Read(ref _disposedValue) != 0)
        {
            return;
        }

        DisposeKeypad();
        _keypad = new(this);
        ApplyKeypadStyle();
    }

    /// <summary>Applies the mask color and the theme setting to the open keypad.</summary>
    private void ApplyKeypadStyle()
    {
        _keypad?.MaskColor = MaskColor;
        _keypad?.UseCrissCrossThemeManager = UseCrissCrossThemeManager;
    }

    /// <summary>Updates the text and the open keypad.</summary>
    private void Refresh()
    {
        _ = this.UpdateSpinButtonContent();
        _keypad?.Refresh();
    }

    /// <summary>Moves the value within the new limits.</summary>
    private void ApplyLimits()
    {
        var value = Value;
        var coerced = Coerce(value, value, Minimum, Maximum);
        if (!DoubleComparison.AreClose(value, coerced))
        {
            Value = coerced;
        }

        _keypad?.Refresh();
    }

    /// <summary>Accepts a value within the limits and rejects other values.</summary>
    /// <param name="property">The value or the edited value.</param>
    /// <param name="value">The new value.</param>
    /// <param name="oldValue">The previous value.</param>
    private void OnValueChanged(DependencyProperty property, double value, double oldValue)
    {
        if (DoubleComparison.AreClose(value, oldValue))
        {
            return;
        }

        var coerced = Coerce(value, oldValue, Minimum, Maximum);
        if (!DoubleComparison.AreClose(value, coerced))
        {
            SetValue(property, coerced);
            return;
        }

        _ = this.UpdateSpinButtonContent();
        PublishValue();
        ValueChanged?.Invoke(this, new(UserChanged, Value));
        UserChanged = false;
    }

    /// <summary>Publishes the value to the observers.</summary>
    private void PublishValue()
    {
        if (Volatile.Read(ref _disposedValue) != 0)
        {
            return;
        }

        _valueD.OnNext((UserChanged, Value));
        _valueF.OnNext((UserChanged, (float)Value));
    }

    /// <summary>Hides a visible error after a delay.</summary>
    private void StartErrorTimer()
    {
        _errorTimer.Stop();
        if (ErrorVisible == Visibility.Collapsed)
        {
            return;
        }

        _errorTimer.Start();
    }

    /// <summary>Closes the keypad after a delay when the command of the button is no longer available.</summary>
    /// <remarks>An open keypad also disables its button, which must not close the keypad.</remarks>
    private void OnEnabledChanged()
    {
        _isEnabledFalseTimer.Stop();
        if (IsEnabled || _keypad is null || Command?.CanExecute(CommandParameter) != false)
        {
            return;
        }

        _isEnabledFalseTimer.Start();
    }

    /// <summary>Shows and publishes the initial value.</summary>
    /// <param name="sender">The button.</param>
    /// <param name="e">Not used.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _ = this.UpdateSpinButtonContent();
        PublishValue();
    }

    /// <summary>Stops the timers and hides the error when the button leaves the window.</summary>
    private void OnUnloaded()
    {
        _isEnabledFalseTimer.Stop();
        ErrorVisible = Visibility.Collapsed;
    }
}
