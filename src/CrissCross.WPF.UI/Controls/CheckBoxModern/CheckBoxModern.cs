// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays a check box with custom symbols, command support and optional warning feedback.</summary>
/// <seealso cref="Control"/>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class CheckBoxModern : Control, ICommandSource, IDisposable
{
    /// <summary>Property for <see cref="AutoTextFontSize"/>.</summary>
    public static readonly DependencyProperty AutoTextFontSizeProperty = DependencyProperty.Register(
        nameof(AutoTextFontSize),
        typeof(bool),
        typeof(CheckBoxModern),
        new(false, UpdateFontSize));

    /// <summary>Property for <see cref="BoxSize"/>.</summary>
    public static readonly DependencyProperty BoxSizeProperty = DependencyProperty.Register(
        nameof(BoxSize),
        typeof(double),
        typeof(CheckBoxModern),
        new(40D, UpdateBoxSize));

    /// <summary>Property for <see cref="CheckBackground"/>.</summary>
    public static readonly DependencyProperty CheckBackgroundProperty = DependencyProperty.Register(
        nameof(CheckBackground),
        typeof(Brush),
        typeof(CheckBoxModern),
        new(Brushes.White));

    /// <summary>Property for <see cref="IsCheckedBackground"/>.</summary>
    public static readonly DependencyProperty IsCheckedBackgroundProperty = DependencyProperty.Register(
        nameof(IsCheckedBackground),
        typeof(Brush),
        typeof(CheckBoxModern),
        new(Brushes.LightGray));

    /// <summary>Property for <see cref="CheckBoxTickFontSize"/>.</summary>
    public static readonly DependencyProperty CheckBoxTickFontSizeProperty = DependencyProperty.Register(
        nameof(CheckBoxTickFontSize),
        typeof(double),
        typeof(CheckBoxModern),
        new UIPropertyMetadata(40D));

    /// <summary>Property for <see cref="Checked"/>.</summary>
    public static readonly DependencyProperty CheckedProperty = DependencyProperty.Register(
        nameof(Checked),
        typeof(bool),
        typeof(CheckBoxModern),
        new FrameworkPropertyMetadata(
            false,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            CheckedPropertyChanged));

    /// <summary>Property for <see cref="CheckedSymbol"/>.</summary>
    public static readonly DependencyProperty CheckedSymbolProperty = DependencyProperty.Register(
        nameof(CheckedSymbol),
        typeof(Icons),
        typeof(CheckBoxModern),
        new(Icons.Tick, UpdateTickSymbol));

    /// <summary>Property for <see cref="CommandParameter"/>.</summary>
    public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register(
        nameof(CommandParameter),
        typeof(object),
        typeof(CheckBoxModern),
        new UIPropertyMetadata(null));

    /// <summary>Property for <see cref="Command"/>.</summary>
    public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
        nameof(Command),
        typeof(ICommand),
        typeof(CheckBoxModern),
        new UIPropertyMetadata(null));

    /// <summary>Property for <see cref="CommandTarget"/>.</summary>
    public static readonly DependencyProperty CommandTargetProperty = DependencyProperty.Register(
        nameof(CommandTarget),
        typeof(IInputElement),
        typeof(CheckBoxModern),
        new UIPropertyMetadata(null));

    /// <summary>Property for <see cref="DisabledState"/>.</summary>
    public static readonly DependencyProperty DisabledStateProperty = DependencyProperty.Register(
        nameof(DisabledState),
        typeof(DisabledState),
        typeof(CheckBoxModern),
        new(DisabledState.Ignore));

    /// <summary>Property for <see cref="DockSide"/>.</summary>
    public static readonly DependencyProperty DockSideProperty = DependencyProperty.Register(
        nameof(DockSide),
        typeof(Dock),
        typeof(CheckBoxModern),
        new(Dock.Left));

    /// <summary>Property for <see cref="RadioButtonStyle"/>.</summary>
    public static readonly DependencyProperty RadioButtonStyleProperty = DependencyProperty.Register(
        nameof(RadioButtonStyle),
        typeof(bool),
        typeof(CheckBoxModern),
        new(false));

    /// <summary>Property for <see cref="Stroke"/>.</summary>
    public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register(
        nameof(Stroke),
        typeof(Brush),
        typeof(CheckBoxModern),
        new UIPropertyMetadata(Brushes.Black));

    /// <summary>Property for <see cref="StrokeThickness"/>.</summary>
    public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register(
        nameof(StrokeThickness),
        typeof(double),
        typeof(CheckBoxModern),
        new UIPropertyMetadata(1D));

    /// <summary>Property for <see cref="Text"/>.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(CheckBoxModern),
        new(string.Empty));

    /// <summary>Property for <see cref="TickText"/>.</summary>
    public static readonly DependencyProperty TickTextProperty = DependencyProperty.Register(
        nameof(TickText),
        typeof(string),
        typeof(CheckBoxModern),
        new(string.Empty));

    /// <summary>Property for <see cref="UncheckedSymbol"/>.</summary>
    public static readonly DependencyProperty UncheckedSymbolProperty = DependencyProperty.Register(
        nameof(UncheckedSymbol),
        typeof(Icons),
        typeof(CheckBoxModern),
        new(Icons.None, UpdateTickSymbol));

    /// <summary>Property for <see cref="WarningVisible"/>.</summary>
    public static readonly DependencyProperty WarningVisibleProperty = DependencyProperty.Register(
        nameof(WarningVisible),
        typeof(Visibility),
        typeof(CheckBoxModern),
        new(Visibility.Collapsed));

    /// <summary>The RGB channel used for the disabled check background.</summary>
    private const byte DisabledColorChannel = 137;

    /// <summary>The blue RGB channel used for the hover check background.</summary>
    private const byte HoverBlueChannel = 253;

    /// <summary>The green RGB channel used for the hover check background.</summary>
    private const byte HoverGreenChannel = 230;

    /// <summary>The red RGB channel used for the hover check background.</summary>
    private const byte HoverRedChannel = 190;

    /// <summary>The font-size scale used when automatic text sizing is enabled.</summary>
    private const double AutomaticFontSizeScale = 0.6D;

    /// <summary>The delay before applying disabled-state behavior.</summary>
    private const int DisabledStateDelayMilliseconds = 100;

    /// <summary>The duration that warning feedback remains visible.</summary>
    private const int WarningDisplayMilliseconds = 2000;

    /// <summary>Publishes the initial state on load and results from accepted check requests.</summary>
    private readonly Signal<CheckBoxResultEventArgs> _isChecked = new();

    /// <summary>Owns the input, load and command subscriptions.</summary>
    private readonly CompositeDisposable _disposables = [];

    /// <summary>Remembers the label font size so it can be restored when automatic sizing is turned off.</summary>
    private double _lastFontSize;

    /// <summary>Records whether a delayed disabled-state change is pending.</summary>
    private bool _startedTime;

    /// <summary>Prevents disposal from releasing the same subscriptions twice.</summary>
    private int _disposedValue;

    /// <summary>Initializes static members of the <see cref="CheckBoxModern"/> class.</summary>
    static CheckBoxModern() =>
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(CheckBoxModern),
            new FrameworkPropertyMetadata(typeof(CheckBoxModern)));

    /// <summary>Initializes a new instance of the <see cref="CheckBoxModern"/> class.</summary>
    public CheckBoxModern()
    {
        ObserveInput();
        ObserveLoaded();
        ObservePointerState();
    }

    /// <summary>Occurs after the control accepts a check request. Assigning <see cref="Checked"/> directly does not raise it.</summary>
    /// <remarks>The event reports the requested value. <see cref="TriggerDisabled"/> can keep the box unchecked even for a checked request.</remarks>
    public event EventHandler<CheckBoxResultEventArgs>? ValueChanged;

    /// <summary>Gets or sets a value indicating whether the label font size follows the box size.</summary>
    /// <value>True to size the label to 60% of the box size; otherwise, false. The default is false.</value>
    /// <remarks>Turning automatic sizing off restores the label size saved when it was turned on.</remarks>
    [Description("Gets or sets a value indicating whether [automatic text font size].")]
    [Category("Common")]
    public bool AutoTextFontSize
    {
        get => (bool)GetValue(AutoTextFontSizeProperty);
        set => SetValue(AutoTextFontSizeProperty, value);
    }

    /// <summary>Gets or sets the width and height of the check indicator.</summary>
    /// <value>The size in device-independent pixels. The default is 40.</value>
    /// <remarks>Changing the box size resets the symbol font size to match it.</remarks>
    [Description("Gets or sets the size of the box.")]
    [Category("Common")]
    public double BoxSize
    {
        get => (double)GetValue(BoxSizeProperty);
        set => SetValue(BoxSizeProperty, value);
    }

    /// <summary>Gets or sets the fill of the check indicator when unchecked.</summary>
    /// <value>The brush. Input and enabled-state changes can replace it.</value>
    public Brush CheckBackground
    {
        get => (Brush)GetValue(CheckBackgroundProperty);
        set => SetValue(CheckBackgroundProperty, value);
    }

    /// <summary>Gets or sets the fill of the check indicator when checked.</summary>
    public Brush IsCheckedBackground
    {
        get => (Brush)GetValue(IsCheckedBackgroundProperty);
        set => SetValue(IsCheckedBackgroundProperty, value);
    }

    /// <summary>Gets or sets the font size of the check symbol.</summary>
    /// <value>The font size in device-independent pixels. The default is 40.</value>
    /// <remarks>Set this after setting <see cref="BoxSize"/> if the symbol needs a different size from the box.</remarks>
    [Description(
        "Gets the size of the CheckBox tick font. Reset this when changing the box size "
            + "to update the font size automatically.")]
    [Category("Common")]
    public double CheckBoxTickFontSize
    {
        get => (double)GetValue(CheckBoxTickFontSizeProperty);
        set => SetValue(CheckBoxTickFontSizeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the box is checked. The default is false.</summary>
    /// <remarks>Assignments update the displayed symbol. Bindings to this property are two-way by default.</remarks>
    [Description("Gets or sets a value indicating whether the value of the box is checked")]
    [Category("Common")]
    public bool Checked
    {
        get => (bool)GetValue(CheckedProperty);
        set => SetValue(CheckedProperty, value);
    }

    /// <summary>Gets or sets the symbol displayed when the box is checked. The default is a tick.</summary>
    [Description(" Gets or sets the checked symbol.")]
    [Category("Common")]
    public Icons CheckedSymbol
    {
        get => (Icons)GetValue(CheckedSymbolProperty);
        set => SetValue(CheckedSymbolProperty, value);
    }

    /// <summary>Gets or sets the command that runs when the control accepts a check request.</summary>
    /// <remarks>The control checks whether the command can run using null. It runs the command with the parameter or the check result.</remarks>
    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the value passed to the command. If null, the control passes the check result.</summary>
    public object CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>Gets or sets the command target exposed through <see cref="ICommandSource"/>.</summary>
    /// <remarks>The check box does not pass this target when it runs its command.</remarks>
    public IInputElement CommandTarget
    {
        get => (IInputElement)GetValue(CommandTargetProperty);
        set => SetValue(CommandTargetProperty, value);
    }

    /// <summary>Gets or sets the checked state the control requests after it becomes disabled.</summary>
    /// <value><c>Ignore</c> to keep the state, <c>Checked</c> to request a check, or <c>UnChecked</c> to request a clear. The default is <c>Ignore</c>.</value>
    /// <remarks>The control waits 100 milliseconds. It skips the request if it has become enabled and remains enabled.</remarks>
    [Description("Gets or sets a value used when the box disabled of Ignored, Checked or UnChecked")]
    [Category("Common")]
    public DisabledState DisabledState
    {
        get => (DisabledState)GetValue(DisabledStateProperty);
        set => SetValue(DisabledStateProperty, value);
    }

    /// <summary>Gets or sets where the check indicator sits relative to the label. The default is left.</summary>
    [Description("Gets or sets the dock side.")]
    [Category("Common")]
    public Dock DockSide
    {
        get => (Dock)GetValue(DockSideProperty);
        set => SetValue(DockSideProperty, value);
    }

    /// <summary>Gets the stream of check results. Subscribers present at load also receive the initial checked state.</summary>
    /// <remarks>The stream reports accepted requests. Assigning <see cref="Checked"/> directly does not publish a result.</remarks>
    [Description("Gets or sets the is checked.")]
    [Category("Common")]
    public IObservable<CheckBoxResultEventArgs> IsChecked => _isChecked;

    /// <summary>Gets or sets a value indicating whether the check indicator is round rather than square.</summary>
    /// <value>True for a round, radio-button appearance; otherwise, false. The default is false.</value>
    /// <remarks>This setting changes the appearance only. It does not group this control with other controls.</remarks>
    [Description("Gets or sets the is checked.")]
    [Category("Common")]
    public bool RadioButtonStyle
    {
        get => (bool)GetValue(RadioButtonStyleProperty);
        set => SetValue(RadioButtonStyleProperty, value);
    }

    /// <summary>Gets or sets the outline brush for the round check indicator. The default is black.</summary>
    [Description("Gets or sets the stroke of the border.")]
    public Brush Stroke
    {
        get => (Brush)GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    /// <summary>Gets or sets the outline thickness for the square check indicator.</summary>
    /// <value>The thickness in device-independent pixels. The default is 1.</value>
    [Description("Gets or sets the stroke thickness of the border. Reset this when using a radio button")]
    [Category("Common")]
    public double StrokeThickness
    {
        get => (double)GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }

    /// <summary>Gets or sets the label shown beside the check indicator. The default is an empty string.</summary>
    [Description("Gets or sets the Text of the Check box")]
    [Category("Common")]
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Gets the font character for the symbol that matches the current checked state.</summary>
    [Description("Gets or sets the tick text.")]
    [Category("Common")]
    public string TickText
    {
        get => (string)GetValue(TickTextProperty);
        private set => SetValue(TickTextProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether accepted check requests leave the box unchecked.</summary>
    /// <value>True to keep the box unchecked without suppressing the command or check result; otherwise, false.</value>
    [Description("Gets or sets a value indicating whether [trigger disabled].")]
    [Category("Common")]
    public bool TriggerDisabled { get; set; }

    /// <summary>Gets or sets the symbol shown when the box is unchecked. The default is no symbol.</summary>
    [Description(" Gets or sets the unchecked symbol.")]
    [Category("Common")]
    public Icons UncheckedSymbol
    {
        get => (Icons)GetValue(UncheckedSymbolProperty);
        set => SetValue(UncheckedSymbolProperty, value);
    }

    /// <summary>Gets the visibility of the action-disallowed warning shown over the control.</summary>
    [Description("Gets the warning visible.")]
    [Category("Common")]
    public Visibility WarningVisible
    {
        get => (Visibility)GetValue(WarningVisibleProperty);
        private set => SetValue(WarningVisibleProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Maps an icon to the Wingdings 2 character that draws it.</summary>
    /// <param name="icon">The icon to display.</param>
    /// <returns>The font character, or an empty string if the icon has no mapping.</returns>
    public static string GetIcon(Icons icon) =>
        icon switch
        {
            Icons.Tick => "P",
            Icons.Cross => "O",
            Icons.StopSign => "X",
            Icons.Bin => "3",
            Icons.Hand => "N",
            Icons.ThumbsDown => "=",
            Icons.ZeroCircle => "i",
            Icons.OneCircle => "j",
            Icons.TwoCircle => "k",
            Icons.ThreeCircle => "l",
            Icons.FourCircle => "m",
            Icons.FiveCircle => "n",
            Icons.SixCircle => "o",
            Icons.SevenCircle => "p",
            Icons.EightCircle => "q",
            Icons.NineCircle => "r",
            Icons.TenCircle => "s",
            Icons.ZeroSolid => "t",
            Icons.OneSolid => "u",
            Icons.TwoSolid => "v",
            Icons.ThreeSolid => "w",
            Icons.FourSolid => "x",
            Icons.FiveSolid => "y",
            Icons.SixSolid => "z",
            Icons.SevenSolid => "{",
            Icons.EightSolid => "|",
            Icons.NineSolid => "}",
            Icons.TenSolid => "~",
            _ => string.Empty,
        };

    /// <summary>Shows the action-disallowed warning for two seconds, then clears the check.</summary>
    /// <returns>A task that completes after the box is unchecked and the warning is hidden.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ShowWarning() => ShowWarning(false);

    /// <summary>Shows the action-disallowed warning for two seconds.</summary>
    /// <param name="checkedAfterwards">The checked state to set when the warning ends.</param>
    /// <returns>A task that completes after setting the checked state and hiding the warning.</returns>
    public async Task ShowWarning(bool checkedAfterwards)
    {
        WarningVisible = Visibility.Visible;
        await Task.Delay(WarningDisplayMilliseconds);
        Checked = checkedAfterwards;
        WarningVisible = Visibility.Collapsed;
    }

    /// <summary>Disposes the check result stream and the input, load and command subscriptions.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Marks the control as disposed and releases its managed resources when requested.</summary>
    /// <param name="disposing">True to dispose the check result stream and subscriptions; otherwise, false.</param>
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

        _isChecked.Dispose();
        _disposables.Dispose();
    }

    /// <summary>Refreshes the displayed symbol when the checked state changes.</summary>
    /// <param name="d">The check box whose state changed.</param>
    /// <param name="e">The old and new checked values.</param>
    private static void CheckedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not CheckBoxModern chb || e.OldValue == e.NewValue)
        {
            return;
        }

        chb.TickText = chb.Checked ? GetIcon(chb.CheckedSymbol) : GetIcon(chb.UncheckedSymbol);
    }

    /// <summary>Resizes the check symbol and, if automatic sizing is on, the label.</summary>
    /// <param name="d">The check box whose size changed.</param>
    /// <param name="e">The property change containing the new box size.</param>
    private static void UpdateBoxSize(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not CheckBoxModern cb)
        {
            return;
        }

        cb.CheckBoxTickFontSize = (double)e.NewValue;
        if (!cb.AutoTextFontSize)
        {
            return;
        }

        cb.FontSize = cb.BoxSize * AutomaticFontSizeScale;
    }

    /// <summary>Scales the label when automatic sizing is enabled, or restores the saved font size when it is disabled.</summary>
    /// <param name="d">The check box whose automatic sizing setting changed.</param>
    /// <param name="e">The property change containing the new sizing setting.</param>
    private static void UpdateFontSize(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not CheckBoxModern cb)
        {
            return;
        }

        if ((bool)e.NewValue)
        {
            cb._lastFontSize = cb.FontSize;
            cb.FontSize = cb.BoxSize * AutomaticFontSizeScale;
        }
        else
        {
            cb.FontSize = cb._lastFontSize;
        }
    }

    /// <summary>Refreshes the glyph for the current checked state when either configured symbol changes.</summary>
    /// <param name="d">The check box whose symbol changed.</param>
    /// <param name="eventArgs">The property change. The callback reads both symbols from the check box.</param>
    private static void UpdateTickSymbol(DependencyObject d, DependencyPropertyChangedEventArgs eventArgs)
    {
        _ = eventArgs;

        if (d is not CheckBoxModern cb)
        {
            return;
        }

        cb.TickText = cb.Checked ? GetIcon(cb.CheckedSymbol) : GetIcon(cb.UncheckedSymbol);
    }

    /// <summary>Updates the indicator fill and starts or cancels the delayed disabled-state change.</summary>
    /// <param name="result">True when the control should show the enabled fill; otherwise, false.</param>
    /// <returns>A task that completes when any delayed update ends.</returns>
    private async Task EnableChange(bool result)
    {
        if (result)
        {
            CheckBackground = Brushes.White;
            _startedTime = false;
        }
        else
        {
            CheckBackground = new SolidColorBrush(
                Color.FromRgb(DisabledColorChannel, DisabledColorChannel, DisabledColorChannel));
            await StarTimer();
        }
    }

    /// <summary>Waits before requesting the configured disabled state, unless the control becomes enabled in the meantime.</summary>
    /// <returns>A task that completes after the wait and any check request.</returns>
    private async Task StarTimer()
    {
        _startedTime = true;
        await Task.Delay(DisabledStateDelayMilliseconds);
        if (!_startedTime || DisabledState == DisabledState.Ignore)
        {
            return;
        }

        UpdateValue(false, DisabledState == DisabledState.Checked);
    }

    /// <summary>Runs the command if allowed, updates the check state and publishes the accepted request.</summary>
    /// <param name="userClicked">True for a request from a user click; otherwise, false.</param>
    /// <param name="result">The requested checked state.</param>
    private void UpdateValue(bool userClicked, bool result)
    {
        var userStatus = new CheckBoxResultEventArgs(userClicked, result);

        if (Command is not null)
        {
            if (Command.CanExecute(null))
            {
                Command.Execute(CommandParameter ?? userStatus);
            }
            else if (DisabledState == DisabledState.Ignore)
            {
                return;
            }
        }

        Checked = !TriggerDisabled && result;
        if (_isChecked?.HasObservers == true)
        {
            _isChecked.OnNext(userStatus);
        }

        ValueChanged?.Invoke(this, userStatus);
    }
}
