// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays a check box with custom symbols, command support and optional warning feedback.</summary>
/// <seealso cref="Control"/>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class CheckBoxModern : Control, IDisposable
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
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.White)));

    /// <summary>Property for <see cref="IsCheckedBackground"/>.</summary>
    public static readonly DependencyProperty IsCheckedBackgroundProperty = DependencyProperty.Register(
        nameof(IsCheckedBackground),
        typeof(Brush),
        typeof(CheckBoxModern),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.LightGray)));

    /// <summary>Property for <see cref="CheckBoxTickFontSize"/>.</summary>
    public static readonly DependencyProperty CheckBoxTickFontSizeProperty = DependencyProperty.Register(
        nameof(CheckBoxTickFontSize),
        typeof(double),
        typeof(CheckBoxModern),
        new(40D));

    /// <summary>Property for <see cref="Checked"/>.</summary>
    public static readonly DependencyProperty CheckedProperty = DependencyProperty.Register(
        nameof(Checked),
        typeof(bool),
        typeof(CheckBoxModern),
        new(false, CheckedPropertyChanged));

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
        new(null));

    /// <summary>Property for <see cref="Command"/>.</summary>
    public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
        nameof(Command),
        typeof(ICommand),
        typeof(CheckBoxModern),
        new(null, static (d, e) => ((CheckBoxModern)d).OnCommandChanged(e.OldValue as ICommand, e.NewValue as ICommand)));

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
        new(Dock.Left, static (d, _) => ((CheckBoxModern)d).UpdateStates()));

    /// <summary>Property for <see cref="RadioButtonStyle"/>.</summary>
    public static readonly DependencyProperty RadioButtonStyleProperty = DependencyProperty.Register(
        nameof(RadioButtonStyle),
        typeof(bool),
        typeof(CheckBoxModern),
        new(false, static (d, _) => ((CheckBoxModern)d).UpdateStates()));

    /// <summary>Property for <see cref="Stroke"/>.</summary>
    public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register(
        nameof(Stroke),
        typeof(Brush),
        typeof(CheckBoxModern),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.Black)));

    /// <summary>Property for <see cref="StrokeThickness"/>.</summary>
    public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register(
        nameof(StrokeThickness),
        typeof(double),
        typeof(CheckBoxModern),
        new(1D));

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

    /// <summary>The state of an unchecked box.</summary>
    private const string NormalState = "Normal";

    /// <summary>The state of an unchecked box below the pointer.</summary>
    private const string PointerOverState = "PointerOver";

    /// <summary>The state of an unchecked box that accepts no input.</summary>
    private const string DisabledVisualState = "Disabled";

    /// <summary>The state of a checked box.</summary>
    private const string CheckedState = "Checked";

    /// <summary>The font-size scale used when automatic text sizing is enabled.</summary>
    private const double AutomaticFontSizeScale = 0.6D;

    /// <summary>The delay before applying disabled-state behavior.</summary>
    private const int DisabledStateDelayMilliseconds = 100;

    /// <summary>The duration that warning feedback remains visible.</summary>
    private const int WarningDisplayMilliseconds = 2000;

    /// <summary>Publishes the initial state on load and results from accepted check requests.</summary>
    private readonly Signal<CheckBoxResultEventArgs> _isChecked = new();

    /// <summary>Remembers the label font size so it can be restored when automatic sizing is turned off.</summary>
    private double _lastFontSize;

    /// <summary>Waits before the disabled state changes the check.</summary>
    private DispatcherTimer? _disabledTimer;

    /// <summary>Whether the pointer is over the control.</summary>
    private bool _isPointerOver;

    /// <summary>Whether the control is in the visual tree and tracks its command.</summary>
    private bool _isLoaded;

    /// <summary>Prevents disposal from releasing the same subscriptions twice.</summary>
    private int _disposedValue;

    /// <summary>Initializes a new instance of the <see cref="CheckBoxModern"/> class.</summary>
    public CheckBoxModern()
    {
        DefaultStyleKey = typeof(CheckBoxModern);
        Loaded += OnLoaded;
        Unloaded += UnloadedEvents.Create<CheckBoxModern>(static element => element.OnUnloaded());
        IsEnabledChanged += (_, _) => UpdateEnabled();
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
    /// <value>The size in effective pixels. The default is 40.</value>
    /// <remarks>Changing the box size resets the symbol font size to match it.</remarks>
    [Description("Gets or sets the size of the box.")]
    [Category("Common")]
    public double BoxSize
    {
        get => (double)GetValue(BoxSizeProperty);
        set => SetValue(BoxSizeProperty, value);
    }

    /// <summary>Gets or sets the fill of the check indicator when unchecked.</summary>
    /// <value>The brush.</value>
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
    /// <value>The font size in effective pixels. The default is 40.</value>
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
    /// <remarks>Assignments update the displayed symbol. Use a two-way binding to read the state back.</remarks>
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
    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the value passed to the command. If null, the control passes the check result.</summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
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
    /// <value>The thickness in effective pixels. The default is 1.</value>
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

    /// <summary>Disposes the check result stream and detaches the command.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Gets the state of the check indicator.</summary>
    /// <param name="isChecked">Whether the box is checked.</param>
    /// <param name="isEnabled">Whether the control and its command accept input.</param>
    /// <param name="isPointerOver">Whether the pointer is over the control.</param>
    /// <returns>The name of the visual state.</returns>
    internal static string GetState(bool isChecked, bool isEnabled, bool isPointerOver)
    {
        if (isChecked)
        {
            return CheckedState;
        }

        if (!isEnabled)
        {
            return DisabledVisualState;
        }

        return isPointerOver ? PointerOverState : NormalState;
    }

    /// <summary>Marks the control as disposed and releases its managed resources when requested.</summary>
    /// <param name="disposing">True to dispose the check result stream and the command; otherwise, false.</param>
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
        Command?.CanExecuteChanged -= OnCanExecuteChanged;
        _disabledTimer?.Stop();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Shows the hover fill.</summary>
    /// <param name="e">The pointer event data.</param>
    protected override void OnPointerEntered(PointerRoutedEventArgs e)
    {
        base.OnPointerEntered(e);
        _isPointerOver = true;
        UpdateStates();
    }

    /// <summary>Restores the normal fill.</summary>
    /// <param name="e">The pointer event data.</param>
    protected override void OnPointerExited(PointerRoutedEventArgs e)
    {
        base.OnPointerExited(e);
        _isPointerOver = false;
        UpdateStates();
    }

    /// <summary>Requests the opposite checked state when the primary button is pressed.</summary>
    /// <param name="e">The pointer event data.</param>
    protected override void OnPointerPressed(PointerRoutedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnPointerPressed(e);
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        _ = Focus(FocusState.Pointer);
        Toggle();
        e.Handled = true;
    }

    /// <summary>Requests the opposite checked state when the space bar is pressed.</summary>
    /// <param name="e">The key event data.</param>
    protected override void OnKeyDown(KeyRoutedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnKeyDown(e);
        if (e.Handled || e.Key != Windows.System.VirtualKey.Space)
        {
            return;
        }

        Toggle();
        e.Handled = true;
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

        chb.UpdateTick();
        chb.UpdateStates();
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

        cb.UpdateTick();
    }

    /// <summary>Selects the symbol of the current checked state.</summary>
    private void UpdateTick() => TickText = GetIcon(Checked ? CheckedSymbol : UncheckedSymbol);

    /// <summary>Applies the visual states.</summary>
    private void UpdateStates()
    {
        _ = VisualStateManager.GoToState(this, GetState(Checked, AcceptsInput(), _isPointerOver), false);
        _ = VisualStateManager.GoToState(this, RadioButtonStyle ? "Round" : "Square", false);
        _ = VisualStateManager.GoToState(this, $"{DockSide}Side", false);
    }

    /// <summary>Checks whether the control and its command accept input.</summary>
    /// <returns>True if the control is enabled and it has no command or the command can run; otherwise, false.</returns>
    private bool AcceptsInput() => IsEnabled && Command?.CanExecute(null) != false;

    /// <summary>Requests the opposite checked state after user input.</summary>
    private void Toggle()
    {
        if (!AcceptsInput())
        {
            return;
        }

        UpdateValue(true, !Checked);
    }

    /// <summary>Publishes the initial state and starts to track the command.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="e">Not used.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_isLoaded || Volatile.Read(ref _disposedValue) != 0)
        {
            return;
        }

        _isLoaded = true;
        if (_isChecked.HasObservers)
        {
            _isChecked.OnNext(new(false, Checked));
        }

        Command?.CanExecuteChanged += OnCanExecuteChanged;
        UpdateEnabled();
    }

    /// <summary>Stops tracking the command, so that a long-lived command does not keep the control alive.</summary>
    private void OnUnloaded()
    {
        _isLoaded = false;
        _isPointerOver = false;
        _disabledTimer?.Stop();
        Command?.CanExecuteChanged -= OnCanExecuteChanged;
    }

    /// <summary>Tracks a new command.</summary>
    /// <param name="oldCommand">The previous command.</param>
    /// <param name="newCommand">The new command.</param>
    private void OnCommandChanged(ICommand? oldCommand, ICommand? newCommand)
    {
        oldCommand?.CanExecuteChanged -= OnCanExecuteChanged;
        if (!_isLoaded)
        {
            return;
        }

        newCommand?.CanExecuteChanged += OnCanExecuteChanged;
        UpdateEnabled();
    }

    /// <summary>Applies the new state of the command.</summary>
    /// <param name="sender">The command.</param>
    /// <param name="e">Not used.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnCanExecuteChanged(object? sender, EventArgs e) => UpdateEnabled();

    /// <summary>Shows the enabled state and starts or cancels the delayed disabled-state change.</summary>
    private void UpdateEnabled()
    {
        UpdateStates();
        if (!_isLoaded || AcceptsInput())
        {
            _disabledTimer?.Stop();
            return;
        }

        if (_disabledTimer is null)
        {
            _disabledTimer = new() { Interval = TimeSpan.FromMilliseconds(DisabledStateDelayMilliseconds) };
            _disabledTimer.Tick += OnDisabledTimerTick;
        }

        _disabledTimer.Start();
    }

    /// <summary>Requests the configured disabled state.</summary>
    /// <param name="sender">The timer.</param>
    /// <param name="e">Not used.</param>
    private void OnDisabledTimerTick(object? sender, object e)
    {
        _disabledTimer?.Stop();
        if (DisabledState == DisabledState.Ignore)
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
        if (_isChecked.HasObservers)
        {
            _isChecked.OnNext(userStatus);
        }

        ValueChanged?.Invoke(this, userStatus);
    }
}
