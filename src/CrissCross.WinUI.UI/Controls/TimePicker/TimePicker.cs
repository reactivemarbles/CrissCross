// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a time as a button that opens a list of hours and minutes.</summary>
[TemplatePart(Name = HourPart, Type = typeof(NativeTextBlock))]
[TemplatePart(Name = MinutePart, Type = typeof(NativeTextBlock))]
[TemplatePart(Name = PeriodPart, Type = typeof(NativeTextBlock))]
[TemplateVisualState(Name = NormalState, GroupName = "CommonStates")]
[TemplateVisualState(Name = PointerOverState, GroupName = "CommonStates")]
[TemplateVisualState(Name = PressedState, GroupName = "CommonStates")]
[TemplateVisualState(Name = DisabledState, GroupName = "CommonStates")]
[TemplateVisualState(Name = "Clock12", GroupName = "ClockStates")]
[TemplateVisualState(Name = "Clock24", GroupName = "ClockStates")]
[TemplateVisualState(Name = "HeaderVisible", GroupName = "HeaderStates")]
[TemplateVisualState(Name = "HeaderHidden", GroupName = "HeaderStates")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class TimePicker : ButtonBase
{
    /// <summary>Property for <see cref="Header"/>.</summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(object),
        typeof(TimePicker),
        new(null, static (d, _) => ((TimePicker)d).UpdateHeaderState()));

    /// <summary>Property for <see cref="Time"/>.</summary>
    public static readonly DependencyProperty TimeProperty = DependencyProperty.Register(
        nameof(Time),
        typeof(TimeSpan),
        typeof(TimePicker),
        new(TimeSpan.Zero, static (d, e) => ((TimePicker)d).SelectedTime = (TimeSpan)e.NewValue));

    /// <summary>Property for <see cref="SelectedTime"/>.</summary>
    public static readonly DependencyProperty SelectedTimeProperty = DependencyProperty.Register(
        nameof(SelectedTime),
        typeof(TimeSpan?),
        typeof(TimePicker),
        new(null, static (d, e) => ((TimePicker)d).OnSelectedTimeChanged((TimeSpan?)e.NewValue)));

    /// <summary>Property for <see cref="MinuteIncrement"/>.</summary>
    public static readonly DependencyProperty MinuteIncrementProperty = DependencyProperty.Register(
        nameof(MinuteIncrement),
        typeof(int),
        typeof(TimePicker),
        new(1));

    /// <summary>Property for <see cref="ClockIdentifier"/>.</summary>
    public static readonly DependencyProperty ClockIdentifierProperty = DependencyProperty.Register(
        nameof(ClockIdentifier),
        typeof(ClockIdentifier),
        typeof(TimePicker),
        new(ClockIdentifier.Clock24Hour, static (d, _) => ((TimePicker)d).UpdateClock()));

    /// <summary>The name of the hour text in the template.</summary>
    private const string HourPart = "PART_Hour";

    /// <summary>The name of the minute text in the template.</summary>
    private const string MinutePart = "PART_Minute";

    /// <summary>The name of the AM or PM text in the template.</summary>
    private const string PeriodPart = "PART_Period";

    /// <summary>The resting state.</summary>
    private const string NormalState = "Normal";

    /// <summary>The state below the pointer.</summary>
    private const string PointerOverState = "PointerOver";

    /// <summary>The state while the button is down.</summary>
    private const string PressedState = "Pressed";

    /// <summary>The state that does not accept input.</summary>
    private const string DisabledState = "Disabled";

    /// <summary>The hours in half a day.</summary>
    private const int HoursInPeriod = 12;

    /// <summary>The largest step between minutes.</summary>
    private const int MaximumIncrement = 59;

    /// <summary>The list of hours and minutes, created when it first opens.</summary>
    private TimePickerFlyout? _flyout;

    /// <summary>The hour text in the current template.</summary>
    private NativeTextBlock? _hour;

    /// <summary>The minute text in the current template.</summary>
    private NativeTextBlock? _minute;

    /// <summary>The AM or PM text in the current template.</summary>
    private NativeTextBlock? _period;

    /// <summary>Initializes a new instance of the <see cref="TimePicker"/> class.</summary>
    public TimePicker()
    {
        DefaultStyleKey = typeof(TimePicker);
        Click += static (sender, _) => ((TimePicker)sender).OpenFlyout();
        IsEnabledChanged += static (sender, _) => ((TimePicker)sender).UpdateCommonState();
        _ = RegisterPropertyChangedCallback(IsPressedProperty, static (d, _) => ((TimePicker)d).UpdateCommonState());
        _ = RegisterPropertyChangedCallback(IsPointerOverProperty, static (d, _) => ((TimePicker)d).UpdateCommonState());
    }

    /// <summary>Gets or sets the content for the control's header.</summary>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets or sets the time currently set in the time picker. It follows <see cref="SelectedTime"/>.</summary>
    /// <value>The time of day. The default is midnight. It keeps the last time when the selection is empty.</value>
    public TimeSpan Time
    {
        get => (TimeSpan)GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }

    /// <summary>Gets or sets the time currently selected in the time picker, or null when nothing is selected.</summary>
    public TimeSpan? SelectedTime
    {
        get => (TimeSpan?)GetValue(SelectedTimeProperty);
        set => SetValue(SelectedTimeProperty, value);
    }

    /// <summary>
    /// Gets or sets a value that indicates the time increments shown in the minute picker.
    /// For example, 15 specifies that the TimePicker minute control displays only the choices 00, 15, 30, 45.
    /// </summary>
    public int MinuteIncrement
    {
        get => (int)GetValue(MinuteIncrementProperty);
        set => SetValue(MinuteIncrementProperty, value);
    }

    /// <summary>Gets or sets the clock system to use.</summary>
    public ClockIdentifier ClockIdentifier
    {
        get => (ClockIdentifier)GetValue(ClockIdentifierProperty);
        set => SetValue(ClockIdentifierProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Formats a time for the three columns of the button.</summary>
    /// <param name="time">The time, or <see langword="null"/> when nothing is selected.</param>
    /// <param name="clock">The clock system.</param>
    /// <returns>The hour, the minute and the half of the day. Without a time, these are the names of the columns.</returns>
    internal static (string Hour, string Minute, string Period) Format(TimeSpan? time, ClockIdentifier clock)
    {
        if (time is not { } value)
        {
            return ("hour", "minute", "AM");
        }

        var minute = value.Minutes.ToString("00", CultureInfo.CurrentCulture);
        var period = value.Hours < HoursInPeriod ? "AM" : "PM";
        if (clock == ClockIdentifier.Clock24Hour)
        {
            return (value.Hours.ToString(CultureInfo.CurrentCulture), minute, period);
        }

        var hour = value.Hours % HoursInPeriod;
        return ((hour == 0 ? HoursInPeriod : hour).ToString(CultureInfo.CurrentCulture), minute, period);
    }

    /// <summary>Gets the name that the system uses for a clock.</summary>
    /// <param name="clock">The clock system.</param>
    /// <returns>The system name.</returns>
    internal static string GetSystemClock(ClockIdentifier clock) =>
        clock == ClockIdentifier.Clock12Hour ? "12HourClock" : "24HourClock";

    /// <summary>Limits the step between minutes to what the list can show.</summary>
    /// <param name="increment">The requested step.</param>
    /// <returns>A step from 1 to 59.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int LimitIncrement(int increment) => Math.Clamp(increment, 1, MaximumIncrement);

    /// <summary>Chooses the visual state of the button.</summary>
    /// <param name="isEnabled">Whether the button accepts input.</param>
    /// <param name="isPressed">Whether the button is down.</param>
    /// <param name="isPointerOver">Whether the pointer is over the button.</param>
    /// <returns>The name of the state.</returns>
    internal static string GetCommonState(bool isEnabled, bool isPressed, bool isPointerOver)
    {
        if (!isEnabled)
        {
            return DisabledState;
        }

        if (isPressed)
        {
            return PressedState;
        }

        return isPointerOver ? PointerOverState : NormalState;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _hour = GetTemplateChild(HourPart) as NativeTextBlock;
        _minute = GetTemplateChild(MinutePart) as NativeTextBlock;
        _period = GetTemplateChild(PeriodPart) as NativeTextBlock;
        UpdateClock();
        UpdateHeaderState();
        UpdateCommonState();
    }

    /// <summary>Copies a new selection to <see cref="Time"/> and shows it.</summary>
    /// <param name="time">The new selection.</param>
    private void OnSelectedTimeChanged(TimeSpan? time)
    {
        if (time is { } value)
        {
            Time = value;
        }

        UpdateText();
    }

    /// <summary>Opens the list of hours and minutes at the current time.</summary>
    private void OpenFlyout()
    {
        if (_flyout is null)
        {
            _flyout = new() { Placement = FlyoutPlacementMode.Bottom };
            _flyout.TimePicked += (_, args) => SelectedTime = args.NewTime;
        }

        _flyout.ClockIdentifier = GetSystemClock(ClockIdentifier);
        _flyout.MinuteIncrement = LimitIncrement(MinuteIncrement);
        _flyout.Time = Time;
        _flyout.ShowAt(this);
    }

    /// <summary>Shows the current time in the template.</summary>
    private void UpdateText()
    {
        var (hour, minute, period) = Format(SelectedTime, ClockIdentifier);
        _hour?.Text = hour;
        _minute?.Text = minute;
        _period?.Text = period;
    }

    /// <summary>Shows the columns and the hours of the current clock.</summary>
    private void UpdateClock()
    {
        UpdateText();
        _ = VisualStateManager.GoToState(this, ClockIdentifier == ClockIdentifier.Clock12Hour ? "Clock12" : "Clock24", false);
    }

    /// <summary>Shows the header only when there is one.</summary>
    private void UpdateHeaderState() =>
        _ = VisualStateManager.GoToState(this, Header is null ? "HeaderHidden" : "HeaderVisible", false);

    /// <summary>Shows how the pointer interacts with the button.</summary>
    private void UpdateCommonState() =>
        _ = VisualStateManager.GoToState(this, GetCommonState(IsEnabled, IsPressed, IsPointerOver), true);
}
