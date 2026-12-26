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

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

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
}
