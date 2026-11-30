// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using SystemTimeProvider = System.TimeProvider;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Lets the user choose a calendar date and time from a popup.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class DateTimePicker : UserControl
{
    /// <summary>The selected date property.</summary>
    public static readonly DependencyProperty SelectedDateProperty = DependencyProperty.Register(
        nameof(SelectedDate),
        typeof(DateTimeOffset),
        typeof(DateTimePicker),
        new FrameworkPropertyMetadata(SystemTimeProvider.System.GetLocalNow(), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    /// <summary>The display date start property.</summary>
    public static readonly DependencyProperty DisplayDateStartProperty = DependencyProperty.Register(
        nameof(DisplayDateStart),
        typeof(DateTimeOffset),
        typeof(DateTimePicker),
        new(DateTimeOffset.MinValue, DateTimePickerCallbacks.DateChanged));

    /// <summary>The display date end property.</summary>
    public static readonly DependencyProperty DisplayDateEndProperty = DependencyProperty.Register(
        nameof(DisplayDateEnd),
        typeof(DateTimeOffset),
        typeof(DateTimePicker),
        new(SystemTimeProvider.System.GetLocalNow(), DateTimePickerCallbacks.DateChanged));

    /// <summary>The display format for the date and the 24-hour time.</summary>
    private const string DateTimeFormat = "dd.MM.yyyy HH:mm";

    /// <summary>Initializes a new instance of the <see cref="DateTimePicker"/> class.</summary>
    public DateTimePicker()
    {
        InitializeComponent();
        CalDisplay.SelectedDatesChanged += CalDisplay_SelectedDatesChanged;
        CalDisplay.PreviewMouseUp += DateTimePickerCallbacks.CalDisplayPreviewMouseUp;
        CalDisplay.SelectedDate = TimeProvider.GetUtcNow().UtcDateTime;
    }

    /// <summary>Gets or sets the clock used to check whether a selected time has passed.</summary>
    /// <value>The clock. The default is the system clock.</value>
    public SystemTimeProvider TimeProvider { get; set; } = SystemTimeProvider.System;

    /// <summary>Gets or sets the selected date and time.</summary>
    /// <value>The selection with its time offset. The dependency property binds in both directions by default.</value>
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
    /// <value>The latest allowed date and time. Changing the range raises the end to the start if needed.</value>
    public DateTimeOffset DisplayDateEnd
    {
        get => (DateTimeOffset)GetValue(DisplayDateEndProperty);
        set => SetValue(DisplayDateEndProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Updates the selection from the popup controls and closes the popup.</summary>
    /// <param name="sender">The button that requested the save.</param>
    /// <param name="e">The routed click event data.</param>
    protected void SaveTime_Click(object sender, RoutedEventArgs e)
    {
        CalDisplay_SelectedDatesChanged(SaveTime, EventArgs.Empty);
        PopUpCalendarButton.IsChecked = false;
    }

    /// <summary>Ensures the display date range is valid.</summary>
    private void CoerceDisplayDateRange() =>
        DisplayDateEnd = DisplayDateStart > DisplayDateEnd ? DisplayDateStart : DisplayDateEnd;

    /// <summary>Ensures the selected date remains within the display range.</summary>
    private void CoerceSelectedDate()
    {
        SelectedDate = DisplayDateStart > SelectedDate ? DisplayDateStart : SelectedDate;
        SelectedDate = DisplayDateEnd < SelectedDate ? DisplayDateEnd : SelectedDate;
    }

    /// <summary>Combines the calendar day with the adjusted clock time and updates the selection and display.</summary>
    /// <param name="sender">The control that triggered the update, if any.</param>
    /// <param name="e">The data for the triggering event.</param>
    private void CalDisplay_SelectedDatesChanged(object? sender, EventArgs e)
    {
        var timeSpan = CoerceSelectedTime(GetSelectedTime());
        if (CalDisplay.SelectedDate is not { } selectedDate)
        {
            return;
        }

        var date =
            new DateTime(selectedDate.Year, selectedDate.Month, selectedDate.Day, 0, 0, 0, selectedDate.Kind)
            + timeSpan;
        DateDisplay.Text = date.ToString(DateTimeFormat);
        SelectedDate = new(date);
    }

    /// <summary>Reads the hour and minute fields.</summary>
    /// <returns>The selected time of day. Each unselected field contributes zero.</returns>
    private TimeSpan GetSelectedTime()
    {
        var hours = (Hours?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "0";
        var minutes = (Min?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "0";
        return TimeSpan.Parse($"{hours}:{minutes}");
    }

    /// <summary>Moves a time in the past to the next whole hour if the chosen day is today.</summary>
    /// <param name="timeSpan">The time selected in the hour and minute fields.</param>
    /// <returns>The selection if it is allowed. Otherwise, the next whole hour, measured from midnight.</returns>
    private TimeSpan CoerceSelectedTime(TimeSpan timeSpan) =>
        ShouldUseSelectedTime(timeSpan) ? timeSpan : TimeSpan.FromHours(TimeProvider.GetLocalNow().Hour + 1);

    /// <summary>Checks whether the selected time needs adjustment.</summary>
    /// <param name="timeSpan">The time selected in the hour and minute fields.</param>
    /// <returns><c>true</c> if the calendar day is not today or the time has not passed; otherwise, <c>false</c>.</returns>
    private bool ShouldUseSelectedTime(TimeSpan timeSpan) =>
        !DateTimePickerCallbacks.IsSameDate(CalDisplay.SelectedDate!.Value, TimeProvider.GetLocalNow().Date) || timeSpan.CompareTo(TimeProvider.GetLocalNow().TimeOfDay) >= 0;

    /// <summary>Updates the displayed selection when the hour or minute changes.</summary>
    /// <param name="sender">The time selector whose value changed.</param>
    /// <param name="e">The selection change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Time_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
        CalDisplay_SelectedDatesChanged(sender, e);

    /// <summary>Provides static callbacks used by dependency properties and mouse events.</summary>
    private static class DateTimePickerCallbacks
    {
        /// <summary>Coerces dates when a range boundary changes.</summary>
        /// <param name="d">The source dependency object.</param>
        /// <param name="e">The property change arguments.</param>
        internal static void DateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            _ = e;
            if (d is not DateTimePicker dateTimePicker)
            {
                return;
            }

            dateTimePicker.CoerceDisplayDateRange();
            dateTimePicker.CoerceSelectedDate();
            dateTimePicker.CalDisplay_SelectedDatesChanged(null, EventArgs.Empty);
        }

        /// <summary>Releases an active calendar capture when the mouse button is released.</summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The mouse event arguments.</param>
        internal static void CalDisplayPreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (Mouse.Captured is not CalendarItem)
            {
                return;
            }

            _ = Mouse.Capture(null);
        }

        /// <summary>Determines whether two values represent the same calendar date.</summary>
        /// <param name="left">The first date.</param>
        /// <param name="right">The second date.</param>
        /// <returns><c>true</c> when the calendar dates match; otherwise, <c>false</c>.</returns>
        internal static bool IsSameDate(DateTime left, DateTime right) =>
            left.Year == right.Year && left.Month == right.Month && left.Day == right.Day;
    }
}
