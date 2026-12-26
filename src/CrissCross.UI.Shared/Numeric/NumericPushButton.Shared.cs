// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !REACTIVE_SHIM
using ReactiveUI;
#endif
#if REACTIVE_SHIM
using DoubleReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<(bool UserChanged, double Value)>;
using FloatReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<(bool UserChanged, float Value)>;
#else
using DoubleReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<(bool UserChanged, double Value)>;
using FloatReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<(bool UserChanged, float Value)>;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shares the common NumericPushButton contract and behavior.</summary>
public partial class NumericPushButton
{
    /// <summary>The error text property.</summary>
    public static readonly DependencyProperty ErrorTextProperty = DependencyProperty.Register(
        nameof(ErrorText),
        typeof(string),
        typeof(NumericPushButton),
        new("Action disallowed - Please press and hold safety button first"));

    /// <summary>The show keypad property.</summary>
    public static readonly DependencyProperty ShowKeypadProperty = DependencyProperty.Register(
        nameof(ShowKeypad),
        typeof(ReactiveCommand<Unit, Unit>),
        typeof(NumericPushButton),
        new(null));

    /// <summary>Delay before collapsing the keypad after the owner is disabled.</summary>
    private const int IsEnabledFalseDelayMilliseconds = 100;

    /// <summary>Delay before hiding the error state.</summary>
    private const int ErrorVisibilityDelaySeconds = 2;

    /// <summary>Publishes double-precision changes and whether the user made them.</summary>
    private readonly DoubleReplaySignal _valueD = new(1);

    /// <summary>Publishes single-precision changes and whether the user made them.</summary>
    private readonly FloatReplaySignal _valueF = new(1);

    /// <summary>The keypad currently owned by the button, if any.</summary>
    private NumberPad? _keypad;

    /// <summary>Prevents disposal from releasing the same resources twice.</summary>
    private int _disposedValue;

    /// <summary>Value changed and if user changed it</summary>
    public event EventHandler<NumberPadValueChangedEventArgs>? ValueChanged;

    /// <summary>Gets or sets a value indicating whether [use criss cross theme manager].</summary>
    /// <value>
    ///   <c>true</c> if [use criss cross theme manager]; otherwise, <c>false</c>.
    /// </value>
    [Description("Gets or sets a value indicating whether to use CrissCross Theme Manager or not")]
    [Category("Common")]
    public bool UseCrissCrossThemeManager
    {
        get => (bool)GetValue(UseCrissCrossThemeManagerProperty);
        set => SetValue(UseCrissCrossThemeManagerProperty, value);
    }

    /// <summary>Gets or sets how many decimal places to visualize.</summary>
    [Description("Gets or sets how many decimal places to visualize")]
    [Category("Common")]
    public int DecimalPlaces
    {
        get => (int)GetValue(DecimalPlacesProperty);
        set => SetValue(DecimalPlacesProperty, value);
    }

    /// <summary>Gets or sets the error text.</summary>
    /// <value>The error text.</value>
    [Description("Gets or sets the Error Text")]
    [Category("Common")]
    public string ErrorText
    {
        get => (string)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Gets or sets the error visible.</summary>
    /// <value>The error visible.</value>
    [Description("Gets or sets the Error Visibility.")]
    [Category("Common")]
    public Visibility ErrorVisible
    {
        get => (Visibility)GetValue(ErrorVisibleProperty);
        set => SetValue(ErrorVisibleProperty, value);
    }

    /// <summary>Gets or sets the color of the mask.</summary>
    /// <value>The color of the mask.</value>
    [Description("Sets MaskColor of the Keypad")]
    [Category("Brush")]
    public Brush MaskColor
    {
        get => (Brush)GetValue(MaskColorProperty);
        set => SetValue(MaskColorProperty, value);
    }

    /// <summary>Gets or sets the Maximum value allowed.</summary>
    [Description("Gets or sets the Maximum value allowed")]
    [Category("Common")]
    public double? Maximum
    {
        get => (double?)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    /// <summary>Gets or sets the Minimum value.</summary>
    [Description("Gets or sets the Minimum value allowed")]
    [Category("Common")]
    public double? Minimum
    {
        get => (double?)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    /// <summary>Gets or sets the show keypad.</summary>
    /// <value>The show keypad.</value>
    public ReactiveCommand<Unit, Unit> ShowKeypad
    {
        get => (ReactiveCommand<Unit, Unit>)GetValue(ShowKeypadProperty);
        set => SetValue(ShowKeypadProperty, value);
    }

    /// <summary>Gets or sets the Units to display.</summary>
    [Description("Gets or sets the Units to display")]
    [Category("Common")]
    public string Units
    {
        get => (string)GetValue(UnitsProperty);
        set => SetValue(UnitsProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether [units on new line].</summary>
    /// <value><c>true</c> if [units on new line]; otherwise, <c>false</c>.</value>
    [Description("Gets or sets a value indicating whether units is on a new line or not")]
    [Category("Common")]
    public bool UnitsOnNewLine
    {
        get => (bool)GetValue(UnitsOnNewLineProperty);
        set => SetValue(UnitsOnNewLineProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether [units on new line].</summary>
    /// <value><c>true</c> if [units on new line]; otherwise, <c>false</c>.</value>
    [Description("Gets or sets a value indicating whether edited value and value are stored seperately or not")]
    [Category("Common")]
    public bool UseSeperateEditValue
    {
        get => (bool)GetValue(UseSeperateEditValueProperty);
        set => SetValue(UseSeperateEditValueProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user changed.</summary>
    /// <value><c>true</c> if [user changed]; otherwise, <c>false</c>.</value>
    public bool UserChanged { get; set; }

    /// <summary>Gets or sets the Value of Button.</summary>
    [Description("Gets or sets the Value of Button")]
    [Category("Common")]
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the Value of Button.</summary>
    [Description("Gets or sets the Edited Value of Button")]
    [Category("Common")]
    public double EditedValue
    {
        get => (double)GetValue(EditedValueProperty);
        set => SetValue(EditedValueProperty, value);
    }

    /// <summary>Gets the value double observable and if the user changed it.</summary>
    /// <value>The value double observable.</value>
    public IObservable<(bool UserChanged, double Value)> ValueDoubleObservable => _valueD;

    /// <summary>Gets the value single.</summary>
    /// <value>The value single.</value>
    public float ValueSingle => (float)(double)GetValue(ValueProperty);

    /// <summary>Gets the value single observable and if the user changed it.</summary>
    /// <value>The value single observable.</value>
    public IObservable<(bool UserChanged, float Value)> ValueSingleObservable => _valueF;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
