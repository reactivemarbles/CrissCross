// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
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

    /// <summary>Gets or sets the command target exposed through <see cref="ICommandSource"/>.</summary>
    /// <remarks>The check box does not pass this target when it runs its command.</remarks>
    public IInputElement CommandTarget
    {
        get => (IInputElement)GetValue(CommandTargetProperty);
        set => SetValue(CommandTargetProperty, value);
    }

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
}
