// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using NativeComboBox = Microsoft.UI.Xaml.Controls.ComboBox;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using NativeToggleButton = Microsoft.UI.Xaml.Controls.Primitives.ToggleButton;
using SystemTimeProvider = System.TimeProvider;
#if REACTIVELIST_REACTIVE
using Calendar = CrissCross.Reactive.WinUI.UI.Controls.Calendar;
#else
using Calendar = CrissCross.WinUI.UI.Controls.Calendar;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Lets the user choose a date and time from a popup calendar with hour and minute fields.</summary>
[TemplatePart(Name = TogglePart, Type = typeof(NativeToggleButton))]
[TemplatePart(Name = DisplayPart, Type = typeof(NativeTextBlock))]
[TemplatePart(Name = PopupPart, Type = typeof(Popup))]
[TemplatePart(Name = CalendarPart, Type = typeof(Calendar))]
[TemplatePart(Name = HoursPart, Type = typeof(NativeComboBox))]
[TemplatePart(Name = MinutesPart, Type = typeof(NativeComboBox))]
[TemplatePart(Name = SavePart, Type = typeof(ButtonBase))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class DateTimePicker : Control
{
    /// <summary>Property for <see cref="SelectedDate"/>.</summary>
    public static readonly DependencyProperty SelectedDateProperty = DependencyProperty.Register(
        nameof(SelectedDate),
        typeof(DateTimeOffset),
        typeof(DateTimePicker),
        new(default(DateTimeOffset), static (d, _) => ((DateTimePicker)d).OnSelectedDateChanged()));

    /// <summary>Property for <see cref="DisplayDateStart"/>.</summary>
    public static readonly DependencyProperty DisplayDateStartProperty = DependencyProperty.Register(
        nameof(DisplayDateStart),
        typeof(DateTimeOffset),
        typeof(DateTimePicker),
        new(DateTimeOffset.MinValue, static (d, _) => ((DateTimePicker)d).OnRangeChanged()));

    /// <summary>Property for <see cref="DisplayDateEnd"/>.</summary>
    public static readonly DependencyProperty DisplayDateEndProperty = DependencyProperty.Register(
        nameof(DisplayDateEnd),
        typeof(DateTimeOffset),
        typeof(DateTimePicker),
        new(DateTimeOffset.MaxValue, static (d, _) => ((DateTimePicker)d).OnRangeChanged()));

    /// <summary>The name of the button in the template.</summary>
    private const string TogglePart = "PART_Toggle";

    /// <summary>The name of the date and time text in the template.</summary>
    private const string DisplayPart = "PART_Display";

    /// <summary>The name of the popup in the template.</summary>
    private const string PopupPart = "PART_Popup";

    /// <summary>The name of the calendar in the template.</summary>
    private const string CalendarPart = "PART_Calendar";

    /// <summary>The name of the hour list in the template.</summary>
    private const string HoursPart = "PART_Hours";

    /// <summary>The name of the minute list in the template.</summary>
    private const string MinutesPart = "PART_Minutes";

    /// <summary>The name of the button that saves the time in the template.</summary>
    private const string SavePart = "PART_Save";

    /// <summary>The display format for the date and the 24-hour time.</summary>
    private const string DateTimeFormat = "dd.MM.yyyy HH:mm";

    /// <summary>The hours in a day.</summary>
    private const int HoursInDay = 24;

    /// <summary>The minutes in an hour.</summary>
    private const int MinutesInHour = 60;

    /// <summary>The step between the choices in the minute list.</summary>
    private const int MinuteStep = 5;

    /// <summary>The hour that a new picker selects when it has not passed.</summary>
    private const int InitialHour = 8;

    /// <summary>Stops the copies between the properties and the parts from repeating.</summary>
    private readonly ChangeGate _update = new();

    /// <summary>Stops an adjustment of the range from repeating.</summary>
    private readonly ChangeGate _rangeUpdate = new();

    /// <summary>The button in the current template.</summary>
    private NativeToggleButton? _toggle;

    /// <summary>The date and time text in the current template.</summary>
    private NativeTextBlock? _display;

    /// <summary>The popup in the current template.</summary>
    private Popup? _popup;

    /// <summary>The calendar in the current template.</summary>
    private Calendar? _calendar;

    /// <summary>The hour list in the current template.</summary>
    private NativeComboBox? _hours;

    /// <summary>The minute list in the current template.</summary>
    private NativeComboBox? _minutes;

    /// <summary>The save button in the current template.</summary>
    private ButtonBase? _save;

    /// <summary>Initializes a new instance of the <see cref="DateTimePicker"/> class.</summary>
    /// <remarks>The first selection is today at 8:00, or the next whole hour when that time has passed.</remarks>
    public DateTimePicker()
    {
        DefaultStyleKey = typeof(DateTimePicker);
        var now = TimeProvider.GetLocalNow().DateTime;
        SelectedDate = ToOffset(Combine(DateOnly.FromDateTime(now), new(InitialHour, 0), now), TimeProvider.LocalTimeZone);
    }

    /// <summary>Gets or sets the clock used to check whether a selected time has passed.</summary>
    /// <value>The clock. The default is the system clock.</value>
    public SystemTimeProvider TimeProvider { get; set; } = SystemTimeProvider.System;

    /// <summary>Gets or sets the selected date and time.</summary>
    /// <value>The selection with its time offset. The picker keeps it inside the selectable range.</value>
    public DateTimeOffset SelectedDate
    {
        get => (DateTimeOffset)GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    /// <summary>Gets or sets the start of the selectable date range.</summary>
    /// <value>The earliest allowed date and time. The default is the minimum date-time offset.</value>
    public DateTimeOffset DisplayDateStart
    {
        get => (DateTimeOffset)GetValue(DisplayDateStartProperty);
        set => SetValue(DisplayDateStartProperty, value);
    }

    /// <summary>Gets or sets the end of the selectable date range.</summary>
    /// <value>The latest allowed date and time. The default is the maximum. An end before the start moves to the start.</value>
    public DateTimeOffset DisplayDateEnd
    {
        get => (DateTimeOffset)GetValue(DisplayDateEndProperty);
        set => SetValue(DisplayDateEndProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Combines a day and a time, and moves a time that has passed today to the next whole hour.</summary>
    /// <param name="day">The selected day.</param>
    /// <param name="time">The selected time of day.</param>
    /// <param name="now">The current local time.</param>
    /// <returns>The date and time. After 23:00 the next whole hour is midnight of the next day.</returns>
    internal static DateTime Combine(DateOnly day, TimeOnly time, DateTime now) =>
        day == DateOnly.FromDateTime(now) && time < TimeOnly.FromDateTime(now)
            ? day.ToDateTime(TimeOnly.MinValue).AddHours(now.Hour + 1)
            : day.ToDateTime(time);

    /// <summary>Checks whether the parts already show a selection, so that a report from them is not input from the user.</summary>
    /// <param name="selection">The selected local time.</param>
    /// <param name="day">The day in the calendar.</param>
    /// <param name="time">The time in the lists.</param>
    /// <returns><see langword="true"/> when the day, the hour and the minute step match.</returns>
    internal static bool IsShown(DateTime selection, DateOnly day, TimeOnly time) =>
        day == DateOnly.FromDateTime(selection)
        && time.Hour == selection.Hour
        && time.Minute == selection.Minute - (selection.Minute % MinuteStep);

    /// <summary>Adds the offset of a time zone to a local time.</summary>
    /// <param name="local">The local time.</param>
    /// <param name="timeZone">The time zone.</param>
    /// <returns>The time with its offset.</returns>
    internal static DateTimeOffset ToOffset(DateTime local, TimeZoneInfo timeZone) => new(local, timeZone.GetUtcOffset(local));

    /// <summary>Moves a date into a range.</summary>
    /// <param name="date">The date.</param>
    /// <param name="start">The earliest result.</param>
    /// <param name="end">The latest result. The start wins when the end is before it.</param>
    /// <returns>The date, or the nearest limit.</returns>
    internal static DateTimeOffset Limit(DateTimeOffset date, DateTimeOffset start, DateTimeOffset end)
    {
        if (date < start || end < start)
        {
            return start;
        }

        return date > end ? end : date;
    }

    /// <summary>Updates the selection from the popup controls and closes the popup.</summary>
    /// <param name="sender">The button that requested the save.</param>
    /// <param name="e">The click event data.</param>
    protected void SaveTime_Click(object sender, RoutedEventArgs e)
    {
        ReadParts();
        _popup?.IsOpen = false;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        DetachParts();
        _toggle = GetTemplateChild(TogglePart) as NativeToggleButton;
        _display = GetTemplateChild(DisplayPart) as NativeTextBlock;
        _popup = GetTemplateChild(PopupPart) as Popup;
        _calendar = GetTemplateChild(CalendarPart) as Calendar;
        _hours = GetTemplateChild(HoursPart) as NativeComboBox;
        _minutes = GetTemplateChild(MinutesPart) as NativeComboBox;
        _save = GetTemplateChild(SavePart) as ButtonBase;
        FillList(_hours, HoursInDay, 1);
        FillList(_minutes, MinutesInHour, MinuteStep);
        ShowSelection();
        AttachParts();
    }

    /// <summary>Adds the numbers from zero to an empty list.</summary>
    /// <param name="list">The list, or <see langword="null"/> when the template has none.</param>
    /// <param name="limit">The first number that is too large.</param>
    /// <param name="step">The difference between two numbers.</param>
    private static void FillList(NativeComboBox? list, int limit, int step)
    {
        if (list is null || list.Items.Count > 0)
        {
            return;
        }

        for (var number = 0; number < limit; number += step)
        {
            list.Items.Add(number.ToString(CultureInfo.InvariantCulture));
        }
    }

    /// <summary>Starts to follow the parts of a new template.</summary>
    private void AttachParts()
    {
        _toggle?.Checked += OnToggleChecked;
        _calendar?.SelectedDatesChanged += OnCalendarSelectionChanged;
        _hours?.SelectionChanged += OnTimeSelectionChanged;
        _minutes?.SelectionChanged += OnTimeSelectionChanged;
        _save?.Click += SaveTime_Click;
        _popup?.PlacementTarget = this;
        _popup?.Closed += OnPopupClosed;
    }

    /// <summary>Stops following the parts of the old template.</summary>
    private void DetachParts()
    {
        _toggle?.Checked -= OnToggleChecked;
        _calendar?.SelectedDatesChanged -= OnCalendarSelectionChanged;
        _hours?.SelectionChanged -= OnTimeSelectionChanged;
        _minutes?.SelectionChanged -= OnTimeSelectionChanged;
        _save?.Click -= SaveTime_Click;
        _popup?.Closed -= OnPopupClosed;
        _popup?.IsOpen = false;
    }

    /// <summary>Keeps a new selection in the range and shows it.</summary>
    private void OnSelectedDateChanged()
    {
        var limited = Limit(SelectedDate, DisplayDateStart, DisplayDateEnd);
        if (limited != SelectedDate)
        {
            // The limited date arrives here again.
            SelectedDate = limited;
            return;
        }

        ShowSelection();
    }

    /// <summary>Moves the end to the start when needed, and keeps the selection in the new range.</summary>
    private void OnRangeChanged()
    {
        if (!_rangeUpdate.TryEnter())
        {
            return;
        }

        try
        {
            if (DisplayDateEnd < DisplayDateStart)
            {
                DisplayDateEnd = DisplayDateStart;
            }
        }
        finally
        {
            _rangeUpdate.Exit();
        }

        OnSelectedDateChanged();
    }

    /// <summary>Shows the selection in the text, the calendar and the lists.</summary>
    private void ShowSelection()
    {
        if (!_update.TryEnter())
        {
            return;
        }

        try
        {
            var local = TimeZoneInfo.ConvertTime(SelectedDate, TimeProvider.LocalTimeZone);
            _display?.Text = local.ToString(DateTimeFormat, CultureInfo.CurrentCulture);
            _hours?.SelectedIndex = local.Hour;
            _minutes?.SelectedIndex = local.Minute / MinuteStep;
            _calendar?.SetRange(DisplayDateStart, DisplayDateEnd);
            _calendar?.SelectedDate = local;
        }
        finally
        {
            _update.Exit();
        }
    }

    /// <summary>Selects the day and the time that the parts show.</summary>
    private void ReadParts()
    {
        if (_update.IsRunning || _calendar is null)
        {
            return;
        }

        if (_calendar.SelectedDates.Count > 0)
        {
            var day = DateOnly.FromDateTime(_calendar.SelectedDates[0].Date);
            var time = new TimeOnly(Math.Max(0, _hours?.SelectedIndex ?? 0), Math.Max(0, _minutes?.SelectedIndex ?? 0) * MinuteStep);
            if (IsShown(TimeZoneInfo.ConvertTime(SelectedDate, TimeProvider.LocalTimeZone).DateTime, day, time))
            {
                return;
            }

            var local = Combine(day, time, TimeProvider.GetLocalNow().DateTime);
            SelectedDate = ToOffset(local, TimeProvider.LocalTimeZone);
        }

        // The selection can equal the old one after an adjustment, and then the parts still show the user's input.
        ShowSelection();
    }

    /// <summary>Opens the popup.</summary>
    /// <param name="sender">The button.</param>
    /// <param name="e">The check data. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnToggleChecked(object sender, RoutedEventArgs e) => _popup?.IsOpen = true;

    /// <summary>Resets the button when the popup closes.</summary>
    /// <param name="sender">The popup.</param>
    /// <param name="e">The event data. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPopupClosed(object? sender, object e) => _toggle?.IsChecked = false;

    /// <summary>Uses a day that the user selects.</summary>
    /// <param name="sender">The calendar.</param>
    /// <param name="args">The selection data. The handler does not use it.</param>
    /// <remarks>The calendar cannot change its selection while it reports one, so the picker waits until it has finished.</remarks>
    private void OnCalendarSelectionChanged(CalendarView sender, CalendarViewSelectedDatesChangedEventArgs args)
    {
        if (_update.IsRunning)
        {
            return;
        }

        _ = DispatcherQueue.TryEnqueue(ReadParts);
    }

    /// <summary>Uses an hour or a minute that the user selects.</summary>
    /// <param name="sender">The list.</param>
    /// <param name="e">The selection data. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnTimeSelectionChanged(object sender, SelectionChangedEventArgs e) => ReadParts();
}
